using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using HellClock.Player;
using HellClockCoop.Avatar;
using HellClockCoop.Net;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HellClockCoop
{
    /// <summary>
    /// Laço principal do mod (objeto próprio, DontDestroyOnLoad).
    /// - Sessão coop pela Steam, pelo menu do coop (F7 ou View/Select no controle): snapshots a 20 Hz para cada aliado.
    /// - Modo eco (F8): o mesmo caminho em loopback, com 1 s de atraso, para testar com um PC só.
    /// - F9: salva a hierarquia do personagem (diagnóstico).
    /// </summary>
    internal sealed class CoopRuntime : MonoBehaviour
    {
        private const float IntervaloSnapshot = 1f / 20f;
        private const float IntervaloAparencia = 1f;
        internal const float AtrasoEco = 1.0f;

        public static CoopRuntime Instancia { get; private set; }

        internal static ConfigEntry<string> TeclaEco, TeclaHierarquia;
        internal static ConfigEntry<bool> MostrarNomes;
        internal static ConfigEntry<float> DistanciaEco;

        private readonly SessaoCoop _sessao = new SessaoCoop();
        private readonly LocalPlayerSampler _amostrador = new LocalPlayerSampler();
        private readonly PlayerSnapshot _snapshotLocal = new PlayerSnapshot();
        private readonly Queue<KeyValuePair<float, byte[]>> _filaEco = new Queue<KeyValuePair<float, byte[]>>();
        private readonly List<KeyValuePair<float, string>> _avisos = new List<KeyValuePair<float, string>>();

        private float _proximaAmostra;
        private float _proximaAparencia;
        private bool _ecoAtivo;
        private RemotePlayerAvatar _avatarEco;
        private bool _hierarquiaRegistrada;
        private string _avisoAtualizacao;

        /// <summary>Recado do atualizador nesta abertura (ou nulo): mostrado no topo da aba Sessão do menu do coop (0.13.0).</summary>
        internal string AvisoAtualizacao => _avisoAtualizacao;
        private int _bytesUltimo;
        private GUIStyle _estiloCaixa, _estiloNome;

        public static void Criar(ConfigFile config)
        {
            if (Instancia != null) return;
            TeclaEco = config.Bind("Teclas", "ModoEco", "F8", "Fantasma local que repete você (teste com um PC só).");
            TeclaHierarquia = config.Bind("Teclas", "SalvarHierarquia", "F9", "Diagnóstico: salva a estrutura do personagem.");
            MostrarNomes = config.Bind("Interface", "MostrarNomesDosAliados", true, "Mostra o nome da Steam sobre a cabeça dos aliados.");
            DistanciaEco = config.Bind("Teste", "DistanciaDoEco", 2.5f, "Distância em metros do fantasma do modo eco, para o lado. Com 30 ele fica fora da tela (teste da seta do aliado). Limite: 60 para cada lado. Longe, o fantasma ignora paredes e o fim do mapa (só repete você deslocado) e o dano dele continua aparecendo no seu alvo: use só para ver a seta.");
            Interface.AliadosNaTela.Configurar(config);
            Interface.PainelGrupo.Configurar(config);
            Interface.Marcadores.Configurar(config);
            Fase2.TpAliado.Configurar(config);
            Fase3.DanosVisiveis.Configurar(config);
            Fase3.SonsAliados.Configurar(config);
            Balanceamento.Escalonamento.Configurar(config);
            Balanceamento.Envio.Configurar(config);
            Interface.Novidades.Configurar(config);
            Interface.MenuCoop.Configurar(config);
            SessaoCoop.Configurar(config); // 0.18.0: sala pública ou privada

            var go = new GameObject("HellClockCoop_Runtime");
            DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            Instancia = go.AddComponent<CoopRuntime>();
            // 0.31.3: o OnGUI do mod só desenha em retângulos fixos (nada de GUILayout), então dispensa a passada de
            // "layout" que a Unity faz antes de cada desenho: o OnGUI roda uma vez a menos por quadro.
            Instancia.useGUILayout = false;
            Instancia._sessao.Aviso += Instancia.Avisar;
            Instancia._avisoAtualizacao = LerAvisoDoAtualizador();
            Fase2.RunCompartilhada.Sessao = Instancia._sessao;
        }

        private void Update()
        {
            bool semPersonagem = JogadorLocal() == null;
            double inicio = Desempenho.Agora();
            try
            {
                Desempenho.NovoQuadro(semPersonagem, LocalPlayerSampler.CenaAtual()); // fecha o quadro anterior (medidor de travadas)
            }
            catch (Exception e)
            {
                if (_errosMedidor++ < 3) Plugin.Log.LogWarning($"[Desempenho] Erro no medidor (os menus seguem): {e.Message}");
            }
            inicio = Desempenho.Somar(Desempenho.Parte.Medidor, inicio); // o custo do próprio medidor entra no quadro que começa
            Desempenho.NoLaco = true;
            try
            {
                AtualizarMenus(semPersonagem);
            }
            catch (Exception e)
            {
                ErroNaParte(ParteDoLaco.Menus, e); // 0.31.7: sem isto, o erro subia para a Unity a cada quadro
            }
            finally
            {
                Desempenho.NoLaco = false;
                Desempenho.Somar(Desempenho.Parte.Menus, inicio);
            }
        }

        private int _errosMedidor;

        // 0.31.7: erro de uma parte do laço, no log no máximo a cada 10 s por parte (o mesmo erro a cada quadro enchia o log).
        private enum ParteDoLaco
        {
            Menus, Sessao, Run, Caido, Reanimacao, Teleporte, Inimigos, Objetos, Santuarios, Portas, Alvos, Fx, Danos, Sons, Golpes,
            Escalonamento, Metricas, Envio, Personagem, AliadosNaTela, PainelGrupo, Marcadores, CaidoNaTela, Aquecimento, Total
        }

        private const float IntervaloLogErro = 10f;
        private readonly float[] _proximoLogErro = new float[(int)ParteDoLaco.Total];
        private readonly int[] _errosSuprimidos = new int[(int)ParteDoLaco.Total];

        private void ErroNaParte(ParteDoLaco parte, Exception e)
        {
            int i = (int)parte;
            float agora = Time.unscaledTime;
            if (agora < _proximoLogErro[i]) { _errosSuprimidos[i]++; return; }
            _proximoLogErro[i] = agora + IntervaloLogErro;
            string repetidos = _errosSuprimidos[i] > 0 ? $" (+{_errosSuprimidos[i]} repetido(s) desde o último aviso)" : "";
            _errosSuprimidos[i] = 0;
            Plugin.Log.LogError($"[Coop] Erro em {parte}{repetidos}; o resto do mod segue: {e}");
        }

        private void OnApplicationFocus(bool foco) => Desempenho.Recomecar(); // alt-tab não vira travada
        private void OnApplicationPause(bool pausa) => Desempenho.Recomecar();

        private void AtualizarMenus(bool semPersonagem)
        {
            Interface.BloqueioEntrada.Atualizar(); // primeiro: libera a entrada do jogo se nenhum painel pediu no quadro anterior
            Interface.PainelNativo.EsconderBotaoParado(); // o botão do menu some quando o OnGUI deixa de pedi-lo
            Interface.PainelNativo.Animar(); // deslize do menu do coop (0.24.0); antes dos retornos abaixo, para a saída terminar
            _sessao.TentarInicializar();
            Balanceamento.JanelaAceite.Atualizar(semPersonagem);
            Interface.Novidades.Atualizar(semPersonagem); // depois do aceite: abre só com ele fechado
            if (Interface.Novidades.Aberta)
            {
                Interface.MenuCoop.Fechar("Novidades aberta"); // F10 ou o item do menu: a Novidades fica sozinha na tela
                return; // aberta, as teclas do coop não disparam por trás
            }
            Interface.BotoesDoJogo.Atualizar(semPersonagem); // botão "Coop" no menu do jogo e na pausa (pode abrir o menu)
            Interface.MenuCoop.Atualizar(this, semPersonagem);
            if (Interface.MenuCoop.Aberto) return;

            if (Teclas.Pressionou(TeclaEco.Value)) AlternarEco();
            if (Teclas.Pressionou(TeclaHierarquia.Value))
            {
                RegistrarHierarquia(forcar: true);
                DiagNivel.Logar("F9"); // 0.31.6: estado no momento de um travamento
            }
            Interface.Marcadores.LerTecla(semPersonagem ? null : JogadorLocal(), _ecoAtivo); // 0.17.0: ping no chão
            Fase2.TpAliado.LerEntrada(semPersonagem ? null : JogadorLocal(), _ecoAtivo ? _avatarEco : null); // 0.29.0: TP até o aliado
        }

        private void LateUpdate()
        {
            Desempenho.NoLaco = true;
            try
            {
                AtualizarLaco();
            }
            finally
            {
                Desempenho.NoLaco = false;
            }
        }

        private void AtualizarLaco()
        {
            double t = Desempenho.Agora(); // cada parte soma o próprio tempo no medidor de travadas
            PlayerController jogador = JogadorLocal();
            int cena = LocalPlayerSampler.CenaAtual();

            // 0.31.7: cada parte com o próprio try. Antes era um try só para o laço inteiro: um erro que se repetisse em uma
            // parte (a cada quadro) parava todas as seguintes (objetos, FX, danos, sons, métricas) e enchia o log com uma
            // linha de erro por quadro. Agora a parte com erro é pulada só naquele quadro e o log repete no máximo a cada 10 s.
            try { _sessao.Atualizar(jogador, cena); } catch (Exception e) { ErroNaParte(ParteDoLaco.Sessao, e); }
            t = Desempenho.Somar(Desempenho.Parte.Rede, t);
            try { Fase2.RunCompartilhada.Atualizar(jogador); } catch (Exception e) { ErroNaParte(ParteDoLaco.Run, e); }
            // O fantasma conta como aliado de pé (teste). Só a chave: o fantasma é recriado na troca de cena.
            Fase2.JogadorCaido.EcoAtivo = _ecoAtivo;
            try { Fase2.JogadorCaido.Atualizar(jogador); } catch (Exception e) { ErroNaParte(ParteDoLaco.Caido, e); }
            try { Fase2.Reanimacao.Atualizar(jogador); } catch (Exception e) { ErroNaParte(ParteDoLaco.Reanimacao, e); } // 0.16.0
            try { Fase2.TpAliado.Atualizar(jogador); } catch (Exception e) { ErroNaParte(ParteDoLaco.Teleporte, e); } // 0.29.0
            t = Desempenho.Somar(Desempenho.Parte.Run, t);
            try { Fase3.InimigosCompartilhados.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Inimigos, e); }
            t = Desempenho.Somar(Desempenho.Parte.Inimigos, t);
            try { Fase3.ObjetosCompartilhados.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Objetos, e); }
            t = Desempenho.Somar(Desempenho.Parte.Objetos, t);
            try { Fase3.SantuariosCompartilhados.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Santuarios, e); }
            t = Desempenho.Somar(Desempenho.Parte.Santuarios, t);
            try { Fase3.PortasCompartilhadas.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Portas, e); }
            t = Desempenho.Somar(Desempenho.Parte.Portas, t);
            try { Fase3.AlvosAliados.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Alvos, e); }
            t = Desempenho.Somar(Desempenho.Parte.Alvos, t);
            Fase3.FxCompartilhados.AvatarEco = _avatarEco;
            try { Fase3.FxCompartilhados.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Fx, e); }
            t = Desempenho.Somar(Desempenho.Parte.Fx, t);
            try { Fase3.DanosVisiveis.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Danos, e); }
            t = Desempenho.Somar(Desempenho.Parte.Danos, t);
            try { Fase3.SonsAliados.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Sons, e); }
            try { Fase3.GolpesVisiveis.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Golpes, e); }
            t = Desempenho.Somar(Desempenho.Parte.Sons, t);
            try { Balanceamento.Escalonamento.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Escalonamento, e); }
            try { Balanceamento.Metricas.Atualizar(jogador); } catch (Exception e) { ErroNaParte(ParteDoLaco.Metricas, e); }
            try { Balanceamento.Envio.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.Envio, e); }
            t = Desempenho.Somar(Desempenho.Parte.Balanceamento, t);
            try
            {
                AtualizarPersonagem(jogador);
            }
            catch (Exception e)
            {
                ErroNaParte(ParteDoLaco.Personagem, e);
            }
            finally
            {
                t = Desempenho.Somar(Desempenho.Parte.Personagem, t);
            }
            // 0.31.3: cada peça da interface com aliados tem o seu detalhe no medidor (a soma segue na parte Interface).
            double d = t;
            try { Interface.AliadosNaTela.Atualizar(_sessao, _avatarEco); } catch (Exception e) { ErroNaParte(ParteDoLaco.AliadosNaTela, e); } // barra de vida e seta (0.14.0)
            d = Desempenho.SomarDetalheEncadeado(Desempenho.Detalhe.BarrasESeta, d);
            try { Interface.PainelGrupo.Atualizar(_sessao, _avatarEco); } catch (Exception e) { ErroNaParte(ParteDoLaco.PainelGrupo, e); } // painel de grupo (0.27.0)
            d = Desempenho.SomarDetalheEncadeado(Desempenho.Detalhe.PainelDeGrupo, d);
            try { Interface.Marcadores.Atualizar(_sessao, _avatarEco); } catch (Exception e) { ErroNaParte(ParteDoLaco.Marcadores, e); } // marcador no chão (0.17.0)
            d = Desempenho.SomarDetalheEncadeado(Desempenho.Detalhe.Marcador, d);
            try { Interface.CaidoNaTela.Atualizar(); } catch (Exception e) { ErroNaParte(ParteDoLaco.CaidoNaTela, e); } // faixa do caído (0.15.0)
            Desempenho.SomarDetalheEncadeado(Desempenho.Detalhe.TelaDoCaido, d);
            try { AtualizarAquecimento(jogador); } catch (Exception e) { ErroNaParte(ParteDoLaco.Aquecimento, e); } // 0.31.3: depois da interface
            Desempenho.Somar(Desempenho.Parte.Interface, t);
        }

        // ---------- Aquecimento (0.31.3) ----------

        // A primeira aparição de um aliado custava uma travada de ~65 ms (55 ms do mod), e a segunda, menos de 8 ms: quase
        // tudo era custo de primeira vez (copiar o personagem, montar a barra, a seta e o painel, primeiros textos, código
        // rodando pela primeira vez). Ao entrar numa sala, ainda sem aliado, o mod faz essa primeira vez por conta própria,
        // um passo por quadro: cria um avatar de mentira longe do mapa, passa uma amostra do personagem por ele (o caminho
        // do snapshot, sem rede), monta e posiciona a barra e a seta, monta e desenha o painel, e destrói tudo. Nada aparece
        // na tela, nada vai para a rede e o avatar de mentira não é par nem eco: não conta para escala, alvo de inimigo,
        // reanimação ou TP. Uma vez por abertura do jogo. Nunca com aliado presente: aí a primeira vez já aconteceu (ou está
        // acontecendo), e as listas da interface estão em uso.
        private enum PassoAquecimento { Parado, Esperando, Avatar, Amostra, Barras, Painel, Fim }

        private const float EsperaDoAquecimento = 5f; // com o avatar de mentira criado, um passo que não sai nesse tempo: desiste
        private static readonly Vector3 LongeDoMapa = new Vector3(3000f, -300f, 3000f); // fora da câmera e do minimapa

        private PassoAquecimento _passoAquecimento;
        private bool _aquecido, _emSessaoAntes;
        private float _aquecimentoAte;
        private int _quadrosAquecimento;
        private RemotePlayerAvatar _avatarAquecimento;
        private readonly double[] _msAquecimento = new double[(int)PassoAquecimento.Fim + 1];

        private bool AliadoPresente()
        {
            if (_avatarEco != null) return true;
            foreach (Par p in _sessao.Pares.Values) if (p.Avatar != null) return true;
            return false;
        }

        private void AtualizarAquecimento(PlayerController jogador)
        {
            bool emSessao = _sessao.EmSessao;
            if (emSessao && !_emSessaoAntes && !_aquecido && _passoAquecimento == PassoAquecimento.Parado)
            {
                _passoAquecimento = PassoAquecimento.Esperando;
                _quadrosAquecimento = 0;
                Array.Clear(_msAquecimento, 0, _msAquecimento.Length);
            }
            _emSessaoAntes = emSessao;
            if (_passoAquecimento == PassoAquecimento.Parado) return;

            if (!emSessao) { EncerrarAquecimento("saiu da sala", refazer: true); return; }
            if (AliadoPresente()) { EncerrarAquecimento("um aliado chegou antes", refazer: false); return; }
            if (_passoAquecimento > PassoAquecimento.Esperando && (jogador == null || (_passoAquecimento > PassoAquecimento.Avatar && _avatarAquecimento == null)))
            {
                // O personagem saiu (menu, carregamento) ou a cena trocou e levou o avatar de mentira: recomeça quando voltar.
                if (_avatarAquecimento != null) Destroy(_avatarAquecimento.gameObject);
                _avatarAquecimento = null;
                _passoAquecimento = PassoAquecimento.Esperando;
            }
            if (_passoAquecimento == PassoAquecimento.Esperando)
            {
                // Sala criada no menu do jogo, carregamento: espera o personagem e a HUD (sem prazo: esperar não custa).
                // A primeira chamada com a HUD pronta monta as peças do jogo (a barra e a seta): já é um passo.
                if (jogador == null || LocalPlayerSampler.CenaAtual() == -1 || !Interface.AliadosNaTela.HudPronta()) return;
                _passoAquecimento = PassoAquecimento.Avatar;
                _aquecimentoAte = Time.unscaledTime + EsperaDoAquecimento;
                return;
            }

            PassoAquecimento passo = _passoAquecimento;
            double inicio = Desempenho.Agora();
            bool feito = true;
            try
            {
                feito = PassoDoAquecimento(passo, jogador);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[Aquecimento] Erro no passo {passo} (o coop segue; a primeira aparição de um aliado pode pesar): {e.Message}");
                EncerrarAquecimento("erro", refazer: false);
                return;
            }
            _msAquecimento[(int)passo] += (Desempenho.Agora() - inicio) * 1000.0;
            Desempenho.SomarDetalhe(Desempenho.Detalhe.Aquecimento, inicio);
            _quadrosAquecimento++;
            if (!feito)
            {
                if (Time.unscaledTime > _aquecimentoAte) EncerrarAquecimento("a interface do jogo não ficou pronta", refazer: true);
                return;
            }
            if (passo == PassoAquecimento.Fim)
            {
                Plugin.Log.LogInfo($"[Aquecimento] Interface dos aliados aquecida ao entrar na sala, em {_quadrosAquecimento} quadros: avatar {_msAquecimento[(int)PassoAquecimento.Avatar]:0.0} ms, " +
                                   $"amostra {_msAquecimento[(int)PassoAquecimento.Amostra]:0.0} ms, barra e seta {_msAquecimento[(int)PassoAquecimento.Barras]:0.0} ms, " +
                                   $"painel {_msAquecimento[(int)PassoAquecimento.Painel]:0.0} ms (antes, tudo isso caía no quadro em que o primeiro aliado aparecia).");
                EncerrarAquecimento(null, refazer: false);
                return;
            }
            _passoAquecimento = passo + 1;
        }

        /// <summary>Um passo por quadro. Falso: o passo ainda não pôde ser feito (HUD ou câmera indisponível); repete.</summary>
        private bool PassoDoAquecimento(PassoAquecimento passo, PlayerController jogador)
        {
            switch (passo)
            {
                case PassoAquecimento.Avatar:
                    double inicio = Desempenho.Agora();
                    _avatarAquecimento = AvatarFactory.Criar(jogador, "Aquecimento");
                    Desempenho.SomarDetalhe(Desempenho.Detalhe.CriarAvatar, inicio);
                    _avatarAquecimento.DeslocamentoMundo = LongeDoMapa;
                    _avatarAquecimento.transform.position = jogador.transform.position + LongeDoMapa; // já neste quadro, antes da amostra
                    return true;
                case PassoAquecimento.Amostra:
                    // O caminho de um snapshot de ponta a ponta, como no eco, sem fila e sem rede.
                    if (!_amostrador.TentarAmostrar(jogador, _snapshotLocal)) return false;
                    _avatarAquecimento.Receber(PlayerSnapshot.Desserializar(_snapshotLocal.Serializar()));
                    return true;
                case PassoAquecimento.Barras:
                    return Interface.AliadosNaTela.Aquecer(_avatarAquecimento);
                case PassoAquecimento.Painel:
                    return Interface.PainelGrupo.Aquecer();
                default: // Fim: o avatar viveu alguns quadros (a pose e a animação dele já rodaram); sai de cena
                    return true;
            }
        }

        /// <summary>Destrói o avatar de mentira e para. refazer: tenta de novo na próxima entrada numa sala.</summary>
        private void EncerrarAquecimento(string motivo, bool refazer)
        {
            if (_avatarAquecimento != null) Destroy(_avatarAquecimento.gameObject);
            _avatarAquecimento = null;
            _passoAquecimento = PassoAquecimento.Parado;
            _aquecido = !refazer;
            if (motivo != null) Plugin.Log.LogInfo($"[Aquecimento] Interrompido ({motivo}){(refazer ? "; tenta de novo na próxima sala" : "")}.");
        }

        private void AtualizarPersonagem(PlayerController jogador)
        {
            if (jogador == null)
            {
                // O eco continua ligado: o fantasma volta quando o personagem reaparecer (próximo save, hub ou run).
                if (_avatarEco != null) Destroy(_avatarEco.gameObject);
                _avatarEco = null;
                _filaEco.Clear();
                _sessao.DestruirAvatares();
                return;
            }
            // Troca de andar ou de cena destrói o fantasma junto com a cena (o personagem continua): recria.
            if (_ecoAtivo && _avatarEco == null) CriarFantasmaEco(jogador, "recriado depois da troca de cena");
            if (!_hierarquiaRegistrada) RegistrarHierarquia(forcar: false);

            try
            {
                AmostrarEEnviar(jogador);
            }
            catch (Exception e)
            {
                if (_errosAmostra++ < 5) Plugin.Log.LogError($"[Sessão] Erro ao amostrar/enviar o personagem: {e}");
            }
        }

        private int _errosAmostra;

        private void AmostrarEEnviar(PlayerController jogador)
        {
            float agora = Time.unscaledTime;
            bool precisaAmostrar = _ecoAtivo || (_sessao.EmSessao && _sessao.Pares.Count > 0);
            if (precisaAmostrar && agora >= _proximaAmostra)
            {
                _proximaAmostra = agora + IntervaloSnapshot;
                if (_amostrador.TentarAmostrar(jogador, _snapshotLocal))
                {
                    byte[] pacote = _snapshotLocal.Serializar();
                    _bytesUltimo = pacote.Length;
                    if (_sessao.EmSessao) _sessao.EnviarSnapshot(pacote);
                    if (_ecoAtivo) _filaEco.Enqueue(new KeyValuePair<float, byte[]>(agora + AtrasoEco, pacote));
                }
            }
            if (_sessao.EmSessao && agora >= _proximaAparencia)
            {
                _proximaAparencia = agora + IntervaloAparencia;
                _sessao.EnviarAparenciaSeMudou(jogador);
            }

            while (_filaEco.Count > 0 && _filaEco.Peek().Key <= agora)
            {
                byte[] pacote = _filaEco.Dequeue().Value;
                if (_avatarEco != null) _avatarEco.Receber(PlayerSnapshot.Desserializar(pacote));
            }
        }

        private void OnApplicationQuit()
        {
            Desempenho.Resumir("jogo fechado");
            if (_sessao.EmSessao) _sessao.Sair("jogo fechado");
        }

        internal SessaoCoop Sessao => _sessao;
        internal bool EcoAtivo => _ecoAtivo;
        /// <summary>Fantasma do eco (null com o eco desligado): vale como convidado na contagem simulada do estado dos inimigos.</summary>
        internal RemotePlayerAvatar AvatarDoEco => _ecoAtivo ? _avatarEco : null;

        // ---------- Modo eco ----------

        internal void AlternarEco()
        {
            if (_ecoAtivo)
            {
                DesligarEco("tecla " + TeclaEco.Value);
                return;
            }
            PlayerController jogador = JogadorLocal();
            if (jogador == null)
            {
                Avisar("Entre num save (hub ou run) antes de ligar o modo eco.");
                return;
            }
            if (CriarFantasmaEco(jogador, "ligado")) Avisar($"Modo eco ligado ({TeclaEco.Value} ou o menu do coop desligam; continua ligado ao trocar de andar).");
        }

        /// <summary>Cria o fantasma do eco; com erro, desliga o eco (sem tentar de novo a cada quadro).</summary>
        private bool CriarFantasmaEco(PlayerController jogador, string motivo)
        {
            try
            {
                double inicio = Desempenho.Agora();
                _avatarEco = AvatarFactory.Criar(jogador, "Eco");
                Desempenho.SomarDetalhe(Desempenho.Detalhe.CriarAvatar, inicio);
                _avatarEco.DeslocamentoMundo = new Vector3(Mathf.Clamp(DistanciaEco.Value, -60f, 60f), 0f, 0f);
                _ecoAtivo = true;
                _filaEco.Clear();
                Plugin.Log.LogInfo($"[Eco] Fantasma {motivo}.");
                return true;
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"[Eco] Falha ao criar o fantasma: {e}");
                DesligarEco("erro");
                return false;
            }
        }

        private void DesligarEco(string motivo)
        {
            _ecoAtivo = false;
            _filaEco.Clear();
            if (_avatarEco != null)
            {
                Plugin.Log.LogInfo($"[Eco] Desligado ({motivo}). Snapshots recebidos: {_avatarEco.Recebidos}, fora de ordem: {_avatarEco.ForaDeOrdem}.");
                Destroy(_avatarEco.gameObject);
            }
            else Plugin.Log.LogInfo($"[Eco] Desligado ({motivo}), sem fantasma em cena.");
            _avatarEco = null;
        }

        // ---------- Diagnóstico ----------

        private void RegistrarHierarquia(bool forcar)
        {
            PlayerController jogador = JogadorLocal();
            if (jogador == null) return;
            _hierarquiaRegistrada = true;
            try
            {
                string pasta = Path.Combine(Paths.BepInExRootPath, "HellClockCoop");
                Directory.CreateDirectory(pasta);
                string arquivo = Path.Combine(pasta, "hierarquia-jogador.txt");
                if (!forcar && File.Exists(arquivo)) return;
                string texto =
                    $"Hierarquia do jogador — Hell Clock {Application.version} — {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                    $"Animator corpo: {Nome(jogador.Animator)} | chicote: {Nome(jogador.LashAnimator)} | lança: {Nome(jogador.SpearAnimator)}\n" +
                    "(+ ativo, - inativo)\n\n" +
                    AvatarFactory.DescreverHierarquia(jogador.transform);
                File.WriteAllText(arquivo, texto);
                Plugin.Log.LogInfo($"[Diag] Hierarquia do jogador salva em {arquivo}");
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[Diag] Não foi possível salvar a hierarquia: {e.Message}");
            }
        }

        private static string Nome(Animator a) => a == null ? "(nenhum)" : $"{a.name} ({a.runtimeAnimatorController?.name}, {a.layerCount} layers, {a.parameterCount} parâmetros)";

        internal static PlayerController JogadorLocal()
        {
            PlayerController p = ClassSingleton<PlayerManager>.Instance.PlayerController;
            return p != null ? p : null; // comparação da Unity: objeto destruído vira null
        }

        // ---------- Interface ----------

        /// <summary>
        /// Recado que o atualizador (preloader) deixou nesta abertura: versão nova instalada ou atualização recusada.
        /// Lido uma vez e apagado; até a 0.12.0 ficava no painel do canto, desde a 0.13.0 fica no menu do coop (aba Sessão).
        /// </summary>
        private static string LerAvisoDoAtualizador()
        {
            string arquivo = Path.Combine(Path.Combine(Path.Combine(Paths.BepInExRootPath, "HellClockCoop"), "atualizador"), "aviso.txt");
            try
            {
                if (!File.Exists(arquivo)) return null;
                string texto = File.ReadAllText(arquivo).Trim();
                File.Delete(arquivo);
                if (texto.Length > 300) texto = texto.Substring(0, 300);
                return texto.Length > 0 ? texto : null;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[Atualizador] Não deu para ler o aviso da atualização: {e.Message}");
                return null;
            }
        }

        /// <summary>Estado de um aliado em poucas palavras (menu do coop; desde a 0.23.0 o canto não mostra os aliados).</summary>
        internal static string EstadoDoPar(Par p)
        {
            if (!p.HelloRecebido) return "conectando...";
            if (!p.Compativel) return "versão incompatível: " + p.Incompatibilidade;
            if (p.UltimoPacote < 0f) return "aguardando o personagem";
            if (Time.unscaledTime - p.UltimoPacote > 5f) return "sem sinal";
            return p.MesmoAndar ? (p.Morto ? "no mesmo andar (caído)" : "no mesmo andar") : "em outro lugar";
        }

        private void Avisar(string texto)
        {
            _avisos.Add(new KeyValuePair<float, string>(Time.unscaledTime + 6f, texto));
            if (_avisos.Count > 5) _avisos.RemoveAt(0);
            _versaoAvisos++;
        }

        private void OnGUI()
        {
            double inicio = Desempenho.Agora();
            Desempenho.NoLaco = true;
            try
            {
                Interface.MenuCoop.TextoDoGui(Event.current); // 0.26.0: letras do nome da sala (o jogo não tem teclado no Input System)
                DesenharInterface();
            }
            finally
            {
                Desempenho.NoLaco = false;
                Desempenho.Somar(Desempenho.Parte.Gui, inicio); // 0.30.1: separado da Interface do LateUpdate
            }
        }

        /// <summary>
        /// O primeiro texto que o OnGUI desenha no jogo carrega a fonte: 105 ms (0.30.2) a 484 ms (0.30.1) medidos em jogo,
        /// no primeiro aviso do canto (criar o coop, ligar o eco). Feito aqui uma vez, no primeiro desenho do OnGUI, que
        /// acontece na abertura do jogo, antes de existir personagem: mede e desenha transparente os dois estilos do canto.
        /// 0.31.3: a amostra leva o alfabeto inteiro, os números, a pontuação e os acentos. Com a amostra curta de antes, o
        /// primeiro aviso em jogo ainda custava 1,4 a 6 ms: as letras que faltavam eram desenhadas na fonte na hora.
        /// </summary>
        private void PrepararTexto()
        {
            double inicio = Desempenho.Agora();
            Color antes = GUI.color;
            try
            {
                var amostra = new GUIContent("» ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz 0123456789 " +
                                             "ÀÁÂÃÉÊÍÓÔÕÚÜÇ àáâãéêíóôõúüç .,;:!?()[]{}<>\"'/\\|-_+=*&%$#@ · … – — º ª °");
                GUI.color = Color.clear;
                float altura = _estiloCaixa.CalcHeight(amostra, 560f);
                GUI.Box(new Rect(12f, 12f, 560f, altura), amostra, _estiloCaixa);
                GUI.Label(new Rect(12f, 12f, 560f, 24f), amostra, _estiloNome);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[Interface] Não deu para preparar o texto do OnGUI (o primeiro aviso em jogo pode travar um instante): {e.Message}");
            }
            GUI.color = antes;
            Plugin.Log.LogInfo($"[Interface] Texto do OnGUI preparado em {(Desempenho.Agora() - inicio) * 1000.0:0} ms, na abertura do jogo (antes saía no primeiro aviso em jogo).");
        }

        private bool _textoPreparado;

        // 0.31.2: o texto do canto (eco e avisos) só é remontado quando muda. Antes cada chamada do OnGUI (2 ou mais por
        // quadro) criava a lista, as linhas, o texto juntado e o GUIContent, e media a altura de novo: lixo a cada quadro.
        private readonly GUIContent _cantoConteudo = new GUIContent();
        private readonly System.Text.StringBuilder _cantoTexto = new System.Text.StringBuilder(256);
        private float _cantoAltura;
        private int _versaoAvisos, _cantoVersao = -1, _cantoBytes = -1;
        private bool _cantoEco;
        private string _cantoTecla;

        private void AtualizarCanto()
        {
            string tecla = TeclaEco.Value;
            if (_cantoVersao == _versaoAvisos && _cantoEco == _ecoAtivo && (!_ecoAtivo || _cantoBytes == _bytesUltimo)
                && ReferenceEquals(_cantoTecla, tecla)) return;
            _cantoVersao = _versaoAvisos; _cantoEco = _ecoAtivo; _cantoBytes = _bytesUltimo; _cantoTecla = tecla;
            _cantoTexto.Length = 0;
            if (_ecoAtivo) _cantoTexto.Append("Modo eco (").Append(tecla).Append("): ").Append(_bytesUltimo).Append(" bytes por snapshot, 20/s");
            foreach (KeyValuePair<float, string> a in _avisos)
            {
                if (_cantoTexto.Length > 0) _cantoTexto.Append('\n');
                _cantoTexto.Append("» ").Append(a.Value);
            }
            if (_cantoTexto.Length == 0) { _cantoAltura = 0f; _cantoConteudo.text = null; return; }
            _cantoConteudo.text = _cantoTexto.ToString();
            _cantoAltura = _estiloCaixa.CalcHeight(_cantoConteudo, 560f);
        }

        private void DesenharInterface()
        {
            if (_estiloCaixa == null)
            {
                _estiloCaixa = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, fontSize = 14, wordWrap = true };
                // (o setter de GUIStyle.padding foi removido pelo stripping do jogo; ajusta o RectOffset existente)
                _estiloCaixa.padding.left = 8; _estiloCaixa.padding.right = 8;
                _estiloCaixa.padding.top = 6; _estiloCaixa.padding.bottom = 6;
                _estiloNome = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 15, fontStyle = FontStyle.Bold };
            }
            if (!_textoPreparado && Event.current.type == EventType.Repaint)
            {
                _textoPreparado = true;
                PrepararTexto();
            }

            // 0.13.0: sem a dica "F7 abre o menu" (os botões Coop do menu e da pausa a substituem); o recado do atualizador
            // fica no menu do coop. 0.23.0: sem o estado da sessão, os aliados e o balanceamento (estão nas abas Sessão e
            // Ajustes); o canto mostra só o modo eco e os avisos curtos, que somem sozinhos.
            for (int i = _avisos.Count - 1; i >= 0; i--)
            {
                if (_avisos[i].Key < Time.unscaledTime) { _avisos.RemoveAt(i); _versaoAvisos++; }
            }
            AtualizarCanto();

            float yBotao = 12f;
            if (_cantoAltura > 0f)
            {
                GUI.Box(new Rect(12, 12, 560, _cantoAltura), _cantoConteudo, _estiloCaixa);
                yBotao += _cantoAltura + 8f;
            }
            Interface.MenuCoop.DesenharBotaoMenu(yBotao); // só no menu (sem personagem)

            if (MostrarNomes.Value && Camera.main != null)
            {
                foreach (Par p in _sessao.Pares.Values)
                {
                    if (p.Avatar == null || !p.Avatar.gameObject.activeInHierarchy) continue;
                    Vector3 tela = Camera.main.WorldToScreenPoint(p.Avatar.transform.position + Vector3.up * 2.4f);
                    if (tela.z <= 0f) continue;
                    GUI.color = p.Morto ? new Color(1f, 0.45f, 0.45f) : Color.white;
                    GUI.Label(new Rect(tela.x - 100f, Screen.height - tela.y - 12f, 200f, 24f), p.Nome, _estiloNome);
                    GUI.color = Color.white;
                }
            }

            Interface.AliadosNaTela.DesenharReserva(_sessao, _avatarEco, MostrarNomes.Value); // só sem as peças do jogo
            Interface.Marcadores.DesenharReserva(); // idem
            Interface.CaidoNaTela.DesenharReserva(); // só sem a fonte do jogo
            Interface.MenuCoop.Desenhar(this);
            Interface.Novidades.Desenhar();
            Balanceamento.JanelaAceite.Desenhar(); // por último: fica por cima do painel
        }
    }

    /// <summary>Leitura de teclas pelo Input System novo (o jogo usa), com o legado de reserva.</summary>
    internal static class Teclas
    {
        private static readonly Dictionary<string, Key> Cache = new Dictionary<string, Key>();
        private static readonly Dictionary<string, KeyCode> CacheLegado = new Dictionary<string, KeyCode>();
        private static bool _legadoIndisponivel;
        private static int _caminhoInformado; // 1 = Input System, 2 = legado (o jogo lê o teclado pelo Rewired)

        /// <summary>Nomes do Input System que no Input legado (KeyCode) têm outro nome.</summary>
        private static string NomeLegado(string nome)
        {
            switch (nome.ToLowerInvariant())
            {
                case "enter": return "Return";
                case "numpadenter": return "KeypadEnter";
                default:
                    // 0.29.0 (escolha do TP): Digit1 → Alpha1, Numpad1 → Keypad1
                    if (nome.Length == 6 && nome.StartsWith("Digit", StringComparison.OrdinalIgnoreCase)) return "Alpha" + nome[5];
                    if (nome.Length == 7 && nome.StartsWith("Numpad", StringComparison.OrdinalIgnoreCase)) return "Keypad" + nome[6];
                    return nome;
            }
        }

        private static void InformarCaminho(int caminho)
        {
            if (_caminhoInformado == caminho) return;
            _caminhoInformado = caminho;
            Plugin.Log.LogInfo(caminho == 1 ? "[Teclas] Teclado lido pelo Input System." : "[Teclas] Teclado lido pelo Input legado.");
        }

        /// <summary>Mouse0..Mouse4 (esquerdo, direito, meio, voltar, avançar): índice do botão; -1 = não é botão do mouse.</summary>
        private static int BotaoMouse(string nome) =>
            nome.Length == 6 && nome.StartsWith("Mouse", StringComparison.OrdinalIgnoreCase) && nome[5] >= '0' && nome[5] <= '4' ? nome[5] - '0' : -1;

        private static bool MousePressionou(int botao)
        {
            try
            {
                Mouse mouse = Mouse.current;
                if (mouse != null)
                {
                    UnityEngine.InputSystem.Controls.ButtonControl b = botao == 0 ? mouse.leftButton : botao == 1 ? mouse.rightButton
                        : botao == 2 ? mouse.middleButton : botao == 3 ? mouse.backButton : mouse.forwardButton;
                    return b.wasPressedThisFrame;
                }
            }
            catch (Exception) { }
            if (_legadoIndisponivel) return false;
            try { return Input.GetKeyDown(KeyCode.Mouse0 + botao); }
            catch (Exception) { return false; }
        }

        /// <summary>Posição do cursor em pixels (y para cima), pelo Input System ou pelo legado.</summary>
        public static bool PosicaoMouse(out Vector2 posicao)
        {
            posicao = default;
            try
            {
                Mouse mouse = Mouse.current;
                if (mouse != null)
                {
                    posicao = mouse.position.ReadValue();
                    return true;
                }
            }
            catch (Exception) { }
            if (_legadoIndisponivel) return false;
            try
            {
                Vector3 p = Input.mousePosition;
                posicao = new Vector2(p.x, p.y);
                return true;
            }
            catch (Exception) { return false; }
        }

        public static bool Pressionou(string nome)
        {
            if (string.IsNullOrEmpty(nome)) return false;
            int botao = BotaoMouse(nome);
            if (botao >= 0) return MousePressionou(botao); // 0.17.0: o marcador usa o botão do meio
            try
            {
                Keyboard teclado = Keyboard.current;
                if (teclado != null)
                {
                    if (!Cache.TryGetValue(nome, out Key k))
                    {
                        k = Enum.TryParse(nome, true, out Key lida) ? lida : Key.None;
                        Cache[nome] = k;
                        if (k == Key.None) Plugin.Log.LogWarning($"[Teclas] Tecla '{nome}' desconhecida; ajuste no arquivo de configuração.");
                    }
                    InformarCaminho(1);
                    return k != Key.None && teclado[k].wasPressedThisFrame;
                }
            }
            catch (Exception)
            {
                // Input System indisponível: tenta o legado.
            }
            if (_legadoIndisponivel) return false;
            try
            {
                InformarCaminho(2);
                // 0.31.2: o nome vira KeyCode uma vez só. Neste jogo o teclado é lido por aqui (Keyboard.current é nulo), e o
                // NomeLegado + Enum.TryParse a cada tecla e a cada quadro criavam texto e caixas para o coletor de lixo.
                if (!CacheLegado.TryGetValue(nome, out KeyCode codigo))
                {
                    codigo = Enum.TryParse(NomeLegado(nome), true, out KeyCode lido) ? lido : KeyCode.None;
                    CacheLegado[nome] = codigo;
                }
                return codigo != KeyCode.None && Input.GetKeyDown(codigo);
            }
            catch (InvalidOperationException)
            {
                _legadoIndisponivel = true;
                return false;
            }
        }

        /// <summary>Botão do controle pelo Input System, com o Input legado de reserva (o jogo usa o Rewired).</summary>
        public static bool Controle(Func<Gamepad, UnityEngine.InputSystem.Controls.ButtonControl> botao, KeyCode? legado)
        {
            try
            {
                Gamepad controle = Gamepad.current;
                if (controle != null) return botao(controle).wasPressedThisFrame;
            }
            catch (Exception) { }
            if (legado == null || _legadoIndisponivel) return false;
            try { return Input.GetKeyDown(legado.Value); }
            catch (Exception) { return false; }
        }
    }
}

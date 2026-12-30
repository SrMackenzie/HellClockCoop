<p align="center"><img src="assets/cenas/combate.gif" alt="Quatro jogadores contra a mesma horda no Subsolo, cada um com a sua cor de dano" width="100%"></p>

<p align="center">
  <a href="https://store.steampowered.com/app/1782460/Hell_Clock/"><img src="https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1782460/logo.png" alt="Hell Clock" width="320"></a>
</p>

<p align="center">
  <img src="assets/coop.svg" alt="Co-op: mod de fã, 2 a 4 jogadores, mesma run, cada um no seu save" width="100%">
</p>

<p align="center"><b>Português (Brasil)</b> · <a href="README.en.md">English</a></p>

<p align="center">
  <img alt="Versão" src="https://img.shields.io/github/v/release/SrMackenzie/HellClockCoop?label=vers%C3%A3o&color=e0763a&style=for-the-badge&labelColor=1c0f0b">
  <img alt="Status" src="https://img.shields.io/badge/status-alpha%20jog%C3%A1vel-8a2418?style=for-the-badge&labelColor=1c0f0b">
  <img alt="Hell Clock" src="https://img.shields.io/badge/Hell%20Clock-2.1.1.1-f2b04a?style=for-the-badge&labelColor=1c0f0b">
  <img alt="Jogadores" src="https://img.shields.io/badge/jogadores-2%20a%204-5fe08a?style=for-the-badge&labelColor=1c0f0b">
</p>

<p align="center">
  <b>Jogue Hell Clock com os amigos.</b> Mesma run, mesmos inimigos, as skills de todos na tela,<br>
  e cada um com a própria progressão, no próprio save.
</p>

<p align="center">
  <a href="https://github.com/SrMackenzie/HellClockCoop/releases/latest"><img alt="Baixar a última versão" src="assets/baixar.svg" width="260"></a><br>
  <sub>Baixe o <code>HellClockCoop-v&lt;versão&gt;.zip</code> e siga a <a href="#-instalação">instalação</a>. Depois disso, o mod se atualiza sozinho.</sub>
</p>

<p align="center">
  <a href="#-o-que-ele-faz">O que ele faz</a> ·
  <a href="#-instalação">Instalação</a> ·
  <a href="#-como-jogar">Como jogar</a> ·
  <a href="#%EF%B8%8F-dificuldade">Dificuldade</a> ·
  <a href="#-ajude-a-calibrar-o-balanceamento">Ajude</a> ·
  <a href="#-progresso">Progresso</a> ·
  <a href="#%EF%B8%8F-como-funciona">Como funciona</a>
</p>

---

> [!IMPORTANT]
> **Mod de fã, gratuito e sem fins lucrativos.** Não é feito nem apoiado pela Rogue Snail. O download tem só o código do
> mod e o carregador BepInEx, sem nenhum arquivo do jogo. Cada pessoa precisa ter o próprio Hell Clock na Steam.

## 🩸 O jogo

**[Hell Clock](https://store.steampowered.com/app/1782460/Hell_Clock/)** é um ARPG roguelike brasileiro da **Rogue Snail**. Pajeú desce ao Purgatório durante a Guerra de
Canudos, e o relógio do inferno não para. O jogo foi feito para uma pessoa só. Este mod leva até três amigos junto.

<p align="center"><img src="assets/cenas/grupo.webp" alt="Grupo de quatro jogadores, cada um com o próprio equipamento" width="100%"></p>

## 🔥 O que ele faz

Os itens com 🧪 já estão no mod e ainda precisam ser confirmados no jogo com dois PCs.

<table>
<tr>
<td width="50%" valign="top">
<img src="assets/cenas/chefe.gif" alt="Três jogadores contra o Corta-Cabeças, com o painel de grupo à esquerda" width="100%">

**⚔️ Uma luta só, para todo mundo**

Os mesmos inimigos, afixos de elite, vida e mortes para o grupo inteiro. Você vê as skills dos aliados e os números de dano na cor de cada um. 🧪 Os chefes têm barra de vida e tomam dano de todos.

</td>
<td width="50%" valign="top">
<img src="assets/cenas/reanimar.gif" alt="Um jogador para ao lado do aliado caído, o anel enche e o aliado levanta" width="100%">

**🤝 Caído, não morto 🧪**

Fique parado ao lado do aliado caído e ele levanta com 30% da vida. Ninguém foi? Ele volta no próximo andar com metade da vida. A run só acaba quando todos caem.

</td>
</tr>
<tr>
<td width="50%" valign="top">
<img src="assets/cenas/teleporte.gif" alt="Um jogador canaliza, some num raio de luz e reaparece ao lado do aliado" width="100%">

**⚡ Teleporte até o aliado 🧪**

Aperte <kbd>T</kbd> fora de combate, canalize por 2 segundos e apareça ao lado do amigo. A recarga é de 60 segundos.

</td>
<td width="50%" valign="top">
<img src="assets/cenas/marcador.gif" alt="Um jogador marca um baú no chão e os outros correm até ele" width="100%">

**📍 Marcador no chão 🧪**

O botão do meio do mouse (<kbd>R3</kbd> no controle) marca um ponto que o grupo todo vê por 5 segundos, com o seu nome e a sua cor.

</td>
</tr>
</table>

<sub>Cenas renderizadas fora do jogo com os modelos, as animações e os cenários do próprio Hell Clock, para ilustrar o mod. Não são capturas de tela, e os ícones de skill, os nomes e os números são exemplos. As telas do menu, abaixo, foram recriadas a partir do código do mod, com as peças da interface do jogo.</sub>

### 🎛️ O menu do coop

Abre dentro do jogo com <kbd>F7</kbd> e é montado com as peças da própria tela de Opções, então parece parte do Hell Clock.

**Ache um grupo 🧪** · A aba **Salas** mostra as salas públicas com o host, onde a run está, o nível do host e as vagas. Escolha uma e aperte Enter para entrar, até com a run em andamento. As salas em que você não pode entrar ficam apagadas, com o motivo.

<p align="center"><img src="assets/cenas/salas.gif" alt="Percorrendo a lista de salas, escolhendo uma e entrando na sessão com os outros jogadores" width="85%"></p>

**Seus ajustes** · A aba **Ajustes** controla o que você vê e ouve dos aliados: nomes, barra de vida, seta fora da tela, tamanho e opacidade dos números de dano, e volume das skills.

<p align="center"><img src="assets/cenas/ajustes.webp" alt="Aba Ajustes aberta no meio de uma luta, com interruptores e barras para nomes, dano e sons dos aliados" width="100%"></p>

<details>
<summary><b>A aba Sessão, como o host vê</b></summary>

Na aba **Sessão** você convida amigos, expulsa jogadores, muda o nome da sala, deixa a sala pública ou privada e sai do coop.

<p align="center"><img src="assets/cenas/sessao.webp" alt="Aba Sessão com convite, aliados, sala pública, nome da sala, sair e modo eco" width="85%"></p>
</details>

### Mais detalhes

<details>
<summary><b>👥 Entrar: convite da Steam e salas públicas</b></summary>

- **Convite pela Steam**, pelo overlay ou pelo "Entrar no jogo" no perfil do amigo. Com o jogo fechado, ele abre e entra sozinho.
- 🧪 **Lista de salas**: o coop nasce como sala pública e aparece na aba **Salas** de quem tem a mesma versão do mod, com o lugar da run, o nível do host e as vagas. Dá para entrar com a run em andamento, ou deixar a sala só para amigos.
- 🧪 **Versão e DLC conferidas** na entrada. Com e sem a DLC Cursed War vocês jogam juntos os atos 1 a 3 e a Ascensão. O Ato 4 é só para quem tem a DLC.
- **Atualização automática**: o mod baixa as versões novas assinadas pelo autor, confere cada arquivo e volta atrás se algo falhar.
</details>

<details>
<summary><b>🗺️ A mesma run</b></summary>

- Quando o host entra numa run, os convidados vão junto, para o **mesmo andar, mapa e ponto de spawn**.
- **Um só Hell Clock**: o tempo ganho por qualquer um vale para todos.
- 🧪 Quem entra no meio da run cai no andar do host.
- 🧪 **Barreiras de sangue** fecham para o grupo todo, e quem está longe é levado para perto do host.
- 🧪 **Baús, vasos, santuários e totens** iguais para todos.
- Com alguém no coop, inventário, mapa e menus **não pausam** o jogo.
</details>

<details>
<summary><b>🎛️ Painel de grupo e menu do coop</b></summary>

- 🧪 **Painel de grupo** à esquerda: vida, convicção, skills equipadas e até 4 buffs e debuffs de cada um. A coroa marca o host.
- 🧪 **Aliados na tela**: nome e barra de vida sobre a cabeça, seta verde no minimapa e uma seta na borda para quem está fora da tela.
- 🧪 **Menu do coop** dentro do jogo (<kbd>F7</kbd>), com as abas **Sessão**, **Salas**, **Ajustes** e **Novidades**.
- 🧪 **Sons das skills e dos golpes** dos aliados, com volume próprio.
- **Modo eco** (<kbd>F8</kbd>): um fantasma seu repete tudo com 1 segundo de atraso, para testar o mod sem amigo.
</details>

<details>
<summary><b>🛡️ Seguro com desconhecidos, e o progresso é seu</b></summary>

- O mod **nunca escreve no save de outro jogador** e faz backup do seu toda vez que o jogo abre.
- Loot, ouro, XP, relíquias e Bênçãos ficam **no save de cada um**.
- 🧪 **Trava de progresso**: você só acompanha a run até masmorras e andares a que já chegou no próprio save.
- 🧪 **Bloquear jogador** pela aba Sessão ou Salas: as salas dele somem da sua lista, e ele é expulso sempre que tentar entrar na sua.
- 🧪 Tetos para tempo ganho, inimigos e baús por andar, conferidos com os dados do próprio jogo.
</details>

## 📦 Instalação

1. Baixe o `HellClockCoop-v<versão>.zip` da **[última release](https://github.com/SrMackenzie/HellClockCoop/releases/latest)** (seção *Assets*).
2. Na Steam, clique com o botão direito em **Hell Clock → Gerenciar → Procurar arquivos locais**.
3. Extraia **todo** o conteúdo do zip **dentro dessa pasta**, ao lado do `Hell Clock.exe`, substituindo os arquivos.
4. Abra o jogo pela Steam. O botão **Coop** aparece no canto superior direito da tela de saves.

> [!TIP]
> Todos precisam da **mesma versão**. O mod se atualiza ao abrir o jogo, então fechar e abrir de novo costuma resolver.

<details>
<summary><b>O que o zip instala</b></summary>

| Caminho | O que é |
|---|---|
| `winhttp.dll`, `doorstop_config.ini` | Carregador do BepInEx (UnityDoorstop) |
| `BepInEx/core` | BepInEx 5.4.23.6 + HarmonyX |
| `BepInEx/unstripped_corlib` | Bibliotecas base completas do Mono para Windows (o jogo vem com versões reduzidas) |
| `BepInEx/plugins/HellClockCoop/HellClockCoop.dll` | O mod |
| `BepInEx/patchers/HellClockCoop.Atualizador.dll` | Atualizador automático (roda antes do jogo carregar o mod) |

Licenças de terceiros: `BepInEx/plugins/HellClockCoop/LICENCAS.txt`.
</details>

<details>
<summary><b>Como funciona a atualização automática, e como desligar</b></summary>

Ao abrir o jogo, o mod procura a versão nova na [página de releases](https://github.com/SrMackenzie/HellClockCoop/releases) e instala sem perguntar. Só aceita
arquivos assinados pelo autor e só troca a pasta do mod e o próprio atualizador. Sem internet, ou se o GitHub demorar mais
de uns 5 segundos, o jogo abre com a versão que você já tem. O GitHub vê o seu IP e a versão do mod, como em qualquer
download.

Para desligar, use `VerificarAoIniciar = false` na seção `[Atualizacao]` de
`BepInEx\config\br.srmackenzie.hellclockcoop.cfg`.
</details>

<details>
<summary><b>Desinstalar</b></summary>

- **Desativar sem apagar:** renomeie `winhttp.dll` para `winhttp.dll.off`.
- **Remover:** apague `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` e a pasta `BepInEx`
  (copie antes os backups de save, se quiser).
- "Verificar integridade dos arquivos" na Steam **não** remove o mod (ele só adiciona arquivos).
</details>

## 🎮 Como jogar

O overlay da Steam precisa estar ligado (*Steam → Configurações → No jogo*).

- **Host:** entre num save, aperte <kbd>F7</kbd> e escolha **Criar coop e convidar amigos**.
- **Convidado:** aceite o convite da Steam ou escolha uma sala na aba **Salas**.
- Quando o host entra numa run, todos vão junto.

| Teclado e mouse | Controle | Ação |
|:-:|:-:|---|
| <kbd>F7</kbd> | <kbd>View</kbd> | Menu do coop |
| <kbd>T</kbd> | <kbd>D-pad ←</kbd> | Teleporte até o aliado. Com dois ou mais aliados, aperte 1, 2 ou 3 para escolher |
| Botão do meio do mouse | <kbd>R3</kbd> | Marcar um ponto no chão |
| <kbd>F8</kbd> | | Modo eco, para testar sem amigo |
| <kbd>F10</kbd> | | Novidades das últimas versões |
| <kbd>F9</kbd> | | Salvar diagnóstico |

<details>
<summary><b>Regras do coop nesta versão</b></summary>

- Portais, início e abandono de run são do host. Para sair sozinho, abra o menu do coop, escolha **Sair do coop** e depois use o menu do jogo.
- Cada queda tira 10 segundos do Hell Clock.
- Reanimar leva 3 segundos, depois 6 e 9 na segunda e na terceira vez do mesmo andar. Golpe recebido atrasa. Andar ou usar skill zera.
- Com o host caído, o portal de um convidado leva o grupo.
- O jogo continua rodando com o menu do coop aberto, então abra longe dos inimigos.
</details>

## ⚖️ Dificuldade

O coop deve ser **um pouco mais difícil que o solo**: nem passeio, nem parede. Quanto mais gente, mais inimigos, mais vida
eles têm e mais apertado fica o relógio.

<p align="center"><img src="assets/cenas/dificuldade.webp" alt="Quantidade de inimigos, vida dos inimigos e tempo ganho com 1, 2, 3 e 4 jogadores" width="100%"></p>

<p align="center"><sub>Quantidade de inimigos · vida dos inimigos · tempo ganho no Hell Clock, com 1, 2, 3 e 4 jogadores</sub></p>

<details>
<summary><b>Todos os valores</b></summary>

| | 2 jogadores | 3 jogadores | 4 jogadores |
|---|:-:|:-:|:-:|
| Vida dos inimigos | ×1,7 | ×2,4 | ×3,1 |
| Vida dos chefes | ×1,8 | ×2,6 | ×3,4 |
| Dano dos inimigos | ×1,1 | ×1,2 | ×1,3 |
| Quantidade de inimigos | ×1,2 | ×1,4 | ×1,6 |
| Tempo ganho no Hell Clock | ×0,55 | ×0,40 | ×0,32 |
| XP, ouro, Soulstones e moedas de cada drop | ×0,83 | ×0,71 | ×0,63 |
| Equipamento | sem redução | sem redução | sem redução |

São valores iniciais, a calibrar com os dados das runs. Como há mais inimigos por andar, o XP e o ouro de cada jogador
ficam perto do solo (0,83 × 1,2 ≈ 1,0). O equipamento passa do solo de propósito: é o prêmio de jogar junto. Os valores
são fixos no mod, e nenhum jogador muda, nem o host.
</details>

## 🙏 Ajude a calibrar o balanceamento

Acertar a dificuldade para 2, 3 e 4 jogadores exige runs de muita gente. Se você joga com o mod, pode ajudar:

1. **Aceite o envio dos resumos.** Uma janela pergunta na primeira vez: clique em **Enviar resumos**.
2. **Jogue também sozinho.** As runs solo são a base de comparação.
3. **Conte como foi.** Abra uma [issue](https://github.com/SrMackenzie/HellClockCoop/issues) com o número de jogadores, a dificuldade e o andar.

<details>
<summary><b>O que é enviado, e como apagar (LGPD)</b></summary>

O envio é opcional e pode ser desligado a qualquer momento (`EnviarResumoAnonimo`, na seção `[Metricas]` do arquivo de
configuração). O resumo tem só dados da run: tempo e inimigos por andar, dano, mortes, quedas e reanimações, nível,
dificuldade, resultado, versões, data e hora. Leva também um id aleatório da instalação. **Não tem nome, SteamID, arquivos
nem log.**

Os resumos vão para um banco Firestore exclusivo do mod, e as [regras](docs/firebase/firestore.rules) só permitem criar:
ninguém lê pela internet. O Google recebe o seu IP no envio, como em qualquer conexão, mas ele não fica gravado no resumo.
Os resumos são guardados até o fim da calibragem e depois apagados. Para apagar os seus antes disso, abra uma
[issue](https://github.com/SrMackenzie/HellClockCoop/issues) com o conteúdo de `BepInEx/HellClockCoop/instalacao.txt`.
</details>

## 📈 Progresso

<p align="center"><img src="assets/progresso.svg" alt="Progresso por fase" width="880"></p>

Uma fase só conta como concluída depois de confirmada no jogo com dois PCs. O plano completo está no
**[ROADMAP](ROADMAP.md)**, e as versões no **[CHANGELOG](CHANGELOG.md)**.

## ⚙️ Como funciona

O mod roda dentro de cada jogo, via **BepInEx 5**, e altera o comportamento com patches **HarmonyX**. A rede usa o
Steamworks que o próprio jogo já traz (lobbies + *SteamNetworkingMessages*, com relay da Steam). Cada máquina tem
**um único jogador de verdade**; os aliados são avatares.

```mermaid
flowchart LR
    subgraph H["🖥️ Host"]
        HJ["Jogador local"]
        HR["Run, andar, Hell Clock<br/>inimigos com IA"]
        HA["Avatares dos aliados<br/>(alvos dos inimigos)"]
    end
    subgraph C["🖥️ Convidado"]
        CJ["Jogador local"]
        CR["Run seguindo o host<br/>réplicas sem IA"]
        CA["Avatar do host"]
    end
    HR -- "plano do andar · timer · spawn/morte/estado dos inimigos · skills dos inimigos" --> CR
    CJ -- "golpes nas réplicas" --> HR
    HJ <-- "snapshots 20 Hz · efeitos das skills · números de dano" --> CJ
    HJ -. desenha .-> CA
    CJ -. desenha .-> HA
```

| Quem decide | O quê |
|---|---|
| **Host** | Andar sorteado, spawn, Hell Clock, inimigos (IA, vida, morte), baús, fim da run |
| **Cada jogador** | O próprio personagem, o próprio cálculo de dano, o dano que recebe, loot, XP e save |

<details>
<summary><b>Detalhes técnicos</b></summary>

- **Managed stripping:** o `mscorlib` do jogo vem reduzido e o BepInEx não sobe com ele. O pacote usa as bibliotecas
  base completas do Mono para Windows em `BepInEx\unstripped_corlib` (`dll_search_path_override` no Doorstop).
  O build compila contra as DLLs do próprio jogo, e `tools/refcheck` garante que nenhuma API removida é usada.
- **Avatar:** clone do personagem com toda a lógica removida (ficam malhas, Animator, panos MagicaCloth e a seta do
  minimapa). Animação sincronizada por estado de cada layer, peso, parâmetros e rotação dos ossos do tronco.
- **Inimigos:** o host numera cada inimigo e manda definição, tipo e afixos já sorteados; o convidado cria a réplica
  pelo próprio `EnemyManager`, sem IA. Golpes do convidado viram relatos ao host; a morte vem do host e dispara o
  loot local de cada um. Quando um inimigo usa uma skill, a réplica repete a skill no convidado — se o alvo é ele,
  o dano é calculado no jogo dele, com as defesas dele. Os ajustes que o jogo faz logo depois do spawn (invocação sem
  loot, multiplicador de XP das ondas de sobrevivência, tesouro próprio da sobrevivência e das temporadas) vão junto
  para a réplica.
- **Skills:** todo efeito nasce em `GameplayFx.CreateFx` a partir de um prefab do Addressables, com o mesmo GUID nos
  dois jogos. Quem recebe instancia uma cópia só visual (sem scripts, colisores ou som) presa ao avatar, ao inimigo
  ou solta no mundo, com posição e partes internas transmitidas.
- **Segurança:** todo alvo de patch é validado ao iniciar; se algum sumir numa atualização do jogo, nada é patcheado.
- **Atualizador:** preloader patcher do BepInEx que, antes de o plugin carregar, baixa pela WinHTTP do Windows o
  manifesto da última release, confere a assinatura RSA do autor e o SHA-256 de cada arquivo e troca só
  `BepInEx\plugins\HellClockCoop\` e o próprio atualizador (guardando os arquivos substituídos e voltando atrás se a
  conferência da instalação falhar).

A documentação completa, com cada patch, mensagem e decisão, está em
**[`docs/ARQUITETURA.md`](docs/ARQUITETURA.md)**.
</details>

## 🛠️ Para desenvolvedores

C# em .NET Framework 4.x, BepInEx 5.4.23.6, HarmonyX, Unity 6000.0.60f1 (Mono). Código, comentários e documentação em português.

<details>
<summary><b>Compilar, testar e empacotar</b></summary>

```bash
# compilar o plugin e o atualizador (.NET SDK 10, sem NuGet)
scripts/build.sh "<jogo>/Hell Clock_Data/Managed" "<BepInEx>/BepInEx/core"

# testes
dotnet run --project tools/codectest -c Release -p:HellClockManaged="<jogo>/Hell Clock_Data/Managed" -- build/HellClockCoop.dll  # mensagens
dotnet run --project tools/refcheck -c Release -- "<jogo>/Hell Clock_Data/Managed" build/HellClockCoop.dll  # APIs removidas pelo stripping
dotnet run --project tools/refcheck -c Release -- "<jogo>/BepInEx/unstripped_corlib" build/HellClockCoop.Atualizador.dll
dotnet run --project tools/atualizadortest -c Release   # assinatura, manifesto e troca de arquivos do atualizador

# zip para os jogadores + pasta da release (manifesto assinado com a chave privada local, fora do repositório)
python3 scripts/empacotar.py --bepinex BepInEx_win_x64_5.4.23.6.zip --corlib <swyf-modding/Setup>/vendor/corlib

# progresso (README + ROADMAP) a partir de docs/roadmap.json
python3 scripts/gerar-progresso.py
```
</details>

<details>
<summary><b>Estrutura do repositório</b></summary>

```
src/HellClockCoop/
├── Plugin.cs, PatchTargets.cs      entrada do BepInEx, versão, catálogo de alvos de patch
├── CoopRuntime.cs                  laço principal, teclas, interface, modo eco
├── Net/                            Steam (lobby, P2P), protocolo e mensagens
├── Avatar/                         clone do jogador, animação, aparência
├── Fase2/                          run compartilhada
└── Fase3/                          inimigos, alvos, efeitos, dano, baús e quebráveis
src/HellClockCoop.Atualizador/      atualizador automático (preloader patcher, WinHTTP, manifesto assinado)
tools/codectest, tools/refcheck,
tools/atualizadortest               testes
tools/assinar                       chave e assinatura do manifesto da release
scripts/                            build, empacotamento, progresso
dist-template/                      LEIA-ME e licenças que vão no zip
docs/                               arquitetura, desenvolvimento, roadmap.json
```
</details>

Veja **[CONTRIBUTING.md](CONTRIBUTING.md)** para as regras do projeto e **[docs/DESENVOLVIMENTO.md](docs/DESENVOLVIMENTO.md)** para o ambiente.

## 🧭 Projeto irmão

**[Hell Clock: Leitor de Save e Montador de Builds](https://claude.ai/artifact/VUQi2ne8Ho6CN3ixZwLCUK)**, também de
SrMackenzie. Lê o save, mostra presets, relicário e dano por skill de cada run, e monta builds.

## 🤝 Créditos

- **Autor:** [SrMackenzie](https://github.com/SrMackenzie) · **Testes:** amigos testadores
- **Hell Clock** © Rogue Snail, publicado pela Mad Mushroom. [Jogue o original na Steam](https://store.steampowered.com/app/1782460/Hell_Clock/).
- [BepInEx](https://github.com/BepInEx/BepInEx) (LGPL-2.1) · [HarmonyX](https://github.com/BepInEx/HarmonyX) (MIT) · [UnityDoorstop](https://github.com/NeighTools/UnityDoorstop) (LGPL-2.1) · bibliotecas do Mono (MIT) via [swyf-modding/Setup](https://github.com/swyf-modding/Setup) · [ILSpy](https://github.com/icsharpcode/ILSpy) (MIT), usado só localmente para estudo

## 📜 Licença

O código do mod está sob a **[licença MIT](LICENSE)** © 2026 SrMackenzie. Hell Clock, seus nomes, arte e conteúdo pertencem à
Rogue Snail e **não** fazem parte desta licença. Isso inclui as cenas de [`assets/cenas`](assets/cenas), renderizadas com os
modelos do jogo só para apresentar o mod. Se o estúdio pedir, elas saem.

<p align="center"><sub>Feito com ⏳ e 🔥 por SrMackenzie · só cooperativo: o mod não mexe em placares nem recursos online do jogo.</sub></p>

using System; using System.Collections.Generic; using System.Diagnostics; using System.Linq; using System.Reflection; using System.Threading.Tasks;
// Fuzz dos decodificadores de rede: pacotes vindos de desconhecidos (sala pública) não podem travar nem estourar memória.
// Para cada tipo com Desserializar(byte[]): bytes aleatórios, cortes e bits trocados de um pacote válido.
// Exceção comum (fim do pacote, índice) é esperada: o SteamTransporte.Entregar descarta a mensagem e segue.
var pastas = args.Skip(2).ToArray(); // pastas para achar as DLLs do jogo e do BepInEx (Managed, BepInEx/core)
AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
{
    string nome = new AssemblyName(e.Name).Name + ".dll";
    foreach (var d in pastas) { var c = System.IO.Path.Combine(d, nome); if (System.IO.File.Exists(c)) return Assembly.LoadFrom(c); }
    return null;
};
var asm = Assembly.LoadFrom(args.Length > 0 ? args[0] : "../../build/HellClockCoop.dll");
Type[] todos; try { todos = asm.GetTypes(); } catch (ReflectionTypeLoadException e) { todos = e.Types.Where(x => x != null).ToArray(); }
var rnd = new Random(12345);
int iter = args.Length > 1 ? int.Parse(args[1]) : 4000;
var esperadas = new HashSet<string> { "EndOfStreamException", "IndexOutOfRangeException", "ArgumentOutOfRangeException",
    "ArgumentException", "OverflowException", "FormatException", "DecoderFallbackException", "InvalidDataException", "IOException" };
int problemas = 0, tipos = 0;
foreach (var t in todos.OrderBy(x => x.FullName))
{
    var m = t.GetMethod("Desserializar", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static, null, new[] { typeof(byte[]) }, null);
    if (m == null) continue;
    tipos++;
    // pacote válido de base: instância padrão serializada (quando dá)
    byte[] baseValida = null;
    try { var o = Activator.CreateInstance(t); var s = t.GetMethod("Serializar", Type.EmptyTypes); if (s != null) baseValida = (byte[])s.Invoke(o, null); } catch { }
    var contagem = new Dictionary<string, int>(); double piorMs = 0; int ok = 0;
    for (int k = 0; k < iter; k++)
    {
        byte[] p;
        int modo = k % 4;
        if (baseValida != null && modo == 0) { p = baseValida.Take(rnd.Next(baseValida.Length + 1)).ToArray(); }
        else if (baseValida != null && modo == 1) { p = (byte[])baseValida.Clone(); for (int j = 0; j < 1 + rnd.Next(4); j++) if (p.Length > 0) p[rnd.Next(p.Length)] = (byte)rnd.Next(256); }
        else if (baseValida != null && modo == 2) { p = baseValida.Concat(Enumerable.Range(0, rnd.Next(40)).Select(_ => (byte)rnd.Next(256))).ToArray(); if (p.Length > 1) p[1 + rnd.Next(p.Length - 1)] = 0xFF; }
        else { p = new byte[rnd.Next(1, 96)]; rnd.NextBytes(p); if (baseValida != null && baseValida.Length > 0) p[0] = baseValida[0]; }
        var sw = Stopwatch.StartNew();
        var tarefa = Task.Run(() => { try { m.Invoke(null, new object[] { p }); return "ok"; } catch (TargetInvocationException e) { return e.InnerException.GetType().Name + "|" + e.InnerException.Message; } });
        if (!tarefa.Wait(2000)) { Console.WriteLine($"TRAVOU  {t.Name}: pacote de {p.Length} bytes passou de 2 s ({BitConverter.ToString(p.Take(24).ToArray())})"); problemas++; break; }
        double ms = sw.Elapsed.TotalMilliseconds; if (ms > piorMs) piorMs = ms;
        string r = tarefa.Result; string nome = r.Split('|')[0];
        if (nome == "ok") ok++;
        contagem[nome] = contagem.GetValueOrDefault(nome) + 1;
        if (nome != "ok" && !esperadas.Contains(nome) && contagem[nome] == 1) Console.WriteLine($"   inesperada em {t.Name}: {r} ({p.Length} bytes)");
    }
    bool ruim = contagem.Keys.Any(n => n != "ok" && !esperadas.Contains(n)) || piorMs > 200;
    if (ruim) problemas++;
    Console.WriteLine($"{(ruim ? "ATENÇÃO" : "OK     ")} {t.Name,-22} base {(baseValida == null ? "-" : baseValida.Length + "B"),5}  aceitos {ok,5}/{iter}  pior {piorMs,6:0.0} ms  " +
        string.Join(", ", contagem.Where(c => c.Key != "ok").OrderByDescending(c => c.Value).Select(c => $"{c.Key}×{c.Value}")));
}
Console.WriteLine($"\n{tipos} decodificadores, {problemas} com problema.");
return problemas == 0 ? 0 : 1;

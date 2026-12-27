using System; using System.Collections.Generic; using System.Diagnostics; using System.Linq; using System.Threading.Tasks; using Scorched;
// computer against computer: dotnet run -c Release -- pairs [games per pair] | maps | time
static class Program
{
    static (int win, float min, Sim s) Play(MapDef m, Seat[] seats, uint seed, float cap = 2700) { var S = new Sim(m, seats, seed); var a = seats.Select((q, i) => new AI(S, i, 270)).ToArray(); while (S.winner < 0 && S.t < cap) { S.Step(); foreach (var x in a) x.Step(); S.ev.Clear(); } return (S.winner, S.t / 60, S); }
    static void Main(string[] A)
    {
        var K = Data.Nats.Select(q => q.id).ToArray(); string mode = A.Length > 0 ? A[0] : "pairs"; int n = A.Length > 1 ? int.Parse(A[1]) : 2; uint sd = A.Length > 2 ? uint.Parse(A[2]) : 31;
        if (mode == "maps")
            foreach (var m in MapDef.All) { var sw = Stopwatch.StartNew(); var seats = Enumerable.Range(0, m.Players).Select(i => new Seat { nat = K[i % 7], team = n == 1 ? i : i % 2 == 0 ? 0 : 1 }).ToArray(); var (w, t, s) = Play(m, seats, sd); Console.WriteLine($"{m.id,-7} N{m.N} players {m.Players} winner team {w} {t:0.0} min, {sw.ElapsedMilliseconds / Math.Max(1, s.tick):0} ms/step avg {sw.Elapsed.TotalMilliseconds / s.tick:0.00}, units {s.units.Count}, made {string.Join(" ", s.P.Select(p => p.made + "/" + p.rank + (p.dead ? "x" : "")))}, houses {s.blds.Count(b => b.d.neutral && b.inside != null)}, ups {string.Join(",", s.P.Select(p => p.ups.Count))}"); }
        else
        {
            var jobs = new List<(string, string, uint)>(); uint c = 0; for (int i = 0; i < 7; i++) for (int j = i + 1; j < 7; j++) for (int g = 0; g < n; g++) jobs.Add((g % 2 == 0 ? K[i] : K[j], g % 2 == 0 ? K[j] : K[i], sd + c++ * 17)); var W = K.ToDictionary(k => k, k => new int[2]); var T = new List<float>(); var L = new object(); var map = MapDef.Of(A.Length > 3 ? A[3] : "basin");
            Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = 2 }, q => { var (w, t, _) = Play(map, new[] { new Seat { nat = q.Item1, team = 0 }, new Seat { nat = q.Item2, team = 1 } }, q.Item3); lock (L) { T.Add(t); W[q.Item1][1]++; W[q.Item2][1]++; if (w == 0) W[q.Item1][0]++; if (w == 1) W[q.Item2][0]++; } });
            T.Sort(); Console.WriteLine(string.Join("  ", K.Select(k => $"{k} {100 * W[k][0] / Math.Max(1, W[k][1])}%")) + $" | n {T.Count} min {T[0]:0.0} median {T[T.Count / 2]:0.0} max {T[^1]:0.0}");
        }
    }
}

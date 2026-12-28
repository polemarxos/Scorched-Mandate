using System; using System.Collections.Generic; using System.Diagnostics; using System.Linq; using System.Threading.Tasks; using Scorched;
// computer against computer: dotnet run -c Release -- pairs [games per pair] | maps | time
static class Program
{
    static (int win, float min, Sim s) Play(MapDef m, Seat[] seats, uint seed, float cap = 2700) { var S = new Sim(m, seats, seed); var a = seats.Select((q, i) => new AI(S, i, 270)).ToArray(); while (S.winner < 0 && S.t < cap) { S.Step(); foreach (var x in a) x.Step(); S.ev.Clear(); } return (S.winner, S.t / 60, S); }
    static void Main(string[] A)
    {
        var K = Data.Nats.Select(q => q.id).ToArray(); string mode = A.Length > 0 ? A[0] : "pairs"; int n = A.Length > 1 ? int.Parse(A[1]) : 2; uint sd = A.Length > 2 ? uint.Parse(A[2]) : 31;
        if (mode == "air")
        {
            foreach (float bx in new[] { 90f, 30f })
            {
                var S = new Sim(MapDef.Of("basin"), new[] { new Seat { nat = "us", team = 0 }, new Seat { nat = "gr", team = 1 } }, 5); foreach (var q in S.blds) q.hp = q.mhp; Ent b = null; for (int r = 0; r < 60 && b == null; r++) b = S.AddB("iair", 0, bx + r % 8 * 2, 120 - r / 8 * 3, true); Console.WriteLine($"field {b?.x} {b?.z}"); var J = new List<Ent>(); for (int i = 0; i < 4; i++) { var u = S.AddU("jet", 0, 0, 0); S.PadT(u, b); J.Add(u); } var tg = S.blds.First(q => q.pl == 1 && q.k == "ihq"); S.P[0].seen.AsSpan().Fill(1); S.Attack(0, J.Select(u => u.id).ToArray(), tg.id); var log = new string[4]; float min = 99; for (int i = 0; i < 15 * 120; i++) { S.Step(); S.ev.Clear(); for (int j = 0; j < 4; j++) { var u = J[j]; string st = u.air + "/" + u.gp; if (log[j] == null || !log[j].EndsWith(st)) log[j] += $" {S.t:0.0}:{st}"; for (int k = 0; k < j; k++) if (u.air == 0 && J[k].air == 0) min = Math.Min(min, MathF.Sqrt((u.x - J[k].x) * (u.x - J[k].x) + (u.z - J[k].z) * (u.z - J[k].z))); } } foreach (var l in log) Console.WriteLine(l); Console.WriteLine($"closest on the ground {min:0.0}, ammo {string.Join(",", J.Select(u => u.ammo))}, target {tg.hp:0}/{tg.mhp:0}, enemies saw hp {string.Join(",", J.Select(u => u.hp.ToString("0")))}");
            }
        }
        else if (mode == "maps")
            foreach (var m in A.Length > 3 ? MapDef.All.Where(q => A.Length < 5 || A[4] == q.id).Select(q => MapDef.Of(q.id + "_xl")) : MapDef.All) { var sw = Stopwatch.StartNew(); var seats = Enumerable.Range(0, m.Players).Select(i => new Seat { nat = K[i % 7], team = n == 1 ? i : i % 2 == 0 ? 0 : 1 }).ToArray(); var (w, t, s) = Play(m, seats, sd); Console.WriteLine($"{m.id,-7} N{m.N} players {m.Players} winner team {w} {t:0.0} min, {sw.ElapsedMilliseconds / Math.Max(1, s.tick):0} ms/step avg {sw.Elapsed.TotalMilliseconds / s.tick:0.00}, units {s.units.Count}, made {string.Join(" ", s.P.Select(p => p.made + "/" + p.rank + (p.dead ? "x" : "")))}, houses {s.blds.Count(b => b.d.neutral && b.inside != null)}, ups {string.Join(",", s.P.Select(p => p.ups.Count))}"); }
        else
        {
            var jobs = new List<(string, string, uint)>(); uint c = 0; for (int i = 0; i < 7; i++) for (int j = i + 1; j < 7; j++) for (int g = 0; g < n; g++) jobs.Add((g % 2 == 0 ? K[i] : K[j], g % 2 == 0 ? K[j] : K[i], sd + c++ * 17)); var W = K.ToDictionary(k => k, k => new int[2]); var T = new List<float>(); var L = new object(); var map = MapDef.Of(A.Length > 3 ? A[3] : "basin");
            Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = 2 }, q => { var (w, t, _) = Play(map, new[] { new Seat { nat = q.Item1, team = 0 }, new Seat { nat = q.Item2, team = 1 } }, q.Item3); lock (L) { T.Add(t); W[q.Item1][1]++; W[q.Item2][1]++; if (w == 0) W[q.Item1][0]++; if (w == 1) W[q.Item2][0]++; } });
            T.Sort(); Console.WriteLine(string.Join("  ", K.Select(k => $"{k} {100 * W[k][0] / Math.Max(1, W[k][1])}%")) + $" | n {T.Count} min {T[0]:0.0} median {T[T.Count / 2]:0.0} max {T[^1]:0.0}");
        }
    }
}

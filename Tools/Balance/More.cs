using System; using System.Collections.Generic; using System.Diagnostics; using System.Linq; using System.Threading.Tasks; using Scorched;
/// <summary>Measurements for doctrines, survival and replays.</summary>
static class More
{
    static readonly string[] K = Data.Nats.Select(q => q.id).ToArray();
    /// <summary>What each doctrine changes, and whether its lists still make sense.</summary>
    public static void List()
    {
        foreach (var q in Data.Nats) { Data.Build(q, out var U0, out var B0); for (int d = 1; d < 4; d++) { var n = Docs.Get(q, d); Data.Build(n, out var U, out var B); string g = Docs.Gone(q.id, d); var a0 = q.bar.Concat(q.fac).Concat(q.air).ToArray(); var a = n.bar.Concat(n.fac).Concat(n.air).ToArray(); bool bad = !a0.Contains(g) || a.Contains(g) || n.aiBar.Concat(n.aiFac).Concat(n.aiAir).Any(w => !a.Contains(w.k)) || ReferenceEquals(q.rk, n.rk); Console.WriteLine($"{q.id}{d} {n.dt,-6} without {U0[g].n}, new {string.Join(",", a.Except(a0).Select(k => U[k].n))}{(bad ? "   BAD" : "")}\n     " + string.Join(", ", a.Where(k => U0.ContainsKey(k) && a0.Contains(k) && (U0[k].cost != U[k].cost || Math.Abs(U0[k].hp - U[k].hp) > 1)).Select(k => $"{U[k].n} {U0[k].cost}->{U[k].cost} hp {U0[k].hp}->{U[k].hp}")) + " | rank " + string.Join(" ", n.rk.Where(k => q.rk.TryGetValue(k.Key, out int r) && r != k.Value).Select(k => U[k.Key].n + " " + q.rk[k.Key] + "->" + k.Value))); } }
    }
    static (int, float) Fight(Seat[] s, uint seed) { var S = new Sim(MapDef.Of("basin"), s, seed); var a = S.P.Select(p => new AI(S, p.i, 270)).ToArray(); while (S.winner < 0 && S.t < 2700) { S.Step(); foreach (var x in a) x.Step(); S.ev.Clear(); } return (S.winner, S.t / 60); }
    /// <summary>Every doctrine against all the other countries as they are, and against its own country without one.</summary>
    public static void Doc(int n, uint sd, string only)
    {
        { string x = Environment.GetEnvironmentVariable("EV"); if (x != null) { foreach (var y in x.Split(',')) Docs.Even[y.Split(':')[0]] = float.Parse(y.Split(':')[1]); Docs.Clear(); } }
        var J = new List<(string k, int d, string o, int g)>(); foreach (var k in K) for (int d = 0; d < 4; d++) if (only == null || only.Split(',').Contains(k + d) || only.Split(',').Contains(k)) foreach (var o in K) if (d > 0 || o != k) for (int g = 0; g < n; g++) J.Add((k, d, o, g)); var W = new SortedDictionary<string, float[]>(); var T = new List<float>();
        Parallel.ForEach(J, new ParallelOptions { MaxDegreeOfParallelism = 3 }, q => { int me = q.g % 2; var a = new Seat { nat = q.k, doc = q.d, team = me }; var b = new Seat { nat = q.o, team = 1 - me }; var (w, t) = Fight(me == 0 ? new[] { a, b } : new[] { b, a }, sd + (uint)(Array.IndexOf(K, q.o) * 7 + q.g / 2 * 31 + Array.IndexOf(K, q.k))); lock (W) { T.Add(t); if (!W.TryGetValue(q.k + q.d, out var v)) W[q.k + q.d] = v = new float[2]; v[1]++; v[0] += w == me ? 1 : w < 0 ? .5f : 0; } });
        foreach (var v in W) Console.WriteLine($"{v.Key} {(v.Key[2] == '0' ? "" : Docs.Of[v.Key.Substring(0, 2)][v.Key[2] - '1']),-6} {100 * v.Value[0] / v.Value[1]:0}% of {v.Value[1]}"); T.Sort(); Console.WriteLine($"median {T[T.Count / 2]:0.0} min, longest {T[^1]:0.0}");
    }
    /// <summary>Survival with computers as the friends: how far do they get?</summary>
    public static void Surv(int n, uint sd)
    {
        var J = new List<(int f, int l, int g)>(); foreach (int f in new[] { 1, 2, 4, 8 }) for (int l = 1; l < 4; l++) for (int g = 0; g < n; g++) J.Add((f, l, g)); var R = new SortedDictionary<string, List<string>>();
        Parallel.ForEach(J, new ParallelOptions { MaxDegreeOfParallelism = 3 }, q =>
        {
            var maps = q.f > 4 ? new[] { "great8" } : new[] { "basin", "cross", "isle2", "pass", "river" }; var p = new Plan { seed = (int)sd + q.g * 13 + q.f, map = maps[q.g % maps.Length], mode = 1, lvl = q.l, seats = Enumerable.Range(0, q.f).Select(i => new Seat { nat = K[(i * 3 + q.g) % 7], team = 0, diff = 1 }).Append(new Seat { nat = K[(q.g * 2 + 3) % 7], team = 1, wild = true }).ToArray() };
            var ai = new List<AI>(); var S = p.Make(ai); int most = 0; double slow = 0; var sw = new Stopwatch(); while (S.winner < 0 && S.t < 4500) { sw.Restart(); S.Step(); foreach (var a in ai) a.Step(); slow = Math.Max(slow, sw.Elapsed.TotalMilliseconds); S.ev.Clear(); most = Math.Max(most, S.surv.alive); } string far = string.Join("/", S.P.Where(x => !x.wild && x.i > 0).Select(x => MathF.Sqrt((x.sx - S.P[0].sx) * (x.sx - S.P[0].sx) + (x.sz - S.P[0].sz) * (x.sz - S.P[0].sz)).ToString("0"))); lock (R) { string k = $"{q.f} friends, level {q.l}"; if (!R.TryGetValue(k, out var o)) R[k] = o = new List<string>(); o.Add($"{p.map} {(S.winner == 0 ? "WON" : S.winner < 0 ? "open" : "lost")} wave {S.surv.wave} {S.t / 60:0} min, most {most}, bases {far}, slowest step {slow:0} ms, friends' units at the end {S.units.Count(u => !S.P[u.pl].wild)}" + (S.winner < 0 ? "; left: " + string.Join(", ", S.units.Where(u => S.P[u.pl].wild).Select(u => $"{u.k} {u.x:0},{u.z:0} {u.ord.k}")) : "")); }
        });
        foreach (var r in R) { Console.WriteLine(r.Key); foreach (var s in r.Value) Console.WriteLine("   " + s); }
    }
    /// <summary>Somebody plays with random orders, the battle is written down, packed up in the middle, and played back.</summary>
    public static void Replays(int n, uint sd)
    {
        for (int g = 0; g < n; g++)
        {
            var maps = new[] { "basin", "isle2", "great8" }; var m = MapDef.Of(maps[g % 3]); var p = new Plan { seed = (int)sd + g, map = m.id, mode = g % 4 == 3 ? 1 : 0, seats = Enumerable.Range(0, Math.Min(m.Players, 4)).Select(i => new Seat { nat = K[(i + g) % 7], doc = (g + i) % 4, team = g % 4 == 3 ? 0 : i % 2, human = i == 0 }).ToArray() }; if (p.mode == 1) p.seats = p.seats.Append(new Seat { nat = "ru", team = 1, wild = true }).ToArray();
            var ai = new List<AI>(); var S = p.Make(ai); var R = new Replay { plan = p, version = "x" }; var rnd = new Random(g); int given = 0; void Give(Order o) { o.pl = 0; if (!o.May(S)) return; R.Add(S, o); o.Do(S, ai); given++; }
            for (int i = 0; i < 15 * 60 * 12 && S.winner < 0; i++)
            {
                if (i % 9 == 0) { var P = S.P[0]; var us = S.units.Where(u => u.pl == 0).ToList(); var bs = S.blds.Where(b => b.pl == 0 && b.prog >= 1).ToList(); var dz = us.FirstOrDefault(u => u.d.builder); if (dz != null && rnd.Next(12) == 0) { var k = P.nat.blds[rnd.Next(P.nat.blds.Length)]; float a = (float)rnd.NextDouble() * 6.28f, r = 9 + rnd.Next(20); Give(new Order { k = Od.Build, ids = new[] { dz.id }, s = k, x = P.sx + MathF.Sin(a) * r, z = P.sz + MathF.Cos(a) * r }); } if (bs.Count > 0) { var b = bs[rnd.Next(bs.Count)]; if (b.d.mk.Length > 0) Give(new Order { k = Od.Train, a = b.id, s = b.d.mk[rnd.Next(b.d.mk.Length)] }); } if (us.Count > 3) Give(new Order { k = Od.Move, ids = us.OrderBy(_ => rnd.Next()).Take(3).Select(u => u.id).ToArray(), x = rnd.Next(S.N), z = rnd.Next(S.N), f = true }); if (P.pts > 0) Give(new Order { k = Od.Learn, s = P.nat.pw[rnd.Next(P.nat.pw.Length)].id }); }
                if (i == 5000 || i == 7000) { R.Again(S); S = Snap.Load(Snap.Save(S, ai), out var b); ai.Clear(); ai.AddRange(b); }
                R.Note(S); S.Step(); foreach (var a in ai) a.Step(); S.ev.Clear();
            }
            R.end = S.tick; uint h = S.Hash(); var raw = R.Save(); var Q = Replay.Load(raw, "x", false, out bool ok); var ai2 = new List<AI>(); var T = Q.Start(ai2); var sw = Stopwatch.StartNew(); bool offAt = false; while (T.tick < Q.end) { Q.Feed(ref T, ai2); if (Q.off && !offAt) { offAt = true; Console.WriteLine("   differs at " + T.tick); } T.Step(); foreach (var a in ai2) a.Step(); T.ev.Clear(); } Console.WriteLine($"{m.id} mode {p.mode}: {S.t / 60:0.0} min, {given} orders, {raw.Length / 1024f:0.0} KB, read {ok}, same battle {T.Hash() == h && !Q.off}, played back in {sw.ElapsedMilliseconds} ms");
        }
    }
}

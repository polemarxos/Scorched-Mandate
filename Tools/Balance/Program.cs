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
        else if (mode == "column")
        {
            // soldiers on a long way must not walk inside each other
            var S = new Sim(MapDef.Of("ocean"), Enumerable.Range(0, 8).Select(i => new Seat { nat = K[i % 7], team = i }).ToArray(), 5); var P0 = S.P[0]; var men = new List<Ent>(); for (int i = 0; i < 14; i++) men.Add(S.AddU("conscript", 0, P0.sx + 6, P0.sz + 6 + i * .25f)); S.Move(0, men.Select(u => u.id).ToArray(), S.N / 2f, 20);
            for (int k = 1; k <= 15 * 24; k++) { S.Step(); S.ev.Clear(); if (k % 60 == 0) { var a = men.Where(u => u.hp > 0).ToList(); Console.WriteLine($"{k / 15} s: {a.Count} men, nearest neighbour on average {a.Average(u => a.Where(o => o != u).Min(o => Math.Sqrt((o.x - u.x) * (o.x - u.x) + (o.z - u.z) * (o.z - u.z)))):0.00}, width {a.Max(u => u.x) - a.Min(u => u.x):0.0} x {a.Max(u => u.z) - a.Min(u => u.z):0.0}"); } }
        }
        else if (mode == "touch")
        {
            // how many vehicles are inside each other or inside walls during real battles, by true size
            foreach (var id in A.Length > 3 ? new[] { A[3] } : new[] { "basin", "cross", "gulf" })
            {
                var m = MapDef.Of(id); var S = new Sim(m, Enumerable.Range(0, m.Players).Select(i => new Seat { nat = K[(i * 3 + 1) % 7], team = i % 2 }).ToArray(), sd); var ai = S.P.Select(p => new AI(S, p.i, 270)).ToArray(); var why = new Dictionary<string, int>(); long seen = 0, deep = 0, deep2 = 0, wall = 0, stuck = 0; var last = new Dictionary<int, (float x, float z, int n)>(); var sw = Stopwatch.StartNew(); int st = 0;
                while (S.winner < 0 && S.t < 900)
                {
                    S.Step(); foreach (var x in ai) x.Step(); S.ev.Clear(); st++; if (st % 30 != 0) continue; var v = S.units.Where(u => !u.d.fly && u.box == 0 && u.d.ar != Ar.Inf).ToList();
                    for (int i = 0; i < v.Count; i++)
                    {
                        var u = v[i]; var B = Sim.Body(u.d); seen++; float worst = 0; for (int j = 0; j < v.Count; j++) if (j != i) worst = Math.Max(worst, Sim.Overlap(u.x, u.z, u.h, B, v[j].x, v[j].z, v[j].h, Sim.Body(v[j].d), out _, out _)); if (worst > .25f) deep++; if (worst > .6f) deep2++;
                        bool wants = u.ord.k == O.Move || u.ord.k == O.AMove && S.Get(u.tg) == null; last.TryGetValue(u.id, out var l); int n2 = 0; n2 = wants && Math.Abs(l.x - u.x) + Math.Abs(l.z - u.z) < .5f ? l.n + 1 : 0; last[u.id] = (u.x, u.z, n2); 
                        bool w = false; for (float a = -B.l; a <= B.l && !w; a += .25f) for (int q = -1; q <= 1 && !w; q++) { float hw = B.w * .8f * q * (Math.Abs(a) > B.l - .4f ? .5f : 1), x = u.x + MathF.Sin(u.h) * a * .9f + MathF.Cos(u.h) * hw, z = u.z + MathF.Cos(u.h) * a * .9f - MathF.Sin(u.h) * hw; int c = (int)z * S.N + (int)x; if (c >= 0 && c < S.block.Length && (u.d.ship ? !S.water[c] || S.bown[c] != 0 : S.block[c] != 0)) w = true; } if (n > 2 && (u.k == "dozer" && w && u.mv > 0 && u.stall < 0) && why.GetValueOrDefault("n") < 24) { why["n"] = why.GetValueOrDefault("n") + 1; string g = ""; for (int zz = 6; zz >= -6; zz--) { for (int xx = -9; xx <= 9; xx++) { int c = ((int)u.z + zz) * S.N + (int)u.x + xx; g += c < 0 || c >= S.block.Length ? "?" : xx == 0 && zz == 0 ? "o" : S.block[c] == 0 ? "." : S.water[c] ? "~" : S.bown[c] != 0 ? S.Get(S.bown[c]).k[1].ToString() : "#"; } g += " "; } Console.WriteLine($"{S.t:0} {u.k} {u.ord.k} {u.x:0.0},{u.z:0.0} h {u.h * 57:0} goal {u.ord.x:0},{u.ord.z:0} t {S.Get(u.ord.t)?.k} st {u.ord.st} stall {u.stall:0.0} touch {worst:0.0} look {u.lx - u.x:0.0},{u.lz - u.z:0.0} v {u.vv:0.0}\n" + string.Join("\n", g.Trim().Split(' '))); } if (w) { wall++; string key = "wall " + u.k + " " + u.ord.k + (u.mv > 0 ? " moving" : " still") + (u.stall < 0 ? " squeezed" : ""); why[key] = why.GetValueOrDefault(key) + 1; } if (worst > .6f) { string key = "touch " + u.k + " " + u.ord.k + (u.mv > 0 ? " moving" : " still"); why[key] = why.GetValueOrDefault(key) + 1; }
                        if (n2 >= 4) stuck++;
                    }
                }
                Console.WriteLine($"{id}: {S.t / 60:0.0} min, looked at {seen} vehicles: touching more than .25 m {100f * deep / seen:0.0}%, more than .6 m {100f * deep2 / seen:0.0}%, in walls {100f * wall / seen:0.0}%, stuck over 8 s {100f * stuck / seen:0.0}%, {sw.ElapsedMilliseconds / (float)st:0.00} ms/step, mined {S.P.Sum(p => p.mined):0}"); if (n > 1) foreach (var q in why.OrderByDescending(q => q.Value).Take(14)) Console.WriteLine($"   {q.Value} {q.Key}");
            }
        }
        else if (mode == "ammo")
        {
            foreach (var id in new[] { "basin", "ring", "gulf_xl" }) { var m = MapDef.Of(id); var S = new Sim(m, Enumerable.Range(0, m.Players).Select(i => new Seat { nat = K[i % 7], team = i % 2 }).ToArray(), sd, 8000); Console.WriteLine($"{id}: depots {S.blds.Count(b => b.k == "iammo")} of {m.Players}, {string.Join(" ", S.blds.Where(b => b.k == "iammo").Select(b => $"{MathF.Sqrt((b.x - S.P[b.pl].sx) * (b.x - S.P[b.pl].sx) + (b.z - S.P[b.pl].sz) * (b.z - S.P[b.pl].sz)):0}"))}, stock {S.P[0].ammo}"); }
            var D = Enumerable.Range(0, 7).ToDictionary(i => i, i => new List<float>()); var share = new List<float>(); for (int g = 0; g < 14; g++) { var S = new Sim(MapDef.Of("basin"), new[] { new Seat { nat = K[g % 7], team = 0 }, new Seat { nat = K[(g + 3) % 7], team = 1 } }, sd + (uint)g); var ai = S.P.Select(p => new AI(S, p.i, 270)).ToArray(); var dry = new float[2]; while (S.winner < 0 && S.t < 1800) { S.Step(); foreach (var x in ai) x.Step(); S.ev.Clear(); for (int i = 0; i < 2; i++) if (dry[i] == 0 && S.P[i].ammo <= 0) dry[i] = S.t / 60; } Console.WriteLine($"{S.P[0].nat.n}-{S.P[1].nat.n}: {S.t / 60:0.0} min, empty after {dry[0]:0.0} / {dry[1]:0.0} min, paid {S.P[0].spent:0} / {S.P[1].spent:0} of mined {S.P[0].mined:0} / {S.P[1].mined:0}, super {S.SupAlive(0, false)} {S.SupAlive(1, false)}, rank {S.P[0].rank} {S.P[1].rank}"); }
            { var S = new Sim(MapDef.Of("basin"), new[] { new Seat { nat = "gr", team = 0 }, new Seat { nat = "tr", team = 1 } }, 3); var b = S.blds.First(q => q.k == "iammo" && q.pl == 1); var u = S.AddU("mauler", 0, b.x + 5, b.z); S.Kill(b, null); for (int i = 0; i < 30; i++) S.Step(); Console.WriteLine($"depot lost: stock {S.P[1].ammo}, tank beside it {u.hp}, enemy buildings {string.Join(" ", S.blds.Where(q => q.pl == 1).Select(q => q.k + " " + q.hp))}"); }
        }
        else if (mode == "tune")
        {
            // turns strength and damage of every country until all win about half of their battles: tune [games per pair] [seed] [rounds]
            int rounds = A.Length > 3 ? int.Parse(A[3]) : 4; uint c = 0; for (int r = 0; r < rounds; r++)
            {
                var jobs = new List<(string, string, uint)>(); for (int i = 0; i < 7; i++) for (int j = i + 1; j < 7; j++) for (int g = 0; g < n; g++) jobs.Add((g % 2 == 0 ? K[i] : K[j], g % 2 == 0 ? K[j] : K[i], sd + c++ * 17)); var W = K.ToDictionary(k => k, k => new float[2]); var L = new object();
                Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = 2 }, q => { var (w, t, _) = Play(MapDef.Of("basin"), new[] { new Seat { nat = q.Item1, team = 0 }, new Seat { nat = q.Item2, team = 1 } }, q.Item3); lock (L) { W[q.Item1][1]++; W[q.Item2][1]++; if (w == 0) W[q.Item1][0]++; else if (w == 1) W[q.Item2][0]++; else { W[q.Item1][0] += .5f; W[q.Item2][0] += .5f; } } });
                Console.WriteLine(string.Join("  ", K.Select(k => $"{k} {100 * W[k][0] / W[k][1]:0}% (hp {Data.NatOf(k).hp:0.000} dmg {Data.NatOf(k).dmg:0.000})"))); foreach (var k in K) { var q = Data.NatOf(k); float f = MathF.Exp(.2f * (.5f - W[k][0] / W[k][1])); q.hp *= f; q.dmg *= f; }
            }
            Console.WriteLine("next: " + string.Join("  ", K.Select(k => $"{k} hp {Data.NatOf(k).hp:0.000} dmg {Data.NatOf(k).dmg:0.000}")));
        }
        else if (mode == "reach")
        {
            foreach (var k in K) { Data.Build(Data.NatOf(k), out var U, out _); var q = Data.NatOf(k); Console.WriteLine($"{k}: {q.sn} {q.swKm} km, blast x{q.swR:0.00}, ${q.swCost}, every {q.swCd} s"); foreach (var id in q.fac) { var d = U[id]; if (d.w != null && d.w.fx == Fx.Arc) Console.WriteLine($"   {d.n,-20} {d.fact?.km,4} km: range {d.w.min}-{d.w.rg}, blast {d.w.aoe} x{d.w.burst}, damage {d.w.d:0}, every {d.w.rate:0.0} s, ${Real.Price(d.w):0} a shot"); } }
        }
        else if (mode == "extras")
        {
            foreach (var k in K) { Data.Build(Data.NatOf(k), out var U, out var Bl); var d = U[Data.NatOf(k).sup]; Console.WriteLine($"{k}: {d.n} ${d.cost}, recon {U["recon"].n}, ammo truck ${U["atruck"].cost} brings {Real.Truck}"); }
            foreach (var id in new[] { "basin", "ring", "gulf", "isles", "bay_xl" }) { var m = MapDef.Of(id); var S = new Sim(m, Enumerable.Range(0, m.Players).Select(i => new Seat { nat = K[i % 7], team = i }).ToArray(), sd, 90000); int ok = 0; float far = 0, slow = 0; foreach (var p in S.P) { p.ammo = 0; S.Train(p.i, S.DepotOf(p.i).id, "atruck"); } for (int i = 0; i < 15 * 200; i++) { S.Step(); foreach (var e in S.ev) { if (e.k == "truck") far = Math.Max(far, MathF.Sqrt((e.x - S.P[e.pl].sx) * (e.x - S.P[e.pl].sx) + (e.z - S.P[e.pl].sz) * (e.z - S.P[e.pl].sz))); if (e.k == "ammo") { ok++; slow = S.t; } } S.ev.Clear(); } Console.WriteLine($"{id}: {ok} of {m.Players} trucks arrived, start up to {far:0} m away, last after {slow:0} s"); }
            { int stop = 0; for (int r = 0; r < 200; r++) { var S = new Sim(MapDef.Of("basin"), new[] { new Seat { nat = "ru", team = 0 }, new Seat { nat = "gr", team = 1 } }, (uint)r + 1, 90000); for (int i = 0; i < 2; i++) S.AddU("aegis", 1, 80 + i * 4, 80); S.AddB("ipower", 0, 20, 110, true); S.AddB("ipower", 0, 20, 120, true); var b = S.AddB("isilo", 0, 34, 104, true); S.Step(); b.sw = 0; if (!S.Super(0, b.id, 80, 82)) { Console.WriteLine("no launch"); break; } for (int i = 0; i < 160; i++) S.Step(); if (S.ev.Any(e => e.k == "stopped")) stop++; } Console.WriteLine($"nuclear missile against two batteries: stopped {stop} of 200"); }
        }
        else if (mode == "save")
        {
            // a battle that was saved and loaded has to go on exactly like the one that was not
            Console.WriteLine("format " + Snap.Format()); foreach (var id in new[] { "basin", "ocean", "bay_xl" })
            {
                var m = MapDef.Of(id); var S = new Sim(m, Enumerable.Range(0, m.Players).Select(i => new Seat { nat = K[i % 7], team = i % 2 }).ToArray(), sd); S.sky = 2; var ai = S.P.Select(p => new AI(S, p.i, 200)).ToList(); void Go(Sim q, List<AI> a, int k) { for (int i = 0; i < k && q.winner < 0; i++) { q.Step(); foreach (var x in a) x.Step(); q.ev.Clear(); } }
                Go(S, ai, 15 * 60 * 7); var sw = Stopwatch.StartNew(); var raw = Snap.Save(S, ai); long a1 = sw.ElapsedMilliseconds; sw.Restart(); var L = Snap.Load(raw, out var ai2); long a2 = sw.ElapsedMilliseconds; bool again = raw.AsSpan().SequenceEqual(Snap.Save(L, ai2)); S.Wake(); string H(Sim q) => $"t {q.t:0.0} units {q.units.Count} hp {q.units.Sum(u => (double)u.hp):0.00} x {q.units.Sum(u => (double)u.x):0.000} money {string.Join(",", q.P.Select(p => p.money.ToString("0")))}"; Go(S, ai, 15 * 60 * 3); Go(L, ai2, 15 * 60 * 3); Console.WriteLine($"{id}: {raw.Length / 1024} KB, save {a1} ms, load {a2} ms, same bytes {again}, same battle {H(S) == H(L)}\n  {H(S)}\n  {H(L)}");
            }
        }
        else if (mode == "sea")
        {
            foreach (var id in new[] { "gulf", "bay", "ocean" })
            {
                var m = MapDef.Of(id); var S = new Sim(m, Enumerable.Range(0, m.Players).Select(i => new Seat { nat = K[i % 7], team = i }).ToArray(), 5, 90000); int wet = 0, nav = 0; for (int i = 0; i < m.N * m.N; i++) { if (S.water[i]) wet++; if (S.wblock[i] == 0) nav++; } S.P[0].seen.AsSpan().Fill(1); var P0 = S.P[0]; Console.WriteLine($"{id} water {100f * wet / (m.N * m.N):0}% navigable {100f * nav / (m.N * m.N):0}% derricks {S.blds.Count(b => b.k == "derrick")} of {m.derricks.Length * m.fold} houses {S.blds.Count(b => b.d.neutral && b.k != "derrick")} of {m.houses.Length * m.fold}");
                float bd = 1e9f, X = 0, Z = 0; for (int x = 4; x < m.N - 4; x++) for (int z = 4; z < m.N - 4; z++) if (S.CanPlace("idock", 0, x, z)) { float d = MathF.Sqrt((x - P0.sx) * (x - P0.sx) + (z - P0.sz) * (z - P0.sz)); if (d < bd) { bd = d; X = x; Z = z; } } Console.WriteLine($"  nearest shipyard place {X},{Z}: {bd:0} from the base"); S.AddB("ipower", 0, P0.sx - 10, P0.sz + 8, true); S.AddB("ifactory", 0, P0.sx + 12, P0.sz + 12, true); var dz = S.units.First(u => u.pl == 0 && u.d.builder); var dk = S.Build(0, new[] { dz.id }, "idock", X, Z); if (dk == null) { Console.WriteLine("  NOT BUILT"); continue; } int st = 0; while (dk.prog < 1 && st++ < 15 * 240) S.Step(); Console.WriteLine($"  built {dk.prog:0.00} after {st / 15} s, heading {dk.h:0.0}"); S.P[0].rank = 5; foreach (var k in new[] { "boat", "lander", "frigate", "destroyer" }) S.Train(0, dk.id, k); for (int i = 0; i < 15 * 110; i++) S.Step(); var sh = S.units.Where(u => u.d.ship).ToList(); Console.WriteLine("  ships " + string.Join(" ", sh.Select(u => u.k + (S.FreeS(u.x, u.z) ? "" : "!"))));
                // soldiers and a tank go aboard, sail to the far coast and land
                var ln = sh.First(u => u.k == "lander"); var men = new List<Ent>(); for (int i = 0; i < 4; i++) { var u = S.AddU(i == 3 ? "mauler" : "conscript", 0, P0.sx + 3 + i, P0.sz - 8); men.Add(u); } S.Enter(0, men.Select(u => u.id).ToArray(), ln.id); for (int i = 0; i < 15 * 90; i++) S.Step(); int load = ln.inside?.Count ?? 0; float tx = m.N - ln.x, tz = m.N - ln.z; S.Move(0, new[] { ln.id }, tx, tz); for (int i = 0; i < 15 * 60; i++) { S.Step(); if (!S.FreeS(ln.x, ln.z)) { Console.WriteLine("  on land!"); break; } } S.Evac(0, ln.id); S.Step(); Console.WriteLine($"  aboard {load}, sailed to {ln.x:0},{ln.z:0} (wanted {tx:0},{tz:0}), ashore {men.Count(u => u.box == 0 && S.Free(u.x, u.z))}"); var de = sh.First(u => u.k == "destroyer"); var hq = S.blds.Where(b => b.pl == 1 && b.k == "ihq").First(); float h0 = hq.hp; S.Attack(0, sh.Where(u => u.d.w != null).Select(u => u.id).ToArray(), hq.id); for (int i = 0; i < 15 * 90; i++) S.Step(); Console.WriteLine($"  destroyer at {de.x:0},{de.z:0}, enemy HQ {hq.x:0},{hq.z:0} {hq.hp:0}/{h0:0}"); S.ev.Clear();
            }
        }
        else if (mode == "maps")
            foreach (var m in A.Length > 3 && A[3] == "xl" ? MapDef.All.Where(q => A.Length < 5 || A[4] == q.id).Select(q => MapDef.Of(q.id + "_xl")) : MapDef.All.Where(q => A.Length < 5 || A[4] == q.id)) { var sw = Stopwatch.StartNew(); var seats = Enumerable.Range(0, m.Players).Select(i => new Seat { nat = K[i % 7], team = n == 1 ? i : i % 2 == 0 ? 0 : 1 }).ToArray(); var (w, t, s) = Play(m, seats, sd); Console.WriteLine($"{m.id,-7} N{m.N} players {m.Players} winner team {w} {t:0.0} min, {sw.ElapsedMilliseconds / Math.Max(1, s.tick):0} ms/step avg {sw.Elapsed.TotalMilliseconds / s.tick:0.00}, units {s.units.Count}, made {string.Join(" ", s.P.Select(p => p.made + "/" + p.rank + (p.dead ? "x" : "")))}, houses {s.blds.Count(b => b.d.neutral && b.inside != null)}, docks {s.blds.Count(b => b.k == "idock")} ships {s.units.Count(u => u.d.ship)}, ship kills, ups {string.Join(",", s.P.Select(p => p.ups.Count))}"); }
        else
        {
            var jobs = new List<(string, string, uint)>(); uint c = 0; for (int i = 0; i < 7; i++) for (int j = i + 1; j < 7; j++) for (int g = 0; g < n; g++) jobs.Add((g % 2 == 0 ? K[i] : K[j], g % 2 == 0 ? K[j] : K[i], sd + c++ * 17)); var W = K.ToDictionary(k => k, k => new int[2]); var T = new List<float>(); var L = new object(); var map = MapDef.Of(A.Length > 3 ? A[3] : "basin");
            Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = 2 }, q => { var (w, t, _) = Play(map, new[] { new Seat { nat = q.Item1, team = 0 }, new Seat { nat = q.Item2, team = 1 } }, q.Item3); lock (L) { T.Add(t); W[q.Item1][1]++; W[q.Item2][1]++; if (w == 0) W[q.Item1][0]++; if (w == 1) W[q.Item2][0]++; } });
            T.Sort(); Console.WriteLine(string.Join("  ", K.Select(k => $"{k} {100 * W[k][0] / Math.Max(1, W[k][1])}%")) + $" | n {T.Count} min {T[0]:0.0} median {T[T.Count / 2]:0.0} max {T[^1]:0.0}");
        }
    }
}

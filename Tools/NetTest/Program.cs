using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Scorched;

// Online battles without pictures: several players in one program, each with his own copy of the battle, talking through a real server.
// NetTest HOST PORT PLAYERS MAP MINUTES SPEED [cut] [hostgone] [guestgone] [drift]
class Program
{
    static int bad = 0; static void Is(string w, bool ok, string more = "") { if (!ok) bad++; Console.WriteLine((ok ? "ok      " : "FAILED  ") + w + "  " + more); }
    class Man
    {
        public Net n; public Setup set = new Setup(); public float acc, think; public Random r; public bool off; public int done; public List<string> news = new List<string>();
        public void Tick(float dt)
        {
            if (off) return; n.Update(dt); if (n.state != Net.St.Battle) return; acc += dt * n.Rate; int g = 0; while (acc >= Sim.DT && g < 20) { if (!n.Gate()) { acc = 0; break; } n.S.Step(); foreach (var a in n.ai) a.Step(); n.S.ev.Clear(); acc -= Sim.DT; g++; done++; } if (n.state != Net.St.Battle || n.S == null) return; think -= dt; if (think > 0) return; think = .4f; Play();
        }
        void Play()
        {
            var S = n.S; int me = n.seat; var P = S.P[me]; var us = S.units.Where(u => u.pl == me).ToList(); if (us.Count == 0) return; int[] some = us.Where(_ => r.Next(3) == 0).Select(u => u.id).ToArray(); var dz = us.FirstOrDefault(u => u.d.builder); var b = S.blds.Where(q => q.pl == me && q.prog >= 1).ToList(); void Go(Order o) { o.pl = me; if (o.May(S)) n.Give(o); }
            if (dz != null && r.Next(3) == 0) { string k = P.nat.blds[r.Next(P.nat.blds.Length)]; for (int i = 0; i < 30; i++) { float x = P.sx + (float)(r.NextDouble() - .5) * 40, z = P.sz + (float)(r.NextDouble() - .5) * 40; int q = r.Next(4); if (S.CanPlace(k, me, x, z, q)) { Go(new Order { k = Od.Build, ids = new[] { dz.id }, s = k, x = x, z = z, b = q }); break; } } }
            if (b.Count > 0) { var q = b[r.Next(b.Count)]; if (q.d.mk.Length > 0) Go(new Order { k = Od.Train, a = q.id, s = q.d.mk[r.Next(q.d.mk.Length)] }); if (r.Next(60) == 0 && b.Count > 6 && q.k != "ihq") Go(new Order { k = Od.Sell, a = q.id }); } if (some.Length > 0) Go(new Order { k = r.Next(4) == 0 ? Od.Defend : Od.Move, ids = some, x = r.Next(5, S.N - 5), z = r.Next(5, S.N - 5), f = r.Next(3) > 0, add = r.Next(5) == 0 });
            if (P.pts > 0) Go(new Order { k = Od.Learn, s = P.nat.pw[r.Next(P.nat.pw.Length)].id }); foreach (var a in P.ab.Keys.ToList()) Go(new Order { k = Od.Ability, s = a, x = r.Next(5, S.N - 5), z = r.Next(5, S.N - 5) }); if (r.Next(200) == 0) n.Say("hello " + r.Next(99));
        }
    }
    static int Main(string[] a)
    {
        if (a.Length > 0 && a[0] != "-") Link.Host = a[0]; if (a.Length > 1) Link.Port = int.Parse(a[1]); int players = a.Length > 2 ? int.Parse(a[2]) : 2; string map = a.Length > 3 ? a[3] : "cross"; float minutes = a.Length > 4 ? float.Parse(a[4]) : 3; float speed = a.Length > 5 ? float.Parse(a[5]) : 5; bool Has(string s) => a.Contains(s);
        // the own sine against that of the system
        double worst = 0; for (double x = -50; x < 50; x += .0137) { worst = Math.Max(worst, Math.Abs(Dm.Sin(x) - Math.Sin(x))); worst = Math.Max(worst, Math.Abs(Dm.Cos(x) - Math.Cos(x))); worst = Math.Max(worst, Math.Abs(Dm.Atan2(x, 3.3) - Math.Atan2(x, 3.3))); if (x > .01) { worst = Math.Max(worst, Math.Abs(Dm.Log10(x) - Math.Log10(x))); worst = Math.Max(worst, Math.Abs(Dm.Pow(x, .37) - Math.Pow(x, .37))); } } Is("own sine, tangent, logarithm and power", worst < 1e-11, worst.ToString("E1"));
        var men = new List<Man>(); for (int i = 0; i < players; i++) men.Add(new Man { r = new Random(i * 7 + 1) }); var h = men[0]; h.set.map = map; int pl = h.set.Places; for (int i = 1; i < pl; i++) { h.set.slots[i].type = 2; } for (int i = 0; i < pl; i++) h.set.slots[i].team = i < pl / 2 ? 0 : 1; if (Has("quietfoe")) for (int i = pl / 2; i < pl; i++) h.set.slots[i].type = 1;
        h.n = new Net(true, "", "p0", "Host", "test", h.set); var clock = Stopwatch.StartNew(); double last = 0; void Loop(Func<bool> until, double secs, string what) { double end = clock.Elapsed.TotalSeconds + secs; while (!until()) { double now = clock.Elapsed.TotalSeconds; if (now > end) { Is(what, false, "took too long"); return; } float dt = (float)Math.Min(.4, (now - last) * speed); last = now; foreach (var m in men) if (m.n != null) m.Tick(dt); Thread.Sleep(3); } Is(what, true, $"{clock.Elapsed.TotalSeconds:0.0} s"); }
        foreach (var m in men) { var q = m; } Loop(() => h.n.state == Net.St.Lobby, 20, "the room opens"); for (int i = 1; i < players; i++) { var m = men[i]; m.n = new Net(false, h.n.code.ToLower(), "p" + i, "Guest" + i, "test", m.set); m.n.onNews = (k, w) => m.news.Add(k); } Loop(() => men.All(m => m.n.state == Net.St.Lobby), 20, "everybody finds it with the code " + h.n.code);
        { var x = new Net(false, h.n.code, "px", "Old", "older", new Setup()); double e = clock.Elapsed.TotalSeconds + 8; while (x.state == Net.St.Looking && clock.Elapsed.TotalSeconds < e) { x.Update(.05f); h.Tick(.05f); Thread.Sleep(20); } Is("another version is refused", x.why == "netver", x.why); } { var x = new Net(false, "ZZZZ", "py", "Lost", "test", new Setup()); double e = clock.Elapsed.TotalSeconds + 10; while (x.state == Net.St.Looking && clock.Elapsed.TotalSeconds < e) { x.Update(.05f); Thread.Sleep(10); } Is("a wrong code finds nothing", x.why == "netnone", x.why); }
        for (int i = 1; i < players; i++) { var s = men[i].n.Mine; s.nat = i % 7; s.color = i + 2; s.spot = pl - i; s.ready = true; men[i].n.Changed(); } men[players - 1].n.Say("<b>hi there</b>"); Loop(() => h.n.AllReady && men.All(m => m.set.slots.Count(s => s.type == 9) == players), 10, "everybody is ready"); Loop(() => men.All(m => m.n.said.Count > 0), 5, "everybody reads the message"); Is("choices arrive", Enumerable.Range(1, players - 1).All(i => h.set.slots.Any(s => s.pid == "p" + i && s.nat == i % 7 && s.color == i + 2))); Console.WriteLine("        " + h.n.said[0].who + ": " + h.n.said[0].text);
        Is("the battle starts", h.n.Go(1234)); Loop(() => men.All(m => m.n.state == Net.St.Battle), 10, "for everybody"); int want = (int)(minutes * 600); Man Host() => men.First(m => !m.off && m.n.host);
        int part = want / 3; Loop(() => men.All(m => m.n.turn >= part), 60 + part / speed, "first part"); Compare("alike after the first part");
        if (Has("cut")) { var g = men[players - 1]; g.n.Line.Cut(true); Loop(() => g.n.Waiting != "", 8, "a guest loses the line"); Thread.Sleep(1500); g.n.Line.Cut(false); int to = Host().n.turn + 60; Loop(() => men.All(m => m.off || m.n.turn >= to), 60, "and catches up"); Compare("alike after that"); }
        if (Has("drift")) { var g = men[1]; g.n.S.P[0].money += 777; g.n.S.units[0].x += 1; int to = Host().n.turn + 130; Loop(() => men.All(m => m.off || m.n.turn >= to), 60, "a battle that went wrong"); Is("was noticed and repaired", Host().n.desyncs > 0 && g.n.copies > 0, $"{Host().n.desyncs} {g.n.copies}"); Compare("alike after that"); }
        if (Has("back")) { var g = men[players - 1]; g.off = true; g.n.Line.Dispose(); int to0 = Host().n.turn + 30; Loop(() => men.All(m => m.off || m.n.turn >= to0), 60, "a guest's game crashes"); var set2 = new Setup(); g.set = set2; g.n = new Net(false, h.n.code, "p" + (players - 1), "Guest", "test", set2); g.off = false; Loop(() => g.n.state == Net.St.Battle && g.n.copies > 0, 30, "he comes back with the code"); int to = Host().n.turn + 60; Loop(() => men.All(m => m.off || m.n.turn >= to), 60, "and plays on"); Compare("alike after that"); }
        if (Has("guestgone")) { var g = men[players - 1]; int s = g.n.seat; g.n.Close(); g.off = true; int to = Host().n.turn + 30; Loop(() => men.All(m => m.off || m.n.turn >= to), 60, "a guest leaves"); Is("a computer goes on for him", !Host().n.S.P[s].human && Host().n.ai.Any(q => q.pl == s)); Compare("alike after that"); }
        if (Has("hostgone")) { var g = Host(); int s = g.n.seat; if (Has("crash")) g.n.Line.Dispose(); else g.n.Close(); g.off = true; Loop(() => men.Any(m => !m.off && m.n.host), 40, "the host disappears, another takes over"); int to = Host().n.turn + 80; Loop(() => men.All(m => m.off || m.n.turn >= to), 60, "and the battle goes on"); Is("a computer goes on for the old host", !Host().n.S.P[s].human); Compare("alike after that"); }
        Loop(() => men.All(m => m.off || m.n.turn >= want || m.n.S.winner >= 0), 60 + 2 * want / speed, "to the end"); Compare("alike at the end"); { var S = Host().n.S; Console.WriteLine($"        {S.t / 60:0.0} min, {S.units.Count} units, {S.blds.Count} buildings, line {men.Where(m => !m.off).Select(m => (m.n.Line.sent + m.n.Line.got) / 1024 / (clock.Elapsed.TotalSeconds * 1)).Max() / speed:0.0} KB/s, false alarms {Host().n.desyncs - (Has("drift") ? 1 : 0)}, copy {Snap.Save(S, Host().n.ai).Length / 1024} KB"); var w = Stopwatch.StartNew(); Snap.Load(Snap.Save(S, Host().n.ai), out _); Console.WriteLine($"        packing and unpacking {w.ElapsedMilliseconds} ms"); }
        foreach (var m in men) if (!m.off) m.n.S.winner = 0; Host().n.Back(); foreach (var m in men) if (!m.off && !m.n.host) m.n.Back(); Loop(() => men.All(m => m.off || m.n.state == Net.St.Lobby && m.set.slots.Count(s => s.type == 9) == men.Count(q => !q.off)), 15, "back in the room"); Host().n.Close(); Loop(() => men.All(m => m.off || m.n.state == Net.St.Closed), 10, "the room closes"); Console.WriteLine(bad + " failed"); return bad;

        void Compare(string what)
        {
            // stop all of them at the same turn
            var l = men.Where(m => !m.off).ToList(); int to = l.Max(m => m.n.turn) + 25; var got = new Dictionary<Man, uint>(); double end = clock.Elapsed.TotalSeconds + 30; var marks = new Dictionary<Man, Dictionary<int, uint>>(); foreach (var m in l) marks[m] = new Dictionary<int, uint>(); while (clock.Elapsed.TotalSeconds < end) { double now = clock.Elapsed.TotalSeconds; float dt = (float)Math.Min(.05, (now - last) * speed); last = now; foreach (var m in l) { int t0 = m.n.turn; m.Tick(dt); if (m.n.S != null && m.n.S.tick % 3 == 0) marks[m][m.n.S.tick] = m.n.S.Hash(); } if (l.All(m => m.n.turn >= to)) break; Thread.Sleep(2); }
            var common = marks[l[0]].Keys.Where(t => l.All(m => marks[m].ContainsKey(t))).ToList(); int same = common.Count(t => l.All(m => marks[m][t] == marks[l[0]][t])); Is(what, common.Count > 0 && same == common.Count, $"{same} of {common.Count} moments, turn {l[0].n.turn}");
        }
    }
}

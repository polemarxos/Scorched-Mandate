using System;
using System.Collections.Generic;

namespace Scorched
{
    /// <summary>
    /// How the computer leads its army. It knows only what it has seen and remembers it for a while, moves together, attacks where the defence is thin,
    /// goes back when it is losing, repairs what is badly hit and gets out of the way of falling bombs.
    /// </summary>
    public partial class AI
    {
        /// <summary>0: the simple waves of the easy opponent. 1: leads the army. 2: also shares out targets and reacts faster.</summary>
        public int wits; public static string Off = ""; public static float[] K = { 1.8f, 2400, 2300, .5f, .85f, .85f, 1, 1300, 500, .2f, 540 }; static bool On(string k) => Off.IndexOf(k, StringComparison.Ordinal) < 0; // Off: only for measuring in Tools/Balance
        /// <summary>An enemy that somebody has seen. kind: 0 soldier, 1 light, 2 tank, 3 aircraft.</summary>
        public class Mem { public int id, kind; public float x, z, v, at, r; public bool aa; }
        readonly SortedDictionary<int, Mem> mem = new SortedDictionary<int, Mem>(); /* sorted: a loaded battle must go through them in the same order */ readonly SortedDictionary<int, float> hurt = new SortedDictionary<int, float>(), dodge = new SortedDictionary<int, float>(); readonly SortedDictionary<int, int> duty = new SortedDictionary<int, int>();
        float tac, legT, phT, homeT, known; /* the strongest enemy army seen lately, slowly forgotten */ int phase, goal, leg, legs; float ax0, az0, gx, gz; // phase: 0 at home, 1 on the march, 2 attack, 3 going back
        readonly List<Ent> gnd = new List<Ent>(), art = new List<Ent>(), air = new List<Ent>(), foes = new List<Ent>(); readonly List<int> gone = new List<int>();
        public string State => $"{phase} leg {leg}/{legs} wave {wave}";
        static float Val(Ent u) => u.d.cost / u.d.num * (.35f + .65f * u.hp / u.mhp);
        static float Sum(List<Ent> l) { float s = 0; foreach (var u in l) s += Val(u); return s; }
        static bool Guns(Def d) => d.w != null && d.w.air || d.w2 != null && d.w2.air || d.w3 != null && d.w3.air;

        void Look()
        {
            float t = S.t; foes.Clear(); foreach (var u in S.units) if (S.Foe(pl, u.pl) && u.box == 0 && S.Sees(pl, u))
                {
                    if (u.d.w != null) foes.Add(u); if (u.d.w == null || u.tmp && u.d.fly) continue; if (!mem.TryGetValue(u.id, out var m)) mem[u.id] = m = new Mem { id = u.id, kind = u.d.fly ? 3 : u.d.ar == Ar.Inf ? 0 : u.d.ar == Ar.Tank ? 2 : 1, aa = Guns(u.d) }; m.x = u.x; m.z = u.z; m.v = Val(u); m.at = t; m.r = Math.Max(u.d.w.rg, 6);
                }
            gone.Clear(); foreach (var m in mem.Values) { var e = S.Get(m.id); if (e == null || t - m.at > (m.kind == 3 ? 50 : 110) || t - m.at > 1.5f && S.Vis(pl, m.x, m.z)) gone.Add(m.id); } foreach (int i in gone) mem.Remove(i);
        }
        /// <summary>What is known to stand around a place, towers included.</summary>
        float Danger(float x, float z, float r, bool sky = false)
        {
            float s = 0; foreach (var m in mem.Values) if ((!sky || m.aa) && m.kind != 3 && Hy(m.x - x, m.z - z) < r) s += m.v; else if (!sky && m.kind == 3 && Hy(m.x - x, m.z - z) < r) s += m.v * .7f; foreach (var b in S.blds) if (b.d.gun != null && b.prog >= 1 && S.Foe(pl, b.pl) && S.Seen(pl, b.x, b.z) && !S.Off(b) && Hy(b.x - x, b.z - z) < r + 4) s += b.d.cost * 1.5f * b.hp / b.mhp; return s;
        }
        /// <summary>The building to go for: worth much, badly defended, not too far.</summary>
        Ent Goal(float cx, float cz)
        {
            Ent q = null; float bs = -1e9f; foreach (var b in S.blds) { if (b.pl < 0 || b.d.neutral || !S.Foe(pl, b.pl) || !S.Seen(pl, b.x, b.z) && b.k != "ihq") continue; float d = Hy(b.x - cx, b.z - cz), w = b.k == "isilo" ? 4500 : b.k == "ifactory" ? 3200 : b.k == "isupply" ? 3000 : b.k == "ihq" ? 2600 : b.k == "ipower" ? 2200 : b.k == "iammo" ? 2000 : b.d.gun != null ? 1500 : 1900; if (b.pl == target) w += 700; float s = w - d * 32 - Danger(b.x, b.z, 20) * .45f; if (b.id == goal) s += 900; if (s > bs) { bs = s; q = b; } }
            // everything known is gone: the army goes and looks for the rest
            if (q == null) { float bd = 1e9f; foreach (var b in S.blds) if (b.pl >= 0 && !b.d.neutral && S.Foe(pl, b.pl)) { float d = Hy(b.x - cx, b.z - cz); if (d < bd) { bd = d; q = b; } } } return q;
        }
        bool Mine(Ent u) => !hurt.ContainsKey(u.id) && !dodge.ContainsKey(u.id) && !duty.ContainsKey(u.id);

        /// <summary>Everything that has to happen quickly.</summary>
        void Tactics(float rx, float rz)
        {
            float t = S.t; var P = S.P[pl]; Look(); gnd.Clear(); art.Clear(); air.Clear(); foreach (var u in mu) { if (u.d.w == null || u.d.ship || u.hp <= 0 || u.box != 0 || u.d.fly && !u.d.hover) continue; if (u.d.fly) air.Add(u); else if (u.d.w.min > 0 && !u.d.sup || u.d.w.arm || u.d.w.dr || u.k == "aegis") art.Add(u); else gnd.Add(u); }
            if (On("dodge")) Dodge(); if (On("repair")) Repairs(); if (On("oil")) Oil(rx, rz); gnd.RemoveAll(u => !Mine(u)); art.RemoveAll(u => !Mine(u)); air.RemoveAll(u => dodge.ContainsKey(u.id));
            float all = Sum(gnd) + Sum(art); float cx = 0, cz = 0; int n = 0; foreach (var u in gnd) { cx += u.x; cz += u.z; n++; } if (n > 0) { cx /= n; cz /= n; } else { cx = rx; cz = rz; }
            // the middle of the largest bunch, not of stragglers at home
            if (n > 3) { Ent c = null; float bs = -1; foreach (var u in gnd) { float s = 0; foreach (var o in gnd) if (Hy(o.x - u.x, o.z - u.z) < 16) s += Val(o); if (s > bs) { bs = s; c = u; } } if (c != null) { cx = c.x; cz = c.z; } }
            if (On("home")) Home(rx, rz, cx, cz); March(all, rx, rz, cx, cz); if (wits > 1 && On("share")) Share(); if (On("behind")) Behind(rx, rz, cx, cz); if (On("wings")) Wings(rx, rz, cx, cz);
        }

        // ---- out of the circle
        void Dodge()
        {
            float t = S.t; gone.Clear(); foreach (var kv in dodge) if (t > kv.Value) gone.Add(kv.Key); foreach (int i in gone) dodge.Remove(i); float react = wits > 1 ? .5f : 1.5f;
            foreach (var s in S.strikes)
            {
                if (!S.Foe(s.pl, pl) || s.big != 1 || s.k == "drop" || s.t < react || !S.Vis(pl, s.x, s.z)) continue; float R = 0, until; if (s.pts != null) { if (s.n >= s.pts.Count) continue; foreach (var p in s.pts) R = Math.Max(R, Hy(p.x - s.x, p.z - s.z) + p.r); until = s.pts[s.pts.Count - 1].t; } else if (s.k == "run") { R = Math.Min(24, s.c * s.st / 2 + s.r); until = 4; } else continue; if (until - s.t < .6f) continue;
                foreach (var u in mu)
                {
                    if (u.d.fly || u.box != 0 || u.d.sp < 2 || dodge.ContainsKey(u.id) || u.d.carry > 0 || u.d.builder) continue; float dx = u.x - s.x, dz = u.z - s.z, d = Hy(dx, dz); if (d > R + 1) continue; if (d < .5f) { dx = 1; dz = 0; d = 1; } if (s.k == "run") { float a = (float)Dm.Sin(s.a), b = (float)Dm.Cos(s.a), side = dx * b - dz * a; if (Math.Abs(side) > s.r + s.w + 1.5f) continue; int g = side >= 0 ? 1 : -1; dx = b * g; dz = -a * g; d = 1; S.Move(pl, One(u), u.x + dx * 9, u.z + dz * 9); }
                    else S.Move(pl, One(u), s.x + dx / d * (R + 4), s.z + dz / d * (R + 4)); dodge[u.id] = t + Math.Min(9, until - s.t + .5f);
                }
            }
        }
        // ---- badly hit vehicles go to the factory and come back repaired
        void Repairs()
        {
            float t = S.t; gone.Clear(); foreach (var kv in hurt) { var u = S.Get(kv.Key); if (u == null || u.hp > u.mhp * .85f || t - kv.Value > 75) gone.Add(kv.Key); } foreach (int i in gone) hurt.Remove(i); Ent f = null; foreach (var b in me) if (b.prog >= 1 && (b.k == "ifactory" || b.d.tunnel)) { f = b; if (b.k == "ifactory") break; } if (f == null) return;
            foreach (var u in gnd) if (u.d.ar != Ar.Inf && !hurt.ContainsKey(u.id) && !dodge.ContainsKey(u.id) && u.hp < u.mhp * .36f && !u.d.sup && u.d.sp > 2.2f) { float d = Hy(u.x - f.x, u.z - f.z); if (d < 9 || d > 170) continue; hurt[u.id] = t; { Sim.Loc(f, 0, f.d.bh / 2f + 4, out var X, out var Z); S.Move(pl, One(u), X, Z); } }
        }
        Player P0 => S.P[pl];
        // ---- every oil derrick is worth a lot: a pair of soldiers for each
        void Oil(float rx, float rz)
        {
            float t = S.t; gone.Clear(); foreach (var kv in duty) { var u = S.Get(kv.Key); var d = S.Get(kv.Value); if (u == null || d == null || u.box != 0) { gone.Add(kv.Key); continue; } if (d.pl == pl) { u.cp = false; gone.Add(kv.Key); continue; } if (S.Ally(d.pl, pl) || Danger(d.x, d.z, 16) > 1500) { u.cp = false; gone.Add(kv.Key); S.Move(pl, One(u), rx, rz); } else if (u.ord.k == O.Idle) S.Move(pl, One(u), d.x + (u.id % 3 - 1), d.z + 3.4f, true); } foreach (int i in gone) duty.Remove(i);
            if (t < 45 || t < capT) return; capT = t + 4; int men = 0; foreach (var u in mu) if (u.d.cap) men++; if (duty.Count >= Math.Max(2, men * .5f)) return; Ent q = null; float bd = S.N * .7f; float hx = P0.sx, hz = P0.sz;
            foreach (var b in S.blds) { if (b.k != "derrick" || S.Ally(b.pl, pl)) continue; bool on = false; foreach (var kv in duty) if (kv.Value == b.id) on = true; if (on) continue; float d = Hy(b.x - hx, b.z - hz), e = Hy(b.x - S.P[target].sx, b.z - S.P[target].sz); if (e < 30 || d > e * 1.35f || Danger(b.x, b.z, 18) > 700) continue; if (d < bd) { bd = d; q = b; } } if (q == null) return;
            for (int k = 0; k < 2; k++) { Ent s = null; float sd = 130; foreach (var u in mu) if (u.d.cap && !u.d.hero && u.box == 0 && !duty.ContainsKey(u.id) && !dodge.ContainsKey(u.id) && (phase == 0 || Hy(u.x - hx, u.z - hz) < 45)) { float d = Hy(u.x - q.x, u.z - q.z); if (d < sd) { sd = d; s = u; } } if (s == null) return; duty[s.id] = q.id; s.cp = true; S.Move(pl, One(s), q.x + k * 1.5f - .7f, q.z + 3.4f, true); }
        }
        // ---- the base is attacked: enough of us go there, and if that is not enough everybody
        void Home(float rx, float rz, float cx, float cz)
        {
            float t = S.t, hx = P0.sx, hz = P0.sz, A = 0, x = 0, z = 0; foreach (var m in mem.Values) if (t - m.at < 6 && m.kind != 3 && Hy(m.x - hx, m.z - hz) < 46) { A += m.v; x += m.x * m.v; z += m.z * m.v; } if (A > 0) { x /= A; z /= A; } else if (t - P0.alarm < 3 && Hy(P0.ax - hx, P0.az - hz) < 60) { x = P0.ax; z = P0.az; A = 500; } if (A <= 0) return; homeT = t;
            float have = 0; var L = new List<Ent>(gnd); L.Sort((a, b) => Hy(a.x - x, a.z - z).CompareTo(Hy(b.x - x, b.z - z))); foreach (var u in L) { float d = Hy(u.x - x, u.z - z); if (d > (phase == 1 || phase == 2 ? 45 : 95) || have > A * 1.7f + 1200) break; have += Val(u); if (u.ord.k == O.Idle || u.ord.k == O.AMove && Hy(u.ord.x - x, u.ord.z - z) > 14 && S.Get(u.tg) == null || u.ord.k == O.Guard) S.Move(pl, One(u), x, z, true); }
            // the army comes back only when the enemy at home is stronger than those who are there, and it is not about to win over there
            if (phase == 1 && have < A * .8f && Hy(cx - gx, cz - gz) > 40) Phase(3);
        }
        void Phase(int p) { phase = p; phT = legT = S.t; go = p == 1 || p == 2; if (p == 0) last = S.t; if (p == 1 || p == 2) { } else goal = 0; }
        void All(List<Ent> l, float x, float z, float near, bool attack = true) { var g = new List<int>(); foreach (var u in l) if (Hy(u.x - x, u.z - z) > near && (u.ord.k == O.Idle || u.ord.k == O.Guard || (u.ord.k == O.AMove || u.ord.k == O.Move) && Hy(u.ord.gx - x, u.ord.gz - z) > 9)) g.Add(u.id); if (g.Count > 0) S.Move(pl, g, x, z, attack); }
        /// <summary>Along the way the army stops at every leg until most of it is there.</summary>
        void Leg(int i, out float x, out float z) { float k = legs <= 1 ? 1 : (float)i / legs; x = ax0 + (gx - ax0) * k; z = az0 + (gz - az0) * k; if (!S.Free(x, z)) for (float r = 2; r < 22; r += 2) for (int a = 0; a < 12; a++) { float X = x + (float)Dm.Cos(a * .524f) * r, Z = z + (float)Dm.Sin(a * .524f) * r; if (S.Free(X, Z)) { x = X; z = Z; return; } } }
        void March(float all, float rx, float rz, float cx, float cz)
        {
            float t = S.t; float est = 0; foreach (var m in mem.Values) est += m.v; known *= wits > 1 ? .996f : .992f; float here = 0; int inn = 0; foreach (var u in gnd) if (Hy(u.x - cx, u.z - cz) < 24) { here += Val(u); inn++; } foreach (var u in art) if (Hy(u.x - cx, u.z - cz) < 34) here += Val(u) * .8f; foreach (var u in air) if (Hy(u.x - cx, u.z - cz) < 34) here += Val(u); float foe = Danger(cx, cz, 30);
            if (phase == 0)
            {
                All(gnd, rx, rz, 13); float need = Math.Min((K[1] + wave * K[2]) * grow, 15000); if (est > known) known = est; bool strong = all > need && (all > est * 1.05f || all > 15000 || t - last > 170), chance = all > 2600 && all > known * K[0] && t - last > 55 && t > first * .8f && (wave > 0 || est > 0); if (t - homeT < 8 || t - last < 35 && wave > 0 || t < first && !chance || !strong && !chance) return;
                var q = Goal(rx, rz); if (q == null) return; goal = q.id; ax0 = cx; az0 = cz; float dx = cx - q.x, dz = cz - q.z, L = Math.Max(1, Hy(dx, dz)), st = Math.Min(L * .6f, 38); gx = q.x + dx / L * st; gz = q.z + dz / L * st; legs = Math.Max(1, (int)Math.Round((L - st) / 55)); leg = 1; startV = all; wave++; last = t; Phase(1); return;
            }
            if (phase == 1)
            {
                if (foe > 0 && here < foe * K[4] && t - phT > 4 && here > 0) { Phase(3); return; } bool fight = false; foreach (var u in gnd) if (t - u.hitT < 2 || S.Get(u.tg) != null) { fight = true; break; } Leg(leg, out var x, out var z); All(gnd, x, z, 7); int there = 0; foreach (var u in gnd) if (Hy(u.x - x, u.z - z) < 17) there++;
                if (!fight && (there >= gnd.Count * .7f || t - legT > 30 + 55 / 2.6f) || fight && t - legT > 75) { leg++; legT = t; if (leg > legs) Phase(2); } if (gnd.Count == 0) Phase(3); return;
            }
            if (phase == 2)
            {
                var q = S.Get(goal); if (q == null || q.pl < 0 || S.Ally(q.pl, pl)) { q = Goal(cx, cz); goal = q?.id ?? 0; if (q != null) { startV = Math.Max(startV * .6f, all); } } if (q == null || gnd.Count == 0) { Phase(3); return; } gx = q.x; gz = q.z; All(gnd, q.x, q.z, 4);
                if (foe > 0 && here < foe * K[5] && all < startV * .75f || all < startV * .3f || t - phT > 260 + (S.N > 230 ? 80 : 0)) Phase(3); return;
            }
            { var g = new List<int>(); foreach (var u in gnd) if (Hy(u.x - rx, u.z - rz) > 16 && !(u.ord.k == O.Move && Hy(u.ord.gx - rx, u.ord.gz - rz) < 9)) g.Add(u.id); if (g.Count > 0) S.Move(pl, g, rx, rz); if (g.Count < gnd.Count * .3f && Hy(cx - rx, cz - rz) < 22 || t - phT > 45) Phase(0); }
        }
        // ---- targets are shared out: nobody shoots at something that is as good as dead
        readonly Dictionary<int, float> dealt = new Dictionary<int, float>();
        void Share()
        {
            if (foes.Count == 0) return; dealt.Clear(); foreach (var u in gnd)
            {
                var w = u.d.w; if (u.ord.k == O.Move || u.ord.k == O.Enter || u.d.hero) continue; Ent b = null; float bs = 0, bd = 0; float dps = w.d * w.burst / Math.Max(.1f, w.rate) * 1.4f; foreach (var e in foes) { if (e.hp <= 0 || e.Fly && !w.air) continue; float d = S.Dist(u, e); if (d > (e.Fly ? w.Rga : w.rg)) continue; float m = Data.Mul(w.ty, e.Armour) * (e.d.ar == Ar.Inf ? w.infx : 1); if (m < .08f) continue; dealt.TryGetValue(e.id, out float had); if (had > e.hp * 1.15f) continue; float left = Math.Max(20, e.hp - had), kill = left / (dps * m), s = e.d.cost / e.d.num * (e.d.w.min > 0 ? 1.5f : 1) / (kill + 2.5f); if (u.tg == e.id) s *= 1.25f; if (s > bs) { bs = s; b = e; bd = dps * m * .9f; } }
                if (b != null) { dealt.TryGetValue(b.id, out float had); dealt[b.id] = had + bd; u.pref = b.id; } else u.pref = 0;
            }
        }
        // ---- artillery and air defence stay behind the front, artillery takes towers first
        void Behind(float rx, float rz, float cx, float cz)
        {
            bool outside = phase == 1 || phase == 2; float x = rx, z = rz; if (outside) { float dx = cx - gx, dz = cz - gz, l = Math.Max(1, Hy(dx, dz)); x = cx + dx / l * 9; z = cz + dz / l * 9; } foreach (var u in art)
            {
                var w = u.d.w; if (w.min > 0 && P0.ammo > 300) { var now = u.ord.k == O.Attack ? S.Get(u.ord.t) : null; if (now != null && now.hp > 0 && S.Dist(u, now) <= w.rg && S.Dist(u, now) >= w.min) continue; Ent q = null; float bs = 0; foreach (var b in S.blds) { if (b.pl < 0 || b.d.neutral || !S.Foe(pl, b.pl) || !S.Sees(pl, b)) continue; float d = S.Dist(u, b); if (d > w.rg - .5f || d < w.min + 1) continue; float s = b.d.cost * (b.d.gun != null ? 3 : 1); if (s > bs) { bs = s; q = b; } } foreach (var e in foes) { if (e.d.fly) continue; float d = S.Dist(u, e); if (d > w.rg - .5f || d < w.min + 1) continue; float s = 0; foreach (var o in foes) if (!o.d.fly && Hy(o.x - e.x, o.z - e.z) < w.aoe + 1.5f) s += o.d.cost / o.d.num; s *= e.mv > .5f ? .7f : 1.6f; if (s > bs) { bs = s; q = e; } } if (q != null) { S.Attack(pl, One(u), q.id); continue; } if (u.ord.k == O.Attack) S.Stop(pl, One(u)); }
                float far = Hy(u.x - x, u.z - z); if (far > 13 && (u.ord.k == O.Idle || (u.ord.k == O.Move || u.ord.k == O.AMove) && Hy(u.ord.x - x, u.ord.z - z) > 14)) S.Move(pl, One(u), x, z, false);
            }
            foreach (var u in mu) if ((u.k == "radar" || u.k == "ewar") && Mine(u)) { float far = Hy(u.x - x, u.z - z); if (u.k == "radar" && u.id == FirstRadar()) { if (Hy(u.x - rx, u.z - rz) > 16 && u.ord.k == O.Idle) S.Move(pl, One(u), rx, rz); continue; } if (far > 13 && (u.ord.k == O.Idle || Hy(u.ord.x - x, u.ord.z - z) > 16)) S.Move(pl, One(u), x, z); }
        }
        int FirstRadar() { int n = 0, f = 0; foreach (var u in mu) if (u.k == "radar") { n++; if (f == 0 || u.id < f) f = u.id; } return n > 1 ? f : 0; }
        // ---- helicopters and armed drones: where nothing shoots at aircraft, or together with the army
        void Wings(float rx, float rz, float cx, float cz)
        {
            float mine = Sum(air); foreach (var u in air)
            {
                var now = u.ord.k == O.Attack ? S.Get(u.ord.t) : null; if (now != null && now.hp > 0 && Danger(now.x, now.z, 20, true) < mine * .9f) continue; bool weak = u.hp < u.mhp * .4f; Ent q = null; float bs = 0; if (!weak) { void Try(Ent e, float v) { if (S.Dist(u, e) > 95) return; float aa = Danger(e.x, e.z, 20, true); if (aa > mine * .7f) return; float s = v * Data.Mul(u.d.w.ty, e.Armour) / (1 + S.Dist(u, e) * .02f) - aa * .5f; if (s > bs) { bs = s; q = e; } } foreach (var e in S.units) if (S.Foe(pl, e.pl) && !e.d.fly && e.box == 0 && S.Sees(pl, e)) Try(e, e.d.cost / e.d.num * (e.d.carry > 0 ? 1.6f : 1)); foreach (var b in S.blds) if (b.pl >= 0 && !b.d.neutral && S.Foe(pl, b.pl) && b.d.gun == null && S.Sees(pl, b)) Try(b, b.d.cost * .35f); }
                if (q != null) { S.Attack(pl, One(u), q.id); continue; } float x = phase == 1 || phase == 2 ? cx : rx, z = phase == 1 || phase == 2 ? cz : rz; if (weak) { x = P0.sx; z = P0.sz; } if (Hy(u.x - x, u.z - z) > 18 && (u.ord.k == O.Idle || Hy(u.ord.x - x, u.ord.z - z) > 18) || u.ord.k == O.Attack) S.Move(pl, One(u), x, z, !weak);
            }
        }
        /// <summary>How much this kind of unit is worth against what has been seen.</summary>
        float Fits(string k) => 1 + (Fit(k) - 1) * K[3];
        float Fit(string k)
        {
            if (wits < 1 || !On("fits")) return 1; float inf = 0, tank = 0, lig = 0, sky = 0, tow = 0; foreach (var m in mem.Values) { if (m.kind == 0) inf += m.v; else if (m.kind == 1) lig += m.v; else if (m.kind == 2) tank += m.v; else sky += m.v; } foreach (var b in S.blds) if (b.d.gun != null && S.Foe(pl, b.pl) && S.Seen(pl, b.x, b.z)) tow += b.d.cost; float s = inf + tank + lig + sky; if (s < 1200) { inf = .35f; tank = .35f; lig = .25f; sky = .05f; } else { inf /= s; tank /= s; lig /= s; sky /= s; } tow = Math.Min(1, tow / 4000);
            float anti = Math.Min(3, sky * 9); switch (k) { case "conscript": return .7f + .7f * inf; case "irocket": return .7f + .7f * (tank + lig) + .3f * anti; case "commando": return .8f + .5f * inf; case "apc": case "guntruck": return .7f + .7f * inf; case "flaktrack": return .5f + .7f * inf + anti; case "aegis": return .4f + anti; case "siege": case "rockettruck": case "stormrack": case "longbow": return .8f + .5f * inf + .4f * tow; default: return 1; }
        }
    }
}

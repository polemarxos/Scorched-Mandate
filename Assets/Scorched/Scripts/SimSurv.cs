using System;
using System.Collections.Generic;

namespace Scorched
{
    /// <summary>Survival: everybody on one side, and an enemy without a base who comes in waves from the edges.</summary>
    public class Surv
    {
        public int wave, lvl = 2, alive; public float next = 150; public bool over; public const int Last = 20; public static readonly float[] First = { 0, 200, 165, 130 }; public static readonly float[] Mul = { 0, .62f, 1, 1.4f }, Gap = { 0, 95, 80, 68 };
    }
    public partial class Sim
    {
        public Surv surv;
        int Wild { get { foreach (var p in P) if (p.wild) return p.i; return -1; } }
        void StepSurv()
        {
            int w = Wild; if (w < 0 || winner >= 0) return; var q = surv; var E = P[w]; E.ammo = 1e6f; E.rank = 5; q.alive = 0; foreach (var u in units) if (u.pl == w && u.d.w != null && !u.tmp) q.alive++; bool clear = q.alive == 0; if (clear && !q.over && q.wave > 0)
            {
                q.over = true; foreach (var p in P) if (!p.wild && !p.dead) p.money += 400 + 60 * q.wave; ev.Add(new Ev { k = "clear", n = q.wave }); if (q.wave >= Surv.Last) { E.dead = true; return; } q.next = Math.Min(q.next, 25);
            }
            if (q.wave < Surv.Last) { q.next -= DT * 15; if (q.next <= 0 && q.alive < 110) { q.wave++; q.over = false; q.next = Surv.Gap[q.lvl] + q.wave; Wave(w); } }
            // whoever has nothing to do goes for the nearest building
            if (tick % 75 == 3) { var L = new List<int>(); foreach (var u in units) if (u.pl == w && u.d.w != null && u.ord.k == O.Idle && !u.tmp) L.Add(u.id); foreach (int i in L) { var u = Get(i); var b = Prey(u.x, u.z); if (b != null) Move(w, new[] { i }, b.x + (R() - .5f) * 6, b.z + (R() - .5f) * 6, true); } }
        }
        Ent Prey(float x, float z) { Ent q = null; float bd = 1e9f; foreach (var b in blds) if (b.pl >= 0 && !P[b.pl].wild && !b.d.neutral) { float d = Hyp(b.x - x, b.z - z); if (d < bd) { bd = d; q = b; } } return q; }
        void Wave(int w)
        {
            var q = surv; var E = P[w]; int n = q.wave, folk = 0; foreach (var p in P) if (!p.wild && !p.dead) folk++; float purse = (900 + 560 * n + 34 * n * n) * Surv.Mul[q.lvl] * (.45f + .55f * folk);
            // what can come: more kinds with every wave
            var can = new List<string>(); void Can(int from, params string[] ks) { if (n >= from) foreach (var k in ks) if (Array.IndexOf(E.nat.bar, k) >= 0 || Array.IndexOf(E.nat.fac, k) >= 0 || Array.IndexOf(E.nat.air, k) >= 0) can.Add(k); }
            Can(1, "conscript"); Can(2, "irocket", "guntruck"); Can(3, "mauler"); Can(4, "commando", "apc"); Can(6, "flaktrack", "hornet"); Can(7, "goliath", "rampart"); Can(8, "rockettruck", "falcon"); Can(10, "behemoth", "stormrack"); Can(12, "siege", "longbow"); int ways = Math.Min(n < 4 ? 1 : n < 10 ? 2 : 3, Math.Max(1, folk + 1));
            for (int i = 0; i < ways; i++)
            {
                bool land = Door(out float x, out float z); var pick = new List<string>(); for (int k = 0; k < 3; k++) { string s = can[Math.Min(can.Count - 1, (int)(R() * can.Count))]; if (k == 0 && n > 5 && can.IndexOf(s) < can.Count / 2) s = can[can.Count / 2 + (int)(R() * (can.Count - can.Count / 2))]; if (!land && !E.U[s].fly) s = can.Contains("hornet") ? "hornet" : null; if (s != null) pick.Add(s); } if (pick.Count == 0) continue;
                float left = purse / ways; var ids = new List<int>(); int guard = 0; while (left > 0 && guard++ < 60) { string k = pick[guard % pick.Count]; var d = E.U[k]; if (d.cost > left && ids.Count > 0 && left < 250) break; left -= d.cost; for (int c = 0; c < d.num; c++) Come(k, w, x, z, ids); }
                if (i == 0 && n % 5 == 0) { string b = n >= (q.lvl == 1 ? 20 : q.lvl == 2 ? 15 : 10) ? E.nat.sup : E.nat.star; if (b != null && (land || E.U[b].fly) && !(E.U[b].sup && SupAlive(w))) Come(b, w, x, z, ids); } var t = Prey(x, z); if (t != null) Move(w, ids.ToArray(), t.x, t.z, true); ev.Add(new Ev { k = "wave", n = n, x = x, z = z, b = i == 0, pl = w });
            }
            // from afar: a barrage now and then, and twice something worse
            Ent aim = null; int c2 = 0; foreach (var b in blds) if (b.pl >= 0 && !P[b.pl].wild && !b.d.neutral && R() * ++c2 < 1) aim = b; if (aim == null) return; if (n >= 6 && n % 3 == 0) Cast(w, "arty", Math.Min(3, 1 + n / 7), aim.x, aim.z); if (n % 9 == 0 && !noSup && (q.lvl > 2 || q.lvl == 2 && n > 9)) { strikes.Add(MkStrike(E.nat.sw, w, aim.x, aim.z, null)); ev.Add(new Ev { k = "launch", s = E.nat.sw, pl = w, x = E.sx, z = E.sz, ax = aim.x, az = aim.z }); }
        }
        void Come(string k, int w, float x, float z, List<int> ids)
        {
            float X = x, Z = z; for (int i = 0; i < 40; i++) { float a = R() * 6.28f, r = 1 + i * .3f; X = x + Cos(a) * r; Z = z + Sin(a) * r; if (P[w].U[k].fly || Free(X, Z)) break; } X = Cl(X, 3, N - 3); Z = Cl(Z, 3, N - 3); var u = AddU(k, w, X, Z); if (!u.d.fly && !Free(u.x, u.z)) Unstick(u); u.px = u.x; u.pz = u.z; ids.Add(u.id);
        }
        /// <summary>A place near the edge where a wave can come in: nobody looks at it, it is far from the bases and there is a way. False: only through the air.</summary>
        bool Door(out float x, out float z)
        {
            var home = new List<Player>(); foreach (var p in P) if (!p.wild && !p.dead) home.Add(p); x = z = 5; if (home.Count == 0) return false; for (int i = 0; i < 160; i++)
            {
                float a = 4 + R() * 10, b = 6 + R() * (N - 12); int s = (int)(R() * 4); float X = s == 0 ? a : s == 1 ? N - a : b, Z = s == 2 ? a : s == 3 ? N - a : b; if (i > 90) { X = 6 + R() * (N - 12); Z = 6 + R() * (N - 12); } if (!Free(X, Z) || Vis(home[0].i, X, Z)) continue; float d = 1e9f; foreach (var e in blds) if (e.pl >= 0 && !P[e.pl].wild) d = Math.Min(d, Hyp(e.x - X, e.z - Z)); if (d < (i < 90 ? 55 : 38)) continue;
                var p = home[i % home.Count]; int from = (int)Z * N + (int)X; if (Field(p.sx, p.sz, from, true)[from] == ushort.MaxValue) continue; x = X; z = Z; return true;
            }
            { float b = 6 + R() * (N - 12); int s = (int)(R() * 4); x = s == 0 ? 4 : s == 1 ? N - 4 : b; z = s == 2 ? 4 : s == 3 ? N - 4 : b; } return false;
        }
    }
}

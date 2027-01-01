using System;
using System.Collections.Generic;

namespace Scorched
{
    public enum O { Idle, Move, AMove, Attack, Repair, Harvest, Enter, Deliver, Guard }
    public class Ord { public O k; public float x, z, gx, gz, wait; public bool hasG, isNew, back; public int t; public int st = -1; /* the speed of the whole group, 0 as fast as it can */ public float v; public Ord(O k) { this.k = k; } }
    public class Q { public string u; public bool up; public float p, t; }

    /// <summary>A unit or a building.</summary>
    public class Ent
    {
        public int id, pl; public bool U; public string k; public Def d; public float x, z, y, h, th, hp, mhp; public float px, pz, r;
        public Ord ord = new Ord(O.Idle); public readonly List<Ord> q = new List<Ord>(); public float cd, cd2, cd3, scan, kv; public int vet, tg, t2, t3, look, hitBy, load, pref; /* pref: the target its commander would like */ public float a2, a3;
        public float lx, lz, sx, sz, stall, mv, vv, vx, vz, bank, gx, gz, spot, emp, bst, hitT = -9, apsT, ic, ic2, lzT, life, cir, re; public bool hasG, tmp, horde, wk, cp; public int home, slot, ammo, gp, wp; public float gw; // aircraft on the ground: 0 parked, 1 taxi out, 2 take-off, 3 roll-out, 4 taxi in, 5 final approach
         public float jx, jz; // ships: where they were sent last
         public float hx, hz; public byte air; // air: 0 on its pad, 1 flying, 2 going home
        // radar and missiles: silenced, only the player switches it, jammed until, warned at, on again at, missiles left, reloading, last missile; a drone without its operator until
        public bool roff, byHand; /* seconds under the parachute */ public float para; public float jam, warn, on, mag, rel, shotT = -99, lost; public int heard; public float[] ch;
        // building
        public float prog; public readonly List<Q> make = new List<Q>(); public bool rally; public float rx, rz, cap, sw; public int capBy = -1, x0, z0, skin;
        // carrying soldiers: a house, a tunnel or a vehicle
        public List<Ent> inside; public int box;
        public byte rot; public bool auto; /* a building: turned by so many quarters; an ammunition depot that buys by itself */ public int W => (rot & 1) == 0 ? d.bw : d.bh; public int H => (rot & 1) == 0 ? d.bh : d.bw; public float Hd => k == "idock" ? h : rot * 1.5707963f; public float clT; public int clI; public bool clr; /* the last look along the line of fire */ public bool Fly => d.fly && air != 0; public Ar Armour => U ? (d.fly && air == 0 ? Ar.Light : d.ar) : Ar.Bld; public bool Done => prog >= 1;
        public static int Size(Ent u) => u.d.ar == Ar.Inf ? 1 : 4; public int Load { get { int n = 0; if (inside != null) foreach (var u in inside) n += Size(u); return n; } } public int Room => d.hold - Load;
    }
    public class Pile { public int id; public float x, z, amt, max; }
    public class Shot { public int id, t, src, pl, box; public float x, z, y, x0, z0, tx, tz, D, d, wait, side; public Wpn w; public bool home, air, go, low; public float vx, vy, vz, life, cx, cz, mx, my, mz; public int tried; public bool seen, off; }
    public class Zone { public string k; public float x, z, r, t, d, arm; public int pl; }
    public class Pt { public float x, z, t, r, d, s; public bool inc; }
    public class Strike { public float big = 1; /* m: what comes down, for the picture */ public string k, m; public int inc; public int pl, n, c; public float x, z, sx, sz, t, gap, r, d, a, st, w, q; public List<Pt> pts; public string[] L; public bool e; }
    /// <summary>Something that happened this step, for the picture and the sound.</summary>
    public class Ev { public string k, s, s2; public int id, id2, pl = -1, n; public float x, z, ax, az, y, a, r, v; public bool air, big, b; public Fx fx; public Ar ar; }

    public class Player
    {
        public int i, team; public Nat nat; public Dictionary<string, Def> U, B; public float money, ammo, ammo0, spent, use, pw, xp, inc = 1, alarm = -99, ax, az, fort; public float broke = -99; public bool low, dead, human, wild; public int color = -1; public string name = ""; public int rank = 1, pts = 1;
        public readonly Dictionary<string, float> ups = new Dictionary<string, float>(), cds = new Dictionary<string, float>(); public readonly Dictionary<string, int> ab = new Dictionary<string, int>(); public byte[] vis, seen; public List<Ent> tunnel = new List<Ent>(); public int made, killed, lost; public List<float[]> hist = new List<float[]>(); public float mined, sx, sz; public bool flip;
        public bool Has(string up) => ups.TryGetValue(up, out var v) && v >= 1; public int Ab(string id) => ab.TryGetValue(id, out var v) ? v : 0; public float Cd(string id) => cds.TryGetValue(id, out var v) ? v : 0;
    }
    public class Seat { public Seat Copy() => (Seat)MemberwiseClone(); public Nat Nat => Docs.Get(Data.NatOf(nat), doc); public string nat = "us"; public int team, diff = 1, spot = -1, doc; /* wild: the enemy without a base in a survival battle, always the last seat */ public bool human, wild; public float inc = 1; public int color = -1; public string name = "", pid = ""; }

    /// <summary>All the rules of the game. No Unity in here, so it also runs alone for balance tests.</summary>
    public partial class Sim
    {
        public const float DT = Data.DT, PI = (float)Math.PI; public readonly int N, F; public float t; public int tick; public readonly List<Ev> ev = new List<Ev>(); public readonly Dictionary<int, Ent> ents = new Dictionary<int, Ent>(); public readonly Dictionary<int, Pile> pileOf = new Dictionary<int, Pile>();
        public readonly List<Ent> units = new List<Ent>(), blds = new List<Ent>(), flyers = new List<Ent>(); public readonly List<Shot> shots = new List<Shot>(); public readonly List<Zone> zones = new List<Zone>(); public readonly List<Pile> piles = new List<Pile>(); public readonly List<Strike> strikes = new List<Strike>(); public readonly List<Prop> props = new List<Prop>();
        public readonly Player[] P; public readonly MapDef map; public int winner = -1; /* no superweapons in this battle */ public bool noSup; [NonSerialized] public bool dry, may; /* dry: only ask whether it is allowed */ int nid = 1; uint seed; public readonly byte[] block, pen, wblock, wpen; public int sky; // sky: 0 day, 1 night
        public readonly bool[] water; public readonly int[] bown; readonly byte[][] tVis, tSeen; int sk1, sk2;
        [NonSerialized] Dictionary<int, LinkedListNode<(int, ushort[])>> fields = new Dictionary<int, LinkedListNode<(int, ushort[])>>(); [NonSerialized] LinkedList<(int, ushort[])> order = new LinkedList<(int, ushort[])>(); [NonSerialized] Dictionary<int, List<Ent>> hash = new Dictionary<int, List<Ent>>(); [NonSerialized] Stack<List<Ent>> spare = new Stack<List<Ent>>();
        public float R() { seed = seed * 1664525 + 1013904223; return seed / 4294967296f; }
        static float Hyp(float a, float b) => (float)Math.Sqrt(a * a + b * b); static float Sin(float a) => (float)Dm.Sin(a); static float Cos(float a) => (float)Dm.Cos(a); static float At(float a, float b) => (float)Dm.Atan2(a, b); static float Cl(float v, float a, float b) => v < a ? a : v > b ? b : v; public static float Wrap(float a) { while (a > PI) a -= 2 * PI; while (a < -PI) a += 2 * PI; return a; }
        /// <summary>A check sum of the battle, to see whether two computers still play the same one.</summary>
        public uint Hash() { uint h = 2166136261; void A(int v) { h = (h ^ (uint)v) * 16777619; } void B(float v) => A(BitConverter.ToInt32(BitConverter.GetBytes(v), 0)); A(tick); A((int)seed); A(nid); A(units.Count); A(blds.Count); foreach (var u in units) { A(u.id); B(u.x); B(u.z); B(u.hp); } foreach (var b in blds) { A(b.id); B(b.hp); B(b.prog); } foreach (var p in P) { B(p.money); B(p.ammo); B(p.xp); } return h; }
        public Ent Get(int id) => ents.TryGetValue(id, out var e) ? e : null;
        public bool Foe(int a, int b) => a >= 0 && b >= 0 && a != b && P[a].team != P[b].team;
        public bool Ally(int a, int b) => a >= 0 && b >= 0 && P[a].team == P[b].team;

        public Sim(MapDef m, Seat[] seats, uint sd, float money = 8000)
        {
            map = m; N = m.N; F = N / 2; seed = sd * 7919 + 13; block = new byte[N * N]; pen = new byte[N * N]; wblock = new byte[N * N]; wpen = new byte[N * N]; bown = new int[N * N]; water = new bool[N * N];
            var rs = seed; seed = m.seed; Land(); seed = rs;
            int all = seats.Length, n = all > 0 && seats[all - 1].wild ? all - 1 : all; bool coop = n < all; P = new Player[all]; tVis = new byte[n + 25][]; tSeen = new byte[n + 25][]; var spots = new List<(float x, float z)>(); foreach (var s in m.start) foreach (var q in m.Fold(s.x, s.z)) spots.Add((q.x, q.z));
            // free starting places are handed out so that team mates sit next to each other
            var left = new List<int>(); for (int i = 0; i < spots.Count; i++) left.Add(i); left.Sort((a, b) => At(spots[a].x - N / 2f, spots[a].z - N / 2f).CompareTo(At(spots[b].x - N / 2f, spots[b].z - N / 2f))); foreach (var s in seats) left.Remove(s.spot); int turn = left.Count > 0 ? (int)(R() * left.Count) : 0; var ordr = new List<int>(); for (int i = 0; i < n; i++) ordr.Add(i); if (n == 2 && spots.Count > 2 && seats[0].spot < 0 && seats[1].spot < 0) { int a = left[turn], b = left[(turn + left.Count / 2) % left.Count]; seats[0].spot = a; seats[1].spot = b; left.Remove(a); left.Remove(b); }
            ordr.Sort((a, b) => seats[a].team != seats[b].team ? seats[a].team.CompareTo(seats[b].team) : a.CompareTo(b)); int step = left.Count > 0 && n > 0 ? Math.Max(1, left.Count / n) : 1; int used = 0;
            // two sides on a full map: cut the ring of bases where the armies are furthest from each other
            { int t0 = seats.Length > 0 ? seats[ordr[0]].team : 0, a = 0; var tms = new HashSet<int>(); foreach (int i in ordr) { tms.Add(seats[i].team); if (seats[i].team == t0) a++; } if (left.Count == n && n > 3 && tms.Count == 2) { float best = -1; var ok = new List<int>(); for (int r = 0; r < n; r++) { float d = 0; for (int i = 0; i < a; i++) { float nr = 1e9f; for (int j = a; j < n; j++) { var p = spots[left[(r + i) % n]]; var q = spots[left[(r + j) % n]]; nr = Math.Min(nr, Hyp(p.x - q.x, p.z - q.z)); } d += nr; } if (d > best + 1) { best = d; ok.Clear(); } if (d > best - 1) ok.Add(r); } turn = ok[turn % ok.Count]; } }
            if (coop) ordr.Add(n); int hub = -1; foreach (int i in ordr)
            {
                var s = seats[i]; var na = s.Nat; Data.Build(na, out var u, out var b); int sp = coop && hub >= 0 ? hub : s.spot >= 0 ? s.spot : left[(turn + used++ * step) % left.Count]; if (hub < 0) hub = sp; int tm = s.team; if (tVis[tm] == null) { tVis[tm] = new byte[F * F]; tSeen[tm] = new byte[F * F]; }
                P[i] = new Player { i = i, team = tm, nat = na, U = u, B = b, money = money, ammo = money * Real.Store * na.stock, ammo0 = money * Real.Store * na.stock, inc = s.inc * na.eco, human = s.human, wild = s.wild, color = s.color, name = s.name ?? "", vis = tVis[tm], seen = tSeen[tm], sx = spots[sp].x, sz = spots[sp].z, flip = spots[sp].z < N / 2f };
            }
            foreach (var q in m.derricks) foreach (var f in m.Fold(q.x, q.z)) AddB("derrick", -1, f.x, f.z, true); foreach (var q in m.houses) foreach (var f in m.Fold(q.x, q.z)) { var hb = AddB(q.v == 2 ? "tower" : q.v == 1 ? "house1" : "house0", -1, f.x, f.z, true); if (hb != null && m.Door(f.x, f.z, out float dh)) hb.rot = (byte)((int)Math.Round(dh / (Math.PI / 2)) & 3); }
            foreach (var p in P) { if (p.wild) { p.sx = Cl(N - p.sx, 4, N - 4); p.sz = Cl(N - p.sz, 4, N - 4); p.rank = 5; continue; } if (coop && p.i > 0) Beside(p); AddB("ihq", p.i, p.sx, p.sz, true); float f = p.flip ? -1 : 1; var d = AddU("dozer", p.i, p.sx + 7 * f, p.sz - 5 * f); if (!Free(d.x, d.z)) Unstick(d); }
            if (coop) { var h = P[0]; var near = new List<Pile>(piles); near.Sort((a, b) => Hyp(a.x - h.sx, a.z - h.sz).CompareTo(Hyp(b.x - h.sx, b.z - h.sz))); for (int i = 0; i < near.Count && i < 3; i++) { near[i].amt *= 1 + .8f * n; near[i].max = near[i].amt; } }
            Vision(); foreach (var p in P) if (!p.wild) Depot(p);
        }
        /// <summary>Survival: all headquarters stand together round the first one, with room for the buildings between them.</summary>
        void Beside(Player p)
        {
            var h = P[0]; float a0 = At(N / 2f - h.sx, N / 2f - h.sz); for (int gap = 17; gap > 8; gap -= 4) for (float r = gap; r < 70; r += 2) for (int i = 0; i < 24; i++)
                    {
                        float a = a0 + (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * .262f, x = h.sx + Sin(a) * r, z = h.sz + Cos(a) * r; if (x < 9 || z < 9 || x > N - 9 || z > N - 9) continue; bool ok = true; for (int j = 0; j < p.i && ok; j++) if (Hyp(P[j].sx - x, P[j].sz - z) < gap) ok = false; for (int c = -6; c <= 6 && ok; c++) for (int d = -6; d <= 6; d++) if (!Free(x + c, z + d)) { ok = false; break; } if (!ok || Field(h.sx + 7, h.sz, (int)z * N + (int)x, true)[(int)z * N + (int)x] == ushort.MaxValue) continue; p.sx = x; p.sz = z; p.flip = z < N / 2f; return;
                    }
        }
        /// <summary>Every base starts with an ammunition depot a little behind the headquarters.</summary>
        void Depot(Player p)
        {
            float a0 = At(p.sx - N / 2f, p.sz - N / 2f); for (float r = 11; r < 24; r += 1) for (int i = 0; i < 12; i++) { float a = a0 + (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * .26f, x = p.sx + Sin(a) * r, z = p.sz + Cos(a) * r; if (CanPlace("iammo", p.i, x, z)) { AddB("iammo", p.i, x, z, true); return; } }
        }

        // ---- the ground
        /// <summary>Rocks: nothing that flies low gets through.</summary>
        public bool[] rock;
        void Land()
        {
            rock = new bool[N * N];
            foreach (var r in map.rocks) foreach (var f in map.Fold(r[0], r[1]))
                { props.Add(new Prop { k = "rock", x = f.x, z = f.z, r = r[2], a = f.a }); for (int a = (int)Math.Floor(f.x - r[2]); a <= f.x + r[2]; a++) for (int b = (int)Math.Floor(f.z - r[2]); b <= f.z + r[2]; b++) if (a >= 0 && b >= 0 && a < N && b < N && Hyp(a + .5f - f.x, b + .5f - f.z) < r[2] - .2f) { block[b * N + a] = 1; if (Hyp(a + .5f - f.x, b + .5f - f.z) < r[2] - .7f) rock[b * N + a] = true; } }
            if (map.river != null) for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
                    { float bd = 99; foreach (var q in map.Fold(i + .5f, j + .5f)) foreach (var L in map.river) for (int k = 0; k + 3 < L.Length; k += 2) bd = Math.Min(bd, Seg(q.x, q.z, L[k], L[k + 1], L[k + 2], L[k + 3])); if (bd > map.riverW * .5f) continue; bool br = false; foreach (var q in map.Fold(i + .5f, j + .5f)) foreach (var b in map.bridges) if (Hyp(q.x - b.x, q.z - b.z) < 5.4f) br = true; if (br) continue; block[j * N + i] = 1; water[j * N + i] = true; }
            // the sea: circles that run into each other, with a ragged coast. A negative radius is an island
            if (map.Ships) for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
                    {
                        if (block[j * N + i] != 0 && Math.Min(Math.Min(i, j), Math.Min(N - 1 - i, N - 1 - j)) > 4) continue; float n = Sin(i * .21f + j * .13f) * .9f + Sin(i * .09f - j * .17f + 2) * 1.3f; if (map.Shore(i + .5f, j + .5f) < n) { block[j * N + i] = 1; water[j * N + i] = true; }
                    }
            for (int i = 0; i < map.palms; i++) { float x = 6 + R() * (N - 12), z = 6 + R() * (N - 12); bool near = false; foreach (var s in map.start) foreach (var f in map.Fold(s.x, s.z)) if (Hyp(x - f.x, z - f.z) < 17) near = true; if (map.RoadD(x, z) < 3.6f) near = true; if (near || block[(int)z * N + (int)x] != 0) continue; props.Add(new Prop { k = "tree", x = x, z = z, a = R() * 6.3f, r = R() }); }
            foreach (var q in map.piles) foreach (var f in map.Fold(q.x, q.z)) { float X = (float)Math.Round(f.x), Z = (float)Math.Round(f.z); var p = new Pile { id = nid++, x = X, z = Z, amt = q.v, max = q.v }; piles.Add(p); pileOf[p.id] = p; for (int i = -1; i < 1; i++) for (int j = -1; j < 1; j++) block[((int)Z + j) * N + (int)X + i] = 1; }
            MkPen();
        }
        static float Seg(float x, float z, float ax, float az, float bx, float bz) { float dx = bx - ax, dz = bz - az, l = dx * dx + dz * dz, k = l > 0 ? Cl(((x - ax) * dx + (z - az) * dz) / l, 0, 1) : 0; return Hyp(x - ax - dx * k, z - az - dz * k); }
        void MkPen() { var b = block; Array.Clear(pen, 0, pen.Length); for (int z = 1; z < N - 1; z++) for (int x = 1; x < N - 1; x++) { int i = z * N + x; if (b[i] != 0) continue; if ((b[i - 1] | b[i + 1] | b[i - N] | b[i + N] | b[i - N - 1] | b[i - N + 1] | b[i + N - 1] | b[i + N + 1]) != 0) pen[i] = 2; } for (int z = 2; z < N - 2; z++) for (int x = 2; x < N - 2; x++) { int i = z * N + x; if (b[i] == 0 && pen[i] == 0 && (pen[i - 1] == 2 || pen[i + 1] == 2 || pen[i - N] == 2 || pen[i + N] == 2)) pen[i] = 1; } if (map.Ships && seaNew) { seaNew = false; MkSea(); } if (N > 300) penT = t; else { fields.Clear(); order.Clear(); } }
        // large maps: a way may be up to five seconds older than the newest building, and it is worked out only as far as somebody needs it
        float penT; [NonSerialized] Dictionary<int, (float at, bool all)> made = new Dictionary<int, (float, bool)>();
        /// <summary>Where ships can sail: water two steps away from the coast and from docks.</summary>
        bool seaNew = true; void MkSea()
        {
            for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) { int i = z * N + x; bool ok = x > 2 && z > 2 && x < N - 3 && z < N - 3 && water[i] && bown[i] == 0; if (ok) for (int a = -2; a <= 2 && ok; a++) for (int b = -2; b <= 2; b++) if (a * a + b * b < 6 && (!water[i + a * N + b] || bown[i + a * N + b] != 0)) { ok = false; break; } wblock[i] = (byte)(ok ? 0 : 1); }
            for (int z = 2; z < N - 2; z++) for (int x = 2; x < N - 2; x++) { int i = z * N + x; wpen[i] = (byte)(wblock[i] == 0 && (wblock[i - 2] | wblock[i + 2] | wblock[i - 2 * N] | wblock[i + 2 * N]) != 0 ? 2 : 0); }
        }
        public bool FreeS(float x, float z) => x > 3 && z > 3 && x < N - 3 && z < N - 3 && wblock[(int)z * N + (int)x] == 0;
        public bool Free(Ent u, float x, float z) => u.d.ship ? FreeS(x, z) : Free(x, z);
        /// <summary>The nearest spot a ship can reach from there.</summary>
        public bool Sail(ref float x, ref float z) { if (FreeS(x, z)) return true; for (float r = 1; r < N * .7f; r += r < 12 ? 1 : 2) { int n = Math.Max(12, (int)(r * 1.6f)); for (int i = 0; i < n; i++) { float a = i * 2 * PI / n, X = x + Cos(a) * r, Z = z + Sin(a) * r; if (FreeS(X, Z)) { x = X; z = Z; return true; } } } return false; }
        bool Coast(Ent b) { for (int i = -8; i <= 8; i++) for (int j = -8; j <= 8; j++) if (i * i + j * j < 66 && Free(b.x + i, b.z + j)) return true; return false; }
        /// <summary>A shipyard stands in the water with its back to the land. Gives the direction of its open side.</summary>
        public bool Dock(int X0, int Z0, int w, int h, out float dir)
        {
            dir = 0; for (int i = -1; i <= w; i++) for (int j = -1; j <= h; j++) { int c = (Z0 + j) * N + X0 + i; if (X0 + i < 1 || Z0 + j < 1 || X0 + i > N - 2 || Z0 + j > N - 2) return false; if (i >= 0 && j >= 0 && i < w && j < h && (!water[c] || bown[c] != 0)) return false; }
            int best = 0; for (int s = 0; s < 4; s++) { int n = 0; for (int i = 0; i < w; i++) for (int k = 1; k <= 2; k++) { int x = s == 0 || s == 2 ? X0 + i : s == 1 ? X0 + w - 1 + k : X0 - k, z = s == 0 ? Z0 - k : s == 2 ? Z0 + h - 1 + k : Z0 + i; if (Free(x + .5f, z + .5f)) n++; } if (n > best) { best = n; dir = s == 0 ? 0 : s == 1 ? -PI / 2 : s == 2 ? PI : PI / 2; } }
            if (best < 2) return false; float ox = X0 + w / 2f + Sin(dir) * (w / 2f + 5), oz = Z0 + h / 2f + Cos(dir) * (h / 2f + 5); return FreeS(ox, oz);
        }
        public bool Free(float x, float z) => x > 1 && z > 1 && x < N - 1 && z < N - 1 && block[(int)z * N + (int)x] == 0;
        bool Los(float x0, float z0, float x1, float z1, bool fat, bool sea = false) { var block = sea ? wblock : this.block; var pen = sea ? wpen : this.pen; float d = Hyp(x1 - x0, z1 - z0); int n = Math.Max(1, (int)Math.Ceiling(d / .5f)); for (int i = 1; i <= n; i++) { float x = x0 + (x1 - x0) * i / n, z = z0 + (z1 - z0) * i / n; int k = (int)z * N + (int)x; if (block[k] != 0 || (fat && pen[k] == 2 && i > 3 && i < n - 3)) return false; } return true; }
        [NonSerialized] List<int>[] bk = Buckets(); /// <summary>After loading: the things that are only worked out on the way.</summary>
        public void Wake() { zap = new List<(float, float, float, float)>(); fields = new Dictionary<int, LinkedListNode<(int, ushort[])>>(); order = new LinkedList<(int, ushort[])>(); hash = new Dictionary<int, List<Ent>>(); spare = new Stack<List<Ent>>(); made = new Dictionary<int, (float at, bool all)>(); bk = Buckets(); }
        static List<int>[] Buckets() { var b = new List<int>[64]; for (int i = 0; i < 64; i++) b[i] = new List<int>(); return b; }
        /// <summary>Distances to one target for the whole map, shared by everybody who goes there.</summary>
        ushort[] Field(float fx, float fz, int from, bool far, bool sea = false)
        {
            var block = sea ? wblock : this.block; var pen = sea ? wpen : this.pen; int shift = sea ? N * N : 0;
            int tx = Math.Max(1, Math.Min(N - 2, (int)fx)), tz = Math.Max(1, Math.Min(N - 2, (int)fz)), key = tz * N + tx; bool big = N > 300; if (big && far) { int kx = Math.Min(N - 4, tx / 8 * 8 + 4), kz = Math.Min(N - 4, tz / 8 * 8 + 4), k2 = kz * N + kx; if (block[k2] == 0) key = k2; }
            ushort[] f = null; if (fields.TryGetValue(key + shift, out var nd0)) { order.Remove(nd0); bool ok = true; if (big) { var (at, all) = made[key + shift]; ok = (at >= penT || t - at < 5) && (all || nd0.Value.Item2[from] != ushort.MaxValue); } if (ok) { order.AddLast(nd0); return nd0.Value.Item2; } fields.Remove(key + shift); f = nd0.Value.Item2; }
            if (f != null) { } else if (order.Count >= (big ? 150 : 90)) { var old = order.First.Value; order.RemoveFirst(); fields.Remove(old.Item1); f = old.Item2; } else f = new ushort[N * N]; Array.Fill(f, ushort.MaxValue); for (int i = 0; i < 64; i++) bk[i].Clear(); f[key] = 0; bk[0].Add(key); int left = 1, d = 0; int[] O8 = { 1, -1, N, -N, N + 1, N - 1, -N + 1, -N - 1 };
            while (left > 0)
            {
                var q = bk[d % 64];
                while (q.Count > 0)
                {
                    int c = q[q.Count - 1]; q.RemoveAt(q.Count - 1); left--; if (f[c] != d) continue; bool cb = block[c] != 0; if (cb && d > 70) continue; int x = c % N; if (x < 1 || x > N - 2 || c < N || c >= N * (N - 1)) continue;
                    for (int k = 0; k < 8; k++) { int e = c + O8[k]; if (block[e] != 0 && !cb) continue; if (k > 3 && !cb) { int a = O8[k] > 0 ? N : -N, b = O8[k] - a; if (block[c + a] != 0 || block[c + b] != 0) continue; } int v = d + (k < 4 ? 10 : 14) + (pen[e] == 2 ? 40 : pen[e] == 1 ? 8 : 0); if (v < f[e] && v < 65000) { f[e] = (ushort)v; bk[v % 64].Add(e); left++; } }
                }
                d++; if (d > 65000 || big && d % 64 == 0 && f[from] != ushort.MaxValue && d > f[from] + 300) break;
            }
            made[key + shift] = (t, left <= 0); if (left > 0) for (int i = 0; i < f.Length; i++) if (f[i] >= d) f[i] = ushort.MaxValue; fields[key + shift] = order.AddLast((key + shift, f)); return f;
        }

        // ---- adding things
        public Ent AddU(string k, int pl, float x, float z)
        {
            var d = P[pl].U[k]; var u = new Ent { id = nid++, U = true, k = k, d = d, pl = pl, x = x, z = z, px = x, pz = z, h = At(N / 2f - x, N / 2f - z), hp = d.hp, mhp = d.hp, r = d.r, cd = R() * .5f, scan = R() * .4f, lx = x, lz = z };
            if (d.hover) u.air = 1; else if (d.fly) u.ammo = d.ammo; if (d.mag > 0) { u.mag = d.mag; u.ch = new float[Math.Max(1, d.tgt)]; } P[pl].made++; if ((P[pl].rank >= 4 || P[pl].nat.elite && (d.id == "commando" || d.id == "jet")) && d.w != null) { u.vet = 1; u.kv = 1; } units.Add(u); ents[u.id] = u; if (d.fly) flyers.Add(u); return u;
        }
        public Ent AddB(string k, int pl, float x, float z, bool done, int rot = 0)
        {
            var d = pl >= 0 ? P[pl].B[k] : Data.Bld(k); if (k == "idock") rot = 0; int bw = (rot & 1) == 0 ? d.bw : d.bh, bh = (rot & 1) == 0 ? d.bh : d.bw; int X0 = (int)Math.Round(x - bw / 2f), Z0 = (int)Math.Round(z - bh / 2f); if (X0 < 1 || Z0 < 1 || X0 + bw > N - 1 || Z0 + bh > N - 1) return null; if (pl < 0) for (int i = 0; i < bw; i++) for (int j = 0; j < bh; j++) if (block[(Z0 + j) * N + X0 + i] != 0) return null;
            var b = new Ent { id = nid++, k = k, d = d, pl = pl, x = X0 + bw / 2f, z = Z0 + bh / 2f, x0 = X0, z0 = Z0, hp = done ? d.hp : d.hp * .1f, mhp = d.hp, prog = done ? 1 : 0, r = Math.Min(bw, bh) / 2f, rot = (byte)(rot & 3), h = (rot & 3) * PI / 2, scan = R() * .5f, sw = d.sw != null && pl >= 0 ? P[pl].nat.swCd : 0, skin = nid };
            for (int i = 0; i < bw; i++) for (int j = 0; j < bh; j++) { int c = (Z0 + j) * N + X0 + i; block[c] = 1; bown[c] = b.id; } blds.Add(b); ents[b.id] = b; if (k == "idock" && Dock(X0, Z0, bw, bh, out var dh)) b.h = dh; if (k == "idock") seaNew = true; MkPen(); foreach (var u in units) if (!u.d.fly && !Free(u, u.x, u.z)) Unstick(u); if (done) Power(); return b;
        }
        void Unstick(Ent u) { for (int r = 1; r < 14; r++) for (int a = 0; a < 16; a++) { float x = u.x + Cos(a * PI / 8) * r, z = u.z + Sin(a * PI / 8) * r; if (Free(u, x, z)) { u.x = x; u.z = z; return; } } }
        public bool CanPlace(string k, int pl, float x, float z, int rot = 0)
        {
            var d = P[pl].B[k]; if (k == "idock") rot = 0; int bw = (rot & 1) == 0 ? d.bw : d.bh, bh = (rot & 1) == 0 ? d.bh : d.bw; int X0 = (int)Math.Round(x - bw / 2f), Z0 = (int)Math.Round(z - bh / 2f); if (X0 < 3 || Z0 < 3 || X0 + bw > N - 3 || Z0 + bh > N - 3) return false; if (k == "idock") { if (!map.Ships || !Dock(X0, Z0, bw, bh, out _)) return false; } else for (int i = -2; i < bw + 2; i++) for (int j = -2; j < bh + 2; j++) if (block[(Z0 + j) * N + X0 + i] != 0) return false;
            float cx = X0 + bw / 2f, cz = Z0 + bh / 2f; if (P[pl].seen[((int)cz >> 1) * F + ((int)cx >> 1)] == 0 && !(d.id == "idock" && !P[pl].human)) return false; foreach (var u in units) if (u.pl != pl && !u.d.fly && Math.Abs(u.x - cx) < bw / 2f + 1 && Math.Abs(u.z - cz) < bh / 2f + 1) return false; if (d.drop) foreach (var p in piles) if (p.amt > 0 && Hyp(p.x - cx, p.z - cz) < 6) return false; return true;
        }
        public bool Has(int pl, string k) { foreach (var b in blds) if (b.pl == pl && b.k == k && b.prog >= 1) return true; return false; }
        public bool ReqOk(int pl, string k) { foreach (var r in P[pl].B[k].req) if (!Has(pl, r)) return false; return true; }
        /// <summary>A building that needs power stands still while its owner is short of it. HQ, reactors and the unloading of supplies go on, so that nobody is stuck for good.</summary>
        public bool Off(Ent b) => b.pl >= 0 && !b.U && b.prog >= 1 && b.d.pw < 0 && P[b.pl] != null && P[b.pl].low;
        void Power() { foreach (var p in P) { if (p == null) continue; p.pw = 0; p.use = 0; } foreach (var b in blds) if (b.pl >= 0 && b.prog >= 1) { var p = P[b.pl]; if (p == null) continue; if (b.d.pw > 0) p.pw += b.d.pw * (p.Has("overload") ? 1.5f : 1); else p.use -= b.d.pw; } foreach (var p in P) if (p != null) p.low = p.use > p.pw; }

        // ---- orders from players
        readonly List<Ent> us = new List<Ent>();
        void Pick(int pl, IList<int> ids) { us.Clear(); foreach (int i in ids) { var u = Get(i); if (u != null && u.U && u.pl == pl) us.Add(u); } }
        void Give(Ent u, Ord o, bool add) { if (add && u.ord.k != O.Idle) u.q.Add(o); else { u.q.Clear(); SetOrd(u, o); } }
        /// <summary>pace: everybody keeps the speed of the slowest, and whoever starts further back hurries, so that they arrive together. Planes fly on alone, ships only wait for ships.</summary>
        public void Move(int pl, IList<int> ids, float x, float z, bool attack = false, bool add = false, bool pace = false)
        {
            Pick(pl, ids); us.Sort((a, b) => a.d.r.CompareTo(b.d.r)); float gap = 0; foreach (var u in us) gap = Math.Max(gap, u.d.ar == Ar.Inf ? u.d.r * 2 + .5f : Math.Max(u.d.r * 2 + .5f, Body(u.d).l * 2 + .4f)); int n = (int)Math.Ceiling(Math.Sqrt(us.Count)); float land = 99, sea = 99, late = 0, lateS = 0; if (pace) { foreach (var u in us) if (Paced(u)) if (u.d.ship) sea = Math.Min(sea, u.d.sp); else land = Math.Min(land, u.d.sp); foreach (var u in us) if (Paced(u)) { float w = Hyp(x - u.x, z - u.z) / u.d.sp; if (u.d.ship) lateS = Math.Max(lateS, w); else late = Math.Max(late, w); } } float Pace(Ent u) { if (!pace || !Paced(u)) return 0; float m = u.d.ship ? sea : land, l = u.d.ship ? lateS : late; if (u.d.sp <= m) return 0; return add || l < .1f ? m : Cl(Hyp(x - u.x, z - u.z) / l, m, u.d.sp); } var sl = new List<(float x, float z)>(); for (int i = 0; i < us.Count; i++) sl.Add(((i % n - (n - 1) / 2f) * gap, (i / n - (n - 1) / 2f) * gap));
            foreach (var u in us) { int b = 0; float bd = 1e9f; for (int i = 0; i < sl.Count; i++) { float d = Hyp(x + sl[i].x - u.x, z + sl[i].z - u.z); if (d < bd) { bd = d; b = i; } } var s = sl[b]; sl.RemoveAt(b); float X = Cl(x + s.x, 2, N - 2), Z = Cl(z + s.z, 2, N - 2); if (u.d.ship) Sail(ref X, ref Z); else if (!Free(X, Z)) { X = x; Z = z; } Give(u, new Ord(attack && u.d.w != null ? O.AMove : O.Move) { x = X, z = Z, gx = x, gz = z, hasG = true, v = Pace(u) }, add); }
        }
        static bool Paced(Ent u) => u.U && u.d.sp > 0 && (!u.d.fly || u.d.hover);
        public void Attack(int pl, IList<int> ids, int t, bool add = false) { Pick(pl, ids); var q = Get(t); foreach (var u in us) if (u.d.w != null && !(u.d.w.arm && !Emit(q)) && !(u.d.w.dr && !(q != null && q.d.drone))) Give(u, new Ord(O.Attack) { t = t }, add); }
        public void Stop(int pl, IList<int> ids) { Pick(pl, ids); foreach (var u in us) { u.q.Clear(); SetOrd(u, new Ord(O.Idle)); } }
        public void Harvest(int pl, IList<int> ids, int pile, bool add = false) { Pick(pl, ids); foreach (var u in us) if (u.d.carry > 0) Give(u, new Ord(O.Harvest) { t = pile }, add); }
        public void Repair(int pl, IList<int> ids, int t, bool add = false) { Pick(pl, ids); foreach (var u in us) if (u.d.builder) Give(u, new Ord(O.Repair) { t = t }, add); }
        /// <summary>Can this soldier or vehicle go into that house, tunnel or transport?</summary>
        public bool CanEnter(Ent u, Ent b) { if (u == null || b == null || !u.U || u == b || u.d.fly || b.hp <= 0) return false; if (b.d.tunnel) return b.pl == u.pl && b.prog >= 1 && P[u.pl].tunnel.Count < 12; if (b.d.hold == 0 || (u.d.ar != Ar.Inf && !(b.k == "lander" && !u.d.ship && !u.d.sup))) return false; return (b.pl == u.pl || (!b.U && b.pl < 0)) && b.Room >= Ent.Size(u); }
        public void Enter(int pl, IList<int> ids, int t, bool add = false) { Pick(pl, ids); var b = Get(t); foreach (var u in us) if (CanEnter(u, b)) Give(u, new Ord(O.Enter) { t = t }, add); }
        /// <summary>Everybody out.</summary>
        public void Evac(int pl, int t)
        {
            var b = Get(t); if (b == null || b.pl != pl) return; if (b.d.tunnel) { foreach (var u in P[pl].tunnel) { ExitPos(b, u); Back(u); } P[pl].tunnel.Clear(); return; } if (b.inside == null || (b.U && b.d.fly && !Free(b.x, b.z)) || (b.d.ship && !Coast(b))) return; Empty(b);
        }
        void Back(Ent u) { u.box = 0; units.Add(u); ents[u.id] = u; if (u.d.fly) flyers.Add(u); u.px = u.x; u.pz = u.z; u.q.Clear(); SetOrd(u, new Ord(O.Idle)); }
        void Empty(Ent b, float hurt = 0) { if (b.inside == null) return; int i = 0; foreach (var u in b.inside) { if (b.U) { u.x = b.x + Cos(i * 2.4f) * (b.r + .8f); u.z = b.z + Sin(i * 2.4f) * (b.r + .8f); if (!Free(u.x, u.z)) Unstick(u); } else ExitPos(b, u); i++; if (hurt > 0) u.hp = Math.Max(1, u.hp - u.mhp * hurt); Back(u); ev.Add(new Ev { k = "pop", x = u.x, z = u.z }); } b.inside = null; if (!b.U && b.d.neutral) b.pl = -1; }
        void GoIn(Ent u, Ent b)
        {
            units.Remove(u); if (u.d.fly) flyers.Remove(u); ents.Remove(u.id); ev.Add(new Ev { k = "enter", id = u.id }); if (b.d.tunnel) { P[u.pl].tunnel.Add(u); return; } (b.inside ??= new List<Ent>()).Add(u); u.box = b.id; if (!b.U && b.pl < 0) { b.pl = u.pl; b.th = b.h; }
        }
        public Ent Build(int pl, IList<int> ids, string k, float x, float z, bool add = false, int rot = 0)
        {
            var p = P[pl]; if (!p.B.TryGetValue(k, out var d) || Array.IndexOf(p.nat.blds, k) < 0 || p.money < d.cost || !ReqOk(pl, k) || !CanPlace(k, pl, x, z, rot)) return null; Pick(pl, ids); bool any = false; foreach (var u in us) any |= u.d.builder; if (!any || noSup && d.sw != null) return null; if (dry) { may = true; return null; } p.money -= d.cost; var b = AddB(k, pl, x, z, false, rot); ev.Add(new Ev { k = "place", id = b.id, pl = pl, x = b.x, z = b.z }); Pick(pl, ids); foreach (var u in us) if (u.d.builder) Give(u, new Ord(O.Repair) { t = b.id }, add); return b;
        }
        public bool SupAlive(int pl) { foreach (var u in units) if (u.pl == pl && u.d.sup) return true; foreach (var u in P[pl].tunnel) if (u.d.sup) return true; foreach (var b in blds) if (b.pl == pl) { foreach (var q in b.make) if (!q.up && P[pl].U[q.u].sup) return true; if (b.inside != null) foreach (var u in b.inside) if (u.d.sup) return true; } foreach (var u in units) if (u.pl == pl && u.inside != null) foreach (var q in u.inside) if (q.d.sup) return true; return false; }
        public bool Train(int pl, int bid, string k)
        {
            var b = Get(bid); var p = P[pl]; if (b == null || b.pl != pl || b.prog < 1) return false; var up = Data.UpOf(k);
            if (up != null) { if (up.at != b.k || p.ups.ContainsKey(k) || p.money < up.cost) return false; if (dry) return true; p.money -= up.cost; p.ups[k] = .5f; b.make.Add(new Q { u = k, up = true, t = up.t }); return true; }
            if (Array.IndexOf(b.d.mk, k) < 0) return false; var d = p.U[k]; if (p.rank < RankOf(p, k) || (d.One && SupAlive(pl)) || p.money < d.cost || b.make.Count >= 9) return false; if (b.d.pads > 0 && !d.hover) { int c = 0; foreach (var q in b.make) if (!q.up && !p.U[q.u].hover) c++; foreach (var u in units) if (u.home == b.id && !u.d.hover) c++; if (c >= b.d.pads) return false; } if (dry) return true; p.money -= d.cost; b.make.Add(new Q { u = k, t = d.t }); return true;
        }
        public static int RankOf(Player p, string k) => p.nat.rk.TryGetValue(k, out var r) ? r : k == "destroyer" ? 3 : k == "frigate" ? 2 : 0;
        public void Cancel(int pl, int bid, int i) { var b = Get(bid); if (b == null || b.pl != pl || i >= b.make.Count) return; var q = b.make[i]; b.make.RemoveAt(i); P[pl].money += q.up ? Data.UpOf(q.u).cost : P[pl].U[q.u].cost; if (q.up) P[pl].ups.Remove(q.u); }
        public void Rally(int pl, int bid, float x, float z) { var b = Get(bid); if (b != null && b.pl == pl) { b.rally = true; b.rx = x; b.rz = z; } }
        public void Sell(int pl, int bid) { var b = Get(bid); if (b == null || b.pl != pl || b.U || b.d.neutral) return; P[pl].money += (float)Math.Round(b.d.cost * (b.prog < 1 ? 1 : .5f)); foreach (var q in b.make) if (!q.up) P[pl].money += P[pl].U[q.u].cost; Kill(b, null, true); }
        /// <summary>A missile of the super weapon takes what is left in the store, the rest is paid.</summary>
        public bool CanLaunch(int pl) => CanSpend(pl, P[pl].nat.swCost);
        public bool CanSpend(int pl, float c) => P[pl].ammo >= c;
        void Spend(int pl, float all) { var p = P[pl]; p.ammo = Math.Max(0, p.ammo - all); if (p.ammo <= 0) ev.Add(new Ev { k = "dry", pl = pl }); }
        /// <summary>Automatic purchases of a depot: comfortable, but the truck costs a quarter more. It orders when the store falls below this.</summary>
        public const float AutoAt = 1800; public static float AutoPrice(Player p) => (float)Math.Round(p.U["atruck"].cost * 1.25f / 50) * 50;
        public void AutoAmmo(int pl, int id, bool on) { var b = Get(id); if (b != null && b.pl == pl && b.k == "iammo") b.auto = on; }
        void Buy(Ent b) { var p = P[b.pl]; float c = AutoPrice(p); if (p.ammo >= AutoAt || p.money < c || b.make.Count > 0) return; int n = 0; foreach (var u in units) if (u.pl == b.pl && u.k == "atruck") n++; foreach (var q in blds) if (q.pl == b.pl && q.k == "iammo") n += q.make.Count; if (n > 0 && p.ammo + n * Real.Truck >= AutoAt) return; p.money -= c; p.spent += c; b.make.Add(new Q { u = "atruck", t = p.U["atruck"].t }); }
        public bool Super(int pl, int bid, float x, float z) { var b = Get(bid); if (b == null || b.pl != pl || b.d.sw == null || b.prog < 1 || b.sw > 0 || P[pl].low || !CanLaunch(pl)) return false; if (dry) return true; Spend(pl, P[pl].nat.swCost); b.sw = P[pl].nat.swCd; strikes.Add(MkStrike(b.d.sw, pl, x, z, b)); ev.Add(new Ev { k = "launch", s = b.d.sw, pl = pl, x = b.x, z = b.z, ax = x, az = z, id = b.id }); return true; }
        public static Pw PwOf(Player p, string id) { foreach (var a in p.nat.pw) if (a.id == id) return a; return null; }
        public bool Learn(int pl, string id) { var p = P[pl]; var a = PwOf(p, id); if (a == null || p.pts < 1 || p.rank < a.rank || p.Ab(id) >= a.lv) return false; if (dry) return true; p.pts--; p.ab[id] = p.Ab(id) + 1; if (!p.cds.ContainsKey(id)) p.cds[id] = 0; ev.Add(new Ev { k = "learn", pl = pl, s = id }); return true; }
        /// <summary>A power needs eyes on the place at this moment. Only the reconnaissance itself goes into the dark.</summary>
        /// <summary>Powers are ordered from the command headquarters. Without one that is finished nobody can use them.</summary>
        public bool HasHq(int pl) { foreach (var b in blds) if (b.pl == pl && b.k == "ihq" && b.prog >= 1 && b.hp > 0) return true; return false; }
        public bool CanAim(int pl, string ty, float x, float z) => ty == "scan" || Data.Kinds[ty].self || x >= 1 && z >= 1 && x <= N - 1 && z <= N - 1 && Vis(pl, x, z);
        public bool Ability(int pl, string id, float x, float z)
        {
            var p = P[pl]; var a = PwOf(p, id); int lv = p.Ab(id); if (a == null || lv < 1 || p.Cd(id) > 0 || !CanSpend(pl, a.Cost) || !HasHq(pl)) return false; var K = Data.Kinds[a.ty]; if (K.self) { x = p.sx; z = p.sz; } else { if (x < 1 || z < 1 || x > N - 1 || z > N - 1) return false; if (!CanAim(pl, a.ty, x, z) || K.see && a.ty != "dome" && a.ty != "mines" && !Free(x, z)) return false; if (a.ty == "hole" && !CanPlace("rtunnel", pl, x, z)) return false; }
            if (dry) return true; p.cds[id] = K.cd; Spend(pl, a.Cost); Cast(pl, a.ty, lv, x, z); ev.Add(new Ev { k = "ability", s = id, s2 = a.ty, pl = pl, x = x, z = z, n = lv }); return true;
        }
        void SetOrd(Ent u, Ord o) { u.ord = o; u.tg = 0; u.stall = 0; u.look = 0; if (o.k == O.Idle) { u.gx = u.x; u.gz = u.z; u.hasG = true; } }
        void Next(Ent u) { if (u.q.Count > 0) { var o = u.q[0]; u.q.RemoveAt(0); SetOrd(u, o); } else SetOrd(u, new Ord(O.Idle)); }
        /// <summary>From the building's own frame (x to its right, z out of its front) to the map.</summary>
        public static void Loc(Ent b, float lx, float lz, out float x, out float z) { float c = Cos(b.Hd), n = Sin(b.Hd); x = b.x + lx * c + lz * n; z = b.z - lx * n + lz * c; }
        static void UnLoc(Ent b, float x, float z, out float lx, out float lz) { float c = Cos(b.Hd), n = Sin(b.Hd), dx = x - b.x, dz = z - b.z; lx = dx * c - dz * n; lz = dx * n + dz * c; }
        void ExitPos(Ent b, Ent u)
        {
            if (u.d.ship) { u.h = b.h; u.x = b.x + Sin(b.h) * (b.d.bh / 2f + 4); u.z = b.z + Cos(b.h) * (b.d.bh / 2f + 4); Sail(ref u.x, ref u.z); return; }
float off = u.d.ar == Ar.Inf ? 1.6f : Math.Max(1.6f, Body(u.d).l + .3f), a0 = b.Hd, sx = Sin(a0), sz = Cos(a0), bx = b.x + sx * (b.d.bh / 2f + off), bz = b.z + sz * (b.d.bh / 2f + off); u.h = Wrap(a0); if (Free(bx, bz)) { float side = (R() - .5f) * 2; u.x = bx + sz * side; u.z = bz - sx * side; if (!Free(u.x, u.z)) { u.x = bx; u.z = bz; } return; }
            u.x = b.x; u.z = b.z; for (float r = Math.Max(b.d.bw, b.d.bh) / 2f + 1; r < 14; r++) for (int a = 0; a < 20; a++) { float x = b.x + Cos(a * .314f) * r, z = b.z + Sin(a * .314f) * r; if (Free(x, z)) { u.x = x; u.z = z; return; } }
        }

        // ---- one step of the world
        readonly List<Ent> tmp = new List<Ent>();
        public void Step()
        {
            tick++; t += DT; foreach (var l in hash.Values) { l.Clear(); spare.Push(l); } hash.Clear(); foreach (var u in units) { if (u.d.fly) continue; int k = ((int)u.z >> 2) * 1024 + ((int)u.x >> 2); if (!hash.TryGetValue(k, out var a)) hash[k] = a = spare.Count > 0 ? spare.Pop() : new List<Ent>(); a.Add(u); }
            if (tick % 6 == 0) Vision(); if (tick % 15 == 0) Slow(); tmp.Clear(); tmp.AddRange(blds); foreach (var b in tmp) if (b.hp > 0) StepB(b); tmp.Clear(); tmp.AddRange(units); for (int i = 0; i < tmp.Count; i++) { var u = tmp[i]; if (u.hp > 0 && u.box == 0) StepU(u); }
            for (int i = 0; i < zap.Count; i++) { var q = zap[i]; ev.Add(new Ev { k = "boom", x = q.x, z = q.z, r = q.r, big = true }); Boom(q.x, q.z, q.r, q.d, Dt.Blast, null, true, null, -1); } zap.Clear(); Separate(); StepShots(); StepZones(); StepStrikes(); foreach (var p in P) foreach (var a in p.nat.pw) if (p.cds.TryGetValue(a.id, out var c) && c > 0) p.cds[a.id] = c - DT; if (tick % 15 == 3 && winner < 0) { if (surv != null) StepSurv(); Judge(); }
        }
        /// <summary>Whoever has no base left is out. The last team standing wins.</summary>
        [NonSerialized] List<(float x, float z, float r, float d)> zap = new List<(float, float, float, float)>();
        void Judge()
        {
            foreach (var p in P) { if (p.dead || p.wild) continue; bool any = false; foreach (var b in blds) if (b.pl == p.i && !b.d.neutral && !b.d.tunnel && b.k != "iammo") { any = true; break; } if (any) continue; p.dead = true; ev.Add(new Ev { k = "out", pl = p.i }); if (P.Length > 2) { tmp.Clear(); foreach (var e in units) if (e.pl == p.i) tmp.Add(e); foreach (var e in blds) if (e.pl == p.i) tmp.Add(e); foreach (var e in tmp.ToArray()) { if (e.hp <= 0) continue; if (!e.U && e.d.neutral) { Empty(e); e.pl = -1; } else Kill(e, null); } } }
            int team = -1; bool more = false; foreach (var p in P) if (!p.dead) { if (team < 0) team = p.team; else if (team != p.team) more = true; } if (!more) { winner = Math.Max(0, team); ev.Add(new Ev { k = "over", n = winner }); }
        }
        void Near(float x, float z, float r, Action<Ent> fn) { int a = Math.Max(0, (int)(x - r) >> 2), b = (int)(x + r) >> 2, c = Math.Max(0, (int)(z - r) >> 2), d = (int)(z + r) >> 2; for (int j = c; j <= d; j++) for (int i = a; i <= b; i++) if (hash.TryGetValue(j * 1024 + i, out var L)) for (int q = 0; q < L.Count; q++) fn(L[q]); }
        void Slow()
        {
            Power(); if (tick % 150 == 0) foreach (var p in P) p.hist.Add(new[] { p.mined, 0f, p.killed, p.lost }); if (tick % 150 == 0) foreach (var u in units) if (u.d.w != null) P[u.pl].hist[P[u.pl].hist.Count - 1][1] += u.d.cost / u.d.num;
            foreach (var b in blds)
            {
                if (b.k == "derrick")
                {
                    if (b.pl >= 0) { float g = (float)Math.Round(12 * P[b.pl].inc); P[b.pl].money += g; P[b.pl].mined += g; } int w = -1; bool mix = false; Near(b.x, b.z, 5.5f, u => { if (u.d.cap && Hyp(u.x - b.x, u.z - b.z) < 5.5f) { if (w < 0) w = u.pl; else if (P[w].team != P[u.pl].team) mix = true; } });
                    if (w >= 0 && !mix && !Ally(w, b.pl)) { if (b.capBy != w) { b.capBy = w; b.cap = 0; } b.cap++; if (b.cap >= 7) { b.pl = w; b.cap = 0; ev.Add(new Ev { k = "capture", pl = w, x = b.x, z = b.z, id = b.id }); } } else b.cap = 0;
                }
                if (b.pl >= 0 && b.prog >= 1 && (b.k == "ifactory" || b.d.tunnel)) Near(b.x, b.z, 9, u => { if (Ally(u.pl, b.pl) && u.hp < u.mhp) u.hp = Math.Min(u.mhp, u.hp + u.mhp * .03f); });
            }
            foreach (var u in units)
            {
                if (u.d.stealth && !u.d.veil) { bool q = false; Near(u.x, u.z, 7.5f, o => { if (Foe(o.pl, u.pl)) q = true; }); foreach (var b in blds) if (Foe(b.pl, u.pl) && b.d.gun != null && b.prog >= 1 && Hyp(b.x - u.x, b.z - u.z) < 10) q = true; if (q) u.spot = Math.Max(u.spot, t + 1.3f); }
                if (P[u.pl].nat.horde) { int c = 0; Near(u.x, u.z, 7, o => { if (o.pl == u.pl && o.d.w != null) c++; }); u.horde = c >= 6; } if (u.vet >= 3 || (P[u.pl].Has("repair") && u.d.ar != Ar.Inf)) u.hp = Math.Min(u.mhp, u.hp + u.mhp * .012f);
            }
        }
        /// <summary>How strong the storm is right now, 0 to 1. It comes and goes.</summary>
        void Vision()
        {
            Signals();
            foreach (var v in tVis) if (v != null) Array.Clear(v, 0, v.Length);
            void Mark(Player p, float x, float z, float r) { float R = r / 2, cx = x / 2, cz = z / 2; int a = Math.Max(0, (int)Math.Ceiling(cz - R)), b = Math.Min(F - 1, (int)Math.Floor(cz + R)); var V = p.vis; var S = p.seen; for (int j = a; j <= b; j++) { float w = (float)Math.Sqrt(Math.Max(0, R * R - (j - cz) * (j - cz))); int x0 = Math.Max(0, (int)Math.Ceiling(cx - w)), x1 = Math.Min(F - 1, (int)Math.Floor(cx + w)); for (int i = x0; i <= x1; i++) { V[j * F + i] = 1; S[j * F + i] = 1; } } }
            foreach (var u in units) Mark(P[u.pl], u.x, u.z, Eye(u)); foreach (var b in blds) if (b.pl >= 0) Mark(P[b.pl], b.x, b.z, b.prog < 1 ? 8 : b.d.sight);
            foreach (var q in P) if (q.nat.known && !q.dead && !q.wild) foreach (var o in P) if (o.team != q.team) Mark(o, q.sx, q.sz, 12);
            foreach (var z in zones) if (z.k == "scan") { Mark(P[z.pl], z.x, z.z, z.r); foreach (var u in units) if (u.d.stealth && Foe(u.pl, z.pl) && Hyp(u.x - z.x, u.z - z.z) < z.r) u.spot = t + 1; }
            foreach (var q in units) if (q.d.detect && q.emp <= t && !(q.d.emit && q.roff)) foreach (var u in units) if (u.d.stealth && Foe(u.pl, q.pl) && Hyp(u.x - q.x, u.z - q.z) < (u.d.veil ? Radar(q, u) : q.d.kind != null || q.k == "recon" ? 0 : 26)) u.spot = t + 1;
            foreach (var u in units) if (u.d.still && u.d.stealth && u.mv > .3f) u.spot = Math.Max(u.spot, t + 1.5f);
            // the radar of an air defence tower finds drones too
            foreach (var b in blds) if (b.k == "iflak" && b.prog >= 1 && !Off(b)) foreach (var u in flyers) if (u.d.veil && Foe(u.pl, b.pl) && Hyp(u.x - b.x, u.z - b.z) < (u.d.drone ? 32 : 24)) u.spot = t + 1;
        }
        public bool Vis(int pl, float x, float z) { int i = (int)x >> 1, j = (int)z >> 1; return i >= 0 && j >= 0 && i < F && j < F && P[pl].vis[j * F + i] != 0; }
        public bool Seen(int pl, float x, float z) { int i = (int)x >> 1, j = (int)z >> 1; return i >= 0 && j >= 0 && i < F && j < F && P[pl].seen[j * F + i] != 0; }
        public bool Sees(int pl, Ent e) => Vis(pl, e.x, e.z) && (Ally(e.pl, pl) || !Hidden(e));
        /// <summary>Invisible at this moment: drones always, a radar vehicle while it stands, a stealth aircraft in flight. Until a radar finds them.</summary>
        public bool Hidden(Ent e) => e.U && e.d.stealth && t > e.spot && !(e.d.fly && !e.d.hover && e.air == 0);
        /// <summary>Does a radar of this side look at the sky there?</summary>
        public bool Radars(int pl, float x, float z) { foreach (var q in units) if (q.d.detect && Ally(q.pl, pl) && q.emp <= t) { float r = q.k == "radar" ? 44 : q.k == "recon" ? 30 : 34; if (!(q.d.emit && !Emit(q)) && Hyp(x - q.x, z - q.z) < r * .75f) return true; } foreach (var b in blds) if (b.k == "iflak" && b.prog >= 1 && Ally(b.pl, pl) && !Off(b) && Hyp(x - b.x, z - b.z) < 24) return true; return false; }
        public float Dist(float x, float z, Ent e) { if (!e.U) return Hyp(Math.Max(0, Math.Abs(x - e.x) - e.W / 2f), Math.Max(0, Math.Abs(z - e.z) - e.H / 2f)); return Hyp(x - e.x, z - e.z) - e.d.r; }
        public float Dist(Ent u, Ent e) => Dist(u.x, u.z, e);
        /// <summary>Weapons that shoot straight ahead, from the ground at something on the ground. Artillery goes over everything, and so does what flies.</summary>
        static bool Flat(Ent u, Wpn w, Ent e) => w.min <= 0 && w.fx != Fx.Arc && !w.arm && !w.dr && !u.Fly && !e.Fly && !u.d.ship && !e.d.ship && !(u.U && u.d.fly);
        /// <summary>Is the line of fire open? Rocks close it for everybody. Buildings close it for whoever stands on the ground, not for towers and people at the windows of a house.</summary>
        public bool Clear(Ent u, Ent e)
        {
            float X = e.x, Z = e.z; if (!e.U) { X = Cl(u.x, e.x - e.W / 2f + .2f, e.x + e.W / 2f - .2f); Z = Cl(u.z, e.z - e.H / 2f + .2f, e.z + e.H / 2f - .2f); } bool high = !u.U || u.box != 0; float dx = X - u.x, dz = Z - u.z, d = Hyp(dx, dz); int n = (int)(d / .6f), own = u.U ? u.box : u.id, last = -1;
            for (int i = 1; i < n; i++) { int c = (int)(u.z + dz * i / n) * N + (int)(u.x + dx * i / n); if (c == last) continue; last = c; if (rock[c]) return false; if (high) continue; int b = bown[c]; if (b == 0 || b == e.id || b == own || b == e.box) continue; var q = Get(b); if (q != null && q.prog >= 1 && q.k != "derrick") return false; } return true;
        }
        /// <summary>The same for the unit's present target, looked at three times a second.</summary>
        bool Open(Ent u, Ent e, Wpn w) { if (!Flat(u, w, e)) return true; if (u.clI != e.id || t > u.clT) { u.clI = e.id; u.clT = t + .3f; u.clr = Clear(u, e); } return u.clr; }
        Ent acB; float acS;
        /// <summary>The best target in range: near, and one this weapon is good against.</summary>
        public Ent Acquire(Ent u, Wpn w, float rg)
        {
            if (w.arm) return Listen(u.pl, u.x, u.z, rg); acB = null; acS = 1e9f; int pl = u.pl;
            void Tr(Ent e, bool air)
            {
                if (e.para > 0 || w.dr && !e.d.drone || e.id == sk1 || e.id == sk2 || !Foe(pl, e.pl) || e.hp <= 0 || !Sees(pl, e)) return; float d = Dist(u, e), R = air ? Math.Max(rg, w.rga) : rg; if (d > R || (w.min > 0 && d < w.min)) return; var ar = e.Armour; float m = Data.Mul(w.ty, ar); if (ar == Ar.Inf) m *= w.infx; if (air && w.aird > 0) m = 1; if (m < .01f) return;
                float s = d / (m + .12f); if (!e.U && e.d.gun == null && e.inside == null) s = s * 2 + 22; if (e.U && e.d.w == null) s = s * 1.4f + 6; if (u.tg == e.id) s *= .7f; if (u.pref == e.id) s *= .4f; if (s < acS && (!Flat(u, w, e) || Clear(u, e))) { acS = s; acB = e; }
            }
            Near(u.x, u.z, rg + 2, e => Tr(e, false)); foreach (var e in flyers) if (e.air == 0) Tr(e, false); else if (w.air) Tr(e, true); foreach (var b in blds) if (b.pl >= 0 && b.k != "derrick" && Math.Abs(b.x - u.x) < rg + 8 && Math.Abs(b.z - u.z) < rg + 8) Tr(b, false); return acB;
        }
        /// <summary>The ammunition depot of a player, finished or not.</summary>
        public Ent DepotOf(int pl) { foreach (var b in blds) if (b.pl == pl && b.k == "iammo") return b; return null; }
        Ent DepotFor(Ent u) { Ent q = null; float bd = 1e9f; foreach (var b in blds) if (b.pl == u.pl && b.k == "iammo") { float d = Dist(u, b) + (b.prog < 1 ? 9999 : 0); if (d < bd) { bd = d; q = b; } } return q; }
        /// <summary>Every shot takes ammunition from the store. When it is empty nothing fires until a truck brings more.</summary>
        public bool Pay(int pl, float c)
        {
            if (pl < 0) return true; var p = P[pl]; if (p.ammo > 0) { p.ammo -= c; if (p.ammo <= 0) { p.ammo = 0; ev.Add(new Ev { k = "dry", pl = pl }); } return true; }
            if (t - p.broke > 25) { p.broke = t; ev.Add(new Ev { k = "noshot", pl = pl }); } return false;
        }
        public void Fire(Ent u, Ent e, Wpn w)
        {
            if (w.ty == Dt.Sam && u.d.mag > 0 && !Take(u, 1, 0)) return; if (!u.d.sup && !Pay(u.pl, Real.Price(w))) return; var p = P[u.pl]; float d = w.d * (1 + .12f * u.vet); if (w.ty == Dt.Shell && u.U && p.Has("shells")) d *= 1.25f; if ((w.ty == Dt.Bullet || w.ty == Dt.Cmd) && u.U && p.Has("rounds")) d *= 1.25f; if (u.d.fly && p.Has("warheads")) d *= 1.25f; if (u.horde) d *= 1.2f; if (u.bst > t) d *= 1.35f; if (u.d.stealth && !u.d.veil) u.spot = t + 3; var ar = e.Armour; if (ar == Ar.Inf) d *= w.infx; bool air = e.Fly; if (w.ty == Dt.Sam && u.jam > t && R() < .5f) { ev.Add(new Ev { k = "imiss", x = e.x, z = e.z, ax = u.x, az = u.z, y = 9 }); return; } if (w.dr) { if (e.d.sup) d *= .35f; if (u.d.kind == "jam") e.lost = t + 1.5f; }
            if (w.arm) Warn(e);
            if (w.ty == Dt.Bullet || w.ty == Dt.Toxin || w.ty == Dt.Cmd || w.ty == Dt.Laser) { ev.Add(new Ev { k = "shot", fx = w.fx, id = u.box != 0 ? u.box : u.id, id2 = e.id, ax = u.x, az = u.z, x = e.x, z = e.z, air = air, big = u.box != 0, pl = u.pl }); if (w.aoe > 0) Boom(e.x, e.z, w.aoe, d, w.ty, u); else Hurt(e, d, w.ty, u, u.pl); return; }
            for (int i = 0; i < w.burst; i++) { float sp = w.spread; shots.Add(new Shot { x = u.x, z = u.z, y = u.d.alt > 0 ? u.d.alt : u.d.fly ? 9 : u.box != 0 ? 2.6f : 1.2f, x0 = u.x, z0 = u.z, tx = e.x + (R() - .5f) * sp * 2, tz = e.z + (R() - .5f) * sp * 2, t = e.id, home = sp <= 0 && (w.fx == Fx.Rocket || air || w.fx == Fx.Shell), w = w, d = air && w.aird > 0 ? w.aird : d, src = u.id, box = u.box, pl = u.pl, wait = w.gap * i, side = w.burst == 2 ? (i > 0 ? 1 : -1) : 0, air = air, low = Flat(u, w, e), id = nid++ }); }
        }
        void StepShots()
        {
            for (int i = shots.Count - 1; i >= 0; i--)
            {
                if (i >= shots.Count) continue; var s = shots[i]; if (s.wait > 0) { s.wait -= DT; var o = Get(s.box != 0 ? s.box : s.src); if (o != null) { s.x = s.x0 = o.x; s.z = s.z0 = o.z; } else if (s.wait > .01f && s.w.burst > 2) shots.RemoveAt(i); continue; }
                if (!s.go) { s.go = true; s.D = Math.Max(1, Hyp(s.tx - s.x, s.tz - s.z)); ev.Add(new Ev { k = "fire", fx = s.w.fx, id = s.box != 0 ? s.box : s.src, x = s.x, z = s.z, r = s.side, a = At(s.tx - s.x, s.tz - s.z), big = s.w.burst > 2, b = s.box != 0 }); }
                var e = s.home ? Get(s.t) : null; if (s.w.arm && Seek(i, s, ref e)) continue; if (e != null && e.hp > 0) { s.tx = e.x; s.tz = e.z; } float dx = s.tx - s.x, dz = s.tz - s.z, d = Hyp(dx, dz), v = s.w.v * DT;
                if (d <= v + .3f)
                {
                    shots.RemoveAt(i); s.x = s.tx; s.z = s.tz; var src = Get(s.src);
                    if (s.air) { if (e != null && e.hp > 0 && !(e.d.fly && !e.d.drone && e.pl >= 0 && P[e.pl].nat.dodge > 0 && R() < P[e.pl].nat.dodge)) Hurt(e, s.d, s.w.aird > 0 ? Dt.Raw : s.w.ty, src, s.pl); ev.Add(new Ev { k = "hit", s = "air", x = s.x, z = s.z, y = e?.y ?? 8 }); }
                    else { if (e != null && e.hp > 0) { Hurt(e, s.d, s.w.ty, src, s.pl); if (s.w.aoe > 0) Boom(s.x, s.z, s.w.aoe, s.d * .45f, s.w.ty, src, false, e, s.pl); } else Boom(s.x, s.z, s.w.aoe > 0 ? s.w.aoe : .8f, s.d * .8f, s.w.ty, src, false, null, s.pl); ev.Add(new Ev { k = "hit", fx = s.w.fx, x = s.x, z = s.z, big = s.w.aoe > 2, b = e != null && !e.U }); }
                    continue;
                }
                s.x += dx / d * v; s.z += dz / d * v;
                // it runs into a rock or a building on the way
                if (s.low) { int c = (int)s.z * N + (int)s.x; bool stone = rock[c]; int wall = stone || s.box != 0 ? 0 : bown[c]; if (wall != 0 && (wall == s.t || wall == s.src)) wall = 0; var q = wall != 0 ? Get(wall) : null; if (q != null && (q.prog < 1 || q.k == "derrick" || Ally(q.pl, s.pl) && Hyp(s.x - s.x0, s.z - s.z0) < 7 || Get(s.src) is Ent g && !g.U)) q = null; if (stone || q != null) { shots.RemoveAt(i); var src = Get(s.src); if (q != null && Foe(q.pl, s.pl)) Hurt(q, s.d, s.w.ty, src, s.pl); if (s.w.aoe > 0) Boom(s.x, s.z, s.w.aoe, s.d * .45f, s.w.ty, src, false, q, s.pl); ev.Add(new Ev { k = "hit", fx = s.w.fx, x = s.x, z = s.z, big = s.w.aoe > 2, b = true }); } }
            }
        }
        readonly List<(Ent, float)> hitL = new List<(Ent, float)>(); readonly Stack<List<(Ent, float)>> hitP = new Stack<List<(Ent, float)>>();
        public void Boom(float x, float z, float r, float d, Dt ty, Ent src, bool all = false, Ent skip = null, int pl = -2)
        {
            if (pl == -2) pl = src != null ? src.pl : -1; var h = hitP.Count > 0 ? hitP.Pop() : new List<(Ent, float)>(); h.Clear(); Near(x, z, r + 2, u => { if (u == skip || (!all && !Foe(u.pl, pl)) || u == src) return; float q = Hyp(u.x - x, u.z - z) - u.d.r; if (q < r) h.Add((u, 1 - .55f * Math.Max(0, q) / r)); });
            foreach (var b in blds) { if (b == skip || b.pl < 0 || (!all && !Foe(b.pl, pl))) continue; float q = Dist(x, z, b); if (q < r) h.Add((b, 1 - .5f * q / r)); } foreach (var u in flyers) if (u.air == 0 && Foe(u.pl, pl) && Hyp(u.x - x, u.z - z) < r + 1) h.Add((u, 1)); foreach (var (e, m) in h) Hurt(e, d * m, ty, src, pl); hitP.Push(h);
        }
        public void Hurt(Ent e, float d, Dt ty, Ent src, int pl)
        {
            if (e.hp <= 0 || e.para > 0) return; if (!e.U && e.pl >= 0 && P[e.pl].fort > t) d *= .45f; if (e.d.neutral && e.pl < 0) return; float m = ty == Dt.Raw ? 1 : Data.Mul(ty, e.Armour); if (m <= 0) return; if (e.d.aps > 0 && (ty == Dt.Rocket || ty == Dt.Blast) && t >= e.apsT) { e.apsT = t + e.d.aps; ev.Add(new Ev { k = "icept", x = e.x, z = e.z, ax = e.x, az = e.z, y = 2 }); return; }
            if (e.U) { d *= 1 - .08f * e.vet; var o = P[e.pl]; if (e.d.ar == Ar.Inf ? o.Has("vest") : !e.d.fly && o.Has("plating")) d *= e.d.ar == Ar.Inf ? .75f : .84f; } e.hp -= d * m; e.hitT = t; if (src != null && src.U && src.hp > 0) e.hitBy = src.box != 0 ? src.box : src.id;
            if (e.pl >= 0 && pl != e.pl && pl != -1) { var p = P[e.pl]; if (!e.U || e.d.carry > 0 || e.d.builder) { if (t - p.alarm > 12) ev.Add(new Ev { k = "alarm", pl = e.pl, x = e.x, z = e.z, b = !e.U }); p.alarm = t; p.ax = e.x; p.az = e.z; } }
            if (e.hp <= 0) { if (e.k == "derrick") { e.hp = e.mhp; e.pl = -1; e.cap = 0; ev.Add(new Ev { k = "boom", x = e.x, z = e.z, r = 1.6f }); return; } Kill(e, src, false, pl); }
        }
        public void Kill(Ent e, Ent src, bool sold = false, int pl = -1)
        {
            e.hp = 0; ents.Remove(e.id); float v = e.d.cost / e.d.num; int owner = e.pl; if (e.inside != null) { if (e.U && (e.d.fly || e.d.ship)) { foreach (var q in e.inside) { P[q.pl].lost++; v += q.d.cost / q.d.num; } e.inside = null; } else Empty(e, .45f); }
            if (e.k == "atruck" && !sold && e.load > 0) zap.Add((e.x, e.z, 3.4f, 260));
            if (e.k == "iammo" && !sold && owner >= 0) { var ow = P[owner]; float full = ow.ammo0 > 0 ? Cl(ow.ammo / ow.ammo0, 0, 1) : 0; if (full > .02f) { int n = 0; foreach (var q in blds) if (q.pl == owner && q.k == "iammo" && q.prog >= 1 && q != e) n++; ow.ammo *= (float)n / (n + 1); if (n == 0) ev.Add(new Ev { k = "dry", pl = owner }); zap.Add((e.x, e.z, 3.5f + 2.5f * full, 250 + 550 * full)); } }
            if (e.U) { units.Remove(e); if (e.d.fly) flyers.Remove(e); } else { blds.Remove(e); for (int i = 0; i < e.W; i++) for (int j = 0; j < e.H; j++) { int c = (e.z0 + j) * N + e.x0 + i; block[c] = (byte)(water[c] ? 1 : 0); bown[c] = 0; } if (e.k == "idock") seaNew = true; MkPen(); Power(); foreach (var q in e.make) if (q.up) P[owner].ups.Remove(q.u); }
            ev.Add(new Ev { k = "die", id = e.id, s = e.k, b = !e.U, x = e.x, z = e.z, a = e.h, v = e.th, ar = e.U ? e.d.ar : Ar.Bld, r = e.U ? e.d.r : e.d.bw / 2f, pl = owner, big = sold, air = e.Fly, y = e.prog, n = e.skin }); if (sold || owner < 0) return; P[owner].lost++; int kp = src != null ? src.pl : pl; if (!Foe(kp, owner)) return;
            var p = P[kp]; p.killed++; p.xp += v; while (p.rank < 5 && p.xp >= Data.Rank[p.rank + 1]) { p.rank++; p.pts += Data.Pts[p.rank]; ev.Add(new Ev { k = "rank", pl = p.i, n = p.rank }); }
            if (src != null && src.U && src.hp > 0) { src.kv += v / src.d.cost * src.d.num * p.nat.vet * p.nat.learn; int nv = src.kv >= 6 ? 3 : src.kv >= 3 ? 2 : src.kv >= 1 ? 1 : 0; if (nv > src.vet) { src.vet = nv; ev.Add(new Ev { k = "vet", id = src.id, pl = src.pl, x = src.x, z = src.z }); } }
        }
    }
}

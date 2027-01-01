using System;
using System.Collections.Generic;

namespace Scorched
{
    public struct Prop { public string k; public float x, z, a, r; }
    public struct Spot { public float x, z, v; public Spot(float x, float z, float v) { this.x = x; this.z = z; this.v = v; } }
    public enum Theme { Desert, Snow, Green }

    /// <summary>
    /// A battlefield. Only one slice is written by hand; Fold copies it round the centre,
    /// so every player starts with exactly the same ground: 2 = half turn, 4 = quarter turns, 8 = quarter turns and mirrors.
    /// </summary>
    public partial class MapDef
    {
        public string id, en, el; public int N, fold; public Theme theme; public Spot[] start, piles, derricks, houses; public float[][] rocks; public float[][] roads, river; public float riverW; public float[][] sea; public float coast; public Spot[] bridges; public int palms; public uint seed; public bool big;
        public int Players => start.Length * fold;
        /// <summary>Is there a sea for ships?</summary>
        public bool Ships => sea != null || coast > 0;
        /// <summary>How far a point is from the water. Below 0 it is in the sea: outside the coast (a square with round corners) or inside a circle of "sea"; a circle with a negative radius is land.</summary>
        public float Shore(float x, float z)
        {
            float d = 1e9f, c = N / 2f; if (coast > 0) { float rc = Math.Min(58, N * .2f), h = c - coast - rc, a = Math.Abs(x - c) - h, b = Math.Abs(z - c) - h; d = rc - H(Math.Max(a, 0), Math.Max(b, 0)) - Math.Min(Math.Max(a, b), 0); }
            if (sea != null) { var g = Fold(x, z); foreach (var q in g) foreach (var s in sea) if (s[2] > 0) d = Math.Min(d, H(q.x - s[0], q.z - s[1]) - s[2]); if (d < 0) foreach (var q in g) foreach (var s in sea) if (s[2] < 0 && H(q.x - s[0], q.z - s[1]) < -s[2]) d = Math.Max(d, -s[2] - H(q.x - s[0], q.z - s[1])); }
            return d;
        }
        /// <summary>The battles that fit: 1 against 1, 2 against 2 and so on.</summary>
        public static readonly int[] Sides = { 1, 2, 3, 4, 6, 8 };

        /// <summary>All copies of a point, with the turn each one gets.</summary>
        public List<(float x, float z, float a)> Fold(float x, float z)
        {
            var l = new List<(float, float, float)>(); float c = N / 2f, X = x - c, Z = z - c; const float P = (float)Math.PI;
            if (fold == 2) { l.Add((x, z, 0)); l.Add((N - x, N - z, P)); return l; }
            for (int m = 0; m < (fold == 8 ? 2 : 1); m++) { float a = m == 0 ? X : -Z, b = m == 0 ? Z : -X; for (int i = 0; i < 4; i++) { l.Add((c + a, c + b, i * P / 2)); float t = a; a = b; b = -t; } }
            return l;
        }

        public static readonly MapDef[] All = {
            new MapDef { id = "basin", en = "Dust Basin", el = "Λεκάνη της Σκόνης", N = 160, fold = 2, seed = 7, palms = 46, start = S(30, 130), piles = S3(46, 140, 30000, 14, 114, 24000, 100, 142, 24000, 26, 74, 20000), derricks = S(76, 142, 12, 82),
                houses = S3(72, 84, 0, 66, 76, 1, 60, 68, 0, 88, 86, 1, 80, 95, 2), rocks = R(62,140,5, 66,134,6, 58,146,4, 14,98,5, 20,93,6, 27,91,4.5f, 62,104,5, 57,99,4.5f, 92,128,5.5f, 98,132,4.5f, 36,62,5.5f, 42,58,5, 86,100,3.5f, 110,146,5, 8,60,5, 130,120,4.5f, 135,115,4),
                roads = new[] { new float[] { 30, 130, 44, 112, 60, 92, 80, 80 }, new float[] { 80, 80, 76, 110, 76, 142 }, new float[] { 44, 112, 24, 96, 12, 82 } } },
            new MapDef { id = "pass", en = "Frozen Pass", el = "Παγωμένο Πέρασμα", N = 176, fold = 2, theme = Theme.Snow, seed = 21, palms = 90, start = S(26, 150), piles = S3(44, 162, 30000, 14, 130, 24000, 84, 158, 26000, 22, 84, 22000), derricks = S(62, 128, 12, 104, 88, 100),
                houses = S3(80, 92, 0, 74, 104, 1, 104, 126, 0, 112, 132, 1, 96, 112, 2, 40, 96, 0), rocks = R(52,142,6, 58,148,5, 10,116,5, 34,114,7, 42,110,6, 50,106,6.5f, 57,101,5, 74,122,5.5f, 80,126,5, 100,146,7, 108,150,6, 120,162,6, 68,84,5.5f, 63,90,5, 30,66,6, 36,60,5.5f, 126,118,5),
                roads = new[] { new float[] { 26, 150, 44, 128, 66, 112, 88, 88 }, new float[] { 26, 150, 60, 160, 100, 134, 124, 110, 150, 86 } } },
            new MapDef { id = "river", en = "Two Rivers", el = "Δύο Ποτάμια", N = 208, fold = 4, theme = Theme.Green, seed = 33, palms = 120, start = S(30, 178), piles = S3(48, 188, 30000, 16, 160, 24000, 84, 190, 24000), derricks = S(70, 166, 104, 130),
                houses = S3(74, 136, 0, 82, 142, 1, 66, 144, 1, 78, 150, 2, 124, 184, 0), rocks = R(58,178,5.5f, 62,172,5, 28,146,6, 36,142,5, 98,196,5, 50,120,5.5f, 90,166,4.5f),
                river = new[] { new float[] { 104, 212, 104, 172, 92, 152, 94, 128, 104, 116, 104, 104 } }, riverW = 7, bridges = S(104, 188, 93, 142), roads = new[] { new float[] { 30, 178, 60, 150, 84, 142, 108, 142 }, new float[] { 30, 178, 70, 188, 138, 188 } } },
            new MapDef { id = "cross", en = "Old Town", el = "Παλιά Πόλη", N = 200, fold = 4, seed = 51, palms = 70, start = S(28, 172), piles = S3(46, 182, 30000, 14, 152, 24000, 92, 184, 24000), derricks = S(62, 160, 100, 146),
                houses = S3(90, 110, 0, 82, 118, 1, 92, 122, 1, 74, 108, 0, 78, 130, 2, 88, 134, 0, 70, 120, 1), rocks = R(56,170,5, 52,176,4, 26,140,6, 34,136,5, 100,168,5.5f, 106,172,5, 66,142,4.5f, 46,118,5.5f, 120,190,5),
                roads = new[] { new float[] { 28, 172, 56, 144, 76, 114, 100, 100 }, new float[] { 28, 172, 72, 172, 100, 156, 100, 100 } } },
            new MapDef { id = "ring", en = "Eight Kings", el = "Οκτώ Βασιλιάδες", N = 256, fold = 8, seed = 77, palms = 130, start = S(74, 226), piles = S3(56, 236, 30000, 92, 240, 26000, 100, 206, 20000), derricks = S(74, 188, 116, 160),
                houses = S3(110, 146, 0, 100, 152, 1, 90, 166, 2, 116, 178, 0), rocks = R(98,226,6, 104,221,5, 50,214,5.5f, 88,200,4.5f, 60,200,5, 128,196,6, 84,176,5.5f, 118,236,5),
                roads = new[] { new float[] { 74, 226, 84, 188, 108, 156, 128, 128 } } },
            new MapDef { id = "isles", en = "Salt Flats", el = "Αλυκές", N = 240, fold = 4, seed = 91, palms = 60, start = S(30, 210, 104, 214), piles = S3(48, 220, 28000, 16, 190, 22000, 122, 224, 28000, 88, 226, 22000, 74, 180, 20000), derricks = S(66, 204, 104, 176, 120, 144),
                houses = S3(96, 144, 0, 88, 152, 1, 104, 154, 2, 60, 166, 0), rocks = R(66,220,6, 70,213,5, 84,206,5, 40,180,6, 48,176,5, 120,196,5, 90,170,5.5f, 110,132,4.5f, 26,164,5.5f),
                roads = new[] { new float[] { 30, 210, 60, 180, 92, 150, 120, 120 }, new float[] { 104, 214, 106, 176, 100, 152, 120, 120 } } },
            // islands: the sea goes all the way round
            Isle("isle2", "Lone Island", "Έρημο Νησί", 0, 208, 2, 201, S(56, 152), Sea(148, 186, 17)),
            Isle("neck2", "The Isthmus", "Ο Ισθμός", 2, 224, 2, 203, S(56, 126), Sea(112, 20, 24, 112, 46, 20)),
            Isle("capes4", "Four Capes", "Τέσσερα Ακρωτήρια", 2, 264, 4, 211, S(66, 198), Sea(132, 244, 24, 132, 220, 20)),
            Isle("twins4", "Twin Islands", "Δίδυμα Νησιά", 0, 272, 2, 213, S(58, 88, 58, 184), Sea(136, 20, 26, 136, 48, 23, 136, 76, 18)),
            Plain("fronts6", "Three Fronts", "Τρία Μέτωπα", 0, 232, 2, 221, S(30, 44, 30, 116, 30, 188)),
            Isle("long6", "Long Island", "Μακρύ Νησί", 2, 288, 2, 223, S(60, 68, 60, 144, 60, 220), Sea(144, 14, 32)),
            Isle("ice6", "Frozen Strait", "Παγωμένα Στενά", 1, 296, 2, 227, S(60, 70, 60, 148, 60, 226), Sea(148, 20, 28, 148, 52, 25, 148, 84, 19)),
            Isle("great8", "Great Island", "Μεγάλο Νησί", 0, 304, 8, 231, S(98, 248), Sea(152, 276, 15)),
            Isle("shores8", "Two Shores", "Δύο Ακτές", 2, 328, 2, 233, S(60, 62, 60, 130, 60, 198, 60, 266), Sea(164, 20, 30, 164, 56, 28, 164, 94, 21)),
            Plain("front12", "Iron Front", "Σιδερένιο Μέτωπο", 0, 328, 4, 241, S(36, 292, 36, 210, 118, 292)),
            Isle("cape12", "Black Cape", "Μαύρο Ακρωτήριο", 1, 380, 4, 243, S(64, 316, 64, 234, 146, 316), Sea(190, 366, 24)),
            Isle("strait12", "Great Strait", "Μεγάλα Στενά", 0, 392, 2, 247, S(60, 66, 60, 153, 60, 239, 60, 326, 130, 112, 130, 280), Sea(196, 20, 32, 196, 58, 30, 196, 98, 26)),
            Plain("total16", "Total War", "Ολικός Πόλεμος", 2, 376, 4, 251, S(36, 340, 36, 188, 36, 264, 36, 112)),
            Isle("giants16", "Island of Giants", "Νησί των Γιγάντων", 0, 424, 4, 253, S(64, 360, 64, 212, 64, 286, 64, 138)),
            Isle("end16", "World's End", "Τέλος του Κόσμου", 2, 448, 2, 257, S(60, 66, 60, 145, 60, 224, 60, 303, 60, 382, 140, 106, 140, 224, 140, 342), Sea(224, 20, 34, 224, 60, 32, 224, 104, 28)),
        };
        public static MapDef Of(string id) { foreach (var m in All) if (m.id == id) return m; if (id.EndsWith("_xl")) { if (large.TryGetValue(id, out var L)) return L; foreach (var m in All) if (m.id + "_xl" == id) return large[id] = m.Large(); } return All[0]; }
        static readonly Dictionary<string, MapDef> large = new Dictionary<string, MapDef>(); static float H(float a, float b) => (float)Math.Sqrt(a * a + b * b);

        /// <summary>
        /// The same place, larger: twice the ground for 2 players, four times for 4, six times for 8.
        /// The surroundings of each base stay as they are, the rest moves apart, and new villages, oil, supplies and rocks fill the space.
        /// </summary>
        MapDef Large()
        {
            int pl = Players; float area = pl == 2 || pl > 8 ? 2 : pl == 8 ? 6 : 4; int M = Math.Min(640, (int)Math.Round(N * Math.Sqrt(area) / 4) * 4); area = Math.Min(area, M * (float)M / N / N); float f = M / (float)N, c = N / 2f, C = M / 2f;
            var bs = new List<(float x, float z)>(); foreach (var s in start) foreach (var q in Fold(s.x, s.z)) bs.Add((q.x, q.z));
            Spot T(float x, float z, float v) { float bd = 1e9f; (float x, float z) b = (0, 0); foreach (var q in bs) { float d = H(x - q.x, z - q.z); if (d < bd) { bd = d; b = q; } } float X = C + (x - c) * f, Z = C + (z - c) * f, w = Math.Max(0, Math.Min(1, (bd - 34) / 46)); w = w * w * (3 - 2 * w); float bx = C + (b.x - c) * f + x - b.x, bz = C + (b.z - c) * f + z - b.z; return new Spot(bx + (X - bx) * w, bz + (Z - bz) * w, v); }
            Spot[] TS(Spot[] a) { if (a == null) return null; var r = new Spot[a.Length]; for (int i = 0; i < r.Length; i++) r[i] = T(a[i].x, a[i].z, a[i].v); return r; }
            float[][] TL(float[][] a, bool plain) { if (a == null) return null; var r = new float[a.Length][]; for (int i = 0; i < r.Length; i++) { var l = new List<float>(); for (int j = 0; j + 1 < a[i].Length; j += 2) { var q = plain ? new Spot(C + (a[i][j] - c) * f, C + (a[i][j + 1] - c) * f, 0) : T(a[i][j], a[i][j + 1], 0); l.Add(q.x); l.Add(q.z); } r[i] = l.ToArray(); } return r; }
            Spot[] br = null; if (bridges != null) { br = new Spot[bridges.Length]; for (int i = 0; i < br.Length; i++) br[i] = new Spot(C + (bridges[i].x - c) * f, C + (bridges[i].z - c) * f, 0); }
            var o = new MapDef { id = id + "_xl", en = en, el = el, N = M, fold = fold, theme = theme, seed = seed + 1000, palms = (int)(palms * area), big = true, coast = coast * (float)Math.Sqrt(f), start = TS(start), river = TL(river, true), riverW = riverW * 1.2f, bridges = br, sea = sea == null ? null : Array.ConvertAll(sea, q => new[] { C + (q[0] - c) * f, C + (q[1] - c) * f, q[2] * (q[2] > 0 ? f : f * .7f + .3f) }) }; float SeaD(float x, float z) => o.Shore(x, z) - 3; var riv = new List<float[]>(); if (o.river != null) riv.AddRange(o.river); var rd = new List<float[]>(TL(roads, false));
            float LineD(float x, float z, List<float[]> L) { float d = 1e9f; foreach (var q in o.Fold(x, z)) foreach (var l in L) for (int i = 0; i + 3 < l.Length; i += 2) { float dx = l[i + 2] - l[i], dz = l[i + 3] - l[i + 1], n = dx * dx + dz * dz, t = n > 0 ? Math.Max(0, Math.Min(1, ((q.x - l[i]) * dx + (q.z - l[i + 1]) * dz) / n)) : 0; d = Math.Min(d, H(q.x - l[i] - dx * t, q.z - l[i + 1] - dz * t)); } return d; }
            var ro = new List<float[]>(); foreach (var r in rocks) { var q = T(r[0], r[1], 0); if ((riv.Count == 0 || LineD(q.x, q.z, riv) > r[2] + o.riverW * .5f) && SeaD(q.x, q.z) > r[2]) ro.Add(new[] { q.x, q.z, r[2] }); }
            List<Spot> Dry(Spot[] a, float r) { var l = new List<Spot>(); foreach (var q in a) if ((riv.Count == 0 || LineD(q.x, q.z, riv) > r + o.riverW * .5f) && SeaD(q.x, q.z) > r) l.Add(q); return l; } var pi = Dry(TS(piles), 3); var de = Dry(TS(derricks), 5); var ho = Dry(TS(houses), 4);
            o.Fill(ro, pi, de, ho, rd, 40, Math.Max(1, (int)Math.Round((area - 1) * start.Length))); return o;
        }
        /// <summary>Villages with oil, supplies, derricks and rocks on what is still free. "room" is the ground that belongs to a base.</summary>
        void Fill(List<float[]> ro, List<Spot> pi, List<Spot> de, List<Spot> ho, List<float[]> rd, float room, int per)
        {
            float C = N / 2f; var riv = river != null ? new List<float[]>(river) : new List<float[]>(); float SeaD(float x, float z) => Shore(x, z) - 3;
            float LineD(float x, float z, List<float[]> L) { float d = 1e9f; foreach (var q in Fold(x, z)) foreach (var l in L) for (int i = 0; i + 3 < l.Length; i += 2) { float dx = l[i + 2] - l[i], dz = l[i + 3] - l[i + 1], n = dx * dx + dz * dz, t = n > 0 ? Math.Max(0, Math.Min(1, ((q.x - l[i]) * dx + (q.z - l[i + 1]) * dz) / n)) : 0; d = Math.Min(d, H(q.x - l[i] - dx * t, q.z - l[i + 1] - dz * t)); } return d; }
            // what is already taken: x, z, radius
            var used = new List<(float x, float z, float r)>(); void Use(float x, float z, float r) { foreach (var q in Fold(x, z)) used.Add((q.x, q.z, r)); } foreach (var s in start) Use(s.x, s.z, room); foreach (var p in pi) Use(p.x, p.z, 10); foreach (var p in de) Use(p.x, p.z, 7); foreach (var p in ho) Use(p.x, p.z, 6); foreach (var r in ro) Use(r[0], r[1], r[2] + 1); if (bridges != null) foreach (var b in bridges) Use(b.x, b.z, 16);
            uint k = seed * 2654435761u + 7; float Rn() { k ^= k << 13; k ^= k >> 17; k ^= k << 5; return (k >> 8) / 16777216f; } float Co(float a) => (float)Dm.Cos(a); float Si(float a) => (float)Dm.Sin(a);
            bool Find(float r, float road, out float X, out float Z)
            {
                for (int i = 0; i < 400; i++)
                {
                    float x = r + 5 + Rn() * (N - 2 * r - 10), z = r + 5 + Rn() * (N - 2 * r - 10); bool ok = true; foreach (var u in used) if (H(u.x - x, u.z - z) < u.r + r) { ok = false; break; } if (!ok) continue; var g = Fold(x, z); for (int j = 1; j < g.Count && ok; j++) if (H(g[j].x - x, g[j].z - z) < 2 * r + 2) ok = false; if (!ok || (riv.Count > 0 && LineD(x, z, riv) < r + riverW) || SeaD(x, z) < r + 2) continue; if (road > 0 && LineD(x, z, rd) < road) continue; X = x; Z = z; return true;
                }
                X = Z = 0; return false;
            }
            bool any = false; for (int i = 0; i < per; i++) if (Find(21, 0, out var x, out var z)) // a village on a road of its own, with oil next to it
                { int n = 4 + (int)(Rn() * 2); Use(x, z, 21); any = true; float bd = 1e9f; (float x, float z) to = (C, C); foreach (var l in rd) for (int j = 0; j + 1 < l.Length; j += 2) foreach (var q in Fold(l[j], l[j + 1])) { float d = H(q.x - x, q.z - z); if (d < bd) { bd = d; to = (q.x, q.z); } } // one street, with the houses on both sides of it
                  bool we = Math.Abs(to.x - x) > Math.Abs(to.z - z); float ux = we ? Math.Sign(to.x - x) : 0, uz = we ? 0 : Math.Sign(to.z - z); if (ux == 0 && uz == 0) uz = 1; float sd = Rn() < .5f ? 1 : -1, sh = Rn() * 2; for (int j = 0; j < n; j++) { float s = -10 + j / 2 * 9 + (j % 2) * (2 + sh), e = (j % 2 == 0 ? sd : -sd) * (6.6f + Rn() * .8f); ho.Add(new Spot(x + ux * s - uz * e, z + uz * s + ux * e, j == n - 1 ? 2 : j % 2)); } de.Add(new Spot(x + ux * 7 + uz * sd * 15, z + uz * 7 - ux * sd * 15, 0));
                  rd.Add(new[] { x - ux * 15, z - uz * 15, x + ux * 15, z + uz * 15, (x + to.x) / 2 + (Rn() - .5f) * bd * .2f, (z + to.z) / 2 + (Rn() - .5f) * bd * .2f, to.x, to.z }); }
            for (int i = 0; i < 2 && !any; i++) if (Find(12, 0, out var x, out var z)) { for (int j = 0; j < 3; j++) ho.Add(new Spot(x + Co(j * 2.1f) * 6.5f, z + Si(j * 2.1f) * 6.5f, j)); Use(x, z, 12); }
            for (int i = 0; i < per * 2; i++) if (Find(9, 6, out var x, out var z)) { pi.Add(new Spot((float)Math.Round(x), (float)Math.Round(z), 26000)); Use(x, z, 9); }
            for (int i = 0; i < per; i++) if (Find(6, 5, out var x, out var z)) { de.Add(new Spot(x, z, 0)); Use(x, z, 7); }
            for (int i = 0; i < per * 7; i++) if (Find(9, 8, out var x, out var z)) { float a = Rn() * 6.28f, r0 = 4.5f + Rn() * 2.5f; ro.Add(new[] { x, z, r0 }); ro.Add(new[] { x + Co(a) * r0 * 1.2f, z + Si(a) * r0 * 1.2f, r0 * .75f }); if (Rn() < .5f) ro.Add(new[] { x - Co(a + .7f) * r0 * 1.2f, z - Si(a + .7f) * r0 * 1.2f, r0 * .65f }); Use(x, z, 13); }
            rocks = ro.ToArray(); piles = pi.ToArray(); derricks = de.ToArray(); houses = ho.ToArray(); roads = rd.ToArray();
        }

        // ---- maps for teams: the bases are given, the rest is worked out
        static MapDef Plain(string id, string en, string el, int theme, int N, int fold, uint seed, Spot[] start) => Isle(id, en, el, theme, N, fold, seed, start, null, 0);
        static MapDef Isle(string id, string en, string el, int theme, int N, int fold, uint seed, Spot[] start, float[][] sea = null, float coast = 27)
        {
            var o = new MapDef { id = id, en = en, el = el, N = N, fold = fold, theme = (Theme)theme, seed = seed, start = start, sea = sea, coast = coast, palms = N * N / 560 }; float C = N / 2f; var pi = new List<Spot>(); var de = new List<Spot>(); var ro = new List<float[]>(); var rd = new List<float[]>();
            var bs = new List<(float x, float z)>(); foreach (var s in start) foreach (var q in o.Fold(s.x, s.z)) bs.Add((q.x, q.z)); var got = new List<(float x, float z, float r)>();
            // the first free place at this distance from the base, looking from one side to the other
            bool Near(Spot b, float r, float a0, float free, out float X, out float Z)
            {
                for (int k = 0; k < 5; k++) for (int i = 0; i < 24; i++)
                    {
                        float a = a0 + (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * .26f, R = r + k * 2.5f, x = (float)Math.Round(b.x + Dm.Cos(a) * R), z = (float)Math.Round(b.z + Dm.Sin(a) * R); if (x < 9 || z < 9 || x > N - 9 || z > N - 9 || o.Shore(x, z) < free + 3) continue; bool ok = true; foreach (var q in bs) if (H(q.x - x, q.z - z) < r - .5f) ok = false; foreach (var q in got) if (H(q.x - x, q.z - z) < q.r + free) ok = false; var g = o.Fold(x, z); for (int j = 1; j < g.Count; j++) if (H(g[j].x - x, g[j].z - z) < 2 * free + 4) ok = false; if (!ok) continue;
                        foreach (var q in g) got.Add((q.x, q.z, free)); X = x; Z = z; return true;
                    }
                X = Z = 0; return false;
            }
            foreach (var b in start) { float a = (float)Dm.Atan2(b.z - C, b.x - C); if (Near(b, 19, a + 1.1f, 6, out var x, out var z)) pi.Add(new Spot(x, z, 30000)); if (Near(b, 20, a - 1.1f, 6, out x, out z)) pi.Add(new Spot(x, z, 24000)); }
            foreach (var b in start) { float a = (float)Dm.Atan2(b.z - C, b.x - C) + 3.14f; if (Near(b, 32, a + .6f, 5, out var x, out var z)) de.Add(new Spot(x, z, 0)); if (Near(b, 30, a - .5f, 6, out x, out z)) pi.Add(new Spot(x, z, 22000)); }
            // roads to the middle that stay on dry land
            bool Dry(float x0, float z0, float x1, float z1) { int n = (int)(H(x1 - x0, z1 - z0) / 3) + 1; for (int i = 0; i <= n; i++) if (o.Shore(x0 + (x1 - x0) * i / n, z0 + (z1 - z0) * i / n) < 7) return false; return true; }
            foreach (var b in start) { if (Dry(b.x, b.z, C, C)) { rd.Add(new[] { b.x, b.z, (b.x + C) / 2 + (b.z - C) * .08f, (b.z + C) / 2 - (b.x - C) * .08f, C, C }); continue; } float bd = 1e9f; (float x, float z) m = (b.x, b.z); for (float x = 30; x < N - 30; x += 6) for (float z = 30; z < N - 30; z += 6) { float d = H(x - b.x, z - b.z) + H(x - C, z - C); if (d < bd && Dry(b.x, b.z, x, z) && Dry(x, z, C, C)) { bd = d; m = (x, z); } } rd.Add(new[] { b.x, b.z, m.x, m.z, C, C }); }
            o.Fill(ro, pi, de, new List<Spot>(), rd, 27, Math.Max(2, (int)Math.Round((N - 2 * coast) * (N - 2 * coast) / 9000f / fold))); return o;
        }
        static float[][] Sea(params float[] a) => R(a);

        static Spot[] S(params float[] a) { var r = new Spot[a.Length / 2]; for (int i = 0; i < r.Length; i++) r[i] = new Spot(a[i * 2], a[i * 2 + 1], 0); return r; }
        static Spot[] S3(params float[] a) { var r = new Spot[a.Length / 3]; for (int i = 0; i < r.Length; i++) r[i] = new Spot(a[i * 3], a[i * 3 + 1], a[i * 3 + 2]); return r; }
        static float[][] R(params float[] a) { var r = new float[a.Length / 3][]; for (int i = 0; i < r.Length; i++) r[i] = new[] { a[i * 3], a[i * 3 + 1], a[i * 3 + 2] }; return r; }
    }
}

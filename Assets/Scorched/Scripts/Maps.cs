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
    public class MapDef
    {
        public string id, en, el; public int N, fold; public Theme theme; public Spot[] start, piles, derricks, houses; public float[][] rocks; public float[][] roads, river; public float riverW; public float[][] sea; public Spot[] bridges; public int palms; public uint seed; public bool big;
        public int Players => start.Length * fold;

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
            new MapDef { id = "gulf", en = "Oil Gulf", el = "Κόλπος του Πετρελαίου", N = 208, fold = 2, seed = 103, palms = 90, start = S(36, 172), piles = S3(54, 186, 30000, 20, 152, 24000, 92, 186, 24000, 22, 100, 22000), derricks = S(104, 95, 26, 60, 128, 188),
                sea = new[] { new float[] { 104, 104, 36 }, new float[] { 78, 78, 31 }, new float[] { 56, 58, 24 }, new float[] { 104, 104, -14 } },
                houses = S3(97, 106, 0, 34, 118, 0, 26, 126, 1, 90, 172, 1, 98, 164, 0, 40, 130, 2), rocks = R(62,164,5.5f, 68,158,5, 40,146,5, 46,142,4.5f, 110,176,5, 116,172,4.5f, 14,112,5, 78,150,4.5f, 14,40,5, 40,14,5, 150,192,5),
                roads = new[] { new float[] { 36, 172, 32, 130, 24, 90, 24, 40, 30, 24 }, new float[] { 36, 172, 84, 180, 130, 186, 178, 184 } } },
            new MapDef { id = "bay", en = "Four Bays", el = "Τέσσερις Κόλποι", N = 248, fold = 4, theme = Theme.Green, seed = 117, palms = 150, start = S(36, 212), piles = S3(54, 226, 30000, 18, 192, 24000, 92, 228, 24000, 60, 184, 20000), derricks = S(72, 212, 124, 116),
                sea = new[] { new float[] { 124, 124, 48 }, new float[] { 124, 168, 25 }, new float[] { 124, 194, 20 }, new float[] { 124, 124, -15 } },
                houses = S3(84, 178, 0, 76, 170, 1, 92, 186, 1, 70, 162, 2, 116, 130, 0), rocks = R(66,232,5.5f, 48,188,5, 54,196,4.5f, 90,204,5, 26,170,6, 34,164,5, 88,160,4.5f, 108,226,5),
                roads = new[] { new float[] { 36, 212, 64, 184, 84, 164, 80, 128, 56, 112 }, new float[] { 36, 212, 76, 220, 124, 226, 172, 220 } } },
            new MapDef { id = "ocean", en = "Great Lake", el = "Μεγάλη Λίμνη", N = 288, fold = 8, seed = 131, palms = 160, start = S(82, 258), piles = S3(64, 268, 30000, 100, 272, 26000, 112, 240, 20000), derricks = S(88, 220, 152, 161),
                sea = new[] { new float[] { 144, 144, 62 }, new float[] { 144, 200, 17 }, new float[] { 144, 144, -20 } },
                houses = S3(100, 212, 0, 110, 222, 1, 96, 200, 2, 132, 150, 0), rocks = R(108,258,5.5f, 114,252,5, 58,246,5.5f, 98,232,4.5f, 70,226,5, 130,262,5),
                roads = new[] { new float[] { 82, 258, 90, 220, 106, 208, 128, 222, 144, 236 } } },
        };
        public static MapDef Of(string id) { foreach (var m in All) if (m.id == id) return m; if (id.EndsWith("_xl")) { if (large.TryGetValue(id, out var L)) return L; foreach (var m in All) if (m.id + "_xl" == id) return large[id] = m.Large(); } return All[0]; }
        static readonly Dictionary<string, MapDef> large = new Dictionary<string, MapDef>(); static float H(float a, float b) => (float)Math.Sqrt(a * a + b * b);

        /// <summary>
        /// The same place, larger: twice the ground for 2 players, four times for 4, six times for 8.
        /// The surroundings of each base stay as they are, the rest moves apart, and new villages, oil, supplies and rocks fill the space.
        /// </summary>
        MapDef Large()
        {
            int pl = Players; float area = fold == 2 ? 2 : pl > 4 ? 6 : 4; int M = (int)Math.Round(N * Math.Sqrt(area) / 4) * 4; float f = M / (float)N, c = N / 2f, C = M / 2f;
            var bs = new List<(float x, float z)>(); foreach (var s in start) foreach (var q in Fold(s.x, s.z)) bs.Add((q.x, q.z));
            Spot T(float x, float z, float v) { float bd = 1e9f; (float x, float z) b = (0, 0); foreach (var q in bs) { float d = H(x - q.x, z - q.z); if (d < bd) { bd = d; b = q; } } float X = C + (x - c) * f, Z = C + (z - c) * f, w = Math.Max(0, Math.Min(1, (bd - 34) / 46)); w = w * w * (3 - 2 * w); float bx = C + (b.x - c) * f + x - b.x, bz = C + (b.z - c) * f + z - b.z; return new Spot(bx + (X - bx) * w, bz + (Z - bz) * w, v); }
            Spot[] TS(Spot[] a) { if (a == null) return null; var r = new Spot[a.Length]; for (int i = 0; i < r.Length; i++) r[i] = T(a[i].x, a[i].z, a[i].v); return r; }
            float[][] TL(float[][] a, bool plain) { if (a == null) return null; var r = new float[a.Length][]; for (int i = 0; i < r.Length; i++) { var l = new List<float>(); for (int j = 0; j + 1 < a[i].Length; j += 2) { var q = plain ? new Spot(C + (a[i][j] - c) * f, C + (a[i][j + 1] - c) * f, 0) : T(a[i][j], a[i][j + 1], 0); l.Add(q.x); l.Add(q.z); } r[i] = l.ToArray(); } return r; }
            Spot[] br = null; if (bridges != null) { br = new Spot[bridges.Length]; for (int i = 0; i < br.Length; i++) br[i] = new Spot(C + (bridges[i].x - c) * f, C + (bridges[i].z - c) * f, 0); }
            var o = new MapDef { id = id + "_xl", en = en, el = el, N = M, fold = fold, theme = theme, seed = seed + 1000, palms = (int)(palms * area), big = true, start = TS(start), river = TL(river, true), riverW = riverW * 1.2f, bridges = br, sea = sea == null ? null : Array.ConvertAll(sea, q => new[] { C + (q[0] - c) * f, C + (q[1] - c) * f, q[2] * (q[2] > 0 ? f : f * .7f + .3f) }) }; float SeaD(float x, float z) { float d = 1e9f; if (o.sea != null) foreach (var q in o.Fold(x, z)) foreach (var s in o.sea) if (s[2] > 0) d = Math.Min(d, H(q.x - s[0], q.z - s[1]) - s[2] - 3); if (d < 0) foreach (var q in o.Fold(x, z)) foreach (var s in o.sea) if (s[2] < 0 && H(q.x - s[0], q.z - s[1]) < -s[2] - 4) d = 9; return d; } var riv = new List<float[]>(); if (o.river != null) riv.AddRange(o.river); var rd = new List<float[]>(TL(roads, false));
            float LineD(float x, float z, List<float[]> L) { float d = 1e9f; foreach (var q in o.Fold(x, z)) foreach (var l in L) for (int i = 0; i + 3 < l.Length; i += 2) { float dx = l[i + 2] - l[i], dz = l[i + 3] - l[i + 1], n = dx * dx + dz * dz, t = n > 0 ? Math.Max(0, Math.Min(1, ((q.x - l[i]) * dx + (q.z - l[i + 1]) * dz) / n)) : 0; d = Math.Min(d, H(q.x - l[i] - dx * t, q.z - l[i + 1] - dz * t)); } return d; }
            var ro = new List<float[]>(); foreach (var r in rocks) { var q = T(r[0], r[1], 0); if ((riv.Count == 0 || LineD(q.x, q.z, riv) > r[2] + o.riverW * .5f) && SeaD(q.x, q.z) > r[2]) ro.Add(new[] { q.x, q.z, r[2] }); }
            List<Spot> Dry(Spot[] a, float r) { var l = new List<Spot>(); foreach (var q in a) if ((riv.Count == 0 || LineD(q.x, q.z, riv) > r + o.riverW * .5f) && SeaD(q.x, q.z) > r) l.Add(q); return l; } var pi = Dry(TS(piles), 3); var de = Dry(TS(derricks), 5); var ho = Dry(TS(houses), 4);
            // what is already taken: x, z, radius
            var used = new List<(float x, float z, float r)>(); void Use(float x, float z, float r) { foreach (var q in o.Fold(x, z)) used.Add((q.x, q.z, r)); } foreach (var s in o.start) Use(s.x, s.z, 40); foreach (var p in pi) Use(p.x, p.z, 10); foreach (var p in de) Use(p.x, p.z, 7); foreach (var p in ho) Use(p.x, p.z, 6); foreach (var r in ro) Use(r[0], r[1], r[2] + 1); if (br != null) foreach (var b in br) Use(b.x, b.z, 16);
            uint k = o.seed * 2654435761u + 7; float Rn() { k ^= k << 13; k ^= k >> 17; k ^= k << 5; return (k >> 8) / 16777216f; } float Co(float a) => (float)Math.Cos(a); float Si(float a) => (float)Math.Sin(a);
            bool Find(float r, float road, out float X, out float Z)
            {
                for (int i = 0; i < 400; i++)
                {
                    float x = r + 5 + Rn() * (M - 2 * r - 10), z = r + 5 + Rn() * (M - 2 * r - 10); bool ok = true; foreach (var u in used) if (H(u.x - x, u.z - z) < u.r + r) { ok = false; break; } if (!ok) continue; var g = o.Fold(x, z); for (int j = 1; j < g.Count && ok; j++) if (H(g[j].x - x, g[j].z - z) < 2 * r + 2) ok = false; if (!ok || (riv.Count > 0 && LineD(x, z, riv) < r + o.riverW) || SeaD(x, z) < r + 2) continue; if (road > 0 && LineD(x, z, rd) < road) continue; X = x; Z = z; return true;
                }
                X = Z = 0; return false;
            }
            int per = Math.Max(1, (int)Math.Round((area - 1) * start.Length));
            for (int i = 0; i < per; i++) if (Find(21, 0, out var x, out var z)) // a village on a road of its own, with oil next to it
                { float a0 = Rn() * 6.28f; int n = 4 + (int)(Rn() * 2); for (int j = 0; j < n; j++) { float a = a0 + j * 6.283f / n, d = 9 + Rn() * 2; ho.Add(new Spot(x + Co(a) * d, z + Si(a) * d, j == 0 ? 2 : j % 2)); } de.Add(new Spot(x + Co(a0 + .6f) * 17, z + Si(a0 + .6f) * 17, 0)); Use(x, z, 21); float bd = 1e9f; (float x, float z) to = (C, C); foreach (var l in rd) for (int j = 0; j + 1 < l.Length; j += 2) foreach (var q in o.Fold(l[j], l[j + 1])) { float d = H(q.x - x, q.z - z); if (d < bd) { bd = d; to = (q.x, q.z); } } rd.Add(new[] { x, z, (x + to.x) / 2 + (Rn() - .5f) * bd * .2f, (z + to.z) / 2 + (Rn() - .5f) * bd * .2f, to.x, to.z }); }
            for (int i = 0; i < per * 2; i++) if (Find(9, 6, out var x, out var z)) { pi.Add(new Spot((float)Math.Round(x), (float)Math.Round(z), 26000)); Use(x, z, 9); }
            for (int i = 0; i < per; i++) if (Find(6, 5, out var x, out var z)) { de.Add(new Spot(x, z, 0)); Use(x, z, 7); }
            for (int i = 0; i < per * 7; i++) if (Find(9, 8, out var x, out var z)) { float a = Rn() * 6.28f, r0 = 4.5f + Rn() * 2.5f; ro.Add(new[] { x, z, r0 }); ro.Add(new[] { x + Co(a) * r0 * 1.2f, z + Si(a) * r0 * 1.2f, r0 * .75f }); if (Rn() < .5f) ro.Add(new[] { x - Co(a + .7f) * r0 * 1.2f, z - Si(a + .7f) * r0 * 1.2f, r0 * .65f }); Use(x, z, 13); }
            o.rocks = ro.ToArray(); o.piles = pi.ToArray(); o.derricks = de.ToArray(); o.houses = ho.ToArray(); o.roads = rd.ToArray(); return o;
        }

        static Spot[] S(params float[] a) { var r = new Spot[a.Length / 2]; for (int i = 0; i < r.Length; i++) r[i] = new Spot(a[i * 2], a[i * 2 + 1], 0); return r; }
        static Spot[] S3(params float[] a) { var r = new Spot[a.Length / 3]; for (int i = 0; i < r.Length; i++) r[i] = new Spot(a[i * 3], a[i * 3 + 1], a[i * 3 + 2]); return r; }
        static float[][] R(params float[] a) { var r = new float[a.Length / 3][]; for (int i = 0; i < r.Length; i++) r[i] = new[] { a[i * 3], a[i * 3 + 1], a[i * 3 + 2] }; return r; }
    }
}

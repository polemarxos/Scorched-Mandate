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
        public string id, en, el; public int N, fold; public Theme theme; public Spot[] start, piles, derricks, houses; public float[][] rocks; public float[][] roads, river; public float riverW; public Spot[] bridges; public int palms; public uint seed;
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
        };
        public static MapDef Of(string id) { foreach (var m in All) if (m.id == id) return m; return All[0]; }
        static Spot[] S(params float[] a) { var r = new Spot[a.Length / 2]; for (int i = 0; i < r.Length; i++) r[i] = new Spot(a[i * 2], a[i * 2 + 1], 0); return r; }
        static Spot[] S3(params float[] a) { var r = new Spot[a.Length / 3]; for (int i = 0; i < r.Length; i++) r[i] = new Spot(a[i * 3], a[i * 3 + 1], a[i * 3 + 2]); return r; }
        static float[][] R(params float[] a) { var r = new float[a.Length / 3][]; for (int i = 0; i < r.Length; i++) r[i] = new[] { a[i * 3], a[i * 3 + 1], a[i * 3 + 2] }; return r; }
    }
}

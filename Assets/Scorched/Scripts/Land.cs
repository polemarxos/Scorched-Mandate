using System;
using System.Collections.Generic;
using UnityEngine;

namespace Scorched
{
    /// <summary>
    /// The shape of the land and what a battle does to it: hills, roads, tracks, craters and ruins. All of it is only to look at, the rules are flat.
    /// Every shader reads the same picture of heights, so vehicles, houses, smoke and marks follow the ground by themselves.
    /// </summary>
    public partial class View
    {
        int hr; float[] hgt; Texture2D hgtT; bool hgtNew; float hgtAt, camH; Texture2D map2; RenderTexture trail; static readonly int HT = Shader.PropertyToID("_HgtT"), HN = Shader.PropertyToID("_HgtN");
        struct St { public float x, z, w, l, h, a; public int k; } readonly List<St> stamps = new List<St>(); float trailT, fadeT;
        public struct Ruin { public string k; public float x, z, h, r, t; public int pl; } readonly List<Ruin> ruins = new List<Ruin>();
        public static void Hills(bool on) { var v = I; Shader.SetGlobalVector(HN, v != null && v.hgtT ? new Vector4(v.hr / (float)v.S.N, v.hr, on ? 1 : 0, 0) : Vector4.zero); }

        /// <summary>The height of the ground there.</summary>
        public float Height(float x, float z)
        {
            if (hgt == null) return 0; float k = hr / (float)S.N, u = Mathf.Clamp(x * k - .5f, 0, hr - 1.001f), v = Mathf.Clamp(z * k - .5f, 0, hr - 1.001f); int i = (int)u, j = (int)v; float f = u - i, g = v - j; int a = j * hr + i; return Mathf.Lerp(Mathf.Lerp(hgt[a], hgt[a + 1], f), Mathf.Lerp(hgt[a + hr], hgt[a + hr + 1], f), g);
        }
        static float Ns(float x, float y, uint s) { int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y); float f = x - i, g = y - j; f = f * f * (3 - 2 * f); g = g * g * (3 - 2 * g); float H(int a, int b) { uint h = (uint)(a * 374761393 + b * 668265263) + s * 2246822519u; h = (h ^ (h >> 13)) * 1274126177u; return ((h ^ (h >> 16)) & 0xffffff) / 16777216f; } return Mathf.Lerp(Mathf.Lerp(H(i, j), H(i + 1, j), f), Mathf.Lerp(H(i, j + 1), H(i + 1, j + 1), f), g); }

        void Land(int N)
        {
            hr = N > 250 ? 1024 : 512; float k = hr / (float)N; hgt = new float[hr * hr]; uint sd = 7; foreach (char c in S.map.id) sd = sd * 31 + c;
            // how far it is to the water
            var wd = new float[N * N]; bool wet = false; for (int i = 0; i < wd.Length; i++) { wd[i] = S.water[i] ? 0 : 99; wet |= S.water[i]; } if (wet) Spread(wd, N); float WD(float x, float z) => wd[Mathf.Clamp((int)z, 0, N - 1) * N + Mathf.Clamp((int)x, 0, N - 1)];
            System.Threading.Tasks.Parallel.For(0, hr, j => { for (int i = 0; i < hr; i++)
                {
                    float x = (i + .5f) / k, z = (j + .5f) / k, a = Ns(x / 37f, z / 37f, sd) * .68f + Ns(x / 17f + 9, z / 17f, sd + 5) * .32f, h = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.40f, .68f, a)) * 5.4f + Ns(x / 9f, z / 9f, sd + 9) * .45f; float m = 1; foreach (var p in S.P) m = Mathf.Min(m, Mathf.SmoothStep(0, 1, (Mathf.Sqrt((x - p.sx) * (x - p.sx) + (z - p.sz) * (z - p.sz)) - 22) / 17)); if (wet) m = Mathf.Min(m, Mathf.SmoothStep(0, 1, (WD(x, z) - 2.5f) / 11)); hgt[j * hr + i] = h * m;
                } });
            foreach (var p in S.props) if (p.k == "rock" && p.r > 2 && WD(p.x, p.z) > 6) Bump(p.x, p.z, p.r * 2.1f, Mathf.Min(1.5f, p.r * .2f)); foreach (var s in S.piles) Level(s.x, s.z, 2.4f, 2.4f, 4); foreach (var b in S.blds) if (b.d.neutral) Level(b.x, b.z, b.W / 2f + .6f, b.H / 2f + .6f, 4);
            Slopes(.34f / k); foreach (var b in S.blds) if (b.d.neutral) Level(b.x, b.z, b.W / 2f + .6f, b.H / 2f + .6f, 7);
            if (hgtT) Destroy(hgtT); hgtT = new Texture2D(hr, hr, TextureFormat.RFloat, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "heights" }; hgtNew = true; hgtAt = 0; ruins.Clear(); stamps.Clear(); PutHeights(); Roads(N, wd, wet);
            int T0 = N > 200 ? 3072 : 2048; if (!trail || trail.width != T0) { if (trail) { trail.Release(); Destroy(trail); } trail = new RenderTexture(T0, T0, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { useMipMap = true, autoGenerateMips = false, filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp, name = "tracks" }; trail.Create(); } var old = RenderTexture.active; RenderTexture.active = trail; GL.Clear(false, true, Color.clear); RenderTexture.active = old; trail.GenerateMips(); gm.SetTexture("_Trail", trail); gm.SetFloat("_Sea", S.map.Ships ? 1 : 0); camH = 0;
        }
        /// <summary>Distances over a grid, good enough for looks: forward and back.</summary>
        static void Spread(float[] d, int N) { for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) { int i = z * N + x; float v = d[i]; if (x > 0) v = Mathf.Min(v, d[i - 1] + 1); if (z > 0) { v = Mathf.Min(v, d[i - N] + 1); if (x > 0) v = Mathf.Min(v, d[i - N - 1] + 1.41f); if (x < N - 1) v = Mathf.Min(v, d[i - N + 1] + 1.41f); } d[i] = v; } for (int z = N - 1; z >= 0; z--) for (int x = N - 1; x >= 0; x--) { int i = z * N + x; float v = d[i]; if (x < N - 1) v = Mathf.Min(v, d[i + 1] + 1); if (z < N - 1) { v = Mathf.Min(v, d[i + N] + 1); if (x < N - 1) v = Mathf.Min(v, d[i + N + 1] + 1.41f); if (x > 0) v = Mathf.Min(v, d[i + N - 1] + 1.41f); } d[i] = v; } }
        /// <summary>No slope is steeper than this, so nothing looks like a cliff that vehicles drive over.</summary>
        void Slopes(float st) { int N = hr; float di = st * 1.41f; for (int q = 0; q < 2; q++) { for (int z = 1; z < N; z++) for (int x = 1; x < N - 1; x++) { int i = z * N + x; hgt[i] = Mathf.Min(hgt[i], Mathf.Min(Mathf.Min(hgt[i - 1], hgt[i - N]) + st, Mathf.Min(hgt[i - N - 1], hgt[i - N + 1]) + di)); } for (int z = N - 2; z >= 0; z--) for (int x = N - 2; x > 0; x--) { int i = z * N + x; hgt[i] = Mathf.Min(hgt[i], Mathf.Min(Mathf.Min(hgt[i + 1], hgt[i + N]) + st, Mathf.Min(hgt[i + N + 1], hgt[i + N - 1]) + di)); } } var o = (float[])hgt.Clone(); for (int q = 0; q < 2; q++) { for (int z = 1; z < N - 1; z++) for (int x = 1; x < N - 1; x++) { int i = z * N + x; o[i] = (hgt[i] * 4 + (hgt[i - 1] + hgt[i + 1] + hgt[i - N] + hgt[i + N]) * 2 + hgt[i - N - 1] + hgt[i - N + 1] + hgt[i + N - 1] + hgt[i + N + 1]) / 16; } var t = hgt; hgt = o; o = t; } }
        void Each(float x, float z, float r, Func<float, float, float, float> f) { float k = hr / (float)S.N; int i0 = Mathf.Max(0, (int)((x - r) * k)), i1 = Mathf.Min(hr - 1, (int)((x + r) * k) + 1), j0 = Mathf.Max(0, (int)((z - r) * k)), j1 = Mathf.Min(hr - 1, (int)((z + r) * k) + 1); for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) hgt[j * hr + i] = f((i + .5f) / k - x, (j + .5f) / k - z, hgt[j * hr + i]); hgtNew = true; }
        void Bump(float x, float z, float r, float h) => Each(x, z, r, (a, b, v) => { float q = Mathf.Clamp01(1 - (a * a + b * b) / (r * r)); return v + h * q * q; });
        /// <summary>Level ground for a building, with a slope around it.</summary>
        void Level(float x, float z, float w, float h, float slope) { float c = 0; int n = 0; for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) { c += Height(x + i * w * .7f, z + j * h * .7f); n++; } c /= n; Each(x, z, Mathf.Max(w, h) + slope, (a, b, v) => { float dx = Mathf.Max(0, Mathf.Abs(a) - w), dz = Mathf.Max(0, Mathf.Abs(b) - h), d = Mathf.Sqrt(dx * dx + dz * dz); return d >= slope ? v : Mathf.Lerp(c, v, Mathf.SmoothStep(0, 1, d / slope)); }); }
        void PutHeights() { if (!hgtNew || !hgtT) return; hgtNew = false; hgtT.SetPixelData(hgt, 0); hgtT.Apply(false, false); Shader.SetGlobalTexture(HT, hgtT); Hills(true); }
        /// <summary>A hole that stays, with a rim of thrown up earth.</summary>
        public void Crater(float x, float z, float s)
        {
            if (hgt == null || x < 1 || z < 1 || x > S.N - 1 || z > S.N - 1 || S.water[(int)z * S.N + (int)x]) return; Burnt(x, z, s * 2.6f, .85f); float dp = s > 4 ? Mathf.Min(.55f * s, 2.9f) : Mathf.Min(.30f * s, 1.3f), r = s * 1.45f, low = s > 4 ? -4 : -1.1f; Blow(x, z, s * 2.1f); decor.RemoveAll(q => (q.x - x) * (q.x - x) + (q.z - z) * (q.z - z) < r * r * 2.2f); int c = S.bown[(int)z * S.N + (int)x]; if (c != 0) return; foreach (var b in S.blds) if (Mathf.Abs(b.x - x) < b.W / 2f + r && Mathf.Abs(b.z - z) < b.H / 2f + r) return;
            Each(x, z, r * 1.7f, (a, b, v) => { float q = Mathf.Sqrt(a * a + b * b) / r; float d = q < 1 ? -(1 - q * q) * dp : 0; d += dp * .34f * Mathf.Exp(-(q - 1.08f) * (q - 1.08f) * 14); return Mathf.Max(v + d, Mathf.Min(v, low)); });
        }
        public void Burnt(float x, float z, float r, float a) => stamps.Add(new St { x = x, z = z, w = r * 2, l = r * 2, h = Rnd(0, 6.28f), a = a, k = 2 });
        void Track(float x, float z, float h, float w, float l, float a, bool chain) => stamps.Add(new St { x = x, z = z, w = w, l = l, h = h, a = a, k = chain ? 0 : 1 });
        /// <summary>Everything new goes into the lasting picture of the map; very slowly the wind takes it away.</summary>
        void StepLand(float dt)
        {
            hgtAt -= dt; if (hgtNew && hgtAt <= 0) { hgtAt = .08f; PutHeights(); } camH += (Mathf.Max(0, Height(Mathf.Clamp(tx, 0, S.N), Mathf.Clamp(tz, 0, S.N))) * .7f - camH) * Mathf.Min(1, dt * 3); trailT += dt; fadeT += dt; if (stamps.Count == 0 && fadeT < 6 || trailT < .05f || Art.Mute && stamps.Count < 3000) return; trailT = 0;
            var old = RenderTexture.active; RenderTexture.active = trail; GL.PushMatrix(); GL.LoadOrtho(); if (fadeT > 6) { fadeT = 0; Art.Stamp.SetPass(1); GL.Begin(GL.QUADS); GL.Color(new Color(.982f, .994f, 1, 1)); GL.TexCoord3(0, 0, 3); GL.Vertex3(0, 0, 0); GL.Vertex3(0, 1, 0); GL.Vertex3(1, 1, 0); GL.Vertex3(1, 0, 0); GL.End(); }
            Art.Stamp.SetPass(0); GL.Begin(GL.QUADS); float N = S.N; foreach (var s in stamps) { float sn = Mathf.Sin(s.h), cs = Mathf.Cos(s.h), w = s.w / 2, l = s.l / 2; GL.Color(new Color(Mathf.Repeat(s.x * .37f + s.z * .11f, 1), 0, 0, s.a)); void V(float u, float v) { float a = (u * 2 - 1) * w, b = (v * 2 - 1) * l; GL.TexCoord3(u, v, s.k); GL.Vertex3((s.x + a * cs + b * sn) / N, (s.z - a * sn + b * cs) / N, 0); } V(0, 0); V(0, 1); V(1, 1); V(1, 0); } GL.End(); GL.PopMatrix(); RenderTexture.active = old; stamps.Clear(); trail.GenerateMips();
        }

        // ---- roads and the shore, in one finer picture: asphalt, its broken line, ruts, distance to the coast
        void Roads(int N, float[] wd, bool wet)
        {
            int R = N > 130 && quality > 0 ? 4096 : 2048; float k = R / (float)N; var c = new Color32[R * R]; void Max(int i, int ch, float v) { byte b = (byte)(Mathf.Clamp01(v) * 255); if (ch == 0) { if (c[i].r < b) c[i].r = b; } else if (ch == 1) { if (c[i].g < b) c[i].g = b; } else if (c[i].b < b) c[i].b = b; }
            // from the water outwards, inside the sea
            if (wet) { var sd = new float[N * N]; for (int i = 0; i < sd.Length; i++) sd[i] = S.water[i] ? 99 : 0; Spread(sd, N); float D(int x, int z) => sd[Mathf.Clamp(z, 0, N - 1) * N + Mathf.Clamp(x, 0, N - 1)]; System.Threading.Tasks.Parallel.For(0, R, j => { for (int i = 0; i < R; i++) { float u = (i + .5f) / k - .5f, v = (j + .5f) / k - .5f; int x = Mathf.FloorToInt(u), z = Mathf.FloorToInt(v); float f = u - x, g = v - z, d = Mathf.Lerp(Mathf.Lerp(D(x, z), D(x + 1, z), f), Mathf.Lerp(D(x, z + 1), D(x + 1, z + 1), f), g); c[j * R + i].a = (byte)Mathf.Clamp(d / 16 * 255, 0, 255); } }); }
            // where roads meet there is no line in the middle
            int road = 0, G = N / 2 + 1; var who = new List<int>[G * G]; { int id = 0; foreach (var w in S.map.Ways) { id++; for (int i = 0; i + 1 < w.p.Length; i += 2) { int q = (int)(w.p[i + 1] / 2) * G + (int)(w.p[i] / 2); (who[q] ??= new List<int>()).Add(id); } } } bool Meet(float x, float z, int id) { int a = (int)(x / 2), b = (int)(z / 2); for (int j = b - 1; j <= b + 1; j++) for (int i = a - 1; i <= a + 1; i++) { if (i < 0 || j < 0 || i >= G || j >= G) continue; var l = who[j * G + i]; if (l != null) foreach (int o in l) if (o != id) return true; } return false; }
            void Strip(float ax, float az, float bx, float bz, float hw, float v, int ch) { var a = new Vector2(ax, az); var e = new Vector2(bx, bz) - a; float len = Mathf.Max(.01f, e.magnitude); e /= len; float rr = hw + 1; for (int j = Mathf.Max(0, (int)((Mathf.Min(az, bz) - rr) * k)); j <= Mathf.Min(R - 1, (int)((Mathf.Max(az, bz) + rr) * k)); j++) { Row((j + .5f) / k, a, e, len, rr, out float xa, out float xb); for (int i = Mathf.Max(0, (int)(xa * k)); i <= Mathf.Min(R - 1, (int)(xb * k)); i++) { var q = new Vector2((i + .5f) / k, (j + .5f) / k) - a; float t = Mathf.Clamp(Vector2.Dot(q, e), 0, len), d = (q - e * t).magnitude; if (d < hw + 1) Max(j * R + i, ch, v * Mathf.Clamp01(hw + 1 - d)); } } }
            // from where to where a strip lies in this row
            void Row(float z, Vector2 a, Vector2 e, float len, float r, out float xa, out float xb) { float t0 = 0, t1 = len; if (Mathf.Abs(e.y) > .001f) { float u = (z - r - a.y) / e.y, v = (z + r - a.y) / e.y; t0 = Mathf.Clamp(Mathf.Min(u, v), 0, len); t1 = Mathf.Clamp(Mathf.Max(u, v), 0, len); } float p = a.x + e.x * t0, q = a.x + e.x * t1; xa = Mathf.Min(p, q) - r; xb = Mathf.Max(p, q) + r; }
            void Way(List<Vector2> p, bool hard)
            {
                float at = 0; int me = ++road; { var s = new List<Vector2> { p[0] }; for (int i = 0; i < p.Count - 1;) { int j = i + 1; while (j + 1 < p.Count && j - i < 9) { bool flat = true; Vector2 d = p[j + 1] - p[i]; float l = Mathf.Max(.01f, d.magnitude); for (int q = i + 1; q <= j; q++) { var o = p[q] - p[i]; if (Mathf.Abs(o.x * d.y - o.y * d.x) / l > .05f) { flat = false; break; } } if (!flat) break; j++; } s.Add(p[j]); i = j; } p = s; } // a straight piece is one piece
                for (int s = 0; s + 1 < p.Count; s++)
                {
                    Vector2 a = p[s], b = p[s + 1], e = b - a; float len = e.magnitude; if (len < .01f) continue; e /= len; float hw = hard ? 2.1f : 1.7f; int z0 = Mathf.Max(0, (int)((Mathf.Min(a.y, b.y) - 5) * k)), z1 = Mathf.Min(R - 1, (int)((Mathf.Max(a.y, b.y) + 5) * k));
                    for (int j = z0; j <= z1; j++) { Row((j + .5f) / k, a, e, len, hw + 2.4f, out float xa, out float xb); for (int i = Mathf.Max(0, (int)(xa * k)), x1 = Mathf.Min(R - 1, (int)(xb * k)); i <= x1; i++) { var q = new Vector2((i + .5f) / k, (j + .5f) / k) - a; float t = Mathf.Clamp(Vector2.Dot(q, e), 0, len), d = (q - e * t).magnitude; if (d > hw + 2.4f) continue; if (hard) { Max(j * R + i, 0, Mathf.Max(Mathf.SmoothStep(1, 0, (d - hw + .4f) / .9f), .18f * Mathf.Clamp01(1 - (d - hw) / 2.4f) /* the gravel beside it */)); float dash = Mathf.Repeat(at + t, 4.4f), px = .7f / k; if (d < .13f + px && !Meet(a.x + e.x * t, a.y + e.y * t, me)) Max(j * R + i, 1, Mathf.Clamp01((.13f + px - d) / (2 * px)) * Mathf.Clamp01((Mathf.Min(dash, 2.3f - dash) + px) / (2 * px))); } else Max(j * R + i, 2, Mathf.SmoothStep(1, 0, Mathf.Abs(d - .85f) / .42f)); } }
                    at += len;
                }
            }
            foreach (var w in S.map.Ways) { var p = new List<Vector2>(); for (int i = 0; i + 1 < w.p.Length; i += 2) p.Add(new Vector2(w.p[i], w.p[i + 1])); Way(p, true); if (w.end) Strip(w.p[0], w.p[1], w.p[0] + .1f, w.p[1], 3.4f, .18f, 0); }
            foreach (var p in Paths(N)) { var q = new List<Vector2>(); void End() { if (q.Count > 5) Way(q, false); q = new List<Vector2>(); } foreach (var v in p) if (S.map.RoadD(v.x, v.y) < 5) End(); else q.Add(v); End(); } // no dirt track beside a road
            // every house stands in a yard and has its own way to the road; the fields are ploughed
            foreach (var b in S.blds) if (b.d.neutral)
                {
                    float hw = b.W / 2f + .7f; Strip(b.x, b.z - .1f, b.x, b.z + .1f, hw + .5f, .26f, 0); float fx = Mathf.Sin(b.Hd), fz = Mathf.Cos(b.Hd), t = 0; for (float q = b.W / 2f; q < 20; q += .5f) { float X = b.x + fx * q, Z = b.z + fz * q; if (X < 2 || Z < 2 || X > N - 2 || Z > N - 2 || S.water[(int)Z * N + (int)X] || q > b.W / 2f + 1.5f && S.block[(int)Z * N + (int)X] != 0) break; if (S.map.RoadD(X, Z) < 2) { t = q; break; } } if (t > 0) Strip(b.x + fx * 2, b.z + fz * 2, b.x + fx * t, b.z + fz * t, .8f, .30f, 0);
                }
            foreach (var f in S.map.Farms) { float c0 = Mathf.Cos(f.a), s0 = Mathf.Sin(f.a); for (float a = -f.w / 2 + .3f; a <= f.w / 2; a += .78f) Strip(f.x + a * c0 + f.l / 2 * s0, f.z + a * s0 - f.l / 2 * c0, f.x + a * c0 - f.l / 2 * s0, f.z + a * s0 + f.l / 2 * c0, -.66f, 3.2f, 2); }
            if (map2) Destroy(map2); map2 = new Texture2D(R, R, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, name = "roads" }; map2.SetPixels32(c); map2.Apply(true, true); gm.SetTexture("_Map2", map2);
        }
        /// <summary>Dirt roads from every base to the middle, around rocks and water.</summary>
        List<List<Vector2>> Paths(int N)
        {
            int M = N / 2; var ok = new bool[M * M]; for (int z = 0; z < M; z++) for (int x = 0; x < M; x++) { bool f = x > 1 && z > 1 && x < M - 2 && z < M - 2; for (int j = -1; j <= 2 && f; j++) for (int i = -1; i <= 2; i++) { int q = (z * 2 + j) * N + x * 2 + i; if (S.block[q] != 0 && (S.bown[q] == 0 || S.Get(S.bown[q]) is Ent e && e.d.neutral)) { f = false; break; } } ok[z * M + x] = f; }
            int mid = M / 2 * M + M / 2; for (int r = 0; r < M / 3 && !ok[mid]; r++) for (int a = 0; a < 16; a++) { int x = M / 2 + (int)(Mathf.Cos(a * .4f) * r), z = M / 2 + (int)(Mathf.Sin(a * .4f) * r); if (ok[z * M + x]) { mid = z * M + x; break; } } var o = new List<List<Vector2>>(); if (!ok[mid]) return o;
            var from = new int[M * M]; for (int i = 0; i < from.Length; i++) from[i] = -1; from[mid] = mid; var qu = new Queue<int>(); qu.Enqueue(mid); int[] st = { 1, -1, M, -M, M + 1, M - 1, -M + 1, -M - 1 }; while (qu.Count > 0) { int c = qu.Dequeue(); for (int i = 0; i < 8; i++) { int n = c + st[i]; if (n < 0 || n >= from.Length || from[n] >= 0 || !ok[n]) continue; from[n] = c; qu.Enqueue(n); } }
            foreach (var p in S.P) { int c = Mathf.Clamp((int)p.sz / 2, 2, M - 3) * M + Mathf.Clamp((int)p.sx / 2, 2, M - 3); for (int r = 0; r < 12 && from[c] < 0; r++) for (int a = 0; a < 16; a++) { int x = Mathf.Clamp((int)(p.sx / 2 + Mathf.Cos(a * .4f) * r), 1, M - 2), z = Mathf.Clamp((int)(p.sz / 2 + Mathf.Sin(a * .4f) * r), 1, M - 2); if (from[z * M + x] >= 0) { c = z * M + x; break; } } if (from[c] < 0) continue; var w = new List<Vector2>(); for (int g = 0; g < 4000 && from[c] != c; g++) { w.Add(new Vector2(c % M * 2 + 1, c / M * 2 + 1)); c = from[c]; } if (w.Count < 8) continue; w.RemoveRange(0, Mathf.Min(4, w.Count)); for (int it = 0; it < 9; it++) for (int i = 1; i < w.Count - 1; i++) w[i] = (w[i - 1] + w[i] * 2 + w[i + 1]) / 4; o.Add(w); }
            return o;
        }

        // ---- ruins
        void Ruins(float dt)
        {
            for (int i = ruins.Count - 1; i >= 0; i--)
            {
                var r = ruins[i]; r.t += dt; if (r.t > 420 || S.bown[(int)r.z * S.N + (int)r.x] != 0) { ruins.RemoveAt(i); continue; } ruins[i] = r; if (r.t < .9f || !On(r.x, r.z, 9) || !Ex(r.x, r.z)) continue; float up = Mathf.Min(1, (r.t - .9f) / 1.2f), dn = Mathf.Max(0, r.t - 400) * .12f; var o = L(r.pl); o.sy = .85f * up + .02f; o.burn = .72f; o.dmg = .985f; o.fire = r.t < 60 ? 1 : 0; Art.Draw(r.k, r.x, -.05f - dn, r.z, r.h, o); var p = L(-1); p.s = r.r * .44f * up + .01f; p.sy = .75f; p.burn = .55f; Art.Draw("rubble", r.x, -.06f - dn, r.z, r.h + 1.1f, p); p.s *= .72f; p.burn = .8f; p.sy = 1.1f; Art.Draw("rubble", r.x + r.r * .12f, -.02f - dn, r.z - r.r * .1f, r.h + 3.6f, p); if (r.t < 55 && Ok(r.x, r.z)) { float a = Rnd(0, 6.28f), q = Rnd(0, r.r * .6f); if (Rnd(0, 1) < dt * 5 * (1 - r.t / 60)) Smoke(r.x + Mathf.Cos(a) * q, .8f, r.z + Mathf.Sin(a) * q, 1.7f, true); if (r.t < 26 && Rnd(0, 1) < dt * 7) Fire(r.x + Mathf.Cos(a) * q, .6f, r.z + Mathf.Sin(a) * q, 1.3f); }
            }
        }

        // ---- the cloud of a nuclear explosion: every puff has its place in a rolling ring, a stem or a skirt of dust
        void Mushroom(float x, float z, float k)
        {
            float s = Mathf.Pow(k, .62f); void Puff(int nk, float u, float v, float l, float s0, float s1, float a) { var p = Mk(0, x, 1, z, l, s0 * s, s1 * s, Color.white, a); p.nk = nk; p.nu = u; p.nv = v; p.nx = x; p.nz = z; p.ns = s; p.fi = .02f; p.fo = .5f; p.w = Rnd(-.16f, .16f); p.q = Rnd(0, 1); Add(p); }
            for (int i = 0; i < 210; i++) Puff(1, Rnd(0, 6.28f), Rnd(0, 6.28f), Rnd(15, 20), 2.2f, 7.2f, .96f); for (int i = 0; i < 60; i++) Puff(4, Rnd(0, 6.28f), Rnd(0, 1), Rnd(14, 18), 2.4f, 7.6f, .96f); for (int i = 0; i < 110; i++) Puff(2, Rnd(0, 6.28f), Rnd(0, 1), Rnd(13, 18), 1.6f, 4.4f, .95f); for (int i = 0; i < 120; i++) Puff(3, Rnd(0, 6.28f), Rnd(0, 1), Rnd(8, 14), 1.8f, 7, .72f);
        }
        static readonly Vector3 SunD = new Vector3(-.62f, .70f, .36f);
        static void Cloud(ref P p)
        {
            float t = p.t, s = p.ns, hc = s * (2.5f + 10.8f * (1 - Mathf.Exp(-t / 3.4f))), R = s * (1.6f + 6.6f * (1 - Mathf.Exp(-t / 3.1f))), hot = 0; Vector3 n;
            if (p.nk == 1) { float r = R * (.40f + .12f * p.q), v = p.nv + t * 1.5f * Mathf.Exp(-t / 10); float c = Mathf.Cos(v), y = Mathf.Sin(v); n = new Vector3(Mathf.Cos(p.nu) * c, y, Mathf.Sin(p.nu) * c); p.x = p.nx + Mathf.Cos(p.nu) * (R + r * c); p.z = p.nz + Mathf.Sin(p.nu) * (R + r * c); p.y = hc + r * y * .85f; hot = Mathf.Clamp01(1.6f - t / 7.5f + (c < 0 ? .35f : 0) - (y > 0 ? .2f : 0)) * (.55f + .45f * p.q); }
            else if (p.nk == 4) { float q = Mathf.Sqrt(p.nv); n = new Vector3(Mathf.Cos(p.nu) * q, 1, Mathf.Sin(p.nu) * q); p.x = p.nx + Mathf.Cos(p.nu) * R * 1.05f * q; p.z = p.nz + Mathf.Sin(p.nu) * R * 1.05f * q; p.y = hc + R * .42f * (1.25f - q * q * .7f); hot = Mathf.Clamp01(1.25f - t / 5.2f) * (.5f + .5f * p.q); }
            else if (p.nk == 2) { float f = p.nv, r = s * (.9f + 2.3f * Mathf.Pow(1 - f, 3) + .7f * p.q + .06f * t); n = new Vector3(Mathf.Cos(p.nu), .1f, Mathf.Sin(p.nu)); float a = p.nu + t * .22f; p.x = p.nx + Mathf.Cos(a) * r; p.z = p.nz + Mathf.Sin(a) * r; p.y = .6f + f * hc * .96f; hot = Mathf.Clamp01(1.3f - t / 7f) * (.4f + .6f * f); }
            else { float r = s * (3 + 13 * (1 - Mathf.Exp(-t / 1.5f)) * (.72f + .34f * p.q)); n = new Vector3(Mathf.Cos(p.nu) * .7f, .6f, Mathf.Sin(p.nu) * .7f); p.x = p.nx + Mathf.Cos(p.nu) * r; p.z = p.nz + Mathf.Sin(p.nu) * r; p.y = .5f + p.nv * 2.3f * s * Mathf.Clamp01(t / 2); hot = Mathf.Clamp01(.5f - t / 1.6f); }
            float li = .42f + .95f * Mathf.Clamp01(Vector3.Dot(n.normalized, SunD) * .6f + .32f); var sm = (p.nk == 3 ? C(.42f, .33f, .24f) : C(.36f, .31f, .27f)) * li; var fi = Color.Lerp(C(1.1f, .28f, .05f), C(4.6f, 2.5f, .9f), hot); p.c = Color.Lerp(sm, fi, Mathf.SmoothStep(0, 1, hot * 1.25f)); p.h2 = false; p.add = hot * .35f;
        }
    }
}

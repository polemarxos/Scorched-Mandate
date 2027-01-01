using System;
using System.Collections.Generic;

namespace Scorched
{
    /// <summary>
    /// The roads of a map. "roads" only says from where to where; here each one finds its way round houses, rocks, oil, supplies and water,
    /// runs into a road that is already there instead of beside it, and gets even curves. Everything is the same for every player.
    /// </summary>
    public partial class MapDef
    {
        /// <summary>One road as it is built, x and z after each other, every metre or two. All copies are in the list.</summary>
        public class Way { public float[] p; public int n; /* ends nowhere: a square of gravel belongs there */ public bool end; }
        public struct Farm { public float x, z, a, w, l; }
        List<Way> ways; List<Farm> farms; float[] clr, rdist; readonly object key = new object();
        public List<Way> Ways { get { lock (key) { if (ways == null) Lay(); return ways; } } }
        public List<Way> Again() { lock (key) { ways = null; } return Ways; }
        /// <summary>Ploughed land beside the houses. Only for the eye.</summary>
        public List<Farm> Farms { get { lock (key) { if (ways == null) Lay(); return farms; } } }
        /// <summary>How far the middle of the nearest road is, up to 14.</summary>
        public float RoadD(float x, float z) { lock (key) { if (ways == null) Lay(); } int i = (int)x, j = (int)z; return i < 0 || j < 0 || i >= N || j >= N ? 14 : rdist[j * N + i]; }
        /// <summary>How much room there is to the next house, rock or water, up to 14.</summary>
        public float RoomD(float x, float z) { lock (key) { if (ways == null) Lay(); } return Cl(x, z); }
        float Cl(float x, float z) { int i = (int)x, j = (int)z; return i < 0 || j < 0 || i >= N || j >= N ? 0 : clr[j * N + i]; }
        /// <summary>Where a house has to look so that its door is on the road: quarter turns. False when no road is near.</summary>
        public bool Door(float x, float z, out float h)
        {
            var W = Ways; float bd = 26, bx = 0, bz = 0; foreach (var w in W) for (int i = 0; i + 1 < w.p.Length; i += 2) { float d = H(w.p[i] - x, w.p[i + 1] - z); if (d < bd - .01f) { bd = d; bx = w.p[i] - x; bz = w.p[i + 1] - z; } }
            h = 0; if (bd > 25) return false; h = Math.Abs(bx) > Math.Abs(bz) ? (bx > 0 ? 1 : 3) * (float)Math.PI / 2 : bz > 0 ? 0 : (float)Math.PI; return true;
        }

        const float Need = 3.3f;
        void Lay()
        {
            var W = new List<Way>(); farms = new List<Farm>(); clr = new float[N * N]; rdist = new float[N * N]; for (int i = 0; i < clr.Length; i++) { int a = i % N, b = i / N, e = Math.Min(Math.Min(a, b), Math.Min(N - 1 - a, N - 1 - b)); clr[i] = Math.Min(14, e); rdist[i] = 14; }
            void Stamp(float[] g, float x, float z, float r, Func<float, float, float> f) { for (int j = Math.Max(0, (int)(z - r)); j <= Math.Min(N - 1, (int)(z + r)); j++) for (int i = Math.Max(0, (int)(x - r)); i <= Math.Min(N - 1, (int)(x + r)); i++) { float d = f(i + .5f - x, j + .5f - z); if (d < g[j * N + i]) g[j * N + i] = d; } }
            void Box(Spot[] L, float h) { if (L != null) foreach (var q in L) foreach (var c in Fold(q.x, q.z)) { float hh = h; Stamp(clr, c.x, c.z, 16, (a, b) => H(Math.Max(0, Math.Abs(a) - hh), Math.Max(0, Math.Abs(b) - hh))); } }
            Box(houses, 2); Box(derricks, 2); Box(piles, 1.6f); if (rocks != null) foreach (var r in rocks) foreach (var c in Fold(r[0], r[1])) { float R = r[2]; Stamp(clr, c.x, c.z, R + 14, (a, b) => Math.Max(0, H(a, b) - R)); }
            if (river != null)
            {
                var wet = new bool[N * N]; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { var g = Fold(i + .5f, j + .5f); float bd = 99; foreach (var q in g) foreach (var L in river) for (int k = 0; k + 3 < L.Length; k += 2) bd = Math.Min(bd, SegD(q.x, q.z, L[k], L[k + 1], L[k + 2], L[k + 3])); if (bd > riverW * .5f) continue; bool br = false; foreach (var q in g) foreach (var b in bridges) if (H(q.x - b.x, q.z - b.z) < 5.4f) br = true; wet[j * N + i] = !br; }
                for (int j = 1; j < N - 1; j++) for (int i = 1; i < N - 1; i++) if (wet[j * N + i]) { clr[j * N + i] = 0; if (!wet[j * N + i - 1] || !wet[j * N + i + 1] || !wet[j * N + i - N] || !wet[j * N + i + N]) Stamp(clr, i + .5f, j + .5f, 14, (a, b) => Math.Max(0, H(a, b) - .6f)); }
            }
            if (Ships) for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) clr[j * N + i] = Math.Max(0, Math.Min(clr[j * N + i], Shore(i + .5f, j + .5f) - 3.4f));
            // the roads, one after the other
            int G = N / 2; var near = new int[G * G]; for (int i = 0; i < near.Length; i++) near[i] = -1; var px = new List<float>(); var pz = new List<float>();
            void Done(List<float> x, List<float> z, bool end)
            {
                int n = x.Count; var P = new float[Fold(1, 1).Count][]; for (int i = 0; i < P.Length; i++) P[i] = new float[n * 2]; for (int i = 0; i < n; i++) { var f = Fold(x[i], z[i]); for (int j = 0; j < f.Count; j++) { P[j][i * 2] = f[j].x; P[j][i * 2 + 1] = f[j].z; } }
                foreach (var p in P) { W.Add(new Way { p = p, n = n, end = end }); for (int i = 0; i < n; i++) { float X = p[i * 2], Z = p[i * 2 + 1]; int id = px.Count; px.Add(X); pz.Add(Z); Stamp(rdist, X, Z, 14, (a, b) => H(a, b)); int ci = (int)(X / 2), cj = (int)(Z / 2); for (int b = cj - 1; b <= cj + 1; b++) for (int a = ci - 1; a <= ci + 1; a++) if (a >= 0 && b >= 0 && a < G && b < G) { float d = H(a * 2 + 1 - X, b * 2 + 1 - Z); if (d > 1.9f) continue; int o = near[b * G + a]; if (o < 0 || H(a * 2 + 1 - px[o], b * 2 + 1 - pz[o]) > d + .001f) near[b * G + a] = id; } } }
            }
            bool Ok(int c) => clr[(c / G * 2 + 1) * N + c % G * 2 + 1] >= Need; int Cell(float x, float z) { int a = Math.Max(1, Math.Min(G - 2, (int)(x / 2))), b = Math.Max(1, Math.Min(G - 2, (int)(z / 2))); if (Ok(b * G + a)) return b * G + a; float bd = 1e9f; int r = -1; for (int j = Math.Max(1, b - 12); j <= Math.Min(G - 2, b + 12); j++) for (int i = Math.Max(1, a - 12); i <= Math.Min(G - 2, a + 12); i++) { if (!Ok(j * G + i)) continue; float d = H(i * 2 + 1 - x, j * 2 + 1 - z); if (d < bd) { bd = d; r = j * G + i; } } return r; }
            var cost = new float[G * G]; var from = new int[G * G]; var heap = new Heap();
            void Road(float[] L, bool end)
            {
                int a = Cell(L[0], L[1]), b = Cell(L[L.Length - 2], L[L.Length - 1]); if (a < 0 || b < 0 || a == b) return; for (int i = 0; i < cost.Length; i++) { cost[i] = 1e9f; from[i] = -1; } heap.Clear(); cost[a] = 0; heap.Push(a, 0); float bx = b % G, bz = b / G;
                while (heap.Count > 0)
                {
                    int c = heap.Pop(out float pr); if (c == b) break; if (pr > cost[c] + .9f * H(c % G - bx, c / G - bz) + .01f) continue; int cx = c % G, cz = c / G; for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
                        {
                            if (dx == 0 && dz == 0) continue; int x = cx + dx, z = cz + dz; if (x < 1 || z < 1 || x >= G - 1 || z >= G - 1) continue; int q = z * G + x; if (!Ok(q)) continue; float X = x * 2 + 1, Z = z * 2 + 1, room = clr[(int)Z * N + (int)X], w = 1 + .5f * Math.Max(0, 6 - room) / 2.7f; float dd = 1e9f; for (int i = 0; i + 3 < L.Length; i += 2) dd = Math.Min(dd, SegD(X, Z, L[i], L[i + 1], L[i + 2], L[i + 3])); w *= 1 + .7f * Math.Min(1, dd / 24); if (near[q] >= 0) w = .9f; // nobody builds a second road beside the first
                            float g = cost[c] + w * (dx != 0 && dz != 0 ? 1.4142f : 1); if (g < cost[q] - 1e-4f) { cost[q] = g; from[q] = c; heap.Push(q, g + .9f * H(x - bx, z - bz)); }
                        }
                }
                if (from[b] < 0) return; var path = new List<int>(); for (int c = b; c >= 0; c = from[c]) path.Add(c); path.Reverse();
                // only where no road is yet
                for (int i = 0; i < path.Count;)
                {
                    if (near[path[i]] >= 0) { i++; continue; } int j = i; while (j < path.Count && near[path[j]] < 0) j++; if (j - i >= 3 || i == 0 && j - i >= 2) { var x = new List<float>(); var z = new List<float>(); if (i > 0) { int o = near[path[i - 1]]; x.Add(px[o]); z.Add(pz[o]); } for (int k = i; k < j; k++) { x.Add(path[k] % G * 2 + 1); z.Add(path[k] / G * 2 + 1); } if (j < path.Count) { int o = near[path[j]]; x.Add(px[o]); z.Add(pz[o]); } Even(x, z); Done(x, z, end && i == 0); } i = j;
                }
            }
            bool Base(float x, float z) { foreach (var s in start) if (H(s.x - x, s.z - z) < 3) return true; return false; }
            float mid = N / 2f; bool join = false; if (roads != null) foreach (var L in roads) { if (L.Length < 4) continue; Road(L, !Base(L[0], L[1])); if (!join && H(L[L.Length - 2] - mid, L[L.Length - 1] - mid) < 2) { join = true; int c = Cell(mid, mid); if (c >= 0) { float x = c % G * 2 + 1, z = c / G * 2 + 1; if (H(x - mid, z - mid) > 1.6f) { var f = Fold(x, z); for (int i = 1; i < f.Count; i++) { Road(new[] { x, z, f[i].x, f[i].z }, false); if (fold == 2) break; } } } } }
            // fields beside the houses
            uint k0 = seed * 40503u + 11; float Rn() { k0 ^= k0 << 13; k0 ^= k0 >> 17; k0 ^= k0 << 5; return (k0 >> 8) / 16777216f; } var got = new List<(float x, float z, float r)>(); if (houses != null) foreach (var h in houses) for (int t = 0; t < 7; t++)
                    {
                        float an = Rn() * 6.283f, d = 11 + Rn() * 7, w = 5 + Rn() * 2.5f, l = 7 + Rn() * 5, x = h.x + (float)Dm.Cos(an) * d, z = h.z + (float)Dm.Sin(an) * d, tu = (float)Math.Round(Rn() * 12) / 12 * 3.1416f, c = (float)Dm.Cos(tu), s = (float)Dm.Sin(tu); bool ok = true; for (int i = -2; i <= 2 && ok; i++) for (int j = -2; j <= 2; j++) { float X = x + (c * i * w - s * j * l) / 2, Z = z + (s * i * w + c * j * l) / 2; if (Cl(X, Z) < 1.2f || X < 2 || Z < 2 || X > N - 2 || Z > N - 2 || rdist[(int)Z * N + (int)X] < 3.6f) { ok = false; break; } } if (!ok) continue; float r = H(w, l) * .9f; foreach (var b in start) foreach (var f in Fold(b.x, b.z)) if (H(f.x - x, f.z - z) < 24) ok = false; foreach (var g in got) if (H(g.x - x, g.z - z) < g.r + r) ok = false; var F = Fold(x, z); for (int i = 1; i < F.Count; i++) if (H(F[i].x - x, F[i].z - z) < 2 * r) ok = false; if (!ok) continue;
                        // all copies, each with its own turn
                        var F2 = Fold(x + c, z + s); for (int i = 0; i < F.Count; i++) { got.Add((F[i].x, F[i].z, r)); farms.Add(new Farm { x = F[i].x, z = F[i].z, a = (float)Dm.Atan2(F2[i].z - F[i].z, F2[i].x - F[i].x), w = w, l = l }); } break;
                    }
            ways = W;
        }
        /// <summary>From squares to an even line: straight where nothing is in the way, then round corners that keep their distance.</summary>
        void Even(List<float> x, List<float> z)
        {
            bool Free(float ax, float az, float bx, float bz) { int n = (int)(H(bx - ax, bz - az) / .8f) + 1; for (int i = 1; i < n; i++) if (Cl(ax + (bx - ax) * i / n, az + (bz - az) * i / n) < Need + .2f) return false; return true; }
            var X = new List<float> { x[0] }; var Z = new List<float> { z[0] }; for (int i = 0; i < x.Count - 1;) { int j = Math.Min(x.Count - 1, i + 16); while (j > i + 1 && !Free(x[i], z[i], x[j], z[j])) j--; X.Add(x[j]); Z.Add(z[j]); i = j; }
            var P = new List<float>(); var Q = new List<float>(); for (int i = 0; i + 1 < X.Count; i++) { float l = H(X[i + 1] - X[i], Z[i + 1] - Z[i]); int n = Math.Max(1, (int)Math.Round(l / 1.6f)); for (int k = 0; k < n; k++) { P.Add(X[i] + (X[i + 1] - X[i]) * k / n); Q.Add(Z[i] + (Z[i + 1] - Z[i]) * k / n); } } P.Add(X[X.Count - 1]); Q.Add(Z[Z.Count - 1]);
            for (int it = 0; it < 70; it++) for (int i = 1; i < P.Count - 1; i++)
                {
                    float a = P[i] + ((P[i - 1] + P[i + 1]) / 2 - P[i]) * .6f, b = Q[i] + ((Q[i - 1] + Q[i + 1]) / 2 - Q[i]) * .6f, c = Cl(a, b), w = Need + .5f; if (c < w) { float gx = Cl(a + 1, b) - Cl(a - 1, b), gz = Cl(a, b + 1) - Cl(a, b - 1), g = H(gx, gz); if (g > .01f) { a += gx / g * (w - c) * .5f; b += gz / g * (w - c) * .5f; } } if (Cl(a, b) >= Math.Min(Need - .3f, Cl(P[i], Q[i]))) { P[i] = a; Q[i] = b; }
                }
            x.Clear(); z.Clear(); x.AddRange(P); z.AddRange(Q);
        }
        static float SegD(float x, float z, float ax, float az, float bx, float bz) { float dx = bx - ax, dz = bz - az, l = dx * dx + dz * dz, k = l > 0 ? Math.Max(0, Math.Min(1, ((x - ax) * dx + (z - az) * dz) / l)) : 0; return H(x - ax - dx * k, z - az - dz * k); }
        class Heap
        {
            readonly List<(float p, int v)> a = new List<(float, int)>(); public int Count => a.Count; public void Clear() => a.Clear();
            public void Push(int v, float p) { a.Add((p, v)); int i = a.Count - 1; while (i > 0) { int q = (i - 1) / 2; if (a[q].p <= a[i].p) break; (a[q], a[i]) = (a[i], a[q]); i = q; } }
            public int Pop(out float p) { var r = a[0]; p = r.p; int n = a.Count - 1; a[0] = a[n]; a.RemoveAt(n); for (int i = 0; ;) { int l = i * 2 + 1; if (l >= n) break; if (l + 1 < n && a[l + 1].p < a[l].p) l++; if (a[i].p <= a[l].p) break; (a[l], a[i]) = (a[i], a[l]); i = l; } return r.v; }
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Scorched
{
    /// <summary>Everything on screen except the panels: ground, units, shots, smoke, lights, camera.</summary>
    public class View : MonoBehaviour
    {
        public static float T; public static View I; public Sim S; public int me = -1; public Camera cam; Light sun; public float tx, tz, dist = 48, yaw; public float speed = 1; float shake; public float white; public int quality = 2; readonly Light[] fl = new Light[4]; readonly float[] fk = new float[4], fi = new float[4], fd = new float[4];
        public class Rec { public float h, th, t2, t3, w, tr, y, bk, x, z, kick, hp = 1, prog = 1; public bool vis, seen, init; public Ent e; }
        public readonly Dictionary<int, Rec> rec = new Dictionary<int, Rec>(); struct Wreck { public string k; public int pl, d; public float x, z, y, vy, v, h, th, rz, t, l; public byte kind; public bool seen; } readonly List<Wreck> wreck = new List<Wreck>(); class Fly { public string m; public float x, z, t, l, a, s; public bool up; public int pl; } readonly List<Fly> fly = new List<Fly>(); class Jet { public float x, z, a, t; public int n, pl; public bool big; } readonly List<Jet> jets = new List<Jet>(); struct Wave { public float x, z, t, l, s; public Color c; } readonly List<Wave> waves = new List<Wave>(); struct Beam { public float x, z, t; } readonly List<Beam> beams = new List<Beam>();
        struct Chute { public float x, z, t; public int pl; public string k; } readonly List<Vector4> rubble = new List<Vector4>(), pebbles = new List<Vector4>(); byte[] fogB; float[] fogF, fogA, fogC; bool fogInit; GameObject groundGo; Material gm; Texture2D mapTex; Mesh pm, dm; string tree = "palm"; float snow; Post post;
        static float Rnd(float a, float b) => UnityEngine.Random.Range(a, b);

        public void Init()
        {
            I = this; Art.Load(); var cg = new GameObject("Camera"); cam = cg.AddComponent<Camera>(); cg.AddComponent<AudioListener>(); cam.fieldOfView = 36; cam.nearClipPlane = 1.5f; cam.farClipPlane = 420; cam.allowHDR = true; cam.allowMSAA = true; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.004f, .003f, .002f); cam.renderingPath = RenderingPath.Forward; cam.depthTextureMode = DepthTextureMode.Depth; cam.cullingMask = ~(1 << 30); post = cg.AddComponent<Post>(); post.view = this;
            var sg = new GameObject("Sun"); sun = sg.AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.shadowStrength = .92f; sun.shadowBias = .06f; sun.shadowNormalBias = .3f; sun.cullingMask = ~(1 << 30); for (int i = 0; i < 4; i++) { var g = new GameObject("Flash" + i); fl[i] = g.AddComponent<Light>(); fl[i].type = LightType.Point; fl[i].range = 40; fl[i].intensity = 0; fl[i].renderMode = LightRenderMode.ForcePixel; fl[i].enabled = false; }
            pm = new Mesh { name = "particles", indexFormat = IndexFormat.UInt32 }; pm.MarkDynamic(); dm = new Mesh { name = "decals", indexFormat = IndexFormat.UInt32 }; dm.MarkDynamic(); groundGo = new GameObject("Ground"); groundGo.AddComponent<MeshFilter>(); var r = groundGo.AddComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.Off; gm = Art.Ground; r.sharedMaterial = gm; SetQuality(quality);
        }
        public void SetQuality(int q) { quality = q; QualitySettings.anisotropicFiltering = q == 0 ? AnisotropicFiltering.Disable : AnisotropicFiltering.ForceEnable; QualitySettings.antiAliasing = q == 0 ? 0 : q == 1 ? 2 : 4; QualitySettings.shadows = q == 0 ? ShadowQuality.HardOnly : ShadowQuality.All; QualitySettings.shadowResolution = q == 2 ? ShadowResolution.VeryHigh : ShadowResolution.High; QualitySettings.shadowCascades = q == 2 ? 2 : 1; QualitySettings.pixelLightCount = q == 0 ? 2 : 5; if (post) post.on = q > 0; }

        // ---- a new battle
        public void LoadMap(Sim s)
        {
            S = s; int N = s.N; T = 0; rec.Clear(); wreck.Clear(); fly.Clear(); jets.Clear(); waves.Clear(); beams.Clear(); parts.Clear(); dl.Clear(); rubble.Clear(); fogInit = false; var th = s.map.theme; snow = th == Theme.Snow ? 1 : 0; tree = th == Theme.Desert ? "palm" : th == Theme.Snow ? "fir" : "oak";
            string b = th == Theme.Snow ? "s" : th == Theme.Green ? "g" : "d"; void Tx(string p, string n) { gm.SetTexture("_" + p, Art.Tex(n + "_c")); gm.SetTexture("_" + p + "N", Art.Tex(n + "_n")); } Tx("A", b + "0"); Tx("B", b + "1"); Tx("R", b == "g" ? "d2" : b + "2"); Tx("C", "con"); gm.SetColor("_Tint", th == Theme.Snow ? new Color(1.12f, 1.14f, 1.2f) : th == Theme.Green ? new Color(1.2f, 1.12f, .95f) : new Color(1.32f, 1.2f, 1.05f)); gm.SetColor("_Tint2", th == Theme.Snow ? Color.white : th == Theme.Green ? new Color(1.15f, 1.1f, .95f) : new Color(1.18f, 1.1f, 1)); gm.SetColor("_Water", th == Theme.Snow ? new Color(.16f, .3f, .38f) : new Color(.1f, .3f, .31f));
            var m = new Mesh { name = "ground" }; float e = 70; m.vertices = new[] { new Vector3(-e, 0, e), new Vector3(N + e, 0, e), new Vector3(N + e, 0, -N - e), new Vector3(-e, 0, -N - e) }; m.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }; m.triangles = new[] { 0, 1, 2, 0, 2, 3 }; m.RecalculateBounds(); groundGo.GetComponent<MeshFilter>().sharedMesh = m;
            // light and air of the place
            sun.color = th == Theme.Snow ? new Color(1, .95f, .9f) : new Color(1, .9f, .74f); sun.intensity = th == Theme.Snow ? 1.25f : 1.75f; sun.transform.rotation = Quaternion.LookRotation(new Vector3(.52f, -.86f, .34f)); RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = th == Theme.Snow ? new Color(.5f, .56f, .66f) : new Color(.42f, .46f, .54f); RenderSettings.ambientEquatorColor = th == Theme.Snow ? new Color(.42f, .45f, .5f) : new Color(.4f, .35f, .28f); RenderSettings.ambientGroundColor = new Color(.2f, .16f, .12f); RenderSettings.fog = false; RenderSettings.skybox = null; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; 
#if UNITY_2022_1_OR_NEWER
            RenderSettings.customReflectionTexture = Sky(th);
#else
            RenderSettings.customReflection = Sky(th);
#endif
             RenderSettings.reflectionIntensity = .8f; Paint(N);
            var rs = new System.Random(9); pebbles.Clear(); for (int i = 0; i < N * N / 75; i++) pebbles.Add(new Vector4((float)rs.NextDouble() * N, (float)rs.NextDouble() * N, .1f + (float)(rs.NextDouble() * rs.NextDouble()) * .55f, (float)rs.NextDouble() * 6)); foreach (var p in s.props) if (p.k == "rock") for (int i = 0; i < 8; i++) { float a = (float)rs.NextDouble() * 6.3f, q = p.r * (1 + (float)rs.NextDouble() * .35f); pebbles.Add(new Vector4(p.x + Mathf.Cos(a) * q, p.z + Mathf.Sin(a) * q, .3f + (float)rs.NextDouble() * .7f, (float)rs.NextDouble() * 6)); }
            int F = s.F; if (Art.FogT) Destroy(Art.FogT); Art.FogT = new Texture2D(F, F, TextureFormat.R8, false, true) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; fogB = new byte[F * F]; fogF = new float[F * F]; fogA = new float[F * F]; fogC = new float[F * F]; Shader.SetGlobalTexture("_FogT", Art.FogT);
        }
        Cubemap Sky(Theme t) { var c = new Cubemap(64, TextureFormat.RGBAHalf, true); var hor = t == Theme.Snow ? new Color(.95f, .98f, 1.05f) : new Color(1.05f, .86f, .62f); var up = t == Theme.Snow ? new Color(.42f, .55f, .75f) : new Color(.24f, .42f, .72f); var gr = t == Theme.Snow ? new Color(.6f, .63f, .68f) : new Color(.45f, .33f, .22f); var sd = new Vector3(-.52f, .86f, -.34f).normalized; for (int f = 0; f < 6; f++) for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float a = (x + .5f) / 32 - 1, b = 1 - (y + .5f) / 32; Vector3 d; switch (f) { case 0: d = new Vector3(1, b, -a); break; case 1: d = new Vector3(-1, b, a); break; case 2: d = new Vector3(a, 1, -b); break; case 3: d = new Vector3(a, -1, b); break; case 4: d = new Vector3(a, b, 1); break; default: d = new Vector3(-a, b, -1); break; } d.Normalize(); var q = d.y > 0 ? Color.Lerp(hor, up, Mathf.Pow(d.y, .55f)) : Color.Lerp(gr, gr * .5f, Mathf.Min(1, -d.y * 2)); q += new Color(5, 4, 2.8f) * Mathf.Pow(Mathf.Max(0, Vector3.Dot(d, sd)), 60); c.SetPixel((CubemapFace)f, x, y, q); } c.Apply(true); c.SmoothEdges(3); return c; }
        /// <summary>Roads, concrete under the bases, greener spots by trees and the rivers, in one small picture that the ground shader reads.</summary>
        void Paint(int N)
        {
            const int R = 512; var a = new float[R * R * 4]; float k = R / (float)N; void Add(int i, int ch, float v) { a[i * 4 + ch] = Mathf.Max(a[i * 4 + ch], v); } float Sg(float x, float z, float ax, float az, float bx, float bz) { float dx = bx - ax, dz = bz - az, l = dx * dx + dz * dz, q = l > 0 ? Mathf.Clamp01(((x - ax) * dx + (z - az) * dz) / l) : 0; x -= ax + dx * q; z -= az + dz * q; return Mathf.Sqrt(x * x + z * z); }
            var seg = new List<Vector4>(); foreach (var L in S.map.roads) for (int i = 0; i + 3 < L.Length; i += 2) { var p = S.map.Fold(L[i], L[i + 1]); var q = S.map.Fold(L[i + 2], L[i + 3]); for (int j = 0; j < p.Count; j++) seg.Add(new Vector4(p[j].x, p[j].z, q[j].x, q[j].z)); }
            foreach (var s in seg) { int x0 = Mathf.Max(0, (int)((Mathf.Min(s.x, s.z) - 5) * k)), x1 = Mathf.Min(R - 1, (int)((Mathf.Max(s.x, s.z) + 5) * k)), z0 = Mathf.Max(0, (int)((Mathf.Min(s.y, s.w) - 5) * k)), z1 = Mathf.Min(R - 1, (int)((Mathf.Max(s.y, s.w) + 5) * k)); for (int j = z0; j <= z1; j++) for (int i = x0; i <= x1; i++) { float d = Sg((i + .5f) / k, (j + .5f) / k, s.x, s.y, s.z, s.w); if (d < 4) Add(j * R + i, 0, Mathf.SmoothStep(1, 0, (d - 1) / 3)); } }
            void Spot(float x, float z, float r0, float r1, int ch, float v) { for (int j = Mathf.Max(0, (int)((z - r1) * k)); j <= Mathf.Min(R - 1, (int)((z + r1) * k)); j++) for (int i = Mathf.Max(0, (int)((x - r1) * k)); i <= Mathf.Min(R - 1, (int)((x + r1) * k)); i++) { float dx = (i + .5f) / k - x, dz = (j + .5f) / k - z, d = Mathf.Sqrt(dx * dx + dz * dz); if (d < r1) Add(j * R + i, ch, v * Mathf.SmoothStep(1, 0, (d - r0) / (r1 - r0))); } }
            foreach (var p in S.P) Spot(p.sx, p.sz, 7, 22, 1, .9f); foreach (var p in S.props) if (p.k == "tree") Spot(p.x, p.z, 0, 4, 2, .7f); else Spot(p.x, p.z, p.r * .8f, p.r * 1.8f, 2, .8f); foreach (var b in S.blds) if (b.d.neutral) Spot(b.x, b.z, 2, 5.5f, 0, .75f);
            var w = new float[R * R]; for (int j = 0; j < R; j++) for (int i = 0; i < R; i++) w[j * R + i] = S.water[Mathf.Min(N - 1, (int)((j + .5f) / k)) * N + Mathf.Min(N - 1, (int)((i + .5f) / k))] ? 1 : 0; for (int it = 0; it < 3; it++) { var o = new float[R * R]; for (int j = 1; j < R - 1; j++) for (int i = 1; i < R - 1; i++) { float s = 0; for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) s += w[(j + y) * R + i + x]; o[j * R + i] = s / 9; } w = o; } for (int i = 0; i < R * R; i++) a[i * 4 + 3] = w[i];
            if (mapTex) Destroy(mapTex); mapTex = new Texture2D(R, R, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp }; var c = new Color32[R * R]; for (int i = 0; i < c.Length; i++) c[i] = new Color32((byte)(Mathf.Clamp01(a[i * 4]) * 255), (byte)(Mathf.Clamp01(a[i * 4 + 1]) * 255), (byte)(Mathf.Clamp01(a[i * 4 + 2]) * 255), (byte)(Mathf.Clamp01(a[i * 4 + 3]) * 255)); mapTex.SetPixels32(c); mapTex.Apply(); gm.SetTexture("_Map", mapTex);
        }

        // ---- smoke, fire, sparks. kind: 0 smoke, 1 flame, 2 glow, 3 ring
        public struct P { public int k; public float x, y, z, vx, vy, vz, g, dr, l, t, s0, s1, a, r, w, add, fi, fo, len, ax, ay, az, dz; public Color c, c2; public bool ez, mv, h2; } readonly List<P> parts = new List<P>(); const int Max = 6000;
        public static P Mk(int k, float x, float y, float z, float l, float s0, float s1, Color c, float a) => new P { k = k, x = x, y = y, z = z, l = l, s0 = s0, s1 = s1, c = c, a = a, r = Rnd(0, 6.28f), add = k == 0 ? 0 : 1, fi = .06f, fo = 1 };
        public void Add(P p) { if (parts.Count < Max) parts.Add(p); }
        static Color C(float r, float g, float b) => new Color(r, g, b);
        void Mv(int k, float x, float y, float z, float vx, float vy, float vz, float dr, float l, float s0, float s1, Color c, Color c2, float a, float fi = .06f, float w = 0, float add = -1, bool ez = false, float fo = 1) { var p = Mk(k, x, y, z, l, s0, s1, c, a); p.mv = true; p.vx = vx; p.vy = vy; p.vz = vz; p.dr = dr; p.c2 = c2; p.h2 = true; p.fi = fi; p.w = w; if (add >= 0) p.add = add; p.ez = ez; p.fo = fo; Add(p); }
        Vector3[] pv = new Vector3[Max * 4]; Color[] pc = new Color[Max * 4]; Vector3[] pu = new Vector3[Max * 4]; int[] pi; readonly List<int> ord = new List<int>(); float[] key = new float[Max]; int[] idx = new int[Max];
        void StepParts(float dt)
        {
            int j = 0; var f = cam.transform.forward; for (int i = 0; i < parts.Count; i++) { var p = parts[i]; p.t += dt; if (p.t >= p.l) continue; if (p.mv) { float dr = Mathf.Exp(-p.dr * dt); p.vx *= dr; p.vy = p.vy * dr - p.g * dt; p.vz *= dr; p.x += p.vx * dt; p.y += p.vy * dt; p.z += p.vz * dt; if (p.y < .1f && p.g > 0) { p.y = .1f; p.vy *= -.35f; p.vx *= .6f; p.vz *= .6f; } } p.dz = p.x * f.x + p.y * f.y - p.z * f.z + (p.k == 0 ? 0 : -.8f); parts[j++] = p; } parts.RemoveRange(j, parts.Count - j);
            int n = parts.Count; for (int i = 0; i < n; i++) { key[i] = -parts[i].dz; idx[i] = i; } Array.Sort(key, idx, 0, n); if (pi == null) { pi = new int[Max * 6]; for (int i = 0; i < Max; i++) { pi[i * 6] = i * 4; pi[i * 6 + 1] = i * 4 + 1; pi[i * 6 + 2] = i * 4 + 2; pi[i * 6 + 3] = i * 4; pi[i * 6 + 4] = i * 4 + 2; pi[i * 6 + 5] = i * 4 + 3; } }
            Vector3 R = cam.transform.right, U = cam.transform.up;
            for (int q = 0; q < n; q++)
            {
                var p = parts[idx[q]]; float t = p.t / p.l, s = p.s0 + (p.s1 - p.s0) * (p.ez ? 1 - (1 - t) * (1 - t) : t); var c = p.h2 ? p.c + (p.c2 - p.c) * t : p.c; c.a = p.a * (t < p.fi ? t / p.fi : 1) * Mathf.Pow(1 - t, p.fo); var o = Art.W(p.x, p.y, p.z); Vector3 a, b;
                if (p.len > 0) { var d = new Vector3(p.ax, p.ay, -p.az); float l = d.magnitude; if (l > 0) d /= l; var side = Vector3.Cross(d, (cam.transform.position - o).normalized); if (side.sqrMagnitude < 1e-4f) side = R; a = side.normalized * s * .5f; b = d * p.len * .5f; }
                else { float r = p.r + p.w * p.t, sn = Mathf.Sin(r), cs = Mathf.Cos(r); a = (R * cs + U * sn) * s * .5f; b = (U * cs - R * sn) * s * .5f; }
                int v = q * 4; pv[v] = o - a - b; pv[v + 1] = o + a - b; pv[v + 2] = o + a + b; pv[v + 3] = o - a + b; float u = p.k * .25f; const float e = .002f; pu[v] = new Vector3(u + e, e, p.add); pu[v + 1] = new Vector3(u + .25f - e, e, p.add); pu[v + 2] = new Vector3(u + .25f - e, 1 - e, p.add); pu[v + 3] = new Vector3(u + e, 1 - e, p.add); pc[v] = pc[v + 1] = pc[v + 2] = pc[v + 3] = c;
            }
            pm.Clear(); if (n > 0) { pm.SetVertices(pv, 0, n * 4); pm.SetColors(pc, 0, n * 4); pm.SetUVs(0, pu, 0, n * 4); pm.SetIndices(pi, 0, n * 6, MeshTopology.Triangles, 0, false); pm.bounds = new Bounds(new Vector3(S.N / 2f, 0, -S.N / 2f), Vector3.one * 900); if (!Art.Mute) Graphics.DrawMesh(pm, Matrix4x4.identity, Art.Fx, 0, cam, 0, null, false, false); }
        }

        // ---- marks on the ground. kind: 0 scorch, 1 tracks, 2 soft disc, 3 ring
        struct D { public float x, z, s, a, l, t, r, asp, lit, y; public int k; public Color c; } readonly List<D> dl = new List<D>(), once = new List<D>(); Vector3[] dv = new Vector3[2400 * 4]; Color[] dc = new Color[2400 * 4]; Vector3[] du = new Vector3[2400 * 4]; int[] di;
        public void Mark(float x, float z, float s, int k, Color c, float a, float l, float r = -99, float asp = 1) { if (dl.Count > 1300) { int i = dl.FindIndex(d => d.k == 1); dl.RemoveAt(i < 0 ? 0 : i); } dl.Add(new D { x = x, z = z, s = s, k = k, c = c, a = a, l = l, r = r < -90 ? Rnd(0, 6.28f) : r, asp = asp }); }
        /// <summary>A ring for this frame only.</summary>
        public void Ring(float x, float z, float s, Color c, float a = 1, float y = 0) => once.Add(new D { x = x, z = z, s = s, k = 3, c = c, a = a, asp = 1, lit = 1, y = y });
        void StepMarks(float dt)
        {
            if (di == null) { di = new int[2400 * 6]; for (int i = 0; i < 2400; i++) { di[i * 6] = i * 4; di[i * 6 + 1] = i * 4 + 1; di[i * 6 + 2] = i * 4 + 2; di[i * 6 + 3] = i * 4; di[i * 6 + 4] = i * 4 + 2; di[i * 6 + 5] = i * 4 + 3; } }
            int n = 0; void Put(D d, float a) { if (n >= 2400) return; float s = Mathf.Sin(d.r), c = Mathf.Cos(d.r), w = d.s * d.asp * .5f, h = d.s * .5f; int v = n++ * 4; float y = .04f + d.y + (d.lit > 0 ? .03f : 0); Vector3 Q(float X, float Z) => Art.W(d.x + X * c + Z * s, y, d.z - X * s + Z * c); dv[v] = Q(-w, -h); dv[v + 1] = Q(w, -h); dv[v + 2] = Q(w, h); dv[v + 3] = Q(-w, h); float u = d.k * .25f; const float e = .002f; du[v] = new Vector3(u + e, e, d.lit); du[v + 1] = new Vector3(u + .25f - e, e, d.lit); du[v + 2] = new Vector3(u + .25f - e, 1 - e, d.lit); du[v + 3] = new Vector3(u + e, 1 - e, d.lit); var q = d.c; q.a = a; dc[v] = dc[v + 1] = dc[v + 2] = dc[v + 3] = q; }
            int j = 0; for (int i = 0; i < dl.Count; i++) { var d = dl[i]; d.t += dt; if (d.t > d.l) continue; dl[j++] = d; if (On(d.x, d.z, d.s)) Put(d, d.a * Mathf.Min(1, (d.l - d.t) / Mathf.Min(6, d.l * .4f))); } dl.RemoveRange(j, dl.Count - j); foreach (var d in once) Put(d, d.a); once.Clear(); dm.Clear(); if (n > 0) { dm.SetVertices(dv, 0, n * 4); dm.SetColors(dc, 0, n * 4); dm.SetUVs(0, du, 0, n * 4); dm.SetIndices(di, 0, n * 6, MeshTopology.Triangles, 0, false); dm.bounds = new Bounds(new Vector3(S.N / 2f, 0, -S.N / 2f), Vector3.one * 900); if (!Art.Mute) Graphics.DrawMesh(dm, Matrix4x4.identity, Art.Decal, 0, cam, 0, null, false, false); }
        }

        // ---- effects
        public float Near(float x, float z) => Mathf.Max(0, 1 - Mathf.Sqrt((x - tx) * (x - tx) + (z - tz) * (z - tz)) / 55);
        public void Flash(float x, float y, float z, float i, Color c, float l = .35f) { int b = 0; for (int q = 1; q < 4; q++) if (fk[q] < fk[b]) b = q; fl[b].transform.position = Art.W(x, y, z); fl[b].color = c; fi[b] = Mathf.Sqrt(i) * .2f; fk[b] = 1; fd[b] = l; fl[b].range = Mathf.Clamp(12 + i * .12f, 14, 90); }
        public void Shake(float v) => shake = Mathf.Max(shake, v);
        public void Dust(float x, float z, int n, float s, Color? col = null) { var c = col ?? (snow > 0 ? C(.8f, .84f, .9f) : C(.62f, .48f, .32f)); for (int i = 0; i < n; i++) Mv(0, x + Rnd(-s, s) * .4f, .2f, z + Rnd(-s, s) * .4f, Rnd(-1, 1) * s, Rnd(.3f, 1.2f), Rnd(-1, 1) * s, 2.2f, Rnd(.7f, 1.5f), s * .5f, s * 1.7f, c, c, .42f); }
        public void Spark(float x, float y, float z, int n, float v, Color? col = null) { var c = col ?? C(3, 1.5f, .4f); for (int i = 0; i < n; i++) { float a = Rnd(0, 6.28f), u = Rnd(.2f, 1), vx = Mathf.Cos(a) * v * u, vz = Mathf.Sin(a) * v * u, vy = Rnd(.4f, 1.3f) * v; var p = Mk(2, x, y, z, Rnd(.3f, .8f), .2f, .06f, c, 1); p.mv = true; p.vx = vx; p.vy = vy; p.vz = vz; p.g = 16; p.dr = .4f; p.ax = vx; p.ay = vy; p.az = vz; p.len = .6f; Add(p); } }
        public void Muzzle(float x, float y, float z, float h, float s) { float dx = Mathf.Sin(h), dz = Mathf.Cos(h); Add(Mk(2, x + dx * s * .4f, y, z + dz * s * .4f, .09f, s * 2.6f, s * 1.6f, C(3, 1.7f, .6f), 1)); var p = Mk(1, x + dx * s * .6f, y, z + dz * s * .6f, .1f, s * .7f, s * .9f, C(4, 2.2f, .8f), 1); p.ax = dx; p.az = dz; p.len = s * 2.2f; Add(p); if (s > .7f) { for (int i = 0; i < 3; i++) { float v = Rnd(1, 3); Mv(0, x + dx * s * .7f, y, z + dz * s * .7f, dx * v, Rnd(.2f, .8f), dz * v, 2, Rnd(.5f, 1), s * .5f, s * 1.6f, C(.5f, .47f, .43f), C(.5f, .47f, .43f), .35f); } Flash(x, y + 1, z, 30 * s, C(1, .69f, .38f), .12f); Dust(x + dx * 1.5f, z + dz * 1.5f, 2, s); } }
        public void Tracer(float ax, float ay, float az, float bx, float by, float bz, Color? col = null, float w = .17f) { float dx = bx - ax, dy = by - ay, dz = bz - az, d = Mathf.Max(.1f, Mathf.Sqrt(dx * dx + dy * dy + dz * dz)), v = 95; var p = Mk(2, ax, ay, az, Mathf.Max(.05f, d / v), w, w, col ?? C(4, 2.4f, .8f), 1); p.mv = true; p.vx = dx / d * v; p.vy = dy / d * v; p.vz = dz / d * v; p.fo = .1f; p.fi = .01f; p.ax = dx; p.ay = dy; p.az = dz; p.len = Mathf.Min(4, d * .5f); Add(p); }
        public void Boom(float x, float z, float s, float y = 0)
        {
            Add(Mk(2, x, y + s * .6f, z, .22f, s * 7, s * 3, C(3.4f, 2, .9f), 1)); int n = Mathf.RoundToInt(5 + s * 4); for (int i = 0; i < n; i++) { float a = Rnd(0, 6.28f), r = Rnd(0, 1) * s; Mv(1, x + Mathf.Cos(a) * r * .5f, y + Rnd(.2f, 1) * s * .8f, z + Mathf.Sin(a) * r * .5f, Mathf.Cos(a) * s * Rnd(.6f, 2.4f), Rnd(.8f, 3) * s * .9f, Mathf.Sin(a) * s * Rnd(.6f, 2.4f), 3, Rnd(.35f, .75f), s * .9f, s * 2.1f, C(4.2f, 2, .55f), C(1.6f, .28f, .03f), 1, .06f, Rnd(-1.5f, 1.5f), .55f, true); }
            for (int i = 0; i < n; i++) { float a = Rnd(0, 6.28f); Mv(0, x + Mathf.Cos(a) * s * .4f, y + Rnd(.3f, 1.4f) * s, z + Mathf.Sin(a) * s * .4f, Mathf.Cos(a) * s * Rnd(.2f, 1.1f), Rnd(.8f, 2.2f) * Mathf.Sqrt(s) * 1.4f, Mathf.Sin(a) * s * Rnd(.2f, 1.1f), 1.1f, Rnd(1.2f, 2.8f) * Mathf.Sqrt(s), s * .8f, s * 2.9f, C(.1f, .085f, .075f), C(.3f, .27f, .24f), .8f, .16f, Rnd(-.5f, .5f), -1, true); }
            Spark(x, y + .4f, z, Mathf.RoundToInt(5 + s * 5), 5 + s * 2.4f); if (y < 1) { Dust(x, z, Mathf.RoundToInt(3 + s * 3), s * 1.5f); Mark(x, z, s * 4.2f, 0, C(.025f, .02f, .017f), .75f, 90); if (s > .8f) Chunks(x, z, Mathf.RoundToInt(s * 4), s); } Flash(x, y + 1.6f * s, z, 90 * s, C(1, .54f, .23f), .4f); if (s > 1) Shake(s * .1f * Near(x, z));
        }
        struct Chunk { public float x, y, z, vx, vy, vz, t, l, s, r; } readonly List<Chunk> chunks = new List<Chunk>(); void Chunks(float x, float z, int n, float s) { for (int i = 0; i < n && chunks.Count < 160; i++) { float a = Rnd(0, 6.28f), v = Rnd(2, 6) * Mathf.Sqrt(s); chunks.Add(new Chunk { x = x, y = .4f, z = z, vx = Mathf.Cos(a) * v, vz = Mathf.Sin(a) * v, vy = Rnd(4, 9) * Mathf.Sqrt(s), l = Rnd(1.6f, 3), s = Rnd(.1f, .28f) * Mathf.Sqrt(s), r = Rnd(0, 6) }); } }
        public void Smoke(float x, float y, float z, float s, bool dark) { float g = dark ? .07f : .32f; Mv(0, x + Rnd(-.2f, .2f) * s, y, z + Rnd(-.2f, .2f) * s, .5f, Rnd(1.4f, 2.4f), Rnd(-.2f, .2f), 0, Rnd(1.6f, 3), s * .6f, s * 2.2f, C(g, g * .93f, g * .88f), C(g + .2f, g + .19f, g + .18f), .6f, .15f, Rnd(-.5f, .5f)); }
        public void Fire(float x, float y, float z, float s) => Mv(1, x + Rnd(-.4f, .4f) * s, y, z + Rnd(-.4f, .4f) * s, .3f, Rnd(1.2f, 2.4f), 0, 0, Rnd(.4f, .8f), s * .9f, s * .4f, C(4, 1.9f, .5f), C(1.8f, .3f, .03f), .9f, .06f, 0, .7f);
        public void Nuke(float x, float z)
        {
            white = Near(x, z) > 0 ? 1 : .35f; Shake(1.6f); Flash(x, 14, z, 2600, C(1, .75f, .44f), 3.2f); Add(Mk(2, x, 7, z, 1.6f, 70, 36, C(4, 2.7f, 1.4f), 1)); foreach (float s in new[] { 60f, 90f }) waves.Add(new Wave { x = x, z = z, l = 1.2f + s * .008f, s = s, c = C(1, .86f, .62f) });
            for (int i = 0; i < 130; i++) { float a = Rnd(0, 6.28f), v = Rnd(10, 26); Mv(0, x + Mathf.Cos(a) * 2, Rnd(.4f, 1.6f), z + Mathf.Sin(a) * 2, Mathf.Cos(a) * v, Rnd(0, 1.4f), Mathf.Sin(a) * v, 1.5f, Rnd(4, 8), 3, 9, C(.5f, .38f, .26f), C(.34f, .29f, .24f), .6f, .03f, Rnd(-.3f, .3f), -1, true); }
            for (int i = 0; i < 80; i++) { float h = Rnd(0, 1), a = Rnd(0, 6.28f); Mv(0, x + Mathf.Cos(a) * Rnd(0, 2), h * 3, z + Mathf.Sin(a) * Rnd(0, 2), Mathf.Cos(a) * .4f, 3 + h * 9, Mathf.Sin(a) * .4f, .62f, Rnd(8, 13), 3, 7.5f, C(.34f, .2f, .11f), C(.24f, .21f, .19f), .95f, .05f, Rnd(-.3f, .3f), -1, true, .55f); }
            for (int i = 0; i < 150; i++) { float a = Rnd(0, 6.28f), q = Rnd(0, 1), v = Rnd(2, 9); Mv(0, x, 3, z, Mathf.Cos(a) * v, 10 + Rnd(-1.2f, 2.2f) - v * .3f, Mathf.Sin(a) * v, .66f, Rnd(9, 14), 4.5f, 12, q < .4f ? C(1.3f, .46f, .12f) : C(.36f, .22f, .14f), C(.27f, .24f, .22f), .95f, .04f, Rnd(-.35f, .35f), -1, true, .55f); }
            for (int i = 0; i < 70; i++) { float a = Rnd(0, 6.28f), v = Rnd(1, 7); Mv(1, x, 2 + Rnd(0, 3), z, Mathf.Cos(a) * v, Rnd(5, 16), Mathf.Sin(a) * v, .75f, Rnd(1.6f, 3.4f), 7, 12, C(4, 1.9f, .6f), C(1.4f, .22f, .03f), .9f, .06f, Rnd(-.7f, .7f), .6f); } Mark(x, z, 40, 0, C(.03f, .024f, .018f), 1, 300); Mark(x, z, 32, 0, C(.025f, .02f, .016f), 1, 300); Mark(x, z, 22, 0, C(.015f, .012f, .01f), .9f, 300);
        }
        public void Emp(float x, float z) { Flash(x, 8, z, 700, C(.5f, .72f, 1), 1.2f); Add(Mk(2, x, 4, z, .7f, 40, 10, C(1.4f, 2.4f, 4), 1)); foreach (float s in new[] { 22f, 34f, 46f }) waves.Add(new Wave { x = x, z = z, l = .5f + s * .025f, s = s, c = C(.45f, .8f, 1) }); for (int i = 0; i < 60; i++) { float a = Rnd(0, 6.28f), r = Rnd(0, 16); Spark(x + Mathf.Cos(a) * r, Rnd(.4f, 3), z + Mathf.Sin(a) * r, 2, 4, C(.6f, 1.6f, 4)); } Shake(.5f); }
        public void SatBeam(float x, float z) { beams.Add(new Beam { x = x, z = z }); Shake(.5f); }
        public void Icept(float ax, float az, float x, float z, float y) { if (Mathf.Abs(ax - x) + Mathf.Abs(az - z) > 1) Tracer(ax, 3, az, x, y, z, C(1, 2.6f, 4), .3f); Boom(x, z, .45f, y); Add(Mk(3, x, y, z, .35f, .6f, 4, C(1, 2, 3.4f), .8f)); }
        public void Laser(float ax, float ay, float az, float bx, float by, float bz, Color c, float w, float l = .14f) { float dx = bx - ax, dy = by - ay, dz = bz - az, d = Mathf.Max(.1f, Mathf.Sqrt(dx * dx + dy * dy + dz * dz)); int n = Mathf.Max(2, Mathf.CeilToInt(d / 2.6f)); for (int q = 0; q < 2; q++) for (int i = 0; i < n; i++) { float f = (i + .5f) / n; var p = Mk(2, ax + dx * f, ay + dy * f, az + dz * f, l, q == 0 ? w * 3.2f : w, q == 0 ? w * 2 : w * .6f, q == 0 ? c : C(c.r * .5f + 2.4f, c.g * .5f + 2.4f, c.b * .5f + 2.4f), q == 0 ? .55f : 1); p.ax = dx; p.ay = dy; p.az = dz; p.len = d / n * 3.4f; p.fo = .8f; p.fi = .01f; Add(p); } Add(Mk(2, bx, by, bz, l * 1.3f, w * 11, w * 5, c, 1)); }
        public void Heal(float x, float z) { for (int i = 0; i < 7; i++) Mv(2, x + Rnd(-1.1f, 1.1f), Rnd(.3f, 1.2f), z + Rnd(-1.1f, 1.1f), 0, Rnd(1.6f, 3), 0, 0, Rnd(.6f, 1.2f), .7f, .2f, C(.7f, 3, .6f), C(.7f, 3, .6f), 1); }
        public void AddJets(float x, float z, float a, int n, int pl, bool big) => jets.Add(new Jet { x = x, z = z, a = a, n = n, pl = pl, big = big });
        public void AddFly(string m, float x, float z, float t, float l, bool up, int pl) => fly.Add(new Fly { m = m, x = x, z = z, t = t, l = l, up = up, pl = pl, a = Rnd(0, 6.28f) });
        public void Dead(Ev e) { rec.TryGetValue(e.id, out var r); rec.Remove(e.id); if (e.big) return; int d = Rnd(0, 1) < .5f ? 1 : -1; string k = e.b && e.pl >= 0 && e.s == "isilo" ? S.P[e.pl].B["isilo"].m : e.s; if (e.b) { wreck.Add(new Wreck { k = k, pl = e.pl, x = e.x, z = e.z, h = e.a, l = 2.6f, kind = 1, d = d }); if (e.s == "house0" || e.s == "house1" || e.s == "tower" || e.y >= 1) rubble.Add(new Vector4(e.x, e.z, e.r * .5f, e.a)); } else if (e.air) wreck.Add(new Wreck { k = k, pl = e.pl, x = e.x, z = e.z, y = r?.y ?? 8, v = 12, h = e.a, l = 9, kind = 2, d = d }); else if (e.ar == Ar.Inf) wreck.Add(new Wreck { k = k, pl = e.pl, x = e.x, z = e.z, h = e.a, l = 8, kind = 3, d = d }); else wreck.Add(new Wreck { k = k, pl = e.pl, x = e.x, z = e.z, h = e.a, th = e.v, l = 22, kind = 0, d = d }); }

        // ---- camera
        public bool On(float x, float z, float r) { float hw = dist * .36f * cam.aspect + 12, z0 = tz - dist * .62f - 12, z1 = tz + dist * .4f + 8; return Mathf.Abs(x - tx) < hw + (tz - z) * .25f * cam.aspect + r && z > z0 - r && z < z1 + r; }
        public void Place() { const float t = .93f; float sx = 0, sz = 0; if (shake > .01f) { sx = Rnd(-1, 1) * shake; sz = Rnd(-1, 1) * shake; } cam.transform.position = Art.W(tx + sx, dist * Mathf.Sin(t), tz + dist * Mathf.Cos(t) + sz); cam.transform.LookAt(Art.W(tx + sx, 0, tz + sz)); }
        public bool Pick(Vector2 p, float y, out float x, out float z) { var r = cam.ScreenPointToRay(p); x = z = 0; if (Mathf.Abs(r.direction.y) < 1e-4f) return false; float d = (y - r.origin.y) / r.direction.y; if (d < 0) return false; var q = r.origin + r.direction * d; x = q.x; z = -q.z; return true; }
        /// <summary>Screen point (y from the top) of a spot in the world.</summary>
        public Vector2 Proj(float x, float y, float z) { var p = cam.WorldToScreenPoint(Art.W(x, y, z)); return p.z < 0 ? new Vector2(-999, -999) : new Vector2(p.x, Screen.height - p.y); }

        void Fog(float dt)
        {
            int F = S.F; if (me < 0) return; var p = S.P[me]; float a = fogInit ? Mathf.Min(1, dt * 5) : 1; fogInit = true; for (int i = 0; i < F * F; i++) fogF[i] = p.vis[i] != 0 ? 1 : p.seen[i] != 0 ? .4f : .035f; for (int k = 0; k < 2; k++) { for (int i = 1; i < F * F - 1; i++) fogC[i] = (fogF[i - 1] + fogF[i] * 2 + fogF[i + 1]) * .25f; for (int i = F; i < F * (F - 1); i++) fogF[i] = (fogC[i - F] + fogC[i] * 2 + fogC[i + F]) * .25f; } for (int i = 0; i < F * F; i++) { fogA[i] += (fogF[i] - fogA[i]) * a; fogB[i] = (byte)(fogA[i] * 255); } Art.FogT.LoadRawTextureData(fogB); Art.FogT.Apply(false);
        }
        bool Ok(float x, float z) => me < 0 || S.Vis(me, x, z); bool Ex(float x, float z) => me < 0 || S.Seen(me, x, z);
        Art.Look L(int pl) => Art.Look.New(pl); public string ghost; public float gx, gz, gh; public bool ghostOk; readonly MaterialPropertyBlock gmb = new MaterialPropertyBlock(); static Mesh domeMesh;

        // ---- one picture
        /// <param name="al">how far we are between the last two steps of the rules, 0 to 1</param>
        public void Frame(float dt, float al)
        {
            if (S == null) return; T += dt; Place(); Fog(dt); Art.World(S.N, me >= 0, snow, T); Art.Begin(); foreach (var p in S.props) { if (!On(p.x, p.z, 9)) continue; var o = L(-1); if (p.k == "rock") { o.s = p.r * 1.12f; Art.Draw("rock" + ((int)(p.x * 3 + p.z) % 3 + 3) % 3, p.x, -.15f, p.z, p.x * 2.1f, o); } else { o.s = .8f + p.r * .45f; o.rx = Mathf.Sin(T * .8f + p.x) * .02f; Art.Draw(tree, p.x, 0, p.z, p.a, o); } }
            foreach (var p in pebbles) if (On(p.x, p.y, 1)) { var o = L(-1); o.s = p.z; Art.Draw("peb", p.x, -p.z * .2f, p.y, p.w, o); } foreach (var p in S.piles) if (p.amt > 0 && On(p.x, p.z, 4)) { var o = L(-1); o.sy = .45f + .55f * Mathf.Min(1, p.amt / p.max); Art.Draw("pile", p.x, 0, p.z, .2f, o); } foreach (var r in rubble) if (On(r.x, r.y, 6) && Ex(r.x, r.y)) { var o = L(-1); o.s = r.z * .52f; o.sy = .8f; Art.Draw("rubble", r.x, -.05f, r.y, r.w, o); }
            Zones(dt); Buildings(dt); Units(dt, al); Shots(dt); Sky(dt); Wrecks(dt); foreach (var w in waves) { float f = w.t / w.l; Ring(w.x, w.z, 2 + w.s * (1 - (1 - f) * (1 - f)), w.c, (1 - f) * .95f, .4f); } for (int i = waves.Count - 1; i >= 0; i--) { var w = waves[i]; w.t += dt; if (w.t >= w.l) waves.RemoveAt(i); else waves[i] = w; }
            for (int i = chunks.Count - 1; i >= 0; i--) { var c = chunks[i]; c.t += dt; if (c.t > c.l) { chunks.RemoveAt(i); continue; } c.vy -= 18 * dt; c.x += c.vx * dt; c.y += c.vy * dt; c.z += c.vz * dt; if (c.y < .05f) { c.y = .05f; c.vy *= -.3f; c.vx *= .5f; c.vz *= .5f; } chunks[i] = c; if (On(c.x, c.z, 1) && Ok(c.x, c.z)) { var o = L(-1); o.s = c.s * Mathf.Min(1, (c.l - c.t) * 2); o.rx = c.r + c.t * 6; Art.Draw("peb", c.x, c.y, c.z, c.r, o); } }
            if (ghost != null && Art.Models.TryGetValue(ghost, out var gmod)) { var g = Art.Glow; gmb.SetColor("_Color", ghostOk ? new Color(.3f, 1, .25f, .5f) : new Color(1, .16f, .1f, .5f)); foreach (var p in gmod.parts) if (!Art.Mute) Graphics.DrawMesh(p.mesh, Matrix4x4.TRS(Art.W(gx, .05f, gz), Quaternion.Euler(0, -gh * Mathf.Rad2Deg, 0), Vector3.one) * Matrix4x4.Translate(p.pivot), g, 0, cam, 0, gmb, false, false); }
            shake *= Mathf.Exp(-dt * 4.5f); for (int i = 0; i < 4; i++) { fk[i] = Mathf.Max(0, fk[i] - dt / fd[i].NotZero()); fl[i].intensity = fi[i] * fk[i] * fk[i]; fl[i].enabled = fk[i] > .02f && quality > 0; } if (white > 0) white -= dt * .55f; StepParts(dt); StepMarks(dt); QualitySettings.shadowDistance = dist * 1.75f + 16; Art.Flush(true);
        }
        void Zones(float dt)
        {
            foreach (var z in S.zones)
            {
                if (z.k == "scan") { if (me < 0 || S.Ally(z.pl, me)) Ring(z.x, z.z, z.r * 2.27f, C(.4f, .8f, 1), .5f * Mathf.Min(1, z.t / 2)); continue; } if (!Ok(z.x, z.z)) continue; if (z.k == "mine") { if (On(z.x, z.z, 2)) Art.Draw("mine", z.x, 0, z.z, z.x, L(z.pl)); continue; }
                if (z.k == "dome") { if (!domeMesh) { var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); domeMesh = g.GetComponent<MeshFilter>().sharedMesh; Destroy(g); } gmb.SetColor("_Color", new Color(.25f, .65f, 1, Mathf.Min(1, Mathf.Min(z.t / 2, (45 - z.t) * 2 + .05f)))); if (!Art.Mute) Graphics.DrawMesh(domeMesh, Matrix4x4.TRS(Art.W(z.x, 0, z.z), Quaternion.identity, new Vector3(z.r * 2, z.r * 1.45f, z.r * 2)), Art.Dome, 0, cam, 0, gmb, false, false); continue; }
                once.Add(new D { x = z.x, z = z.z, s = z.r * 2.5f, k = 2, c = z.k == "rad" ? C(.55f, .42f, .06f) : C(.24f, .46f, .03f), a = (z.k == "rad" ? .3f : .55f) * Mathf.Min(1, z.t / 3), asp = 1, r = z.x }); if (z.k == "rad" && Rnd(0, 1) < dt * 8) { float a = Rnd(0, 6.28f), q = Rnd(0, z.r); Fire(z.x + Mathf.Cos(a) * q, .3f, z.z + Mathf.Sin(a) * q, 1.2f); Smoke(z.x + Mathf.Cos(a) * q, .8f, z.z + Mathf.Sin(a) * q, 2, true); }
            }
        }
        void Buildings(float dt)
        {
            foreach (var b in S.blds)
            {
                if (!rec.TryGetValue(b.id, out var r)) rec[b.id] = r = new Rec { e = b }; bool mine = me < 0 || S.Ally(b.pl, me), v = mine || Ok(b.x, b.z); if (v) { r.seen = true; r.hp = b.hp / b.mhp; r.prog = b.prog; } r.vis = v; if (!mine && !r.seen && !(b.d.neutral && Ex(b.x, b.z))) continue; if (!On(b.x, b.z, 9)) continue; float hp = r.hp, pr = r.prog; string k = b.d.m ?? b.k; if (!Art.Models.TryGetValue(k, out var mo)) continue; float top = mo.top, hit = Mathf.Max(0, 1 - (S.t - b.hitT) * 7); var o = L(b.d.neutral ? -1 : b.pl); if (b.k == "derrick") o.pl = -1; o.th = b.th - b.h; o.burn = hp < .5f && pr >= 1 ? (.5f - hp) * 1.1f : 0; o.fire = 1; o.clip = pr < 1 ? .3f + pr * top : 99; o.hit = v ? hit * .6f : 0; Art.Draw(k, b.x, 0, b.z, b.h, o);
                if (b.pl >= 0 && v && pr >= 1 && S.P[b.pl].fort > S.t) Ring(b.x, b.z, Mathf.Max(b.d.bw, b.d.bh) * 1.5f, C(.35f, .7f, 1), .6f + .25f * Mathf.Sin(T * 4)); if (v && b.d.neutral && b.pl >= 0 && b.inside != null) { var c = S.Ally(b.pl, me) ? C(.35f, .75f, 1) : C(1, .25f, .15f); Ring(b.x, b.z, b.d.bw * 1.55f, c, .5f); }
                if (pr < 1 && v && Rnd(0, 1) < dt * 7) Dust(b.x + Rnd(-.5f, .5f) * b.d.bw, b.z + Rnd(-.5f, .5f) * b.d.bh, 1, 1); if (!v || pr < 1) continue; if (hp < .62f && Rnd(0, 1) < dt * (1 - hp) * 13) { float x = b.x + Mathf.Sin(b.id * 3) * b.d.bw * .26f, z = b.z + Mathf.Cos(b.id * 5) * b.d.bh * .2f; Smoke(x, top * .62f, z, 1.5f, true); if (hp < .38f) Fire(x, top * .6f, z, 1.7f); } int f = b.h > 1 ? -1 : 1; if (b.k == "ipower" && Rnd(0, 1) < dt * 5) Smoke(b.x + (Rnd(0, 1) < .5f ? -1.1f : 1.2f) * f, 2.7f, b.z - .3f * f, 1, false);
                if (b.emp > S.t && Rnd(0, 1) < dt * 14) Spark(b.x + Rnd(-.4f, .4f) * b.d.bw, Rnd(.6f, 3), b.z + Rnd(-.4f, .4f) * b.d.bh, 2, 2.5f, C(.6f, 1.6f, 4)); if (b.d.sw != null && k == "isilo" && !(b.sw > 290)) { float y = .35f - (b.sw > 0 ? Mathf.Min(1.6f, b.sw / 300 * 1.6f) : 0); if (b.d.sw == "nuke" || b.d.sw == "hyper") Art.Draw("nuke", b.x, y, b.z, 0, L(b.pl)); else for (int q = 0; q < 4; q++) Art.Draw("msl", b.x + (q % 2 != 0 ? .55f : -.55f), y, b.z + (q > 1 ? .55f : -.55f), 0, L(b.pl)); }
            }
        }
        void Units(float dt, float al)
        {
            float W(float a) => Sim.Wrap(a); foreach (var u in S.units)
            {
                float x = u.px + (u.x - u.px) * al, z = u.pz + (u.z - u.pz) * al; if (!rec.TryGetValue(u.id, out var r)) rec[u.id] = r = new Rec { e = u, h = u.h, w = Rnd(0, 6), y = u.y }; r.x = x; r.z = z; float a = Mathf.Min(1, dt * (u.d.ar == Ar.Inf ? 12 : 9)); r.h = W(r.h + W(u.h - r.h) * a); r.th = W(r.th + W(u.th - r.th) * Mathf.Min(1, dt * 12)); r.vis = me < 0 || u.pl == me || (Ok(u.x, u.z) && S.Sees(me, u)); r.y += (u.y - r.y) * Mathf.Min(1, dt * 6); if (!r.vis || !On(x, z, u.d.sup ? 9 : 5)) continue;
                if (u.bst > S.t) { Ring(x, z, u.d.r * 2.8f + .6f, C(1, .7f, .15f), .7f); if (Rnd(0, 1) < dt * 2) Mv(2, x + Rnd(-.8f, .8f), .6f, z + Rnd(-.8f, .8f), 0, 2, 0, 0, .7f, .5f, .15f, C(3, 1.9f, .4f), C(3, 1.9f, .4f), .9f); } if (u.d.w3 != null) { r.t2 = W(r.t2 + W(u.a2 - r.t2) * Mathf.Min(1, dt * 12)); r.t3 = W(r.t3 + W(u.a3 - r.t3) * Mathf.Min(1, dt * 12)); } float hit = Mathf.Max(0, 1 - (S.t - u.hitT) * 7), hp = u.hp / u.mhp; var o = L(u.pl);
                if (u.d.ar == Ar.Inf) { r.w += u.mv * dt * 2.7f; bool mv = u.mv > .4f; o.leg = mv ? Mathf.Sin(r.w) * .62f : 0; o.rx = mv ? .07f : 0; o.hit = hit * .4f; Art.Draw(u.k, x, mv ? Mathf.Abs(Mathf.Sin(r.w)) * .05f : 0, z, r.h, o); }
                else if (u.d.hover)
                {
                    float f = Mathf.Sin(u.h) * u.vx + Mathf.Cos(u.h) * u.vz, l = Mathf.Cos(u.h) * u.vx - Mathf.Sin(u.h) * u.vz, tb = u.d.orbit > 0 ? Mathf.Clamp(-u.bank * 1.4f, -.5f, .5f) : -l * .035f; r.bk += (tb - r.bk) * Mathf.Min(1, dt * 3); o.rz = r.bk; o.rx = u.d.orbit > 0 ? 0 : .04f + f * .022f; o.hit = hit * .6f; o.burn = hp < .4f ? .4f - hp : 0; Art.Draw(u.k, x, r.y + (r.y > 3 ? Mathf.Sin(T * 1.7f + u.id) * .12f : 0), z, r.h, o);
                    if (u.d.orbit <= 0 && r.y < 9 && Rnd(0, 1) < dt * 9) { float q = Rnd(0, 6.28f); var c = snow > 0 ? C(.85f, .88f, .95f) : C(.62f, .48f, .32f); Mv(0, x + Mathf.Cos(q) * 2, .2f, z + Mathf.Sin(q) * 2, Mathf.Cos(q) * 5, .3f, Mathf.Sin(q) * 5, 2, 1, .6f, 2.2f, c, c, .2f); } if (hp < .5f && Rnd(0, 1) < dt * (1 - hp) * 11) Smoke(x, r.y, z, .7f, true);
                }
                else if (u.d.fly)
                {
                    float b = u.air == 0 ? 0 : Mathf.Clamp(-u.bank * 1.2f, -.8f, .8f); r.bk += (b - r.bk) * Mathf.Min(1, dt * 4); o.rz = r.bk; o.hit = hit * .6f; Art.Draw(u.k, x, .55f + r.y, z, r.h, o); if (u.air != 0) { float sx = Mathf.Sin(r.h), cz = Mathf.Cos(r.h); foreach (int s in new[] { -1, 1 }) Add(Mk(2, x - sx * 1.9f + cz * s * .17f, .6f + r.y, z - cz * 1.9f - sx * s * .17f, .12f, .8f, .2f, C(1.2f, 1.6f, 3), .8f)); if (Rnd(0, 1) < dt * 30) Add(Mk(0, x - sx * 2.2f, .6f + r.y, z - cz * 2.2f, 1.1f, .3f, 1.1f, C(.8f, .8f, .82f), .16f)); }
                }
                else
                {
                    bool mv = u.mv > .6f; float bob = mv ? Mathf.Sin(T * 17 + u.id) * .012f : 0; r.kick = Mathf.Max(0, r.kick - dt * 5); o.th = r.th; o.th2 = r.t2; o.th3 = r.t3; o.rx = (mv ? Mathf.Sin(T * 9 + u.id) * .012f : 0) - r.kick * .05f * Mathf.Cos(r.th); o.rz = r.kick * .05f * Mathf.Sin(r.th); o.burn = hp < .4f ? (.4f - hp) * 1.1f : 0; o.hit = hit * .6f; Art.Draw(u.k, x, bob, z, r.h, o); if (u.emp > S.t && Rnd(0, 1) < dt * 9) Spark(x + Rnd(-1, 1), Rnd(.5f, 1.6f), z + Rnd(-1, 1), 2, 2, C(.6f, 1.6f, 4)); float sx = Mathf.Sin(r.h), cz = Mathf.Cos(r.h);
                    if (mv) { r.tr += u.mv * dt; if (r.tr > 1.05f) { r.tr = 0; float w = u.d.r * 1.35f; Mark(x - sx * u.d.r * .7f, z - cz * u.d.r * .7f, 1.25f, 1, snow > 0 ? C(.33f, .35f, .4f) : C(.1f, .07f, .04f), u.d.crush ? .42f : .24f, 20, r.h, w * 1.18f); if (quality > 0) Dust(x - sx * u.d.r, z - cz * u.d.r, 1, u.d.r * .55f); } }
                    if (hp < .5f && Rnd(0, 1) < dt * (1 - hp) * 9) Smoke(x, 1.3f, z, .7f, true); if (hp < .25f && Rnd(0, 1) < dt * 6) Fire(x, 1.2f, z, .7f); if (u.load > 0) { var c = L(-1); c.s = .34f; Art.Draw("pile", x - sx * .85f, .72f, z - cz * .85f, r.h, c); }
                } if (u.wk) { u.wk = false; if (Rnd(0, 1) < dt * 14) Spark(x + Mathf.Sin(u.h) * 1.3f, .9f, z + Mathf.Cos(u.h) * 1.3f, 3, 3, C(2, 2.4f, 3)); }
            }
        }
        void Shots(float dt)
        {
            foreach (var s in S.shots)
            {
                if (s.wait > 0 || !s.go) continue; float dx = s.tx - s.x, dz = s.tz - s.z, f = Mathf.Clamp01(1 - Mathf.Sqrt(dx * dx + dz * dz) / Mathf.Max(1, s.D)), h = Mathf.Atan2(dx, dz), y; if (s.w.fx == Fx.Arc) y = 1.6f + Mathf.Sin(Mathf.PI * f) * s.D * .3f; else { float ty = 8; if (s.air) { var e = S.Get(s.t); if (e != null) ty = Mathf.Max(1, e.y); } y = s.air ? s.y + (ty - s.y) * f : s.y > 1.5f ? s.y - (s.y - 1) * f : 1.25f; } if (!s.seen) { s.seen = true; s.vx = s.x; s.vy = y; s.vz = s.z; } float k = Mathf.Min(1, dt * 15), px = s.vx, py = s.vy, pz = s.vz; s.vx += (s.x + Mathf.Sin(h) * s.w.v * .03f - px) * k; s.vz += (s.z + Mathf.Cos(h) * s.w.v * .03f - pz) * k; s.vy += (y - py) * k; if (!Ok(s.x, s.z)) continue; float X = s.vx, Y = s.vy, Z = s.vz, sx = Mathf.Sin(h), cz = Mathf.Cos(h);
                if (s.w.fx == Fx.Shell) { var p = Mk(2, X, Y, Z, .07f, .35f, .25f, C(4, 2.3f, .8f), 1); p.ax = sx; p.az = cz; p.len = 1.9f; Add(p); }
                else { float pit = Mathf.Atan2(y - py, Mathf.Max(.01f, Mathf.Sqrt((X - px) * (X - px) + (Z - pz) * (Z - pz)))); bool big = s.w.fx == Fx.Arc && s.w.d > 250; var o = L(big || s.w.fx == Fx.Drone ? s.pl : -1); if (big) { o.rx = Mathf.PI / 2 - pit; o.s = .72f; Art.Draw("msl", X, Y, Z, h, o); } else { o.rx = -pit; o.s = s.w.fx == Fx.Arc ? 1.25f : s.w.fx == Fx.Drone ? .8f : 1; Art.Draw(s.w.fx == Fx.Drone ? "sdrone" : "missile", X, Y, Z, h, o); } if (Rnd(0, 1) < dt * 60) { Mv(0, X - sx * .4f, Y, Z - cz * .4f, 0, .3f, 0, 0, Rnd(.6f, 1.2f), .25f, .95f, C(.62f, .6f, .57f), C(.62f, .6f, .57f), .4f); } Add(Mk(2, X - sx * .45f, Y, Z - cz * .45f, .06f, .9f, .4f, C(4, 1.9f, .6f), .9f)); }
            }
        }
        void Sky(float dt)
        {
            for (int i = jets.Count - 1; i >= 0; i--)
            {
                var j = jets[i]; j.t += dt; if (j.t > 6) { jets.RemoveAt(i); continue; } float sx = Mathf.Sin(j.a), cz = Mathf.Cos(j.a), D = (j.t - 2.5f) * (j.big ? 22 : 36);
                for (int q = 0; q < j.n; q++) { float o = (q - (j.n - 1) / 2f) * 4.6f, b = -Mathf.Abs(q - (j.n - 1) / 2f) * 3, x = j.x + sx * (D + b) + cz * o, z = j.z + cz * (D + b) - sx * o, y = j.big ? 15 : 12; if (!On(x, z, 9)) continue; var k = L(j.pl); k.s = j.big ? 1.9f : 1.15f; Art.Draw("jet", x, y, z, j.a, k); foreach (int e in new[] { -1, 1 }) Add(Mk(2, x - sx * 2.3f + cz * e * .25f, y, z - cz * 2.3f - sx * e * .25f, .12f, 1.1f, .3f, C(1.2f, 1.6f, 3), .8f)); if (Rnd(0, 1) < dt * 30) Add(Mk(0, x - sx * 2.6f, y, z - cz * 2.6f, 1.2f, .4f, 1.4f, C(.8f, .8f, .82f), .2f)); }
            }
            for (int i = fly.Count - 1; i >= 0; i--)
            {
                var f = fly[i]; f.t += dt; if (f.t < 0) continue; if (f.t > f.l) { fly.RemoveAt(i); continue; } bool dr = f.m == "sdrone"; float y = f.up ? 1 + f.t * f.t * 9 : (f.l - f.t) * (dr ? 20 : 46); var o = L(f.pl); if (dr) o.rx = 1.1f; else if (!f.up) o.rx = Mathf.PI; Art.Draw(f.m, f.x, y, f.z, dr ? f.a : 0, o); float s = f.m == "nuke" ? 1.6f : dr ? .35f : .8f, by = f.up ? y : y + 3;
                if (Rnd(0, 1) < dt * 60) for (int j = 0; j < 2; j++) Mv(0, f.x + Rnd(-.3f, .3f), by - j * .8f, f.z + Rnd(-.3f, .3f), Rnd(-1, 1), f.up ? -3 : 1, Rnd(-1, 1), 1, Rnd(1.5f, 3.2f), s * .8f, s * 3, C(.75f, .7f, .64f), C(.5f, .48f, .45f), .6f); Add(Mk(1, f.x, by - .6f, f.z, .1f, s * 2.2f, s, C(4, 2.3f, .8f), 1)); if (f.up && f.t < 1.3f) Dust(f.x, f.z, 1, s * 2.4f, C(.7f, .62f, .52f));
            }
            for (int i = beams.Count - 1; i >= 0; i--)
            {
                var b = beams[i]; b.t += dt; if (b.t > 6) { beams.RemoveAt(i); continue; } beams[i] = b; float a = b.t * 1.5f, r = Mathf.Min(5, b.t * .9f), x = b.x + Mathf.Cos(a) * r, z = b.z + Mathf.Sin(a) * r, w = Mathf.Min(1, b.t * 3) * Mathf.Min(1, (6 - b.t) * 2); for (int q = 0; q < 2; q++) for (float y = 3; y < 40; y += 5) { var p = Mk(2, x, y, z, .06f, (q == 0 ? 3.4f : 1.3f) * w, (q == 0 ? 3.4f : 1.3f) * w, q == 0 ? C(.5f, 1.3f, 3.6f) : C(3, 3.6f, 4.4f), q == 0 ? .5f : 1); p.ay = 1; p.len = 13; p.fo = .2f; p.fi = .01f; Add(p); } Add(Mk(2, x, .8f, z, .08f, 11 * w, 8, C(1.4f, 2.4f, 4), .9f)); Flash(x, 4, z, 260, C(.62f, .81f, 1), .2f); if (Rnd(0, 1) < dt * 26) Boom(x + Rnd(-2, 2), z + Rnd(-2, 2), .8f); if (Rnd(0, 1) < dt * 40) Smoke(x + Rnd(-2, 2), .6f, z + Rnd(-2, 2), 1.8f, true); Shake(.12f * Near(x, z));
            }
        }
        void Wrecks(float dt)
        {
            for (int i = wreck.Count - 1; i >= 0; i--)
            {
                var w = wreck[i]; w.t += dt; if (w.t > w.l) { wreck.RemoveAt(i); continue; } float s = Mathf.Max(0, w.t - w.l + 3) / 3; var o = L(w.pl); if (w.kind == 1 && (w.k.StartsWith("house") || w.k == "tower" || w.k == "derrick")) o.pl = -1;
                if (w.kind == 2) { w.vy -= 9 * dt; w.y = Mathf.Max(0, w.y + w.vy * dt); w.x += Mathf.Sin(w.h) * w.v * dt; w.z += Mathf.Cos(w.h) * w.v * dt; w.rz += dt * 2.6f * w.d; if (Ok(w.x, w.z)) Smoke(w.x, w.y, w.z, 1, true); if (w.y <= 0) { wreck.RemoveAt(i); Boom(w.x, w.z, 1.5f); continue; } o.rz = w.rz; o.burn = .8f; Art.Draw(w.k, w.x, w.y, w.z, w.h, o); wreck[i] = w; continue; }
                if (Ok(w.x, w.z)) w.seen = true; wreck[i] = w; if (!w.seen || !On(w.x, w.z, 6)) continue; if (w.kind == 3) { float f = Mathf.Min(1, w.t * 3.4f); o.rx = -1.5f * f * w.d; Art.Draw(w.k, w.x, .12f * f - s * .5f, w.z, w.h, o); }
                else if (w.kind == 1) { o.burn = .85f; o.fire = 1; o.rz = w.t * .05f * w.d; o.rx = w.t * .03f; Art.Draw(w.k, w.x, -w.t * w.t * 1.1f, w.z, w.h, o); } else { o.th = w.th + .5f * w.d; o.burn = .93f; o.fire = Mathf.Max(0, 1 - w.t / w.l * 1.4f); o.rz = .05f * w.d; Art.Draw(w.k, w.x, -s * 1.3f, w.z, w.h, o); if (w.t < w.l * .5f && Rnd(0, 1) < dt * 6) { Smoke(w.x, 1.1f, w.z, 1.1f, true); if (Rnd(0, 1) < .6f) Fire(w.x + Rnd(-.4f, .4f), .9f, w.z + Rnd(-.4f, .4f), .9f); } }
            }
        }
    }
    static class Small { public static float NotZero(this float f) => f <= 0 ? .35f : f; }

    /// <summary>Glow around bright things, film-like colours, darker corners.</summary>
    public class Post : MonoBehaviour
    {
        public View view; public bool on = true; readonly RenderTexture[] rt = new RenderTexture[6];
        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            var m = Art.Post; if (!m) { Graphics.Blit(src, dst); return; } m.SetFloat("_White", view && view.white > 0 ? view.white * view.white : 0); if (!on) { m.SetFloat("_Amount", 0); m.SetTexture("_BloomTex", Texture2D.blackTexture); Graphics.Blit(src, dst, m, 3); return; } int w = src.width / 2, h = src.height / 2, n = 0; var last = src; for (int i = 0; i < 6 && w > 8 && h > 8; i++) { rt[i] = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.DefaultHDR); rt[i].filterMode = FilterMode.Bilinear; Graphics.Blit(last, rt[i], m, i == 0 ? 0 : 1); last = rt[i]; w /= 2; h /= 2; n++; }
            for (int i = n - 1; i > 0; i--) Graphics.Blit(rt[i], rt[i - 1], m, 2); m.SetTexture("_BloomTex", rt[0]); m.SetFloat("_Amount", .34f); Graphics.Blit(src, dst, m, 3); for (int i = 0; i < n; i++) RenderTexture.ReleaseTemporary(rt[i]);
        }
    }
}

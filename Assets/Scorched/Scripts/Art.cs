using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Scorched
{
    /// <summary>Models, textures made in code, materials, and the drawing of many copies at once.</summary>
    public static class Art
    {
        public class Part { public string k; public Vector3 pivot; public Mesh mesh; public Matrix4x4[] m; public Vector4[] ia; public int n; public MaterialPropertyBlock mpb; }
        public class Model { public string k; public Part[] parts; public float top; public Bounds box; }
        public static readonly Dictionary<string, Model> Models = new Dictionary<string, Model>(); public static Material Mat, Ground, Fx, Decal, Glow, Dome, Post; public static Texture2D Noise, FogT, FxAtlas, DecalAtlas; static readonly Vector4[] pal = new Vector4[30]; static readonly int IA = Shader.PropertyToID("_IA"), PAL = Shader.PropertyToID("_Pal"), MAPN = Shader.PropertyToID("_MapN");
        public static readonly Dictionary<string, Texture> Icons = new Dictionary<string, Texture>();
        /// <summary>Rules use x to the right and z towards the viewer; Unity's z points away from him.</summary>
        public static Vector3 W(float x, float y, float z) => new Vector3(x, y, -z);
        static Material M(string n) { var m = Resources.Load<Material>("Mats/" + n); if (m) return new Material(m); var s = Resources.Load<Shader>("Shaders/" + n); return new Material(s ? s : Shader.Find("Standard")); }
        public static Texture2D Tex(string n) => Resources.Load<Texture2D>("Tex/" + n);

        public static void Load()
        {
            if (Mat) return; Mat = M("Model"); Mat.enableInstancing = true; Ground = M("Ground"); Fx = M("Part"); Decal = M("Decal"); Glow = M("Glow"); Dome = M("Glow"); Dome.SetFloat("_Dome", 1); Post = M("Post"); var n1 = Fbm(256, 4, 5, 5); var n2 = Fbm(256, 8, 5, 9); var n3 = Fbm(256, 16, 4, 13); Noise = Make(256, i => new Color(n1[i], n2[i], n3[i], 1), true); Mat.SetTexture("_Nz", Noise); Ground.SetTexture("_Nz", Noise); Mat.SetTexture("_RockC", Tex("rock_c")); Mat.SetTexture("_RockN", Tex("rock_n"));
            FxAtlas = MakeFx(); Fx.mainTexture = FxAtlas; DecalAtlas = MakeDecals(); Decal.mainTexture = DecalAtlas; Read(Resources.Load<TextAsset>("Models/models").bytes); for (int i = 0; i < 3; i++) Rock("rock" + i, i * 17 + 3, true); Rock("peb", 5, false);
        }

        // ---- noise and small textures
        static float[] VNoise(int sz, int per, int seed)
        {
            long s = seed; float R() { s = s * 16807 % 2147483647; return s / 2147483647f; } var g = new float[per * per]; for (int i = 0; i < g.Length; i++) g[i] = R(); var o = new float[sz * sz];
            for (int y = 0; y < sz; y++) for (int x = 0; x < sz; x++) { float u = (float)x / sz * per, v = (float)y / sz * per; int i = (int)u, j = (int)v; float a = u - i, b = v - j, p = a * a * (3 - 2 * a), q = b * b * (3 - 2 * b); int I = (i + 1) % per, J = (j + 1) % per; o[y * sz + x] = (g[j * per + i] * (1 - p) + g[j * per + I] * p) * (1 - q) + (g[J * per + i] * (1 - p) + g[J * per + I] * p) * q; } return o;
        }
        public static float[] Fbm(int sz, int b, int oct, int seed) { var o = new float[sz * sz]; float a = .5f, t = 0; for (int k = 0; k < oct; k++) { var n = VNoise(sz, b << k, seed + k * 77); for (int i = 0; i < o.Length; i++) o[i] += n[i] * a; t += a; a *= .55f; } for (int i = 0; i < o.Length; i++) o[i] /= t; return o; }
        static Texture2D Make(int sz, Func<int, Color> f, bool linear, int w = 0) { if (w == 0) w = sz; var t = new Texture2D(w, sz, TextureFormat.RGBA32, true, linear) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4 }; var c = new Color[w * sz]; for (int i = 0; i < c.Length; i++) c[i] = f(i); t.SetPixels(c); t.Apply(true, false); return t; }
        // smoke, flame, glow, ring, side by side
        static Texture2D MakeFx()
        {
            const int s = 256; var n = Fbm(s, 4, 5, 11); var n2 = Fbm(s, 8, 4, 31); var t = Make(s, q => { int X = q % (s * 4), j = q / (s * 4), k = X / s, i = X % s; float u = ((float)i / s - .5f) * 2, v = ((float)j / s - .5f) * 2, r = Mathf.Sqrt(u * u + v * v), a, l = 1, f = n[j * s + i], w = n2[j * s + i]; if (k == 0) { a = Mathf.Clamp01((1 - r - (f - .35f) * .95f) * 2.3f); l = .55f + .75f * w + .28f * v; } else if (k == 1) { a = Mathf.Clamp01((1 - r * 1.05f - (1 - f) * .72f + .18f) * 2.6f); l = .5f + f; } else if (k == 2) a = Mathf.Pow(Mathf.Max(0, 1 - r), 2.4f); else { a = Mathf.Max(0, 1 - Mathf.Abs(r - .84f) / .13f); a *= a * (.6f + .6f * f); } l = Mathf.Clamp01(l * .78f); return new Color(l, l, l, a); }, true, s * 4); t.wrapMode = TextureWrapMode.Clamp; return t;
        }
        // scorch, tracks, soft disc, ring
        static Texture2D MakeDecals()
        {
            const int s = 256; var n = Fbm(s, 4, 5, 91); var t = Make(s, q => { int X = q % (s * 4), j = q / (s * 4), k = X / s, i = X % s; float u = ((float)i / s - .5f) * 2, v = ((float)j / s - .5f) * 2, r = Mathf.Sqrt(u * u + v * v), f = n[j * s + i], an = Mathf.Atan2(v, u), a; if (k == 0) a = Mathf.Clamp01((1.05f - r - (f - .3f) * .9f - .12f * Mathf.Sin(an * 9 + f * 6)) * 1.8f); else if (k == 1) a = (Mathf.Abs(Mathf.Abs(u) - .72f) < .2f ? 1 : 0) * (.4f + .6f * ((j >> 4) & 1)) * Mathf.Min(1, f * 1.7f); else if (k == 2) a = Mathf.Clamp01((1 - r - (f - .4f) * .8f) * 4) * (.7f + .3f * f); else a = Mathf.Max(0, 1 - Mathf.Abs(r - .88f) / .07f); return new Color(1, 1, 1, Mathf.Min(1, a)); }, true, s * 4); t.wrapMode = TextureWrapMode.Clamp; return t;
        }

        // ---- models
        static void Read(byte[] b)
        {
            using (var r = new BinaryReader(new MemoryStream(b)))
            {
                string S() { int l = r.ReadByte(); return Encoding.ASCII.GetString(r.ReadBytes(l)); } int n = r.ReadInt32();
                for (int q = 0; q < n; q++)
                {
                    string k = S(); float sc = r.ReadSingle(); int pc = r.ReadByte(); var parts = new Part[pc];
                    for (int p = 0; p < pc; p++)
                    {
                        string pk = S(); float px = r.ReadSingle(), py = r.ReadSingle(), pz = r.ReadSingle(); int nv = r.ReadInt32(), nf = r.ReadInt32(); var v = new Vector3[nv]; var nr = new Vector3[nv]; var c = new Color32[nv]; var x = new List<Vector4>(nv); var f = new int[nf];
                        for (int i = 0; i < nv; i++) { float a = r.ReadInt16(), d = r.ReadInt16(), e = r.ReadInt16(); v[i] = new Vector3(a * sc, d * sc, -e * sc); } for (int i = 0; i < nv; i++) { float a = r.ReadSByte(), d = r.ReadSByte(), e = r.ReadSByte(); nr[i] = new Vector3(a, d, -e).normalized; } for (int i = 0; i < nv; i++) c[i] = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte()); for (int i = 0; i < nv; i++) x.Add(new Vector4(r.ReadByte() / 255f, r.ReadByte() / 255f, r.ReadByte() / 255f, r.ReadByte() / 255f));
                        for (int i = 0; i < nf; i++) f[i] = r.ReadUInt16(); for (int i = 0; i < nf; i += 3) { int h = f[i + 1]; f[i + 1] = f[i + 2]; f[i + 2] = h; } var m = new Mesh { name = k + "_" + pk, indexFormat = nv > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; m.vertices = v; m.normals = nr; m.colors32 = c; m.SetUVs(0, x); m.triangles = f; m.RecalculateBounds(); parts[p] = new Part { k = pk, pivot = new Vector3(px, py, -pz), mesh = m };
                    }
                    Add(k, parts);
                }
            }
        }
        static void Add(string k, Part[] parts)
        {
            var d = Data.Unit(k); var bd = Data.Bld(k); int cap = d != null ? d.One ? 16 : 400 : bd != null ? 90 : k == "missile" ? 300 : k == "peb" ? 700 : k == "palm" || k == "fir" || k == "oak" ? 320 : k == "mine" ? 200 : 90; var o = new Model { k = k, parts = parts }; bool first = true; foreach (var p in parts) { p.m = new Matrix4x4[cap]; p.ia = new Vector4[cap]; p.mpb = new MaterialPropertyBlock(); var b = p.mesh.bounds; b.center += p.pivot; if (first) o.box = b; else o.box.Encapsulate(b); first = false; } o.top = o.box.max.y; Models[k] = o;
        }
        static float H(float x, float y, float z, float s) { float v = Mathf.Sin(x * 12.9f + y * 78.2f + z * 37.7f + s) * 43758.5f; return v - Mathf.Floor(v); }
        static float N3(float x, float y, float z, float s) { float a = Mathf.Floor(x), b = Mathf.Floor(y), c = Mathf.Floor(z), u = x - a, v = y - b, w = z - c; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); w = w * w * (3 - 2 * w); float r = 0; for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) for (int k = 0; k < 2; k++) r += H(a + i, b + j, c + k, s) * (i > 0 ? u : 1 - u) * (j > 0 ? v : 1 - v) * (k > 0 ? w : 1 - w); return r; }
        /// <summary>A rocky hill: a sphere pushed in and out by noise, flattened on top, in steps like layers of stone.</summary>
        static void Rock(string key, int seed, bool strata)
        {
            int U = strata ? 72 : 10, V = strata ? 30 : 6; var v = new List<Vector3>(); var c = new List<Color32>(); var x = new List<Vector4>(); var f = new List<int>();
            for (int j = 0; j <= V; j++) for (int i = 0; i <= U; i++)
                {
                    float a = i % U * Mathf.PI * 2 / U, e = Mathf.PI / 2 * (1 - (float)j / V * 1.08f), X = Mathf.Cos(a) * Mathf.Cos(e), Y = Mathf.Sin(e), Z = Mathf.Sin(a) * Mathf.Cos(e), q = N3(X * 1.6f + 5, Y * 1.6f, Z * 1.6f, seed) * .6f + N3(X * 3.7f, Y * 3.7f + 9, Z * 3.7f, seed) * .3f + N3(X * 8, Y * 8, Z * 8 + 3, seed) * .14f, r = .72f + q * .55f; float x1 = X * r, y1 = Mathf.Max(-.1f, Y) * r, z1 = Z * r;
                    if (strata) { float top = .62f + .25f * N3(x1 * 2 + 3, 7, z1 * 2, seed), h = Mathf.Min(top, y1 * 1.5f + .02f); h = h * .75f + Mathf.Floor(h * 6) / 6 * .25f; float k = (1 + .05f * Mathf.Sin(h * 26 + q * 5)) * (1 + .12f * (1 - h)); x1 *= k; z1 *= k; y1 = h + N3(x1 * 5, 3, z1 * 5, seed) * .05f; } v.Add(new Vector3(x1, y1, z1)); c.Add(new Color32(150, 120, 90, (byte)Mathf.Clamp(120 + Mathf.Max(0, y1) * 200, 0, 255))); x.Add(new Vector4(.92f, 0, 0, 1));
                }
            for (int j = 0; j < V; j++) for (int i = 0; i < U; i++) { int a = j * (U + 1) + i, b = a + U + 1; f.Add(a); f.Add(a + 1); f.Add(b); f.Add(a + 1); f.Add(b + 1); f.Add(b); }
            var m = new Mesh { name = key }; m.SetVertices(v); m.SetColors(c); m.SetUVs(0, x); m.SetTriangles(f, 0); m.RecalculateNormals(); var nr = m.normals; for (int j = 0; j <= V; j++) { int a = j * (U + 1), b = a + U; var s = (nr[a] + nr[b]).normalized; nr[a] = nr[b] = s; } for (int i = 0; i <= U; i++) nr[i] = Vector3.up; if (nr[(U + 1) * 2].y < 0) { var tr = m.triangles; for (int i = 0; i < tr.Length; i += 3) { int h = tr[i]; tr[i] = tr[i + 1]; tr[i + 1] = h; } m.triangles = tr; for (int i = 0; i < nr.Length; i++) nr[i] = i <= U ? Vector3.up : -nr[i]; } m.normals = nr; m.RecalculateBounds(); Add(key, new[] { new Part { k = "b", mesh = m } });
        }

        // ---- colours of the armies
        public static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
        /// <summary>Slot 0 to 8 are players, 9 is the one used for icons.</summary>
        public static void Pal(int slot, string a, string b, Color team) { pal[slot * 3] = Hex(a).linear; pal[slot * 3 + 1] = Hex(b).linear; pal[slot * 3 + 2] = team.linear; Shader.SetGlobalVectorArray(PAL, pal); }
        public static void World(float n, bool fog, float snow, float t) { Shader.SetGlobalVector(MAPN, new Vector4(n, fog ? 1 : 0, snow, t)); Shader.SetGlobalFloat("_GameT", t); }

        // ---- drawing
        public struct Look { public float th, th2, th3, leg, rx, rz, s, sy, hit, burn, clip, fire; public int pl; public static Look New(int pl) => new Look { s = 1, sy = 1, clip = 99, pl = pl }; }
        static readonly Quaternion id = Quaternion.identity;
        public static void Draw(string k, float x, float y, float z, float h, Look o)
        {
            if (!Models.TryGetValue(k, out var R)) return; var M4 = Matrix4x4.TRS(W(x, y, z), Quaternion.Euler(-o.rx * Mathf.Rad2Deg, -h * Mathf.Rad2Deg, o.rz * Mathf.Rad2Deg), new Vector3(o.s, o.s * o.sy, o.s)); var ia = new Vector4(o.hit, o.burn, o.clip, (o.pl < 0 ? 0 : o.pl + 1) * 2 + Mathf.Min(.98f, o.fire));
            foreach (var p in R.parts)
            {
                if (p.n >= p.m.Length) continue; int i = p.n++; if (p.k == "b") p.m[i] = M4; else { float rx = 0, ry = 0, rz = 0; switch (p.k[0]) { case 'l': rx = o.leg; break; case 'r': rx = -o.leg; break; case 't': ry = o.th; break; case 'u': ry = o.th2; break; case 'v': ry = o.th3; break; case 's': ry = View.T * 26; break; case 'p': rz = View.T * 24; break; } p.m[i] = M4 * Matrix4x4.TRS(p.pivot, Quaternion.Euler(-rx * Mathf.Rad2Deg, -ry * Mathf.Rad2Deg, rz * Mathf.Rad2Deg), Vector3.one); }
                p.ia[i] = ia;
            }
        }
        public static void Begin() { foreach (var m in Models.Values) foreach (var p in m.parts) p.n = 0; }
        public static bool Mute; // self-test: many steps in one frame, only the last one is drawn
        public static int Flush(bool shadows) { int c = 0; if (Mute) return 0; foreach (var m in Models.Values) foreach (var p in m.parts) if (p.n > 0) { p.mpb.SetVectorArray(IA, p.ia); Graphics.DrawMeshInstanced(p.mesh, 0, Mat, p.m, p.n, p.mpb, shadows && m.k != "peb" ? ShadowCastingMode.On : ShadowCastingMode.Off, true, 0); c++; } return c; }

        /// <summary>A small picture of a model in the colours of palette slot 9.</summary>
        public static Texture Icon(string k, int sz, float yaw)
        {
            if (!Models.TryGetValue(k, out var R)) return Texture2D.blackTexture; var go = new GameObject("icon"); var cam = go.AddComponent<Camera>(); cam.enabled = false; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.045f, .036f, .024f, 1); cam.cullingMask = 1 << 30; cam.fieldOfView = 26; cam.nearClipPlane = .1f; cam.farClipPlane = 300; cam.allowHDR = false; cam.renderingPath = RenderingPath.Forward;
            var lg = new GameObject("l"); var l = lg.AddComponent<Light>(); l.type = LightType.Directional; l.color = new Color(1, .92f, .8f); l.intensity = 1.5f; l.cullingMask = 1 << 30; l.shadows = LightShadows.None; lg.transform.rotation = Quaternion.LookRotation(new Vector3(.45f, -.8f, .6f)); var lg2 = new GameObject("l2"); var l2 = lg2.AddComponent<Light>(); l2.type = LightType.Directional; l2.color = new Color(.6f, .76f, 1); l2.intensity = .55f; l2.cullingMask = 1 << 30; lg2.transform.rotation = Quaternion.LookRotation(new Vector3(-.7f, -.3f, .3f));
            var rot = Quaternion.Euler(0, -yaw * Mathf.Rad2Deg, 0); var B = R.box; var c = rot * B.center; float d = B.size.magnitude * 1.62f; cam.transform.position = c + new Vector3(0, d * .5f, -d * .9f); cam.transform.LookAt(c); var rt = new RenderTexture(sz, sz, 16, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; cam.targetTexture = rt; var mb = new MaterialPropertyBlock(); mb.SetVector(IA, new Vector4(0, 0, 99, 20)); foreach (var p in R.parts) Graphics.DrawMesh(p.mesh, Matrix4x4.TRS(rot * p.pivot, rot, Vector3.one), Mat, 30, cam, 0, mb, false, false);
            cam.Render(); cam.targetTexture = null; UnityEngine.Object.DestroyImmediate(go); UnityEngine.Object.DestroyImmediate(lg); UnityEngine.Object.DestroyImmediate(lg2); return rt;
        }
    }
}

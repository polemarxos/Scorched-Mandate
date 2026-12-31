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
        public class Part { public string k; public Vector3 pivot; public Mesh mesh; public Matrix4x4[] m; public Vector4[] ia; public int n; public MaterialPropertyBlock mpb;  public int fr;}
        public class Model { public string k; public Part[] parts; public float top; public Bounds box; }
        public static readonly Dictionary<string, Model> Models = new Dictionary<string, Model>(); public static Material Mat, Ground, Fx, Decal, Glow, Dome, Post, Flag, Glass, Lamp, Stamp, Motion; public static Mesh FlagMesh; public static readonly Dictionary<string, Texture2D> Flags = new Dictionary<string, Texture2D>(); public static Texture2D Noise, FogT, FxAtlas, DecalAtlas; static readonly Vector4[] pal = new Vector4[51]; static readonly int IA = Shader.PropertyToID("_IA"), PAL = Shader.PropertyToID("_Pal"), MAPN = Shader.PropertyToID("_MapN");
        public static readonly Dictionary<string, Texture> Icons = new Dictionary<string, Texture>();
        /// <summary>Rules use x to the right and z towards the viewer; Unity's z points away from him.</summary>
        public static Vector3 W(float x, float y, float z) => new Vector3(x, y, -z);
        static Material M(string n) { var m = Resources.Load<Material>("Mats/" + n); if (m) return new Material(m); var s = Resources.Load<Shader>("Shaders/" + n); return new Material(s ? s : Shader.Find("Standard")); }
        public static Texture2D Tex(string n) => Resources.Load<Texture2D>("Tex/" + n);

        public static void Load()
        {
            if (Mat) return; Mat = M("Model"); Mat.enableInstancing = true; Ground = M("Ground"); Fx = M("Part"); Decal = M("Decal"); Glow = M("Glow"); Dome = M("Glow"); Dome.SetFloat("_Dome", 1); Post = M("Post"); Glass = M("Glass"); Lamp = M("Lamp"); Stamp = M("Stamp"); Motion = M("Motion"); var n1 = Fbm(256, 4, 5, 5); var n2 = Fbm(256, 8, 5, 9); var n3 = Fbm(256, 16, 4, 13); Noise = Make(256, i => new Color(n1[i], n2[i], n3[i], 1), true); Mat.SetTexture("_Nz", Noise); Ground.SetTexture("_Nz", Noise); Mat.SetTexture("_MatC", Layers("c", false)); Mat.SetTexture("_MatN", Layers("n", true)); Shader.SetGlobalTexture("_CloudT", Noise); Flag = M("Flag"); FlagMesh = Cloth(); foreach (var q in Data.Nats) { var t = Resources.Load<Texture2D>("Flags/" + q.id); Flags[q.id] = t; Icons["flag_" + q.id] = t; }
            FxAtlas = Tex("fx"); Fx.mainTexture = FxAtlas; DecalAtlas = MakeDecals(); Decal.mainTexture = DecalAtlas; Read(Resources.Load<TextAsset>("Models/models").bytes); 
        }

        // ---- noise and small textures
        static float[] VNoise(int sz, int per, int seed)
        {
            long s = seed; float R() { s = s * 16807 % 2147483647; return s / 2147483647f; } var g = new float[per * per]; for (int i = 0; i < g.Length; i++) g[i] = R(); var o = new float[sz * sz];
            for (int y = 0; y < sz; y++) for (int x = 0; x < sz; x++) { float u = (float)x / sz * per, v = (float)y / sz * per; int i = (int)u, j = (int)v; float a = u - i, b = v - j, p = a * a * (3 - 2 * a), q = b * b * (3 - 2 * b); int I = (i + 1) % per, J = (j + 1) % per; o[y * sz + x] = (g[j * per + i] * (1 - p) + g[j * per + I] * p) * (1 - q) + (g[J * per + i] * (1 - p) + g[J * per + I] * p) * q; } return o;
        }
        public static float[] Fbm(int sz, int b, int oct, int seed) { var o = new float[sz * sz]; float a = .5f, t = 0; for (int k = 0; k < oct; k++) { var n = VNoise(sz, b << k, seed + k * 77); for (int i = 0; i < o.Length; i++) o[i] += n[i] * a; t += a; a *= .55f; } for (int i = 0; i < o.Length; i++) o[i] /= t; return o; }
        static Texture2D Make(int sz, Func<int, Color> f, bool linear, int w = 0) { if (w == 0) w = sz; var t = new Texture2D(w, sz, TextureFormat.RGBA32, true, linear) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4 }; var c = new Color[w * sz]; for (int i = 0; i < c.Length; i++) c[i] = f(i); t.SetPixels(c); t.Apply(true, false); return t; }
        /// <summary>The photographed surfaces, one above the other, so that one material can use them all.</summary>
        static Texture2DArray Layers(string kind, bool linear)
        {
            Texture2DArray o = null; for (int i = 0; i < 9; i++) { var t = Tex("mat" + i + "_" + kind); if (!t) { Debug.LogError("missing surface " + i + kind); return null; } if (o == null) o = new Texture2DArray(t.width, t.height, 9, t.graphicsFormat, UnityEngine.Experimental.Rendering.TextureCreationFlags.MipChain) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 1 }; for (int m = 0; m < t.mipmapCount && m < o.mipmapCount; m++) Graphics.CopyTexture(t, 0, m, o, i, m); } return o;
        }
        /// <summary>A flat grid from (0,0) to (1,1) for the flags.</summary>
        static Mesh Cloth() { const int U = 28, V = 14; var v = new List<Vector3>(); var u = new List<Vector2>(); var n = new List<Vector3>(); var f = new List<int>(); for (int j = 0; j <= V; j++) for (int i = 0; i <= U; i++) { v.Add(new Vector3((float)i / U, (float)j / V, 0)); u.Add(new Vector2((float)i / U, (float)j / V)); n.Add(Vector3.back); if (i < U && j < V) { int a = j * (U + 1) + i; f.Add(a); f.Add(a + U + 1); f.Add(a + 1); f.Add(a + 1); f.Add(a + U + 1); f.Add(a + U + 2); } } var m = new Mesh { name = "flag" }; m.SetVertices(v); m.SetUVs(0, u); m.SetNormals(n); m.SetTriangles(f, 0); m.bounds = new Bounds(new Vector3(.5f, .5f, 0), new Vector3(1.4f, 1.6f, 1.6f)); return m; }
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
                    string k = S(); float sc = r.ReadSingle(); int pc = r.ReadByte(); var parts = new Part[pc]; List<Vector2> y = null; Color32[] c = null; List<Vector4> x = null; int[] f = null;
                    for (int p = 0; p < pc; p++)
                    {
                        string pk = S(); float px = r.ReadSingle(), py = r.ReadSingle(), pz = r.ReadSingle(); int nv = r.ReadInt32(), nf = r.ReadInt32(), wide = r.ReadByte(); var v = new Vector3[nv]; var nr = new Vector3[nv];
                        for (int i = 0; i < nv; i++) { float a = r.ReadInt16(), d = r.ReadInt16(), e = r.ReadInt16(); v[i] = new Vector3(a * sc, d * sc, -e * sc); } for (int i = 0; i < nv; i++) { float a = r.ReadSByte(), d = r.ReadSByte(), e = r.ReadSByte(); nr[i] = new Vector3(a, d, -e).normalized; }
                        if (wide > 0) // the frames of a running soldier share everything but places and normals
                        {
                            y = new List<Vector2>(nv); c = new Color32[nv]; x = new List<Vector4>(nv); f = new int[nf]; for (int i = 0; i < nv; i++) c[i] = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte()); for (int i = 0; i < nv; i++) x.Add(new Vector4(r.ReadByte() / 255f, r.ReadByte() / 255f, r.ReadByte() / 255f, r.ReadByte() / 255f));
                            for (int i = 0; i < nv; i++) { y.Add(new Vector2(r.ReadByte() / 255f, r.ReadByte() / 255f)); r.ReadUInt16(); }
                            for (int i = 0; i < nf; i++) f[i] = wide == 4 ? r.ReadInt32() : r.ReadUInt16(); for (int i = 0; i < nf; i += 3) { int h = f[i + 1]; f[i + 1] = f[i + 2]; f[i + 2] = h; }
                        }
                        var m = new Mesh { name = k + "_" + pk, indexFormat = nv > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; m.vertices = v; m.normals = nr; m.colors32 = c; m.SetUVs(0, x); m.SetUVs(1, y); m.triangles = f; m.RecalculateBounds(); parts[p] = new Part { k = pk, fr = pk[0] == 'f' ? Convert.ToInt32(pk.Substring(1), 16) : 0, pivot = new Vector3(px, py, -pz), mesh = m };
                    }
                    Add(k, parts);
                }
            }
        }
        static void Add(string k, Part[] parts)
        {
            var d = Data.Unit(k); var bd = Data.Bld(k); int cap = d != null ? d.One ? 16 : 400 : bd != null ? 90 : k == "missile" ? 300 : k == "worker" ? 260 : k == "chute" ? 120 : k == "peb" ? 700 : k.StartsWith("grass") ? 1000 : k.StartsWith("bush") ? 400 : k == "palm" || k == "quiver" || k.StartsWith("fir") || k.StartsWith("oak") ? 320 : k == "mine" ? 200 : 90; var o = new Model { k = k, parts = parts }; bool first = true; foreach (var p in parts) { p.m = new Matrix4x4[cap]; p.ia = new Vector4[cap]; p.mpb = new MaterialPropertyBlock(); var b = p.mesh.bounds; b.center += p.pivot; if (p.k[0] == 'f' && p.k != "f8") continue; if (first) o.box = b; else o.box.Encapsulate(b); first = false; } o.top = o.box.max.y; Models[k] = o;
        }
        // ---- colours of the armies
        public static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
        /// <summary>Slot 0 to 15 are players, 16 is the one used for icons.</summary>
        /// <summary>The kind of camouflage: 0 plain, 1 soft patches, 2 small squares, 3 stripes.</summary>
        static float Camo(string nat) => nat == "cn" || nat == "us" ? 2 : nat == "ru" ? 3 : nat == "il" ? 0 : 1;
        public static readonly string[] Tank = new string[32]; // every country has its own battle tank
        /// <summary>The model that a country really uses for this kind of vehicle, and how much larger it is drawn.</summary>
        public static float Own(ref string k, string nat)
        {
            // the long-range batteries of two doctrines stand on trucks
            if (nat.Length > 2) { if (k == "aegis" && (nat == "ru3" || nat == "ir2")) return 1.12f; nat = nat.Substring(0, 2); }
            switch (k)
            {
                case "mauler": k = nat == "gr" || nat == "tr" ? "mauler_2a4" : "mauler_" + nat; return 1;
                case "goliath": if (nat == "il") { k = "goliath_il"; return 1; } k = nat == "ir" ? "mauler_ru" : "mauler_" + nat; return 1.16f;
                case "apc": if (nat == "tr" || nat == "gr" || nat == "ir") k = "apc_tr"; else if (nat == "ru") k = "apc_ru"; return 1;
                case "rockettruck": if (nat == "us") k = "rockettruck_us"; else if (nat == "gr" || nat == "il") k = "rockettruck_gr"; else if (nat == "tr" || nat == "ir") k = "rockettruck_tr"; return 1;
                case "aegis": if (nat == "gr") k = "aegis_ru"; else if (nat != "tr") k = "aegis_" + nat; return 1;
                case "flaktrack": if (nat == "us") { k = "apc"; return .95f; } if (nat == "ir" || nat == "il" || nat == "gr") k = "flaktrack_" + nat; return 1;
                case "jet": if (nat == "il") k = "jet_us"; else if (nat != "ir") k = "jet_" + nat; return 1;
                case "hornet": if (nat == "ru") k = "hornet_ru"; else if (nat == "cn" || nat == "tr") k = "hornet_cn"; return 1;
                case "siege": if (nat == "us" || nat == "il" || nat == "ir") k = "siege_us"; else if (nat == "ru" || nat == "cn") k = "siege_ru"; return 1;
                case "itruck": if (nat == "us") k = "itruck_us"; return 1;
                case "atruck": if (nat == "us") k = "atruck_us"; return 1;
                case "guntruck": if (nat == "tr" || nat == "ir") k = "guntruck_" + nat; return 1;
                case "recon": if (nat != "ru" && nat != "gr" && nat != "tr") { k = "falcon"; return .8f; } return 1;
                case "destroyer": if (nat != "tr") k = "destroyer_" + nat; return 1;
                case "frigate": if (nat != "tr") k = "frigate_" + nat; return 1;
                case "boat": if (nat != "tr" && nat != "us") k = "boat_" + nat; return 1;
                case "lander": if (nat == "gr" || nat == "cn") k = "lander_gr"; else if (nat == "us" || nat == "ru" || nat == "il") k = "lander_" + nat; return 1;
                case "radar": if (nat != "us" && nat != "tr") k = "radar_" + nat; return 1;
                case "dozer": if (nat == "ru" || nat == "tr" || nat == "il") k = "dozer_" + nat; return 1;
                case "cdrone": if (nat == "gr" || nat == "tr") k = "cdrone_jam"; else if (nat == "cn" || nat == "il") k = "cdrone_las"; return 1;
                case "wildt": if (nat == "ir") k = "longbow"; return 1;
                case "wildj": if (nat == "gr" || nat == "tr") k = "jet_tr"; else if (nat == "ru") k = "jet_ru"; else if (nat == "cn") { k = "jet_ru"; return .97f; } return 1;
                case "skylift": if (nat == "ru" || nat == "cn" || nat == "il") k = "skylift_" + nat; return 1;
            }
            return 1;
        }
        public static void Pal(int slot, Nat n, Color team) { if (slot < 32) Tank[slot] = n.doc > 0 ? n.id + n.doc : n.id; string a = n.pal[0], b = n.pal[1]; pal[slot * 3] = Hex(a).linear; pal[slot * 3].w = Camo(n.id); pal[slot * 3 + 1] = Hex(b).linear; pal[slot * 3 + 2] = team.linear; Shader.SetGlobalVectorArray(PAL, pal); }
        public static void World(float n, bool fog, float snow, float t) { Shader.SetGlobalVector(MAPN, new Vector4(n, fog ? 1 : 0, snow, t)); Shader.SetGlobalFloat("_GameT", t); }

        // ---- drawing
        public struct Look { public float dmg, y0, th, th2, th3, leg, rx, rz, s, sy, hit, burn, clip, fire, lamp; public int pl, frame; public static Look New(int pl) => new Look { frame = 9, s = 1, sy = 1, clip = 99, pl = pl }; }
        static readonly Quaternion id = Quaternion.identity;
        public static void Draw(string k, float x, float y, float z, float h, Look o)
        {
            if (o.pl >= 0 && o.pl < 32 && Tank[o.pl] != null) o.s *= Own(ref k, Tank[o.pl]); if (!Models.TryGetValue(k, out var R)) return; var M4 = Matrix4x4.TRS(W(x, y, z), Quaternion.Euler(-o.rx * Mathf.Rad2Deg, -h * Mathf.Rad2Deg, o.rz * Mathf.Rad2Deg), new Vector3(o.s, o.s * o.sy, o.s)); var ia = new Vector4(Mathf.Min(1, o.hit) + o.lamp * 4, o.burn, o.clip + (o.clip > 90 ? Mathf.Min(.99f, o.dmg) : 0), (o.pl < 0 ? 0 : o.pl + 1) * 2 + Mathf.Min(.98f, o.fire));
            foreach (var p in R.parts)
            {
                if (p.n >= p.m.Length || (p.k[0] == 'f' && p.fr != o.frame)) continue; int i = p.n++; if (p.k == "b" || p.k[0] == 'f') p.m[i] = M4; else { float rx = 0, ry = 0, rz = 0; switch (p.k[0]) { case 'l': rx = o.leg; break; case 'r': rx = -o.leg; break; case 't': ry = o.th; break; case 'u': ry = o.th2; break; case 'v': ry = o.th3; break; case 's': ry = View.T * 26; break; case 'p': rz = View.T * 24; break; } p.m[i] = M4 * Matrix4x4.TRS(p.pivot, Quaternion.Euler(-rx * Mathf.Rad2Deg, -ry * Mathf.Rad2Deg, rz * Mathf.Rad2Deg), Vector3.one); }
                p.ia[i] = ia;
            }
        }
        public static void Begin() { foreach (var m in Models.Values) foreach (var p in m.parts) p.n = 0; }
        public static bool Mute; // self-test: many steps in one frame, only the last one is drawn
        public static int Flush(bool shadows) { int c = 0; if (Mute) return 0; foreach (var m in Models.Values) foreach (var p in m.parts) if (p.n > 0) { p.mpb.SetVectorArray(IA, p.ia); Graphics.DrawMeshInstanced(p.mesh, 0, Mat, p.m, p.n, p.mpb, shadows && m.k != "peb" && !m.k.StartsWith("grass") ? ShadowCastingMode.On : ShadowCastingMode.Off, true, 0); c++; } return c; }

        /// <summary>A small picture of a model in the colours of palette slot 16.</summary>
        public static Texture Icon(string k, int sz, float yaw, bool clear = false)
        {
            if (!Models.TryGetValue(k, out var R)) return Texture2D.blackTexture; var go = new GameObject("icon"); var cam = go.AddComponent<Camera>(); cam.enabled = false; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.045f, .036f, .024f, clear ? 0 : 1); cam.cullingMask = 1 << 30; cam.fieldOfView = 26; cam.nearClipPlane = .1f; cam.farClipPlane = 300; cam.allowHDR = false; cam.renderingPath = RenderingPath.Forward;
            var lg = new GameObject("l"); var l = lg.AddComponent<Light>(); l.type = LightType.Directional; l.color = new Color(1, .92f, .8f); l.intensity = 1.5f; l.cullingMask = 1 << 30; l.shadows = LightShadows.None; lg.transform.rotation = Quaternion.LookRotation(new Vector3(.45f, -.8f, .6f)); var lg2 = new GameObject("l2"); var l2 = lg2.AddComponent<Light>(); l2.type = LightType.Directional; l2.color = new Color(.6f, .76f, 1); l2.intensity = .55f; l2.cullingMask = 1 << 30; lg2.transform.rotation = Quaternion.LookRotation(new Vector3(-.7f, -.3f, .3f));
            var rot = Quaternion.Euler(0, -yaw * Mathf.Rad2Deg, 0); var B = R.box; var c = rot * B.center; float d = B.size.magnitude * 1.62f; if (B.size.y > B.size.x * 1.25f && B.size.y < 3) { c.y += B.size.y * .13f; d *= 1.12f; } cam.transform.position = c + new Vector3(0, d * .5f, -d * .9f); cam.transform.LookAt(c); var rt = new RenderTexture(sz, sz, 16, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; cam.targetTexture = rt; var mb = new MaterialPropertyBlock(); mb.SetVector(IA, new Vector4(0, 0, 99, 34)); foreach (var p in R.parts) if (p.k[0] != 'f' || p.k == "f8") Graphics.DrawMesh(p.mesh, Matrix4x4.TRS(rot * p.pivot, rot, Vector3.one), Mat, 30, cam, 0, mb, false, false);
            View.Hills(false); cam.Render(); View.Hills(true); cam.targetTexture = null; UnityEngine.Object.DestroyImmediate(go); UnityEngine.Object.DestroyImmediate(lg); UnityEngine.Object.DestroyImmediate(lg2); return rt;
        }
    }
}

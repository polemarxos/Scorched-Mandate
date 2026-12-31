using System;
using UnityEngine;
using UnityEngine.Rendering;
#if ENABLE_NVIDIA && UNITY_STANDALONE_WIN
using UnityEngine.NVIDIA;
#endif

namespace Scorched
{
    /// <summary>
    /// Draws the battle smaller than the screen and makes it large again: with DLSS on a GeForce RTX, otherwise with a plain filter. Both can be left off, then nothing here runs.
    /// It sits on a second camera that sees nothing and only finishes the picture of the first one.
    /// </summary>
    public class Upscale : MonoBehaviour
    {
        public View view; Camera cam, fin; public RenderTexture low, depth, mv, full; Material m; CommandBuffer keep; Mesh cube; MaterialPropertyBlock pb; Matrix4x4 vpNow, vpOld; int frame, lastF = -9; float jx, jy; bool fresh = true, wasD; public bool still; // still: no jitter, for the self-test
        /// <summary>0 off, 1 quality, 2 balanced, 3 performance, 4 full size (DLAA).</summary>
        public static int Dlss { get => PlayerPrefs.GetInt("dlss", 0); set => PlayerPrefs.SetInt("dlss", value); }
        /// <summary>Size of the inner picture without DLSS: 100, 77, 67 or 50 %.</summary>
        public static int Res { get => PlayerPrefs.GetInt("res", 0); set => PlayerPrefs.SetInt("res", value); }
        public static readonly float[] Sizes = { 1, .77f, .667f, .5f }; static readonly float[] DSize = { 1, .667f, .58f, .5f, 1 }; public static bool Force; /* the self-test draws the vectors without the card */
        public bool UseDlss => Dlss > 0 && (Has || Force); public float Size => UseDlss ? DSize[Dlss] : Sizes[Res]; public bool Active => UseDlss || Res > 0; public float K => cam && cam.targetTexture ? cam.targetTexture.width / (float)Screen.width : 1;

        // ---- what this computer can do
        static int has = -1; public static string Why = "";
        public static bool Has { get { if (has < 0) has = Look() ? 1 : 0; return has == 1; } }
#if ENABLE_NVIDIA && UNITY_STANDALONE_WIN
        static UnityEngine.NVIDIA.GraphicsDevice dev; DLSSContext ctx; int cw, ch, co, cq; CommandBuffer cb;
        static bool Look()
        {
            try
            {
                if (SystemInfo.graphicsDeviceVendor.IndexOf("nvidia", StringComparison.OrdinalIgnoreCase) < 0) { Why = "dlssN"; return false; } if (!NVUnityPlugin.IsLoaded() && !NVUnityPlugin.Load()) { Why = "dlssP"; Debug.Log("[DLSS] plugin not loaded"); return false; }
                dev = UnityEngine.NVIDIA.GraphicsDevice.device ?? UnityEngine.NVIDIA.GraphicsDevice.CreateGraphicsDevice(); bool ok = dev != null && dev.IsFeatureAvailable(GraphicsDeviceFeature.DLSS); Why = ok ? "" : "dlssR"; Debug.Log("[DLSS] " + SystemInfo.graphicsDeviceName + ": " + (ok ? "available" : "not available")); return ok;
            }
            catch (Exception e) { Why = "dlssP"; Debug.Log("[DLSS] " + e.Message); return false; }
        }
        bool Run()
        {
            if (dev == null) return false; if (cb == null) cb = new CommandBuffer { name = "DLSS" }; cb.Clear(); bool made = false; if (ctx == null || cw != low.width || ch != low.height || co != full.width * 10000 + full.height || cq != Dlss)
            {
                if (ctx != null) dev.DestroyFeature(cb, ctx); var s = new DLSSCommandInitializationData(); s.SetFlag(DLSSFeatureFlags.IsHDR, true); s.SetFlag(DLSSFeatureFlags.MVLowRes, true); s.SetFlag(DLSSFeatureFlags.DepthInverted, SystemInfo.usesReversedZBuffer); s.inputRTWidth = (uint)low.width; s.inputRTHeight = (uint)low.height; s.outputRTWidth = (uint)full.width; s.outputRTHeight = (uint)full.height; s.quality = Dlss == 3 ? DLSSQuality.MaximumPerformance : Dlss == 2 ? DLSSQuality.Balanced : DLSSQuality.MaximumQuality; ctx = dev.CreateFeature(cb, s); cw = low.width; ch = low.height; co = full.width * 10000 + full.height; cq = Dlss; made = true;
            }
            if (ctx == null) { has = 0; Why = "dlssR"; return false; }
            // the same signs as in Unity's own HDRP
            ref var e = ref ctx.executeData; e.sharpness = 0; e.mvScaleX = -low.width; e.mvScaleY = -low.height; e.subrectOffsetX = 0; e.subrectOffsetY = 0; e.subrectWidth = (uint)low.width; e.subrectHeight = (uint)low.height; e.jitterOffsetX = -jx; e.jitterOffsetY = -jy; e.preExposure = 1; e.invertYAxis = 1; e.invertXAxis = 0; e.reset = fresh || made ? 1 : 0;
            dev.ExecuteDLSS(cb, ctx, new DLSSTextureTable { colorInput = low, colorOutput = full, depth = depth, motionVectors = mv }); Graphics.ExecuteCommandBuffer(cb); return true;
        }
        void Drop() { if (ctx == null || dev == null) return; var c = new CommandBuffer(); dev.DestroyFeature(c, ctx); Graphics.ExecuteCommandBuffer(c); c.Release(); ctx = null; }
#else
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
#warning DLSS is not in this build: ENABLE_NVIDIA is not defined
#endif
        static bool Look() { Why = "dlssN"; return false; }
        bool Run() => false;
        void Drop() { }
#endif
        public static Upscale Make(View v)
        {
            var g = new GameObject("Final"); var c = g.AddComponent<Camera>(); c.cullingMask = 0; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; c.depth = v.cam.depth + 1; c.allowHDR = false; c.allowMSAA = false; c.enabled = false; c.renderingPath = RenderingPath.Forward; var u = g.AddComponent<Upscale>(); u.view = v; u.cam = v.cam; u.fin = c; u.m = Art.Motion; u.pb = new MaterialPropertyBlock(); Camera.onPreCull += u.Before; Camera.onPostRender += u.After; return u;
        }
        void OnDestroy() { Camera.onPreCull -= Before; Camera.onPostRender -= After; Drop(); }
        /// <summary>A jump of the camera or a new battle: what was before does not help.</summary>
        public void Fresh() => fresh = true;
        static RenderTexture Rt(int w, int h, RenderTextureFormat f, int d = 0, int aa = 1, bool uav = false) { var r = new RenderTexture(w, h, d, f, RenderTextureReadWrite.Linear) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, antiAliasing = aa, enableRandomWrite = uav }; r.Create(); return r; }
        static void Free(ref RenderTexture r) { if (r) { r.Release(); Destroy(r); } r = null; }
        /// <summary>Before every picture: the right sizes, or everything back to normal.</summary>
        public void Prepare()
        {
            bool on = Active && m; if (view.post.enabled == on) view.post.enabled = !on; if (!on) { if (cam.targetTexture) { cam.targetTexture = null; cam.ResetAspect(); if (keep != null) cam.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, keep); keep?.Release(); keep = null; Drop(); Free(ref low); Free(ref depth); Free(ref mv); Free(ref full); } fin.enabled = false; return; }
            int W = Screen.width, H = Screen.height, w = Mathf.Max(64, Mathf.RoundToInt(W * Size)), h = Mathf.Max(64, Mathf.RoundToInt(H * Size)), aa = UseDlss ? 1 : Mathf.Max(1, QualitySettings.antiAliasing); if (!low || low.width != w || low.height != h || full.width != W || full.height != H || low.antiAliasing != aa || wasD != UseDlss)
            {
                if (keep != null) cam.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, keep); keep?.Release(); Free(ref low); Free(ref depth); Free(ref mv); Free(ref full); wasD = UseDlss; low = Rt(w, h, RenderTextureFormat.ARGBHalf, 24, aa); depth = Rt(w, h, RenderTextureFormat.RFloat); depth.filterMode = FilterMode.Point; full = Rt(W, H, RenderTextureFormat.ARGBHalf, 0, 1, UseDlss && !Force); if (wasD) mv = Rt(w, h, RenderTextureFormat.RGHalf); keep = new CommandBuffer { name = "Keep depth" }; keep.Blit((Texture)null, depth, m, 0); keep.SetRenderTarget(BuiltinRenderTextureType.CameraTarget); cam.AddCommandBuffer(CameraEvent.AfterForwardAlpha, keep); fresh = true;
            }
            cam.targetTexture = low; cam.aspect = W / (float)H; fin.nearClipPlane = cam.nearClipPlane; fin.farClipPlane = cam.farClipPlane; fin.fieldOfView = cam.fieldOfView; /* the shaders of the last camera read depth with these */ fin.enabled = cam.enabled;
        }
        static float Halton(int i, int b) { float f = 1, r = 0; while (i > 0) { f /= b; r += f * (i % b); i /= b; } return r; }
        void Before(Camera c)
        {
            if (c != cam || !low || !wasD) return; frame++; int n = Mathf.Max(8, Mathf.CeilToInt(8 / (Size * Size))); jx = still ? 0 : Halton(frame % n + 1, 2) - .5f; jy = still ? 0 : Halton(frame % n + 1, 3) - .5f; cam.ResetProjectionMatrix(); var P = cam.projectionMatrix; vpNow = P * cam.worldToCameraMatrix; P[0, 2] += 2 * jx / low.width; P[1, 2] += 2 * jy / low.height; cam.projectionMatrix = P;
        }
        void After(Camera c) { if (c == cam && wasD) cam.ResetProjectionMatrix(); }
        static readonly int VPC = Shader.PropertyToID("_VPc"), VPP = Shader.PropertyToID("_VPp"), CUR = Shader.PropertyToID("_Cur"), OLD = Shader.PropertyToID("_Old"), BOX = Shader.PropertyToID("_Box");
        CommandBuffer mb; void Move()
        {
            if (Time.frameCount - lastF > 3) fresh = true; lastF = Time.frameCount; if (fresh) vpOld = vpNow; var t = cam.transform; float ta = Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad); m.SetVector("_Eye", t.position); m.SetVector("_Rt", t.right); m.SetVector("_Up", t.up); m.SetVector("_Fw", t.forward); m.SetVector("_Tan", new Vector4(ta * cam.aspect, ta, 2 * jx / low.width, 2 * jy / low.height)); m.SetMatrix(VPC, vpNow); m.SetMatrix(VPP, vpOld); m.SetTexture("_KeepD", depth);
            if (mb == null) mb = new CommandBuffer { name = "Motion" }; mb.Clear(); mb.Blit((Texture)null, mv, m, 1); mb.SetRenderTarget(mv); if (!cube) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); cube = g.GetComponent<MeshFilter>().sharedMesh; Destroy(g); }
            int n = 0; if (!fresh) foreach (var r in view.rec.Values) { if (!r.vis || r.e == null || !r.e.U || !r.mvd || n > 400) continue; n++; pb.Clear(); pb.SetMatrix(CUR, r.now.inverse); pb.SetMatrix(OLD, r.old); pb.SetMatrix(BOX, r.now); mb.DrawMesh(cube, r.now, m, 0, 2, pb); }
            Graphics.ExecuteCommandBuffer(mb); vpOld = vpNow;
        }
        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            if (!low) { Graphics.Blit(src, dst); return; } bool done = false; if (wasD) { Move(); done = Run(); } if (!done) Graphics.Blit(low, full, m, 3); fresh = false; Shader.SetGlobalTexture("_CameraDepthTexture", depth); view.post.Finish(full, dst, low.width / 2, low.height / 2);
        }
        /// <summary>For the self-test: the mean difference between this picture and the last one moved by the vectors, and without them.</summary>
        public Vector2 Check(RenderTexture old, string file) { int k = 0; m.SetTexture("_OldT", old); var a = Rt(low.width, low.height, RenderTextureFormat.ARGBHalf); float Mean(Texture v) { m.SetTexture("_MvT", v); Graphics.Blit(low, a, m, 4); RenderTexture.active = a; var t = new Texture2D(a.width, a.height, TextureFormat.RGBAHalf, false); t.ReadPixels(new Rect(0, 0, a.width, a.height), 0, 0); RenderTexture.active = null; float s = 0; var px = t.GetPixels(); for (int i = 0; i < px.Length; i++) { var c = px[i]; s += c.r + c.g + c.b; px[i] = new Color(c.r * 6, c.g * 6, c.b * 6, 1); } var o = new Texture2D(a.width, a.height); o.SetPixels(px); System.IO.File.WriteAllBytes(file + k++ + ".jpg", o.EncodeToJPG()); Destroy(o); Destroy(t); return s / px.Length / 3; } var r = new Vector2(Mean(mv), Mean(Texture2D.blackTexture)); Free(ref a); return r; }
    }
}

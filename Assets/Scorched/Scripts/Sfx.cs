using System;
using System.Collections.Generic;
using UnityEngine;

namespace Scorched
{
    /// <summary>Sounds. Recordings from Resources/Audio when they exist (name_1, name_2...), otherwise made in code when the game starts.</summary>
    public class Sfx : MonoBehaviour
    {
        public static Sfx I; const int SR = 44100; readonly Dictionary<string, List<AudioClip>> clips = new Dictionary<string, List<AudioClip>>(); readonly Dictionary<string, float> last = new Dictionary<string, float>(); AudioSource[] src; int next; AudioSource[] loops, beds; AudioSource musA, musB, voice, radio; System.Random rs = new System.Random(4); public static float Music { get => PlayerPrefs.GetFloat("music", .6f); set => PlayerPrefs.SetFloat("music", value); } public static float Voice { get => PlayerPrefs.GetFloat("voice", .9f); set => PlayerPrefs.SetFloat("voice", value); } public static float Volume { get => PlayerPrefs.GetFloat("vol", .8f); set { PlayerPrefs.SetFloat("vol", value); AudioListener.volume = value; } }
        static readonly Dictionary<string, float> Gap = new Dictionary<string, float> { { "mg", .05f }, { "mg2", .045f }, { "flak", .05f }, { "shell", .06f }, { "rocket", .07f }, { "boom", .05f }, { "hit", .05f }, { "big", .2f }, { "laser", .08f }, { "zap", .1f }, { "cash", .3f } };
        void Awake() { I = this; AudioListener.volume = Volume; src = new AudioSource[28]; for (int i = 0; i < src.Length; i++) { src[i] = gameObject.AddComponent<AudioSource>(); src[i].playOnAwake = false; src[i].spatialBlend = 0; } foreach (var c in Resources.LoadAll<AudioClip>("Audio")) { int u = c.name.LastIndexOf('_'); string k = u > 0 && int.TryParse(c.name.Substring(u + 1), out _) ? c.name.Substring(0, u) : c.name; if (!clips.TryGetValue(k, out var l)) clips[k] = l = new List<AudioClip>(); l.Add(c); } Synth(); loops = new AudioSource[LoopK.Length]; for (int i = 0; i < loops.Length; i++) loops[i] = Src(LoopK[i], true); beds = new AudioSource[BedK.Length]; for (int i = 0; i < beds.Length; i++) beds[i] = Src(BedK[i], true); musA = Src(null, false); musB = Src(null, false); voice = Src(null, false); radio = Src(null, false); musA.priority = musB.priority = voice.priority = 0; }
        AudioSource Src(string k, bool loop) { var a = gameObject.AddComponent<AudioSource>(); a.playOnAwake = false; a.loop = loop; a.volume = 0; a.spatialBlend = 0; if (k != null) { a.clip = One(k); if (a.clip) { a.time = 0; a.Play(); } } return a; }

        // ---- engines, fire and wind that never stop, louder when they are near
        static readonly string[] LoopK = { "l_tank", "l_truck", "l_heli", "l_drone", "l_jet", "l_fire", "l_site" }, BedK = { "w_desert", "w_green", "w_snow", "w_battle" }; readonly float[] want = new float[7]; float scanT, fight, near;
        void Scan()
        {
            Array.Clear(want, 0, 7); var G = Game.I; var V = View.I; if (!G || !V || G.S == null || G.mode == Mode.Pause) { fight = near = 0; return; } var S = G.S; float f = 0, n = 0; float zoom = Mathf.Lerp(1.15f, .6f, Mathf.InverseLerp(24, 80, V.dist));
            foreach (var u in S.units) { if (u.inside == null && u.d.w == null && u.d.carry <= 0 && !u.d.builder && !u.d.hover) { } bool hot = S.t - u.hitT < 2.5f; if (hot) f++; float v = V.Near(u.x, u.z); if (v <= .02f || !(G.me < 0 || S.Ally(u.pl, G.me) || S.Vis(G.me, u.x, u.z))) continue; v *= v * zoom; if (hot) n++; if (u.d.ar == Ar.Inf) continue; if (u.d.hover) want[u.k == "hive" || u.k == "falcon" ? 3 : 2] += v * .5f; else if (u.d.fly) { if (u.air != 0) want[4] += v * .7f; } else if (u.mv > .5f) want[u.d.crush || u.d.sup ? 0 : 1] += v * (u.d.sup ? .6f : .28f); }
            foreach (var b in S.blds) { float v = V.Near(b.x, b.z); if (v <= .05f) continue; v *= v * zoom; if (b.pl >= 0 && b.prog < 1) want[6] += v * .5f; else if (b.pl >= 0 && b.hp < b.mhp * .4f) want[5] += v * .8f; }
            fight = Mathf.Clamp01(f / 14); near = Mathf.Clamp01(n / 5);
        }
        void Update()
        {
            float dt = Time.unscaledDeltaTime; if (Time.unscaledTime > scanT) { scanT = Time.unscaledTime + .2f; Scan(); } for (int i = 0; i < loops.Length; i++) { float t = Mathf.Min(.75f, Mathf.Sqrt(want[i]) * .55f); loops[i].volume = Mathf.MoveTowards(loops[i].volume, t, dt * 1.2f); }
            int th = View.I && View.I.S != null ? (int)View.I.S.map.theme : 0; string bed = th == (int)Theme.Desert ? "w_desert" : th == (int)Theme.Green ? "w_green" : "w_snow"; for (int i = 0; i < beds.Length; i++) { float t = BedK[i] == bed ? .55f * (1 - near * .5f) : BedK[i] == "w_battle" ? fight * (1 - near) * .5f : 0; beds[i].volume = Mathf.MoveTowards(beds[i].volume, t, dt * .3f); }
            Musician(dt); if (queue.Count > 0 && !voice.isPlaying && Time.unscaledTime > sayT) { var k = queue[0]; queue.RemoveAt(0); var c = One("a_" + (Txt.Greek ? "el_" : "en_") + k); if (c) { voice.clip = c; voice.volume = Voice; voice.Play(); sayT = Time.unscaledTime + c.length + .35f; } }
        }

        // ---- music: calm while building, louder in battle
        string mood = ""; float moodT, heat; int track; float Duck => voice.isPlaying ? .55f : 1;
        void Musician(float dt)
        {
            var G = Game.I; if (!G) return; heat = Mathf.MoveTowards(heat, Mathf.Max(near, fight * .7f), dt * (near > heat ? .25f : .03f)); string m = G.mode == Mode.Menu ? "menu" : heat > .45f || mood == "war" && heat > .12f ? "war" : "calm"; bool over = musA.clip && !musA.isPlaying && Application.isFocused; if ((m != mood && Time.unscaledTime > moodT) || over || !musA.clip)
            { mood = m; moodT = Time.unscaledTime + 14; var l = new List<AudioClip>(); foreach (var kv in clips) if (kv.Key.StartsWith("music_" + m)) l.AddRange(kv.Value); if (l.Count > 0) { var o = musB; musB = musA; musA = o; var c = l[(++track + rs.Next(l.Count)) % l.Count]; if (c == musB.clip && l.Count > 1) c = l[(l.IndexOf(c) + 1) % l.Count]; musA.clip = c; musA.volume = 0; musA.Play(); } }
            float v = Music * .5f * Duck; musA.volume = Mathf.MoveTowards(musA.volume, G.mode == Mode.Pause ? v * .4f : v, dt * .16f); musB.volume = Mathf.MoveTowards(musB.volume, 0, dt * .12f); if (musB.volume <= 0 && musB.isPlaying) musB.Stop();
        }

        // ---- the voice of the base and the soldiers on the radio
        readonly List<string> queue = new List<string>(); readonly Dictionary<string, float> said = new Dictionary<string, float>(); float sayT, unitT; int lastLine = -1;
        /// <summary>The announcer. The same news is not repeated for a while.</summary>
        public static void Say(string k, float gap = 12) { if (!I || Voice <= .01f) return; float now = Time.unscaledTime; if (I.said.TryGetValue(k, out var t) && now - t < gap) return; I.said[k] = now; if (I.queue.Count < 3 && !I.queue.Contains(k)) I.queue.Add(k); }
        /// <summary>A unit answers in the language of its country. what: s selected, o on the move, a attack.</summary>
        public static void Unit(Nat n, string unit, char what) { if (!I || Voice <= .01f) return; float now = Time.unscaledTime; if (now < I.unitT) return; var l = new List<AudioClip>(); foreach (var kv in I.clips) if (kv.Key.StartsWith("v_" + n.id + "_" + what)) l.AddRange(kv.Value); if (l.Count == 0) return; int i = I.rs.Next(l.Count); if (i == I.lastLine) i = (i + 1) % l.Count; I.lastLine = i; I.radio.Stop(); I.radio.clip = l[i]; int h = 0; foreach (char c in unit) h = h * 31 + c; I.radio.pitch = .94f + (h & 15) * .008f; I.radio.volume = Voice * .8f; I.radio.Play(); I.unitT = now + l[i].length + .25f; }
        AudioClip One(string k) => clips.TryGetValue(k, out var l) && l.Count > 0 ? l[rs.Next(l.Count)] : null;
        public static void Play(string k, float vol = 1) { if (I) I.Do(k, vol, 0); }
        public static void At(string k, float x, float z, float vol = 1) { if (!I || !View.I) return; float v = View.I.Near(x, z); v *= v; if (v < .03f) return; I.Do(k, v * vol, Mathf.Clamp((x - View.I.tx) / 34, -.8f, .8f)); }
        public static Action<string, float, float> Tap; /* the film writes down what is heard */ public float[] Loops() { Scan(); return (float[])want.Clone(); } void Do(string k, float v, float pan) { Tap?.Invoke(k, v, pan); float now = Time.unscaledTime; if (last.TryGetValue(k, out var t) && now - t < (Gap.TryGetValue(k, out var g) ? g : .05f)) return; last[k] = now; var c = One(k); if (!c) return; for (int i = 0; i < src.Length; i++) { next = (next + 1) % src.Length; if (!src[next].isPlaying) break; } var s = src[next]; s.Stop(); s.clip = c; s.volume = Mathf.Min(1, v); s.panStereo = pan; s.pitch = k == "click" || k == "sel" || k == "ord" || k == "good" ? 1 : UnityEngine.Random.Range(.93f, 1.07f); s.Play(); }

        // ---- made in code
        class B { public float[] d; public B(float s) { d = new float[(int)(s * SR)]; } }
        void Nz(B b, float v, float dur, float f0, float f1, bool band = false, float at = 0) { float a = 0, c = 0; int o = (int)(at * SR), n = Mathf.Min((int)(dur * SR), b.d.Length - o); for (int i = 0; i < n; i++) { float t = i / (dur * SR), f = f0 * Mathf.Pow(Mathf.Max(20, f1) / f0, t), k = 1 - Mathf.Exp(-6.283f * f / SR), x = (float)rs.NextDouble() * 2 - 1; a += (x - a) * k; c += (a - c) * (band ? k * .35f : k); b.d[o + i] += (band ? a - c : c) * v * Mathf.Pow(.0015f, t) * Mathf.Min(1, i / 40f) * 2.2f; } }
        void Tn(B b, float v, float dur, float f0, float f1, int ty = 0, float at = 0) { double p = 0; int o = (int)(at * SR), n = Mathf.Min((int)(dur * SR), b.d.Length - o); for (int i = 0; i < n; i++) { float t = i / (dur * SR), f = f0 * Mathf.Pow(Mathf.Max(18, f1) / f0, t); p += f / SR; float q = (float)(p - Math.Floor(p)), w = ty == 0 ? Mathf.Sin(q * 6.283f) : ty == 1 ? (q < .5f ? 1 : -1) * .6f : ty == 2 ? (q * 2 - 1) * .7f : 1 - 4 * Mathf.Abs(q - .5f); b.d[o + i] += w * v * Mathf.Pow(.0015f, t) * Mathf.Min(1, i / 60f); } }
        void Put(string k, float s, Action<B> f) { if (clips.ContainsKey(k)) return; var l = new List<AudioClip>(); for (int i = 0; i < 3; i++) { var b = new B(s); f(b); for (int q = 0; q < b.d.Length; q++) b.d[q] = (float)Math.Tanh(b.d[q] * 1.4f); var c = AudioClip.Create(k + i, b.d.Length, 1, SR, false); c.SetData(b.d, 0); l.Add(c); } clips[k] = l; }
        void Synth()
        {
            Put("mg", .12f, b => Nz(b, .5f, .09f, 5200, 700)); Put("mg2", .14f, b => { Nz(b, .6f, .1f, 3600, 400); Tn(b, .18f, .07f, 190, 80); }); Put("flak", .2f, b => { Nz(b, .7f, .16f, 2600, 200); Tn(b, .3f, .12f, 150, 60); }); Put("shell", .7f, b => { Nz(b, 1.2f, .55f, 3000, 90); Tn(b, .9f, .3f, 130, 34); }); Put("rocket", .9f, b => Nz(b, .8f, .8f, 900, 3400, true)); Put("hit", .6f, b => { Nz(b, .9f, .5f, 1500, 70); Tn(b, .5f, .25f, 95, 32); }); Put("boom", 1.8f, b => { Nz(b, 1.5f, 1.5f, 1500, 45); Tn(b, 1, .7f, 85, 24); Nz(b, .4f, 1.6f, 3000, 400, true, .05f); }); Put("big", 3, b => { Nz(b, 1.9f, 2.8f, 1000, 34); Tn(b, 1.2f, 1.7f, 64, 19); });
            Put("nuke", 7.5f, b => { Nz(b, 2.4f, 7, 1500, 28); Tn(b, 1.5f, 5, 52, 17); }); Put("beam", 6, b => { Tn(b, .3f, 6, 900, 140, 2); Nz(b, .8f, 6, 2600, 200); }); Put("emp", 1.7f, b => { Tn(b, .6f, 1.6f, 1800, 30, 2); Nz(b, .6f, 1.2f, 6000, 100); }); Put("laser", .14f, b => Tn(b, .12f, .12f, 1500, 900, 2)); Put("zap", .2f, b => { Tn(b, .3f, .18f, 2600, 300, 2); Nz(b, .25f, .12f, 6000, 1500, true); }); Put("jets", 5, b => { Nz(b, 1, 2.6f, 500, 2600, true); Nz(b, 1.1f, 3.2f, 1800, 110, false, 1.4f); }); Put("launch", 3.5f, b => Nz(b, 1.2f, 3.4f, 300, 1500, true)); Put("build", .4f, b => Nz(b, .6f, .35f, 700, 180));
            Put("click", .06f, b => Tn(b, .14f, .05f, 900, 620, 1)); Put("sel", .08f, b => Tn(b, .16f, .07f, 520, 760, 3)); Put("ord", .15f, b => { Tn(b, .16f, .05f, 640, 640, 3); Tn(b, .16f, .07f, 860, 860, 3, .06f); }); Put("no", .18f, b => Tn(b, .2f, .16f, 190, 140, 1)); Put("cash", .1f, b => Tn(b, .07f, .09f, 1300, 1700)); Put("good", .4f, b => { Tn(b, .2f, .14f, 520, 520, 3); Tn(b, .2f, .24f, 780, 780, 3, .12f); }); Put("alarm", .75f, b => { for (int i = 0; i < 3; i++) Tn(b, .22f, .2f, 620, 470, 2, i * .24f); }); Put("siren", 3, b => { for (int i = 0; i < 4; i++) Tn(b, .28f, .7f, 330, 660, 2, i * .75f); });
            if (!clips.ContainsKey("w_desert")) { var d = new float[SR * 8]; float a = 0; for (int i = 0; i < d.Length; i++) { float t = (float)i / d.Length, k = .018f + .012f * Mathf.Sin(t * 6.283f * 2); a += ((float)rs.NextDouble() * 2 - 1 - a) * k; d[i] = a * 2.4f; } for (int i = 0; i < 8000; i++) { float f = i / 8000f; d[i] = d[i] * f + d[d.Length - 8000 + i] * (1 - f); } var c = AudioClip.Create("wind", d.Length - 8000, 1, SR, false); var e = new float[d.Length - 8000]; Array.Copy(d, e, e.Length); c.SetData(e, 0); clips["w_desert"] = new List<AudioClip> { c }; }
        }
    }
}

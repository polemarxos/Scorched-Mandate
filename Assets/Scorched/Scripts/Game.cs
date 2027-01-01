using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Scorched
{
    public enum Mode { Menu, Play, Pause, End }

    /// <summary>The running game: menu, battle, mouse and keyboard, and what happens on each event of the rules.</summary>
    public partial class Game : MonoBehaviour
    {
        // ---- how fast it runs, and a report when something is wrong
        public float fps, slow; float fT, fMax; int fN; public static readonly List<string> log = new List<string>();
        void Fps(float dt) { float r = Time.unscaledDeltaTime; fT += r; fN++; fMax = Mathf.Max(fMax, r); if (fT > .5f) { fps = fN / fT; slow = fMax * 1000; fT = 0; fN = 0; fMax = 0; } }
        static void Heard(string m, string stack, LogType t) { if (t == LogType.Log) return; lock (log) { if (log.Count > 300) return; log.Add(t + ": " + m + "\n" + stack); } }
        /// <summary>Writes a file with everything that helps to find a fault, next to a copy of the battle, and opens the folder. Nothing is sent.</summary>
        public string Report()
        {
            try
            {
                string dir = Path.Combine(Application.persistentDataPath, "reports"); Directory.CreateDirectory(dir); string n = "report-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"); var w = new System.Text.StringBuilder(); w.AppendLine("Scorched Mandate " + Application.version + "  " + DateTime.Now); w.AppendLine(SystemInfo.operatingSystem); w.AppendLine(SystemInfo.processorType + ", " + SystemInfo.systemMemorySize + " MB"); w.AppendLine(SystemInfo.graphicsDeviceName + ", " + SystemInfo.graphicsMemorySize + " MB, " + SystemInfo.graphicsDeviceVersion); w.AppendLine(Screen.width + "x" + Screen.height + ", quality " + V.quality + ", " + fps.ToString("0") + " fps, longest picture " + slow.ToString("0") + " ms");
                if (S != null) { w.AppendLine(S.map.id + " sky " + S.sky + ", " + Hud.Clock(S.t) + ", " + S.units.Count + " units, " + S.blds.Count + " buildings, mode " + mode + ", me " + me); foreach (var p in S.P) w.AppendLine("  " + p.i + " " + p.nat.id + " team " + p.team + (p.human ? " human" : "") + (p.dead ? " out" : "") + " rank " + p.rank + " money " + p.money.ToString("0") + " ammo " + p.ammo.ToString("0")); if (net != null) w.AppendLine("online " + net.state + (net.host ? " host" : "") + " turn " + net.turn + " behind " + net.Behind + " ping " + net.Rtt + " copies " + net.copies + " differences " + net.desyncs); }
                w.AppendLine(); lock (log) foreach (var l in log) w.AppendLine(l); File.WriteAllText(Path.Combine(dir, n + ".txt"), w.ToString()); if (S != null && !demo) File.WriteAllBytes(Path.Combine(dir, n + ".snap"), Snap.Save(S, fight ? net.ai : ai)); if (!held) Application.OpenURL("file:///" + dir.Replace("\\", "/")); return Path.Combine(dir, n + ".txt");
            }
            catch (Exception e) { Debug.LogWarning("report: " + e.Message); return null; }
        }
        public static Game I; public Sim S; public View V; public Hud H; public Mode mode = Mode.Menu; public int me = 0; public bool demo => mode == Mode.Menu; public float speed = 1, acc; public readonly List<AI> ai = new List<AI>(); public bool held;
        /// <summary>What is chosen for the next battle, and the room if it is played with others.</summary>
        public readonly Setup set = new Setup(); public string mapId { get => set.map; set => set.map = value; } public Slot[] slots => set.slots; public int money { get => set.money; set => set.money = value; } public int sky { get => set.sky; set => set.sky = value; } public Net net; public bool online => net != null && net.state != Net.St.Closed; public bool fight => online && net.state == Net.St.Battle; /* a line of chat is being written */ public bool typing;
        public static string Pid { get { string a = AutoTest.Arg("-pid", ""); if (a != "") return a; string p = PlayerPrefs.GetString("pid", ""); if (p == "") { p = Guid.NewGuid().ToString("N").Substring(0, 12); PlayerPrefs.SetString("pid", p); } return p; } } public static string Nick { get => PlayerPrefs.GetString("nick", ""); set => PlayerPrefs.SetString("nick", value); }
        public List<int> sel = new List<int>(); public string act; public string actArg; /* how the next building is turned, in quarters */ public int rot; bool turned; float ancX, ancZ; public int actT; readonly Dictionary<int, List<int>> groups = new Dictionary<int, List<int>>(); public Vector2 dragA; public bool drag; Vector2 pan; public Ent hover; public float alX, alZ; public bool hasAl; float lastClick, lastGroup; Vector2 lastPos; public int vehicles; public bool genOn;
        public struct Say { public string t; public int c; public float at; } public readonly List<Say> says = new List<Say>(); public struct Pop { public float x, z, t; public string s; } public readonly List<Pop> pops = new List<Pop>(); public struct Mk { public float x, z, t, s; public Color c; public bool ping; } public readonly List<Mk> marks = new List<Mk>(); public struct Pg { public float x, z, t; } public readonly List<Pg> pings = new List<Pg>(); int strikeP; public float endAt = -1; public bool won;
        public static string T(string k) => Txt.T(k);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Boot() { if (I) return; var g = new GameObject("Game"); DontDestroyOnLoad(g); g.AddComponent<Game>(); }
        static string Mine(string k, string nat) { Art.Own(ref k, nat); return k; }
        void Awake()
        {
            Application.logMessageReceivedThreaded += Heard; I = this; Link.Host = AutoTest.Arg("-server", Link.Host); Application.targetFrameRate = -1; QualitySettings.vSyncCount = 1; V = gameObject.AddComponent<View>(); V.quality = int.Parse(AutoTest.Arg("-gfx", PlayerPrefs.GetInt("gfx", 2).ToString())); V.Init(); gameObject.AddComponent<Sfx>(); H = gameObject.AddComponent<Hud>(); mapId = MapDef.Of(PlayerPrefs.GetString("map", "basin")).id; money = PlayerPrefs.GetInt("money", 8000); sky = Mathf.Min(1, PlayerPrefs.GetInt("sky", 0)); set.sup = PlayerPrefs.GetInt("sup", 1) == 1; set.mode = PlayerPrefs.GetInt("mode", 0); set.lvl = PlayerPrefs.GetInt("lvl", 2); LoadSlots();
            if (AutoTest.Arg("-noicons", "") == "") Icons(); foreach (var a in Environment.GetCommandLineArgs()) if (a == "-autotest") { held = true; gameObject.AddComponent<AutoTest>(); } Demo(); Updater.Begin(this);
        }
        void Icons()
        {
            Art.World(160, false, 0, 0); foreach (var q in Data.Nats) { Art.Pal(16, q, Art.Hex(q.pal[2])); Art.Icons["nat_" + q.id] = Art.Icon(Mine(q.star, q.id), 256, .62f); foreach (var u in Data.Units) if (Art.Models.ContainsKey(u.id)) Art.Icons[q.id + "_" + u.id] = Art.Icon(Mine(u.id, q.id), 192, u.ar == Ar.Inf ? .35f : .7f); foreach (var b in Data.Blds) if (Art.Models.ContainsKey(b.id)) Art.Icons[q.id + "_" + b.id] = Art.Icon(b.id == "isilo" ? q.sm : b.id, 128, .7f); } foreach (var d in new[] { "ru3", "ir2" }) { var q = Data.NatOf(d.Substring(0, 2)); Art.Pal(16, q, Art.Hex(q.pal[2])); Art.Icons[d + "_aegis"] = Art.Icon("aegis", 192, .7f); } Art.Icons["pile"] = Art.Icon("pile", 128, .7f);
            foreach (var t in Resources.LoadAll<Texture2D>("Icons")) Art.Icons["i_" + t.name] = t;
        }
        void LoadSlots() { for (int i = 0; i < 16; i++) { var s = slots[i]; Net.Clear(s); s.type = PlayerPrefs.GetInt("st" + i, i == 0 ? 9 : i == 1 ? 2 : 0); s.nat = PlayerPrefs.GetInt("sn" + i, i == 0 ? 4 : -1); s.doc = PlayerPrefs.GetInt("sd" + i, 0); s.team = PlayerPrefs.GetInt("sm" + i, i); s.color = PlayerPrefs.GetInt("sc" + i, -1); s.spot = PlayerPrefs.GetInt("sp" + i, -1); if (s.type == 9) s.type = 2; } slots[0].type = 9; }
        /// <summary>A large picture of one vehicle for the page of the countries.</summary>
        public Texture Big(Nat q, string k) { Art.Pal(16, q, Art.Hex(q.pal[2])); var t = Art.Icon(Mine(k, q.id), 640, .62f, true); return t; }
        public void SavePrefs() { if (online) { net.Changed(); if (!net.host) return; } PlayerPrefs.SetInt("sup", set.sup ? 1 : 0); for (int i = 0; i < 16; i++) { PlayerPrefs.SetInt("sc" + i, slots[i].color); PlayerPrefs.SetInt("sp" + i, slots[i].spot); } PlayerPrefs.SetString("map", mapId); PlayerPrefs.SetInt("money", money); PlayerPrefs.SetInt("mode", set.mode); PlayerPrefs.SetInt("lvl", set.lvl); PlayerPrefs.SetInt("sky", sky); for (int i = 0; i < 16; i++) { PlayerPrefs.SetInt("st" + i, slots[i].type); PlayerPrefs.SetInt("sn" + i, slots[i].nat); PlayerPrefs.SetInt("sd" + i, slots[i].doc); PlayerPrefs.SetInt("sm" + i, slots[i].team); } PlayerPrefs.Save(); }

        // ---- starting battles
        static readonly string[] Extra = { "#ff7a1a", "#b04ae0", "#19c7b5", "#ff5fa8", "#f2e6c8", "#8fd13a", "#7a5cff", "#c98a3a", "#2f6bff", "#d92b2b", "#ffd21f", "#1f8f4d", "#8a1f4f", "#5fd0ff", "#4a4a52", "#ffb3a0", "#a0ffb0", "#5a3a1a", "#d0a0ff", "#0f4f6f" };
        public static readonly string[] Colors = { "#2f74e0", "#d2352b", "#31b34a", "#e2a32c", "#19c7b5", "#b04ae0", "#ff7a1a", "#ff5fa8", "#f2e6c8", "#8fd13a", "#5fd0ff", "#7a5cff", "#8a1f4f", "#1f8f4d", "#c98a3a", "#4a4a52" };
        void Begin(Plan p) { S = p.Make(ai); rec = new Replay { plan = p }; me = Mathf.Max(0, Array.FindIndex(p.seats, q => q.human)); Show(false); Look(); }
        void Look() { V.tx = S.P[me].sx + 4; V.tz = S.P[me].sz - 2; V.dist = 50; V.yaw = V.tilt = 0; follow = 0; foreach (var u in S.units) if (u.pl == me && u.d.builder) sel.Add(u.id); }
        // ---- with others
        /// <summary>Opens a room, or looks for one with a code.</summary>
        public void Online(bool host, string code)
        {
            net?.Close(); if (host && !set.CanStart()) Teams(false); net = new Net(host, code, Pid, Nick, Application.version, set); net.onStart = Joined; net.onNews = (k, w) => { Tell((w != "" ? w + " " : "") + T(k), k == "netjoin" ? 1 : 2); Sfx.Play(k == "netjoin" ? "good" : "alarm"); }; net.onSaid = s => { if (net.state == Net.St.Battle) Tell(s.who + ": " + s.text, 3); Sfx.Play("click"); };
        }
        void Joined() { show = null; rec = null; training = false; S = net.S; ai.Clear(); me = net.seat; Show(false); Look(); mode = Mode.Play; typing = false; Sfx.Play("good"); Sfx.Say("start", 1); wasLow = false; }
        /// <summary>Out of the room for good. The own choices from before come back.</summary>
        public void Leave() { Keep(); var n = net; net = null; typing = false; n?.Close(); if (n != null && !n.host) { mapId = MapDef.Of(PlayerPrefs.GetString("map", "basin")).id; money = PlayerPrefs.GetInt("money", 8000); set.sup = PlayerPrefs.GetInt("sup", 1) == 1; set.mode = PlayerPrefs.GetInt("mode", 0); set.lvl = PlayerPrefs.GetInt("lvl", 2); sky = Mathf.Min(1, PlayerPrefs.GetInt("sky", 0)); } if (n != null) LoadSlots(); }
        /// <summary>Everything the player orders. Answers whether the rules allow it.</summary>
        public bool Go(Order o) { if (show != null) return false; o.pl = me; if (!o.May(S)) return false; if (net != null) net.Give(o); else { rec?.Add(S, o); o.Do(S, ai); } return true; }
        void Lobby(float dt)
        {
            if (net == null) return; net.Update(dt); if (net.state == Net.St.Closed) { string w = net.why; bool was = mode != Mode.Menu; var n = net; Leave(); if (w != "") { Tell(T(w), 2); Sfx.Play("no"); } if (H.page == 3 || was) H.page = 0; if (was) Demo(); }
        }
        /// <summary>Colours, map and empty lists for the battle in S, new or loaded.</summary>
        void Show(bool watch)
        {
            var used = new List<Color>(); foreach (var p in S.P) if (p.color >= 0) used.Add(Art.Hex(Colors[p.color % 16])); var cols = new List<Color>(); foreach (var p in S.P) { if (p.color >= 0) { var own = Art.Hex(Colors[p.color % 16]); cols.Add(own); Art.Pal(p.i, p.nat, own); continue; } var c = Art.Hex(p.nat.pal[2]); bool Clash(Color a) => used.Any(u => Mathf.Abs(u.r - a.r) + Mathf.Abs(u.g - a.g) + Mathf.Abs(u.b - a.b) < .35f); int k = 0; while (Clash(c) && k < Extra.Length) c = Art.Hex(Extra[k++]); used.Add(c); cols.Add(c); Art.Pal(p.i, p.nat, c); } TeamCol = cols.ToArray();
            V.me = me; V.LoadMap(S); sel.Clear(); act = null; groups.Clear(); says.Clear(); pops.Clear(); marks.Clear(); pings.Clear(); acc = 0; speed = 1; hasAl = false; endAt = -1; vehicles = 0; genOn = false; late.Clear(); H.Reset();
        }
        // ---- saved battles
        public class SaveFile { public string path, map, nat; public float time; public DateTime when; public bool auto, ok; public int players; }
        static string Folder => Path.Combine(Application.persistentDataPath, "battles"); const int Magic = 0x56534d53; float autoT; public List<SaveFile> saves;
        /// <summary>Writes the battle to a file. The rules are copied at once, packing and writing goes on in the background.</summary>
        public bool SaveGame(bool auto = false)
        {
            if (S == null || demo || show != null || training || mode == Mode.End || me < 0 || S.winner >= 0 || net != null) return false; try
            {
                var raw = Snap.Save(S, ai); var h = new MemoryStream(); var w = new BinaryWriter(h); w.Write(Magic); w.Write(Snap.Format()); w.Write(auto); w.Write(S.map.id); w.Write(S.P[me].nat.id); w.Write(S.t); w.Write(DateTime.Now.Ticks); w.Write(S.P.Length); w.Write(V.tx); w.Write(V.tz); w.Write(V.dist); w.Write(vehicles); w.Write(groups.Count); foreach (var g in groups) { w.Write(g.Key); w.Write(g.Value.Count); foreach (int i in g.Value) w.Write(i); } { var q = rec?.Save() ?? new byte[0]; w.Write(q.Length); w.Write(q); } w.Flush(); var head = h.ToArray(); string dir = Folder; Directory.CreateDirectory(dir); string file = Path.Combine(dir, auto ? "auto.battle" : DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".battle");
                void Pack() { using (var f = File.Create(file + ".tmp")) { f.Write(head, 0, head.Length); using (var z = new System.IO.Compression.DeflateStream(f, System.IO.Compression.CompressionLevel.Fastest)) z.Write(raw, 0, raw.Length); } if (File.Exists(file)) File.Delete(file); File.Move(file + ".tmp", file); }
                if (auto) System.Threading.Tasks.Task.Run(() => { try { Pack(); } catch (Exception) { } }); else { Pack(); Scan(); foreach (var old in saves.Where(q => !q.auto).Skip(9)) File.Delete(old.path); Scan(); } return true;
            }
            catch (Exception e) { Debug.LogWarning("save: " + e.Message); return false; }
        }
        /// <summary>The battles on the disk, newest first.</summary>
        public void Scan()
        {
            saves = new List<SaveFile>(); try { if (Directory.Exists(Folder)) foreach (var p in Directory.GetFiles(Folder, "*.battle")) try { using (var r = new BinaryReader(File.OpenRead(p))) { if (r.ReadInt32() != Magic) continue; int f = r.ReadInt32(); saves.Add(new SaveFile { path = p, ok = f == Snap.Format(), auto = r.ReadBoolean(), map = r.ReadString(), nat = r.ReadString(), time = r.ReadSingle(), when = new DateTime(r.ReadInt64()), players = r.ReadInt32() }); } } catch (Exception) { } } catch (Exception) { } saves.Sort((a, b) => b.when.CompareTo(a.when));
        }
        public bool LoadGame(string path)
        {
            try
            {
                using (var f = File.OpenRead(path))
                {
                    var r = new BinaryReader(f); if (r.ReadInt32() != Magic || r.ReadInt32() != Snap.Format()) { Tell(T("oldsave"), 2); return false; } r.ReadBoolean(); r.ReadString(); r.ReadString(); r.ReadSingle(); r.ReadInt64(); r.ReadInt32(); float x = r.ReadSingle(), z = r.ReadSingle(), d = r.ReadSingle(); int veh = r.ReadInt32(); var gr = new Dictionary<int, List<int>>(); for (int n = r.ReadInt32(); n > 0; n--) { int k = r.ReadInt32(); var l = new List<int>(); for (int c = r.ReadInt32(); c > 0; c--) l.Add(r.ReadInt32()); gr[k] = l; } var rb = r.ReadBytes(r.ReadInt32());
                    var m = new MemoryStream(); using (var q = new System.IO.Compression.DeflateStream(f, System.IO.Compression.CompressionMode.Decompress)) q.CopyTo(m); var s = Snap.Load(m.ToArray(), out var a); S = s; ai.Clear(); ai.AddRange(a); show = null; training = false; rec = rb.Length > 0 ? Replay.Load(rb, "", false, out _) : null; if (rec != null) { rec.version = Application.version; rec.end = 0; rec.Again(S); } me = Mathf.Max(0, Array.FindIndex(s.P, p => p.human)); Show(false); foreach (var g in gr) groups[g.Key] = g.Value; vehicles = veh; V.tx = x; V.tz = z; V.dist = d; mode = Mode.Play; wasLow = S.P[me].low; autoT = 0; Tell(T("loaded"), 1); Sfx.Play("good"); return true;
                }
            }
            catch (Exception e) { Debug.LogWarning("load: " + e.Message); Tell(T("badsave"), 2); return false; }
        }
        public void Forget(SaveFile f) { try { File.Delete(f.path); } catch (Exception) { } Scan(); }
        void Quick() { if (SaveGame()) { Tell(T("saved"), 1); Sfx.Play("good"); } else Sfx.Play("no"); }
        public Color[] TeamCol = new Color[0];
        public void Demo() { Keep(); show = null; rec = null; training = false; mode = Mode.Menu; typing = false; var r = new System.Random(held ? 5 : Environment.TickCount); int a = r.Next(7), b = (a + 1 + r.Next(6)) % 7; var seats = new[] { new Seat { nat = Data.Nats[a].id, team = 0 }, new Seat { nat = Data.Nats[b].id, team = 1 } }; S = new Sim(MapDef.Of("basin"), seats, (uint)r.Next(9999)); me = -1; ai.Clear(); for (int i = 0; i < 2; i++) ai.Add(new AI(S, i, 200, 1, 1, 1)); Show(true); V.tx = 80; V.tz = 82; V.dist = 46; V.yaw = V.tilt = 0; follow = 0; cover = V.cover = false; for (int i = 0; i < 15 * 290; i++) { S.Step(); foreach (var x in ai) x.Step(); S.ev.Clear(); } }
        /// <summary>Fills every place of the map: two equal sides, or everybody for himself.</summary>
        public void Teams(bool alone) { var m = MapDef.Of(mapId); for (int i = 0; i < m.Players; i++) { if (i > 0 && slots[i].type == 0) slots[i].type = 2; slots[i].team = alone ? i : i < m.Players / 2 ? 0 : 1; } SavePrefs(); }
        /// <summary>The superweapon behind the shortcut: a ready one, otherwise the one that is ready first.</summary>
        public Ent MySuper() { Ent q = null; if (me >= 0) foreach (var b in S.blds) if (b.pl == me && b.d.sw != null && b.prog >= 1 && (q == null || b.sw < q.sw)) q = b; return q; }
        public void UseSuper()
        {
            var b = MySuper(); if (b == null) return; if (act == "sw") { act = null; return; } if (S.P[me].low) { Tell(T("nopowS"), 2); Sfx.Play("no"); return; } if (b.sw > 0) { Sfx.Play("no"); return; } if (!S.CanLaunch(me)) { Tell(T("noammo"), 2); Sfx.Play("no"); return; }
            act = "sw"; actT = b.id; Tell(b.d.n + ": " + T("aim")); Sfx.Play("click");
        }
        public bool CanStart() => set.CanStart() && (!online || net.host && net.AllReady);
        public void StartBattle(uint seed = 0)
        {
            if (!CanStart()) { Tell(T(online && set.CanStart() ? "notready" : "twoT"), 2); Sfx.Play("no"); return; } SavePrefs(); int sd = seed != 0 ? (int)seed : new System.Random(Environment.TickCount).Next(1, 999999); if (online) { net.Go(sd); return; }
            show = null; training = false; mode = Mode.Play; Begin(Plan.Of(set, sd)); Sfx.Play("good"); Sfx.Say("start", 1); wasLow = false;
        }
        public void Tell(string t, int c = 0) { says.Add(new Say { t = t, c = c, at = Time.unscaledTime }); if (says.Count > 6) says.RemoveAt(0); }

        // ---- every picture
        void OnApplicationQuit() => net?.Close(); void Update() { if (!held) Tick(Mathf.Min(.1f, Time.unscaledDeltaTime)); }
        bool wasLow;
        public void Tick(float dt)
        {
            Lobby(dt); if (S == null) return; Fps(dt); bool run = (mode == Mode.Play || mode == Mode.Menu || mode == Mode.End || fight) && !(show != null && (halt || seek >= 0)); if (show != null && seek >= 0) Seeking(); if (run)
            {
                bool on = fight && !demo; acc += dt * (on ? net.Rate : speed); int g = 0, lim = on ? 14 : show != null ? 12 : 6; while (acc >= Sim.DT && g < lim) { if (on) { bool go = net.Gate(); if (S != net.S) { S = net.S; V.S = S; } if (!go) { acc = 0; break; } net.rec?.Note(S); S.Step(); foreach (var a in net.ai) a.Step(); } else if (show != null) { if (!Watched()) { acc = 0; break; } } else { rec?.Note(S); S.Step(); foreach (var a in ai) a.Step(); } acc -= Sim.DT; g++; Events(); } if (g >= lim) acc = 0;
            } if (mode == Mode.Play && me >= 0) { bool low = S.P[me].low; if (low && !wasLow) Sfx.Say("power", 30); wasLow = low; } if (demo && (S.winner >= 0 || S.t > 1500)) Demo(); if (mode == Mode.Play && !held && (autoT += dt) > 180) { autoT = 0; SaveGame(true); } if (endAt > 0 && mode == Mode.Play) { endAt -= dt; if (endAt <= 0) { Keep(true); mode = Mode.End; typing = false; Sfx.Play(won ? "win" : "lose"); Sfx.Say(won ? "win" : "lose", 1); } }
            if (!held) Controls(dt); else hover = null; DemoCam(dt); for (int i = marks.Count - 1; i >= 0; i--) { var m = marks[i]; m.t -= dt; if (m.t <= 0) { marks.RemoveAt(i); continue; } marks[i] = m; float f = m.ping ? m.t / .55f : 1; V.Ring(m.x, m.z, m.ping ? m.s * (.4f + .6f * f) : m.s * (1 + .06f * Mathf.Sin(m.t * 10)), m.c, m.ping ? f : .85f); } for (int i = pings.Count - 1; i >= 0; i--) { var p = pings[i]; p.t -= dt; if (p.t <= 0) pings.RemoveAt(i); else pings[i] = p; } for (int i = pops.Count - 1; i >= 0; i--) { var p = pops[i]; p.t += dt; if (p.t > 1.3f) pops.RemoveAt(i); else pops[i] = p; }
            sel.RemoveAll(i => S.Get(i) == null); if (!demo) { foreach (int i in sel) { var e = S.Get(i); if (e.U) { if (V.rec.TryGetValue(i, out var r)) V.Ring(r.x, r.z, e.d.r * 3 + .7f, new Color(.3f, .95f, .25f), .95f); } else V.Ring(e.x, e.z, Mathf.Max(e.d.bw, e.d.bh) * 1.55f, S.Ally(e.pl, me) ? new Color(.3f, .95f, .25f) : new Color(1, .85f, .3f), .9f); if (!e.U && e.rally && e.pl == me) V.Ring(e.rx, e.rz, 2, new Color(.3f, .95f, .25f), .9f); } Aim(); } else V.ghost = null; V.Frame(mode == Mode.Pause ? 0 : dt * Mathf.Max(1, speed), Mathf.Clamp01(acc / Sim.DT));
        }
        void DemoCam(float dt) { if (!demo) return; float x = 0, z = 0; int n = 0; foreach (var u in S.units) if (S.t - u.hitT < 2) { x += u.x; z += u.z; n++; } if (n == 0) { x = S.N / 2f; z = S.N / 2f; } else { x /= n; z /= n; } V.tx += (x - 11 - V.tx) * dt * .35f; V.tz += (z + 2 - V.tz) * dt * .35f; V.dist += (40 - V.dist) * dt * .5f; }

        // ---- what the rules report
        bool Vis(float x, float z) => me < 0 || S.Vis(me, x, z);
        static readonly Color CB = new Color(1, .25f, .1f), CG = new Color(.4f, 1, .4f);
        public void Events()
        {
            for (int n = 0; n < S.ev.Count; n++)
            {
                var e = S.ev[n]; bool v = Vis(e.x, e.z), mine = e.pl == me && me >= 0; switch (e.k)
                {
                    case "shot":
                        {
                            if (!v && !Vis(e.ax, e.az)) break; var u = S.Get(e.id); float h = Mathf.Atan2(e.x - e.ax, e.z - e.az); bool sup = u != null && u.U && u.d.sup, bld = u != null && !u.U, inf = u != null && u.U && u.d.ar == Ar.Inf; if (u != null && u.U && u.d.w != null && (inf || u.d.w.fx != Fx.Shell && !u.d.w.gun) && V.rec.TryGetValue(e.id, out var sr)) sr.shot = 0; else sr = null; float y = e.big ? (bld ? 2.7f : 1.6f) : bld ? 2 : u != null && u.d.hover ? u.y - 1 : sup ? 2.5f : inf ? sr != null && sr.knee ? 1.02f : 1.4f : 1.7f, o = u != null && u.U && u.d.ship ? u.d.r * .8f : bld ? (e.big ? 2 : 1.6f) : sup ? (e.fx == Fx.Laser ? 4 : 2.4f) : inf ? .9f : 1.5f; if (e.big && !bld) h += UnityEngine.Random.Range(-.3f, .3f); float sx = e.ax + Mathf.Sin(h) * o, sz = e.az + Mathf.Cos(h) * o, ty = e.air ? (S.Get(e.id2)?.y ?? 8) : .8f;
                            if (e.fx == Fx.Laser) { V.Laser(sx, y - .3f, sz, e.x, ty, e.z, new Color(.5f, 2.2f, 4), .3f, .2f); if (!e.air) V.Spark(e.x, .8f, e.z, 3, 3, new Color(1, 2.4f, 4)); Sfx.At("laser", e.ax, e.az); break; }
                            if (e.fx == Fx.None) { V.Laser(sx, y + .6f, sz, e.x, ty, e.z, new Color(.7f, .3f, 1.4f), .10f, .28f); if (UnityEngine.Random.value < .4f) V.Spark(e.x, ty, e.z, 2, 2, new Color(1.6f, .8f, 4)); Sfx.At("zap", e.ax, e.az, .25f); break; }
                            V.Muzzle(sx, y, sz, h, e.fx == Fx.Mg ? .3f : .5f); if (UnityEngine.Random.value < .7f) V.Tracer(sx, y, sz, e.x + UnityEngine.Random.Range(-.4f, .4f), ty, e.z + UnityEngine.Random.Range(-.4f, .4f)); if (!e.air && UnityEngine.Random.value < .5f) { V.Spark(e.x + UnityEngine.Random.Range(-.5f, .5f), .6f, e.z + UnityEngine.Random.Range(-.5f, .5f), 2, 2.5f); if (UnityEngine.Random.value < .08f) Sfx.At("ric", e.x, e.z); } Sfx.At(e.fx == Fx.Mg2 ? "mg2" : e.fx == Fx.Flak ? "flak" : "mg", e.ax, e.az); break;
                        }
                    case "fire":
                        {
                            if (!v) break; var u = S.Get(e.id); float h = e.a; bool big = e.fx == Fx.Shell || u != null && u.U && u.d.w != null && u.d.w.gun, bld = u != null && !u.U, sup = u != null && u.U && u.d.sup; float o = e.b ? 2.2f : sup && !u.d.fly ? (big ? u.d.r + 2 : 1) : u != null && u.U && u.d.ar == Ar.Inf ? 1 : u != null && u.k == "goliath" ? 3.1f : u != null && u.k == "siege" ? 4.2f : u != null && u.k == "behemoth" ? 4 : u != null && u.d.fly ? 1.5f : 2.4f, y = e.b ? 2.7f : u != null && u.d.fly ? u.y : sup ? 2.5f : u != null && u.U && u.d.ar == Ar.Inf ? 1.2f : bld ? 2.1f : u != null && u.k == "siege" ? 2.6f : 1.35f, sx = e.x + Mathf.Sin(h) * o + Mathf.Cos(h) * e.r * .25f, sz = e.z + Mathf.Cos(h) * o - Mathf.Sin(h) * e.r * .25f; if (V.rec.TryGetValue(e.id, out var r)) { if (big) r.kick = 1; if (big || !bld && !(u != null && u.d.w != null && u.d.w.fx == Fx.Shell)) r.shot = 0; }
                            if (big) { V.Muzzle(sx, y, sz, h, sup ? 1.6f : 1.15f); Sfx.At("shell", e.x, e.z); } else { V.Muzzle(sx, e.big ? Mathf.Max(1.9f, y) : y, sz, h, u != null && u.U && u.d.ar == Ar.Inf ? .28f : .6f); if (u != null && !u.d.fly) V.Dust(e.x - Mathf.Sin(h) * 1.4f, e.z - Mathf.Cos(h) * 1.4f, 2, 1); Sfx.At("rocket", e.x, e.z); } break;
                        }
                    case "hit": if (!v) break; if (e.s == "air") V.Boom(e.x, e.z, .5f, Mathf.Max(2, e.y)); else if (e.s == "arty") { V.Boom(e.x, e.z, 1.5f); Sfx.At("boom", e.x, e.z); } else V.Boom(e.x, e.z, e.big ? 1 : e.fx == Fx.Shell ? .5f : .45f, e.b ? 1 : 0); Sfx.At("hit", e.x, e.z); break;
                    case "boom": if (v) { V.Boom(e.x, e.z, e.r); Sfx.At("boom", e.x, e.z); } break;
                    case "die":
                        if (!v) { V.rec.Remove(e.id); break; } V.Dead(e); if (e.big) { V.Dust(e.x, e.z, 20, e.r); Sfx.At("build", e.x, e.z); break; } if (e.b) { if (e.y < 1 && e.s != "house0" && e.s != "house1" && e.s != "tower") { V.Dust(e.x, e.z, 20, e.r); break; } V.Boom(e.x, e.z, e.r * .75f); for (int i = 0; i < 6; i++) late.Add((.12f + i * .19f, e.x + UnityEngine.Random.Range(-.8f, .8f) * e.r, e.z + UnityEngine.Random.Range(-.8f, .8f) * e.r, UnityEngine.Random.Range(1f, 2.4f))); V.Dust(e.x, e.z, 26, e.r); V.Mark(e.x, e.z, e.r * 3.4f, 0, new Color(.06f, .05f, .04f), .8f, 200); Sfx.At("big", e.x, e.z); Sfx.At("fall", e.x, e.z); }
                        else if (e.ar == Ar.Inf) { Sfx.At("die", e.x, e.z, .8f); V.Mark(e.x, e.z, .9f, 0, new Color(.13f, .03f, .02f), .5f, 18); } else { V.Boom(e.x, e.z, e.air ? Mathf.Max(1, e.r * .8f) : e.r * .95f, e.air ? 7 : 0); Sfx.At(e.r > 2.4f ? "big" : "boom", e.x, e.z); } break;
                    case "nuke": V.Nuke(e.x, e.z, Mathf.Max(1, e.r)); Sfx.Play("nuke", Mathf.Max(.4f, V.Near(e.x, e.z))); break; case "mhit": if (v) V.Boom(e.x, e.z, e.r); Sfx.At(e.r > 1.4f ? "big" : "boom", e.x, e.z); break;
                    case "in": V.Falls(e); Sfx.At("inc", e.x, e.z, .7f); break; case "beam": V.SatBeam(e.x, e.z); Sfx.At("beam", e.x, e.z); break; case "emp": V.Emp(e.x, e.z); Sfx.At("emp", e.x, e.z); break; case "icept": if (v) { V.Icept(e.ax, e.az, e.x, e.z, e.y); Sfx.At("hit", e.x, e.z); } break; case "imiss": if (v) { V.Tracer(e.ax, 3, e.az, e.x + UnityEngine.Random.Range(-3f, 3f), e.y + 5, e.z + UnityEngine.Random.Range(-3f, 3f), new Color(1, 2.6f, 4), .3f); V.Boom(e.x + UnityEngine.Random.Range(-3f, 3f), e.z + UnityEngine.Random.Range(-3f, 3f), .22f, e.y + 5); } break; case "jets": V.AddJets(e.x, e.z, e.a, e.n, e.pl, e.big, e.s2); Sfx.At(e.big || UnityEngine.Random.value < .5f ? "jets" : "a10", e.x, e.z); break; case "heal": if (v) V.Heal(e.x, e.z); break;
                    case "zap": if (v) { V.rec.TryGetValue(e.id, out var r); float h = r?.h ?? 0; V.Laser((r?.x ?? e.ax) - Mathf.Sin(h) * 2.3f, 3.6f, (r?.z ?? e.az) - Mathf.Cos(h) * 2.3f, e.x, e.y, e.z, new Color(4, .5f, .25f), .24f, .26f); V.Boom(e.x, e.z, .5f, e.y); Sfx.At("zap", e.x, e.z); } break;
                    case "launch":
                        strikeP = e.pl; if (e.s == "nuke") { V.AddFly("nuke", e.x, e.z, 0, 3.6f, true, e.pl); V.Falls(new Ev { x = e.ax, z = e.az, s2 = "nuke", a = Mathf.Atan2(e.ax - e.x, e.az - e.z), pl = e.pl }); } else if (e.s == "hyper") for (int i = 0; i < 3; i++) V.AddFly("nuke", e.x, e.z, -i * .6f, 2.6f, true, e.pl); else if (e.s == "keravnos" || e.s == "salvo") for (int i = 0; i < 8; i++) V.AddFly("msl", e.x + (i % 2 != 0 ? .55f : -.55f), e.z + ((i & 2) != 0 ? .55f : -.55f), -i * .35f, 2.6f, true, e.pl); else V.Flash(e.x, 8, e.z, 300, new Color(.5f, .72f, 1), 1.5f); Sfx.Play("launch"); if (!demo) { Tell((mine ? "" : Who(e.pl)) + (T("launchL") + S.P[e.pl].nat.sn.Replace(" Silo", "").Replace(" Battery", "").Replace(" Base", "")), S.Ally(e.pl, me) ? 1 : 2); Sfx.Say(S.Ally(e.pl, me) ? "launch" : "launchE", 5); Sfx.Play("siren"); } if (demo || S.Ally(e.pl, me)) marks.Add(new Mk { x = e.ax, z = e.az, t = 9, c = CB, s = 60 * S.P[e.pl].nat.swR }); break;
                    case "ability": { bool good = "scan fix boost dome guns drop hole".Contains(e.s2), ally = S.Ally(e.pl, me); if ((v || ally) && !Data.Kinds[e.s2].self && e.s2 != "dome" && e.s2 != "scan") marks.Add(new Mk { x = e.x, z = e.z, t = good ? 1.6f : 3.4f, c = good ? new Color(.4f, .9f, 1) : CB, s = Rad(e.s2) * 2.27f }); if (mute) break; if (!ally && "arty strike carpet storm heavy prec raid ball line jam".Contains(e.s2) || !ally && "cruise isk hyps mop cyber".Contains(e.s2)) { Tell(Who(e.pl) + T("p_" + e.s) + "!", 2); Sfx.Play("siren"); } else if (mine) Sfx.Play("launch"); break; }
                    case "touch": if (v) { V.Dust(e.x, e.z, 5, .8f); } break;
                    case "land": if (v) { V.Boom(e.x, e.z, e.b ? 2 : 1); V.Dust(e.x, e.z, 18, 2.2f); Sfx.At("big", e.x, e.z); } break;
                    case "dig": if (v || mine) { V.Dust(e.x, e.z, 16, 1.8f); Sfx.At("fall", e.x, e.z, .6f); } break;
                    case "pop": if (v) { V.Dust(e.x, e.z, 5, 1.1f); } break; case "enter": V.rec.Remove(e.id); break; case "cash": if (mine && !demo) { pops.Add(new Pop { x = e.x, z = e.z, s = "+" + e.v.ToString("0") }); if (V.Near(e.x, e.z) > .4f) Sfx.Play("cash", .5f); } break; case "vet": if (v) V.Add(View.Mk(2, e.x, 2, e.z, .6f, 1, 5, new Color(2, 1.6f, .5f), .8f)); break;
                    default:
                        if (mute) break; if (e.k == "built") { if (mine) { Tell(T("built") + S.P[me].B[e.s].n); Sfx.Say("built", 6); Sfx.Play("good"); } else if (e.s == "isilo" && S.Foe(e.pl, me)) { Tell(Who(e.pl) + T("swb"), 2); Sfx.Say("swb"); Sfx.Play("alarm"); } } else if (e.k == "place" && mine) Sfx.Play("build"); else if (e.k == "made") { var d = Data.Unit(e.s); if (mine) { Sfx.Play("sel", .6f); if (d.w != null && d.ar != Ar.Inf) vehicles++; if (d.One) { Tell(T("ready") + d.n, 1); if (d.sup) Sfx.Say("super"); Sfx.Play("good"); } } else if (d.sup && S.Foe(e.pl, me)) { Tell(T("supE") + d.n, 2); Sfx.Say("supE"); Sfx.Play("alarm"); } }
                        else if (e.k == "truck") { if (mine) Tell(T("truckL")); } else if (e.k == "ammo") { if (mine) { Tell(T("ammoL"), 1); Sfx.Play("cash", .6f); pops.Add(new Pop { x = e.x, z = e.z, s = "+" + e.v.ToString("0") }); } } else if (e.k == "stopped") { Tell(T("stoppedL"), S.Ally(e.pl, me) ? 2 : 1); Sfx.Play(S.Ally(e.pl, me) ? "no" : "good"); V.Boom(e.x, e.z, 3, 26); V.Down("nuke", e.x, e.z); }
                        else if (e.k == "arm") { if (mine) { Tell(T("armw"), 2); Sfx.Play("alarm"); alX = e.x; alZ = e.z; hasAl = true; pings.Add(new Pg { x = e.x, z = e.z, t = 3 }); } } else if (e.k == "radar") { if (mine) Tell(T(e.b ? "radon" : "radoff")); } else if (e.k == "empty2") { if (mine) Tell(T("reload"), 2); }
                        else if (e.k == "dry") { if (mine) { Tell(T("dry"), 2); Sfx.Play("no"); } } else if (e.k == "noshot") { if (mine) { Tell(T("noshot"), 2); Sfx.Say("nomoney"); } }
                        else if (e.k == "upgrade" && mine) { Tell(T("ready") + T("u_" + e.s), 1); Sfx.Say("upgrade", 5); Sfx.Play("good"); } else if (e.k == "alarm" && mine) { Tell(T(e.b ? "attack" : "attackE"), 2); Sfx.Say(e.b ? "attack" : "attackE", 25); Sfx.Play("alarm"); alX = e.x; alZ = e.z; hasAl = true; pings.Add(new Pg { x = e.x, z = e.z, t = 3 }); } else if (e.k == "capture") { if (S.Ally(e.pl, me)) { Tell(T("cap"), 1); if (mine) Sfx.Say("cap"); } else { Tell(T("capE"), 2); Sfx.Say("capE", 40); } } else if (e.k == "swready") { if (mine) { Tell(T("swr"), 1); Sfx.Say("swr", 30); Sfx.Play("good"); } else if (S.Foe(e.pl, me)) { Tell(T("swrE"), 2); Sfx.Say("swrE", 30); Sfx.Play("alarm"); } }
                        else if (e.k == "rank" && mine) { Tell(T("rankup") + " " + e.n + ", " + T("choose"), 1); Sfx.Play("stinger", .7f); Sfx.Say("rank"); } else if (e.k == "out" && S.P.Length > 2) { Tell(S.P[e.pl].nat.n + T("oute"), S.Ally(e.pl, me) ? 2 : 1); if (mine && !(net != null && S.P.Any(p => !p.dead && p.team == S.P[me].team))) Lose(); else if (mine) Tell(T("watching")); }
                        else if (e.k == "ping") { if (S.Ally(e.pl, me)) { pings.Add(new Pg { x = e.x, z = e.z, t = 3 }); marks.Add(new Mk { x = e.x, z = e.z, t = 2.5f, c = TeamCol[e.pl], s = 6 }); Sfx.Play("sel"); alX = e.x; alZ = e.z; hasAl = true; } } else if (e.k == "gone" || e.k == "back") Tell(PName(e.pl) + " " + T(e.k == "gone" ? "aiin" : "aiout"), 2); else if (e.k == "over") { won = S.P[me].team == e.n; if (endAt < 0 && show == null) endAt = 3.5f; } else if (e.k == "wave") { if (e.b) { Tell(T("waveIn") + " " + e.n, 2); Sfx.Play("alarm"); alX = e.x; alZ = e.z; hasAl = true; } pings.Add(new Pg { x = e.x, z = e.z, t = 3 }); } else if (e.k == "clear") { Tell(T("waveOut") + " " + e.n, 1); Sfx.Play("cash"); Sfx.Play("good"); } break;
                }
            }
            S.ev.Clear(); for (int i = late.Count - 1; i >= 0; i--) { var l = late[i]; l.Item1 -= Sim.DT; if (l.Item1 > 0) { late[i] = l; continue; } late.RemoveAt(i); V.Boom(l.Item2, l.Item3, l.Item4); Sfx.At("boom", l.Item2, l.Item3); }
        }
        readonly List<(float, float, float, float)> late = new List<(float, float, float, float)>(); void Lose() { if (show != null) return; won = false; if (endAt < 0) endAt = 3.5f; }
        string Who(int p) => S.P.Length == 2 ? T("enemy") : PName(p) + ": "; public string PName(int p) => S.P[p].name != "" ? S.P[p].name : S.P[p].nat.n; public static float Rad(string ty) { switch (ty) { case "drop": return 5; case "scan": return 24; case "fix": case "boost": case "prec": case "line": return 13; case "mines": return 6; case "jam": return 12; case "cyber": return 22; case "cruise": return 13; case "isk": return 9; case "hyps": return 7; case "mop": return 5; case "heavy": case "guns": return 8; case "storm": return 15; case "carpet": return 18; case "hole": return 4; case "dome": return 16; default: return 9; } }

        // ---- mouse and keyboard
        /// <summary>Do groups keep together? One switch for all of them, remembered.</summary>
        public static bool Pace { get => PlayerPrefs.GetInt("pace", 1) == 1; set => PlayerPrefs.SetInt("pace", value ? 1 : 0); }
        /// <summary>Whose the derricks were when we last looked.</summary>
        public Dictionary<int, int> Oil { get { if (oilS != S) { oilS = S; oil.Clear(); } return oil; } } readonly Dictionary<int, int> oil = new Dictionary<int, int>(); Sim oilS;
        public List<Ent> Units() { var l = new List<Ent>(); foreach (int i in sel) { var e = S.Get(i); if (e != null && e.U && e.pl == me) l.Add(e); } return l; } static int[] Ids(List<Ent> l) => l.Select(e => e.id).ToArray();
        bool HasArm() { foreach (int i in sel) { var u = S.Get(i); if (u != null && u.U && u.d.w != null && u.d.w.arm) return true; } return false; }
        public Ent At(Vector2 m)
        {
            Ent best = null; float bd = 1e9f; foreach (var u in S.units) { if (!V.rec.TryGetValue(u.id, out var r) || !r.vis) continue; var q = V.Proj(r.x, (u.d.fly ? r.y : 0) + .8f, r.z); float s = Mathf.Max(16 * Hud.K, u.d.r * Screen.height / Mathf.Max(12, V.dist) * 1.35f), d = Vector2.Distance(q, new Vector2(m.x, Screen.height - m.y)); if (d < s && d - s * .3f < bd) { bd = d - s * .3f; best = u; } } if (best != null) return best;
            if (HasArm()) foreach (var u in S.units) if (S.Hears(me, u) && !S.Sees(me, u)) { var q = V.Proj(u.x, 1.5f, u.z); if (Vector2.Distance(q, new Vector2(m.x, Screen.height - m.y)) < 30 * Hud.K) return u; }
            foreach (float h in new[] { 1.4f, 0 }) { if (!V.Pick(m, h, out var x, out var z)) continue; foreach (var b in S.blds) { V.rec.TryGetValue(b.id, out var r); if (!S.Ally(b.pl, me) && !(r != null && r.seen) && !(b.d.neutral && S.Seen(me, b.x, b.z))) continue; if (Mathf.Abs(x - b.x) < b.W / 2f + .3f && Mathf.Abs(z - b.z) < b.H / 2f + .3f) return b; } } return null;
        }
        public Pile PileAt(Vector2 m) { if (V.Pick(m, .8f, out var x, out var z)) foreach (var p in S.piles) if (p.amt > 0 && (p.x - x) * (p.x - x) + (p.z - z) * (p.z - z) < 4.8f && S.Seen(me, p.x, p.z)) return p; return null; }
        void Ping(float x, float z, Color c, float s = 0) => marks.Add(new Mk { x = x, z = z, t = .55f, c = c, s = s > 0 ? s * 3 : 3.2f, ping = true });
        public void Order(Vector2 m, bool add)
        {
            var us = Units(); if (!V.Pick(m, 0, out var x, out var z)) return; if (us.Count == 0) { var b = sel.Count > 0 ? S.Get(sel[0]) : null; if (b != null && !b.U && b.pl == me && b.d.mk.Length > 0) { Go(new Order { k = Od.Rally, a = b.id, x = x, z = z }); Ping(x, z, CG); Sfx.Play("ord"); } return; } var ids = Ids(us); var e = At(m); var p = e == null ? PileAt(m) : null; var c = CG; float rs = 0; float px = x, pz = z;
            void Mv(int[] w, float X, float Z) => Go(new Order { k = Od.Move, ids = w, x = X, z = Z, add = add, pace = Pace });
            if (p != null) { Go(new Order { k = Od.Harvest, ids = ids, a = p.id, add = add }); var o = us.FindAll(u => u.d.carry <= 0); if (o.Count > 0) Mv(Ids(o), x, z); c = new Color(1, .85f, .3f); px = p.x; pz = p.z; rs = 2; }
            else if (e != null && S.Foe(e.pl, me)) { if (HasArm() && !S.Emit(e) && us.TrueForAll(u => u.d.w != null && u.d.w.arm)) { Tell(T("noemit"), 2); Sfx.Play("no"); return; } Go(new Order { k = Od.Attack, ids = ids, a = e.id, add = add }); var o = us.FindAll(u => u.d.w == null); if (o.Count > 0) Mv(Ids(o), x, z); c = CB; }
            else if (e != null && !e.U && e.k == "derrick" && !S.Ally(e.pl, me)) Mv(ids, e.x, e.z + 3.4f);
            else if (e != null && (e.d.hold > 0 || (e.d.tunnel && e.pl == me && e.hp >= e.mhp)) && us.Exists(u => S.CanEnter(u, e))) { Go(new Order { k = Od.Enter, ids = Ids(us.FindAll(u => S.CanEnter(u, e))), a = e.id, add = add }); c = new Color(.4f, .8f, 1); }
            else if (e != null && !e.U && S.Ally(e.pl, me) && (e.prog < 1 || e.hp < e.mhp) && us.Exists(u => u.d.builder)) Go(new Order { k = Od.Repair, ids = ids, a = e.id, add = add }); else if (e != null && !e.U && e.pl == me && e.d.drop && us.Exists(u => u.d.carry > 0)) Go(new Order { k = Od.Harvest, ids = ids, add = add }); else { Mv(ids, x, z); e = null; } if (e != null) { px = e.x; pz = e.z; rs = e.U ? e.d.r : e.d.bw / 2f; } Ping(px, pz, c, rs); Sfx.Play("ord"); Sfx.Unit(S.P[me].nat, us[0].k, c == CB ? 'a' : 'o');
        }
        /// <summary>A left click: does what is being aimed, or selects.</summary>
        public void Click(Vector2 m, bool shift, bool dbl)
        {
            if (act != null) { if (V.Pick(m, 0, out var x, out var z)) Do(x, z, shift, At(m)); return; } var e = At(m); if (e != null && e.pl == me) { if (dbl && e.U) sel = S.units.Where(u => u.pl == me && u.k == e.k && OnScreen(u)).Select(u => u.id).ToList(); else if (shift && e.U) { if (!sel.Remove(e.id)) { sel.RemoveAll(i => !S.Get(i).U); sel.Add(e.id); } } else { sel.Clear(); sel.Add(e.id); } Sfx.Play("sel"); if (e.U) Sfx.Unit(S.P[me].nat, e.k, 's'); } else if (e != null) { sel.Clear(); sel.Add(e.id); Sfx.Play("click"); } else if (!shift) sel.Clear();
        }
        bool OnScreen(Ent u) { var q = V.Proj(u.x, 0, u.z); return q.x > 0 && q.y > 0 && q.x < Screen.width && q.y < Screen.height; }
        public void Do(float x, float z, bool shift, Ent e)
        {
            var ids = Ids(Units()); var P = S.P[me]; switch (act)
            {
                case "build": if (P.money < P.B[actArg].cost) { Tell(T("nomoney"), 2); Sfx.Say("nomoney"); Sfx.Play("no"); return; } if (!Go(new Order { k = Od.Build, ids = ids, s = actArg, x = x, z = z, add = shift, b = rot })) { Tell(T("noplace"), 2); Sfx.Say("noplace"); Sfx.Play("no"); return; } if (!shift) act = null; break;
                case "amove": if (e != null && S.Foe(e.pl, me)) Go(new Order { k = Od.Attack, ids = ids, a = e.id, add = shift }); else Go(new Order { k = Od.Move, ids = ids, x = x, z = z, f = true, add = shift, pace = Pace }); Ping(x, z, CB); Sfx.Play("ord"); if (ids.Length > 0) Sfx.Unit(S.P[me].nat, S.Get(ids[0]).k, 'a'); act = null; break; case "guard": { var w = e != null && S.Ally(e.pl, me) ? e : null; Go(new Order { k = Od.Defend, ids = ids, x = w != null ? w.x : x, z = w != null ? w.z : z, a = w != null ? w.id : 0, add = shift }); Ping(w != null ? w.x : x, w != null ? w.z : z, new Color(.35f, .75f, 1), w != null ? (w.U ? w.d.r : w.d.bw / 2f) : 0); Sfx.Play("ord"); if (ids.Length > 0) Sfx.Unit(S.P[me].nat, S.Get(ids[0]).k, 'o'); act = null; break; }
                case "sw": if (Go(new Order { k = Od.Super, a = actT, x = x, z = z })) act = null; else Sfx.Play("no"); break; case "unload": Go(new Order { k = Od.Unload, a = actT, x = x, z = z }); Ping(x, z, new Color(.4f, .8f, 1)); Sfx.Play("ord"); act = null; break;
                case "ability": if (Go(new Order { k = Od.Ability, s = actArg, x = x, z = z })) act = null; else { Tell(T(!S.HasHq(me) ? "nohq" : S.CanAim(me, Sim.PwOf(P, actArg).ty, x, z) ? "nopw" : "nosee"), 2); Sfx.Play("no"); } break;
            }
        }
        static readonly Color COk = new Color(.22f, 1, .2f), CR = new Color(1, .06f, .03f);
        void Aim()
        {
            // how far the selected artillery reaches
            if (sel.Count > 0 && sel.Count <= 6 && S != null && me >= 0) foreach (int id in sel) { var u = S.Get(id); if (u != null && u.U && u.pl == me && u.d.w != null && u.d.w.fx == Fx.Arc) { V.Ring(u.x, u.z, u.d.w.rg * 2.27f, new Color(1, .8f, .3f), .35f); break; } }
            if (me >= 0 && S != null) foreach (int id in sel) { var u = S.Get(id); if (u == null || !u.U || u.pl != me || u.ord.k != O.Guard) continue; V.Ring(u.ord.x, u.ord.z, Sim.Watch(u.d) * 2.27f, new Color(.35f, .75f, 1), .4f); break; }
            if (me >= 0 && S != null) foreach (int id in sel) { var u = S.Get(id); if (u == null || !u.U || u.pl != me || !u.d.jams && u.k != "radar" && u.k != "cdrone") continue; bool on = !u.d.emit || S.Emit(u); V.Ring(u.x, u.z, (u.d.jams ? Sim.JamR : u.k == "radar" ? 44 : 36) * 2.27f, u.d.jams ? new Color(.8f, .45f, 1) : new Color(.4f, .95f, .8f), on ? .35f : .1f); break; }
            V.ghost = null; if (act == null || held && act != "build") { if (act == null) return; } Vector2 m = held ? new Vector2(Screen.width * .56f, Screen.height * .55f) : (Vector2)Input.mousePosition; if (!V.Pick(m, 0, out var x, out var z)) return; var P = S.P[me];
            if (act == "build")
            {
                // hold the button and pull: the front turns to where the mouse goes
                if (drag && !held) { if (V.Pick(dragA, 0, out ancX, out ancZ)) { float ux = x - ancX, uz = z - ancZ; if (ux * ux + uz * uz > 9) { rot = Mathf.RoundToInt(Mathf.Atan2(ux, uz) / (Mathf.PI / 2)) & 3; turned = true; } x = ancX; z = ancZ; } }
                var d = P.B[actArg]; int r = actArg == "idock" ? 0 : rot; float w = (r & 1) == 0 ? d.bw : d.bh, h2 = (r & 1) == 0 ? d.bh : d.bw, bx = Mathf.Round(x - w / 2f) + w / 2f, bz = Mathf.Round(z - h2 / 2f) + h2 / 2f; bool ok = S.CanPlace(actArg, me, x, z, r); V.ghost = d.m ?? actArg; V.gx = bx; V.gz = bz; V.gh = r * Mathf.PI / 2; if (actArg == "idock") V.gh = S.Dock((int)Mathf.Round(x - d.bw / 2f), (int)Mathf.Round(z - d.bh / 2f), d.bw, d.bh, out var dir) ? dir : 0; V.gfront = actArg == "idock" ? 0 : d.bh / 2f + 1;
                V.ghostOk = ok; V.Ring(bx, bz, Mathf.Max(d.bw, d.bh) * 1.5f, ok ? new Color(.3f, .95f, .25f) : new Color(1, .2f, .1f), .8f); if (d.drop) foreach (var p in S.piles) if (p.amt > 0 && S.Seen(me, p.x, p.z)) V.Ring(p.x, p.z, 8, new Color(1, .8f, .3f), .8f); if (d.gun != null) V.Ring(bx, bz, d.gun.rg * 2.27f, new Color(1, .8f, .3f), .5f); }
            else if (act == "sw") { bool ok = new Order { k = Od.Super, pl = me, a = actT, x = x, z = z }.May(S); V.Ring(x, z, 60 * P.nat.swR, ok ? COk : CR, .9f); if (!ok) V.Ring(x, z, 2.5f, CR, .9f); } else if (act == "ability") { var ty = Sim.PwOf(P, actArg).ty; bool ok = new Order { k = Od.Ability, pl = me, s = actArg, x = x, z = z }.May(S); V.Ring(x, z, Rad(ty) * 2.27f, ok ? COk : CR, ok ? .9f : .7f + .25f * Mathf.Sin(Time.unscaledTime * 10)); if (!ok) V.Ring(x, z, 2.5f, CR, .9f); } else if (act == "guard") { float wr = 0; foreach (var u in Units()) wr = Mathf.Max(wr, Sim.Watch(u.d)); V.Ring(x, z, wr * 2.27f, new Color(.35f, .75f, 1), .9f); V.Ring(x, z, 3, new Color(.35f, .75f, 1), .9f); } else if (act == "unload") V.Ring(x, z, 5, new Color(.4f, .8f, 1), .9f);
        }
        void Box(Vector2 a, Vector2 b, bool add) { var r = Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y)); var l = S.units.Where(u => { if (u.pl != me) return false; var q = V.Proj(u.x, u.y + .6f, u.z); return r.Contains(new Vector2(q.x, Screen.height - q.y)); }).ToList(); if (l.Any(u => u.d.w != null)) l = l.FindAll(u => u.d.w != null || u.d.hold > 0); if (!add) sel.Clear(); else sel.RemoveAll(i => !S.Get(i).U); foreach (var u in l) if (!sel.Contains(u.id)) sel.Add(u.id); if (l.Count > 0) { Sfx.Play("sel"); Sfx.Unit(S.P[me].nat, l[0].k, 's'); } }
        public void GoTo(float x, float z) { follow = 0; float k = 4 * Mathf.Min(1, V.dist / 40); V.tx = x + V.Near2.x * k; V.tz = z + V.Near2.y * k; Clamp(); } void Clamp() { V.tx = Mathf.Clamp(V.tx, 6, S.N - 6); V.tz = Mathf.Clamp(V.tz, 8, S.N); V.dist = Mathf.Clamp(V.dist, 8, 82); }
        /// <summary>The camera as it was at the start: north is up.</summary>
        public void StraightCam() { V.yaw = 0; V.tilt = 0; if (V.dist < 20) V.dist = 48; follow = 0; Clamp(); }
        /// <summary>The camera stays with this one until the player moves it.</summary>
        public int follow; public bool cover; public void SetCover(bool on) { cover = V.cover = on; Sfx.Play("click"); }
        public void Army() { sel = S.units.Where(u => u.pl == me && u.d.w != null && (!u.d.fly || u.d.hover)).Select(u => u.id).ToList(); Sfx.Play("sel"); if (sel.Count > 0) Sfx.Unit(S.P[me].nat, S.Get(sel[0]).k, 's'); } public void Home() { foreach (var b in S.blds) if (b.pl == me && !b.d.neutral) { GoTo(b.x, b.z); return; } }
        int doz;
        /// <summary>To the next vehicle that builds, one after the other. The ones without work come first.</summary>
        public void NextDozer()
        {
            var L = S.units.Where(u => u.pl == me && u.d.builder && u.hp > 0 && u.box == 0).OrderBy(u => u.id).ToList(); if (L.Count == 0) { Tell(T("nodoz"), 2); Sfx.Play("no"); return; }
            int i = L.FindIndex(u => u.id == doz); Ent d = null; if (i < 0) d = L.FirstOrDefault(u => u.ord.k == O.Idle) ?? L[0]; else d = L[(i + 1) % L.Count]; doz = d.id; sel.Clear(); sel.Add(d.id); act = null; GoTo(d.x, d.z); Sfx.Play("click");
        }
        public void UsePower(Pw a) { var P = S.P[me]; if (!S.HasHq(me)) { Tell(T("nohq"), 3); Sfx.Play("no"); act = null; return; } if (P.Cd(a.id) > 0) { Sfx.Play("no"); return; } if (!S.CanSpend(me, a.Cost)) { Tell(T("noammo"), 2); Sfx.Play("no"); return; } if (Data.Kinds[a.ty].self) { Go(new Order { k = Od.Ability, s = a.id }); return; } if (act == "ability" && actArg == a.id) { act = null; return; } act = "ability"; actArg = a.id; Tell(T("p_" + a.id) + ": " + T("aim")); Sfx.Play("click"); }
        public List<Pw> MyPowers() => S.P[me].nat.pw.Where(a => S.P[me].Ab(a.id) > 0).OrderBy(a => a.rank).ToList();
        void Controls(float dt)
        {
            Vector2 m = Input.mousePosition; bool over = H.Over(m), shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift), ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl); if (typing || H.Grabbing) { drag = false; hover = null; return; } if (mode == Mode.Play && net != null && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) { H.StartTyping(); return; } if (Input.GetKeyDown(KeyCode.Escape)) { if (mode == Mode.Pause) mode = Mode.Play; else if (mode == Mode.Play) { if (genOn) genOn = false; else if (act != null) act = null; else mode = Mode.Pause; } else if (mode == Mode.Menu) H.Esc(); } if (mode != Mode.Play) { drag = false; hover = null; return; }
            hover = over || drag ? null : At(m); float wh = Input.mouseScrollDelta.y; if (wh != 0 && !over) { V.dist *= Mathf.Exp(-wh * .11f); Clamp(); } if (Input.GetMouseButtonDown(2)) pan = m; bool alt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            // the wheel button pulls the land along; together with Alt it goes round the place in the middle
            if (Input.GetMouseButton(2)) { if (alt) { V.yaw += (m.x - pan.x) / Screen.width * 4.5f; V.tilt = Mathf.Clamp(V.tilt - (m.y - pan.y) / Screen.height * 1.6f, -.6f, .6f); } else { follow = 0; float k = V.dist * .65f / Screen.height, mx = -(m.x - pan.x) * k, mz = (m.y - pan.y) * k * 1.2f; V.tx += V.Side.x * mx + V.Near2.x * mz; V.tz += V.Side.y * mx + V.Near2.y * mz; } pan = m; Clamp(); }
            if (Keys.Held("turnl")) V.yaw -= dt * 1.5f; if (Keys.Held("turnr")) V.yaw += dt * 1.5f; if (V.yaw > Mathf.PI) V.yaw -= 2 * Mathf.PI; if (V.yaw < -Mathf.PI) V.yaw += 2 * Mathf.PI; if (Keys.Down("view0")) StraightCam(); if (Keys.Down("cover")) { SetCover(!cover); }
            if (Keys.Down("follow")) { if (follow != 0) follow = 0; else { var fu = sel.Select(q => S.Get(q)).FirstOrDefault(u => u != null && u.U) ?? hover; if (fu != null && fu.U) { follow = fu.id; if (V.dist > 24) V.dist = 16; Tell(T("following") + fu.d.n); } else Tell(T("nofollow")); } }
            if (follow != 0) { var fu = S.Get(follow); if (fu == null || fu.hp <= 0 || me >= 0 && !S.Ally(fu.pl, me) && !S.Sees(me, fu)) follow = 0; else if (V.rec.TryGetValue(fu.id, out var fr)) { float a = 1 - Mathf.Exp(-dt * 7); V.tx += (fr.x - V.tx) * a; V.tz += (fr.z - V.tz) * a; Clamp(); } }
            float dx = 0, dz = 0; if (Keys.Held("left")) dx--; if (Keys.Held("right")) dx++; if (Keys.Held("up")) dz--; if (Keys.Held("down")) dz++; if (!drag && Application.isFocused && !Input.GetMouseButton(2) && m.x > -2 && m.y > -2 && m.x < Screen.width + 2 && m.y < Screen.height + 2) { const float g = 6; if (m.x < g) dx = -1; if (m.x > Screen.width - g) dx = 1; if (m.y < g) dz = 1; if (m.y > Screen.height - g) dz = -1; } if (dx != 0 || dz != 0) { follow = 0; float k = dt * Mathf.Max(14, V.dist) * .95f * PlayerPrefs.GetFloat("scroll", 1); V.tx += (V.Side.x * dx + V.Near2.x * dz) * k; V.tz += (V.Side.y * dx + V.Near2.y * dz) * k; Clamp(); }
            if (show != null) { ReplayKeys(m, over); return; } if (Input.GetMouseButtonDown(0) && !over && (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))) { if (V.Pick(m, 0, out var px, out var pz)) Go(new Order { k = Od.Ping, x = px, z = pz }); return; } if (Input.GetMouseButtonDown(0) && !over) { dragA = m; drag = true; turned = false; } if (drag && Input.GetMouseButtonUp(0)) { drag = false; if (act == "build" && turned) { turned = false; Do(ancX, ancZ, shift, null); } else if (Vector2.Distance(m, dragA) > 8 && act == null) Box(dragA, m, shift); else { bool dbl = Time.unscaledTime - lastClick < .32f && Vector2.Distance(m, lastPos) < 12; lastClick = Time.unscaledTime; lastPos = m; Click(m, shift, dbl); } } if (Input.GetMouseButtonDown(1) && !over) { if (act != null) act = null; else Order(m, shift); }
            for (int i = 1; i <= 9; i++) if (Input.GetKeyDown(KeyCode.Alpha0 + i)) { if (ctrl) { groups[i] = new List<int>(sel); Sfx.Play("click"); } else if (groups.TryGetValue(i, out var g)) { sel = g.Where(q => S.Get(q) != null).ToList(); if (Time.unscaledTime - lastGroup < .35f && sel.Count > 0) { var u = S.Get(sel[0]); GoTo(u.x, u.z); } lastGroup = Time.unscaledTime; } } if (ctrl) return;
            if (net == null && Keys.Down("save")) { Quick(); return; } if (net == null && Keys.Down("load")) { Scan(); var q = saves.Find(a => a.ok); if (q != null) LoadGame(q.path); else Sfx.Play("no"); return; } if (Keys.Down("alarm")) { if (hasAl) GoTo(alX, alZ); else Home(); } if (Keys.Down("home")) Home(); if (Keys.Down("army")) Army(); if (Keys.Down("ranks")) { genOn = !genOn; Sfx.Play("click"); } if (Keys.Down("dozer")) NextDozer(); if (Keys.Down("super")) UseSuper(); var pw = MyPowers(); for (int i = 0; i < pw.Count && i < 10; i++) if (shift == i > 4 && Keys.Down("pw" + (i % 5 + 1))) UsePower(pw[i]); H.Pressed();
        }
    }
}

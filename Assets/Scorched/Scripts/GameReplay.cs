using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Scorched
{
    /// <summary>Replays: every battle is written down while it is fought, and can be watched afterwards from every side.</summary>
    public partial class Game
    {
        /// <summary>The battle that is being written down, and the one that is being watched.</summary>
        public Replay rec, show; public bool halt; public int seek = -1; readonly List<(int t, byte[] b, int at, int mk)> keep = new List<(int, byte[], int, int)>(); public class RepFile { public string path; public Replay r; public bool ok; } public List<RepFile> reps; bool mute => demo || me < 0;
        static string RepFolder => Path.Combine(Application.persistentDataPath, "replays"); public Replay Rec => net != null && net.S == S && net.S != null ? net.rec : rec;
        /// <summary>Puts the battle on the disk, at its end or when the player leaves it. The last twenty are kept.</summary>
        public void Keep(bool over = false)
        {
            var r = Rec; if (r == null || show != null || S == null || demo || r.end > 0 || S.tick < 15 * 60 || me < 0) return; try
            {
                r.end = S.tick; r.me = me; r.res = over ? won ? 1 : 2 : S.winner < 0 ? 0 : S.P[me].team == S.winner ? 1 : 2; r.version = Application.version; r.when = DateTime.Now; Directory.CreateDirectory(RepFolder); string f = Path.Combine(RepFolder, r.when.ToString("yyyyMMdd-HHmmss") + ".replay"); File.WriteAllBytes(f, r.Save()); foreach (var o in Directory.GetFiles(RepFolder, "*.replay").OrderByDescending(q => q).Skip(20)) File.Delete(o);
            }
            catch (Exception e) { Debug.LogWarning("replay: " + e.Message); }
        }
        public void ScanReps() { reps = new List<RepFile>(); try { if (Directory.Exists(RepFolder)) foreach (var p in Directory.GetFiles(RepFolder, "*.replay").OrderByDescending(q => q)) try { var r = Replay.Load(File.ReadAllBytes(p), Application.version, true, out bool ok); if (r != null) reps.Add(new RepFile { path = p, r = r, ok = ok }); } catch (Exception) { } } catch (Exception) { } }
        public void ForgetRep(RepFile f) { try { File.Delete(f.path); } catch (Exception) { } ScanReps(); }
        public bool Watch(string path) { try { var r = Replay.Load(File.ReadAllBytes(path), Application.version, false, out bool ok); if (r == null || !ok) { Tell(T("oldrep"), 2); return false; } Watch(r); return true; } catch (Exception e) { Debug.LogWarning("replay: " + e.Message); Tell(T("oldrep"), 2); return false; } }
        public void Watch(Replay r)
        {
            rec = null; show = r; halt = false; seek = -1; keep.Clear(); S = r.Start(ai); me = Mathf.Clamp(r.me, 0, S.P.Length - 1); Show(false); Look(); sel.Clear(); mode = Mode.Play; wasLow = false; Sfx.Play("good");
        }
        /// <summary>Looks at the battle with the eyes of one side, or of nobody: then everything is seen.</summary>
        public void Side(int p) { me = p; V.me = p; foreach (var r in V.rec.Values) if (r.e != null && !r.e.U) r.seen = p < 0 || S.Ally(r.e.pl, p) || S.Seen(p, r.e.x, r.e.z); sel.Clear(); act = null; genOn = false; wasLow = true; Sfx.Play("click"); }
        /// <summary>One step of the battle that is watched. False: it is over.</summary>
        bool Watched()
        {
            if (S.tick >= show.end) return false; if (S.tick % 900 == 0 && !keep.Exists(q => q.t == S.tick)) { keep.Add((S.tick, Snap.Save(S, ai), show.at, show.mk)); keep.Sort((a, b) => a.t.CompareTo(b.t)); }
            var o = S; show.Feed(ref S, ai); if (o != S) V.S = S; S.Step(); foreach (var a in ai) a.Step(); return true;
        }
        /// <summary>Jumps to another moment: from the nearest copy before it, then as fast as it goes.</summary>
        public void Seek(int t)
        {
            t = Mathf.Clamp(t, 0, show.end); var k = keep.LastOrDefault(q => q.t <= t); if (k.b != null && (t < S.tick || k.t > S.tick)) { float x = V.tx, z = V.tz, d = V.dist; S = Snap.Load(k.b, out var a); ai.Clear(); ai.AddRange(a); show.at = k.at; show.mk = k.mk; float sp = speed; Show(false); speed = sp; V.tx = x; V.tz = z; V.dist = d; } seek = t;
        }
        void Seeking() { var w = System.Diagnostics.Stopwatch.StartNew(); while (S.tick < seek && w.ElapsedMilliseconds < (held ? 2000 : 28)) { if (!Watched()) break; S.ev.Clear(); } if (S.tick >= seek || S.tick >= show.end) { seek = -1; acc = 0; } }
        void ReplayKeys(Vector2 m, bool over)
        {
            if (Keys.Down("alarm")) { halt = !halt; Sfx.Play("click"); } if (Input.GetMouseButtonDown(0) && !over) { var e = At(m); sel.Clear(); if (e != null) sel.Add(e.id); } drag = false;
        }
        // ---- training
        public bool training;
        public void Train()
        {
            int na = slots[0].nat < 0 || slots[0].nat == 5 ? 4 : slots[0].nat; var p = new Plan { seed = 77, map = "basin", money = 12000, mode = 2, sup = false, seats = new[] { new Seat { nat = Data.Nats[na].id, team = 0, human = true, spot = 0 }, new Seat { nat = Data.Nats[na == 2 ? 0 : 2].id, team = 1, spot = 1 } } };
            rec = null; show = null; training = true; mode = Mode.Play; S = p.Make(ai); me = 0; var F = S.P[1]; foreach (var u in S.units.Where(q => q.pl == 1).ToList()) S.Kill(u, null, false, 0); foreach (var b in S.blds) if (b.pl == 1) { b.hp = b.mhp = b.mhp * (b.k == "ihq" ? .35f : 1); } float dx = S.N / 2f - F.sx, dz = S.N / 2f - F.sz, l = Mathf.Sqrt(dx * dx + dz * dz); for (int i = 0; i < 5; i++) { float x = F.sx + dx / l * 11 + (i - 2) * dz / l * 2.2f, z = F.sz + dz / l * 11 - (i - 2) * dx / l * 2.2f; if (S.Free(x, z)) S.AddU(i == 4 ? "irocket" : "conscript", 1, x, z); } S.ev.Clear(); Show(false); Look(); sel.Clear(); H.Lesson(0); Sfx.Play("good"); wasLow = false;
        }
        public void Group(int i) => groups[i] = new List<int>(sel); public int Grouped(int i) => groups.TryGetValue(i, out var g) ? g.Count(q => S.Get(q) != null) : 0;
        public void Point(float x, float z, float s) { V.Ring(x, z, s * (1 + .12f * Mathf.Sin(Time.unscaledTime * 5)), new Color(1, .82f, .3f), .95f); }
    }
}

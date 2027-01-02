using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Scorched
{
    /// <summary>Films a shot from a text file, picture by picture: -autotest film -film shot.txt [-still 0.5,2]. Sounds go to sound.txt with their time.</summary>
    public partial class AutoTest
    {
        IEnumerator Film()
        {
            var inv = CultureInfo.InvariantCulture; float F(string s) => float.Parse(s, inv); var name = new Dictionary<string, Ent>(); var keys = new List<float[]>(); var todo = new List<(float t, string[] a)>(); float dur = 3, pre = 0, skip = 0, slow = 1; string follow = null; float fx = 0, fz = 0; Sim S = null; bool ais = false; var grow = new List<(string n, float a, float b)>();
            List<int> Ids(string s) { var l = new List<int>(); foreach (var q in s.Split(',')) { if (q.EndsWith("*")) { foreach (var kv in name) if (kv.Key.StartsWith(q.Substring(0, q.Length - 1)) && S.Get(kv.Value.id) != null) l.Add(kv.Value.id); } else if (q.StartsWith("@")) { int pl = int.Parse(q.Substring(1)); foreach (var u in S.units) if (u.pl == pl && u.d.w != null) l.Add(u.id); } else if (name.TryGetValue(q, out var e) && S.Get(e.id) != null) l.Add(e.id); } return l; }
            void Do(string[] a)
            {
                switch (a[0])
                {
                    case "move": foreach (var i in Ids(a[1])) { var e = S.Get(i); S.Move(e.pl, new[] { i }, a.Length > 4 ? e.x + F(a[2]) : F(a[2]), a.Length > 4 ? e.z + F(a[3]) : F(a[3])); } break;
                    case "group": { var l = Ids(a[1]); if (l.Count > 0) S.Move(S.Get(l[0]).pl, l, F(a[2]), F(a[3]), false, false, true); } break;
                    case "amove": foreach (var g0 in Ids(a[1]).GroupBy(i => S.Get(i).pl)) S.Move(g0.Key, g0.ToList(), F(a[2]), F(a[3]), true); break;
                    case "attack": { var l = Ids(a[1]); var t = Ids(a[2]); for (int i = 0; i < l.Count && t.Count > 0; i++) S.Attack(S.Get(l[i]).pl, new[] { l[i] }, t[i % t.Count]); } break;
                    case "stop": foreach (var i in Ids(a[1])) S.Stop(S.Get(i).pl, new[] { i }); break;
                    case "power": { int pl = int.Parse(a[1]); var P = S.P[pl]; P.rank = 5; P.pts = 30; P.ammo = 60000; var w = P.nat.pw.First(q => q.id == a[2]); for (int i = P.Ab(a[2]); i < w.lv; i++) S.Learn(pl, a[2]); P.cds[a[2]] = 0; Debug.Log($"[Film] power {a[2]}: {S.Ability(pl, a[2], F(a[3]), F(a[4]))}"); } break;
                    case "super": { int pl = int.Parse(a[1]); var b = name[a[2]]; b.sw = 0; S.P[pl].ammo = 60000; S.P[pl].low = false; Debug.Log($"[Film] super: {S.Super(pl, b.id, F(a[3]), F(a[4]))}"); } break;
                    case "kill": foreach (var i in Ids(a[1])) S.Kill(S.Get(i), null); break;
                    case "boom": g.V.Boom(F(a[1]), F(a[2]), F(a[3])); break;
                    case "hp": foreach (var i in Ids(a[1])) { var e = S.Get(i); e.hp = e.mhp * F(a[2]); } break;
                    case "slow": slow = F(a[1]); break;
                    case "log": foreach (var u in S.units.Where(u => a.Length < 2 || u.pl.ToString() == a[1])) Debug.Log($"[Film] {u.k} {u.pl} {u.x:0} {u.z:0}"); break;
                }
            }
            void Eyes0() { foreach (var p in S.P) p.ammo = Mathf.Max(p.ammo, 60000); foreach (var p in S.P) for (int i = 0; i < p.seen.Length; i++) p.seen[i] = 1; for (int i = 0; i < S.P.Length; i++) S.zones.Add(new Zone { k = "scan", x = S.N / 2f, z = S.N / 2f, r = 400, t = 9999, pl = i }); }
            foreach (var raw in File.ReadAllLines(Arg("-film", "shot.txt")))
            {
                var a = raw.Split('#')[0].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries); if (a.Length == 0) continue;
                switch (a[0])
                {
                    case "map": { Set(a[1], a.Skip(3).Where(q => q != "ai").Select((q, i) => (i == 0 && !a.Contains("ai") ? 9 : 2, int.Parse(q.Split(':')[0]), int.Parse(q.Split(':')[1]))).ToArray()); for (int i = 0; i < 16; i++) { g.slots[i].spot = i; g.slots[i].color = -1; } ais = a.Contains("ai"); g.set.sky = int.Parse(a[2]); g.StartBattle(5); g.set.sky = 0; if (!ais) g.ai.Clear(); S = g.S; Eyes0(); g.sel.Clear(); Hud.Off = true; View.Film = true; foreach (var p in S.P) Debug.Log($"[Film] player {p.nat.id} at {p.sx:0} {p.sz:0}"); } break;
                    case "neutral": foreach (var b in S.blds.Where(b => b.d.neutral).ToList()) if (a.Length < 4 || (b.x - F(a[1])) * (b.x - F(a[1])) + (b.z - F(a[2])) * (b.z - F(a[2])) < F(a[3]) * F(a[3])) S.Kill(b, null, true); S.ev.Clear(); break;
                    case "props": S.props.RemoveAll(p => (p.x - F(a[1])) * (p.x - F(a[1])) + (p.z - F(a[2])) * (p.z - F(a[2])) < F(a[3]) * F(a[3])); break;
                    case "u": case "row":
                        {   // u NAME KIND PLAYER X Z ANGLE [LIFE]    row NAME KIND PLAYER X Z ANGLE COUNT DX DZ [LIFE]
                            int n = a[0] == "row" ? int.Parse(a[7]) : 1; float hp = a[0] == "row" ? a.Length > 10 ? F(a[10]) : 1 : a.Length > 7 ? F(a[7]) : 1;
                            for (int i = 0; i < n; i++) { var u = S.AddU(a[2], int.Parse(a[3]), F(a[4]) + (n > 1 ? F(a[8]) * i : 0), F(a[5]) + (n > 1 ? F(a[9]) * i : 0)); u.h = F(a[6]) * Mathf.Deg2Rad; /* th counts from the front of the vehicle: 0 is straight ahead */ u.px = u.x; u.pz = u.z; if (u.d.hover) u.y = u.d.alt; u.mhp *= hp; u.hp = u.mhp; name[a[0] == "row" ? a[1] + i : a[1]] = u; }
                        }
                        break;
                    case "b":
                        {   // b NAME KIND PLAYER X Z [PROGRESS] : the nearest free place
                            Ent e = null; int pl = int.Parse(a[3]); for (int r = 0; r < 500 && e == null; r++) { float q = r * .7f, d = r * .06f, x = F(a[4]) + Mathf.Sin(q) * d, z = F(a[5]) + Mathf.Cos(q) * d; if (S.CanPlace(a[2], pl, x, z)) e = S.AddB(a[2], pl, x, z, true); }
                            if (e == null) { Debug.Log("[Film] no place for " + a[2]); break; } if (a.Length > 6) e.prog = F(a[6]); name[a[1]] = e; Debug.Log($"[Film] {a[1]} at {e.x:0.0} {e.z:0.0}");
                        }
                        break;
                    case "rank": S.P[int.Parse(a[1])].rank = 5; break;
                    case "skip": skip = F(a[1]); break;
                    case "pre": pre = F(a[1]); break;
                    case "at": todo.Add((F(a[1]), a.Skip(2).ToArray())); break;
                    case "follow": follow = a[1]; break;
                    case "cam": keys.Add(a.Skip(1).Select(F).ToArray()); break; // cam T X Z DISTANCE TURN TILT
                    case "grow": grow.Add((a[1], F(a[2]), F(a[3]))); break;
                    case "film": dur = F(a[1]); break;
                    default: throw new Exception("film: " + raw);
                }
            }
            if (skip > 0) { var me = ais ? null : new AI(S, 0, 300); Skip(skip, null); foreach (var p in S.P) Debug.Log($"[Film] {p.nat.id}: {S.units.Count(u => u.pl >= 0 && S.P[u.pl] == p)} units"); }
            float end = pre + dur; var snd = new StringBuilder(); float now = 0; Sfx.Tap = (k, v, p) => { snd.AppendLine(string.Format(inv, "{0:0.000} {1} {2:0.000} {3:0.00}", now - pre, k, v, p)); };
            void Save() => File.WriteAllText(Path.Combine(dir, "sound.txt"), snd.ToString()); var st = Arg("-still", ""); var stills = st == "" ? null : st.Split(',').Select(F).ToList(); const float dt = 1 / 30f; int sub = 1, frame = 0, tick = 0; Time.captureDeltaTime = dt; yield return null; var tex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); todo = todo.OrderBy(q => q.t).ToList();
            void Cam(float t)
            {
                if (keys.Count == 0) return; int i = 0; while (i < keys.Count - 2 && t > keys[i + 1][0]) i++; var b = keys[i]; var c = keys[Mathf.Min(i + 1, keys.Count - 1)]; var p0 = keys[Mathf.Max(0, i - 1)]; var p3 = keys[Mathf.Min(keys.Count - 1, i + 2)]; float w = c[0] - b[0], f = w < .001f ? 0 : Mathf.Clamp01((t - b[0]) / w);
                float V(int q) { if (w < .001f) return b[q]; float m0 = i == 0 ? (c[q] - b[q]) : (c[q] - p0[q]) / (c[0] - p0[0]) * w, m1 = i >= keys.Count - 2 ? (c[q] - b[q]) : (p3[q] - b[q]) / (p3[0] - b[0]) * w, f2 = f * f, f3 = f2 * f; return (2 * f3 - 3 * f2 + 1) * b[q] + (f3 - 2 * f2 + f) * m0 + (-2 * f3 + 3 * f2) * c[q] + (f3 - f2) * m1; }
                if (follow != null && name.TryGetValue(follow, out var e)) { if (g.V.rec.TryGetValue(e.id, out var r) && S.Get(e.id) != null) { fx = r.x; fz = r.z; } if (!e.U || fx == 0) { fx = e.x; fz = e.z; } }
                g.V.tx = fx + V(1); g.V.tz = fz + V(2); g.V.dist = V(3); g.V.yaw = V(4) * Mathf.Deg2Rad; g.V.tilt = V(5) * Mathf.Deg2Rad;
            }
            while (now < end - .001f)
            {
                while (todo.Count > 0 && todo[0].t <= now - pre + .0001f) { Do(todo[0].a); todo.RemoveAt(0); }
                float ft = now - pre; bool want = ft >= -.0001f && (stills == null || stills.Count > 0 && ft >= stills[0] - .0001f); Cam(Mathf.Max(0, ft)); Art.Mute = !want; if (want) { yield return null; g.V.Draw(true); } foreach (var q in grow) { var e = name[q.n]; e.prog = Mathf.Lerp(q.a, q.b, Mathf.Clamp01(ft / dur)); e.hp = e.mhp; } g.Tick(dt * slow); now += dt;
                if (want)
                {
                    yield return new WaitForEndOfFrame(); tex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); tex.Apply(); File.WriteAllBytes(Path.Combine(dir, stills == null ? $"f{frame:0000}.jpg" : $"s{ft:00.00}.jpg"), tex.EncodeToJPG(stills == null ? 96 : 88)); frame++; if (stills != null) { stills.RemoveAt(0); if (stills.Count == 0) break; } if (frame % 10 == 1) Debug.Log($"[Film] picture {frame}, {Time.realtimeSinceStartup:0} s, {S.units.Count} units");
                    if (frame % 6 == 1) { var l = Sfx.I.Loops(); snd.AppendLine(string.Format(inv, "{0:0.000} = {1}", ft, string.Join(" ", l.Select(q => q.ToString("0.000", inv))))); }
                }
                else if (++tick % 30 == 0) yield return null;
            }
            Save(); Sfx.Tap = null; Art.Mute = true; g.V.Draw(false); _ = sub;
        }
    }
}

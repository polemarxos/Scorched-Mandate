using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Scorched
{
    public partial class AutoTest
    {
        void Look(int pl) { g.me = pl; g.V.me = pl; g.sel.Clear(); g.act = null; }
        /// <summary>Who is invisible and who finds him, powers without a headquarters, and the button for the vehicles that build.</summary>
        IEnumerator Veiled()
        {
            {
                Set("basin", (9, 3, 0), (2, 0, 1)); g.StartBattle(5); g.ai.Clear(); var S = g.S; Is("drones: " + S.P[0].U["falcon"].n, S.P[0].U["falcon"].veil && S.P[0].U["recon"].veil && S.P[0].U["hive"].veil); Is("stealth planes: F-35, J-20, not the others", S.P[1].U["jet"].veil && !S.P[0].U["jet"].veil);
                float x = 44, z = 100; var fa = S.AddU("falcon", 0, x - 5, z); var rc = S.AddU("recon", 0, x + 5, z - 3); var ra = S.AddU("radar", 0, x, z + 4); var tk = S.AddU("mauler", 0, x + 5, z + 5); ra.h = 2.5f; foreach (var u in new[] { fa, rc }) { u.y = u.d.alt; } var eye = S.AddU("mauler", 1, x - 1, z - 7); eye.mhp = eye.hp = 1e6f; tk.mhp = tk.hp = 1e6f; eye.emp = 1e9f; tk.emp = 1e9f; fa.mhp = fa.hp = 1e6f;
                yield return Run(2.5f); Is("a radar that stands is invisible", S.Hidden(ra) && !S.Sees(1, ra)); Is("a drone is invisible, also from close by", !S.Sees(1, fa) && !S.Sees(1, rc)); Is("a tank is not", S.Sees(1, tk)); Is("the owner sees everything", S.Sees(0, ra) && S.Sees(0, fa));
                g.V.dist = 34; g.GoTo(x, z - 2); yield return Shot("veil_own"); g.V.dist = 20; g.GoTo(x, z + 1); yield return Shot("veil_near"); Look(1); g.V.dist = 34; g.GoTo(x, z - 2); yield return Run(.2f); yield return Shot("veil_enemy"); Look(0);
                S.Move(0, new[] { ra.id }, x + 12, z + 12, false); yield return Run(1.2f); Is("a radar that drives is seen", S.Sees(1, ra)); S.Move(0, new[] { ra.id }, ra.x, ra.z, false); yield return Run(3.5f); Is("and is gone when it stops", !S.Sees(1, ra));
                var er = S.AddU("radar", 1, x, z - 12); er.byHand = true; yield return Run(1.2f); Is("another radar finds them", S.Sees(1, ra) && S.Sees(1, fa) && S.Sees(1, rc)); Is("and both radars see each other", S.Sees(0, er)); Look(1); g.GoTo(x, z - 2); yield return Shot("veil_found"); Look(0); er.roff = true; yield return Run(1.6f); Is("switched off it finds nothing", !S.Sees(1, fa)); S.Kill(er, null, true);
                var dr = S.AddU("recon", 1, x, z - 14); dr.y = dr.d.alt; yield return Run(1.2f); Is("a reconnaissance drone finds them too", S.Sees(1, ra) && S.Sees(1, fa)); S.Kill(dr, null, true); yield return Run(1.5f);
                var jet = S.AddU("jet", 1, x, z); jet.air = 1; jet.y = 9; S.Kill(ra, null, true); foreach (var b in S.blds.Where(b => b.k == "iflak").ToList()) S.Kill(b, null, true); foreach (var u in new[] { rc }) S.Kill(u, null, true); S.Step(); jet.air = 1; jet.spot = -9; Is("a stealth plane in the air is invisible", S.Hidden(jet) && !S.Sees(0, jet)); jet.air = 0; Is("on the runway it is not", !S.Hidden(jet));
            }
            {
                // the plane as its owner sees it, and a strike by planes nobody sees
                Set("basin", (9, 0, 0), (2, 3, 1)); g.StartBattle(5); g.ai.Clear(); Reveal(); var S = g.S; var P = S.P[0]; var af = S.AddB("iair", 0, P.sx + 16, P.sz + 4, true) ?? S.AddB("iair", 0, P.sx, P.sz - 20, true); var j = S.AddU("jet", 0, 0, 0); S.PadT(j, af); S.Move(0, new[] { j.id }, 70, 90, false); for (int i = 0; i < 40 && !(S.Hidden(j) && j.y > 6); i++) yield return Run(.25f); g.V.dist = 26; g.GoTo(j.x, j.z + 3); yield return Shot("veil_jet"); Is("its owner sees the plane", S.Sees(0, j));
                P.rank = 5; foreach (var a in P.nat.pw) P.ab[a.id] = a.lv; Is("with a headquarters", S.Ability(0, "airstrike", 80, 96)); yield return Run(2.2f); g.V.dist = 44; g.GoTo(80, 96); yield return Shot("veil_strike"); foreach (var a in P.nat.pw) P.cds[a.id] = 0;
                // aiming: green where it works, red where it does not
                g.UsePower(P.nat.pw.First(a => a.id == "airborne")); var o = new Order { k = Od.Ability, pl = 0, s = "airborne", x = 82, z = 96 }; Is("aim: free ground", o.May(S)); var rock = S.props.First(p => p.k == "rock" && p.x > 20 && p.z > 20 && p.x < S.N - 20 && p.z < S.N - 20); o.x = rock.x; o.z = rock.z; Is("aim: not on a rock", !o.May(S)); g.V.dist = 44; g.GoTo(82, 92); yield return Shot("aim_ok", 2); g.GoTo(rock.x - 1, rock.z - 3); yield return Shot("aim_no", 2); g.act = null;
                foreach (var b in S.blds.Where(b => b.pl == 0 && b.k == "ihq").ToList()) S.Kill(b, null); Is("without headquarters no power", !S.HasHq(0) && P.nat.pw.All(a => !S.Ability(0, a.id, 80, 96))); g.UsePower(P.nat.pw[0]); Is("and no aiming", g.act == null); g.GoTo(P.sx, P.sz); yield return Run(.5f); yield return Shot("no_hq"); var hq = S.AddB("ihq", 0, P.sx, P.sz, true); Is("rebuilt: powers again", hq != null && S.Ability(0, "airstrike", 80, 96));
                S.AddU("dozer", 0, 60, 100); S.AddU("dozer", 0, 100, 60); var seen = new HashSet<int>(); int n = S.units.Count(u => u.pl == 0 && u.d.builder); for (int i = 0; i < n; i++) { g.NextDozer(); seen.Add(g.sel[0]); var d = S.Get(g.sel[0]); Is("the camera is at the dozer", Mathf.Abs(g.V.tx - d.x) < 8 && Mathf.Abs(g.V.tz - d.z) < 12); } Is(n + " presses, " + n + " vehicles", seen.Count == n); yield return Shot("next_dozer");
            }
        }
        /// <summary>Vehicles on the steepest places.</summary>
        IEnumerator Slope()
        {
            foreach (var m in new[] { "basin", "river" })
            {
                Set(m, Enumerable.Range(0, MapDef.Of(m).Players).Select(i => (i == 0 ? 9 : 2, i == 0 ? 4 : i % 7, i % 2)).ToArray()); g.StartBattle(5); g.ai.Clear(); Reveal(); var S = g.S; var L = new List<(float s, float x, float z, float a)>(); for (int x = 14; x < S.N - 14; x += 2) for (int z = 14; z < S.N - 14; z += 2) { float gx = g.V.Height(x + 2, z) - g.V.Height(x - 2, z), gz = g.V.Height(x, z + 2) - g.V.Height(x, z - 2); bool ok = true; for (int i = -5; i <= 5 && ok; i++) for (int j = -5; j <= 5; j++) if (S.block[(z + j) * S.N + x + i] != 0) { ok = false; break; } if (ok) L.Add((Mathf.Sqrt(gx * gx + gz * gz), x, z, Mathf.Atan2(gx, gz))); }
                L = L.OrderByDescending(q => q.s).ToList(); var got = new List<(float s, float x, float z, float a)>(); foreach (var q in L) if (got.All(o => Mathf.Abs(o.x - q.x) + Mathf.Abs(o.z - q.z) > 30)) { got.Add(q); if (got.Count == 3) break; } int n = 0; string[] ks = { "mauler", "aegis", "siege", "apc", "radar", "flaktrack", "irocket" };
                foreach (var q in got) { int i = 0; foreach (var k in ks) { var u = S.AddU(k, 0, q.x - 7 + i % 4 * 5, q.z - 3 + i / 4 * 7); u.h = u.th = q.a + (i - 3) * .5f; i++; } g.V.dist = 26; g.GoTo(q.x, q.z - 2); yield return Run(.4f); yield return Shot("slope_" + m + n++); Debug.Log("[Test] steepness " + q.s / 4); }
            }
        }
        /// <summary>Villages with all that stands in them, the camera close to the ground and turned, and what the radars cover.</summary>
        IEnumerator Lively()
        {
            foreach (var m in new[] { "basin", "river", "ice6", "fronts6" })
            {
                Set(m, Enumerable.Range(0, MapDef.Of(m).Players).Select(i => (i == 0 ? 9 : 2, i % 7, i % 2)).ToArray()); g.StartBattle(5); g.ai.Clear(); Reveal(); var S = g.S; var h = S.blds.Where(b => b.d.neutral && b.k != "derrick").OrderByDescending(b => S.blds.Count(q => q.d.neutral && q.k != "derrick" && Mathf.Abs(q.x - b.x) + Mathf.Abs(q.z - b.z) < 24)).First(); int fx = Mathf.RoundToInt(Mathf.Sin(h.Hd)), fz = Mathf.RoundToInt(Mathf.Cos(h.Hd)); float X = h.x + fx * 6, Z = h.z + fz * 6;
                g.V.dist = 46; g.GoTo(X, Z); yield return Run(.3f); yield return Shot("live_" + m); g.V.dist = 13; g.GoTo(X, Z); g.V.yaw = .7f; yield return Shot("near_" + m); g.V.yaw = 3.6f; g.V.dist = 22; yield return Shot("back_" + m);
                if (m != "basin") { g.StraightCam(); continue; }
                var t = S.AddU("mauler", 0, X - 9, Z); var t2 = S.AddU("apc", 0, X - 9, Z + 4); g.sel = new List<int> { t.id }; S.Move(0, new[] { t.id, t2.id }, X + 30, Z + 4, false); g.V.dist = 11; g.V.yaw = 1.2f; g.follow = t.id; for (int i = 0; i < 20; i++) { yield return Run(.15f); var r = g.V.rec[t.id]; g.V.tx = r.x; g.V.tz = r.z; } yield return Shot("follow"); g.V.dist = 30; yield return Run(2); g.V.tx = t.x; g.V.tz = t.z; yield return Shot("crushed"); g.StraightCam(); Is("the camera is straight again", g.V.yaw == 0 && g.V.tilt == 0);
                foreach (float y in new[] { 0f, 1f, 2.5f, -2f }) foreach (float d in new[] { 8f, 20f, 60f }) { g.V.yaw = y; g.V.dist = d; g.V.tx = 80; g.V.tz = 80; g.V.Place(); bool all = true; for (int i = 0; i < 25; i++) { var sp = new Vector2(Screen.width * (.04f + .23f * (i % 5)), Screen.height * (.04f + .23f * (i / 5))); if (g.V.Pick(sp, 0, out var px, out var pz) && !g.V.On(px, pz, 0)) all = false; } Is($"all that is in the picture is drawn, turned {y}, {d} m away", all); } g.StraightCam();
            }
            {
                Set("basin", (9, 4, 0), (2, 3, 1)); g.StartBattle(5); g.ai.Clear(); var S = g.S; var P = S.P[0]; var ra = S.AddU("radar", 0, 52, 104); S.AddU("recon", 0, 84, 96).y = 13; S.AddB("iflak", 0, P.sx - 12, P.sz - 12, true); g.SetCover(true); yield return Run(1.5f); g.V.dist = 78; g.GoTo(60, 104); yield return Shot("cover"); int n = g.V.cov.Count(v => v > 128); Is("the radars cover something", n > 500); ra.byHand = true; ra.roff = true; yield return Run(1); yield return Shot("cover_off"); Is("less with the radar off", g.V.cov.Count(v => v > 128) < n); g.SetCover(false);
            }
        }
        IEnumerator RoadsOf()
        {
            foreach (var m in new[] { "basin", "cross", "fronts6", "river", "great8", "ice6" })
            {
                Set(m, Enumerable.Range(0, MapDef.Of(m).Players).Select(i => (i == 0 ? 9 : 2, i % 7, i % 2)).ToArray()); g.StartBattle(5); g.ai.Clear(); Reveal(); var S = g.S; float c = S.N / 2f; g.V.dist = 72; g.GoTo(c, c); yield return Run(.4f); yield return Shot("road_" + m); var h = S.blds.Where(b => b.d.neutral && b.k != "derrick").OrderByDescending(b => S.blds.Count(q => q.d.neutral && q.k != "derrick" && Mathf.Abs(q.x - b.x) + Mathf.Abs(q.z - b.z) < 24)).FirstOrDefault(); if (h != null) { g.V.dist = 46; g.GoTo(h.x, h.z); yield return Shot("village_" + m); } if (S.map.Farms.Count > 0) { var f = S.map.Farms[0]; g.V.dist = 40; g.GoTo(f.x, f.z); yield return Shot("field_" + m); }
            }
        }
    }
}

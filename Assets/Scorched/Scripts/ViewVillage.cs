using System.Collections.Generic;
using UnityEngine;

namespace Scorched
{
    /// <summary>
    /// What makes a village a village: yards with fences, parked cars, a well, poles with wires along the roads, and a tractor in the field.
    /// Only for the eye. Vehicles drive it flat and explosions take it away, soldiers and rules know nothing of it.
    /// </summary>
    public partial class View
    {
        class Thing { public string k; public float x, z, h, rx, rz, gy, s = 1, t = -1, dir, w, l; public int c, next = -1, tint; public bool gone, burnt; }
        readonly List<Thing> things = new List<Thing>(); readonly Dictionary<int, List<int>> thingAt = new Dictionary<int, List<int>>();
        void Village()
        {
            things.Clear(); thingAt.Clear(); int N = S.N; var R = new System.Random(S.map.id.Length * 31 + N); float Rn() => (float)R.NextDouble(); var th = S.map.theme; string wall = th == Theme.Desert ? "swall" : "fence";
            Thing Put(string k, float x, float z, float h, float road, float room, float gap, float w, float l)
            {
                if (x < 3 || z < 3 || x > N - 3 || z > N - 3) return null; int c = (int)z * N + (int)x; if (S.block[c] != 0 || S.water[c] || S.map.RoadD(x, z) < road || S.map.RoomD(x, z) < room) return null;
                foreach (var p in S.P) if ((p.sx - x) * (p.sx - x) + (p.sz - z) * (p.sz - z) < 20 * 20) return null; if (gap > 0) foreach (var o in things) if ((o.x - x) * (o.x - x) + (o.z - z) * (o.z - z) < gap * gap) return null; foreach (var p in S.props) if (p.k == "tree" && (p.x - x) * (p.x - x) + (p.z - z) * (p.z - z) < 1.4f) return null;
                var t = new Thing { k = k, x = x, z = z, h = h, w = w, l = l, c = c }; things.Add(t); return t;
            }
            int n = 0; foreach (var b in S.blds)
            {
                if (!b.d.neutral || b.k == "derrick") continue; n++; float h = b.Hd, fx = Mathf.Sin(h), fz = Mathf.Cos(h), sx = Mathf.Cos(h), sz = -Mathf.Sin(h); Vector2 At2(float a, float q) => new Vector2(b.x + sx * a + fx * q, b.z + sz * a + fz * q);
                if (b.k != "tower" && Rn() < .78f)
                {
                    string k = th == Theme.Green && Rn() < .5f ? "picket" : wall; for (int i = 0; i < 4; i++) { if (Rn() < .1f) continue; var p = At2(-2.85f + i * 1.9f, -3.9f); Put(k, p.x, p.y, h, 3.1f, .7f, 1.3f, 1, .2f); } foreach (int sd in new[] { -1, 1 }) for (int i = 0; i < 3; i++) { if (Rn() < .1f) continue; var p = At2(sd * 3.8f, -2.95f + i * 1.9f); Put(k, p.x, p.y, h + Mathf.PI / 2, 3.1f, .7f, 1.3f, 1, .2f); }
                }
                // a car at the edge of the road, in front of the house
                if (Rn() < .72f) { float a = (Rn() - .5f) * 5; for (float q = 3; q < 15; q += .4f) { var p = At2(a, q); if (S.map.RoadD(p.x, p.y) > 3.5f) continue; string k = "car" + R.Next(th == Theme.Desert ? 1 : 0, 4); Put(k, p.x - fx * .2f, p.y - fz * .2f, h + Mathf.PI / 2 * (Rn() < .5f ? 1 : -1) + (Rn() - .5f) * .12f, 2.9f, 1.3f, 4.2f, .85f, 2); break; } }
                else if (Rn() < .5f) { var p = At2(3.1f * (Rn() < .5f ? 1 : -1), 1); Put("car" + R.Next(0, 4), p.x, p.y, h + (Rn() - .5f) * .3f, 3.2f, .6f, 2.2f, .85f, 2); }
                if (n % 4 == 1) { var p = At2(Rn() < .5f ? 5.6f : -5.6f, 1.5f); Put("well", p.x, p.y, h, 3.4f, 1.6f, 2, .8f, .8f); }
            }
            foreach (var f in S.map.Farms) { float c = Mathf.Cos(f.a), s = Mathf.Sin(f.a); Vector2 In(float a, float b) => new Vector2(f.x + a * c - b * s, f.z + a * s + b * c); if (Rn() < .55f) { var p = In((Rn() - .5f) * f.w * .5f, (Rn() - .5f) * f.l * .6f); Put("tractor", p.x, p.y, -f.a + (Rn() < .5f ? 0 : Mathf.PI), 3, 1.4f, 2, .9f, 1.7f); } if (th != Theme.Snow) for (int i = 0; i < 3; i++) { var p = In((Rn() - .5f) * f.w * .8f, (Rn() - .5f) * f.l * .9f); Put("bale", p.x, p.y, Rn() * 6.3f, 3, 1, 2.2f, .6f, .6f); } }
            // poles with wires: always twelve metres from one to the next
            foreach (var w in S.map.Ways)
            {
                var p = new List<Vector2>(); for (int i = 0; i + 1 < w.p.Length; i += 2) { var a = new Vector2(w.p[i], w.p[i + 1]); int i1 = Mathf.Min(w.p.Length - 2, i + 2), i0 = Mathf.Max(0, i - 2); var d = new Vector2(w.p[i1] - w.p[i0], w.p[i1 + 1] - w.p[i0 + 1]).normalized; p.Add(a + new Vector2(-d.y, d.x) * 3.5f); } if (p.Count < 8) continue;
                int last = -1; Vector2 at = p[0]; bool first = true; for (int i = 0; i + 1 < p.Count; i++)
                {
                    Vector2 a = p[i], e = p[i + 1] - a; if (first) { first = false; at = a; last = Pole(a); continue; } while (true) { /* where this piece leaves the circle of twelve metres */ var q = a - at; float A = e.sqrMagnitude, B = Vector2.Dot(q, e), C = q.sqrMagnitude - 144, D = B * B - A * C; if (A < 1e-4f || D < 0) break; float t = (-B + Mathf.Sqrt(D)) / A; if (t < 0 || t > 1 || q.sqrMagnitude > 145) break; at = a + e * t; int m = Pole(at); if (m >= 0 && last >= 0) things[last].next = m; last = m; }
                }
            }
            int Pole(Vector2 q) { var t = Put("upole", q.x, q.y, 0, 2.9f, .8f, 2, .15f, .15f); return t == null ? -1 : things.Count - 1; }
            for (int i = 0; i < things.Count; i++) { var t = things[i]; if (t.k == "upole") { var o = t.next >= 0 ? things[t.next] : things.Find(q => q.next == i); if (o != null) t.h = Mathf.Atan2(o.x - t.x, o.z - t.z); } if (t.w > .5f && t.l > .5f) t.gy = Lay(t.x, t.z, t.h, t.l, t.w, out t.rx, out t.rz); int c = ((int)t.z >> 2) * 1024 + ((int)t.x >> 2); if (!thingAt.TryGetValue(c, out var l)) thingAt[c] = l = new List<int>(); l.Add(i); }
        }
        void Things(float dt)
        {
            foreach (var t in things)
            {
                if (t.gone) continue; if (t.t >= 0) t.t += dt; if (!On(t.x, t.z, t.k == "upole" ? 8 : 2)) continue; if (S.bown[t.c] != 0) { t.gone = true; continue; } var o = L(-1); bool flat = t.w > .5f && t.l > .5f; if (flat) { o.stiff = true; o.gy = t.gy; o.rx = t.rx; o.rz = t.rz; } if (t.burnt) { o.burn = .95f; o.fire = Mathf.Max(0, 1 - t.t / 12); } if (t.k[0] == 'c' && t.t >= 0) { o.sy = .55f; if (!t.burnt) o.burn = .25f; }
                if (t.k == "upole") { o.stiff = true; if (t.t >= 0) { float a = Mathf.Min(1, t.t * t.t * 1.3f) * 1.5f, q = t.dir - t.h; o.rx = -a * Mathf.Cos(q); o.rz = -a * Mathf.Sin(q); } Art.Draw(t.k, t.x, -.05f, t.z, t.h, o); if (t.next >= 0 && t.t < 0) { var b = things[t.next]; if (b.t < 0 && !b.gone) { float dx = b.x - t.x, dz = b.z - t.z, ga = Height(t.x, t.z), gb = Height(b.x, b.z); var w = L(-1); w.stiff = true; w.gy = (ga + gb) / 2 / .66f /* so high up the land counts less */; w.rx = -Mathf.Atan2(gb - ga, 12); Art.Draw("uwire", (t.x + b.x) / 2, 5.7f, (t.z + b.z) / 2, Mathf.Atan2(dx, dz), w); } } continue; }
                Art.Draw(t.k, t.x, 0, t.z, t.h, o); if (t.burnt && t.t < 10 && Rnd(0, 1) < dt * 5) Smoke(t.x, .9f, t.z, .8f, true);
            }
        }
        /// <summary>A vehicle drives over it.</summary>
        void Crush(Ent u, (float w, float l) B)
        {
            int cx = (int)u.x >> 2, cz = (int)u.z >> 2; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) if (thingAt.TryGetValue((cz + j) * 1024 + cx + i, out var l)) foreach (int n in l)
                        { var t = things[n]; if (t.gone || t.t >= 0 || Sim.Overlap(u.x, u.z, u.h, B, t.x, t.z, t.h, (Mathf.Max(.15f, t.w), Mathf.Max(.15f, t.l)), out _, out _) <= .05f) continue; Break(t, u.h); }
        }
        void Break(Thing t, float dir)
        {
            bool v = Ok(t.x, t.z); if (t.k == "upole") { t.t = 0; t.dir = dir; if (v) Spark(t.x, 5, t.z, 9, 3, C(1.5f, 2.2f, 4)); return; } if (t.k[0] == 'c') { t.t = 0; if (v) { Spark(t.x, .8f, t.z, 12, 4); Dust(t.x, t.z, 3, .6f); Chunks(t.x, t.z, 3, .4f); } return; }
            t.gone = true; if (v) { Dust(t.x, t.z, 3, .7f); Chunks(t.x, t.z, t.k == "swall" || t.k == "well" ? 8 : 3, .5f); }
        }
        /// <summary>An explosion near it.</summary>
        void Blow(float x, float z, float r) { foreach (var t in things) { if (t.gone) continue; float d = (t.x - x) * (t.x - x) + (t.z - z) * (t.z - z); if (d > r * r) continue; if (t.k[0] == 'c') { if (t.t < 0) Break(t, 0); if (!t.burnt) { t.burnt = true; t.t = 0; } } else if (t.k == "upole") { if (d < 2) t.gone = true; else if (t.t < 0) Break(t, Mathf.Atan2(t.x - x, t.z - z)); } else Break(t, 0); } }
    }
}

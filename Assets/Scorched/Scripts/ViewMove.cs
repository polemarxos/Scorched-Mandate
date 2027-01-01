using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Scorched
{
    /// <summary>How soldiers and vehicles move: only the picture, the rules know nothing about it.</summary>
    public partial class View
    {
        // ---- soldiers
        /// <summary>From one movement into the next without a jump: the last frame fades into the new one.</summary>
        static Vector4 Blend(Rec r, float clip, float frame, float dt)
        {
            if (r.clip != clip) { r.from = r.frame; r.mix = r.clip < 0 ? 0 : 1; r.clip = clip; } r.mix = Mathf.Max(0, r.mix - dt / .16f); r.frame = clip + frame; float k = 1 - r.mix; return new Vector4(r.from, r.frame, k * k * (3 - 2 * k), 1);
        }
        static bool Tube(string k) => k == "irocket";
        /// <summary>What a soldier is doing right now, as a frame of his skeleton.</summary>
        void Man(Ent u, Rec r, ref Art.Look o, float dt)
        {
            bool mv = u.mv > .4f; r.shot += dt; r.still = mv ? 0 : r.still + dt; r.aim = u.tg != 0 || r.shot < .4f ? 1.4f : Mathf.Max(0, r.aim - dt); r.knee = false;
            if (u.para > 0) { o.mv = Blend(r, Clip.Hang, Mathf.Repeat(T * .32f + u.id * .37f, 1) * 16, dt); return; }
            if (mv) { bool run = u.mv > 1.5f; r.w += u.mv * dt / (run ? 2f : 1f); o.mv = Blend(r, run ? Clip.Run : Clip.Walk, Mathf.Repeat(r.w, 1) * 16, dt); r.load = 0; return; }
            if (r.aim > 0)
            {
                bool tube = Tube(u.k); if (tube && r.load <= 0 && r.shot > .4f && r.shot < 1 && u.cd > 1) { r.load = Mathf.Min(2.2f, u.cd - .2f); r.loadT = 0; }
                if (r.load > 0) { r.loadT += dt; if (r.loadT < r.load) { o.mv = Blend(r, Clip.Load, r.loadT / r.load * 24, dt); return; } r.load = 0; }
                r.knee = !tube && r.still > .7f && u.id * 7 % 10 < 5; o.mv = Blend(r, r.knee ? Clip.Kneel : Clip.Fire, Mathf.Min(8, r.shot * (tube ? 13 : 28)), dt); return;
            }
            o.mv = Blend(r, Clip.Idle, Mathf.Repeat((T + u.id * 1.73f) / (6 + u.id % 5 * .9f), 1) * 32, dt);
        }

        // ---- vehicles
        /// <summary>Wheels and tracks turn as far as the vehicle has really gone, the body leans on its springs, the barrel slides back.</summary>
        /// <summary>How something stiff lies on the land: how high, how far it leans back and to its side. l and w are half its length and width.</summary>
        float Lay(float x, float z, float h, float l, float w, out float pitch, out float roll)
        {
            l *= .8f; w *= .85f; float s = Mathf.Sin(h), c = Mathf.Cos(h), f = Height(x + s * l, z + c * l), b = Height(x - s * l, z - c * l), ri = Height(x + c * w, z - s * w), le = Height(x - c * w, z + s * w);
            pitch = -Mathf.Atan2(f - b, 2 * l); roll = Mathf.Atan2(ri - le, 2 * w); return Mathf.Max((f + b + ri + le) / 4, Height(x, z) - .10f);
        }
        void Lay(ref Art.Look o, string k, float x, float z, float h) { var d = Data.Unit(k.Split('_')[0]); if (d == null) return; var B = d.ar == Ar.Inf ? (w: .4f, l: .8f) : (w: Sim.Body(d).w, l: Sim.Body(d).l); o.gy = Lay(x, z, h, B.l, B.w, out float p, out float r); o.rx += p; o.rz += r; }
        void Drive(Ent u, Rec r, float x, float z, float dt, ref Art.Look o)
        {
            if (dt <= 0) { o.mv = new Vector4(r.rl, r.rr, r.st, Back(u, r)); o.rx = r.pt + r.gp; o.rz = r.lt + r.gr; o.gy = r.gy; return; }
            float fw = 0, dh = 0; if (r.driven == Time.frameCount - 1) { fw = Mathf.Clamp((x - r.ox) * Mathf.Sin(r.h) + (z - r.oz) * Mathf.Cos(r.h), -3, 3); dh = Sim.Wrap(r.h - r.oh); } r.driven = Time.frameCount; r.ox = x; r.oz = z; r.oh = r.h;
            float w = u.d.r * .62f; r.rl += fw + dh * w; r.rr += fw - dh * w; float v0 = r.v; r.v += (fw / dt - r.v) * Mathf.Min(1, dt * 5); float acc = Mathf.Clamp((r.v - v0) / dt, -9, 9), tw = dh / dt, big = u.d.sup ? .35f : 1, soft = u.d.crush ? 1 : 1.35f;
            r.st += (Mathf.Clamp(Mathf.Atan(2.6f * tw / Mathf.Max(1.2f, Mathf.Abs(r.v))), -.55f, .55f) - r.st) * Mathf.Min(1, dt * 7); r.shot += dt; if (r.kick >= 1) { r.pv -= .95f * Mathf.Cos(r.th) * big; r.lv += .8f * Mathf.Sin(r.th) * big; }
            float bump = Mathf.Clamp01(Mathf.Abs(r.v) / 4) * big * soft, along = r.rl * .55f + u.id * 13; float tp = Mathf.Clamp(-acc * .009f, -.05f, .05f) * big * soft + (Mathf.PerlinNoise(along, .3f) - .5f) * .035f * bump, tl = Mathf.Clamp(r.v * tw * .010f, -.045f, .045f) * big * soft + (Mathf.PerlinNoise(along, 7.7f) - .5f) * .030f * bump;
            for (float left = Mathf.Min(dt, .2f); left > 0; left -= .02f) { float q = Mathf.Min(.02f, left); r.pv += ((tp - r.pt) * 110 - r.pv * 9) * q; r.pt += r.pv * q; r.lv += ((tl - r.lt) * 110 - r.lv * 9) * q; r.lt += r.lv * q; }
            o.rx = Mathf.Clamp(r.pt, -.09f, .09f) + r.gp; o.rz = Mathf.Clamp(r.lt, -.09f, .09f) + r.gr; o.gy = r.gy; o.mv = new Vector4(r.rl, r.rr, r.st, Back(u, r));
        }
        /// <summary>How far the barrel is back now: it jumps and creeps home.</summary>
        static float Back(Ent u, Rec r) { float t = r.shot, m = u.d.w != null && u.d.w.gun ? .75f : u.d.w != null && u.d.w.fx == Fx.Shell ? .42f : .10f; if (u.d.sup) m *= 1.6f; float len = m > .3f ? .75f : .12f; return t < .045f ? m * t / .045f : t < len ? m * Mathf.Pow(1 - (t - .045f) / (len - .045f), 1.7f) : 0; }

        // ---- the fallen and what flies off
        struct Hit { public float x, z, s, t; } readonly List<Hit> hits = new List<Hit>();
        /// <summary>Where a soldier is thrown by the last explosion next to him.</summary>
        bool Thrown(float x, float z, out float vx, out float vz, out float vy)
        {
            vx = vz = vy = 0; for (int i = hits.Count - 1; i >= 0; i--) { var h = hits[i]; if (T - h.t > .25f) { hits.RemoveRange(0, i + 1); break; } float dx = x - h.x, dz = z - h.z, d = Mathf.Sqrt(dx * dx + dz * dz); if (d > 1.5f + h.s * 3) continue; float a = d < .2f ? Rnd(0, 6.28f) : Mathf.Atan2(dx, dz) + Rnd(-.4f, .4f), k = Mathf.Lerp(1, .4f, d / (1.5f + h.s * 3)) * Mathf.Min(1.5f, .7f + h.s * .4f); vx = Mathf.Sin(a) * 6 * k; vz = Mathf.Cos(a) * 6 * k; vy = Rnd(4.5f, 7) * k; return true; } return false;
        }
        void Fallen(ref Wreck w, float dt, float sink)
        {
            if (w.vy != 0 || w.y > 0) { w.vy -= 16 * dt; w.y += w.vy * dt; w.x += w.vx * dt; w.z += w.vz * dt; if (w.y <= 0) { w.y = 0; w.vy = 0; w.vx = w.vz = 0; Dust(w.x, w.z, 2, .6f); } } if (!On(w.x, w.z, 3)) return;
            var o = L(w.pl); float f = Mathf.Min(13, w.t * (w.thrown ? 15 : 19)); o.mv = new Vector4(0, Clip.Die + w.clip * 14 + f, 1, 1); if (w.y < .5f) Lay(ref o, w.k, w.x, w.z, w.h); Art.Draw(w.k, w.x, w.y - sink * .5f, w.z, w.h, o);
        }
        /// <summary>The turret of a tank that blew up: it turns over in the air and stays where it lands.</summary>
        void Turret(ref Wreck w, float dt, float sink)
        {
            if (w.vy != 0 || w.y > .02f) { w.vy -= 15 * dt; w.y += w.vy * dt; w.x += w.vx * dt; w.z += w.vz * dt; w.h += dt * 1.4f * w.d; if (Rnd(0, 1) < dt * 40) Smoke(w.x, w.y + .6f, w.z, .55f, true); if (Rnd(0, 1) < dt * 26) Fire(w.x, w.y + .5f, w.z, .6f); if (w.y <= 0) { w.y = 0; w.vy = 0; w.vx = w.vz = 0; Dust(w.x, w.z, 9, 1.5f); Shake(.06f * Near(w.x, w.z)); } else w.v = Mathf.Min(1, w.t / w.rz); }
            if (!On(w.x, w.z, 5)) return; var o = L(w.pl); o.only = 2; o.th = w.th; o.burn = 1; o.fire = Mathf.Max(0, 1 - w.t / 14); o.rx = Mathf.Lerp(0, w.th3 < .5f ? 2.95f : .22f, w.v); o.rz = .12f * w.d * w.v; if (w.y <= 0) Lay(ref o, w.k, w.x, w.z, w.h); Art.Draw(w.k, w.x, w.y + Mathf.Lerp(.85f, w.th3 < .5f ? .62f : .10f, w.v) - sink, w.z, w.h, o);
        }

        // ---- smoke behind missiles
        class Trail { public readonly List<Vector3> p = new List<Vector3>(); public readonly List<float> t = new List<float>(), at = new List<float>(); public float w, life, run; public Color c; public bool live; }
        readonly Dictionary<object, Trail> trails = new Dictionary<object, Trail>(); readonly List<Trail> loose = new List<Trail>(); readonly List<object> done = new List<object>(); Mesh tm; const int TQ = 24000; readonly Vector3[] tv = new Vector3[TQ]; readonly Color[] tc = new Color[TQ]; readonly Vector4[] tu = new Vector4[TQ]; readonly List<int> ti = new List<int>();
        void Trace(object key, Vector3 P, float w, float life, Color c)
        {
            if (!trails.TryGetValue(key, out var r)) trails[key] = r = new Trail { w = w, life = life, c = c }; r.live = true; int n = r.p.Count; float d = n > 0 ? Vector3.Distance(r.p[n - 1], P) : 9; if (n > 1 && Vector3.Distance(r.p[n - 2], P) < .7f) { r.at[n - 1] += Vector3.Distance(r.p[n - 1], P); r.p[n - 1] = P; r.t[n - 1] = 0; return; } r.run += n > 0 ? d : 0; r.p.Add(P); r.t.Add(0); r.at.Add(r.run); if (n > 150) { r.p.RemoveAt(0); r.t.RemoveAt(0); r.at.RemoveAt(0); }
        }
        void StepTrails(float dt)
        {
            foreach (var k in trails) if (!k.Value.live) { loose.Add(k.Value); done.Add(k.Key); } else k.Value.live = false; foreach (var k in done) trails.Remove(k); done.Clear(); if (trails.Count + loose.Count == 0) return; ti.Clear(); int n = 0; var eye = cam.transform.position;
            void One(Trail r)
            {
                int m = 0; while (m < r.t.Count && r.t[m] + dt > r.life) m++; if (m > 0) { r.p.RemoveRange(0, m); r.t.RemoveRange(0, m); r.at.RemoveRange(0, m); } int q = r.p.Count; for (int i = 0; i < q; i++) { r.t[i] += dt; var P = r.p[i]; P.x += .35f * dt; P.y += .22f * dt; r.p[i] = P; } if (q < 2) return;
                for (int i = 0; i < q; i++) { if (n + 2 > TQ) return; var P = r.p[i]; var d = r.p[Mathf.Min(q - 1, i + 1)] - r.p[Mathf.Max(0, i - 1)]; var o = Art.W(P.x, P.y, P.z); var D = new Vector3(d.x, d.y, -d.z); var side = Vector3.Cross(D, eye - o); if (side.sqrMagnitude < 1e-6f) side = Vector3.right; side.Normalize(); if (side.y < 0) side = -side; float a = r.t[i] / r.life, w = r.w * (.30f + 1.55f * Mathf.Sqrt(a)); tv[n] = o - side * w; tv[n + 1] = o + side * w; tc[n] = tc[n + 1] = r.c; tu[n] = new Vector4(r.at[i], 1, a, w); tu[n + 1] = new Vector4(r.at[i], -1, a, w); if (i > 0) { ti.Add(n - 2); ti.Add(n - 1); ti.Add(n + 1); ti.Add(n - 2); ti.Add(n + 1); ti.Add(n); } n += 2; }
            }
            foreach (var r in trails.Values) One(r); for (int i = loose.Count - 1; i >= 0; i--) { One(loose[i]); if (loose[i].p.Count < 2) loose.RemoveAt(i); }
            if (!tm) { tm = new Mesh { name = "trails", indexFormat = IndexFormat.UInt32 }; tm.MarkDynamic(); } tm.Clear(); if (n == 0 || ti.Count == 0) return; tm.SetVertices(tv, 0, n); tm.SetColors(tc, 0, n); tm.SetUVs(0, tu, 0, n); tm.SetTriangles(ti, 0, false); tm.bounds = new Bounds(new Vector3(S.N / 2f, 0, -S.N / 2f), Vector3.one * 900); if (!Art.Mute) Graphics.DrawMesh(tm, Matrix4x4.identity, Art.Trail, 0, cam, 0, null, false, false);
        }

        // ---- building sites
        /// <summary>Scaffolding around a building that goes up, with men and sparks on it.</summary>
        void Scaffold(Ent b, float pr, float top, float dt)
        {
            const float U = 1.6f, V = 1.45f; float w = b.d.bw * .5f + .25f, h = b.d.bh * .5f + .25f, now = Mathf.Min(top, .5f + pr * top), a0 = b.Hd; int rows = Mathf.Clamp(Mathf.CeilToInt(now / V + .4f), 1, 5), nx = Mathf.Max(1, Mathf.RoundToInt(2 * w / U)), nz = Mathf.Max(1, Mathf.RoundToInt(2 * h / U)); float up = Mathf.Clamp01(pr * 14);
            for (int j = 0; j < rows; j++) { float f = 1; if (j > 0 && now + V * .4f < j * V || j > (1 - pr) * 45 - .4f || pr < .015f) continue; void Put(float X, float Z, float r, float s) { var q = At(b, X, Z); var o = L(-1); o.s = s * f; Art.Draw("scaffold", q.x, j * V, q.y, a0 + r, o); } for (int i = 0; i < nx; i++) { float X = -w + (i + .5f) * 2 * w / nx, s = 2 * w / nx / U; Put(X, -h, Mathf.PI, s); if (Mathf.Abs(X) > 1.2f || j > 1) Put(X, h, 0, s); } for (int i = 0; i < nz; i++) { float Z = -h + (i + .5f) * 2 * h / nz, s = 2 * h / nz / U; Put(-w, Z, -Mathf.PI / 2, s); Put(w, Z, Mathf.PI / 2, s); } }
            if (Rnd(0, 1) < dt * 5) { bool side = Rnd(0, 1) < .5f; float X = side ? (Rnd(0, 1) < .5f ? -w : w) : Rnd(-w, w), Z = side ? Rnd(-h, h) : Rnd(0, 1) < .7f ? h : -h; var q = At(b, X, Z); Spark(q.x, now, q.y, 5, 2.2f, C(2.4f, 2.6f, 3.4f)); Add(Mk(2, q.x, now, q.y, .10f, .9f, .4f, C(2.2f, 2.8f, 4), 1)); }
            for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1, len = 2 * w - .8f, q = Mathf.Repeat(T * .55f + b.id * 1.3f + i * 3.7f, 2 * len), X = q < len ? q : 2 * len - q; var at = At(b, -w + .4f + X, h * s + .42f * s); var o = L(b.pl); o.mv = new Vector4(0, Clip.Walk + Mathf.Repeat(q / 1f, 1) * 16, 1, 1); if (up >= 1 && pr < .94f) Art.Draw("worker", at.x, 0, at.y, a0 + (q < len ? Mathf.PI / 2 : -Mathf.PI / 2), o); }
        }
    }
}

using System;
using System.Collections.Generic;

namespace Scorched
{
    /// <summary>Radar and everything around it: who transmits, who hears it, missiles that fly at a radar, jamming, and the missiles an air defence battery has left.</summary>
    public partial class Sim
    {
        /// <summary>Does it transmit right now? Only then it sees far, and only then a missile can fly at it.</summary>
        public bool Emit(Ent u) => u != null && u.U && u.hp > 0 && u.d.emit && !u.roff && u.emp <= t && u.box == 0;
        public bool Jamming(Ent u) => u.d.jams && u.emp <= t && (u.d.fly ? u.air != 0 : !u.roff);
        public const float JamR = 36, HearR = 120;
        /// <summary>How far somebody sees at this moment.</summary>
        public float Eye(Ent u) { float s = u.d.sight; if (!u.U || !u.d.emit) return s; if (!Emit(u)) return Math.Min(14, s); return u.jam > t ? Math.Max(14, s * .5f) : s; }
        /// <summary>How far the radar of this one reaches right now. 0 when it has none or is off.</summary>
        public float Scope(Ent q)
        {
            if (!q.U) return q.k == "iflak" && q.prog >= 1 && !Off(q) ? 32 : 0; if (!q.d.detect || q.emp > t || q.d.emit && !Emit(q)) return 0; float r = q.d.id == "radar" ? 44 : q.d.kind != null ? 36 : q.k == "recon" ? 30 : 34; return q.jam > t ? r * .5f : r;
        }
        /// <summary>How far away this one finds a drone, a radar that stands still or a stealth aircraft. Small drones only from half the distance.</summary>
        public float Radar(Ent q, Ent dr)
        {
            float r = Scope(q); if (r <= 0) return 0; if (!dr.d.drone && dr.d.fly) r *= .75f; return dr.k == "recon" && q.d.kind == null ? r * .5f : r;
        }
        /// <summary>Whoever carries missiles against radar hears every radar that transmits, far beyond what he sees.</summary>
        public bool Hears(int pl, Ent e) => pl >= 0 && Emit(e) && Foe(pl, e.pl) && (e.heard >> P[pl].team & 1) != 0;
        void Signals()
        {
            foreach (var e in units) if (e.d.emit) { e.heard = 0; if (!Emit(e)) continue; foreach (var q in units) { if (!Foe(q.pl, e.pl)) continue; if (q.d.w != null && q.d.w.arm && Hyp(q.x - e.x, q.z - e.z) < HearR) e.heard |= 1 << P[q.pl].team; if (q.d.jams && Jamming(q) && Hyp(q.x - e.x, q.z - e.z) < JamR) e.jam = t + .7f; } }
        }
        /// <summary>The nearest enemy radar that transmits.</summary>
        public Ent Listen(int pl, float x, float z, float r) { Ent b = null; foreach (var e in units) if (e.d.emit && Foe(pl, e.pl) && Emit(e)) { float d = Hyp(e.x - x, e.z - z) - e.d.r; if (e.d.jams) d *= .8f; if (d < r) { r = d; b = e; } } return b; }

        // ---- orders
        /// <summary>Radar on or off by hand. From then on nobody switches it but the player.</summary>
        public void RadarSwitch(int pl, IList<int> ids, bool on) { Pick(pl, ids); foreach (var u in us) if (u.d.emit) { u.byHand = true; u.roff = !on; u.warn = 0; } }
        public void RadarAuto(int pl, IList<int> ids, bool auto) { Pick(pl, ids); foreach (var u in us) if (u.d.emit) { u.byHand = !auto; if (auto) u.roff = false; u.warn = 0; } }
        /// <summary>Hold a place, or stay with somebody: fight what comes near, do not chase it far, and go back.</summary>
        public void Defend(int pl, IList<int> ids, float x, float z, int with = 0, bool add = false)
        {
            Pick(pl, ids); us.RemoveAll(u => u.d.w == null || u.id == with); us.Sort((a, b) => a.d.r.CompareTo(b.d.r)); var w = Get(with); if (w != null && !Ally(w.pl, pl)) { w = null; with = 0; } int i = 0; float R0 = w == null ? 0 : w.U ? w.d.r + 2 : Math.Max(w.d.bw, w.d.bh) / 2f + 3;
            foreach (var u in us)
            {
                float a = i * 2.4f, r = R0 + (us.Count > 1 ? 2.2f * (float)Math.Sqrt(i + (R0 > 0 ? 1 : 0)) : 0), X = Cl(x + Cos(a) * r, 2, N - 2), Z = Cl(z + Sin(a) * r, 2, N - 2); i++; if (!u.d.fly) { if (u.d.ship) Sail(ref X, ref Z); else if (!Free(X, Z)) for (float q = 1; q < 12 && !Free(X, Z); q += 1) for (int k = 0; k < 12; k++) if (Free(x + Cos(k * .524f) * (r + q), z + Sin(k * .524f) * (r + q))) { X = x + Cos(k * .524f) * (r + q); Z = z + Sin(k * .524f) * (r + q); break; } }
                Give(u, new Ord(O.Guard) { x = x, z = z, gx = X - x, gz = Z - z, t = with }, add);
            }
        }
        /// <summary>The middle of what is guarded. False when it is gone.</summary>
        bool Post(Ord o, out float x, out float z) { x = o.x; z = o.z; if (o.t == 0) return true; var e = Get(o.t); if (e == null || e.hp <= 0) return false; x = o.x = e.x; z = o.z = e.z; return true; }
        /// <summary>How far around the place something is attacked.</summary>
        public static float Watch(Def d) => d.w == null ? 0 : d.w.arm ? Math.Min(70, d.w.rg + 20) : d.fly ? 26 : d.w.min > 0 ? Math.Min(70, d.w.rg) : Math.Max(18, Math.Min(34, Math.Max(d.w.rg, d.w.rga) + 4));

        // ---- the battery and its missiles
        /// <summary>Every step for whoever has a radar or missiles that run out.</summary>
        void Set(Ent u)
        {
            var d = u.d; if (d.emit && !u.byHand)
            {
                if (u.warn > 0 && t >= u.warn) { u.warn = 0; if (!(d.icept > 0 && u.mag >= 1 && u.jam <= t && u.rel <= 0)) { u.roff = true; u.on = t + 7; ev.Add(new Ev { k = "radar", pl = u.pl, id = u.id, x = u.x, z = u.z }); } }
                if (u.roff && t > u.on) { bool come = false; foreach (var s in shots) if (s.w.arm && s.t == u.id) { come = true; break; } if (come) u.on = t + 2; else { u.roff = false; ev.Add(new Ev { k = "radar", pl = u.pl, id = u.id, x = u.x, z = u.z, b = true }); } }
            }
            if (d.mag <= 0) return; if (u.rel > 0) { u.rel -= DT; if (u.rel <= 0) { u.mag = d.mag; u.rel = 0; } return; } if (u.mag < 1) { u.rel = d.rel; ev.Add(new Ev { k = "empty2", pl = u.pl, id = u.id, x = u.x, z = u.z }); return; }
            if (u.mag < d.mag && t - u.shotT > 12) u.mag = Math.Min(d.mag, u.mag + d.mag / d.rel * .6f * DT);
        }
        /// <summary>Takes missiles for one target. False when none is left, the radar is off or it already guides as many as it can.</summary>
        bool Take(Ent u, int n, float busy)
        {
            if (u.d.mag <= 0) { if (u.ic2 > t) return false; u.ic2 = t + busy; return true; } if (!Emit(u) || u.rel > 0 || u.mag < 1) return false;
            if (busy > 0) { int k = -1; for (int i = 0; i < u.ch.Length; i++) if (u.ch[i] <= t) { k = i; break; } if (k < 0) return false; u.ch[k] = t + busy; } u.mag -= Math.Min(n, u.mag); u.shotT = t; return true;
        }
        /// <summary>Shoots down rockets and missiles that come near, missiles against radar first.</summary>
        void Guard(Ent u)
        {
            u.ic -= DT; if (u.ic > 0 || u.emp > t || u.d.emit && !Emit(u) || u.d.mag > 0 && (u.rel > 0 || u.mag < 1)) return; Shot b = null; float bv = 0; foreach (var q in shots) { if (!Foe(q.pl, u.pl) || !q.go || q.air || !q.w.Ice || q.tried > 1) continue; float d = Hyp(q.x - u.x, q.z - u.z); if (d > u.d.icept * (q.w.arm ? 1.6f : 1)) continue; float v = (q.w.arm ? 5000 : q.w.d) - d; if (b == null || v > bv) { bv = v; b = q; } }
            if (b == null) return; bool endless = u.d.mag <= 0; if (!endless) { if (!Take(u, b.w.arm ? 2 : 1, 1.7f)) return; } if (!u.d.sup && !Pay(u.pl, b.w.arm ? 40 : 12)) return;
            u.ic = endless ? .5f : .3f; b.tried++; float p = (b.w.arm ? b.w.slow ? .9f : .6f : endless ? 1 : .88f) * (u.jam > t ? .5f : 1); bool hit = R() < p; ev.Add(new Ev { k = hit ? "icept" : "imiss", x = b.x, z = b.z, ax = u.x, az = u.z, y = 4 }); if (hit) shots.Remove(b);
        }
        /// <summary>A loitering drone is slow: guns can hit it.</summary>
        void Swat(Ent u)
        {
            u.ic -= DT; if (u.ic > 0) return; u.ic = .3f; foreach (var s in shots) if (s.w.slow && s.go && Foe(s.pl, u.pl) && Hyp(s.x - u.x, s.z - u.z) < 20) { ev.Add(new Ev { k = "shot", fx = Fx.Flak, id = u.id, ax = u.x, az = u.z, x = s.x, z = s.z, air = true, pl = u.pl }); if (R() < .13f) { ev.Add(new Ev { k = "hit", s = "air", x = s.x, z = s.z, y = 6 }); shots.Remove(s); } return; }
        }

        // ---- the missile
        void Warn(Ent e) { if (e.warn <= 0) e.warn = t + .8f + R() * 1.6f; ev.Add(new Ev { k = "arm", pl = e.pl, id = e.id, x = e.x, z = e.z }); }
        /// <summary>Follows the radar while it transmits. When it goes silent the missile flies on to where it was, less exact the earlier that happened. The slow drone circles instead and waits.</summary>
        /// <returns>True when this step is already done.</returns>
        bool Seek(int i, Shot s, ref Ent e)
        {
            if (Emit(e)) { s.off = false; s.tx = e.x; s.tz = e.z; if (s.w.slow) s.life = Math.Max(0, s.life - DT); return false; }
            if (!s.w.slow) { if (!s.off) { s.off = true; float left = Hyp(s.tx - s.x, s.tz - s.z), a = R() * 6.283f, m = left * .24f * (.3f + .7f * R()); s.tx += Cos(a) * m; s.tz += Sin(a) * m; } e = null; return false; }
            s.life += DT; e = null; if (s.life > 24) { ev.Add(new Ev { k = "hit", s = "air", x = s.x, z = s.z, y = 7 }); shots.RemoveAt(i); return true; } if (tick % 5 == 0) { var q = Listen(s.pl, s.x, s.z, 50); if (q != null) { if (q.id != s.t) { s.t = q.id; Warn(q); } s.tx = q.x; s.tz = q.z; s.off = false; e = q; return false; } }
            if (!s.off) { s.off = true; s.cx = s.x + Sin(At(s.tx - s.x, s.tz - s.z)) * 9; s.cz = s.z + Cos(At(s.tx - s.x, s.tz - s.z)) * 9; } { float a = At(s.x - s.cx, s.z - s.cz), r = Hyp(s.x - s.cx, s.z - s.cz), v = s.w.v * DT; r += (9 - r) * .05f; a += v / Math.Max(3, r); float x = s.cx + Sin(a) * r, z = s.cz + Cos(a) * r; s.tx = x + (x - s.x) * 8; s.tz = z + (z - s.z) * 8; s.x = x; s.z = z; } return true;
        }
    }
}

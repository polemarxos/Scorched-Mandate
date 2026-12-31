using System;
using System.Collections.Generic;

namespace Scorched
{
    public partial class Sim
    {
        // ---- buildings
        void StepB(Ent b)
        {
            if (b.inside != null) Crew(b); if (b.pl < 0 || b.prog < 1 || b.emp > t || Off(b)) return; var p = P[b.pl]; if (b.d.sw != null && b.sw > 0) { b.sw -= DT; if (b.sw <= 0) ev.Add(new Ev { k = "swready", pl = b.pl, s = b.d.sw }); }
            if (b.auto && tick % 15 == 0) Buy(b); if (b.make.Count > 0) { var q = b.make[0]; q.p += DT / q.t; if (q.p >= 1) { b.make.RemoveAt(0); if (q.up) { p.ups[q.u] = 1; Power(); ev.Add(new Ev { k = "upgrade", pl = b.pl, s = q.u }); } else Made(b, q.u); } }
            if (b.d.icept > 0) Guard(b); if (b.d.gun != null) Gunner(b, b.d.gun);
        }
        /// <summary>A truck with bought ammunition comes from the edge of the map behind the base and drives to the depot. It can be shot on the way.</summary>
        void Arrive(Ent u)
        {
            var p = P[u.pl]; float a = At(p.sx - N / 2f, p.sz - N / 2f) + (R() - .5f) * .9f, x = p.sx, z = p.sz; int from = DepotOf(u.pl) is Ent b ? (int)b.z * N + (int)b.x : 0; for (float r = 14; r < N; r += 1) { float X = p.sx + Sin(a) * r, Z = p.sz + Cos(a) * r; if (X < 4 || Z < 4 || X > N - 4 || Z > N - 4) break; if (Free(X, Z)) { int c = (int)Z * N + (int)X; if (from > 0 && Field(x = p.sx, z = p.sz, c, false)[c] == ushort.MaxValue) continue; u.x = X; u.z = Z; } }
            u.px = u.x; u.pz = u.z; u.h = At(p.sx - u.x, p.sz - u.z); u.load = Real.Truck; SetOrd(u, new Ord(O.Deliver)); ev.Add(new Ev { k = "truck", pl = u.pl, x = u.x, z = u.z });
        }
        void Made(Ent b, string k)
        {
            var p = P[b.pl]; int n = p.U[k].num;
            for (int i = 0; i < n; i++)
            {
                var u = AddU(k, b.pl, 0, 0); ExitPos(b, u); if (k == "atruck") { Arrive(u); continue; } if (i > 0) u.x += .9f; u.px = u.x; u.pz = u.z; if (u.d.hover) { u.x = b.x + (R() - .5f) * 5; u.z = b.z; Loc(b, u.x - b.x, u.d.drone ? 20 : 9, out u.gx, out u.gz); u.hasG = true; } else u.home = b.id; if (u.d.fly && !u.d.hover) Pad(u, b);
                else if (b.rally) { Pile pi = null; foreach (var q in piles) if (Hyp(q.x - b.rx, q.z - b.rz) < 3) pi = q; if (pi != null && u.d.carry > 0) SetOrd(u, new Ord(O.Harvest) { t = pi.id }); else SetOrd(u, new Ord(O.Move) { x = b.rx + (R() - .5f) * 5, z = b.rz + (R() - .5f) * 5, gx = b.rx, gz = b.rz, hasG = true }); }
                else if (u.d.carry > 0) SetOrd(u, new Ord(O.Harvest)); else if (!u.d.hover) { float q = (R() - .5f) * 5, f = 2 + R() * 3, c = Cos(b.Hd), v = Sin(b.Hd); SetOrd(u, new Ord(O.Move) { x = u.x + q * c + f * v, z = u.z - q * v + f * c, gx = u.x, gz = u.z, hasG = true }); }
            }
            ev.Add(new Ev { k = "made", pl = b.pl, s = k, x = b.x, z = b.z });
        }
        void Gunner(Ent b, Wpn w)
        {
            b.cd -= DT; b.scan -= DT; var e = Get(b.tg); if (e != null && (e.hp <= 0 || Dist(b, e) > (e.Fly ? w.Rga : w.rg) || !Sees(b.pl, e))) e = null; if (b.scan <= 0) { b.scan = .4f; e = Acquire(b, w, w.rg); b.tg = e?.id ?? 0; }
            if (e != null) { float a = At(e.x - b.x, e.z - b.z), d = Wrap(a - b.th); b.th = Wrap(b.th + Cl(d, -4 * DT, 4 * DT)); if (Math.Abs(d) < .25f && b.cd <= 0) { b.cd = w.rate; Fire(b, e, w); } }
        }
        /// <summary>Soldiers inside a house or a carrier shoot from the windows, a little further than on foot.</summary>
        void Crew(Ent b)
        {
            for (int i = 0; i < b.inside.Count; i++)
            {
                var u = b.inside[i]; u.x = b.x; u.z = b.z; u.px = b.x; u.pz = b.z; if (!b.d.ports || u.d.w == null || (b.U && b.emp > t)) continue; u.cd -= DT; u.scan -= DT; var w = u.d.w; float bonus = b.U ? 0 : 2.5f; var e = u.tg != 0 ? Get(u.tg) : null; if (e != null && (e.hp <= 0 || !Foe(u.pl, e.pl) || Dist(u, e) > (e.Fly ? w.Rga : w.rg) + bonus || !Sees(u.pl, e))) e = null;
                if (u.scan <= 0) { u.scan = .4f + R() * .15f; u.tg = 0; e = Acquire(u, w, w.rg + bonus); u.tg = e?.id ?? 0; } if (e != null && u.cd <= 0) { u.cd = w.rate * (.94f + R() * .12f); Fire(u, e, w); if (b.inside == null) return; }
            }
            if (!b.U && b.hp < b.mhp && t - b.hitT > 12) b.hp = Math.Min(b.mhp, b.hp + b.mhp * .004f * DT * 15);
        }
// where things are on an airfield: the runway in front, a lane for taxiing, four stands before the hangars
        const float RunZ = 3.75f, LaneZ = 1.35f, StandZ = -1.5f, RunX = 7.2f;
        public void PadT(Ent u, Ent b) => Pad(u, b);
        void Pad(Ent u, Ent b) { int s = 0; while (true) { bool used = false; foreach (var o in flyers) if (o != u && o.home == b.id && !o.d.hover && o.slot == s) used = true; if (!used) break; s++; } u.home = b.id; u.slot = s; Loc(b, -5.4f + s * 3.6f, StandZ, out u.hx, out u.hz); u.x = u.hx; u.z = u.hz; u.px = u.x; u.pz = u.z; u.h = Wrap(b.Hd); u.air = 0; u.y = 0; u.gp = 0; }

        // ---- ground units
        void StepU(Ent u)
        {
            if (u.para > 0) { u.para -= DT; u.y = Math.Max(0, u.para * 5.5f); u.px = u.x; u.pz = u.z; u.mv = 0; if (u.para <= 0) { u.y = 0; ev.Add(new Ev { k = "pop", x = u.x, z = u.z }); } return; }
            var d = u.d; var o = u.ord; if (d.hover) { StepHover(u); return; } if (d.fly) { StepJet(u); return; } if (u.inside != null) Crew(u); u.px = u.x; u.pz = u.z; if (d.hero) { u.hc -= DT; if (u.jt > 0) { Fly(u); return; } if (u.hold > t) u.cd -= DT; } if (u.emp > t) { u.mv = 0; u.vv = 0; return; } if (d.emit || d.mag > 0) Set(u); if (d.icept > 0) Guard(u); else if (d.id == "flaktrack" || d.id == "guntruck" || d.id == "cdrone") Swat(u); if (d.laz > 0) Lazer(u); u.cd -= DT; u.scan -= DT; bool go = false, goOrd = false; float X = 0, Z = 0, FX = 0, FZ = 0, stop = .6f; bool face = false; float faceX = 0, faceZ = 0; var w = d.w; bool chase = false;
            void Go(float x, float z) { go = true; X = FX = x; Z = FZ = z; } void GoO() { go = goOrd = true; X = o.x; Z = o.z; FX = o.hasG ? o.gx : o.x; FZ = o.hasG ? o.gz : o.z; } void Face(float x, float z) { face = true; faceX = x; faceZ = z; }
            var e = u.tg != 0 ? Get(u.tg) : null; if (e != null && (e.hp <= 0 || !Foe(e.pl, u.pl))) e = null;
            if (w != null && u.scan <= 0 && o.k != O.Attack) { u.scan = .35f + R() * .1f; float reach = Math.Min(w.rg, 70), can = o.k == O.Move ? (d.tur ? reach : 0) : o.k == O.Guard ? reach + (w.min > 0 || w.arm ? 0 : 8) : o.k == O.Idle || o.k == O.AMove ? reach + (w.min > 0 || w.arm ? 0 : 3) : 0; /* further away only on orders: every missile is paid */ e = can > 0 ? Acquire(u, w, can) : null; u.tg = e?.id ?? 0; if (e == null && (o.k == O.Idle || o.k == O.Guard) && u.hitBy != 0 && t - u.hitT < 1.5f) { var h = Get(u.hitBy); if (h != null && Dist(u, h) < 34 && !h.d.fly && Foe(h.pl, u.pl)) { e = h; u.tg = h.id; } } }
            switch (o.k)
            {
                case O.Move: GoO(); break;
                case O.AMove:
                    // artillery stays behind: it stops as soon as the place it was sent against is in range
                    if (e == null && w != null && w.fx == Fx.Arc && w.min > 0 && !d.sup && !d.ship && u.q.Count == 0 && Hyp(o.x - u.x, o.z - u.z) < Math.Min(w.rg, 70) * .8f) { Next(u); return; }
                    if (e == null) GoO(); break;
                case O.Attack: { var q = Get(o.t); if (q == null || q.hp <= 0 || Ally(q.pl, u.pl) || q.pl < 0) { Next(u); return; } if (q.Fly && !w.air || w.arm && !Emit(q)) { Next(u); return; } e = q; u.tg = q.id; break; }
                case O.Guard: { if (!Post(o, out var ax, out var az)) { Next(u); return; } if (e != null && w != null && Dist(u, e) > (e.Fly ? w.Rga : w.rg) && Hyp(e.x - ax, e.z - az) > Watch(d)) { e = null; u.tg = 0; } if (e == null && Hyp(u.x - ax - o.gx, u.z - az - o.gz) > 2.5f) { Go(ax + o.gx, az + o.gz); stop = 1.6f; } break; }
                case O.Idle: if (u.load > 0 && u.k == "atruck") { SetOrd(u, new Ord(O.Deliver)); return; } if (e == null && u.hasG && Hyp(u.x - u.gx, u.z - u.gz) > 5 && w != null) { Go(u.gx, u.gz); stop = 2.5f; } break;
                case O.Repair:
                    {
                        var b = Get(o.t); if (b == null || !Ally(b.pl, u.pl) || (b.prog >= 1 && b.hp >= b.mhp)) { Next(u); return; }
                        if (Dist(u, b) < (b.k == "idock" ? 4.2f : 2.4f) + d.r * .5f)
                        {
                            Face(b.x, b.z); u.wk = true; if (b.prog < 1) { o.isNew = true; float r = DT / b.d.t; b.prog = Math.Min(1, b.prog + r); b.hp = Math.Min(b.mhp, b.hp + b.mhp * .9f * r); if (b.prog >= 1) { Power(); ev.Add(new Ev { k = "built", id = b.id, pl = b.pl, s = b.k, x = b.x, z = b.z }); if (b.k == "isupply") { var q = AddU("itruck", b.pl, 0, 0); ExitPos(b, q); SetOrd(q, new Ord(O.Harvest)); } } }
                            else { float c = b.d.cost * .25f * DT / 20; var p = P[u.pl]; if (p.money >= c) { p.money -= c; b.hp = Math.Min(b.mhp, b.hp + b.mhp * DT / 20); } }
                        }
                        else Go(b.x, b.z); break;
                    }
                case O.Harvest:
                    {
                        if (o.st < 0) o.st = u.load > 0 ? 1 : 0;
                        if (o.st == 0)
                        {
                            pileOf.TryGetValue(o.t, out var p); if (p == null || p.amt <= 0) { float bd = 1e9f; p = null; foreach (var q in piles) { if (q.amt <= 0) continue; float m = 1e9f; foreach (var b in blds) if (b.pl == u.pl && b.d.drop) m = Math.Min(m, Hyp(b.x - q.x, b.z - q.z)); float D = Hyp(q.x - u.x, q.z - u.z) * .4f + m; if (D < bd) { bd = D; p = q; } } if (p == null) { Next(u); return; } o.t = p.id; }
                            if (Hyp(u.x - p.x, u.z - p.z) < (u.stall < 0 ? 5.6f : 3.2f + d.r)) { Face(p.x, p.z); o.wait += DT; if (o.wait > 3) { o.wait = 0; float g = Math.Min(d.carry, p.amt); p.amt -= g; u.load = (int)g; o.st = 1; if (p.amt <= 0) { ev.Add(new Ev { k = "empty", id = p.id }); for (int i = -1; i < 1; i++) for (int j = -1; j < 1; j++) block[((int)p.z + j) * N + (int)p.x + i] = 0; MkPen(); } } } else Go(p.x, p.z);
                        }
                        else { Ent b = null; float bd = 1e9f; foreach (var q in blds) if (q.pl == u.pl && q.d.drop && q.prog >= 1) { float D = Dist(u, q); if (D < bd) { bd = D; b = q; } } if (b == null) break; if (bd < 1.6f + d.r + (u.stall < 0 ? 1.5f : 0)) { Face(b.x, b.z); o.wait += DT; if (o.wait > 1) { o.wait = 0; var p = P[u.pl]; float g = (float)Math.Round(u.load * p.inc * (p.Has("loads") ? 1.2f : 1)); p.money += g; p.mined += g; u.load = 0; o.st = 0; ev.Add(new Ev { k = "cash", pl = u.pl, x = u.x, z = u.z, v = g }); } } else Go(b.x, b.z); }
                        break;
                    }
                case O.Deliver:
                    {
                        var b = DepotFor(u); if (b == null || b.prog < 1) break; if (Dist(u, b) > (u.stall < 0 ? 4.6f : 3) + d.r) { Go(b.x, b.z); break; }
                        Face(b.x, b.z); o.wait += DT; if (o.wait < 2) break; var p = P[u.pl]; p.ammo += u.load; p.ammo0 = Math.Max(p.ammo0, p.ammo); ev.Add(new Ev { k = "ammo", pl = u.pl, x = b.x, z = b.z, v = u.load }); u.load = 0; Kill(u, null, true); return;
                    }
                case O.Enter: { var b = Get(o.t); if (!CanEnter(u, b)) { Next(u); return; } if (Dist(u, b) < (b.d.fly ? 2.4f : b.d.ship ? 5.5f : 1.6f) + d.r) { GoIn(u, b); return; }
                        // a landing ship that waits comes to the shore where the men stand
                        if (b.d.ship && b.ord.k == O.Idle && tick % 15 == u.id % 15 && Dist(u, b) < 60) { float sx = u.x, sz = u.z; Sail(ref sx, ref sz); if (Hyp(sx - u.x, sz - u.z) < 9 && Hyp(sx - b.x, sz - b.z) > 2) SetOrd(b, new Ord(O.Move) { x = sx, z = sz }); }
                        Go(b.x, b.z); break; }
            }
            Ent aim = null;
            if (e != null && w != null) { float D = Dist(u, e), Rg = e.Fly ? w.Rga : w.rg; if (D <= Rg && !(w.min > 0 && D < w.min) && Open(u, e, w)) { aim = e; if (o.k != O.Move) go = goOrd = false; } else if (o.k == O.Attack || o.k == O.AMove || o.k == O.Idle || o.k == O.Guard) { if (o.k != O.Attack && (w.arm || w.dr)) { } else if (w.min > 0 && D < w.min) go = goOrd = false; else { goOrd = false; Go(e.x, e.z); chase = true; stop = 0; } } }
            if (aim != null)
            {
                float a = At(aim.x - u.x, aim.z - u.z); bool ok; if (d.tur) { float q = Wrap(a - u.h - u.th); u.th = Wrap(u.th + Cl(q, -3.2f * DT, 3.2f * DT)); ok = Math.Abs(q) < .2f; } else { float q = Wrap(a - u.h); if (!go) u.h = Wrap(u.h + Cl(q, -6 * DT, 6 * DT)); ok = Math.Abs(q) < .3f; } if (ok && u.cd <= 0) { u.cd = w.rate * (.94f + R() * .12f); Fire(u, aim, w); if (u.hp <= 0) return; }
            }
            else if (d.tur) u.th *= .92f;
            if (d.w2 != null && d.w3 == null) { u.cd2 -= DT; if (u.cd2 <= 0) { int k = u.tg; var q = Acquire(u, d.w2, d.w2.rg); u.tg = k; u.cd2 = q != null ? d.w2.rate : .5f; if (q != null) Fire(u, q, d.w2); } }
            if (d.w3 != null) { int M = e != null && w != null ? e.id : 0; Side(u, d.w2, ref u.cd2, ref u.t2, ref u.a2, M, 0); Side(u, d.w3, ref u.cd3, ref u.t3, ref u.a3, M, u.t2); }
            if (face && !go) { float a = At(faceX - u.x, faceZ - u.z), h2 = Wrap(u.h + Cl(Wrap(a - u.h), -4 * DT, 4 * DT)); if (d.ar == Ar.Inf || Fits(u, h2)) u.h = h2; } u.mv = 0; if (!go || u.hold > t) { u.stall = 0; return; }
            if (d.ship) { if (!(Hyp(u.jx - X, u.jz - Z) < (chase ? 3 : .01f)) || (u.hx == 0 && u.hz == 0)) { u.jx = X; u.jz = Z; u.hx = X; u.hz = Z; Sail(ref u.hx, ref u.hz); } FX = X = u.hx; FZ = Z = u.hz; if (chase && Hyp(X - u.x, Z - u.z) < 1.5f) return; }
            var blk = d.ship ? wblock : block; float dist = Hyp(X - u.x, Z - u.z); if (((o.k == O.Move || o.k == O.AMove) && goOrd) || ((o.k == O.Idle || o.k == O.Guard) && !chase)) if (dist < stop) { if (o.k == O.Idle || o.k == O.Guard) return; Next(u); return; }
            if (u.look-- <= 0)
            {
                u.look = 3; if (dist < 40 && Los(u.x, u.z, X, Z, d.ar != Ar.Inf && dist > 6, d.ship)) { u.lx = X; u.lz = Z; }
                else
                {
                    int cx = (int)u.x, cz = (int)u.z, c = cz * N + cx; var f = Field(FX, FZ, c, dist > 24, d.ship); float bx = X, bz = Z; bool got = false; if (f[c] == ushort.MaxValue) { int m = ushort.MaxValue, c0 = c; for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++) { int q = c0 + j * N + i; if (q >= 0 && q < f.Length && f[q] < m && blk[q] == 0) { m = f[q]; c = q; } } }
                    for (int i = 0; i < 9; i++) { int m = f[c], nx = -1; for (int k = 0; k < 8; k++) { int q = k == 0 ? 1 : k == 1 ? -1 : k == 2 ? N : k == 3 ? -N : k == 4 ? N + 1 : k == 5 ? N - 1 : k == 6 ? -N + 1 : -N - 1; int g = c + q; if (g < 0 || g >= f.Length || blk[g] != 0) continue; if (k > 3) { int a = q > 0 ? N : -N; if (blk[c + a] != 0 || blk[c + q - a] != 0) continue; } if (f[g] < m) { m = f[g]; nx = g; } } if (nx < 0) break; float x = nx % N + .5f, z = nx / N + .5f; if (i > 1 && !Los(u.x, u.z, x, z, d.ar != Ar.Inf, d.ship)) break; c = nx; bx = x; bz = z; got = true; }
                    if (got) { u.lx = bx; u.lz = bz; } else { if ((dist < 9 || f[c] < 40) && goOrd) { Next(u); return; } u.lx = X; u.lz = Z; }
                }
            }
            { float a = At(u.lx - u.x, u.lz - u.z), q = Wrap(a - u.h), v = d.sp * (u.bst > t ? 1.25f : 1); if (d.ar == Ar.Inf) { u.h = Wrap(u.h + Cl(q, -9 * DT, 9 * DT)); if (Math.Abs(q) > 1.6f) v *= .3f; } else { float tr = (d.ship ? 3 / d.r : d.sp > 6 ? 3.4f : 2.5f) * DT; u.h = Wrap(u.h + Cl(q, -tr, tr)); v *= Math.Max(d.ship ? .22f : 0, Cos(Math.Min(1.57f, Math.Abs(q) * 1.15f))); } u.vv += (v - u.vv) * Math.Min(1, DT * (d.ship ? 1.2f : 4)); v = u.vv; Slide(u, u.x + Sin(u.h) * v * DT, u.z + Cos(u.h) * v * DT); u.mv = v; }
            float pr = Hyp(u.x - u.sx, u.z - u.sz); u.stall += DT; if (u.stall > 1.4f) { if (pr < .5f) { if ((o.k == O.Move || o.k == O.AMove) && goOrd && dist < (o.hasG ? 7 : 4)) { Next(u); return; } bool man = d.ar == Ar.Inf; u.h += (R() - .5f) * (man ? 2 : .7f); u.look = 0; u.stall = man ? 0 : -2; } else u.stall = 0; u.sx = u.x; u.sz = u.z; }
        }
        /// <summary>One of the side turrets: takes a target that no other turret has.</summary>
        void Side(Ent u, Wpn g, ref float cd, ref int tg, ref float ang, int s1, int s2)
        {
            cd -= DT; var q = tg != 0 ? Get(tg) : null; if (q != null && (q.hp <= 0 || !Foe(u.pl, q.pl) || Dist(u, q) > g.rg || !Sees(u.pl, q))) q = null; if (cd <= 0) { int keep = u.tg; u.tg = 0; sk1 = s1; sk2 = s2; q = Acquire(u, g, g.rg); sk1 = sk2 = 0; if (q == null) q = Acquire(u, g, g.rg); u.tg = keep; tg = q?.id ?? 0; cd = q != null ? g.rate * (.94f + R() * .12f) : .4f; if (q != null) Fire(u, q, g); } float want = q != null ? Wrap(At(q.x - u.x, q.z - u.z) - u.h) : 0; ang = Wrap(ang + Cl(Wrap(want - ang), -4 * DT, 4 * DT));
        }
        public void Slip(Ent u) => Unstick(u);
        void Slide(Ent u, float nx, float nz) { if (Free(u, nx, nz)) { u.x = nx; u.z = nz; } else if (Free(u, nx, u.z)) u.x = nx; else if (Free(u, u.x, nz)) u.z = nz; else if (!Free(u, u.x, u.z)) Unstick(u); }
        // ---- bodies: a vehicle is as long and as wide as its model, not a circle
        static readonly Dictionary<string, (float w, float l)> Bodies = new Dictionary<string, (float, float)>
        {
            ["dozer"] = (1.15f, 1.75f), ["itruck"] = (.7f, 1.85f), ["atruck"] = (.7f, 1.85f), ["apc"] = (.95f, 2), ["radar"] = (.75f, 1.85f), ["mauler"] = (1.05f, 2), ["goliath"] = (1.35f, 2.4f), ["flaktrack"] = (.96f, 1.75f), ["guntruck"] = (.8f, 1.75f), ["rockettruck"] = (.75f, 1.9f),
            ["stormrack"] = (.8f, 2.3f), ["behemoth"] = (1.5f, 2.6f), ["aegis"] = (.8f, 2.3f), ["longbow"] = (.8f, 2.4f), ["rampart"] = (1.25f, 2.35f), ["siege"] = (1.1f, 2.3f), ["burrower"] = (.9f, 1.7f), ["colossus"] = (2.3f, 3.45f), ["leviathan"] = (2.2f, 3.7f),
            ["kerberos"] = (2.2f, 3.45f), ["zagros"] = (1.1f, 3.6f), ["sentinel"] = (2.25f, 3.3f), ["wildt"] = (.8f, 2.4f), ["ewar"] = (.8f, 2.3f), ["cdrone"] = (.8f, 1.9f), ["boat"] = (.8f, 2.35f), ["lander"] = (1.25f, 2.7f), ["frigate"] = (1.05f, 4.5f), ["destroyer"] = (1.2f, 5.8f)
        };
        /// <summary>Half the width and half the length.</summary>
        public static (float w, float l) Body(Def d) => Bodies.TryGetValue(d.id, out var b) ? b : (d.r, d.r);
        /// <summary>How far two bodies are inside each other (more than 0: they touch) and the way out for the first one.</summary>
        public static float Overlap(float ax, float az, float ah, (float w, float l) A, float bx, float bz, float bh, (float w, float l) B, out float nx, out float nz)
        {
            float a = Math.Max(0, A.l - A.w), b = Math.Max(0, B.l - B.w), m = A.w + B.w, rx = ax - bx, rz = az - bz; nx = nz = 0; if (rx * rx + rz * rz > (A.l + B.l) * (A.l + B.l)) return -1;
            float ux = Sin(ah), uz = Cos(ah), vx = Sin(bh), vz = Cos(bh), k = ux * vx + uz * vz, d = ux * rx + uz * rz, e = vx * rx + vz * rz, D = 1 - k * k, s = D > 1e-4f ? Cl((k * e - d) / D, -a, a) : Cl(-d, -a, a), q = Cl(k * s + e, -b, b); s = Cl(k * q - d, -a, a); q = Cl(k * s + e, -b, b);
            nx = rx + ux * s - vx * q; nz = rz + uz * s - vz * q; float l = Hyp(nx, nz); if (l > .02f) { nx /= l; nz /= l; return m - l; }
            // they cross: out sideways, whichever side the middle is on
            float c = rx * vz - rz * vx, g = c >= 0 ? 1 : -1; nx = vz * g; nz = -vx * g; return m;
        }
        /// <summary>Is there room to turn that way?</summary>
        bool Fits(Ent u, float h)
        {
            var B = Body(u.d); float a = Math.Max(0, B.l - B.w), r = B.w - .08f; for (int i = -1; i <= 1; i += 2) { float cx = u.x + Sin(h) * a * i, cz = u.z + Cos(h) * a * i; for (int j = Math.Max(0, (int)(cz - r)); j <= Math.Min(N - 1, (int)(cz + r)); j++) for (int k = Math.Max(0, (int)(cx - r)); k <= Math.Min(N - 1, (int)(cx + r)); k++) if (block[j * N + k] != 0 && Hyp(cx - Cl(cx, k, k + 1), cz - Cl(cz, j, j + 1)) < r) return false; }
            return true;
        }
        /// <summary>Pushes the whole body out of buildings, rocks and water (a ship: out of the land).</summary>
        void OffWalls(Ent u, (float w, float l) B)
        {
            float a = Math.Max(0, B.l - B.w), r = B.w, x0 = 0, x1 = 0, z0 = 0, z1 = 0, sx = Sin(u.h), sz = Cos(u.h), tq = 0; bool ship = u.d.ship;
            for (int i = -1; i <= 1; i++)
            {
                if (a < .1f && i != 0) continue; float cx = u.x + sx * a * i, cz = u.z + sz * a * i; int ia = Math.Max(0, (int)(cx - r)), ib = Math.Min(N - 1, (int)(cx + r)), ja = Math.Max(0, (int)(cz - r)), jb = Math.Min(N - 1, (int)(cz + r));
                for (int j = ja; j <= jb; j++) for (int k = ia; k <= ib; k++)
                    {
                        int c = j * N + k; if (ship ? water[c] && bown[c] == 0 : block[c] == 0) continue; float dx = cx - Cl(cx, k, k + 1), dz = cz - Cl(cz, j, j + 1), q = Hyp(dx, dz); if (q >= r) continue;
                        if (q < .01f) { dx = u.x - k - .5f; dz = u.z - j - .5f; q = Hyp(dx, dz); if (q < .01f) continue; dx = dx / q * r * .5f; dz = dz / q * r * .5f; } else { float m = (r - q) / q; dx *= m; dz *= m; }
                        if (i != 0) { float q2 = i * (dx * sz - dz * sx); if (Math.Abs(q2) > Math.Abs(tq)) tq = q2; } x0 = Math.Min(x0, dx); x1 = Math.Max(x1, dx); z0 = Math.Min(z0, dz); z1 = Math.Max(z1, dz);
                    }
            }
            if (a > .1f && tq != 0) u.h = Wrap(u.h + Cl(tq / a * .5f, -.12f, .12f)); float X = x0 + x1, Z = z0 + z1, L = Hyp(X, Z); if (L < .004f) return; float K = L > .4f ? .4f / L : 1; Slide(u, u.x + X * K, u.z + Z * K);
        }
        void Separate() { Apart(false); Apart(true); }
        void Apart(bool again)
        {
            for (int n = units.Count - 1; n >= 0; n--)
            {
                if (n >= units.Count) continue; var u = units[n]; if (u.d.fly || u.box != 0) continue; float px = 0, pz = 0; bool man = u.d.ar == Ar.Inf; if (man && again) continue; var B = man ? (u.d.r, u.d.r) : Body(u.d); float hx = Sin(u.h), hz = Cos(u.h); Near(u.x, u.z, B.Item2 + (u.d.ship ? 5.9f : 3.8f), o =>
                {
                    if (o == u || o.hp <= 0 || u.hp <= 0 || o.box != 0 || o.jt > 0 || u.jt > 0 || o.d.fly) return; bool om = o.d.ar == Ar.Inf;
                    if (man && om) { float dx = u.x - o.x, dz = u.z - o.z, m = (u.d.r + o.d.r) * .92f, q = dx * dx + dz * dz; if (q >= m * m) return; q = (float)Math.Sqrt(q); if (q < .001f) q = .01f; float s = (m - q) / q * (u.mv > 0 ? .28f : o.mv > 0 ? .5f : .35f) * (o.d.r / (o.d.r + u.d.r)) * 1.2f; px += dx * s + (q < .05f ? R() - .5f : 0); pz += dz * s; return; }
                    var O = om ? (o.d.r, o.d.r) : Body(o.d); float pen = Overlap(u.x, u.z, u.h, B, o.x, o.z, o.h, O, out float nx, out float nz) + .12f; if (pen <= 0) return;
                    if (o.d.crush && o.mv > 1 && man && Foe(o.pl, u.pl) && !u.d.hero && pen > .3f) { Hurt(u, 400, Dt.Raw, o, o.pl); return; }
                    float mo = O.Item1 * O.Item2, mu = B.Item1 * B.Item2, f = om ? .05f : man ? 1 : Cl(mo / (mo + mu), .1f, .9f), ahead = -(nx * hx + nz * hz), same = hx * Sin(o.h) + hz * Cos(o.h);
                    // in a column the one behind waits; two that meet both keep to their own side; around something that stands still on the shorter side
                    if (!om && !man && u.mv > 0 && o.mv > 0 && same > .5f) f = ahead > .5f ? 1 : ahead < -.5f ? 0 : f; float push = pen * f * (u.mv > 0 ? .75f : .6f); px += nx * push; pz += nz * push;
                    if (!again && !om && u.mv > 0 && ahead > .5f && (o.mv <= 0 || same < .5f)) { float side = o.mv > 0 ? 1 : (u.x - o.x) * hz - (u.z - o.z) * hx >= 0 ? 1 : -1, w = side * Math.Min(.16f, pen + .05f); px += hz * w; pz -= hx * w; }
                });
                if (u.hp <= 0) continue; bool moved = px != 0 || pz != 0; if (moved) { float l = Hyp(px, pz), max = man ? .3f : .4f, k = l > max ? max / l : 1; Slide(u, u.x + px * k, u.z + pz * k); }
                // somebody who has been stuck may squeeze through for two seconds (stall below 0)
                if (!man && u.stall >= 0) OffWalls(u, B); if (moved && u.ord.k == O.Idle && u.hasG && Hyp(u.x - u.gx, u.z - u.gz) < 4) { u.gx = u.x; u.gz = u.z; }
            }
        }

        // ---- aircraft
        bool Side(Ent b) { Loc(b, -RunX - 32, RunZ, out var x, out var z); return x > 2 && z > 2 && x < N - 2 && z < N - 2; }
        void StepJet(Ent u)
        {
            var o = u.ord; var d = u.d; u.cd -= DT; var b = Get(u.home); u.px = u.x; u.pz = u.z; bool has = false; float tx = 0, tz = 0;
            float dir = b == null ? 1 : Side(b) ? 1 : -1; // the side planes come from: never from outside the map
            if (u.air == 0) { if (b == null) { Kill(u, null); return; } if (u.gp == 0) { u.mv = 0; if (u.ammo < d.ammo && !Off(b)) { u.re += DT; if (u.re > 3.5f) { u.re = 0; u.ammo++; } } if (u.hp < u.mhp) u.hp = Math.Min(u.mhp, u.hp + u.mhp * .04f * DT); if (u.ammo >= d.ammo && (o.k == O.Attack || o.k == O.Move || o.k == O.AMove || o.k == O.Guard && Turn(u))) { if (o.k == O.Guard) o.wait = 0; u.gp = 1; u.wp = 0; u.gw = 0; } else if (o.k == O.Attack && Get(o.t) == null) Next(u); return; } Ground(u, b, dir); return; }
            if (u.air == 2 && u.gp != 5 && u.ammo > 0 && b != null && (o.k == O.Attack || o.k == O.Move || o.k == O.AMove)) u.air = 1; // a new order on the way home
            if (u.air == 1)
            {
                if (u.ammo <= 0) u.air = 2; else if (o.k == O.Attack) { var q = Get(o.t); if (q == null || q.hp <= 0 || !Foe(q.pl, u.pl) || q.Fly || d.w.arm && !Emit(q)) { Next(u); if (u.ord.k == O.Idle) u.air = 2; } else { has = true; tx = q.x; tz = q.z; float D1 = Hyp(tx - u.x, tz - u.z), a1 = Math.Abs(Wrap(At(tx - u.x, tz - u.z) - u.h)); if (D1 < d.w.rg + (q.U ? 0 : 3) && a1 < .35f && u.cd <= 0) { u.cd = d.w.rate; u.ammo--; Fire(u, q, d.w); } } }
                else if (o.k == O.Move || o.k == O.AMove) { has = true; tx = o.x; tz = o.z; if (o.k == O.AMove) { var q = Acquire(u, d.w, d.w.arm ? d.w.rg : 16); if (q != null) { u.q.Insert(0, o); SetOrd(u, new Ord(O.Attack) { t = q.id }); } } if (Hyp(tx - u.x, tz - u.z) < 4) { u.cir += DT; if (u.cir > 4) { u.cir = 0; Next(u); if (u.ord.k == O.Idle) u.air = 2; } } }
                else if (o.k == O.Guard)
                {
                    // circles above the place, strikes what comes near, and goes home for fuel while the next one takes over
                    if (!Post(o, out var ax, out var az)) { Next(u); if (u.ord.k == O.Idle) u.air = 2; } else { has = true; o.wait += DT; if (o.wait > 45 || u.hp < u.mhp * .35f) u.air = 2; float g = At(u.x - ax, u.z - az) + .7f; tx = ax + Sin(g) * 13; tz = az + Cos(g) * 13; Ent q = d.w.arm ? Listen(u.pl, ax, az, Watch(d)) : null; if (!d.w.arm) { q = Get(u.tg); if (q != null && (q.hp <= 0 || !Foe(q.pl, u.pl) || q.Fly || Hyp(q.x - ax, q.z - az) > Watch(d) + 6)) q = null; if (q == null && (u.scan -= DT) <= 0) { u.scan = .4f; q = Acquire(u, d.w, 30); if (q != null && Hyp(q.x - ax, q.z - az) > Watch(d)) q = null; } u.tg = q?.id ?? 0; } if (q != null) { tx = q.x; tz = q.z; if (Hyp(tx - u.x, tz - u.z) < d.w.rg + (q.U ? 0 : 3) && Math.Abs(Wrap(At(tx - u.x, tz - u.z) - u.h)) < .35f && u.cd <= 0) { u.cd = d.w.rate; u.ammo--; Fire(u, q, d.w); } } }
                }
                else u.air = 2;
            }
            if (u.air == 2)
            {
                if (b == null) { Ent n = null; foreach (var q in blds) if (q.pl == u.pl && q.d.pads > 0 && q.prog >= 1) { int c = 0; foreach (var k in flyers) if (k.home == q.id && !k.d.hover) c++; if (c < q.d.pads) n = q; } if (n != null) { float x = u.x, z = u.z, y = u.y, h = u.h; Pad(u, n); u.x = x; u.z = z; u.y = y; u.h = h; u.air = 2; b = n; } else { u.hp -= u.mhp * .05f * DT; if (u.hp <= 0) { Kill(u, null); return; } has = true; tx = P[u.pl].sx; tz = P[u.pl].sz; } }
                if (!has)
                {
                    float gx = b.x - dir * RunX, gz = b.z + RunZ; if (u.gp == 5) { In(u, b); Final(u, dir, gx, gz); Out(u, b); if (u.air == 0) ev.Add(new Ev { k = "touch", x = u.x, z = u.z, id = u.id }); return; }
                    has = true; Loc(b, -dir * (RunX + 32), RunZ, out tx, out tz); UnLoc(b, u.x, u.z, out var lx, out var lz); lx += b.x; lz += b.z; float q = Math.Abs(Wrap(PI / 2 * dir - u.h + b.Hd)); if (Hyp(tx - u.x, tz - u.z) < 6 || (q < .5f && Math.Abs(lz - gz) < 4 && (gx - lx) * dir > 22 && (gx - lx) * dir < 38)) { if (RunwayFree(u, b)) { u.gp = 5; return; } u.cir = 0; }
                }
            }
            if (!has) { tx = u.x + Sin(u.h) * 9; tz = u.z + Cos(u.h) * 9; }
            float a = At(tx - u.x, tz - u.z), qq = Wrap(a - u.h), D = Hyp(tx - u.x, tz - u.z); bool land = false, hot = D < 9 && Math.Abs(qq) > 1; float tr = (hot ? 0 : 2.1f) * DT; u.h = Wrap(u.h + Cl(qq, -tr, tr)); u.bank = qq; float v = land ? Math.Max(5, d.sp * D / 26) * (Math.Abs(qq) > 1 ? .5f : 1) : d.sp; u.vv += (v - u.vv) * Math.Min(1, DT * 1.8f); u.x = Cl(u.x + Sin(u.h) * u.vv * DT, 1, N - 1); u.z = Cl(u.z + Cos(u.h) * u.vv * DT, 1, N - 1); float ty = land ? Math.Max(.2f, D / 26 * 9) : 9; u.y += (ty - u.y) * Math.Min(1, DT * (land ? 3 : 1.4f)); u.mv = u.vv;
        }
/// <summary>Of the planes that guard the same place only half are in the air at a time.</summary>
        bool Turn(Ent u) { int all = 0, up = 0; foreach (var o in flyers) if (o.pl == u.pl && o.ord.k == O.Guard && o.k == u.k && !o.d.hover && o.ord.t == u.ord.t && (o.ord.t != 0 || o.ord.x == u.ord.x && o.ord.z == u.ord.z)) { all++; if (o != u && (o.air == 1 || o.air == 0 && (o.gp == 1 || o.gp == 2))) up++; } return up < (all + 1) / 2; }
        bool RunwayFree(Ent u, Ent b) { foreach (var o in flyers) if (o != u && o.home == b.id && !o.d.hover && (o.gp == 2 || o.gp == 3 || o.gp == 5)) return false; return true; }
        // on and near the runway a plane is moved as if the airfield were not turned: into that frame, and back
        static void In(Ent u, Ent b) { if (b.rot == 0) return; UnLoc(b, u.x, u.z, out var x, out var z); u.x = b.x + x; u.z = b.z + z; u.h = Wrap(u.h - b.Hd); }
        static void Out(Ent u, Ent b) { if (b.rot == 0) return; Loc(b, u.x - b.x, u.z - b.z, out var x, out var z); u.x = x; u.z = z; u.h = Wrap(u.h + b.Hd); }
        /// <summary>Straight at the threshold, lower and slower all the way.</summary>
        void Final(Ent u, float dir, float gx, float gz)
        {
            float left = (gx - u.x) * dir, want = PI / 2 * dir; u.h = Wrap(u.h + Cl(Wrap(want - u.h), -2.5f * DT, 2.5f * DT)); u.bank = 0; u.vv += (Math.Max(9, 9 + left * .35f) - u.vv) * Math.Min(1, DT * 2.5f); u.x += dir * u.vv * DT; u.z += Cl(gz - u.z, -5 * DT, 5 * DT); u.y += (Math.Max(0, left / 32 * 8) - u.y) * Math.Min(1, DT * 4); u.mv = u.vv; if (left <= 0) { u.y = 0; u.z = gz; u.h = want; u.air = 0; u.gp = 3; u.wp = 0; u.gw = 0; if (u.ord.k != O.Attack && u.ord.k != O.Guard) SetOrd(u, new Ord(O.Idle)); }
        }
        void Ground(Ent u, Ent b, float dir) { In(u, b); Taxi(u, b, dir); Out(u, b); }
        /// <summary>A plane on the ground: out of its stand, along the lane, down the runway, and the same way back.</summary>
        void Taxi(Ent u, Ent b, float dir)
        {
            UnLoc(b, u.hx, u.hz, out var hx, out var hz); hx += b.x; hz += b.z; float rz = b.z + RunZ, lz = b.z + LaneZ, xs = b.x - dir * RunX, xe = b.x + dir * RunX;
            if (u.gp == 2)
            {
                u.h = Wrap(u.h + Cl(Wrap(PI / 2 * dir - u.h), -2 * DT, 2 * DT)); u.vv = Math.Min(u.d.sp, u.vv + 13 * DT); u.x += dir * u.vv * DT; u.z += Cl(rz - u.z, -DT, DT); u.mv = u.vv; float past = (u.x - b.x) * dir; if (past > RunX * .35f) u.y += 3.2f * DT; if (past > RunX + 1) { u.air = 1; u.gp = 0; } return;
            }
            if (u.gp == 3)
            {
                float left = (xe - u.x) * dir; u.vv = Math.Max(3.2f, u.vv - 6.5f * DT); u.x += dir * u.vv * DT; u.mv = u.vv; if (left < 1.2f) { u.gp = 4; u.wp = 0; u.gw = 0; } return;
            }
            float X, Z; if (u.gp == 1) { if (u.wp == 0) { X = hx; Z = lz; } else if (u.wp == 1) { X = xs; Z = lz; } else { X = xs; Z = rz; } } else { if (u.wp == 0) { X = xe - dir * .4f; Z = lz; } else if (u.wp == 1) { X = hx; Z = lz; } else { X = hx; Z = hz; } }
            float D = Hyp(X - u.x, Z - u.z);
            if (D < .45f)
            {
                if (u.wp < 2) { if (u.gp == 1 && u.wp == 1 && !RunwayFree(u, b)) { u.vv = 0; u.mv = 0; return; } u.wp++; return; }
                float want = u.gp == 1 ? PI / 2 * dir : 0, q = Wrap(want - u.h); u.vv = 0; u.mv = 0; u.h = Wrap(u.h + Cl(q, -2.2f * DT, 2.2f * DT)); if (Math.Abs(q) > .04f) return; u.h = want; if (u.gp == 1) { u.gp = 2; } else { u.x = hx; u.z = hz; u.gp = 0; u.re = 0; u.ammo = 0; } return;
            }
            // wait for the plane in front
            float a = At(X - u.x, Z - u.z), sx = Sin(a), sz = Cos(a); if (u.gw < 12) foreach (var o in flyers) if (o != u && o.home == b.id && !o.d.hover && o.air == 0 && o.gp != 0) { UnLoc(b, o.x, o.z, out var ox, out var oz); ox += b.x - u.x; oz += b.z - u.z; float f = ox * sx + oz * sz; if (f > .3f && f < 5 && Math.Abs(ox * sz - oz * sx) < 2.2f) { u.gw += DT; u.vv = 0; u.mv = 0; return; } }
            float e = Wrap(a - u.h); u.h = Wrap(u.h + Cl(e, -3 * DT, 3 * DT)); float v = Math.Abs(e) > .5f ? 0 : Math.Min(4.6f, 1.2f + D * 2.5f); u.vv += (v - u.vv) * Math.Min(1, DT * 6); u.x += Sin(u.h) * u.vv * DT; u.z += Cos(u.h) * u.vv * DT; u.mv = u.vv;
        }
        void StepHover(Ent u)
        {
            var d = u.d; var w = d.w; var o = u.ord; if (u.inside != null) Crew(u); u.cd -= DT; u.scan -= DT; u.px = u.x; u.pz = u.z; if (!u.hasG) { u.gx = u.x; u.gz = u.z; u.hasG = true; } var e = u.tg != 0 ? Get(u.tg) : null; if (e != null && (e.hp <= 0 || !Foe(e.pl, u.pl) || (o.k != O.Attack && !Sees(u.pl, e)))) e = null; float alt = d.alt;
            if (w == null) e = null; else if (o.k == O.Attack) { e = Get(o.t); if (e == null || e.hp <= 0 || !Foe(e.pl, u.pl) || (e.Fly && !w.air)) { Next(u); return; } u.tg = e.id; } else if (u.scan <= 0) { u.scan = .4f; e = Acquire(u, w, o.k == O.Move ? w.rg : w.rg + 6); u.tg = e?.id ?? 0; }
            if (o.k == O.Guard) { if (!Post(o, out var ax, out var az)) { Next(u); return; } u.gx = ax + o.gx; u.gz = az + o.gz; } bool lost = u.lost > t && d.drone && !d.sup; if (lost) { e = null; u.tg = 0; } // without its operator it turns back
            // a transport comes down when soldiers walk up to it or while it unloads
            if (d.hold > 0) { bool call = false; foreach (var q in units) if (q.ord.k == O.Enter && q.ord.t == u.id && Hyp(q.x - u.x, q.z - u.z) < 12) call = true; if (call && o.k == O.Idle) alt = 1.6f; if (o.k == O.Idle && o.wait > 0) { alt = 1.2f; o.wait -= DT; if (u.y < 2.4f && Free(u.x, u.z)) { Evac(u.pl, u.id); o.wait = 0; } } }
            float gx = u.gx, gz = u.gz; bool go = o.k == O.Move || o.k == O.AMove; if (go) { gx = o.x; gz = o.z; } if (lost) { go = false; gx = P[u.pl].sx; gz = P[u.pl].sz; } float D = e != null ? Dist(u, e) : 1e9f; bool hold = false; if (e != null && o.k != O.Move) { if ((o.k == O.Idle || o.k == O.Guard) && Hyp(e.x - u.gx, e.z - u.gz) > (o.k == O.Guard ? Watch(d) + 4 : w.rg + 14)) e = null; else if (d.orbit > 0 || D > w.rg * .82f) { gx = e.x; gz = e.z; } else hold = true; }
            float dx = gx - u.x, dz = gz - u.z, L = Hyp(dx, dz); if (L < .01f) L = .01f; if (go && !(e != null && o.k == O.AMove) && L < (d.orbit > 0 ? d.orbit + 2 : 1.6f)) { float x = o.x, z = o.z; Next(u); if (u.ord.k == O.Idle) { u.gx = x; u.gz = z; } }
            float vx, vz; if (d.orbit > 0) { float f = Cl((L - d.orbit) / 5, -1, 1), a = At(dx, dz) + (1 - f) * PI / 2 * (u.id % 2 != 0 ? 1 : -1), q = Wrap(a - u.h); u.h = Wrap(u.h + Cl(q, -1.7f * DT, 1.7f * DT)); u.bank = q; vx = Sin(u.h) * d.sp; vz = Cos(u.h) * d.sp; }
            else { float v = hold ? 0 : Math.Min(d.sp, L * 1.6f); vx = dx / L * v; vz = dz / L * v; float a = e != null ? At(e.x - u.x, e.z - u.z) : v > 1 ? At(vx, vz) : u.h, q = Wrap(a - u.h); u.h = Wrap(u.h + Cl(q, -2.8f * DT, 2.8f * DT)); u.bank = 0; }
            foreach (var k in flyers) if (k != u && k.d.hover) { float x = u.x - k.x, z = u.z - k.z, q = Hyp(x, z), m = Math.Max(3.4f, (u.d.r + k.d.r) * 1.1f); if (q < m && q > .01f) { vx += x / q * (m - q) * 2.2f; vz += z / q * (m - q) * 2.2f; } }
            float aa = Math.Min(1, DT * (d.orbit > 0 ? 3 : 1.8f)); u.vx += (vx - u.vx) * aa; u.vz += (vz - u.vz) * aa; u.x = Cl(u.x + u.vx * DT, 2, N - 2); u.z = Cl(u.z + u.vz * DT, 2, N - 2); u.y += (alt - u.y) * Math.Min(1, DT * 1.2f); u.mv = Hyp(u.vx, u.vz);
            if (e != null && u.cd <= 0 && D <= w.rg && (d.orbit > 0 || Math.Abs(Wrap(At(e.x - u.x, e.z - u.z) - u.h)) < .35f)) { u.cd = w.rate * (.94f + R() * .12f); Fire(u, e, w); } if (d.w2 != null) { u.cd2 -= DT; if (u.cd2 <= 0) { var q = Acquire(u, d.w2, d.w2.rg); u.cd2 = q != null ? d.w2.rate : .5f; if (q != null) Fire(u, q, d.w2); } } if (u.life > 0 && t > u.life) Kill(u, null, true);
        }
        /// <summary>Fly a transport somewhere and let everybody out there.</summary>
        public void Unload(int pl, int id, float x, float z, bool add = false) { var u = Get(id); if (u == null || u.pl != pl || u.d.hold == 0) return; if (!u.d.fly) { Evac(pl, id); return; } var o = new Ord(O.Move) { x = x, z = z, gx = x, gz = z, hasG = true }; if (!add) u.q.Clear(); if (Hyp(u.x - x, u.z - z) > 2) { SetOrd(u, o); u.q.Add(new Ord(O.Idle) { wait = 6 }); } else { SetOrd(u, new Ord(O.Idle) { wait = 6 }); } }

        // ---- point defence
        /// <summary>Kerberos' laser: every half second it cuts the nearest enemy shell, rocket or drone.</summary>
        void Lazer(Ent u)
        {
            if (u.lzT > t || u.emp > t) return; int b = -1; float bd = u.d.laz; for (int i = 0; i < shots.Count; i++) { var q = shots[i]; if (!Foe(q.pl, u.pl) || !q.go || q.air) continue; float d = Hyp(q.x - u.x, q.z - u.z); if (d < bd) { bd = d; b = i; } } if (b >= 0) { var s = shots[b]; shots.RemoveAt(b); u.lzT = Math.Max(u.lzT + .5f, t + .44f); ev.Add(new Ev { k = "zap", id = u.id, ax = u.x, az = u.z, x = s.x, z = s.z, y = s.w.fx == Fx.Arc ? 6 : s.w.fx == Fx.Shell ? 1.5f : 3 }); return; }
            Ent e = null; foreach (var q in flyers) { if (!Foe(q.pl, u.pl) || !q.d.drone || !Sees(u.pl, q)) continue; float d = Hyp(q.x - u.x, q.z - u.z); if (d < bd) { bd = d; e = q; } } if (e != null) { u.lzT = Math.Max(u.lzT + .5f, t + .44f); ev.Add(new Ev { k = "zap", id = u.id, ax = u.x, az = u.z, x = e.x, z = e.z, y = e.d.alt }); Hurt(e, e.d.sup ? 260 : 400, Dt.Raw, u, u.pl); }
        }
        /// <summary>Does something stop a missile that comes down here?</summary>
        bool Shield(int pl, float x, float z)
        {
            foreach (var u in units) if (u.d.laz > 0 && Foe(u.pl, pl) && u.emp <= t && u.lzT <= t && Hyp(u.x - x, u.z - z) < u.d.laz) { u.lzT = Math.Max(u.lzT + .5f, t + .44f); ev.Add(new Ev { k = "zap", id = u.id, ax = u.x, az = u.z, x = x, z = z, y = 8 }); return true; } foreach (var d in zones) if ((d.k == "dome" || d.k == "bub") && Foe(d.pl, pl) && Hyp(d.x - x, d.z - z) < d.r) { ev.Add(new Ev { k = "icept", x = x, z = z, ax = d.x, az = d.z, y = 7 }); return true; }
            return Stop(pl, x, z, 3, 2.2f, 80, 1);
        }
        /// <summary>Batteries near the target try to hit a falling missile. Every try is paid and may miss; against a nuclear missile each one has a single, dear and uncertain shot.</summary>
        bool Stop(int pl, float x, float z, float more, float wait, float cost, float skill)
        {
            bool Try(Ent u) { if (u.d.icept <= 0 || !Foe(u.pl, pl) || u.emp > t || Hyp(u.x - x, u.z - z) > u.d.icept + more) return false; bool one = u.d.mag > 0 && u.mag < 2; if (!Take(u, 2, wait)) return false; if (!u.d.sup && !Pay(u.pl, cost)) return false; bool hit = R() < (P[u.pl].nat.dome > 0 ? .9f : .78f) * skill * (one ? .65f : 1) * (u.jam > t ? .5f : 1); ev.Add(new Ev { k = hit ? "icept" : "imiss", x = x, z = z, ax = u.x, az = u.z, y = 9 }); return hit; }
            foreach (var u in units) if (Try(u)) return true; foreach (var b in blds) if (b.pl >= 0 && b.prog >= 1 && !Off(b) && Try(b)) return true; return false;
        }

        // ---- heroes
        void Fly(Ent u)
        {
            u.jt -= DT; float k = Cl(1 - u.jt / 1.5f, 0, 1); u.x = u.jx0 + (u.jx - u.jx0) * k; u.z = u.jz0 + (u.jz - u.jz0) * k; u.y = 4 * k * (1 - k) * 6; u.h = At(u.jx - u.jx0, u.jz - u.jz0); u.mv = 0; if (u.jt > 0) return;
            u.y = 0; u.jt = 0; if (!Free(u.x, u.z)) Unstick(u); u.px = u.x; u.pz = u.z; u.gx = u.x; u.gz = u.z; u.hasG = true; Ent b = null; float bd = 4.5f; foreach (var e in blds) if (Foe(e.pl, u.pl)) { float d = Dist(u, e); if (d < bd) { bd = d; b = e; } } if (b != null) Hurt(b, 600, Dt.Raw, u, u.pl); ev.Add(new Ev { k = "land", x = b?.x ?? u.x, z = b?.z ?? u.z, pl = u.pl, b = b != null }); Boom(u.x, u.z, 4, 260, Dt.Blast, u);
        }
        /// <summary>What this hero can aim at near a point: an enemy for the mark and the takeover.</summary>
        public Ent HeroAim(Ent u, float x, float z)
        {
            Ent b = null; float bd = 3; bool hack = u.d.hab == "hack"; foreach (var e in units) if (Foe(e.pl, u.pl) && !e.d.fly && e.d.ar != Ar.Inf && !(hack && e.d.sup) && Sees(u.pl, e)) { float d = Hyp(e.x - x, e.z - z) - e.d.r; if (d < bd) { bd = d; b = e; } } if (!hack && b == null) foreach (var e in blds) if (Foe(e.pl, u.pl) && Seen(u.pl, e.x, e.z) && Dist(x, z, e) < 1) b = e; return b != null && Dist(u, b) <= u.d.hrg ? b : null;
        }
        /// <summary>The ability of a hero. False when it cannot be used there.</summary>
        public bool HeroAb(int pl, int id, float x, float z)
        {
            var u = Get(id); if (u == null || u.pl != pl || !u.d.hero || u.hc > 0 || u.jt > 0 || u.box != 0 || winner >= 0) return false; var d = u.d; if (!d.hself && (x < 2 || z < 2 || x > N - 2 || z > N - 2 || (d.hab != "mark" && d.hab != "hack" && Hyp(x - u.x, z - u.z) > d.hrg))) return false; Ent e = null; float X = x, Z = z;
            switch (d.hab)
            {
                case "mark": e = HeroAim(u, x, z); if (e == null) return false; if (dry) return true; e.mark = t + 12; X = e.x; Z = e.z; break;
                case "hack": e = HeroAim(u, x, z); if (e == null) return false; if (dry) return true; if (e.inside != null) Empty(e); e.pl = pl; e.q.Clear(); e.load = 0; e.home = 0; e.hitBy = 0; e.tmp = false; e.cp = false; SetOrd(e, new Ord(O.Idle)); X = e.x; Z = e.z; break;
                case "hold": if (dry) return true; u.hold = t + 10; X = u.x; Z = u.z; break;
                case "hive": { if (!Vis(pl, x, z)) return false; if (dry) return true; var L = new List<Pt>(); for (int i = 0; i < 8; i++) { float a = R() * 6.28f, r = (float)Math.Sqrt(R()) * 5; L.Add(new Pt { x = x + Cos(a) * r, z = z + Sin(a) * r, t = 2.2f + i * .2f, r = 2.4f, d = 260, s = .9f }); } strikes.Add(new Strike { k = "swarm", pl = pl, x = x, z = z, pts = L, sx = u.x, sz = u.z }); break; }
                case "jump": if (!Seen(pl, x, z)) return false; if (!Free(x, z)) { bool ok = false; for (float r = 1; r < 6 && !ok; r += .7f) for (int a = 0; a < 16; a++) { float p = x + Cos(a * PI / 8) * r, q = z + Sin(a * PI / 8) * r; if (Free(p, q)) { X = p; Z = q; ok = true; break; } } if (!ok) return false; } if (dry) return true; u.jx0 = u.x; u.jz0 = u.z; u.jx = X; u.jz = Z; u.jt = 1.5f; u.q.Clear(); SetOrd(u, new Ord(O.Idle)); break;
                case "hole": { if (!Vis(pl, x, z) || !Free(x, z)) return false; if (dry) return true; var g = new List<Ent> { u }; foreach (var q in units) if (g.Count < 9 && q != u && q.pl == pl && q.d.ar == Ar.Inf && Hyp(q.x - u.x, q.z - u.z) < 6) g.Add(q); ev.Add(new Ev { k = "dig", x = u.x, z = u.z, pl = pl }); for (int i = 0; i < g.Count; i++) { var q = g[i]; float a = i * 2.4f, r = i == 0 ? 0 : 1 + .25f * i; q.x = x + Cos(a) * r; q.z = z + Sin(a) * r; if (!Free(q.x, q.z)) { q.x = x; q.z = z; } q.px = q.x; q.pz = q.z; q.q.Clear(); SetOrd(q, new Ord(O.Idle)); ev.Add(new Ev { k = "pop", x = q.x, z = q.z }); } break; }
                case "bubble": if (dry) return true; zones.Add(new Zone { k = "bub", x = u.x, z = u.z, r = 7.5f, t = 10, pl = pl }); X = u.x; Z = u.z; break;
            }
            u.hc = d.hcd; ev.Add(new Ev { k = "hero", s = d.hab, id = u.id, id2 = e?.id ?? 0, pl = pl, x = X, z = Z, ax = u.x, az = u.z }); return true;
        }

        // ---- powers of the countries
        void Cast(int pl, string ty, int lv, float x, float z)
        {
            var p = P[pl]; float ang = At(x - p.sx, z - p.sz); void Pts(List<Pt> l, string k = "pw", string m = null) => strikes.Add(new Strike { m = m, k = k, pl = pl, x = x, z = z, pts = l, sx = p.sx, sz = p.sz }); void Rain(int n, float gap, float rr, float d, string m) { var L = new List<Pt>(); for (int i = 0; i < n; i++) { float a = R() * 6.28f, r = (float)Math.Sqrt(R()) * rr; L.Add(new Pt { x = x + Cos(a) * r, z = z + Sin(a) * r, t = 2.5f + i * gap, r = 2.9f, d = d, s = 1.3f }); } strikes.Add(new Strike { k = "rain", m = m, pl = pl, x = x, z = z, pts = L, sx = p.sx, sz = p.sz }); }
            IEnumerable<Ent> Mine() { foreach (var u in units.ToArray()) if (Ally(u.pl, pl) && Hyp(u.x - x, u.z - z) < 13) yield return u; }
            switch (ty)
            {
                case "arty": Rain(8 + lv * 8, .26f, 5 + lv * 1.3f, 160, p.nat.id == "cn" || p.nat.id == "ru" ? "shell" : "rocket"); break;
                case "storm": Rain(64, .12f, 15, 260, "rocket"); break;
                case "strike": strikes.Add(new Strike { k = "run", pl = pl, x = x, z = z, a = ang, c = 4 + lv * 3, gap = 2.6f / 36, st = 2.6f, w = lv > 1 ? 2 : 0, r = 3.6f, d = 340, q = 1.3f }); ev.Add(new Ev { k = "jets", pl = pl, x = x, z = z, a = ang, n = lv }); break;
                case "carpet": strikes.Add(new Strike { k = "run", pl = pl, x = x, z = z, a = ang, c = 36, gap = 1.15f / 36, st = 1.15f, w = 5, r = 4.2f, d = 370, q = 1.4f }); ev.Add(new Ev { k = "jets", pl = pl, x = x, z = z, a = ang, n = 3 }); break;
                case "heavy": Pts(new List<Pt> { new Pt { x = x, z = z, t = 4, r = 4 + lv * 1.7f, d = 800 + lv * 380, s = 1.6f + lv * .6f } }); break;
                case "prec": { var T = new List<Ent>(); foreach (var e in units) if (Foe(e.pl, pl) && !e.d.fly && Hyp(e.x - x, e.z - z) < 13 && Seen(pl, e.x, e.z)) T.Add(e); foreach (var e in blds) if (Foe(e.pl, pl) && e.k != "derrick" && Hyp(e.x - x, e.z - z) < 13 && Seen(pl, e.x, e.z)) T.Add(e); T.Sort((a, b) => b.d.cost.CompareTo(a.d.cost)); var L = new List<Pt>(); for (int i = 0; i < 1 + lv * 2; i++) { var e = T.Count > 0 ? T[i % T.Count] : null; L.Add(new Pt { x = e?.x ?? x + (R() - .5f) * 8, z = e?.z ?? z + (R() - .5f) * 8, t = 3 + i * .35f, r = 2.4f, d = 460, s = 1.1f }); } Pts(L, "pw", "cruise"); break; }
                case "raid": { var L = new List<Pt>(); for (int i = 0; i < 4 + lv * 4; i++) { float a = R() * 6.28f, r = (float)Math.Sqrt(R()) * 9; L.Add(new Pt { x = x + Cos(a) * r, z = z + Sin(a) * r, t = 3 + i * .22f, r = 2.6f, d = 270, s = .9f }); } Pts(L, "swarm"); break; }
                case "ball": { var L = new List<Pt>(); for (int i = 0; i < 4; i++) { float a = i * 1.57f; L.Add(new Pt { x = x + (i > 0 ? Cos(a) * 5 : 0), z = z + (i > 0 ? Sin(a) * 5 : 0), t = 5 + i * .7f, r = 6, d = 1150, s = 2.1f }); } Pts(L); break; }
                // cruise missiles find the costliest targets one after another; ballistic ones come down hard; both can be stopped
                case "cruise": { var T = new List<Ent>(); foreach (var e in blds) if (Foe(e.pl, pl) && e.k != "derrick" && Hyp(e.x - x, e.z - z) < 13 && Seen(pl, e.x, e.z)) T.Add(e); foreach (var e in units) if (Foe(e.pl, pl) && !e.d.fly && Hyp(e.x - x, e.z - z) < 13 && Sees(pl, e)) T.Add(e); T.Sort((a, b) => b.d.cost.CompareTo(a.d.cost)); var L = new List<Pt>(); for (int i = 0; i < 2 + lv * 2; i++) { var e = T.Count > 0 ? T[i / 2 % T.Count] : null; L.Add(new Pt { x = (e?.x ?? x) + (R() - .5f) * (e != null ? 1.5f : 8), z = (e?.z ?? z) + (R() - .5f) * (e != null ? 1.5f : 8), t = 4 + i * .4f, r = 3.2f, d = 900, s = 1.4f }); } Pts(L, "pw", "cruise"); break; }
                case "isk": { var L = new List<Pt>(); for (int i = 0; i < 1 + lv; i++) { float a = i * 2.1f; L.Add(new Pt { x = x + (i > 0 ? Cos(a) * 4 : 0), z = z + (i > 0 ? Sin(a) * 4 : 0), t = 4.5f + i * .8f, r = 5.4f, d = 1050, s = 2 }); } Pts(L); break; }
                // too fast for most air defence: three of four are never even shot at
                case "hyps": strikes.Add(new Strike { k = "pw", m = "hyps", pl = pl, x = x, z = z, st = .25f, pts = new List<Pt> { new Pt { x = x, z = z, t = 2.6f, r = 7, d = 2900, s = 2.8f } }, sx = p.sx, sz = p.sz }); break;
                // a bomb, no missile: nothing stops it in the air
                case "mop": strikes.Add(new Strike { k = "pw", m = "bomb", a = ang, pl = pl, x = x, z = z, st = -1, pts = new List<Pt> { new Pt { x = x, z = z, t = 5, r = 4.6f, d = 6500, s = 2.6f } }, sx = p.sx, sz = p.sz }); ev.Add(new Ev { k = "jets", s2 = p.nat.id == "us" ? "b2" : null, pl = pl, x = x, z = z, a = ang, n = 1 }); break;
                case "cyber": { ev.Add(new Ev { k = "emp", x = x, z = z }); foreach (var e in units) if (Foe(e.pl, pl) && (e.d.emit || e.d.mag > 0) && Hyp(e.x - x, e.z - z) < 22) e.emp = t + 25; foreach (var b in blds) if (Foe(b.pl, pl) && !b.d.neutral && Hyp(b.x - x, b.z - z) < 22) b.emp = t + 18; break; }
                case "line": { var L = new List<Pt>(); for (int i = 0; i < 7; i++) { float o = (i - 3) * 3.8f; L.Add(new Pt { x = x + Sin(ang) * o, z = z + Cos(ang) * o, t = 3.4f + i * .3f, r = 4.6f, d = 820, s = 1.7f }); } Pts(L); break; }
                case "drop": { bool g = p.nat.id == "gr", dig = p.nat.id == "ir"; var L = new List<string>(); for (int i = 0; i < 3 + lv * (g ? 1 : 3); i++) L.Add(g ? "commando" : i % 2 == 1 ? "irocket" : "conscript"); strikes.Add(new Strike { k = "drop", m = dig ? "dig" : null, a = ang, pl = pl, x = x, z = z, L = L.ToArray() }); if (!dig) ev.Add(new Ev { k = "jets", pl = pl, x = x, z = z, a = ang, n = 1, big = true }); break; }
                case "scan": zones.Add(new Zone { k = "scan", x = x, z = z, r = 24, t = 25, pl = pl }); break;
                case "fix": foreach (var u in Mine()) { u.hp = Math.Min(u.mhp, u.hp + u.mhp * .6f); ev.Add(new Ev { k = "heal", x = u.x, z = u.z, pl = pl }); } break;
                case "cash": { float g = 1000 + lv * 1000; p.money += g; p.mined += g; break; }
                case "boost": foreach (var u in Mine()) if (u.d.w != null) { u.bst = t + 14 + lv * 8; ev.Add(new Ev { k = "heal", x = u.x, z = u.z, pl = pl }); } break;
                case "fort": p.fort = t + 45; break;
                case "mines": for (int i = 0; i < 6 + lv * 6; i++) { float a = i * 2.4f, r = 1.6f * (float)Math.Sqrt(i), mx = x + Cos(a) * r, mz = z + Sin(a) * r; if (Free(mx, mz)) zones.Add(new Zone { k = "mine", x = mx, z = mz, r = 1, t = 300, arm = 2.5f, d = 420, pl = pl }); } break;
                case "jam": ev.Add(new Ev { k = "emp", x = x, z = z }); Emp(x, z, 8 + lv * 3, 8 + lv * 6, 8 + lv * 6, .35f, pl, false); break;
                case "hole": AddB("rtunnel", pl, x, z, true); break;
                case "dome": zones.Add(new Zone { k = "dome", x = x, z = z, r = 16, t = 45, pl = pl }); break;
                case "guns": { string k = p.nat.id != "tr" ? "hornet" : "falcon"; int n = k == "hornet" ? 3 : 5; for (int i = 0; i < n; i++) { var u = AddU(k, pl, Cl(p.sx + (i - n / 2f) * 4, 3, N - 3), p.sz); u.y = u.d.alt; u.life = t + (k == "hornet" ? 55 : 60); u.tmp = true; SetOrd(u, new Ord(O.AMove) { x = x + (i - n / 2f) * 3, z = z, gx = x, gz = z, hasG = true }); } break; }
            }
        }
        void Emp(float x, float z, float r, float tu, float tb, float air, int pl, bool all) { tmp2.Clear(); tmp2.AddRange(units); tmp2.AddRange(blds); foreach (var e in tmp2) { if (e.hp <= 0 || (e.U && e.d.ar == Ar.Inf) || e.d.neutral || (!all && !Foe(e.pl, pl)) || Hyp(e.x - x, e.z - z) >= r) continue; if (e.d.hover) Hurt(e, e.mhp * air, Dt.Raw, null, pl); else if (!e.d.fly) e.emp = t + (e.U ? tu : tb); } }
        readonly List<Ent> tmp2 = new List<Ent>();
        Strike MkStrike(string k, int pl, float x, float z, Ent b)
        {
            var s = new Strike { k = k, pl = pl, x = x, z = z, sx = b != null ? b.x : P[pl].sx, sz = b != null ? b.z : P[pl].sz }; var l = new List<Pt>(); void Add(float X, float Z, float T, float r, float d, float q) => l.Add(new Pt { x = X, z = Z, t = T, r = r, d = d, s = q });
            if (k == "hyper") for (int i = 0; i < 3; i++) { float a = i * 2.09f + R(); Add(x + Cos(a) * (i > 0 ? 6 : 0), z + Sin(a) * (i > 0 ? 6 : 0), 5 + i * .8f, 9.5f, 1650, 3.2f); }
            else if (k == "swarm") for (int i = 0; i < 26; i++) { float a = R() * 6.28f, r = (float)Math.Sqrt(R()) * 14; Add(x + Cos(a) * r, z + Sin(a) * r, 5 + i * .24f, 2.8f, 390, .9f); }
            else if (k == "keravnos") { float a = At(x - s.sx, z - s.sz); for (int i = 0; i < 6; i++) { float o = (i - 2.5f) * 5.2f; Add(x + Sin(a) * o, z + Cos(a) * o, 5 + i * .55f, 8, 900, 2.8f); } }
            else if (k == "salvo") for (int i = 0; i < 8; i++) { float a = i * 2.4f, r = (float)Math.Sqrt(i / 8f) * 11; Add(x + Cos(a) * r, z + Sin(a) * r, 5 + i * .6f, 7.8f, 760, 2.7f); }
            else if (k == "emp") for (int i = 0; i < 4; i++) Add(x + (i > 0 ? Cos(i * 2.1f) * 4.5f : 0), z + (i > 0 ? Sin(i * 2.1f) * 4.5f : 0), 6 + i * .6f, 5.5f, 900, 1.8f);
            s.big = 2 * P[pl].nat.swR; foreach (var p in l) { p.x = x + (p.x - x) * s.big; p.z = z + (p.z - z) * s.big; p.r *= s.big; p.s *= s.big; } if (l.Count > 0) s.pts = l; return s;
        }
        void StepZones()
        {
            for (int i = zones.Count - 1; i >= 0; i--)
            {
                if (i >= zones.Count) continue; var z = zones[i]; z.t -= DT; if (z.t <= 0) { zones.RemoveAt(i); continue; } if (z.k == "scan") continue;
                if (z.k == "dome") { for (int q = shots.Count - 1; q >= 0; q--) { var o = shots[q]; if (Foe(o.pl, z.pl) && o.go && o.w.Ice && Hyp(o.x - z.x, o.z - z.z) < z.r) { ev.Add(new Ev { k = "icept", x = o.x, z = o.z, ax = z.x, az = z.z, y = 4 }); shots.RemoveAt(q); } } continue; }
                if (z.k == "bub") { for (int q = shots.Count - 1; q >= 0; q--) { var o = shots[q]; if (Foe(o.pl, z.pl) && o.go && Hyp(o.x - z.x, o.z - z.z) < z.r) { ev.Add(new Ev { k = "icept", x = o.x, z = o.z, ax = z.x, az = z.z, y = 2.5f }); shots.RemoveAt(q); } } continue; }
                if (z.k == "mine") { if (z.arm > 0) { z.arm -= DT; continue; } if (tick % 3 == i % 3) { bool hit = false; Near(z.x, z.z, 2.4f, u => { if (Foe(u.pl, z.pl) && Hyp(u.x - z.x, u.z - z.z) < 1.3f + u.d.r) hit = true; }); if (hit) { zones.RemoveAt(i); ev.Add(new Ev { k = "boom", x = z.x, z = z.z, r = 1 }); Boom(z.x, z.z, 3.2f, z.d, Dt.Blast, null, false, null, z.pl); } } continue; }
                if (tick % 8 == i % 8) Boom(z.x, z.z, z.r, z.d * 8 * DT, z.k == "rad" ? Dt.Nuke : Dt.Toxin, null, z.k == "rad", null, z.k == "rad" ? -1 : z.pl);
            }
        }
        void StepStrikes()
        {
            for (int i = strikes.Count - 1; i >= 0; i--)
            {
                var s = strikes[i]; s.t += DT;
                if (s.k == "nuke") { if (s.t >= 8.3f && !s.e) { s.e = true; if (Stop(s.pl, s.x, s.z, 9, 12, 300, .55f)) { ev.Add(new Ev { k = "stopped", pl = s.pl, x = s.x, z = s.z }); strikes.RemoveAt(i); continue; } } if (s.t >= 9 && s.n == 0) { s.n = 1; ev.Add(new Ev { k = "nuke", x = s.x, z = s.z, r = s.big }); Boom(s.x, s.z, 6 * s.big, 3600, Dt.Nuke, null, true, null, s.pl); Boom(s.x, s.z, 14 * s.big, 1100, Dt.Nuke, null, true, null, s.pl); zones.Add(new Zone { x = s.x, z = s.z, r = 10 * s.big, t = 22, d = 12, pl = s.pl, k = "rad" }); } if (s.t > 11) strikes.RemoveAt(i); }
                else if (s.pts != null)
                {
                    while (s.n < s.pts.Count)
                    {
                        var p = s.pts[s.n]; if (!p.inc) { if (s.t < p.t - 1) break; Inc(s, p); } for (int q = s.n; q < s.pts.Count; q++) { var o = s.pts[q]; if (!o.inc && s.t >= o.t - 1) Inc(s, o); if (s.t < o.t - 1) break; } if (s.t < p.t) break; s.n++; if ((s.st == 0 || s.st > 0 && R() < s.st) && Shield(s.pl, p.x, p.z)) continue; ev.Add(new Ev { k = "mhit", x = p.x, z = p.z, r = p.s, s = s.k }); Boom(p.x, p.z, p.r, p.d, s.k == "rain" ? Dt.Blast : Dt.Nuke, null, true, null, s.pl);
                    }
                    if (s.k == "emp" && !s.e && s.t >= 4) { s.e = true; ev.Add(new Ev { k = "emp", x = s.x, z = s.z }); Emp(s.x, s.z, 17 * s.big, 20, 28, .6f, s.pl, true); } if (s.n >= s.pts.Count && (s.k != "emp" || s.e)) strikes.RemoveAt(i);
                }
                else if (s.k == "sat") { if (s.t >= 3 && !s.e) { s.e = true; ev.Add(new Ev { k = "beam", x = s.x, z = s.z }); } if (s.t >= 3 && tick % 4 == 0) { float a = (s.t - 3) * 1.5f, r = Math.Min(5, (s.t - 3) * .9f) * s.big; Boom(s.x + Cos(a) * r, s.z + Sin(a) * r, 5.2f * s.big, 215, Dt.Nuke, null, true, null, s.pl); } if (s.t > 9) strikes.RemoveAt(i); }
                else if (s.k == "barrage") { if (s.t >= 2.5f + s.n * s.gap) { float a = R() * 6.28f, r = (float)Math.Sqrt(R()) * s.r, x = s.x + Cos(a) * r, z = s.z + Sin(a) * r; if (!Shield(s.pl, x, z)) { ev.Add(new Ev { k = "hit", s = "arty", x = x, z = z, big = true }); Boom(x, z, 2.9f, s.d, Dt.Blast, null, true, null, s.pl); } if (++s.n >= s.c) strikes.RemoveAt(i); } }
                else if (s.k == "run") { float T0 = 2.5f - (s.c - 1) / 2f * s.gap; void At1(int n, out float X, out float Z) { float o = (n - (s.c - 1) / 2f) * s.st, w = s.w > 0 ? (n % 3 - 1) * s.w : 0; X = s.x + Sin(s.a) * o + Cos(s.a) * w; Z = s.z + Cos(s.a) * o - Sin(s.a) * w; } while (s.inc < s.c && s.t >= T0 + s.inc * s.gap) { At1(s.inc++, out float X, out float Z); ev.Add(new Ev { k = "in", x = X, z = Z, s = "run", s2 = "bombs", a = s.a, pl = s.pl }); } while (s.n < s.c && s.t >= T0 + .8f + s.n * s.gap) { At1(s.n, out float x, out float z); s.n++; ev.Add(new Ev { k = "mhit", x = x, z = z, r = s.q, s = "run" }); Boom(x, z, s.r, s.d, Dt.Nuke, null, true, null, s.pl); } if (s.n >= s.c) strikes.RemoveAt(i); }
                else if (s.k == "drop") { if (s.t > 2.6f) { for (int j = 0; j < s.L.Length; j++) { var u = AddU(s.L[j], s.pl, s.x + (j % 5 - 2) * 2.1f + (R() - .5f), s.z + (j / 5 - .5f) * 2.3f + (R() - .5f)); if (!Free(u.x, u.z)) Unstick(u); u.px = u.x; u.pz = u.z; SetOrd(u, new Ord(O.Idle)); if (s.m == null) { u.para = 1.9f + j * .12f; u.y = u.para * 5.5f; u.h = s.a; } else { if (j == 0) ev.Add(new Ev { k = "dig", x = s.x, z = s.z, pl = s.pl }); ev.Add(new Ev { k = "pop", x = u.x, z = u.z }); } } strikes.RemoveAt(i); } } else strikes.RemoveAt(i);
            }
        }
        void Inc(Strike s, Pt p) { p.inc = true; if (s.k == "swarm") { Ent b = null; float bd = 7; foreach (var e in units) if (Foe(e.pl, s.pl) && !e.d.fly) { float d = Hyp(e.x - p.x, e.z - p.z); if (d < bd) { bd = d; b = e; } } foreach (var e in blds) if (Foe(e.pl, s.pl)) { float d = Hyp(e.x - p.x, e.z - p.z); if (d < bd) { bd = d; b = e; } } if (b != null) { p.x = b.x; p.z = b.z; } } ev.Add(new Ev { k = "in", x = p.x, z = p.z, s = s.k, s2 = s.m, a = At(p.x - s.sx, p.z - s.sz), r = p.s, pl = s.pl }); }
    }
}

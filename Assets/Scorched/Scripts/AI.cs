using System;
using System.Collections.Generic;

namespace Scorched
{
    /// <summary>The computer opponent: builds, trains, attacks in waves, holds houses, uses powers. It plays by the same rules and orders as a person.</summary>
    public partial class AI
    {
        readonly Sim S; public readonly int pl; public float every = 1, first = 240, grow = 1; float tm, last, startV, capT, nab, holdT, navT, spec; int wave, noSea; bool go; public string want; int target = -1;
        readonly List<Ent> me = new List<Ent>(), mu = new List<Ent>(), army = new List<Ent>();
        public AI(Sim s, int p, float first = 240, float grow = 1, float every = 1, int wits = 2) { this.wits = wits; S = s; pl = p; this.first = first; this.grow = grow; this.every = every; tm = s.R(); }
        /// <summary>Difficulty: income, first attack, how big the waves get, how often it thinks.</summary>
        public static readonly (float inc, float first, float grow, float every, int wits)[] Level = { (.7f, 460, 1.3f, 1.6f, 0), (1, 330, 1, 1, 1), (1.35f, 230, .95f, .6f, 2) };
        static float Hy(float a, float b) => (float)Math.Sqrt(a * a + b * b);
        bool Spot(string k, float cx, float cz, float min, float max, out float X, out float Z) { for (float r = min; r < max; r += 1.5f) { float a0 = S.R() * 6.28f; for (int i = 0; i < 18; i++) { float a = a0 + i * .349f, x = cx + (float)Dm.Cos(a) * r, z = cz + (float)Dm.Sin(a) * r; if (S.CanPlace(k, pl, x, z)) { X = x; Z = z; return true; } } } X = Z = 0; return false; }
        int C(string k) { int n = 0; foreach (var b in me) if (b.k == k) n++; return n; }
        Ent Done(string k) { foreach (var b in me) if (b.k == k && b.prog >= 1) return b; return null; }
        int All(string k) { int n = 0; foreach (var u in mu) if (u.k == k) n++; foreach (var b in me) foreach (var q in b.make) if (q.u == k) n++; return n; }
        static readonly int[] one = new int[1]; int[] One(Ent u) { one[0] = u.id; return one; }
        static int[] Ids(List<Ent> l) { var r = new int[l.Count]; for (int i = 0; i < r.Length; i++) r[i] = l[i].id; return r; }
        string Roll(Wt[] a, bool late) { var P = S.P[pl]; float s = 0; foreach (var x in a) if (P.rank >= Sim.RankOf(P, x.k)) s += (late ? x.b : x.a) * Fits(x.k); if (s <= 0) return null; float r = S.R() * s; foreach (var x in a) { if (P.rank < Sim.RankOf(P, x.k)) continue; r -= (late ? x.b : x.a) * Fits(x.k); if (r <= 0) return x.k; } return a[0].k; }

        void Rally(out float rx, out float rz) { var P = S.P[pl]; float hx = P.sx, hz = P.sz, fx = ex, fz = ez, L = Hy(fx - hx, fz - hz); rx = hx + (fx - hx) * .17f; rz = hz + (fz - hz) * .17f; if (L > 0) { rx = hx + (fx - hx) / L * 24; rz = hz + (fz - hz) / L * 24; } if (!S.Free(rx, rz)) { rx = hx + (S.N / 2f - hx) * .2f; rz = hz + (S.N / 2f - hz) * .2f; } }
        public void Step()
        {
            tm -= Sim.DT; tac -= Sim.DT; if (tm > 0 && !(wits > 0 && tac <= 0) || S.winner >= 0) return; var P = S.P[pl]; if (P.dead) return; me.Clear(); mu.Clear(); foreach (var b in S.blds) if (b.pl == pl && !b.d.neutral) me.Add(b); foreach (var u in S.units) if (u.pl == pl) mu.Add(u); if (wits > 0 && tac <= 0 && target >= 0) { tac = wits > 1 ? .5f : 1; Rally(out var qx, out var qz); Tactics(qx, qz); if (tm > 0) return; } if (tm > 0) return; tm = every; float hx = P.sx, hz = P.sz, t = S.t;
            // whom to fight: the nearest enemy that has been found
            Aim(hx, hz, t); if (target < 0) return; Scouts(t); float fx = ex, fz = ez; string GT = Array.IndexOf(P.nat.blds, "iflak") >= 0 ? "iflak" : "rtunnel";
            Ent idleB = null; int builders = 0, busy = 0; foreach (var u in mu) if (u.d.builder) { builders++; if (u.ord.k == O.Idle) idleB = idleB ?? u; if (u.ord.k == O.Repair) busy++; }
            foreach (var b in me) if (b.prog < 1) { bool on = false; foreach (var u in mu) if (u.d.builder && u.ord.k == O.Repair && (u.ord.t == b.id || u.q.Exists(q => q.t == b.id))) on = true; if (!on && idleB != null) { S.Repair(pl, One(idleB), b.id); idleB = null; } }
            if (idleB != null) foreach (var b in me) if (b.prog >= 1 && b.hp < b.mhp * .6f && t - b.hitT > 4) { S.Repair(pl, One(idleB), b.id); idleB = null; break; }
            // what to build next
            want = null; if (C("ihq") == 0 && P.money > 2600) want = "ihq"; else { bool rs = false; foreach (var b in me) if (b.prog < 1 && b.k == "ipower") rs = true; if (P.low && !rs) want = "ipower"; else foreach (var (k, n) in new[] { ("ipower", 1), ("isupply", 1), ("ibarracks", 1), ("ifactory", 1), ("ipower", 2), (GT, 1), ("idock", S.map.Ships && noSea < 6 ? 1 : 0), ("iair", 1), (GT, 2), ("ipower", 3), ("isupply", 2), ("ifactory", 2), ("isilo", S.noSup ? 0 : 1), ("ipower", 4), (GT, 4), ("ipower", 5) }) if (Array.IndexOf(P.nat.blds, k) >= 0 && C(k) < n) { want = k; break; } if (want == null && t > 300 && P.money > 5000 && C("iammo") == 0) want = "iammo"; if (want != "ipower" && C("iammo") == 0 && C("ibarracks") > 0) want = "iammo"; }
            // something hits us and nobody sees it: a radar has to go there
            if ((int)t % 3 == 0) { Ent hit = null; foreach (var u in mu) if (t - u.hitT < 4 && u.hitBy != 0 && u.k != "radar") { var h = S.Get(u.hitBy); if (h != null && h.d.drone && !S.Sees(pl, h)) { hit = u; break; } } if (hit != null) { Ent r = null; float bd = 1e9f; foreach (var u in mu) if (u.d.detect && !u.d.ship) { float d = Hy(u.x - hit.x, u.z - hit.z); if (d < bd) { bd = d; r = u; } } if (r != null && bd > 14) S.Move(pl, One(r), hit.x + (hx - hit.x) * .12f, hit.z + (hz - hit.z) * .12f); } }
            // the superweapon is loaded: now ammunition is put aside for it
            bool launch = false; foreach (var b in me) if (b.d.sw != null && b.prog >= 1 && b.sw < 60 && !P.low) launch = true; float val0 = 0; foreach (var u in mu) if (u.d.w != null) val0 += u.d.cost / u.d.num;
            // ammunition: a truck when the store runs low; a drone looks for targets; long-range rockets shoot at what somebody sees
            { var dp = Done("iammo"); if (dp != null && (launch && P.ammo + All("atruck") * Real.Truck < P.nat.swCost + 800 && P.money > 1500 && val0 > 3500 && All("atruck") < 4)) S.Train(pl, dp.id, "atruck"); var mk = Array.IndexOf(P.nat.air, "recon") >= 0 ? Done("iair") : Done("ifactory"); if (mk != null && t > 280 && All("recon") == 0 && P.money > 2500 && (!found || launch || All("longbow") > 0 || All("stormrack") > 0 || All("rockettruck") > 1)) S.Train(pl, mk.id, "recon"); foreach (var u in mu) { if (u.k == "recon" && u.ord.k == O.Idle && S.R() < .25f) S.Move(pl, One(u), hx + (fx - hx) * (.7f + S.R() * .4f) + (S.R() - .5f) * 40, hz + (fz - hz) * (.7f + S.R() * .4f) + (S.R() - .5f) * 40); else if (u.d.w != null && wits == 0 && u.d.w.rg > 70 && !u.d.sup && u.ord.k == O.Idle && P.ammo > 500) { Ent q = null; float bv = 0; foreach (var b in S.blds) if (b.pl >= 0 && S.Foe(pl, b.pl) && S.Sees(pl, b)) { float d = S.Dist(u, b); if (d < u.d.w.rg - 1 && d > u.d.w.min && b.d.cost > bv) { bv = b.d.cost; q = b; } } if (q != null) S.Attack(pl, One(u), q.id); } } }
            // nothing fires without ammunition: a truck is ordered in time, and the money for it is put aside
            float shells = 0; { var dp = Done("iammo"); float low = K[7] * (val0 > 9000 ? 1.5f : 1); int on = All("atruck"); if (dp != null && !launch && P.ammo + on * Real.Truck < low && t > 90) { if (P.money >= P.U["atruck"].cost) S.Train(pl, dp.id, "atruck"); else shells = P.U["atruck"].cost; } }
            if (want == "isilo" && t < K[10]) want = P.money > 6500 ? want : null;
            float hold = 0; if (want != null)
            {
                var d = P.B[want]; bool ok = S.ReqOk(pl, want); hold = ok ? d.cost : 0; if (P.money >= d.cost && ok && busy < Math.Max(1, builders) && idleB != null)
                {
                    bool got = false; float X = 0, Z = 0; if (d.drop) { Pile pi = null; float bd = 1e9f; foreach (var p in S.piles) { if (p.amt <= 2000) continue; bool near = false; foreach (var b in me) if (b.d.drop && Hy(b.x - p.x, b.z - p.z) < 14) near = true; float q = Hy(p.x - hx, p.z - hz); if (!near && q < bd) { bd = q; pi = p; } } if (pi != null) { got = Spot(want, pi.x, pi.z, 6.5f, 13, out X, out Z); if (!got && !S.Seen(pl, pi.x, pi.z)) { S.Move(pl, One(idleB), pi.x + 3, pi.z + 3); hold = 0; } } }
                    else if (d.gun != null) { double a = Dm.Atan2(fz - hz, fx - hx) + (S.R() - .5f) * 1.9f; got = Spot(want, hx + (float)Dm.Cos(a) * 17, hz + (float)Dm.Sin(a) * 17, 0, 9, out X, out Z); } else if (want == "idock") { got = Spot(want, hx, hz, 12, S.N * .45f, out X, out Z); if (!got) noSea++; } else got = Spot(want, hx, hz, 8, 30, out X, out Z); if (got) S.Build(pl, One(idleB), want, X, Z);
                }
            }
            float save = shells; float Spare() => P.money - save - (P.money > 7000 ? 0 : Math.Min(hold, wave > 0 && (wits == 0 || t - P.alarm < 20) ? hold * K[9] : hold)); var hq = Done("ihq"); if (hq != null && All("dozer") < (t > 200 ? 2 : 1) && hq.make.Count == 0 && Spare() >= (All("dozer") > 0 ? 900 : 0)) S.Train(pl, hq.id, "dozer"); foreach (var b in me) if (b.k == "isupply" && b.prog >= 1 && All("itruck") < C("isupply") * 3 && b.make.Count == 0) S.Train(pl, b.id, "itruck"); if (Done("isupply") != null) foreach (var u in mu) if (u.k == "itruck" && u.ord.k == O.Idle) S.Harvest(pl, One(u), 0);
            bool late = t > 420; army.Clear(); float val = 0, mv = 0; foreach (var u in mu) if (u.d.w != null) { float c = u.d.cost / u.d.num; mv += c; if (!u.tmp && !u.d.ship && (!u.d.fly || u.d.hover)) { army.Add(u); val += c; } }
            float navy = 0; int ships = 0; foreach (var u in mu) if (u.d.ship) { navy += u.d.cost; ships++; }
            // the fleet: first other ships and shipyards, then whatever stands near the coast
            if (ships > 0 && t > navT) { navT = t + 12; foreach (var u in mu) if (u.d.ship && u.d.w != null && u.ord.k == O.Idle) { Ent q = null; float bd = 1e9f; void Look(Ent e, float w) { float d = Hy(e.x - u.x, e.z - u.z) * w; if (d < bd) { bd = d; q = e; } } foreach (var e in S.units) if (e.d.ship && S.Foe(e.pl, pl) && S.Sees(pl, e)) Look(e, .5f); if (ships >= 2 || go) foreach (var b in S.blds) if (S.Foe(b.pl, pl) && !b.d.neutral && Kn(b)) Look(b, b.k == "idock" ? .4f : 1); if (q != null) S.Move(pl, One(u), q.x, q.z, true); else if (ships >= 2 || go) S.Move(pl, One(u), ex, ez, true); } }
            bool makes = false; foreach (var b in me) if (b.prog >= 1 && Array.IndexOf(b.d.mk, P.nat.sup) >= 0) makes = true; bool sv = P.rank >= 5 && makes && !S.SupAlive(pl, false);
            // radar hunters, jammers and the vehicle against drones: one at a time, and the money for it is put aside
            if (t > spec && val > 3000) foreach (var b in me) { if (b.prog < 1 || b.make.Count > 1 || (b.k == "iair") != (Array.IndexOf(P.nat.air, "wildj") >= 0 && All("wildj") < 1 && t > 400 && P.rank >= 2)) continue; string x = Special(b, t); if (x == null || P.rank < Sim.RankOf(P, x)) continue; float c = P.U[x].cost; if (Spare() >= c) { if (S.Train(pl, b.id, x)) spec = t + 80; } else save += c * .7f; break; }
            foreach (var b in me)
            {
                if (b.prog < 1 || b.d.mk.Length == 0 || b.make.Count >= (P.money > 6000 ? 3 : 1)) continue; if (b.k == "ibarracks" && P.rank >= Sim.RankOf(P, P.nat.hero) && !S.SupAlive(pl, true) && t > 240 && Spare() >= P.U[P.nat.hero].cost) { S.Train(pl, b.id, P.nat.hero); continue; } if (b.k == "ifactory" && t > 200 && All("radar") < (t > 420 ? 2 : 1) && Spare() >= P.U["radar"].cost + 600) { S.Train(pl, b.id, "radar"); continue; }
 string k = b.k == "ibarracks" ? Roll(P.nat.aiBar, late) : b.k == "ifactory" ? Roll(P.nat.aiFac, late) : b.k == "iair" ? Roll(P.nat.aiAir, late) : b.k == "idock" ? navy < 9000 ? P.rank >= 3 && S.R() < .35f ? "destroyer" : P.rank >= 2 && S.R() < .6f ? "frigate" : "boat" : null : null; if (k == "aegis" && All(k) >= 4) k = "mauler"; if (k == "apc" && All(k) >= 2) k = "mauler";
                if (sv) { float c = P.U[P.nat.sup].cost; if (Array.IndexOf(b.d.mk, P.nat.sup) >= 0 && P.money >= c) { S.Train(pl, b.id, P.nat.sup); continue; } if (P.money < c + 1200 && mv > 4500) continue; } if (k != null && Spare() >= P.U[k].cost && !(S.surv != null && mv > 13000 + 1300 * S.surv.wave)) S.Train(pl, b.id, k); // in survival nobody marches off, so the army needs a limit
            }
            if (late && P.money > 3500) foreach (var up in Data.Ups) if (!P.ups.ContainsKey(up.id)) { var b = Done(up.at); if (b != null && b.make.Count < 3 && !(up.id == "overload" && !P.low)) { S.Train(pl, b.id, up.id); break; } }
            // army
            Rally(out float rx, out float rz); foreach (var b in me) if (b.d.mk.Length > 0 && !b.rally && !b.d.drop && b.d.pads == 0 && b.k != "ihq") { b.rally = true; b.rx = rx; b.rz = rz; }
            if (wits == 0 && t - P.alarm < 3 && Hy(P.ax - hx, P.az - hz) < 48) { var near = army.FindAll(u => Hy(u.x - P.ax, u.z - P.az) < 75 && (u.ord.k == O.Idle || (u.ord.k == O.AMove && !go))); if (near.Count > 0) S.Move(pl, Ids(near), P.ax, P.az, true); }
            if (wits == 0 && t > 100 && (int)t % 8 == 0 && t > capT) { Ent d = null; float bd = 1e9f; foreach (var b in S.blds) if (b.k == "derrick" && !S.Ally(b.pl, pl)) { float q = Hy(b.x - hx, b.z - hz); if (q < bd) { bd = q; d = b; } } if (d != null && bd < S.N * .75f) { var g = army.FindAll(u => u.d.cap && u.ord.k == O.Idle); if (g.Count > 3) g.RemoveRange(3, g.Count - 3); if (g.Count > 0) { capT = t + 45; foreach (var u in g) u.cp = true; S.Move(pl, Ids(g), d.x, d.z + 3.4f, true); } } }
            // a few soldiers hold the house nearest to the way in
            if (t > 150 && t > holdT && !go) { holdT = t + 40; Ent h = null; float bd = 46; foreach (var b in S.blds) if (b.d.neutral && b.d.hold > 0 && b.pl < 0) { float q = Hy(b.x - rx, b.z - rz); if (q < bd) { bd = q; h = b; } } int held = 0; foreach (var b in S.blds) if (b.pl == pl && b.inside != null && !b.U) held++; if (h != null && held < 2) { var g = army.FindAll(u => u.d.ar == Ar.Inf && u.ord.k == O.Idle && !u.cp); if (g.Count >= 7) { g.RemoveRange(4, g.Count - 4); S.Enter(pl, Ids(g), h.id); } } }
            float need = (2600 + wave * 2300) * grow; if (wits == 0 && !go && t > first && val > Math.Min(need, 17000) && t - last > 50) { go = true; wave++; last = t; startV = val; foreach (var a in army) if (a.k == "apc" && a.d.hold > 0 && a.Room > 0) { var g = army.FindAll(u => u.d.ar == Ar.Inf && u.ord.k == O.Idle && Hy(u.x - a.x, u.z - a.z) < 20); if (g.Count > 5) g.RemoveRange(5, g.Count - 5); if (g.Count > 0) { S.Enter(pl, Ids(g), a.id); a.ord.wait = t + 9; } } }
            if (wits == 0 && go)
            {
                float cx = 0, cz = 0; int n = 0; foreach (var u in army) if (!u.cp) { cx += u.x; cz += u.z; n++; } cx /= Math.Max(1, n); cz /= Math.Max(1, n); Ent tg = null; float bd = 1e9f; foreach (var b in S.blds) if (b.pl == target && !b.d.neutral && Kn(b)) { float q = Hy(b.x - cx, b.z - cz); if (q < bd) { bd = q; tg = b; } }
                float X = tg != null ? tg.x : ex, Z = tg != null ? tg.z : ez; { var g = army.FindAll(u => u.ord.k == O.Idle && !(u.ord.wait > t) && (!u.cp || bd < 30) && !(t - last > 25 && Hy(u.x - hx, u.z - hz) < 22 && val < startV)); if (g.Count > 0) S.Move(pl, Ids(g), X + (S.R() - .5f) * 6, Z + (S.R() - .5f) * 6, true); foreach (var a in army) if (a.k == "apc" && a.inside != null && Hy(a.x - X, a.z - Z) < 20) S.Evac(pl, a.id); } foreach (var q in mu) if ((q.k == "radar" || q.k == "ewar") && n > 2 && Hy(q.x - cx, q.z - cz) > 14 && (q.ord.k == O.Idle || Hy(q.ord.x - cx, q.ord.z - cz) > 20)) S.Move(pl, One(q), cx + (hx - cx) * .06f, cz + (hz - cz) * .06f); if (val < startV * .32f || t - last > 210 + (S.N > 230 ? Hy(fx - hx, fz - hz) * .5f : 0)) { go = false; last = t; var g = army.FindAll(u => Hy(u.x - fx, u.z - fz) > 35); if (g.Count > 0) S.Move(pl, Ids(g), rx, rz); }
            }
            // planes against radar: two at the nearest one that transmits
            { var W = mu.FindAll(u => u.k == "wildj" && u.air == 0 && u.ammo >= 2 && u.ord.k == O.Idle); if (W.Count > 0) { Ent q = null; float bd = S.N * .8f; foreach (var e in S.units) if (S.Hears(pl, e)) { float d = Hy(e.x - hx, e.z - hz); if (d < bd) { bd = d; q = e; } } if (q != null) S.Attack(pl, Ids(W), q.id); } }
            var J = mu.FindAll(u => u.d.fly && !u.d.hover && !u.d.w.arm && u.air == 0 && u.ammo >= 2 && u.ord.k == O.Idle); if (J.Count >= 2) { Ent q = null; foreach (var u in S.units) if (S.Foe(u.pl, pl) && !u.d.fly && u.d.ar != Ar.Inf && S.Sees(pl, u) && Hy(u.x - hx, u.z - hz) < S.N * .8f && (q == null || u.d.cost > q.d.cost)) q = u; if (q == null) foreach (var b in S.blds) if (b.pl == target && !b.d.neutral && b.d.gun == null && Kn(b)) { q = b; break; } if (q != null) S.Attack(pl, Ids(J), q.id); }
            // the hero
            foreach (var h in mu) if (h.d.hero && h.hc <= 0)
                {
                    Ent q = null; float qs = 0; bool seen = h.d.hab == "mark" || h.d.hab == "hack" || h.d.hab == "hive"; if (seen) { foreach (var u in S.units) if (S.Foe(u.pl, pl) && !u.d.fly && u.d.ar != Ar.Inf && !(h.d.hab == "hack" && u.d.sup) && S.Sees(pl, u) && S.Dist(h, u) < h.d.hrg - 1 && u.d.cost > qs) { qs = u.d.cost; q = u; } if (q == null && h.d.hab == "hive") foreach (var b in S.blds) if (S.Foe(b.pl, pl) && S.Vis(pl, b.x, b.z) && S.Dist(h, b) < 28) q = b; if (q != null) S.HeroAb(pl, h.id, q.x, q.z); continue; }
                    if (h.d.hself) { int foes = 0; foreach (var u in S.units) if (S.Foe(u.pl, pl) && S.Sees(pl, u) && Hy(u.x - h.x, u.z - h.z) < 18) foes++; if (foes > 2 && t - h.hitT < 4 || foes > 5) S.HeroAb(pl, h.id, h.x, h.z); continue; }
                    if (h.d.hab == "jump") { if (go) foreach (var b in S.blds) if (S.Foe(b.pl, pl) && !b.d.neutral && S.Dist(h, b) < 22 && S.Dist(h, b) > 5 && Kn(b)) { q = b; break; } if (q != null) S.HeroAb(pl, h.id, q.x, q.z); }
                    else if (go) { var u = army.Find(a => !a.d.fly && a != h && Hy(a.x - fx, a.z - fz) < 45 && Hy(a.x - h.x, a.z - h.z) > 30); if (u != null) S.HeroAb(pl, h.id, u.x + 2, u.z + 2); }
                }
            // big weapons and powers
            Ent sw = null; foreach (var b in me) if (b.d.sw != null && b.prog >= 1 && b.sw <= 0) sw = b; if (sw != null && !P.low && P.ammo >= P.nat.swCost) { var q = Best(9, false); if (q != null) S.Super(pl, sw.id, q.x, q.z); }
            if (P.pts > 0) { var L = new List<Pw>(); foreach (var a in P.nat.pw) if (P.rank >= a.rank && P.Ab(a.id) < a.lv) L.Add(a); L.Sort((a, b) => b.rank.CompareTo(a.rank)); if (L.Count > 0 && (P.rank >= 5 || L[0].rank >= 3 || P.rank < 3 || P.pts > 1)) S.Learn(pl, (L[0].rank == 5 ? L[0] : L[(int)(S.R() * Math.Min(3, L.Count))]).id); }
            foreach (var a in P.nat.pw)
            {
                if (P.Ab(a.id) == 0 || P.Cd(a.id) > 0 || t < nab || P.ammo < a.Cost + (t - P.alarm < 5 ? 200 : K[8]) || launch && a.rank > 2 && P.ammo < P.nat.swCost + a.Cost) continue; bool g = false; float X = 0, Z = 0; void To(Ent e) { if (e == null) return; g = true; X = e.x; Z = e.z; }
                switch (a.ty)
                {
                    case "arty": case "strike": case "carpet": case "storm": case "heavy": case "prec": case "raid": case "ball": case "line": case "cruise": case "isk": case "hyps": case "mop": To(Best(8, true)); break; case "cyber": if (go) To(Best(14, true)); break; case "jam": if (go || t - P.alarm < 4) To(Best(10, true)); break; case "guns": To(Best(8, false)); break; case "cash": g = true; break; case "fort": g = t - P.alarm < 3; break; case "scan": if (go) { g = true; X = fx; Z = fz; } break;
                    case "boost": case "fix": case "dome": { var F = army.FindAll(u => t - u.hitT < 3); if (F.Count > 4) To(F[F.Count / 2]); break; } case "mines": if (t - P.alarm < 5) { g = true; X = P.ax + (fx - hx) * .06f; Z = P.az + (fz - hz) * .06f; } break; case "drop": case "hole": if (go) { var u = army.Find(q => !q.d.fly && Hy(q.x - fx, q.z - fz) < 48); if (u != null) { g = true; X = u.x + 2; Z = u.z + 2; } } break;
                }
                if (g && S.Ability(pl, a.id, X, Z)) { nab = t + 9; break; }
            }
        }
        /// <summary>Drones in the air call for the vehicle that stops them, radars for missiles against radar.</summary>
        string Special(Ent b, float t)
        {
            var P = S.P[pl]; bool Mk(string k) => Array.IndexOf(b.d.mk, k) >= 0; if (t < 240 || !Mk("cdrone") && !Mk("wildj")) return null;
            if (Mk("cdrone") && All("cdrone") < (t > 700 ? 2 : 1)) foreach (var u in S.flyers) if (u.d.drone && u.d.w != null && S.Foe(pl, u.pl) && t < u.spot + 40) return "cdrone";
            if (t < 400) return null; int n = 0; if (Mk("aegis") && All("aegis") < 1 && t > 420 && P.rank >= Sim.RankOf(P, "aegis") && !((int)(t / 90) % 2 == 0 && Mk("ewar"))) return "aegis"; foreach (var u in S.units) if (S.Foe(pl, u.pl) && S.Hears(pl, u)) n++; if (n > 0) { if (Mk("wildj") && All("wildj") < (t > 700 ? 2 : 1)) return "wildj"; if (Mk("wildt") && All("wildt") < 1) return "wildt"; if (Mk("ewar") && All("ewar") < 1 && t > 500) return "ewar"; } return null;
        }
        /// <summary>The enemy spot with the most value around it and few of ours.</summary>
        Ent Best(float r, bool un)
        {
            Ent q = null; float qs = 0; void Try(Ent b) { if (!S.Foe(b.pl, pl) || b.d.neutral || b.d.fly) return; if (b.U ? !S.Sees(pl, b) : un ? !S.Sees(pl, b) : !Kn(b)) return; float s = 0; foreach (var c in S.blds) if (S.Foe(c.pl, pl) && !c.d.neutral && Kn(c) && Hy(c.x - b.x, c.z - b.z) < r) s += c.d.cost; foreach (var c in S.units) if (Hy(c.x - b.x, c.z - b.z) < r && (!S.Foe(c.pl, pl) || S.Sees(pl, c))) s += S.Foe(c.pl, pl) ? c.d.cost * .8f : -c.d.cost * 1.5f; if (s > qs) { qs = s; q = b; } }
            foreach (var b in S.blds) Try(b); if (un) foreach (var u in S.units) Try(u); return qs > 1500 ? q : null;
        }
    }
}

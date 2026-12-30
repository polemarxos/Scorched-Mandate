using System;
using System.Collections.Generic;

namespace Scorched
{
    /// <summary>What the computer knows. Like a person it knows the starting places of the map, but not who stands there: it sends a scout, and it remembers the buildings that somebody has seen.</summary>
    public partial class AI
    {
        readonly SortedDictionary<int, Mem> bk = new SortedDictionary<int, Mem>(); /* enemy buildings that have been seen, kind: whose */ float ex, ez /* where the enemy is, or is looked for */, ux, uz, uT = -1, scT; int scout; bool found; List<Spot> places;
        public string Eyes { get { var u = S.Get(scout); return $"{(found ? "found" : "looking")} {ex:0},{ez:0} scout {(u == null ? "-" : $"{u.k} {u.x:0},{u.z:0} {u.ord.k}")} known {bk.Count}"; } }
        bool Kn(Ent b) => bk.ContainsKey(b.id);
        bool Has(int q) { foreach (var m in bk.Values) if (m.kind == q) return true; return false; }
        void Learn()
        {
            foreach (var b in S.blds) if (b.pl >= 0 && !b.d.neutral && !bk.ContainsKey(b.id) && S.Foe(pl, b.pl) && S.Sees(pl, b)) bk[b.id] = new Mem { id = b.id, kind = b.pl, x = b.x, z = b.z, v = b.d.cost, aa = b.k == "ihq" };
            gone.Clear(); foreach (var m in bk.Values) { var b = S.Get(m.id); if (b == null || b.hp <= 0 || !S.Foe(pl, b.pl)) gone.Add(m.id); } foreach (int i in gone) bk.Remove(i);
        }
        /// <summary>Whom to fight and where to go.</summary>
        void Aim(float hx, float hz, float t)
        {
            Learn(); bool ok = target >= 0 && !S.P[target].dead && S.Foe(pl, target); if (!ok || bk.Count > 0 && !Has(target))
            {
                float bd = 1e9f; int q = -1; foreach (var m in bk.Values) { float d = Hy(m.x - hx, m.z - hz); if (d < bd) { bd = d; q = m.kind; } } if (q >= 0) target = q; else if (!ok) { target = -1; int n = 0; foreach (var p in S.P) if (!p.dead && S.Foe(pl, p.i)) n++; int k = (int)(S.R() * n); foreach (var p in S.P) if (!p.dead && S.Foe(pl, p.i) && k-- == 0) target = p.i; }
            }
            if (target < 0) return; found = false; { Mem c = null; foreach (var m in bk.Values) if (m.kind == target && (c == null || m.aa && !c.aa || m.aa == c.aa && m.v > c.v)) c = m; if (c != null) { found = true; ex = c.x; ez = c.z; uT = -1; return; } }
            if (places == null) { places = new List<Spot>(); foreach (var s in S.map.start) foreach (var q in S.map.Fold(s.x, s.z)) places.Add(new Spot { x = q.x, z = q.z }); }
            float best = 1e9f; foreach (var s in places) { if (S.Seen(pl, s.x, s.z)) continue; bool own = false; foreach (var p in S.P) if (S.Ally(p.i, pl) && Hy(p.sx - s.x, p.sz - s.z) < 14) own = true; if (own) continue; float d = Hy(s.x - hx, s.z - hz); if (d < best) { best = d; ex = s.x; ez = s.z; } } if (best < 1e8f) { uT = -1; return; }
            // every starting place has been looked at: search the rest of the map
            if (uT < 0 || t > uT || S.Vis(pl, ux, uz)) { for (int i = 0; i < 60; i++) { float x = 6 + S.R() * (S.N - 12), z = 6 + S.R() * (S.N - 12); if (!S.Free(x, z) || S.Vis(pl, x, z) || i < 45 && S.Seen(pl, x, z)) continue; ux = x; uz = z; break; } if (uT < 0 && ux == 0) { ux = uz = S.N / 2f; } uT = t + 75; } ex = ux; ez = uz;
        }
        /// <summary>One quick unit goes and looks as long as no enemy building is known.</summary>
        void Scouts(float t)
        {
            var u = scout != 0 ? S.Get(scout) : null; if (found) { scout = 0; return; } if (u == null || u.hp <= 0 || u.box != 0)
            {
                scout = 0; if (t < 30 || t < scT) return; u = null; foreach (var q in mu) if (q.d.w != null && !q.d.fly && !q.d.ship && !q.d.hero && !q.d.sup && q.box == 0 && !q.cp && q.d.w.min <= 0 && q.d.cost / q.d.num < 900 && !duty.ContainsKey(q.id) && !hurt.ContainsKey(q.id) && (q.ord.k == O.Idle || q.ord.k == O.AMove) && (u == null || q.d.sp > u.d.sp)) u = q; if (u == null) return; scout = u.id; scT = t + 40;
            }
            if (u.ord.k == O.Idle || Hy(u.ord.gx - ex, u.ord.gz - ez) > 8 && Hy(u.ord.x - ex, u.ord.z - ez) > 8) S.Move(pl, One(u), ex, ez);
        }
    }
}

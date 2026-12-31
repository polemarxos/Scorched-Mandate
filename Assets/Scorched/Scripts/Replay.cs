using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace Scorched
{
    /// <summary>Everything that decides how a battle begins. The same plan always gives the same battle.</summary>
    public class Plan
    {
        public int seed, money = 8000, sky, mode, lvl = 2; public string map = "basin"; public bool sup = true; public Seat[] seats = new Seat[0];
        public void Put(BinaryWriter w) { w.Write(seed); w.Write(map); w.Write(money); w.Write((byte)sky); w.Write(sup); w.Write((byte)mode); w.Write((byte)lvl); w.Write((byte)seats.Length); foreach (var s in seats) { w.Write(s.nat); w.Write((byte)s.doc); w.Write(s.wild); w.Write((byte)s.team); w.Write((byte)s.diff); w.Write((sbyte)s.spot); w.Write(s.human); w.Write(s.inc); w.Write((sbyte)s.color); w.Write(s.name); w.Write(s.pid); } }
        public static Plan Get(BinaryReader r) { var p = new Plan { seed = r.ReadInt32(), map = r.ReadString(), money = r.ReadInt32(), sky = r.ReadByte(), sup = r.ReadBoolean(), mode = r.ReadByte(), lvl = r.ReadByte() }; int n = r.ReadByte(); p.seats = new Seat[n]; for (int i = 0; i < n; i++) p.seats[i] = new Seat { nat = r.ReadString(), doc = r.ReadByte(), wild = r.ReadBoolean(), team = r.ReadByte(), diff = r.ReadByte(), spot = r.ReadSByte(), human = r.ReadBoolean(), inc = r.ReadSingle(), color = r.ReadSByte(), name = r.ReadString(), pid = r.ReadString() }; return p; }
        public static Plan Of(Setup s, int seed) => new Plan { seed = seed, map = s.map, money = s.money, sky = s.sky, sup = s.sup, mode = s.mode, lvl = s.lvl, seats = s.Seats(seed).ToArray() };
        public Sim Make(List<AI> ai)
        {
            var q = new Seat[seats.Length]; for (int i = 0; i < q.Length; i++) q[i] = seats[i].Copy(); var S = new Sim(MapDef.Of(map), q, (uint)seed, money) { sky = sky, noSup = !sup }; if (mode == 1) S.surv = new Surv { lvl = lvl, next = Surv.First[Math.Max(1, Math.Min(3, lvl))] };
            ai.Clear(); if (mode != 2) for (int i = 0; i < seats.Length; i++) if (!seats[i].human && !seats[i].wild) { var l = AI.Level[Math.Max(0, Math.Min(2, seats[i].diff))]; ai.Add(new AI(S, i, mode == 1 ? 1e6f : l.first, l.grow, l.every, l.wits)); } return S;
        }
    }

    /// <summary>
    /// A battle written down: how it began and every order since. Played back, the rules make the same battle again, so it can be watched from every side.
    /// Now and then a check sum is kept, which shows at once whether it still runs like the first time.
    /// </summary>
    public class Replay
    {
        const int Magic = 0x31524d53; public Plan plan; public string version = ""; public int me, end, res; /* 0 left early, 1 won, 2 lost */ public DateTime when = DateTime.Now; public readonly List<(int t, Order o)> orders = new List<(int, Order)>(); readonly List<(int t, uint h)> marks = new List<(int, uint)>(); public int at, mk; public bool off; /* the battle runs differently from the first time */
        public const int Every = 450;
        // ---- writing it down
        /// <summary>An order that is carried out before the next step.</summary>
        public void Add(Sim S, Order o) { if (o.k != Od.Ping) orders.Add((S.tick, o.Copy())); }
        /// <summary>The battle was packed up and unpacked here (loaded, or repaired online): the same has to happen when it is played back.</summary>
        public void Again(Sim S) => orders.Add((S.tick, new Order { k = Od.Renew }));
        /// <summary>Before every step.</summary>
        public void Note(Sim S) { if (S.tick % Every == 0 && (marks.Count == 0 || marks[marks.Count - 1].t < S.tick)) marks.Add((S.tick, S.Hash())); }
        // ---- playing it back
        public Sim Start(List<AI> ai) { at = mk = 0; off = false; return plan.Make(ai); }
        /// <summary>Carries out what was ordered at this moment. S can be a new object afterwards.</summary>
        public void Feed(ref Sim S, List<AI> ai)
        {
            while (at < orders.Count && orders[at].t <= S.tick) { var o = orders[at++].o; if (o.k == Od.Renew) { S = Snap.Load(Snap.Save(S, ai), out var a); ai.Clear(); ai.AddRange(a); } else o.Copy().Do(S, ai); }
            while (mk < marks.Count && marks[mk].t < S.tick) mk++; if (mk < marks.Count && marks[mk].t == S.tick && marks[mk].h != S.Hash()) off = true;
        }
        public byte[] Save()
        {
            var m = new MemoryStream(); var h = new BinaryWriter(m); h.Write(Magic); h.Write(version); h.Write(Snap.Format()); h.Write(when.Ticks); h.Write(me); h.Write(end); h.Write(res); plan.Put(h); h.Flush(); using (var z = new DeflateStream(m, CompressionLevel.Fastest, true)) using (var w = new BinaryWriter(z)) { w.Write(orders.Count); foreach (var (t, o) in orders) { w.Write(t); o.Put(w); } w.Write(marks.Count); foreach (var (t, q) in marks) { w.Write(t); w.Write(q); } } return m.ToArray();
        }
        /// <summary>head: only what the list needs. Answers null when it is no replay. ok says whether this version of the game can play it.</summary>
        public static Replay Load(byte[] b, string version, bool head, out bool ok)
        {
            ok = false; var m = new MemoryStream(b); var r = new BinaryReader(m); if (r.ReadInt32() != Magic) return null; var q = new Replay { version = r.ReadString() }; int f = r.ReadInt32(); q.when = new DateTime(r.ReadInt64()); q.me = r.ReadInt32(); q.end = r.ReadInt32(); q.res = r.ReadInt32(); q.plan = Plan.Get(r); ok = q.version == version && f == Snap.Format(); if (head || !ok) return q;
            using (var z = new BinaryReader(new DeflateStream(m, CompressionMode.Decompress))) { int n = z.ReadInt32(); for (int i = 0; i < n; i++) { int t = z.ReadInt32(); q.orders.Add((t, Order.Get(z))); } n = z.ReadInt32(); for (int i = 0; i < n; i++) { int t = z.ReadInt32(); q.marks.Add((t, z.ReadUInt32())); } } return q;
        }
    }
}

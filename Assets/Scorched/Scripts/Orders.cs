using System.Collections.Generic;
using System.IO;

namespace Scorched
{
    public enum Od : byte { Move, Attack, Stop, Harvest, Repair, Enter, Evac, Build, Train, Cancel, Rally, Sell, Auto, Super, Learn, Ability, Radar, RadarAuto, Defend, Unload, Hero, Ping, Gone, Back, Renew }

    /// <summary>One order of one player. Everything a person does to the battle goes through here, so that an online battle can hand it to everybody.</summary>
    public class Order
    {
        public Od k; public int pl, a, b; public float x, z; public bool f, add; public string s = ""; public int[] ids = System.Array.Empty<int>();
        public Order Copy() => (Order)MemberwiseClone();
        public void Put(BinaryWriter w) { w.Write((byte)k); w.Write((byte)pl); w.Write(a); w.Write(b); w.Write(x); w.Write(z); w.Write((byte)((f ? 1 : 0) | (add ? 2 : 0))); w.Write(s ?? ""); w.Write((ushort)ids.Length); foreach (int i in ids) w.Write(i); }
        public static Order Get(BinaryReader r) { var o = new Order { k = (Od)r.ReadByte(), pl = r.ReadByte(), a = r.ReadInt32(), b = r.ReadInt32(), x = r.ReadSingle(), z = r.ReadSingle() }; int f = r.ReadByte(); o.f = (f & 1) != 0; o.add = (f & 2) != 0; o.s = r.ReadString(); int n = r.ReadUInt16(); o.ids = new int[n]; for (int i = 0; i < n; i++) o.ids[i] = r.ReadInt32(); if (float.IsNaN(o.x) || float.IsInfinity(o.x) || float.IsNaN(o.z) || float.IsInfinity(o.z)) { o.x = o.z = 5; } return o; }

        /// <summary>Does it. The answer says whether the rules allowed it.</summary>
        public bool Do(Sim S, List<AI> ai)
        {
            if (pl < 0 || pl >= S.P.Length) return false; x = System.Math.Max(0, System.Math.Min(S.N, x)); z = System.Math.Max(0, System.Math.Min(S.N, z)); switch (k)
            {
                case Od.Move: S.Move(pl, ids, x, z, f, add); return true; case Od.Attack: if (S.Get(a) == null) return false; S.Attack(pl, ids, a, add); return true; case Od.Stop: S.Stop(pl, ids); return true; case Od.Harvest: S.Harvest(pl, ids, a, add); return true; case Od.Repair: S.Repair(pl, ids, a, add); return true; case Od.Enter: S.Enter(pl, ids, a, add); return true;
                case Od.Evac: S.Evac(pl, a); return true; case Od.Build: return S.Build(pl, ids, s, x, z, add, b & 3) != null || S.dry && S.may; case Od.Train: return S.Train(pl, a, s); case Od.Cancel: if (b < 0) return false; S.Cancel(pl, a, b); return true; case Od.Rally: S.Rally(pl, a, x, z); return true; case Od.Sell: S.Sell(pl, a); return true; case Od.Auto: S.AutoAmmo(pl, a, f); return true;
                case Od.Super: return S.Super(pl, a, x, z); case Od.Learn: return S.Learn(pl, s); case Od.Ability: return S.Ability(pl, s, x, z); case Od.Radar: S.RadarSwitch(pl, ids, f); return true; case Od.RadarAuto: S.RadarAuto(pl, ids, f); return true; case Od.Defend: S.Defend(pl, ids, x, z, a, add); return true; case Od.Unload: S.Unload(pl, a, x, z, add); return true; case Od.Hero: return S.HeroAb(pl, a, x, z);
                case Od.Ping: S.ev.Add(new Ev { k = "ping", pl = pl, x = x, z = z }); return true;
                // somebody has left for good: a computer goes on for him. Or he has come back
                case Od.Gone: if (!S.P[pl].human) return false; S.P[pl].human = false; if (!S.P[pl].dead) ai.Add(new AI(S, pl, S.surv != null ? 1e6f : 0)); S.ev.Add(new Ev { k = "gone", pl = pl }); return true; case Od.Back: if (S.P[pl].human) return false; ai.RemoveAll(q => q.pl == pl); S.P[pl].human = true; S.ev.Add(new Ev { k = "back", pl = pl }); return true;
            }
            return false;
        }
        /// <summary>Would the rules allow it now? Changes nothing.</summary>
        public bool May(Sim S) { if (k != Od.Build && k != Od.Train && k != Od.Super && k != Od.Learn && k != Od.Ability && k != Od.Hero) return true; S.dry = true; S.may = false; bool ok = Do(S, null); S.dry = false; return ok; }
    }
}

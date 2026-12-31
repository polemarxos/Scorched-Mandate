using System;
using System.Collections.Generic;

namespace Scorched
{
    public enum Dt { Laser, Cmd, Sam, Bullet, Shell, Rocket, Toxin, Blast, Nuke, Raw }
    public enum Ar { Inf, Light, Tank, Air, Bld }
    public enum Fx { None, Mg, Mg2, Flak, Shell, Rocket, Arc, Drone, Laser }

    public class Wpn
    {
        public Dt ty; public Fx fx; public float d, rate, rg, rga, min, v = 30, aoe, aird, gap = .12f, spread, infx = 1; public int burst = 1; public bool air, twin; /* arm: flies at radars that transmit; slow: a loitering drone; dr: only against drones */ /* gun: a howitzer, shells and no rockets */ public bool arm, slow, dr, gun;
        public Wpn Copy() => (Wpn)MemberwiseClone();
        /// <summary>Range against something in the air.</summary>
        public float Rga => rga > 0 ? rga : rg;
        public bool Ice => fx == Fx.Rocket || fx == Fx.Arc || fx == Fx.Drone;
    }
    /// <summary>A unit or a building as the rules see it.</summary>
    public class Def
    {
        public string id, n, hab, kind; /* emit: has a radar that others can hear; jams: blinds enemy radars; mag, tgt, rel: missiles, targets at the same time, seconds to reload */ public bool emit, jams; public float mag, rel; public int tgt; public Ar ar; public float cost, t, hp, sp, r, sight, carry, alt, orbit, icept, laz, aps, hcd, hrg; public int num = 1, ammo, hold;
        public bool ship; public bool builder, fly, hover, stealth, crush, tur, cap, sup, hero, still, hself, detect, drone, neutral, drop, tunnel, ports; public Wpn w, w2, w3, gun;
        [NonSerialized] public Fact fact; public int bw, bh, pads; public float pw; public string[] mk = None, req = None; public string sw, m;
        /// <summary>How strong all buildings are.</summary>
        public static float Solid = 1.5f;
        public static readonly string[] None = new string[0];
        public Def Copy() { var d = (Def)MemberwiseClone(); d.w = w?.Copy(); d.w2 = w2?.Copy(); d.w3 = w3?.Copy(); d.gun = gun?.Copy(); return d; }
        /// <summary>Only one of these can be alive at a time.</summary>
        public bool One => sup || hero;
    }
    public readonly struct Wt { public readonly string k; public readonly float a, b; public Wt(string k, float a, float b) { this.k = k; this.a = a; this.b = b; } }
    /// <summary>A country's power: name, kind, rank it needs, levels.</summary>
    public class Pw { public string id, ty; public int rank, lv; /* ammunition for each use: the higher the rank, the more */ public float Cost => Real.PowerCost(rank); public Pw(string i, string t, int r, int l) { id = i; ty = t; rank = r; lv = l; } }
    public class Ak { public float cd; public bool see, self; public Ak(float c, bool s, bool f) { cd = c; see = s; self = f; } }
    /// <summary>A country. All share the same base units; these numbers and lists make the difference.</summary>
    public class Nat
    {
        public string id, n, hero, sup, star, sw, sn, sm; public string[] pal, bar, fac, air, blds; public float cost, hp, dmg, bc, tankHp, tankSp, vehSp, bldHp, gunRg; public int vet; public bool horde, nopw;
        // what makes the country different: income, ammunition store, time to make things, how fast units learn, pilots, dodging missiles, depot, interceptors at the HQ, position known to all
        public float eco = 1, stock = 1, fast = 1, learn = 1, pilot = 1, dodge = 0, deep = 1, dome = 0; public bool known, elite; public float swKm, swR = 1, swCost = 2500, swCd = 300;
        public Dictionary<string, int> rk; public Wt[] aiBar, aiFac, aiAir; public Pw[] pw;
        /* the doctrine: its number (0 none) and its kind */ public int doc; public string dt = ""; public Nat Copy() { var n = (Nat)MemberwiseClone(); n.rk = new Dictionary<string, int>(rk); return n; }
    }
    public class Up { public string id, n, at; public float cost, t; public Up(string i, string a, string n, float c, float t) { id = i; at = a; this.n = n; cost = c; this.t = t; } }

    public static class Data
    {
        public const float DT = 1f / 15f;
        // damage type (row) against armour (column): infantry, light, tank, air, building
        static readonly float[,] Dmg = {
            { 1, 1, 1, 1, .8f }, { 1.25f, .7f, .22f, 0, .7f }, { 0, 0, 0, 1.6f, 0 }, { 1, .5f, .03f, .9f, .08f }, { 1, 1, 1, 0, .75f },
            { .15f, 1.15f, 1.3f, 1.3f, .7f }, { 1.7f, .3f, .15f, 0, .3f }, { 1.1f, 1, .65f, 0, 1.35f }, { 1, 1, 1, 0, 1 }, { 1, 1, 1, 1, 1 } };
        public static float Mul(Dt t, Ar a) => Dmg[(int)t, (int)a];
        /// <summary>Points for each rank (value of what you destroy) and the points to spend that it gives.</summary>
        public static readonly float[] Rank = { 0, 0, 7000, 18000, 34000, 55000 }; public static readonly int[] Pts = { 0, 1, 2, 2, 2, 4 };
        public const float SwCd = 300;
        public static readonly Up[] Ups = {
            new Up("vest", "ibarracks", "Body Armour", 1500, 25), new Up("rounds", "ibarracks", "Piercing Rounds", 1500, 25),
            new Up("shells", "ifactory", "Heavy Shells", 2500, 30), new Up("repair", "ifactory", "Field Repairs", 2000, 30), new Up("plating", "ifactory", "Composite Plating", 2500, 35),
            new Up("warheads", "iair", "Heavy Warheads", 2000, 30), new Up("loads", "isupply", "Bigger Loads", 1500, 25), new Up("overload", "ipower", "Reactor Overload", 800, 15) };
        public static Up UpOf(string id) { foreach (var u in Ups) if (u.id == id) return u; return null; }
        public static Nat NatOf(string id) { foreach (var q in Nats) if (q.id == id) return q; return Nats[0]; }

        /// <summary>The unit and building tables of one country.</summary>
        static Data() { foreach (var n in Nats) { var l = new List<string>(n.blds) { "idock" }; l.Add("iammo"); n.blds = l.ToArray(); var fl = new List<string>(n.fac) { "cdrone" }; if (n.id == "ru" || n.id == "tr" || n.id == "il" || n.id == "ir") { fl.Add("ewar"); n.rk["ewar"] = 2; } if (n.id == "il" || n.id == "ir") { fl.Add("wildt"); n.rk["wildt"] = 2; } else { n.air = new List<string>(n.air) { "wildj" }.ToArray(); n.rk["wildj"] = 2; } n.fac = fl.ToArray(); if (n.air.Length > 0) n.air = new List<string>(n.air) { "recon" }.ToArray(); else n.fac = new List<string>(n.fac) { "recon" }.ToArray(); Real.Trait(n); } }
        /// <summary>Direct fire reaches almost as far as the eye: whoever sees an enemy shoots at once and does not have to drive up to him. Artillery has its own rule (Real.Reach).</summary>
        static void Far(Def d)
        {
            float k = d.ship ? 1.25f : d.sup || d.hero ? 1.4f : d.fly ? 1.45f : 1.6f, best = 0; foreach (var w in new[] { d.w, d.w2, d.w3, d.gun }) { if (w == null || w.fx == Fx.Arc || w.arm) continue; if (w.rg > 6) { w.rg = (float)Math.Round(w.rg * k); best = Math.Max(best, w.rg); } if (w.rga > 0) w.rga = (float)Math.Round(w.rga * (1 + (k - 1) * .6f)); if (w.v > 0) w.v *= (float)Math.Sqrt(k); }
            if (best > 0) d.sight = Math.Max(d.sight, best + 2);
        }
        public static void Build(Nat q, out Dictionary<string, Def> u, out Dictionary<string, Def> b)
        {
            u = new Dictionary<string, Def>(); b = new Dictionary<string, Def>(); float Rd(float v) => (float)Math.Round(v / 10) * 10;
            foreach (var o in Units)
            {
                var d = o.Copy(); u[d.id] = d; if (d.w == null) continue; d.cost = q.id == "us" && d.id == "jet" ? 1150 : Rd(d.cost * q.cost); d.hp = (float)Math.Round(d.hp * q.hp); d.w.d *= q.dmg; if (d.w2 != null) d.w2.d *= q.dmg; if (d.w3 != null) d.w3.d *= q.dmg;
                if (d.ar == Ar.Tank) { d.hp = (float)Math.Round(d.hp * q.tankHp); d.sp *= q.tankSp; } if (d.ar != Ar.Inf && !d.fly) d.sp *= q.vehSp;
            }
            foreach (var d in u.Values) { Far(d); Real.Apply(q.id, d, Docs.Fact(q, d.id)); d.t *= q.fast; if (d.fly && !d.hover && !d.drone && d.w != null) d.w.d *= q.pilot; }
            foreach (var o in Blds)
            {
                var d = o.Copy(); b[d.id] = d; if (d.gun != null) Far(d); if (d.cost > 0) d.cost = Rd(d.cost * q.bc); if (q.nopw) d.pw = 0; var rq = new List<string>(); foreach (var r in d.req) if (Array.IndexOf(q.blds, r) >= 0) rq.Add(r); d.req = rq.ToArray();
                if (!d.neutral) d.hp = (float)Math.Round(d.hp * q.bldHp * Def.Solid); if (d.gun != null && q.gunRg > 0) { d.gun.rg += q.gunRg; d.gun.rga += q.gunRg; }
            }
            Docs.Defs(q, u, b); b["iammo"].hp *= q.deep; b["iammo"].mk = new[] { "atruck" }; foreach (var d in u.Values) if (d.sup) d.cost = Real.SupPrice(d); b["ihq"].icept = q.dome; b["ibarracks"].mk = q.bar; var f = new List<string>(q.fac) { "itruck" }; b["ifactory"].mk = f.ToArray(); b["iair"].mk = q.air; var s = b["isilo"]; s.sw = q.sw; s.n = q.sn; s.m = q.sm;
        }
        public static readonly Def[] Units={
            new Def{id="dozer",n="Dozer",cost=900,t=9,hp=320,sp=4.2f,ar=Ar.Light,r=1.3f,sight=14,builder=true},
            new Def{id="itruck",n="Supply Truck",cost=600,t=8,hp=320,sp=5,ar=Ar.Light,r=1.1f,sight=12,carry=100},
            new Def{id="atruck",n="Ammo Truck",cost=1400,t=12,hp=340,sp=5,ar=Ar.Light,r=1.1f,sight=12},
            new Def{id="recon",n="Recon Drone",drone=true,stealth=true,cost=500,t=9,hp=90,sp=9,ar=Ar.Air,r=1,sight=36,fly=true,hover=true,orbit=7,alt=13},
            new Def{id="conscript",n="Riflemen",cost=300,t=6,hp=130,sp=2.9f,ar=Ar.Inf,r=.42f,sight=16,w=new Wpn{ty=Dt.Bullet,d=9,rate=.45f,rg=11,fx=Fx.Mg},num=2,cap=true},
            new Def{id="irocket",n="Rocket Trooper",cost=300,t=5,hp=115,sp=2.6f,ar=Ar.Inf,r=.42f,sight=17,w=new Wpn{ty=Dt.Rocket,d=112,rate=5,rg=15,air=true,fx=Fx.Rocket,v=26,rga=19},cap=true},
            new Def{id="apc",n="Troop Carrier",cost=800,t=8,hp=520,sp=5.8f,ar=Ar.Light,r=1.45f,sight=16,w=new Wpn{ty=Dt.Bullet,d=12,rate=.2f,rg=12,air=true,rga=16,fx=Fx.Mg2},tur=true,hold=8,ports=true},
            new Def{id="skylift",n="Skylift",cost=1200,t=13,hp=560,sp=9,ar=Ar.Air,r=2.1f,sight=18,fly=true,hover=true,alt=8,hold=10},
            new Def{id="commando",n="Commando",cost=650,t=9,hp=220,sp=3.5f,ar=Ar.Inf,r=.42f,sight=20,w=new Wpn{ty=Dt.Cmd,d=26,rate=.5f,rg=14,fx=Fx.Mg},cap=true,stealth=true},
            new Def{id="mauler",n="Battle Tank",cost=900,t=10,hp=500,sp=4.4f,ar=Ar.Tank,r=1.5f,sight=16,w=new Wpn{ty=Dt.Shell,d=62,rate=2,rg=14,fx=Fx.Shell,v=60,aoe=1.3f},w2=new Wpn{ty=Dt.Bullet,d=8,rate=.2f,rg=11,fx=Fx.Mg},tur=true,crush=true},
            new Def{id="goliath",n="Goliath",cost=1800,t=18,hp=1150,sp=2.9f,ar=Ar.Tank,r=2,sight=16,w=new Wpn{ty=Dt.Shell,d=84,rate=2.2f,rg=15.5f,fx=Fx.Shell,v=60,aoe=1.6f,twin=true,burst=2},w2=new Wpn{ty=Dt.Bullet,d=9,rate=.2f,rg=11,fx=Fx.Mg},tur=true,crush=true},
            new Def{id="radar",n="Radar Truck",cost=900,t=9,hp=360,sp=5.2f,ar=Ar.Light,r=1.25f,sight=46,tur=true,detect=true,emit=true},
            new Def{id="flaktrack",n="Flak Truck",cost=800,t=8,hp=330,sp=5.4f,ar=Ar.Light,r=1.2f,sight=18,w=new Wpn{ty=Dt.Bullet,d=23,rate=.26f,rg=13,air=true,rga=21,fx=Fx.Flak},tur=true},
            new Def{id="guntruck",n="Strike Car",cost=700,t=7,hp=300,sp=7,ar=Ar.Light,r=1.2f,sight=18,w=new Wpn{ty=Dt.Bullet,d=14,rate=.17f,rg=13,air=true,rga=20,fx=Fx.Mg2},tur=true},
            new Def{id="rockettruck",n="Rocket Truck",cost=1200,t=13,hp=210,sp=5.2f,ar=Ar.Light,r=1.25f,sight=16,w=new Wpn{ty=Dt.Blast,d=48,rate=8,rg=58,min=18,fx=Fx.Arc,v=28,aoe=2.6f,burst=8,gap=.16f,spread=2.6f}},
            new Def{id="jet",n="Kestrel Jet",cost=1300,t=16,hp=230,sp=24,ar=Ar.Air,r=1.4f,sight=14,w=new Wpn{ty=Dt.Blast,d=165,rate=.35f,rg=15,fx=Fx.Rocket,v=38,aoe=2.2f},fly=true,ammo=2},
            new Def{id="hornet",n="Hornet",cost=1500,t=16,hp=420,sp=9,ar=Ar.Air,r=1.6f,sight=20,w=new Wpn{ty=Dt.Rocket,d=84,rate=2.6f,rg=15,fx=Fx.Rocket,v=34,burst=2,twin=true},w2=new Wpn{ty=Dt.Bullet,d=16,rate=.2f,rg=12,fx=Fx.Mg2},fly=true,hover=true,alt=7},
            new Def{id="falcon",n="Falcon Drone",drone=true,stealth=true,cost=1100,t=10,hp=170,sp=10,ar=Ar.Air,r=1.2f,sight=24,w=new Wpn{ty=Dt.Blast,d=90,rate=3.4f,rg=17,fx=Fx.Rocket,v=32,aoe=1.6f},fly=true,hover=true,orbit=9,alt=10},
            new Def{id="stormrack",n="Stormrack",cost=1500,t=16,hp=260,sp=4.4f,ar=Ar.Light,r=1.6f,sight=16,w=new Wpn{ty=Dt.Blast,d=36,rate=10,rg=60,min=18,fx=Fx.Arc,v=29,aoe=2.6f,burst=15,gap=.12f,spread=3.4f},tur=true},
            new Def{id="behemoth",n="Behemoth",cost=3000,t=28,hp=2100,sp=2.4f,ar=Ar.Tank,r=2.5f,sight=17,w=new Wpn{ty=Dt.Shell,d=80,rate=2.5f,rg=16,fx=Fx.Shell,v=60,aoe=1.6f,burst=3},w2=new Wpn{ty=Dt.Rocket,d=34,rate=1.6f,rg=15,air=true,rga=20,fx=Fx.Rocket,v=28,burst=2},tur=true,crush=true},
            new Def{id="aegis",detect=true,emit=true,n="Aegis Battery",cost=1400,t=14,hp=360,sp=4.6f,ar=Ar.Light,r=1.6f,sight=26,w=new Wpn{ty=Dt.Sam,d=120,rate=1.7f,rg=1,air=true,rga=30,fx=Fx.Rocket,v=46},tur=true,icept=15},
            new Def{id="longbow",n="Longbow Launcher",cost=1700,t=17,hp=260,sp=4.2f,ar=Ar.Light,r=1.7f,sight=15,w=new Wpn{ty=Dt.Blast,d=430,rate=15,rg=88,min=26,fx=Fx.Arc,v=36,aoe=4.6f,spread=1.1f}},
            new Def{id="siege",n="Siege Gun",cost=1900,t=19,hp=420,sp=3.2f,ar=Ar.Light,r=1.9f,sight=16,w=new Wpn{gun=true,ty=Dt.Blast,d=300,rate=6.5f,rg=33,min=9,fx=Fx.Arc,v=30,aoe=4,spread=.7f}},
            new Def{id="burrower",n="Burrower",cost=1600,t=16,hp=900,sp=4.6f,ar=Ar.Tank,r=1.7f,sight=13,w=new Wpn{ty=Dt.Cmd,d=150,rate=.9f,rg=4,fx=Fx.Mg},crush=true,stealth=true},
            new Def{id="valkyrie",n="Valkyrie",cost=5000,t=38,hp=4200,sp=5,ar=Ar.Air,r=3.4f,sight=26,w=new Wpn{ty=Dt.Rocket,d=80,rate=1.5f,rg=19,air=true,fx=Fx.Rocket,v=34,burst=4},w2=new Wpn{ty=Dt.Bullet,d=22,rate=.14f,rg=15,air=true,fx=Fx.Mg2},fly=true,hover=true,alt=9,sup=true},
            new Def{id="colossus",n="Colossus",cost=5000,t=38,hp=6500,sp=2.1f,ar=Ar.Tank,r=3.6f,sight=20,w=new Wpn{ty=Dt.Shell,d=150,rate=2.4f,rg=18,fx=Fx.Shell,v=60,aoe=2,twin=true,burst=2},w2=new Wpn{ty=Dt.Blast,d=42,rate=9,rg=64,min=18,fx=Fx.Arc,v=30,aoe=2.6f,burst=24,gap=.09f,spread=4},tur=true,crush=true,sup=true},
            new Def{id="leviathan",n="Leviathan",cost=5000,t=38,hp=7500,sp=1.9f,ar=Ar.Tank,r=3.6f,sight=20,w=new Wpn{ty=Dt.Shell,d=230,rate=3,rg=20,fx=Fx.Shell,v=60,aoe=3,burst=3},w2=new Wpn{ty=Dt.Bullet,d=20,rate=.13f,rg=14,air=true,rga=20,fx=Fx.Mg2},tur=true,crush=true,sup=true},
            new Def{id="hive",n="Hive",drone=true,cost=5000,t=38,hp=3300,sp=7,ar=Ar.Air,r=3.4f,sight=30,w=new Wpn{ty=Dt.Blast,d=150,rate=2.4f,rg=24,fx=Fx.Drone,v=22,aoe=2.2f,burst=5,spread=1.4f},fly=true,hover=true,orbit=14,alt=12,sup=true},
            new Def{id="kerberos",n="Kerberos",cost=5000,t=38,hp=6200,sp=2.5f,ar=Ar.Tank,r=3.4f,sight=22,w=new Wpn{ty=Dt.Shell,d=210,rate=2.2f,rg=18,fx=Fx.Shell,v=62,aoe=2.2f},w2=new Wpn{ty=Dt.Shell,d=115,rate=1.7f,rg=16.5f,fx=Fx.Shell,v=62,aoe=1.4f},w3=new Wpn{ty=Dt.Shell,d=115,rate=1.7f,rg=16.5f,fx=Fx.Shell,v=62,aoe=1.4f},tur=true,crush=true,laz=15,sup=true},
            new Def{id="zagros",n="Zagros",cost=5000,t=38,hp=3600,sp=2.6f,ar=Ar.Light,r=3.4f,sight=18,w=new Wpn{ty=Dt.Blast,d=380,rate=17,rg=96,min=26,fx=Fx.Arc,v=38,aoe=5,burst=6,gap=.5f,spread=5},w2=new Wpn{ty=Dt.Bullet,d=20,rate=.16f,rg=15,air=true,rga=21,fx=Fx.Mg2},sup=true},
            new Def{id="sentinel",n="Sentinel",cost=5000,t=38,hp=5400,sp=3.2f,ar=Ar.Tank,r=3.2f,sight=22,w=new Wpn{ty=Dt.Laser,d=46,rate=.2f,rg=19,air=true,rga=22,fx=Fx.Laser},tur=true,crush=true,icept=16,aps=1,sup=true},
            new Def{id="rampart",n="Rampart",cost=1700,t=17,hp=980,sp=3.8f,ar=Ar.Tank,r=1.85f,sight=17,w=new Wpn{ty=Dt.Shell,d=104,rate=2,rg=15.5f,fx=Fx.Shell,v=66,aoe=1.4f},w2=new Wpn{ty=Dt.Bullet,d=9,rate=.2f,rg=11,fx=Fx.Mg},tur=true,crush=true,aps=3.5f},
            new Def{id="nightjar",n="Nightjar",cost=1500,t=16,hp=360,sp=3.4f,ar=Ar.Inf,r=.5f,sight=26,w=new Wpn{ty=Dt.Cmd,d=80,rate=1.7f,rg=23,fx=Fx.Mg,infx=2.4f},hab="mark",hcd=30,hrg=26,hero=true,cap=true},
            new Def{id="lotus",n="Red Lotus",cost=1500,t=16,hp=420,sp=3.7f,ar=Ar.Inf,r=.5f,sight=20,w=new Wpn{ty=Dt.Bullet,d=17,rate=.22f,rg=13,fx=Fx.Mg},hab="hack",hcd=80,hrg=15,hero=true,cap=true},
            new Def{id="bear",n="Bear",cost=1500,t=16,hp=1300,sp=2.4f,ar=Ar.Inf,r=.5f,sight=18,w=new Wpn{ty=Dt.Bullet,d=22,rate=.12f,rg=15,air=true,rga=17,fx=Fx.Mg2},hab="hold",hcd=45,hself=true,hero=true,cap=true},
            new Def{id="kara",n="Kara",cost=1500,t=16,hp=380,sp=3.4f,ar=Ar.Inf,r=.5f,sight=26,w=new Wpn{ty=Dt.Blast,d=30,rate=2.2f,rg=19,fx=Fx.Drone,v=20,aoe=1.3f,burst=4,gap=.18f,spread=.8f},hab="hive",hcd=50,hrg=34,hero=true,cap=true},
            new Def{id="hermes",n="Hermes",cost=1500,t=16,hp=460,sp=4.6f,ar=Ar.Inf,r=.5f,sight=22,w=new Wpn{ty=Dt.Bullet,d=20,rate=.24f,rg=14,fx=Fx.Mg},hab="jump",hcd=28,hrg=28,hero=true,cap=true},
            new Def{id="shade",n="Shade",cost=1500,t=16,hp=400,sp=3.6f,ar=Ar.Inf,r=.5f,sight=20,w=new Wpn{ty=Dt.Rocket,d=120,rate=2.6f,rg=18,air=true,rga=20,fx=Fx.Rocket,v=30,aoe=1.2f},hab="hole",hcd=60,hrg=999,stealth=true,still=true,hero=true,cap=true},
            new Def{id="boat",n="Patrol Boat",cost=900,t=9,hp=420,sp=8,ar=Ar.Light,r=1.7f,sight=22,w=new Wpn{ty=Dt.Bullet,d=22,rate=.22f,rg=17,air=true,rga=20,fx=Fx.Mg2},w2=new Wpn{ty=Dt.Rocket,d=60,rate=4,rg=20,fx=Fx.Rocket,v=30,burst=2},tur=true,ship=true},
            new Def{id="lander",n="Landing Ship",cost=1000,t=10,hp=900,sp=6.5f,ar=Ar.Light,r=2.2f,sight=18,w=new Wpn{ty=Dt.Bullet,d=12,rate=.22f,rg=14,air=true,rga=17,fx=Fx.Mg2},tur=true,hold=12,ship=true},
            new Def{id="frigate",n="Frigate",cost=2200,t=20,hp=1700,sp=5,ar=Ar.Tank,r=3,sight=28,w=new Wpn{ty=Dt.Shell,d=95,rate=1.9f,rg=26,fx=Fx.Shell,v=62,aoe=1.6f},w2=new Wpn{ty=Dt.Sam,d=90,rate=1.6f,rg=1,air=true,rga=30,fx=Fx.Rocket,v=46},tur=true,icept=12,detect=true,emit=true,mag=16,tgt=4,rel=26,ship=true},
            new Def{id="destroyer",n="Destroyer",cost=3600,t=30,hp=2600,sp=4,ar=Ar.Tank,r=3.7f,sight=26,w=new Wpn{ty=Dt.Shell,d=130,rate=2.2f,rg=28,fx=Fx.Shell,v=62,aoe=2},w2=new Wpn{ty=Dt.Blast,d=120,rate=9,rg=68,min=16,fx=Fx.Arc,v=34,aoe=3,burst=6,gap=.3f,spread=3.4f},tur=true,detect=true,emit=true,ship=true},
            new Def{id="wildj",n="Radar Hunter",cost=1500,t=17,hp=230,sp=24,ar=Ar.Air,r=1.4f,sight=16,w=new Wpn{ty=Dt.Rocket,d=330,rate=.8f,rg=44,fx=Fx.Rocket,v=32,aoe=2.2f,arm=true},fly=true,ammo=2},
            new Def{id="wildt",n="Radar Hunter Launcher",cost=1600,t=17,hp=260,sp=4.4f,ar=Ar.Light,r=1.6f,sight=16,w=new Wpn{ty=Dt.Rocket,d=330,rate=14,rg=90,fx=Fx.Rocket,v=40,aoe=2.4f,arm=true}},
            new Def{id="ewar",n="Radar Jammer",cost=1300,t=14,hp=340,sp=4.8f,ar=Ar.Light,r=1.5f,sight=16,tur=true,emit=true,jams=true},
            new Def{id="cdrone",n="Anti-Drone Vehicle",cost=1000,t=11,hp=330,sp=5.2f,ar=Ar.Light,r=1.4f,sight=20,w=new Wpn{ty=Dt.Sam,d=110,rate=1.7f,rg=1,rga=24,air=true,fx=Fx.Rocket,v=42,dr=true},tur=true,detect=true,kind="msl"},
            new Def{id="raven",n="Raven",cost=1500,t=16,hp=620,sp=3.4f,ar=Ar.Inf,r=.5f,sight=22,w=new Wpn{ty=Dt.Laser,d=26,rate=.2f,rg=17,air=true,rga=19,fx=Fx.Laser},hab="bubble",hcd=45,hself=true,hero=true,cap=true},
        };
        public static readonly Def[] Blds={
            new Def{id="ihq",n="Command HQ",cost=2000,t=45,hp=4000,bw=8,bh=7,pw=0,mk=new[]{"dozer"},sight=20,ar=Ar.Bld},
            new Def{id="ipower",n="Reactor",cost=600,t=9,hp=900,bw=6,bh=4,pw=6,sight=10,ar=Ar.Bld},
            new Def{id="isupply",n="Supply Depot",cost=1600,t=16,hp=1500,bw=6,bh=5,pw=-1,mk=new[]{"itruck"},req=new[]{"ipower"},sight=12,drop=true,ar=Ar.Bld},
            new Def{id="ibarracks",n="Barracks",cost=600,t=9,hp=1000,bw=6,bh=5,pw=-1,req=new[]{"ipower"},sight=12,ar=Ar.Bld},
            new Def{id="ifactory",n="War Factory",cost=2000,t=17,hp=2000,bw=8,bh=7,pw=-3,req=new[]{"isupply"},sight=12,ar=Ar.Bld},
            new Def{id="iair",n="Airfield",cost=1200,t=16,hp=1400,bw=16,bh=11,pw=-2,req=new[]{"ifactory"},sight=16,pads=4,ar=Ar.Bld},
            new Def{id="iflak",n="Flak Tower",cost=900,t=11,hp=1200,bw=3,bh=3,pw=-1,req=new[]{"ibarracks"},sight=22,gun=new Wpn{ty=Dt.Shell,d=30,rate=.55f,rg=18,air=true,rga=24,aird=36,fx=Fx.Shell,v=80,aoe=.9f},tur=true,ar=Ar.Bld},
            new Def{id="rtunnel",n="Tunnel",cost=800,t=10,hp=1150,bw=4,bh=4,pw=0,req=new[]{"ibarracks"},sight=20,gun=new Wpn{ty=Dt.Bullet,d=15,rate=.16f,rg=16,air=true,rga=20,fx=Fx.Mg2},tur=true,tunnel=true,ar=Ar.Bld},
            new Def{id="isilo",n="Missile Silo",cost=5000,t=45,hp=2800,bw=7,bh=8,pw=-6,req=new[]{"ifactory","iair"},sight=12,sw="nuke",ar=Ar.Bld},
            new Def{id="idock",n="Shipyard",cost=1800,t=18,hp=2600,bw=8,bh=8,pw=-2,mk=new[]{"boat","lander","frigate","destroyer"},req=new[]{"ifactory"},sight=16,ar=Ar.Bld},
            new Def{id="iammo",n="Ammo Depot",cost=1500,t=20,hp=1600,bw=6,bh=5,pw=0,sight=10,ar=Ar.Bld},
            new Def{id="house0",n="House",hp=1500,bw=4,bh=4,sight=14,neutral=true,hold=8,ports=true,ar=Ar.Bld},
            new Def{id="house1",n="Town House",hp=1700,bw=4,bh=4,sight=14,neutral=true,hold=8,ports=true,ar=Ar.Bld},
            new Def{id="tower",n="Old Tower",hp=1300,bw=3,bh=3,sight=20,neutral=true,hold=5,ports=true,ar=Ar.Bld},
            new Def{id="derrick",n="Oil Derrick",cost=0,t=0,hp=1500,bw=4,bh=4,pw=0,sight=10,neutral=true,ar=Ar.Bld},
        };
        public static readonly Nat[] Nats={
            new Nat{id="us",n="USA",pal=new[]{"#969ca1","#565e66","#2f6fd0"},cost=1.15f,hp=1.165f,dmg=1.185f,horde=false,nopw=false,vet=1,bc=1,tankHp=1,tankSp=1,vehSp=1,bldHp=1,gunRg=0,
                hero="nightjar",bar=new[]{"conscript","irocket","nightjar"},fac=new[]{"apc","mauler","flaktrack","radar","rockettruck","goliath","siege","aegis"},air=new[]{"jet","hornet","skylift","valkyrie"},sup="valkyrie",star="hornet",sw="nuke",sn="Minuteman III Silo",sm="isilo",blds=new[]{"ipower","isupply","ibarracks","ifactory","iflak","iair","isilo","ihq"},
                rk=new Dictionary<string,int>{{"aegis",3},{"siege",4},{"nightjar",2},{"rockettruck",2},{"hornet",3},{"goliath",4},{"valkyrie",5}},aiBar=new[]{new Wt("conscript",5,5),new Wt("irocket",5,5)},aiFac=new[]{new Wt("aegis",0.5f,0.5f),new Wt("siege",1.2f,1.2f),new Wt("apc",.8f,.6f),new Wt("mauler",7,6),new Wt("flaktrack",2.5f,2),new Wt("rockettruck",1,1.5f),new Wt("goliath",4,4)},aiAir=new[]{new Wt("jet",2,2),new Wt("hornet",5,5)},
                pw=new[]{new Pw("recon","scan",1,1),new Pw("airborne","drop",1,3),new Pw("airstrike","strike",3,3),new Pw("fieldfix","fix",3,1),new Pw("gunship","guns",5,1),new Pw("switchblade","raid",2,2),new Pw("tomahawk","cruise",4,2),new Pw("cyber","cyber",4,1),new Pw("mop","mop",5,1)}},
            new Nat{id="cn",n="CHINA",pal=new[]{"#6f8052","#46523a","#e0b020"},cost=.9f,hp=.838f,dmg=.838f,horde=true,nopw=false,vet=1,bc=1,tankHp=1,tankSp=1,vehSp=1,bldHp=1,gunRg=0,
                hero="lotus",bar=new[]{"conscript","irocket","lotus"},fac=new[]{"apc","mauler","flaktrack","radar","goliath","stormrack","siege","colossus","aegis"},air=new[]{"jet","skylift","hornet"},sup="colossus",star="stormrack",sw="hyper",sn="DF-41 Silo",sm="isilo",blds=new[]{"ipower","isupply","ibarracks","ifactory","iflak","iair","isilo","ihq"},
                rk=new Dictionary<string,int>{{"hornet",3},{"aegis",3},{"lotus",2},{"goliath",2},{"stormrack",3},{"siege",4},{"colossus",5}},aiBar=new[]{new Wt("conscript",6,6),new Wt("irocket",5,5)},aiFac=new[]{new Wt("aegis",0.5f,0.5f),new Wt("apc",.8f,.6f),new Wt("mauler",7,5),new Wt("flaktrack",2,2),new Wt("goliath",3,3),new Wt("stormrack",1.5f,2.5f),new Wt("siege",1.5f,1.5f)},aiAir=new[]{new Wt("hornet",1f,1.5f),new Wt("jet",1,1)},
                pw=new[]{new Pw("artillery","arty",1,3),new Pw("funds","cash",1,2),new Pw("rally","boost",3,2),new Pw("minefield","mines",3,2),new Pw("rocketstorm","storm",5,1),new Pw("cnair","drop",2,2),new Pw("cyber","cyber",4,1),new Pw("cnswarm","raid",4,3),new Pw("df17","hyps",5,1)}},
            new Nat{id="ru",n="RUSSIA",pal=new[]{"#47563d","#2f382b","#c4281e"},cost=1,hp=1.10f,dmg=1.10f,horde=false,nopw=false,vet=1,bc=1,tankHp=1.12f,tankSp=.88f,vehSp=1,bldHp=1,gunRg=0,
                hero="bear",bar=new[]{"conscript","irocket","bear"},fac=new[]{"apc","mauler","flaktrack","radar","goliath","behemoth","siege","leviathan","rockettruck","aegis"},air=new[]{"jet","skylift","hornet"},sup="leviathan",star="behemoth",sw="nuke",sn="RS-24 Yars Silo",sm="isilo",blds=new[]{"ipower","isupply","ibarracks","ifactory","iflak","iair","isilo","ihq"},
                rk=new Dictionary<string,int>{{"hornet",3},{"aegis",3},{"rockettruck",2},{"bear",2},{"goliath",2},{"behemoth",3},{"siege",4},{"leviathan",5}},aiBar=new[]{new Wt("conscript",5,5),new Wt("irocket",5,5)},aiFac=new[]{new Wt("aegis",0.5f,0.5f),new Wt("rockettruck",1f,1f),new Wt("apc",.8f,.6f),new Wt("mauler",7,3),new Wt("flaktrack",2,2),new Wt("goliath",3,4),new Wt("behemoth",2,3),new Wt("siege",1.5f,1.5f)},aiAir=new[]{new Wt("hornet",1f,1.5f),new Wt("jet",1,1)},
                pw=new[]{new Pw("artillery","arty",1,3),new Pw("fieldfix","fix",1,1),new Pw("thermobaric","heavy",3,3),new Pw("rally","boost",3,2),new Pw("carpet","carpet",5,1),new Pw("lancet","raid",2,2),new Pw("vdv","drop",4,2),new Pw("iskander","isk",4,2),new Pw("kinzhal","hyps",5,1)}},
            new Nat{id="tr",n="TURKEY",pal=new[]{"#cfd2d0","#6d7579","#d0202a"},cost=.95f,hp=.943f,dmg=.928f,horde=false,nopw=false,vet=1,bc=1,tankHp=1,tankSp=1,vehSp=1.15f,bldHp=1,gunRg=0,
                hero="kara",bar=new[]{"conscript","irocket","kara"},fac=new[]{"apc","guntruck","mauler","flaktrack","radar","rockettruck","siege","goliath","aegis"},air=new[]{"jet","falcon","skylift","hive","hornet"},sup="hive",star="falcon",sw="keravnos",sn="Tayfun Battery",sm="isilo",blds=new[]{"ipower","isupply","ibarracks","ifactory","iflak","iair","isilo","ihq"},
                rk=new Dictionary<string,int>{{"hornet",3},{"aegis",3},{"goliath",4},{"kara",2},{"rockettruck",2},{"falcon",3},{"siege",4},{"hive",5}},aiBar=new[]{new Wt("conscript",4,4),new Wt("irocket",6,6)},aiFac=new[]{new Wt("aegis",0.5f,0.5f),new Wt("goliath",1.5f,2f),new Wt("apc",.8f,.6f),new Wt("guntruck",4,3),new Wt("mauler",6,7),new Wt("flaktrack",1,1.5f),new Wt("rockettruck",1.5f,1.5f),new Wt("siege",2,2)},aiAir=new[]{new Wt("hornet",1f,1.5f),new Wt("falcon",5,5),new Wt("jet",1,1)},
                pw=new[]{new Pw("droneraid","raid",1,3),new Pw("recon","scan",1,1),new Pw("airborne","drop",3,3),new Pw("jammer","jam",3,2),new Pw("patrol","guns",5,1),new Pw("trlg","arty",2,2),new Pw("som","cruise",4,2),new Pw("bora","isk",4,1),new Pw("akinci","carpet",5,1)}},
            new Nat{id="gr",n="GREECE",pal=new[]{"#848a5e","#4c5139","#1f6fd0"},cost=1,hp=1.22f,dmg=1.22f,horde=false,nopw=false,vet=1,bc=1,tankHp=1,tankSp=1,vehSp=1,bldHp=1.2f,gunRg=2,
                hero="hermes",bar=new[]{"conscript","irocket","commando","hermes"},fac=new[]{"apc","mauler","flaktrack","radar","rockettruck","aegis","goliath","kerberos","siege"},air=new[]{"jet","skylift","hornet"},sup="kerberos",star="aegis",sw="keravnos",sn="ATACMS Battery",sm="isilo",blds=new[]{"ipower","isupply","ibarracks","ifactory","iflak","iair","isilo","ihq"},
                rk=new Dictionary<string,int>{{"hornet",3},{"siege",4},{"hermes",2},{"rockettruck",2},{"aegis",3},{"goliath",4},{"kerberos",5}},aiBar=new[]{new Wt("conscript",3,3),new Wt("irocket",5,5),new Wt("commando",3,3)},aiFac=new[]{new Wt("siege",1.2f,1.2f),new Wt("apc",.8f,.6f),new Wt("mauler",7,7),new Wt("flaktrack",2,1.5f),new Wt("aegis",1,1),new Wt("rockettruck",1.2f,1.5f),new Wt("goliath",4,4)},aiAir=new[]{new Wt("hornet",1f,1.5f),new Wt("jet",1,1)},
                pw=new[]{new Pw("commandos","drop",1,3),new Pw("fieldfix","fix",1,1),new Pw("airstrike","strike",3,3),new Pw("fortify","fort",3,1),new Pw("thunder","line",5,1),new Pw("mlrs","arty",2,2),new Pw("scalp","cruise",4,2),new Pw("apache","guns",4,1),new Pw("rafale","carpet",5,1)}},
            new Nat{id="ir",n="IRAN",pal=new[]{"#c6a873","#7f6b49","#2f9a4a"},cost=1.05f,hp=1.19f,dmg=1.19f,horde=false,nopw=true,vet=1,bc=1.3f,tankHp=1,tankSp=1,vehSp=1,bldHp=1,gunRg=0,
                hero="shade",bar=new[]{"conscript","irocket","shade"},fac=new[]{"apc","guntruck","mauler","flaktrack","radar","rockettruck","longbow","zagros","goliath","siege","aegis"},air=new string[0],sup="zagros",star="longbow",sw="salvo",sn="Khorramshahr-4 Base",sm="isilo",blds=new[]{"isupply","ibarracks","ifactory","rtunnel","isilo","ihq"},
                rk=new Dictionary<string,int>{{"aegis",3},{"siege",4},{"goliath",4},{"shade",2},{"rockettruck",2},{"longbow",3},{"zagros",5}},aiBar=new[]{new Wt("conscript",4,4),new Wt("irocket",6,6)},aiFac=new[]{new Wt("aegis",0.6f,0.6f),new Wt("siege",1.2f,1.2f),new Wt("goliath",2f,2.5f),new Wt("apc",.8f,.6f),new Wt("guntruck",4,3),new Wt("mauler",6,6),new Wt("rockettruck",2,2),new Wt("longbow",1.2f,1.8f)},aiAir=new Wt[0],
                pw=new[]{new Pw("salvo","arty",1,3),new Pw("tunnelnet","hole",1,1),new Pw("ambush","drop",3,3),new Pw("minefield","mines",3,2),new Pw("ballistic","ball",5,1),new Pw("shahed","raid",2,2),new Pw("gpsjam","jam",4,2),new Pw("zolfaghar","isk",4,2),new Pw("fattah","hyps",5,1)}},
            new Nat{id="il",n="ISRAEL",pal=new[]{"#a9a58c","#5f6256","#3fa0e8"},cost=1.12f,hp=1.146f,dmg=1.146f,horde=false,nopw=false,vet=2,bc=1,tankHp=1,tankSp=1,vehSp=1,bldHp=1,gunRg=0,
                hero="raven",bar=new[]{"conscript","irocket","raven"},fac=new[]{"apc","mauler","flaktrack","radar","goliath","rampart","siege","sentinel","rockettruck","aegis"},air=new[]{"jet","skylift","hornet"},sup="sentinel",star="rampart",sw="hyper",sn="Jericho III Silo",sm="isilo",blds=new[]{"ipower","isupply","ibarracks","ifactory","iflak","iair","isilo","ihq"},
                rk=new Dictionary<string,int>{{"hornet",3},{"aegis",2},{"rockettruck",2},{"raven",2},{"goliath",2},{"rampart",3},{"siege",4},{"sentinel",5}},aiBar=new[]{new Wt("conscript",5,5),new Wt("irocket",5,5)},aiFac=new[]{new Wt("aegis",0.5f,0.5f),new Wt("rockettruck",1f,1f),new Wt("apc",.8f,.6f),new Wt("mauler",7,4),new Wt("flaktrack",2,2),new Wt("goliath",2,1),new Wt("rampart",4.5f,4.5f),new Wt("siege",1.5f,1.5f)},aiAir=new[]{new Wt("hornet",1f,1.5f),new Wt("jet",1,1)},
                pw=new[]{new Pw("precision","prec",1,3),new Pw("recon","scan",1,1),new Pw("airstrike","strike",3,3),new Pw("jammer","jam",3,2),new Pw("dome","dome",5,1),new Pw("harop","raid",2,2),new Pw("cyber","cyber",4,1),new Pw("rampage","cruise",4,2),new Pw("bunker","mop",5,1)}},
        };
        public static readonly Dictionary<string,Ak> Kinds=new Dictionary<string,Ak>{{"arty",new Ak(180,false,false)},{"strike",new Ak(210,false,false)},{"drop",new Ak(200,true,false)},{"scan",new Ak(90,false,false)},{"fix",new Ak(150,false,false)},{"cash",new Ak(210,false,true)},{"boost",new Ak(180,false,false)},{"mines",new Ak(180,true,false)},{"raid",new Ak(180,false,false)},{"jam",new Ak(200,false,false)},{"heavy",new Ak(210,false,false)},{"storm",new Ak(300,false,false)},{"guns",new Ak(300,false,false)},{"carpet",new Ak(300,false,false)},{"line",new Ak(300,false,false)},{"fort",new Ak(240,false,true)},{"hole",new Ak(210,true,false)},{"dome",new Ak(300,true,false)},{"ball",new Ak(300,false,false)},{"prec",new Ak(180,false,false)},{"cruise",new Ak(210,false,false)},{"isk",new Ak(240,false,false)},{"hyps",new Ak(300,false,false)},{"mop",new Ak(300,false,false)},{"cyber",new Ak(240,false,false)}};
        public static Def Unit(string id) { foreach (var d in Units) if (d.id == id) return d; return null; }
        public static Def Bld(string id) { foreach (var d in Blds) if (d.id == id) return d; return null; }
    }
}

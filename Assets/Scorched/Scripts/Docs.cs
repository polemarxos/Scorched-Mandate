using System;
using System.Collections.Generic;

namespace Scorched
{
    /// <summary>
    /// Doctrines: three ways to lead the army of each country. A doctrine makes a copy of the country with other prices, lists and strengths; 0 is the army as it is.
    /// Every one is better at something, pays for it somewhere else and gives up one unit.
    /// </summary>
    public static class Docs
    {
        public static readonly Dictionary<string, string[]> Of = new Dictionary<string, string[]> { ["us"] = new[] { "air", "drone", "inf" }, ["cn"] = new[] { "eco", "rocket", "armor" }, ["ru"] = new[] { "armor", "rocket", "def" }, ["tr"] = new[] { "drone", "inf", "rocket" }, ["gr"] = new[] { "air", "armor", "inf" }, ["ir"] = new[] { "rocket", "def", "inf" }, ["il"] = new[] { "air", "armor", "def" } };
        /// <summary>Strength and damage on top, so that no doctrine is simply the best (Tools/Balance -- docs).</summary>
        public static readonly Dictionary<string, float> Even = new Dictionary<string, float> { ["us1"] = 1.02f, ["us2"] = 1.03f, ["us3"] = .95f, ["cn1"] = .935f, ["cn2"] = 1.09f, ["cn3"] = .945f, ["ru1"] = .965f, ["ru2"] = .96f, ["ru3"] = .965f, ["tr1"] = 1f, ["tr2"] = .94f, ["tr3"] = 1.02f, ["gr1"] = .98f, ["gr2"] = .96f, ["gr3"] = .9f, ["ir1"] = 1.03f, ["ir2"] = .965f, ["ir3"] = .92f, ["il1"] = 1.045f, ["il2"] = .99f, ["il3"] = .965f };
        /// <summary>The unit each doctrine is known for. Where the country does not have it otherwise, it comes with the doctrine and carries its real name.</summary>
        public static readonly Dictionary<string, string[]> Stars = new Dictionary<string, string[]> { ["us"] = new[] { "jet", "falcon", "commando" }, ["cn"] = new[] { "guntruck", "longbow", "rampart" }, ["ru"] = new[] { "rampart", "longbow", "aegis" }, ["tr"] = new[] { "falcon", "commando", "longbow" }, ["gr"] = new[] { "jet", "goliath", "guntruck" }, ["ir"] = new[] { "stormrack", "aegis", "commando" }, ["il"] = new[] { "falcon", "rampart", "aegis" } };
        static readonly Dictionary<string, Fact> facts = new Dictionary<string, Fact>
        {
            ["us2"] = new Fact("falcon", "MQ-9 Reaper", 2.2f, 440, 0, "4 × Hellfire", 8), ["us3"] = new Fact("commando", "Green Berets", 0, 0, 1, null),
            ["cn1"] = new Fact("guntruck", "CSK-181", 8, 115, 5, "12.7 mm", 2), ["cn2"] = new Fact("longbow", "DF-11", 30, 60, 4, "DF-11, 500 kg", 300), ["cn3"] = new Fact("rampart", "ZTZ-100", 40, 70, 3, "105 mm, GL-6", 5),
            ["ru1"] = new Fact("rampart", "T-80BVM Arena-M", 46, 70, 3, "125 mm 2A46M-4", 5), ["ru2"] = new Fact("longbow", "OTR-21 Tochka-U", 18, 60, 4, "9M79-1, 480 kg", 120), ["ru3"] = new Fact("aegis", "S-400", 40, 60, 3, "4 × 48N6", 250),
            ["tr2"] = new Fact("commando", "Maroon Berets", 0, 0, 1, null), ["tr3"] = new Fact("longbow", "Bora", 35, 80, 3, "Bora, 470 kg", 280), ["gr3"] = new Fact("guntruck", "M1117 Guardian", 13.4f, 101, 3, "12.7 mm, 40 mm", 2),
            ["ir1"] = new Fact("stormrack", "Fath-360", 18, 80, 3, "Fath-360, 150 kg", 120), ["ir2"] = new Fact("aegis", "Bavar-373", 40, 60, 3, "4 × Sayyad-4", 200), ["ir3"] = new Fact("commando", "Saberin", 0, 0, 1, null),
            ["il1"] = new Fact("falcon", "Heron TP", 5.4f, 370, 0, null, 15), ["il2"] = new Fact("rampart", "Merkava Mk 4 Barak", 65, 64, 4, "120 mm MG253, Trophy", 6, 1.02f), ["il3"] = new Fact("aegis", "David's Sling", 40, 80, 3, "12 × Stunner", 300, 1.04f)
        };
        public static Fact Fact(Nat n, string id) => n.doc > 0 && facts.TryGetValue(n.id + n.doc, out var f) && f.id == id ? f : null;
        static readonly Dictionary<string, Nat> made = new Dictionary<string, Nat>();
        public static Nat Get(Nat n, int doc) { if (doc < 1 || doc > 3) return n; lock (made) { string k = n.id + doc; if (!made.TryGetValue(k, out var q)) made[k] = q = Make(n, doc); return q; } }
        /// <summary>For measuring: forget what was made before.</summary>
        public static void Clear() { lock (made) made.Clear(); }
        /// <summary>What a country gives up with a doctrine, null when it is nothing.</summary>
        public static string Gone(string nat, int doc) { string t = Of[nat][doc - 1]; return t == "air" || t == "inf" || t == "eco" ? "goliath" : t == "armor" ? "hornet" : t == "drone" ? "siege" : t == "rocket" ? nat == "ir" ? "goliath" : "hornet" : nat == "ir" ? "longbow" : "hornet"; }

        static Nat Make(Nat o, int doc)
        {
            var n = o.Copy(); n.doc = doc; n.dt = Of[n.id][doc - 1]; string gone = Gone(n.id, doc); string[] Less(string[] a) => Array.FindAll(a, k => k != gone); Wt[] LessW(Wt[] a) => Array.FindAll(a, w => w.k != gone); n.bar = Less(n.bar); n.fac = Less(n.fac); n.air = Less(n.air); n.aiBar = LessW(n.aiBar); n.aiFac = LessW(n.aiFac); n.aiAir = LessW(n.aiAir); n.rk.Remove(gone);
            void Sooner(params string[] ks) { foreach (var k in ks) if (n.rk.TryGetValue(k, out int r) && r > 2) n.rk[k] = r - 1; } void More(Wt[] a, float f, params string[] ks) { for (int i = 0; i < a.Length; i++) if (Array.IndexOf(ks, a[i].k) >= 0) a[i] = new Wt(a[i].k, a[i].a * f, a[i].b * f); }
            switch (n.dt)
            {
                case "armor": Sooner("goliath", "behemoth", "rampart"); More(n.aiFac, 1.4f, "mauler", "goliath", "behemoth", "rampart"); break;
                case "air": Sooner("hornet"); More(n.aiAir, 1.5f, "hornet", "jet"); n.pilot *= 1.1f; break;
                case "rocket": Sooner("rockettruck", "stormrack", "longbow", "siege"); More(n.aiFac, 1.5f, "rockettruck", "stormrack", "longbow", "siege"); n.swCd *= .8f; break;
                case "inf": More(n.aiBar, 1.5f, "conscript", "irocket", "commando"); break;
                case "def": Sooner("aegis"); n.gunRg += 3; n.bldHp *= 1.25f; break;
                case "drone": Sooner("falcon"); break;
                case "eco": n.fast *= .86f; n.stock *= 1.3f; break;
            }
            string st = Stars[n.id][doc - 1]; void Join(ref string[] a, ref Wt[] w, float early, float late) { if (Array.IndexOf(a, st) >= 0) return; a = Add(a, st); w = new List<Wt>(w) { new Wt(st, early, late) }.ToArray(); n.rk[st] = st == "guntruck" ? 1 : st == "commando" || st == "falcon" ? 2 : 3; }
            if (st == "commando") Join(ref n.bar, ref n.aiBar, 3, 3); else if (st == "falcon") Join(ref n.air, ref n.aiAir, 5, 5); else if (st != "jet") Join(ref n.fac, ref n.aiFac, st == "guntruck" ? 4 : 2, st == "guntruck" ? 3 : 2.5f);
            float e = Even.TryGetValue(n.id + doc, out var v) ? v : 1; n.hp *= e; n.dmg *= e; return n;
        }
        static string[] Add(string[] a, string k) => new List<string>(a) { k }.ToArray();
        /// <summary>The units and buildings of a country with a doctrine.</summary>
        public static void Defs(Nat n, Dictionary<string, Def> u, Dictionary<string, Def> b)
        {
            if (n.doc == 0) return; float Rd(float v) => (float)Math.Round(v / 10) * 10; foreach (var d in u.Values)
            {
                bool tank = d.ar == Ar.Tank && !d.sup && !d.ship, plane = d.fly && !d.sup, inf = d.ar == Ar.Inf && !d.hero, art = d.w != null && !d.sup && !d.ship && (d.w.fx == Fx.Arc || d.w.arm); float cost = 1, hp = 1, time = 1; switch (n.dt)
                {
                    case "armor": if (tank) { cost = .92f; hp = 1.07f; time = .9f; } else if (plane) cost = 1.25f; break;
                    case "air": if (plane && d.w != null) { cost = .8f; hp = 1.1f; time = .8f; if (d.ammo > 0) d.ammo++; } else if (tank) cost = 1.06f; break;
                    case "rocket": if (art) { cost = .8f; d.w.rg = (float)Math.Round(d.w.rg * 1.1f); d.w.rate *= .9f; } else if (tank) cost = 1.05f; break;
                    case "inf": if (inf) { cost = .9f; hp = 1.12f; d.sp *= 1.1f; } else if (d.hero) d.hcd *= .7f; else if (d.id == "apc") cost = .75f; else if (tank) cost = 1.1f; break;
                    case "def": if (d.id == "aegis" || d.id == "cdrone" || d.id == "flaktrack") { cost = .85f; if (d.id == "aegis") { d.w.rga = (float)Math.Round(d.w.rga * 1.25f); d.icept *= 1.3f; } } else if (!d.fly && !d.sup) d.sp *= .93f; break;
                    case "drone": if (d.drone && !d.sup) { cost = .72f; hp = 1.3f; time = .8f; } else if (d.id == "radar" || d.id == "cdrone" || d.id == "ewar") cost = .75f; else if (tank) hp = .96f; break;
                    case "eco": if (d.id == "itruck") d.carry *= 1.25f; if (d.w != null && !d.sup) { cost = .95f; hp = .94f; } break;
                }
                d.cost = Rd(d.cost * cost); d.hp = (float)Math.Round(d.hp * hp); d.t *= time;
            }
            foreach (var d in b.Values) { if (n.dt == "def" && d.gun != null) { d.cost = Rd(d.cost * .7f); d.hp = (float)Math.Round(d.hp * 1.2f); } if (n.dt == "air" && d.id == "iair") d.cost = Rd(d.cost * .7f); if (n.dt == "eco" && (d.id == "isupply" || d.id == "ifactory")) d.cost = Rd(d.cost * .85f); }
        }
    }
}

using System; using System.Collections.Generic;
namespace Scorched
{
    /// <summary>One real vehicle: what it is called, its true figures and how good its weapon is next to the others of its kind.</summary>
    public class Fact
    {
        public string id, n, arm; public float ton, kmh, km, g; public int crew;
        public Fact(string id, string n, float ton, float kmh, int crew, string arm, float km = 0, float g = 1) { this.id = id; this.n = n; this.ton = ton; this.kmh = kmh; this.crew = crew; this.arm = arm; this.km = km; this.g = g; }
    }
    /// <summary>
    /// The equipment that each army really has. The card shows the true figures.
    /// In battle weight becomes armour, speed becomes speed and the gun factor becomes damage, always compared with the usual vehicle of that kind and within 15 percent, so that every country can win.
    /// </summary>
    public static class Real
    {
        // the usual vehicle of every kind: tons, km/h
        static readonly Dictionary<string, (float t, float v)> Ref = new Dictionary<string, (float, float)> { ["apc"] = (20, 80), ["mauler"] = (52, 66), ["goliath"] = (60, 66), ["flaktrack"] = (27, 68), ["guntruck"] = (8, 110), ["rockettruck"] = (18, 80), ["stormrack"] = (44, 60), ["siege"] = (42, 62), ["aegis"] = (30, 70), ["longbow"] = (18, 70), ["behemoth"] = (48, 60), ["rampart"] = (65, 62), ["jet"] = (20, 1950), ["hornet"] = (9, 285), ["falcon"] = (.7f, 220), ["skylift"] = (18, 285) };
        public static readonly Dictionary<string, Fact[]> All = new Dictionary<string, Fact[]>
        {
            ["us"] = new[]
            {
                new Fact("sniper", "Sniper Team", 0, 0, 2, "Mk 22 PSR", 1.5f),
                new Fact("wildj", "EA-18G Growler", 15, 1900, 2, "2 × AGM-88E AARGM", 130), new Fact("cdrone", "M-LIDS", 0, 0, 0, "Coyote Block 2", 0),
                new Fact("recon", "MQ-1C Gray Eagle", 1.6f, 280, 0, null), new Fact("atruck", "HEMTT Ammunition", 17.6f, 100, 2, null),
                new Fact("irocket", "Javelin Team", 0, 0, 2, "FGM-148 Javelin", 2.5f, 1.05f), new Fact("dozer", "D7R Bulldozer", 0, 0, 1, null), new Fact("itruck", "HEMTT", 17.6f, 100, 2, null), new Fact("apc", "M1126 Stryker", 16.5f, 97, 11, "12.7 mm M2", 2),
                new Fact("mauler", "M1A2 SEPv2 Abrams", 64.6f, 67, 4, "120 mm L/44 M256", 4, 1.04f), new Fact("goliath", "M1A2 SEPv3 Abrams", 66.8f, 67, 4, "120 mm L/44 M256A1", 4, 1.06f), new Fact("flaktrack", "Stryker M-SHORAD", 18.8f, 97, 3, "30 mm XM914, Stinger", 8, 1.02f),
                new Fact("radar", "AN/TPQ-53", 0, 0, 4, null, 60), new Fact("rockettruck", "M142 HIMARS", 16.2f, 85, 3, "6 × 227 mm GMLRS", 84, 1.06f), new Fact("siege", "M109A7 Paladin", 35.4f, 61, 4, "155 mm L/39", 30, .96f), new Fact("aegis", "MIM-104 Patriot", 35, 80, 3, "PAC-3", 60, 1.05f),
                new Fact("jet", "F-35A Lightning II", 13.3f, 1960, 1, "2 × GBU-31 JDAM", 28, 1.06f), new Fact("hornet", "AH-64E Apache", 10.4f, 300, 2, "16 × AGM-114 Hellfire", 8, 1.05f), new Fact("skylift", "CH-47F Chinook", 22.7f, 302, 3, null),
                new Fact("lander", "LCU 1700", 0, 20, 13, null), new Fact("frigate", "Freedom class LCS", 3500, 87, 50, "57 mm Mk 110"), new Fact("destroyer", "Arleigh Burke class", 9200, 56, 320, "127 mm Mk 45, 96 VLS")
            },
            ["cn"] = new[]
            {
                new Fact("sniper", "Sniper Team", 0, 0, 2, "QBU-202", 1.2f),
                new Fact("wildj", "J-16D", 0, 0, 2, "2 × YJ-91", 110), new Fact("cdrone", "LW-30", 0, 0, 0, "30 kW laser", 0),
                new Fact("recon", "BZK-005", 1.3f, 210, 0, null),
                new Fact("irocket", "HJ-12 Team", 0, 0, 2, "HJ-12", 4, 1.02f), new Fact("apc", "ZBL-08", 21, 100, 10, "30 mm", 4), new Fact("mauler", "Type 96A", 42.8f, 65, 3, "125 mm ZPT-98", 3, .98f), new Fact("goliath", "Type 99A", 55, 76, 3, "125 mm ZPT-98A", 5, 1.03f),
                new Fact("flaktrack", "PGZ-09", 35, 55, 3, "2 × 35 mm", 4, 1.05f), new Fact("radar", "SLC-2 Radar", 0, 0, 4, null, 50), new Fact("stormrack", "PHL-16", 45, 60, 4, "8 × 370 mm", 280, 1.04f), new Fact("siege", "PLZ-05", 35, 56, 5, "155 mm L/52", 40, 1.02f), new Fact("aegis", "HQ-17A", 30, 80, 3, "8 × HQ-17A", 20),
                new Fact("jet", "J-20", 17, 2100, 1, "LS-6", 60, 1.04f), new Fact("hornet", "Z-10", 7, 270, 2, "8 × AKD-10", 10), new Fact("skylift", "Z-8G", 13.8f, 275, 3, null),
                new Fact("boat", "Type 022 Houbei", 220, 67, 12, "30 mm AK-630"), new Fact("lander", "Type 726 LCAC", 160, 110, 5, null), new Fact("frigate", "Type 054A", 4000, 50, 165, "76 mm, 32 VLS"), new Fact("destroyer", "Type 052D", 7500, 56, 280, "130 mm H/PJ-45, 64 VLS")
            },
            ["ru"] = new[]
            {
                new Fact("sniper", "Sniper Team", 0, 0, 2, "SV-98", 1),
                new Fact("wildj", "Su-35S", 19, 2500, 1, "2 × Kh-31P", 110), new Fact("ewar", "Krasukha-4", 0, 0, 0, null, 0), new Fact("cdrone", "Tigr with Yolka", 0, 0, 0, "Yolka interceptor drones", 0),
                new Fact("recon", "Orlan-10", 0, 150, 0, null), new Fact("atruck", "KamAZ Ammunition", 0, 95, 2, null),
                new Fact("irocket", "Kornet Team", 0, 0, 2, "9M133 Kornet", 5.5f, 1.05f), new Fact("dozer", "BAT-2", 39.7f, 60, 2, null), new Fact("itruck", "KamAZ-6350", 0, 95, 2, null), new Fact("apc", "BTR-82A", 15.4f, 80, 10, "30 mm 2A72", 4), new Fact("mauler", "T-72B3M", 46.5f, 65, 3, "125 mm 2A46M-5", 5, 1), new Fact("goliath", "T-90M", 48, 60, 3, "125 mm 2A46M-5", 5, 1.03f), new Fact("behemoth", "BMPT Terminator", 48, 60, 5, "2 × 30 mm 2A42, 4 × Ataka", 6, 1),
                new Fact("flaktrack", "2K22 Tunguska", 35, 65, 4, "2 × 30 mm 2A38M, 8 × 9M311", 8, 1.06f), new Fact("radar", "Zoopark-1", 16.1f, 60, 3, null, 40), new Fact("rockettruck", "Tornado-G", 14, 90, 2, "40 × 122 mm", 40, .98f), new Fact("siege", "2S19 Msta-S", 42, 60, 5, "152 mm 2A64", 29, 1), new Fact("aegis", "Tor-M2", 37, 65, 3, "16 × 9M338K", 16, 1),
                new Fact("jet", "Su-34", 22.5f, 1900, 2, "FAB-500 UMPK", 60, 1.05f), new Fact("hornet", "Ka-52 Alligator", 10.8f, 300, 2, "30 mm 2A42, Vikhr", 10, 1.05f), new Fact("skylift", "Mi-8AMTSh", 13, 250, 3, null),
                new Fact("boat", "Raptor class", 23, 89, 3, "14.5 mm"), new Fact("lander", "Dyugon class", 280, 65, 7, null), new Fact("frigate", "Admiral Grigorovich", 4035, 56, 200, "100 mm A-190, 8 × Kalibr"), new Fact("destroyer", "Udaloy class", 7570, 65, 300, "2 × 100 mm AK-100")
            },
            ["tr"] = new[]
            {
                new Fact("sniper", "Sniper Team", 0, 0, 2, "JNG-90 Bora", 1.2f),
                new Fact("wildj", "F-16C with HARM", 8.9f, 2120, 1, "2 × AGM-88 HARM", 110), new Fact("ewar", "Koral", 0, 0, 0, null, 0), new Fact("cdrone", "İHTAR", 0, 0, 0, null, 0),
                new Fact("recon", "Bayraktar Gözcü", 0, 0, 0, null),
                new Fact("irocket", "OMTAS Team", 0, 0, 2, "OMTAS", 4, 1.02f), new Fact("dozer", "TOSUN", 0, 0, 2, null), new Fact("apc", "ACV-15", 14, 65, 11, "12.7 mm", 2), new Fact("guntruck", "Otokar Cobra II", 13, 110, 10, "12.7 mm", 2), new Fact("mauler", "Leopard 2A4", 55.2f, 72, 4, "120 mm L/44", 4, 1), new Fact("goliath", "Altay T1", 65, 65, 4, "120 mm L/55", 4, 1.05f),
                new Fact("flaktrack", "Korkut", 31, 65, 3, "2 × 35 mm KDC-02", 4, 1.05f), new Fact("radar", "Kalkan Radar", 0, 0, 2, null, 60), new Fact("rockettruck", "T-300 Kasırga", 23, 80, 3, "4 × 302 mm TRG-300", 120, 1.03f), new Fact("siege", "T-155 Fırtına", 47, 67, 5, "155 mm L/52", 40, 1.03f), new Fact("aegis", "Hisar-A+", 30, 65, 3, "4 × Hisar-A+", 15, .98f),
                new Fact("jet", "F-16C Block 50", 8.9f, 2120, 1, "GBU-10, SOM", 250, 1), new Fact("hornet", "T129 ATAK", 5, 281, 2, "20 mm, 8 × UMTAS", 8, 1), new Fact("falcon", "Bayraktar TB2", .7f, 220, 0, "4 × MAM-L", 15, 1), new Fact("skylift", "CH-47F Chinook", 22.7f, 302, 3, null),
                new Fact("boat", "Kaan class MRTP33", 120, 87, 18, "25 mm"), new Fact("lander", "Ç-151 class LCT", 1155, 33, 28, null), new Fact("frigate", "Ada class", 2400, 54, 93, "76 mm, 8 × Atmaca"), new Fact("destroyer", "İstanbul class", 3000, 54, 125, "76 mm, 16 × Atmaca, 16 VLS")
            },
            ["gr"] = new[]
            {
                new Fact("sniper", "Sniper Team", 0, 0, 2, "Kefefs", 0.8f),
                new Fact("wildj", "F-16C Block 52+", 8.9f, 2120, 1, "2 × AGM-88 HARM, ASPIS II", 110), new Fact("cdrone", "Kentavros", 0, 0, 0, null, 0),
                new Fact("recon", "Orbiter 3", 0, 130, 0, null),
                new Fact("irocket", "Kornet-E Team", 0, 0, 2, "9M133 Kornet-E", 5.5f, 1.05f), new Fact("apc", "Leonidas II", 14.8f, 70, 10, "12.7 mm M2", 2), new Fact("mauler", "Leopard 2A4 GR", 55.2f, 72, 4, "120 mm L/44", 4, 1), new Fact("goliath", "Leopard 2A6 HEL", 62.3f, 70, 4, "120 mm L/55", 5, 1.06f),
                new Fact("flaktrack", "ASRAD Hellas", 4.5f, 110, 3, "4 × Stinger, 12.7 mm", 8, .95f), new Fact("radar", "ARTHUR Radar", 31, 40, 4, null, 60), new Fact("rockettruck", "M270 MLRS", 24.9f, 64, 3, "12 × 227 mm", 70, 1.06f), new Fact("siege", "PzH 2000", 55.8f, 67, 5, "155 mm L/52", 40, 1.06f), new Fact("aegis", "TOR-M1", 34, 65, 3, "8 × 9M331", 12, 1),
                new Fact("jet", "Rafale F3R", 10.3f, 1910, 1, "SCALP EG, AASM", 250, 1.05f), new Fact("hornet", "AH-64D Apache", 8, 284, 2, "16 × AGM-114 Hellfire", 8, 1.03f), new Fact("skylift", "CH-47D Chinook", 22.7f, 298, 3, null),
                new Fact("boat", "Machitis class", 575, 44, 45, "76 mm, 40 mm"), new Fact("lander", "Zubr class", 555, 117, 31, "2 × 30 mm AK-630"), new Fact("frigate", "Hydra class", 3350, 57, 199, "127 mm Mk 45, 8 × Harpoon"), new Fact("destroyer", "Kimon class FDI", 4500, 50, 125, "76 mm, 8 × Exocet, 32 × Aster 30")
            },
            ["ir"] = new[]
            {
                new Fact("sniper", "Sniper Team", 0, 0, 2, "AM-50 Sayyad", 1.5f),
                new Fact("wildt", "Hormuz-1 Launcher", 0, 0, 0, "Hormuz-1", 300), new Fact("ewar", "Cobra V8", 0, 0, 0, null, 0), new Fact("cdrone", "Majid AD-08", 0, 0, 0, "8 × AD-08", 8),
                new Fact("recon", "Mohajer-6", .7f, 200, 0, null),
                new Fact("irocket", "Toophan Team", 0, 0, 3, "Toophan", 3.8f, 1), new Fact("apc", "Boragh", 13, 65, 11, "12.7 mm DShK", 2), new Fact("guntruck", "Safir Jeep", 2, 100, 3, "12.7 mm", 2), new Fact("mauler", "T-72S", 44.5f, 60, 3, "125 mm 2A46M", 4, .98f), new Fact("goliath", "Karrar", 51, 70, 3, "125 mm 2A46M", 5, 1.02f),
                new Fact("flaktrack", "ZSU-23-4 Shilka", 19, 50, 4, "4 × 23 mm", 2.5f, 1), new Fact("radar", "Matla-ul-Fajr", 0, 0, 3, null, 300), new Fact("rockettruck", "Fajr-5", 15, 60, 4, "4 × 333 mm", 75, 1), new Fact("longbow", "Fateh-110", 15, 60, 4, "Fateh-110, 450 kg", 300, 1), new Fact("siege", "Raad-2", 36, 65, 5, "155 mm L/39", 24, .96f), new Fact("aegis", "3rd Khordad", 30, 65, 3, "3 × Taer-2B", 75, 1),
                new Fact("boat", "Peykaap II", 13.8f, 96, 3, "2 × Nasr-1"), new Fact("frigate", "Moudge class", 1500, 56, 140, "76 mm Fajr-27, 4 × Noor"), new Fact("destroyer", "Sahand", 2000, 56, 140, "76 mm Fajr-27, 8 × Qader")
            },
            ["il"] = new[]
            {
                new Fact("sniper", "Sniper Team", 0, 0, 2, "HTR 2000", 1.2f),
                new Fact("wildt", "Harpy Launcher", 0, 0, 0, "IAI Harpy", 200), new Fact("ewar", "Scorpius-G", 0, 0, 0, null, 0), new Fact("cdrone", "Drone Dome", 0, 0, 0, "laser", 0),
                new Fact("recon", "Hermes 900", 1.1f, 220, 0, null),
                new Fact("irocket", "Spike Team", 0, 0, 2, "Spike LR2", 5.5f, 1.06f), new Fact("dozer", "Caterpillar D9R", 62, 11, 2, null), new Fact("apc", "Eitan", 35, 90, 12, "12.7 mm / 30 mm", 2), new Fact("mauler", "Merkava Mk 4", 65, 64, 4, "120 mm MG253", 4, 1.02f), new Fact("goliath", "Namer", 60, 60, 3, "30 mm Mk 44, 2 × Spike", 5.5f, .96f), new Fact("rampart", "Merkava Mk 4M Trophy", 65, 64, 4, "120 mm MG253, LAHAT", 6, 1.02f),
                new Fact("flaktrack", "M163 Hovet", 12.3f, 64, 4, "20 mm M61 Vulcan", 1.6f, .97f), new Fact("radar", "EL/M-2084", 0, 0, 3, null, 100), new Fact("rockettruck", "M270 Menatetz", 24.9f, 64, 3, "12 × 227 mm", 70, 1.06f), new Fact("siege", "M109 Doher", 27.5f, 56, 6, "155 mm L/39", 24, .96f), new Fact("aegis", "Iron Dome", 30, 80, 3, "20 × Tamir", 70, 1.04f),
                new Fact("jet", "F-35I Adir", 13.3f, 1960, 1, "2 × SPICE 1000", 100, 1.06f), new Fact("hornet", "AH-64D Saraf", 8, 284, 2, "Hellfire, Spike NLOS", 32, 1.05f), new Fact("skylift", "CH-53 Yas'ur", 19, 270, 3, null),
                new Fact("boat", "Shaldag class", 58, 74, 10, "25 mm Typhoon"), new Fact("lander", "Nahshon class", 2500, 28, 16, null), new Fact("frigate", "Sa'ar 5", 1275, 61, 74, "8 × Harpoon, 64 × Barak"), new Fact("destroyer", "Sa'ar 6", 1900, 48, 70, "76 mm, 16 × Gabriel V, 72 VLS")
            }
        };
        public static Fact Of(string nat, string id) { if (All.TryGetValue(nat, out var l)) foreach (var f in l) if (f.id == id) return f; return null; }
        /// <summary>One strong and one weak side for every country, taken from its economy, its land and its army.</summary>
        public static void Trait(Nat n)
        {
            Strategic(n, n.id == "us" ? 13000 : n.id == "cn" ? 13500 : n.id == "ru" ? 11500 : n.id == "il" ? 5500 : n.id == "ir" ? 2000 : n.id == "tr" ? 561 : 165); switch (n.id)
            {
                case "us": n.eco = 1.15f; n.stock = 1.4f; n.fast = 1.15f; break;
                case "cn": n.stock = 1.3f; n.fast = .8f; n.learn = .5f; break;
                case "ru": n.stock = 1.8f; n.cost *= 1.1f; break;
                case "tr": n.cost *= .88f; n.pilot = .75f; break;
                case "gr": n.eco = .88f; n.stock = .6f; n.pilot = 1.3f; n.dodge = .35f; n.elite = true; break;
                case "ir": n.eco = .92f; n.stock = 1.2f; n.deep = 2.5f; break;
                case "il": n.eco = 1.1f; n.stock = .5f; n.dome = 24; n.known = true; break;
            }
        }
        /// <summary>Missiles on one launcher and targets at the same time, as far as they are published, and how each country hunts radars and drones.</summary>
        static void Radio(string nat, Def d)
        {
            if (d.id == "aegis") { var (m, g) = nat == "us" ? (16, 4) : nat == "ru" ? (16, 4) : nat == "il" ? (20, 8) : nat == "ir" ? (3, 3) : nat == "tr" ? (4, 3) : nat == "cn" ? (8, 4) : (8, 2); d.mag = m; d.tgt = g; d.rel = 6 + 1.1f * m; }
            if (d.id == "wildj") d.jams = nat == "us" || nat == "cn";
            if (d.id == "wildt") { if (nat == "il") { d.w.slow = true; d.w.v = 14; d.w.rg = 90; d.w.d = 300; d.w.rate = 13; } else { d.w.rg = 110; d.w.v = 38; d.w.d = 460; d.w.rate = 20; } }
            if (d.id == "cdrone") { d.kind = nat == "cn" || nat == "il" ? "las" : nat == "gr" || nat == "tr" ? "jam" : "msl"; if (d.kind != "msl") { d.w.ty = Dt.Laser; d.w.fx = d.kind == "las" ? Fx.Laser : Fx.None; d.w.d = d.kind == "las" ? 18 : 26; d.w.rate = .25f; } }
        }
        static float C(float v, float p) => (float)Math.Max(.85, Math.Min(1.15, Dm.Pow(v, p)));
        /// <summary>Gives a unit its real name and turns the true figures into battle figures.</summary>
        public static void Apply(string nat, Def d, Fact own = null)
        {
            var f = own ?? Of(nat, d.id); if (f == null) return; d.n = f.n; d.fact = f; float hp = 1, sp = 1; if (Ref.TryGetValue(d.id, out var r)) { if (f.ton > 0) hp = C(f.ton / r.t, d.fly ? .25f : .4f); if (f.kmh > 0) sp = C(f.kmh / r.v, .6f); }
            d.hp = (float)Math.Round(d.hp * hp); d.sp *= sp; if (d.w != null) d.w.d *= f.g; if (d.w2 != null) d.w2.d *= f.g; Radio(nat, d); if (d.w != null && d.w.fx == Fx.Arc && f.km > 0) Reach(d.w, f.km); if (d.w != null) d.cost = (float)Math.Round(d.cost * hp * f.g * Dm.Pow(sp, .3) / 10) * 10;
        }
        /// <summary>Artillery and rockets: the true range decides the range in battle, and whoever reaches further has the larger explosion, the longer wait and the dearer shot.</summary>
        static void Reach(Wpn w, float km)
        {
            float rg = 7.6f * (float)Math.Sqrt(km), k = rg / w.rg, aoe = 1.2f + .03f * rg, old = w.aoe; w.rg = (float)Math.Round(rg); w.min = (float)Math.Round(w.min * Math.Sqrt(k)); w.aoe = (float)Math.Round(aoe * 10) / 10; w.v *= (float)Math.Sqrt(Math.Max(1, k)); w.rate *= (float)Dm.Pow(k, .5); w.d *= (float)Math.Max(.8, Math.Min(1.25, old / aoe));
        }
        static float Kind(Dt t, Fx fx) => t == Dt.Bullet || t == Dt.Cmd ? .008f : t == Dt.Laser ? .003f : t == Dt.Shell ? .05f : t == Dt.Sam ? .18f : t == Dt.Rocket ? .11f : fx == Fx.Arc ? .1f : .09f;
        /// <summary>What one salvo costs once the ammunition store is empty.</summary>
        public static float Price(Wpn w) => w == null ? 0 : (float)Math.Round(w.d * Math.Max(1, w.burst) * Kind(w.ty, w.fx) * (w.fx == Fx.Arc || w.arm && !w.slow ? (float)Dm.Pow(w.rg / 45, 1.3) : 1) * 100) / 100;
        /// <summary>The superweapon of a country: how far it really flies decides the size of the explosion, the price of a launch and the time until the next one.</summary>
        static void Strategic(Nat n, float km) { float l = (float)Dm.Log10(km / 100); n.swKm = km; n.swR = .8f + .2f * l; n.swCost = (float)Math.Round((2000 + 1600 * l) / 100) * 100; n.swCd = (float)Math.Round((230 + 50 * l) / 10) * 10; }
        /// <summary>Ammunition that a country's power takes from the store.</summary>
        public static float PowerCost(int rank) => rank <= 1 ? 250 : rank == 2 ? 500 : rank == 3 ? 900 : rank == 4 ? 1500 : 2200;
        /// <summary>What a truck with bought ammunition brings.</summary>
        public const int Truck = 2200;
        /// <summary>Super vehicles fire for free, so the shots are in the price: the vehicle, and on top twenty of the dearest long-range rockets, or three minutes of its own fire where that is worth more.</summary>
        public static float SupPrice(Def d)
        {
            var far = new Wpn { ty = Dt.Blast, fx = Fx.Arc, d = 430, rg = 132 }; float own = 0; foreach (var w in new[] { d.w, d.w2, d.w3 }) if (w != null && w.rate > 0) own += Price(w) * 180 / w.rate; return (float)Math.Round((d.cost + Math.Max(20 * Price(far), own)) / 100) * 100;
        }
        public const float Store = .5f;
    }
}

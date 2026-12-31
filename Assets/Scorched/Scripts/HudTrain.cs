using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Scorched
{
    /// <summary>What is on the screen during training, survival and replays, and the page of the keys.</summary>
    public partial class Hud
    {
        // ---- training: one thing after another, and the next comes when it is done
        class Step { public string el, en, point; public Func<bool> done; public Func<Ent> at; public Step(string el, string en, Func<bool> done, string point = null, Func<Ent> at = null) { this.el = el; this.en = en; this.done = done; this.point = point; this.at = at; } }
        int lesson; float lessT, camX, camZ, camD; Step[] steps; /* the square on the command bar that is meant */ string point;
        public int LessonNow => lesson; public int Lessons => steps == null ? 0 : steps.Length;
        public void Lesson(int i) { lesson = i; lessT = 0; camX = G.V.tx; camZ = G.V.tz; camD = G.V.dist; done0 = true; if (steps == null || i == 0) steps = MakeSteps(); }
        bool HasB(string k) => S.blds.Any(b => b.pl == Me && b.k == k && b.prog >= 1); int CountU(string k) => S.units.Count(u => u.pl == Me && u.k == k); Ent Bl(string k) => S.blds.FirstOrDefault(b => b.pl == Me && b.k == k && b.prog >= 1); Ent Doz() => S.units.FirstOrDefault(u => u.pl == Me && u.d.builder);
        bool SelB(string k) => G.sel.Count == 1 && S.Get(G.sel[0])?.k == k; bool SelU(string k) => G.sel.Any(i => S.Get(i)?.k == k);
        Step[] MakeSteps()
        {
            string Ky(string id) => Keys.Name(id); string bar = Data.Nats.Length > 0 ? "" : ""; return new[]
            {
                new Step($"Κούνα την κάμερα: {Ky("left")} {Ky("right")} {Ky("up")} {Ky("down")} ή το ποντίκι στην άκρη της οθόνης. Με τη ροδέλα κάνεις ζουμ.", $"Move the camera: {Ky("left")} {Ky("right")} {Ky("up")} {Ky("down")} or the mouse at the edge of the screen. The wheel zooms.", () => Mathf.Abs(G.V.tx - camX) + Mathf.Abs(G.V.tz - camZ) > 9 || Mathf.Abs(G.V.dist - camD) > 9),
                new Step($"Η μπουλντόζα χτίζει τα πάντα. Κάνε αριστερό κλικ πάνω της ή πάτα {Ky("dozer")}.", $"The dozer builds everything. Left click on it, or press {Ky("dozer")}.", () => SelU("dozer"), null, Doz),
                new Step($"Χωρίς ρεύμα δεν δουλεύει τίποτα. Με τη μπουλντόζα επιλεγμένη πάτα το Reactor κάτω και κάνε κλικ κοντά στη βάση. Με {Ky("turn")} το γυρίζεις πριν το βάλεις.", $"Nothing works without power. With the dozer selected press the Reactor below, then click near the base. {Ky("turn")} turns it before you place it.", () => HasB("ipower"), "ipower", Doz),
                new Step("Τα χρήματα έρχονται από τα κιβώτια. Χτίσε Supply Depot δίπλα στον κίτρινο κύκλο. Το φορτηγό φορτώνει και ξεφορτώνει μόνο του.", "Money comes from the crates. Build a Supply Depot next to the yellow circle. Its truck loads and unloads by itself.", () => HasB("isupply"), "isupply", () => { Pile q = null; float bd = 1e9f; var P = S.P[Me]; foreach (var p in S.piles) { float d = (p.x - P.sx) * (p.x - P.sx) + (p.z - P.sz) * (p.z - P.sz); if (d < bd) { bd = d; q = p; } } if (q != null) G.Point(q.x, q.z, 9); return null; }),
                new Step("Χτίσε Barracks για να βγάζεις στρατιώτες.", "Build Barracks to train soldiers.", () => HasB("ibarracks"), "ibarracks"),
                new Step("Κλικ στα Barracks και πάρε 4 στρατιώτες. Με δεξί κλικ στο έδαφος ορίζεις πού θα μαζεύονται.", "Click the Barracks and train 4 riflemen. A right click on the ground sets where they gather.", () => CountU("conscript") >= 4, "conscript", () => SelB("ibarracks") ? null : Bl("ibarracks")),
                new Step("Χτίσε War Factory. Μπορείς να βάλεις τη μπουλντόζα να χτίσει κι άλλα στη σειρά με Shift.", "Build a War Factory. With Shift the dozer takes several jobs, one after another.", () => HasB("ifactory"), "ifactory"),
                new Step("Κλικ στο War Factory και πάρε 3 άρματα μάχης.", "Click the War Factory and make 3 battle tanks.", () => CountU("mauler") >= 3, "mauler", () => SelB("ifactory") ? null : Bl("ifactory")),
                new Step("Σύρε πλαίσιο με αριστερό κλικ γύρω από τα άρματα και πάτα Ctrl+1. Από εδώ και πέρα το 1 τα καλεί.", "Drag a box round the tanks with the left button and press Ctrl+1. From now on 1 calls them.", () => G.Grouped(1) > 0),
                new Step("Κάθε βολή ξοδεύει πυρομαχικά, και όταν τελειώσουν δεν ρίχνει τίποτα. Κλικ στην Αποθήκη πυρομαχικών και πάρε ένα Ammo Truck, ή άνοιξε τις αυτόματες αγορές.", "Every shot uses ammunition, and when it runs out nothing fires. Click the Ammo Depot and buy an Ammo Truck, or turn on automatic buying.", () => S.units.Any(u => u.pl == Me && u.k == "atruck") || S.blds.Any(b => b.pl == Me && b.k == "iammo" && (b.auto || b.make.Count > 0)), "atruck", () => SelB("iammo") ? null : Bl("iammo")),
                new Step($"Με κάθε βαθμό διαλέγεις μια δύναμη της χώρας σου. Πάτα {Ky("ranks")} και διάλεξε μία. Θα βγει δεξιά, με δικό της πλήκτρο.", $"Every rank lets you choose a power of your country. Press {Ky("ranks")} and take one. It appears on the right with its own key.", () => S.P[Me].ab.Count > 0),
                new Step($"Ώρα για επίθεση. Πάτα {Ky("army")} για όλο τον στρατό, μετά {Ky("amove")}, και κλικ στο κίτρινο τετράγωνο στον μικρό χάρτη. Έτσι χτυπούν ό,τι βρουν στον δρόμο.", $"Time to attack. Press {Ky("army")} for the whole army, then {Ky("amove")}, and click the yellow square on the small map. They will fight whatever they meet on the way.", () => S.units.Any(u => u.pl == Me && u.d.w != null && (u.ord.k == O.AMove || u.ord.k == O.Attack) && Mathf.Abs(u.x - S.P[Me].sx) + Mathf.Abs(u.z - S.P[Me].sz) > 26)),
                new Step("Γκρέμισε το Command HQ του εχθρού. Αν χάσεις πολλούς, βγάλε κι άλλους και ξαναπήγαινε.", "Bring down the enemy Command HQ. If you lose many, make more and go again.", () => S.winner >= 0)
            };
        }
        /// <summary>The panel of the training battle.</summary>
        void Lessons_(Player P)
        {
            point = null; if (!G.training || steps == null || lesson >= steps.Length) return; if (P.money < 4000 && G.mode == Mode.Play) P.money = 4000; var s = steps[lesson]; bool ok = s.done(); if (ok) { if (lessT == 0) { lessT = Time.unscaledTime; Sfx.Play("good"); } } bool shown = lessT > 0; if (shown && Time.unscaledTime - lessT > (G.held ? 0 : 1.1f) && Event.current.type == EventType.Repaint) { if (lesson + 1 < steps.Length) Lesson(lesson + 1); return; }
            string t = Txt.Greek ? s.el : s.en; const float w = 760; float th = St(1, 24, TextAnchor.UpperLeft).CalcHeight(new GUIContent(t), w - 60), h = th + 92; var r = new Rect((W - w) / 2, 74, w, h); Panel(r); Lab(new Rect(r.x + 30, r.y + 14, 400, 32), T("train") + "  " + (lesson + 1) + "/" + steps.Length, 26, Sand, TextAnchor.MiddleLeft, 0); if (shown) Lab(new Rect(r.xMax - 330, r.y + 14, 300, 32), T("trOk"), 26, Ok, TextAnchor.MiddleRight, 0); else if (lesson + 1 < steps.Length && Button(new Rect(r.xMax - 190, r.y + 12, 164, 36), T("trSkip"), 20)) { Lesson(lesson + 1); return; } Lab(new Rect(r.x + 30, r.y + 54, w - 60, th + 6), t, 24, Ink); for (int i = 0; i < steps.Length; i++) Fill(new Rect(r.x + 30 + i * (w - 60) / steps.Length, r.yMax - 18, (w - 60) / steps.Length - 5, 5), i < lesson || i == lesson && shown ? Ok : i == lesson ? Sand : Dark);
            if (!shown) { point = s.point; if (Event.current.type == EventType.Repaint) { var e = s.at?.Invoke(); if (e != null) G.Point(e.x, e.z, e.U ? 7 : Mathf.Max(e.d.bw, e.d.bh) * 2.1f); } }
        }
        /// <summary>The place on the small map that the training speaks of.</summary>
        void LessonMark(Rect r, float k2) { if (!G.training || steps == null || lesson < steps.Length - 2) return; var F = S.P[1]; float z = 24 + 8 * Mathf.Sin(Time.unscaledTime * 5); Frame(new Rect(r.x + F.sx * k2 - z / 2, r.y + F.sz * k2 - z / 2, z, z), Sand, 3); }

        // ---- survival
        /// <summary>The line below the top bar: which wave, when the next one comes, how many are left.</summary>
        float WaveBar(float y)
        {
            var q = S.surv; if (q == null) return y; float w = 640; var r = new Rect((W - w) / 2, y, w, 40); Glass(r, 18); bool soon = q.next < 11 && q.wave < Surv.Last; Lab(new Rect(r.x + 24, r.y, 220, 40), T("wave") + " " + q.wave + "/" + Surv.Last, 28, Ink, TextAnchor.MiddleLeft, 0); if (q.wave < Surv.Last) Lab(r, T("wnext") + " " + Clock(q.next), 25, soon ? Color.Lerp(Bad, Color.white, .3f + .3f * Mathf.Sin(Time.unscaledTime * 8)) : Sand, TextAnchor.MiddleCenter, 0); else Lab(r, T("wlast"), 25, Sand, TextAnchor.MiddleCenter, 0); Lab(new Rect(r.xMax - 224, r.y, 200, 40), T("wleft") + " " + q.alive, 25, q.alive > 0 ? Bad : Ok, TextAnchor.MiddleRight, 0); return y + 48;
        }

        // ---- replays
        /// <summary>Under the picture while a battle is watched: from whose side, how fast, and which moment.</summary>
        void ReplayBar()
        {
            var q = G.show; float w = Mathf.Min(1180, W - 340), h = 122; var r = new Rect(Mathf.Max(312, (W - w) / 2 + 60), H - h - 16, w, h); if (r.xMax > W - 16) r.x = W - 16 - w; Panel(r); float x = r.x + 16, y = r.y + 12; int n = S.P.Length; float bw = Mathf.Min(190, (w - 32) / (n + 1) - 6);
            if (Button(new Rect(x, y, bw, 40), T("allS"), 20, G.me < 0)) G.Side(-1); for (int i = 0; i < n; i++) { var p = S.P[i]; var b = new Rect(x + (i + 1) * (bw + 6), y, bw, 40); if (Button(b, "", 20, G.me == i)) G.Side(i); Fill(new Rect(b.x + 6, b.y + 7, 5, 26), G.TeamCol[i]); bool wide = bw > 110; Img(new Rect(b.x + 17, b.y + 10, 30, 20), Flag(p.nat.id)); if (wide) { string s = p.name != "" ? p.name : p.nat.n; Lab(new Rect(b.x + 54, b.y, bw - 60, 40), s, FitSize(s, 0, 20, bw - 62), p.dead ? Dim : Ink, TextAnchor.MiddleLeft, 0); } }
            y += 54; if (Button(new Rect(x, y, 56, 44), "", 24)) { G.halt = !G.halt; if (S.tick >= q.end) { G.Seek(0); G.halt = false; } } if (G.halt || S.tick >= q.end) Tri(new Rect(x + 18, y + 11, 22, 22)); else { Fill(new Rect(x + 19, y + 12, 7, 20), Ink); Fill(new Rect(x + 31, y + 12, 7, 20), Ink); } x += 64; foreach (float s in new[] { 1f, 2, 4, 8 }) { if (Button(new Rect(x, y, 50, 44), s + "×", 22, G.speed == s)) G.speed = s; x += 54; }
            x += 14; var t = new Rect(x, y + 14, r.xMax - x - 180, 16); Fill(t, Dark); float f = Mathf.Clamp01(S.tick / (float)Mathf.Max(1, q.end)); Fill(new Rect(t.x, t.y, t.width * f, t.height), Sand); if (G.seek >= 0) { float g = G.seek / (float)q.end; Fill(new Rect(t.x + t.width * g - 2, t.y - 5, 4, 26), Color.white); } Lab(new Rect(t.xMax + 12, y, 156, 44), Clock(S.t) + " / " + Clock(q.end * Sim.DT), 24, Ink, TextAnchor.MiddleLeft, 0); var hit = new Rect(t.x, t.y - 14, t.width, 44); solid.Add(hit); if (Hit(hit)) { G.Seek((int)(q.end * Mathf.Clamp01((Mouse.x - t.x) / t.width))); Event.current.Use(); }
            if (q.off) Lab(new Rect(r.x, r.y - 32, w, 28), T("repOff"), 20, Bad, TextAnchor.MiddleCenter, 2, true);
        }
        void Tri(Rect r) { for (int i = 0; i < 11; i++) Fill(new Rect(r.x + i * r.width / 11, r.y + r.height * i / 22, r.width / 11 + .5f, r.height * (1 - i / 11f)), Ink); }
        /// <summary>The list of battles that can be watched.</summary>
        void Reps(Rect r, float y)
        {
            float x = r.x + 26; if (G.reps == null) G.ScanReps(); if (G.reps.Count == 0) Lab(new Rect(x, y, r.width - 52, 60), T("noreps"), 22, Dim);
            foreach (var f in G.reps.ToArray()) { if (y > r.yMax - 66) break; var p = f.r.plan; var m = MapDef.Of(p.map); var q = new Rect(x, y, r.width - 108, 58); if (Button(q, "", 20, false, !f.ok)) { page = 0; G.Watch(f.path); return; } Img(new Rect(q.x + 8, q.y + 8, 42, 42), MapTex(m), f.ok ? Color.white : new Color(.5f, .5f, .5f)); float fx = q.x + 60; for (int i = 0; i < p.seats.Length && i < 8; i++) { Img(new Rect(fx, q.y + 7, 30, 20), Flag(p.seats[i].nat)); fx += 36; } Lab(new Rect(q.x + 60, q.y + 28, 440, 26), (Txt.Greek ? m.el : m.en) + "  ·  " + Clock(f.r.end * Sim.DT) + "  ·  " + f.r.when.ToString("dd/MM HH:mm") + (f.ok ? "" : "  ·  " + T("oldv")), 17, Dim, TextAnchor.MiddleLeft); if (f.ok && f.r.res > 0) Lab(new Rect(q.xMax - 110, q.y, 98, 58), T(f.r.res == 1 ? "win" : "lose"), 21, f.r.res == 1 ? Ok : Bad, TextAnchor.MiddleRight, 0); if (Button(new Rect(q.xMax + 8, y, 46, 58), "×", 26)) { G.ForgetRep(f); return; } y += 64; }
        }

        // ---- the keys
        public Keys.K grab; string keySay; float keyT = -9; public bool Grabbing => grab != null;
        /// <summary>All shortcuts. A click on one, then the new key.</summary>
        void KeyPage(Rect r)
        {
            Panel(r); float x = r.x + 26, y = r.y + 18, w = r.width - 52; Lab(new Rect(x, y, 400, 40), T("keysT"), 38, Ink, TextAnchor.UpperLeft, 0); if (Button(new Rect(r.xMax - 62, y, 40, 40), "×", 28)) { page = keyBack; grab = null; return; } if (Button(new Rect(r.xMax - 300, y, 226, 40), T("keysR"), 20)) { Keys.Reset(); grab = null; keySay = null; } y += 46; Lab(new Rect(x, y, w, 26), grab != null ? T("keysP") : Time.unscaledTime - keyT < 7 && keySay != null ? keySay : T("keysH"), 19, grab != null ? Sand : Dim, TextAnchor.MiddleLeft); y += 36;
            var e = Event.current; if (grab != null && (e.type == EventType.KeyDown && e.keyCode != KeyCode.None || e.type == EventType.MouseDown)) { if (e.type == EventType.KeyDown) { if (e.keyCode == KeyCode.Escape) { } else if (Keys.Free(e.keyCode)) { var o = Keys.Set(grab, e.keyCode); Sfx.Play("good"); keySay = o == null ? null : T("k_" + o.id) + ": " + (o.now == KeyCode.None ? T("keysN") : T("keysS") + " " + Keys.Name(o.now)); keyT = Time.unscaledTime; } else { Sfx.Play("no"); keySay = T("keysX"); keyT = Time.unscaledTime; } } grab = null; e.Use(); return; }
            int cols = w > 1000 ? 4 : w > 800 ? 3 : 2; var L = Keys.All; int per = Mathf.CeilToInt((L.Count + 3f) / cols); float cw = w / cols, rh = Mathf.Min(41, (r.yMax - y - 16) / per); int row = 0, col = 0; char g = ' '; void Next() { row++; if (row >= per) { row = 0; col++; } }
            foreach (var k in L) { char kg = k.g == 't' ? 'u' : k.g; if (kg != g) { g = kg; if (row >= per - 1) { row = 0; col++; } Lab(new Rect(x + col * cw, y + row * rh, cw - 16, rh), T("kg_" + g), 21, Sand, TextAnchor.MiddleLeft, 0); Next(); } float cx = x + col * cw, cy = y + row * rh; string nm = k.g == 'b' ? T("kb") + " " + k.id.Substring(1) : T("k_" + k.id); Lab(new Rect(cx, cy, cw - 120, rh), nm, FitSize(nm, 1, 19, cw - 122), Ink, TextAnchor.MiddleLeft); if (Button(new Rect(cx + cw - 118, cy + 2, 98, rh - 5), grab == k ? "..." : Keys.Name(k.now), 19, grab == k || k.now != k.def)) grab = k; Next(); }
        }
        int keyBack;
    }
}

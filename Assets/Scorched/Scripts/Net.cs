using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;

namespace Scorched
{
    /// <summary>One place in the battle room. type 0 empty, 1 to 3 computer easy to hard, 9 a person. nat, color and spot -1: any.</summary>
    public class Slot { public int type, nat = -1, team, color = -1, spot = -1, ping; public string pid = "", name = ""; public bool ready; }
    /// <summary>What is chosen before a battle.</summary>
    public class Setup
    {
        public string map = "basin"; public int money = 8000, sky; public bool sup = true; public readonly Slot[] slots = new Slot[16]; public Setup() { for (int i = 0; i < 16; i++) slots[i] = new Slot { team = i }; }
        public void Put(BinaryWriter w) { w.Write(map); w.Write(money); w.Write((byte)sky); w.Write(sup); foreach (var s in slots) { w.Write((byte)s.type); w.Write((sbyte)s.nat); w.Write((byte)s.team); w.Write((sbyte)s.color); w.Write((sbyte)s.spot); w.Write((ushort)Math.Max(0, Math.Min(9999, s.ping))); w.Write(s.pid); w.Write(s.name); w.Write(s.ready); } }
        public void Get(BinaryReader r) { map = MapDef.Of(r.ReadString()).id; money = r.ReadInt32(); sky = r.ReadByte(); sup = r.ReadBoolean(); foreach (var s in slots) { s.type = r.ReadByte(); s.nat = r.ReadSByte(); s.team = r.ReadByte(); s.color = r.ReadSByte(); s.spot = r.ReadSByte(); s.ping = r.ReadUInt16(); s.pid = r.ReadString(); s.name = r.ReadString(); s.ready = r.ReadBoolean(); } }
        public int Places => MapDef.Of(map).Players;
        public bool CanStart() { var t = new HashSet<int>(); int n = Places; for (int i = 0; i < n; i++) if (slots[i].type != 0) t.Add(slots[i].team); return t.Count >= 2; }
        /// <summary>The seats of the battle. Chance decides here what was left open, so everybody gets the same.</summary>
        public List<Seat> Seats(int seed) { var r = new Random(seed); var l = new List<Seat>(); int n = Places; for (int i = 0; i < n; i++) { var s = slots[i]; if (s.type == 0) continue; int na = s.nat < 0 ? r.Next(7) : s.nat; bool h = s.type == 9; l.Add(new Seat { nat = Data.Nats[na].id, team = s.team, human = h, diff = h ? 1 : s.type - 1, inc = h ? 1 : AI.Level[s.type - 1].inc, spot = s.spot >= 0 && s.spot < n && !l.Exists(q => q.spot == s.spot) ? s.spot : -1, color = s.color, name = h ? s.name : "", pid = h ? s.pid : "" }); } return l; }
        public static void MakeAI(Sim S, Seat[] seats, List<AI> ai) { ai.Clear(); for (int i = 0; i < seats.Length; i++) if (!seats[i].human) { var l = AI.Level[Math.Max(0, Math.Min(2, seats[i].diff))]; ai.Add(new AI(S, i, l.first, l.grow, l.every, l.wits)); } }
    }

    /// <summary>The line to the server. Everything slow happens on its own thread, and a broken line is mended by itself.</summary>
    public class Link : IDisposable
    {
        public static string Host = "boardgamesagk.duckdns.org"; public static int Port = 1884; readonly MiniMqtt m; readonly ConcurrentQueue<(string t, byte[] d, bool r)> box = new ConcurrentQueue<(string, byte[], bool)>(); readonly AutoResetEvent bell = new AutoResetEvent(false); volatile bool stop, up, cut; public long sent, got; public bool Up => up; public bool Ever { get; private set; } public int Times { get; private set; }
        public Link(params string[] listen) { m = new MiniMqtt { Host = Host, Port = Port, Raw = _ => true }; foreach (var t in listen) m.Subscribe(t); new Thread(Run) { IsBackground = true, Name = "battle" }.Start(); }
        void Run()
        {
            int pause = 500; while (!stop)
            {
                if (cut) { m.Close(); up = false; while (cut && !stop) Thread.Sleep(50); } if (!m.Connected) { up = false; if (!m.Connect(6000)) { for (int i = 0; i < pause && !stop; i += 50) Thread.Sleep(50); pause = Math.Min(4000, pause * 2); continue; } pause = 500; Times++; Ever = true; up = true; }
                while (box.TryDequeue(out var q)) { if (!m.Publish(q.t, q.d, q.r)) break; sent += q.d.Length + q.t.Length + 6; } m.Alive(); bell.WaitOne(stop ? 0 : 250);
            }
            while (m.Connected && box.TryDequeue(out var q)) m.Publish(q.t, q.d, q.r); m.Close(); up = false;
        }
        /// <summary>For tests: pulls the plug and puts it in again.</summary>
        public void Cut(bool on) { cut = on; bell.Set(); }
        public void Send(string t, byte[] d, bool retain = false) { if (stop) return; if (!up && box.Count > 40 && !retain) return; box.Enqueue((t, d, retain)); bell.Set(); }
        public bool Take(out string t, out byte[] d) { bool b = m.Take(out t, out d); if (b) got += d.Length + t.Length + 6; return b; }
        public void Dispose() { stop = true; bell.Set(); }
    }

    /// <summary>
    /// A room of up to eight people and the battle they play. Everybody computes the whole battle; only the orders travel. The host gathers them ten times a second
    /// and sends them out in numbered turns. Now and then everybody sends a check sum; whoever differs, was away or was lost gets a copy of the battle. If the host disappears the next one takes over.
    /// Topics: bg/scorched/v1/r/CODE/i (kept: is there such a room), /d (host to all), /u (players to host). No Unity types: Tools/NetTest plays with it too.
    /// </summary>
    public class Net : IDisposable
    {
        public const byte Proto = 1; public const int Max = 8, CodeLen = 4, Per = 3; const string Root = "bg/scorched/v1/r/", Abc = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        const byte Lobby = 1, Start = 2, Turn = 3, Copy = 4, Talk = 5, Bye = 6, NewHost = 7, Pong = 8, Full = 9, Join = 11, Want = 12, Ack = 13, Orders = 14, Again = 15, Chat = 16, Leave = 17;
        float up0; public enum St { Opening, Looking, Lobby, Battle, Closed } public St state; public bool host; public string code, why = "", pid, name, version; public readonly Setup set; Link link; byte epoch = 1; string hostPid = ""; static readonly Random rnd = new Random();
        public class Mate { public string pid; public int seat; public float quiet, waited; public int ack; public bool gone, me; public string name = ""; } public readonly List<Mate> mates = new List<Mate>();
        public struct Said { public string who, text; public int seat; public float at; } public readonly List<Said> said = new List<Said>(); public Action<Said> onSaid; public Action onStart; public Action<string, string> onNews;
        float now, wait, beat, quiet, infoT; int times; bool found, taken; public int Rtt; public int copies, desyncs;
        string T(string s) => Root + code + "/" + s; public Link Line => link; public bool Alone => mates.Count(q => !q.gone) < 2;

        public Net(bool host, string code, string pid, string name, string version, Setup set)
        {
            this.host = host; this.pid = pid; this.name = Name(name); this.version = version + "." + Snap.Format().ToString("x"); this.set = set; this.code = host ? NewCode() : Clean(code); state = host ? St.Opening : St.Looking;
            if (host) { hostPid = pid; foreach (var s in set.slots) if (s.type == 9) { s.type = 0; } var a = set.slots[0]; a.type = 9; a.pid = pid; a.name = this.name; a.ready = true; } Open();
        }
        static string NewCode() { string s = ""; for (int i = 0; i < CodeLen; i++) s += Abc[rnd.Next(Abc.Length)]; return s; }
        public static string Clean(string s) { string o = ""; foreach (char q in (s ?? "").ToUpperInvariant()) { char c = q == 'O' || q == '0' ? 'Q' : q == 'I' || q == '1' ? 'L' : q; if (Abc.IndexOf(c) >= 0 && o.Length < CodeLen) o += c; } return o; }
        public static string Name(string s) { string o = ""; foreach (char c in s ?? "") if ((char.IsLetterOrDigit(c) || c == ' ' || c == '-' || c == '_') && o.Length < 14) o += c; o = o.Trim(); return o == "" ? "Commander" : o; }
        static string Text(string s) { string o = ""; foreach (char c in s ?? "") if (!char.IsControl(c) && c != '<' && c != '>' && o.Length < 120) o += c; return o.Trim(); }
        void Open() { link?.Dispose(); link = new Link(T("i"), T("d"), T("u")); wait = 0; times = 0; }
        static byte[] Msg(byte kind, Action<BinaryWriter> f = null) { var m = new MemoryStream(); var w = new BinaryWriter(m); w.Write(kind); f?.Invoke(w); w.Flush(); return m.ToArray(); }
        void Down(byte kind, Action<BinaryWriter> f = null) => link.Send(T("d"), Msg(kind, w => { w.Write(epoch); w.Write(pid); f?.Invoke(w); }));
        void Up(byte kind, Action<BinaryWriter> f = null) => link.Send(T("u"), Msg(kind, w => { w.Write(pid); f?.Invoke(w); }));
        /// <summary>Leaves the room. In a battle a computer goes on for me, and if I am the host the next one takes over.</summary>
        public void Close(string reason = "") { if (state == St.Closed) return; bool others = mates.Exists(q => !q.me && !q.gone); if (host) { Down(Bye); if (state == St.Lobby || state == St.Battle && !others) link.Send(T("i"), new byte[0], true); } else Up(Leave); state = St.Closed; why = reason; link.Dispose(); }
        public void Dispose() => Close(); void Notice() { infoT = 0; link.Send(T("i"), Msg(Proto, w => { w.Write(version); w.Write(state == St.Battle); w.Write(DateTimeOffset.UtcNow.ToUnixTimeSeconds()); w.Write(pid); }), true); }

        // ---------- every frame ----------
        public void Update(float dt)
        {
            if (state == St.Closed) return; dt = Math.Min(dt, .5f); now += dt; wait += dt; beat += dt; infoT += dt; if (link.Up) quiet += dt; foreach (var q in mates) q.quiet += dt;
            while (state != St.Closed && link.Take(out var t, out var d))
            {
                if (d.Length == 0) { if (!host && t == T("i") && state == St.Lobby) Close("netclosed"); continue; }
                try { using (var r = new BinaryReader(new MemoryStream(d))) { byte k = r.ReadByte(); if (t == T("i")) Info(k, r); else if (t == T("d")) FromHost(k, r, d); else if (host && t == T("u")) FromMate(k, r); } } catch (Exception e) when (e is EndOfStreamException || e is IOException || e is FormatException || e is ArgumentException) { }
            }
            if (state == St.Closed) return; if (!link.Ever && wait > 14) { Close("netoff"); return; } if (link.Times != times) { if (times > 0) { quiet = 0; if (state == St.Battle && !host) AskAgain(false); } times = link.Times; if (host && state != St.Opening) Notice(); }
            if (state == St.Opening) { if (link.Up && wait > 1.2f) { if (taken) { taken = false; code = NewCode(); Open(); return; } state = St.Lobby; Notice(); beat = 9; } else if (!link.Up) wait = Math.Min(wait, link.Ever ? .2f : wait); return; }
            if (state == St.Looking) { if (!link.Up) up0 = wait; /* a slow line is not a missing room */ if (beat > .7f && link.Up) { beat = 0; if (found) Up(Join, w => { w.Write(Proto); w.Write(version); w.Write(name); }); else if (wait - up0 > 7) Close("netnone"); if (wait - up0 > 18) Close("netsilent"); } return; }
            if (host && infoT > 300) Notice();
            if (state == St.Lobby)
            {
                if (host) { foreach (var s in set.slots) if (s.type == 9 && s.pid != pid) { var m = mates.Find(q => q.pid == s.pid); if (m == null || m.quiet > 25) { News("netleft", s.name); Clear(s); mates.Remove(m); beat = 9; } } if (beat > 1) { beat = 0; Down(Lobby, set.Put); } }
                else { if (beat > 1) { beat = 0; SendWant(); } if (quiet > 25) Close("netlost"); }
            }
            else Fight(dt);
        }
        void Info(byte proto, BinaryReader r) { string v = r.ReadString(); r.ReadBoolean(); long at = r.ReadInt64(); string who = r.ReadString(); if (host) { if (state == St.Opening && who != pid && DateTimeOffset.UtcNow.ToUnixTimeSeconds() - at < 6 * 3600) taken = true; return; } if (state != St.Looking) return; if (proto != Proto || v != version) { Close("netver"); return; } found = true; beat = 9; }
        void News(string k, string who) => onNews?.Invoke(k, who);

        // ---------- the room ----------
        public Slot Mine => set.slots.FirstOrDefault(s => s.type == 9 && s.pid == pid); public static void Clear(Slot s) { s.type = 0; s.pid = ""; s.name = ""; s.ready = false; s.ping = 0; }
        /// <summary>Something was changed in the room: the host tells everybody, a guest asks the host.</summary>
        public void Changed() { beat = 9; }
        void SendWant() { var s = Mine; if (s != null) Up(Want, w => { w.Write((sbyte)s.nat); w.Write((byte)s.team); w.Write((sbyte)s.color); w.Write((sbyte)s.spot); w.Write(s.ready); w.Write((ushort)Math.Min(9999, Rtt)); w.Write(now); }); }
        public bool AllReady { get { int n = set.Places; for (int i = 0; i < n; i++) if (set.slots[i].type == 9 && set.slots[i].pid != pid && !set.slots[i].ready) return false; return true; } }
        public void Say(string text) { text = Text(text); if (text == "" || state != St.Lobby && state != St.Battle) return; if (host) Tell(pid, text); else Up(Chat, w => w.Write(text)); }
        void Tell(string who, string text) { Down(Talk, w => { w.Write(who); w.Write(text); }); Heard(who, text); }
        void Heard(string who, string text) { int seat = seats != null && state == St.Battle ? Array.FindIndex(seats, q => q.pid == who) : -1; var s = set.slots.FirstOrDefault(q => q.pid == who); var o = new Said { who = s?.name ?? "?", text = Text(text), seat = seat >= 0 ? seat : Array.IndexOf(set.slots, s), at = now }; said.Add(o); if (said.Count > 40) said.RemoveAt(0); onSaid?.Invoke(o); }
        Mate Of(string p) => mates.Find(q => q.pid == p);

        void FromMate(byte k, BinaryReader r)
        {
            string p = r.ReadString(); if (p == pid) return; var m = Of(p); if (m != null) m.quiet = 0;
            if (k == Join)
            {
                byte pr = r.ReadByte(); string v = r.ReadString(), n = Name(r.ReadString()); if (pr != Proto || v != version) return;
                if (state == St.Battle) { int i = Array.FindIndex(seats, q => q.pid == p); if (i < 0) { Down(Full, w => w.Write(p)); return; } Down(Start, PutStart); Return(m ?? AddMate(p, i, seats[i].name)); renew.Add(p); return; }
                if (set.slots.Any(s => s.type == 9 && s.pid == p)) { if (m == null) AddMate(p, 0, n); beat = 9; return; } int c = set.Places; Slot q = null; if (set.slots.Count(s => s.type == 9) < Max) { for (int i = 1; i < c && q == null; i++) if (set.slots[i].type == 0) q = set.slots[i]; for (int i = 1; i < c && q == null; i++) if (set.slots[i].type < 9 && set.slots[i].team == set.slots[0].team) q = set.slots[i]; for (int i = 1; i < c && q == null; i++) if (set.slots[i].type < 9) q = set.slots[i]; }
                if (q == null) { Down(Full, w => w.Write(p)); return; } q.type = 9; q.pid = p; q.name = n; q.ready = false; q.ping = 0; AddMate(p, 0, n); News("netjoin", n); beat = 9; return;
            }
            if (m == null) return;
            if (k == Leave) { if (state == St.Lobby) { var s = set.slots.FirstOrDefault(q => q.pid == p); if (s != null) { News("netleft", s.name); Clear(s); } mates.Remove(m); beat = 9; } else Lost(m); return; }
            if (k == Want) { var s = set.slots.FirstOrDefault(q => q.type == 9 && q.pid == p); if (s == null) return; int na = r.ReadSByte(), te = r.ReadByte(), co = r.ReadSByte(), sp = r.ReadSByte(); bool re = r.ReadBoolean(); int pi = r.ReadUInt16(); float at = r.ReadSingle(); Down(Pong, w => { w.Write(p); w.Write(at); }); bool ch = s.nat != na || s.team != te || s.color != co || s.spot != sp || s.ready != re; s.nat = Math.Max(-1, Math.Min(6, na)); s.team = Math.Min(15, te); if (co < 0 || !set.slots.Any(q => q != s && q.type != 0 && q.color == co)) s.color = Math.Min(15, co); if (sp < 0 || !set.slots.Any(q => q != s && q.type != 0 && q.spot == sp)) s.spot = sp; s.ready = re; s.ping = pi; if (ch) beat = 9; return; }
            if (k == Chat) { Tell(p, r.ReadString()); return; } if (state != St.Battle) return;
            if (k == Orders) { int n = r.ReadByte(); for (int i = 0; i < n; i++) { var o = Order.Get(r); if (o.k >= Od.Gone || m.gone) continue; o.pl = m.seat; if (pend.Count < 400) pend.Add(o); } return; }
            if (k == Ack) { m.ack = r.ReadInt32(); int ht = r.ReadInt32(); uint h = r.ReadUInt32(); float at = r.ReadSingle(); Down(Pong, w => { w.Write(p); w.Write(at); }); if (m.gone) { Return(m); renew.Add(p); } else if (hashes.TryGetValue(ht, out var mine) && mine != h && ht > lastRenew) { desyncs++; renew.Add(p); } return; }
            if (k == Again) { int next = r.ReadInt32(); bool copy = r.ReadBoolean(); if (m.gone) { Return(m); copy = true; } if (copy || next > turn || turn - next > 300 || !log.ContainsKey(next)) renew.Add(p); else for (int i = next; i < turn; i++) if (log.TryGetValue(i, out var d)) link.Send(T("d"), d); }
        }
        Mate AddMate(string p, int seat, string n) { var m = new Mate { pid = p, seat = seat, name = n }; mates.Add(m); return m; }
        void Return(Mate m) { if (!m.gone) return; m.gone = false; m.waited = 0; m.ack = turn; pend.Add(new Order { k = Od.Back, pl = m.seat }); }
        void Lost(Mate m) { if (m.gone) return; m.gone = true; pend.Add(new Order { k = Od.Gone, pl = m.seat }); }

        // ---------- what the host says ----------
        void FromHost(byte k, BinaryReader r, byte[] raw)
        {
            byte ep = r.ReadByte(); string who = r.ReadString(); if (who == pid) return;
            if (state == St.Looking) { if (k == Lobby) { Read(r); if (Mine == null) return; hostPid = who; epoch = ep; state = St.Lobby; quiet = 0; beat = 9; } else if (k == Start) { hostPid = who; epoch = ep; Begun(r, true); } else if (k == Full && r.ReadString() == pid) Close("netfull"); return; }
            if (k == NewHost && (ep > epoch || ep == epoch && string.CompareOrdinal(who, hostPid) < 0)) { epoch = ep; hostPid = who; bool was = host; host = false; quiet = 0; int sn = r.ReadInt32(); foreach (var m in mates) m.quiet = 0; if (state == St.Battle) { turns.Clear(); waitCopy = true; copyParts = null; stall = 0; if (was) AskAgain(true); } News("nethost", Of(who)?.name ?? ""); return; }
            if (ep != epoch || who != hostPid || host) return; quiet = 0;
            if (k == Bye) { if (state == St.Lobby) Close("netclosed"); else { quiet = Silence; var h = Of(who); if (h != null) h.gone = true; } return; }
            if (k == Lobby) { if (state == St.Battle) { hostBack = true; if (S == null || S.winner < 0) return; return; } Read(r); if (Mine == null) Close("netkick"); return; }
            if (k == Pong) { if (r.ReadString() == pid) Rtt = (int)((now - r.ReadSingle()) * 1000); return; } if (k == Talk) { string p = r.ReadString(); Heard(p, r.ReadString()); return; }
            if (k == Start) { if (state == St.Lobby) Begun(r, false); return; } if (state != St.Battle) return;
            if (k == Turn) { int n = r.ReadInt32(); if (n > newest) newest = n; if (n >= turn || waitCopy) turns[n] = raw; return; }
            if (k == Copy) { int n = r.ReadInt32(), i = r.ReadUInt16(), c = r.ReadUInt16(); int len = r.ReadInt32(); if (c == 0 || i >= c) return; if (copyParts == null || copyTurn != n || copyParts.Length != c) { if (copyParts != null && copyTurn > n) return; copyTurn = n; copyParts = new byte[c][]; } copyParts[i] = r.ReadBytes(len); }
        }
        /// <summary>The state of the room, but what I have just chosen myself stays until the host knows it.</summary>
        void Read(BinaryReader r) { var m = Mine; int na = 0, te = 0, co = 0, sp = 0; bool re = false; bool keep = m != null && beat > 5; if (keep) { na = m.nat; te = m.team; co = m.color; sp = m.spot; re = m.ready; } set.Get(r); m = Mine; if (keep && m != null) { m.nat = na; m.team = te; m.color = co; m.spot = sp; m.ready = re; } }

        // ---------- the battle ----------
        public Sim S; public readonly List<AI> ai = new List<AI>(); public Seat[] seats; public int seat; public int turn; int sub, newest, lastRenew = -1; readonly Dictionary<int, byte[]> log = new Dictionary<int, byte[]>(), turns = new Dictionary<int, byte[]>(); readonly Dictionary<int, uint> hashes = new Dictionary<int, uint>(); readonly List<Order> pend = new List<Order>(), mineO = new List<Order>(); readonly HashSet<string> renew = new HashSet<string>(); bool waitCopy; byte[][] copyParts; int copyTurn; float stall, ackT, sendT, startT; uint myHash; int myHashT; public string Waiting = ""; public bool hostBack; const float Silence = 9; byte[] startMsg;
        /// <summary>The host starts the battle for everybody.</summary>
        public bool Go(int seed)
        {
            if (!host || state != St.Lobby || !set.CanStart() || !AllReady) return false; var l = set.Seats(seed); var m = new MemoryStream(); var w = new BinaryWriter(m); w.Write(seed); w.Write(set.map); w.Write(set.money); w.Write((byte)set.sky); w.Write(set.sup); w.Write((byte)l.Count); foreach (var s in l) { w.Write(s.nat); w.Write((byte)s.team); w.Write((byte)s.diff); w.Write((sbyte)s.spot); w.Write(s.human); w.Write(s.inc); w.Write((sbyte)s.color); w.Write(s.name); w.Write(s.pid); } w.Flush(); startMsg = m.ToArray();
            Down(Start, PutStart); using (var r = new BinaryReader(new MemoryStream(startMsg))) Begun(r, false); Notice(); return true;
        }
        void PutStart(BinaryWriter w) => w.Write(startMsg);
        void Begun(BinaryReader r, bool late)
        {
            var rest = new MemoryStream(); r.BaseStream.CopyTo(rest); startMsg = rest.ToArray(); r = new BinaryReader(new MemoryStream(startMsg)); int seed = r.ReadInt32(); set.map = r.ReadString(); set.money = r.ReadInt32(); set.sky = r.ReadByte(); set.sup = r.ReadBoolean(); int n = r.ReadByte(); seats = new Seat[n]; for (int i = 0; i < n; i++) seats[i] = new Seat { nat = r.ReadString(), team = r.ReadByte(), diff = r.ReadByte(), spot = r.ReadSByte(), human = r.ReadBoolean(), inc = r.ReadSingle(), color = r.ReadSByte(), name = r.ReadString(), pid = r.ReadString() };
            S = new Sim(MapDef.Of(set.map), seats, (uint)seed, set.money) { sky = set.sky, noSup = !set.sup }; Setup.MakeAI(S, seats, ai); seat = Array.FindIndex(seats, q => q.pid == pid); if (seat < 0) { Close("netkick"); return; } mates.Clear(); for (int i = 0; i < n; i++) if (seats[i].human) mates.Add(new Mate { pid = seats[i].pid, seat = i, name = seats[i].name, me = seats[i].pid == pid });
            turn = 0; sub = 0; newest = -1; lastRenew = -1; log.Clear(); turns.Clear(); hashes.Clear(); pend.Clear(); mineO.Clear(); renew.Clear(); waitCopy = late; copyParts = null; stall = 0; startT = 1.2f; hostBack = false; quiet = 0; Waiting = ""; state = St.Battle; onStart?.Invoke(); if (late) AskAgain(true);
        }
        void AskAgain(bool copy) { stall = 0; Up(Again, w => { w.Write(turn); w.Write(copy || waitCopy); }); }
        /// <summary>An order of mine: on its way to the host, or straight into the next turn.</summary>
        public void Give(Order o) { if (state != St.Battle) return; o.pl = seat; if (host) pend.Add(o); else mineO.Add(o); }
        void Fight(float dt)
        {
            startT -= dt; ackT += dt; sendT += dt; Waiting = "";
            if (host)
            {
                foreach (var m in mates) { if (m.me || m.gone) continue; if (m.quiet > 45) { Lost(m); News("netleft", m.name); continue; } if (turn - m.ack > 50 && m.waited < 15) { m.waited += dt; Waiting = m.name; } else if (turn - m.ack < 10) m.waited = Math.Max(0, m.waited - dt * .2f); }
                return;
            }
            if (mineO.Count > 0 && sendT > .05f) { sendT = 0; var l = mineO.Take(40).ToList(); mineO.RemoveRange(0, l.Count); Up(Orders, w => { w.Write((byte)l.Count); foreach (var o in l) o.Put(w); }); }
            if (ackT > 1) { ackT = 0; Up(Ack, w => { w.Write(turn); w.Write(myHashT); w.Write(myHash); w.Write(now); }); } if (!link.Up) { Waiting = "*"; stall = 0; return; }
            if (waitCopy || !turns.ContainsKey(turn)) { stall += dt; if (stall > .8f) Waiting = "*"; if (stall > (waitCopy ? 9 : 1.5f) && quiet < 3) AskAgain(false); } else stall = 0;
            // the host is silent: whoever is next in line goes on with the battle
            if (quiet > 4) Waiting = "*"; int rank = 0; foreach (var m in mates) { if (m.me) break; if (!m.gone && m.pid != hostPid) rank++; } if (quiet >= Silence + rank * 4 && !waitCopy) TakeOver();
        }
        void TakeOver()
        {
            var h = Of(hostPid); epoch++; host = true; hostPid = pid; quiet = 0; foreach (var m in mates) { m.quiet = 0; m.ack = turn; m.waited = 0; } log.Clear(); hashes.Clear(); turns.Clear(); renew.Clear(); renew.Add("*"); pend.AddRange(mineO); mineO.Clear(); if (h != null) { h.gone = false; Lost(h); } foreach (var o in pend) if (o.k < Od.Gone) o.pl = seat; Down(NewHost, w => w.Write(turn)); Notice(); News("nethost", name);
        }
        /// <summary>How fast the battle should run: a guest that is behind hurries.</summary>
        public float Rate { get { if (host) return 1; int lag = newest - turn; return waitCopy ? 1 : lag > 25 ? 6 : lag > 8 ? 2 : Math.Max(.9f, 1 + (lag - 1.5f) * .06f); } }
        public int Behind => host ? 0 : Math.Max(0, newest - turn);
        /// <summary>Asked before every step of the battle: may it be made? At the start of a turn the orders are carried out here.</summary>
        public bool Gate()
        {
            if (state != St.Battle || S == null) return false; if (sub > 0) { sub--; return true; } if (startT > 0) return false;
            if (host)
            {
                if (Waiting != "") return false; bool rn = renew.Count > 0 && turn - lastRenew > 15; string who = rn ? string.Join(",", renew) : ""; if (rn) renew.Clear(); var os = new List<Order>(pend); pend.Clear(); int n = turn; var d = Msg(Turn, w => { w.Write(epoch); w.Write(pid); w.Write(n); w.Write(rn); w.Write(who); w.Write((ushort)os.Count); foreach (var o in os) o.Put(w); }); log[n] = d; log.Remove(n - 400); link.Send(T("d"), d);
                if (n % 50 == 0) { hashes[n] = S.Hash(); hashes.Remove(n - 1500); } if (rn) { lastRenew = n; var raw = Again2(); SendCopy(n, raw); } foreach (var o in os) o.Do(S, ai); turn++; sub = Per - 1; return true;
            }
            if (waitCopy) { if (copyParts == null || copyParts.Any(q => q == null) || !turns.ContainsKey(copyTurn)) return false; try { var raw = Unpack(copyParts); S = Snap.Load(raw, out var a); ai.Clear(); ai.AddRange(a); } catch (Exception) { copyParts = null; AskAgain(true); return false; } copies++; turn = copyTurn; copyParts = null; waitCopy = false; stall = 0; foreach (int i in turns.Keys.Where(q => q < turn).ToList()) turns.Remove(i); Carry(turns[turn], true); return true; }
            if (!turns.TryGetValue(turn, out var t)) return false; return Carry(t, false);
        }
        bool Carry(byte[] d, bool copied)
        {
            using (var r = new BinaryReader(new MemoryStream(d)))
            {
                r.ReadByte(); r.ReadByte(); r.ReadString(); r.ReadInt32(); bool rn = r.ReadBoolean(); string who = r.ReadString(); if (turn % 50 == 0) { myHash = S.Hash(); myHashT = turn; }
                if (rn && !copied) { var l = who.Split(','); if (l.Contains("*") || l.Contains(pid)) { waitCopy = true; stall = 0; return false; } Again2(); }
                int n = r.ReadUInt16(); for (int i = 0; i < n; i++) { var o = Order.Get(r); if (o.k == Od.Gone || o.k == Od.Back) { var m = mates.Find(q => q.seat == o.pl); if (m != null) m.gone = o.k == Od.Gone; } o.Do(S, ai); }
            }
            turns.Remove(turn); turn++; sub = Per - 1; return true;
        }
        /// <summary>Everybody packs the battle up and unpacks it at the same moment, also those who need no copy: after that all are alike down to the order of their lists.</summary>
        byte[] Again2() { var raw = Snap.Save(S, ai); S = Snap.Load(raw, out var a); ai.Clear(); ai.AddRange(a); return raw; }
        void SendCopy(int n, byte[] raw) { var m = new MemoryStream(); using (var z = new DeflateStream(m, CompressionLevel.Fastest, true)) z.Write(raw, 0, raw.Length); var b = m.ToArray(); const int P = 24000; int c = (b.Length + P - 1) / P; for (int i = 0; i < c; i++) { int at = i * P, len = Math.Min(P, b.Length - at); int q = i; Down(Copy, w => { w.Write(n); w.Write((ushort)q); w.Write((ushort)c); w.Write(len); w.Write(b, at, len); }); } }
        static byte[] Unpack(byte[][] p) { var m = new MemoryStream(); foreach (var q in p) m.Write(q, 0, q.Length); m.Position = 0; var o = new MemoryStream(); using (var z = new DeflateStream(m, CompressionMode.Decompress)) z.CopyTo(o); return o.ToArray(); }
        /// <summary>After the battle everybody meets in the room again.</summary>
        public void Back()
        {
            if (state != St.Battle) return; S = null; ai.Clear(); state = St.Lobby; quiet = 0; var gone = mates.Where(q => q.gone).Select(q => q.pid).ToList(); mates.RemoveAll(q => q.gone || q.me); foreach (var m in mates) m.quiet = 0; foreach (var s in set.slots) if (s.type == 9) { if (gone.Contains(s.pid)) Clear(s); else s.ready = host && s.pid == pid; } seats = null; beat = 9; if (host) Notice();
        }
    }
}

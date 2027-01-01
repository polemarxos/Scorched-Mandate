using System.Collections.Generic;
using UnityEngine;

namespace Scorched
{
    /// <summary>Every shortcut of the game under a name. The player can change each of them; what he changed is kept on his computer.</summary>
    public static class Keys
    {
        /// <summary>g: where it counts. a always, u for selected units, b for the squares below (what a building makes, what the dozer builds), t while a building is placed.</summary>
        public class K { public string id; public char g; public KeyCode def, now; }
        public static readonly List<K> All = new List<K>(); static readonly Dictionary<string, K> of = new Dictionary<string, K>();
        static void A(char g, string id, KeyCode d) { var k = new K { id = id, g = g, def = d, now = (KeyCode)PlayerPrefs.GetInt("key_" + id, (int)d) }; All.Add(k); of[id] = k; }
        static Keys()
        {
            A('a', "left", KeyCode.LeftArrow); A('a', "right", KeyCode.RightArrow); A('a', "up", KeyCode.UpArrow); A('a', "down", KeyCode.DownArrow); A('a', "alarm", KeyCode.Space); A('a', "home", KeyCode.H); A('a', "army", KeyCode.C); A('a', "dozer", KeyCode.B); A('a', "ranks", KeyCode.N); A('a', "super", KeyCode.M);
            A('a', "turnl", KeyCode.PageUp); A('a', "turnr", KeyCode.PageDown); A('a', "follow", KeyCode.Insert); A('a', "view0", KeyCode.End); A('a', "cover", KeyCode.Tab); A('a', "pw1", KeyCode.Y); A('a', "pw2", KeyCode.U); A('a', "pw3", KeyCode.I); A('a', "pw4", KeyCode.O); A('a', "pw5", KeyCode.P); A('a', "save", KeyCode.F5); A('a', "load", KeyCode.F9);
            A('u', "amove", KeyCode.A); A('u', "stop", KeyCode.S); A('u', "guard", KeyCode.G); A('u', "radar", KeyCode.R); A('u', "rauto", KeyCode.T); A('u', "pace", KeyCode.F); A('u', "out", KeyCode.E); A('u', "unload", KeyCode.D); A('u', "sell", KeyCode.Delete); A('t', "turn", KeyCode.R);
            var g = new[] { KeyCode.Q, KeyCode.W, KeyCode.E, KeyCode.R, KeyCode.T, KeyCode.D, KeyCode.F, KeyCode.G, KeyCode.Z, KeyCode.X, KeyCode.V, KeyCode.J, KeyCode.K, KeyCode.L }; for (int i = 0; i < g.Length; i++) A('b', "b" + (i + 1), g[i]);
        }
        public static KeyCode Code(string id) => of[id].now; public static bool Down(string id) => of[id].now != KeyCode.None && Input.GetKeyDown(of[id].now); public static bool Held(string id) => of[id].now != KeyCode.None && Input.GetKey(of[id].now);
        public static string Name(string id) => Name(of[id].now);
        public static string Name(KeyCode c)
        {
            if (c == KeyCode.None) return "–"; if (c == KeyCode.LeftArrow) return "←"; if (c == KeyCode.RightArrow) return "→"; if (c == KeyCode.UpArrow) return "↑"; if (c == KeyCode.DownArrow) return "↓"; if (c == KeyCode.Delete) return "DEL"; if (c == KeyCode.Space) return "SPACE"; if (c == KeyCode.Backspace) return "BACK"; if (c == KeyCode.Insert) return "INS"; if (c == KeyCode.PageUp) return "PGUP"; if (c == KeyCode.PageDown) return "PGDN"; if (c == KeyCode.Comma) return ","; if (c == KeyCode.Period) return "."; if (c == KeyCode.Slash) return "/"; if (c == KeyCode.Backslash) return "\\"; if (c == KeyCode.Semicolon) return ";"; if (c == KeyCode.Quote) return "'"; if (c == KeyCode.LeftBracket) return "["; if (c == KeyCode.RightBracket) return "]"; if (c == KeyCode.Minus) return "-"; if (c == KeyCode.Equals) return "="; if (c == KeyCode.BackQuote) return "`"; string s = c.ToString(); return s.StartsWith("Keypad") ? "NUM " + s.Substring(6) : s.StartsWith("Alpha") ? s.Substring(5) : s.ToUpperInvariant();
        }
        /// <summary>Keys with a fixed meaning: menus, groups, and those that go together with others.</summary>
        public static bool Free(KeyCode c) => c != KeyCode.None && c != KeyCode.Escape && c != KeyCode.Return && c != KeyCode.KeypadEnter && !(c >= KeyCode.Alpha1 && c <= KeyCode.Alpha9) && !(c >= KeyCode.RightShift && c <= KeyCode.LeftWindows) && c != KeyCode.RightWindows && c != KeyCode.AltGr && c < KeyCode.Mouse0;
        /// <summary>Can both be meant at the same moment? The dozer has stop, everything of ours can be sold.</summary>
        public static bool Clash(K a, K b) => a.g == 'a' || b.g == 'a' || a.g == b.g || a.g != 't' && b.g != 't' && (a.id == "stop" || a.id == "sell" || b.id == "stop" || b.id == "sell");
        /// <summary>Gives an action another key. Whoever had it before gets the old one, or none if that would not work. Answers who that was.</summary>
        public static K Set(K k, KeyCode c)
        {
            K other = null; var old = k.now; foreach (var q in All) if (q != k && q.now == c && Clash(k, q)) { q.now = KeyCode.None; other = other ?? q; } k.now = c; if (other != null && old != KeyCode.None && old != c && !All.Exists(q => q != other && q.now == old && Clash(q, other))) other.now = old; Save(); return other;
        }
        public static void Reset() { foreach (var q in All) q.now = q.def; Save(); }
        static void Save() { foreach (var q in All) if (q.now == q.def) PlayerPrefs.DeleteKey("key_" + q.id); else PlayerPrefs.SetInt("key_" + q.id, (int)q.now); PlayerPrefs.Save(); }
    }
}

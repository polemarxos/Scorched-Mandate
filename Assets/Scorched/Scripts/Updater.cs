using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Scorched
{
    /// <summary>
    /// Keeps the Windows game up to date by itself: asks GitHub for the latest release, downloads it while the player is in the
    /// menu, closes the game, unzips over its folder and starts it again. "-noupdate" turns it off for one start.
    /// </summary>
    public class Updater : MonoBehaviour
    {
        public enum St { Off, Checking, Latest, Offline, Found, Loading, Ready, Failed }
        public static St State = St.Off; public static string Tag = "", Error = ""; public static float Progress, Left; public static long Size; static Updater I; static bool later;
        internal static string Api = "https://api.github.com/repos/polemarxos/Scorched-Mandate/releases/latest", AssetName = "ScorchedMandate-Windows.zip"; internal static bool Dry; // the self-test only downloads
        public static bool Auto { get => PlayerPrefs.GetInt("autoupdate", 1) == 1; set => PlayerPrefs.SetInt("autoupdate", value ? 1 : 0); }
        static string Zip => Path.Combine(Path.GetTempPath(), "ScorchedMandate_update.zip"); string url; bool go;

        public static void Begin(MonoBehaviour host)
        {
            if (Application.platform != RuntimePlatform.WindowsPlayer) return; foreach (var a in Environment.GetCommandLineArgs()) if (a == "-noupdate" || a == "-autotest") return; I = host.gameObject.AddComponent<Updater>(); I.StartCoroutine(I.Check());
        }
        internal static void Test(MonoBehaviour host) { I = host.gameObject.AddComponent<Updater>(); I.StartCoroutine(I.Check()); }
        /// <summary>The button of the menu: look again, or start the download.</summary>
        public static void Press() { if (!I) return; if (State == St.Found) I.go = true; else if (State == St.Ready) { later = false; Left = 0; } else if (State == St.Latest || State == St.Offline || State == St.Failed) { later = false; I.StopAllCoroutines(); I.StartCoroutine(I.Check()); } }
        public static void Later() { later = true; }
        public static bool Shown => !later && (State == St.Found || State == St.Loading || State == St.Ready || State == St.Failed);

        [Serializable] class Asset { public string name; public string browser_download_url; public long size; }
        [Serializable] class Release { public string tag_name; public Asset[] assets; }
        static int[] Ver(string v) { var p = v.TrimStart('v', 'V').Split('.'); var r = new int[3]; for (int i = 0; i < 3 && i < p.Length; i++) int.TryParse(p[i], out r[i]); return r; }
        internal static bool Newer(string remote, string local) { var a = Ver(remote); var b = Ver(local); for (int i = 0; i < 3; i++) if (a[i] != b[i]) return a[i] > b[i]; return false; }

        IEnumerator Check()
        {
            State = St.Checking; Release rel = null; url = null; go = false;
            using (var q = UnityWebRequest.Get(Api)) { q.SetRequestHeader("User-Agent", "ScorchedMandate-Updater"); q.SetRequestHeader("Accept", "application/vnd.github+json"); q.timeout = 15; yield return q.SendWebRequest(); if (q.responseCode == 404) { State = St.Latest; yield break; } if (q.result != UnityWebRequest.Result.Success) { UnityEngine.Debug.Log("[Updater] " + q.error); State = St.Offline; yield break; } try { rel = JsonUtility.FromJson<Release>(q.downloadHandler.text); } catch { } }
            if (rel == null || string.IsNullOrEmpty(rel.tag_name)) { State = St.Offline; yield break; } Tag = rel.tag_name; if (!Newer(Tag, Application.version)) { State = St.Latest; yield break; }
            if (rel.assets != null) foreach (var a in rel.assets) if (a.name == AssetName) { url = a.browser_download_url; Size = a.size; } if (url == null) { State = St.Latest; yield break; }
            State = St.Found; while (!go && !(Auto && !later && (!Game.I || Game.I.mode == Mode.Menu))) yield return null;
            State = St.Loading; Progress = 0; using (var d = new UnityWebRequest(url, UnityWebRequest.kHttpVerbGET)) { d.downloadHandler = new DownloadHandlerFile(Zip) { removeFileOnAbort = true }; d.SetRequestHeader("User-Agent", "ScorchedMandate-Updater"); var op = d.SendWebRequest(); while (!op.isDone) { Progress = Mathf.Max(0, d.downloadProgress); yield return null; } if (d.result != UnityWebRequest.Result.Success) { Fail(d.error); yield break; } }
            // half a file must never replace the game
            var f = new FileInfo(Zip); if (!f.Exists || (Size > 0 && f.Length != Size)) { Fail("size " + (f.Exists ? f.Length : 0) + " / " + Size); yield break; }
            State = St.Ready; Left = 8; while (Left > 0) { if (later || (Game.I && Game.I.mode != Mode.Menu)) Left = 8; else Left -= Time.unscaledDeltaTime; yield return null; }
            if (Dry) yield break; Install();
        }
        static void Fail(string e) { Error = e; State = St.Failed; UnityEngine.Debug.Log("[Updater] failed: " + e); }

        static void Install()
        {
            try
            {
                string dir = Path.GetDirectoryName(Application.dataPath), exe = Path.Combine(dir, "ScorchedMandate.exe"), bat = Path.Combine(Path.GetTempPath(), "ScorchedMandate_update.bat"); int pid = Process.GetCurrentProcess().Id;
                // a folder where the game may not write: say so now, not after closing
                string probe = Path.Combine(dir, "update.tmp"); File.WriteAllText(probe, "x"); File.Delete(probe);
                // 65001: names of folders in Greek
                File.WriteAllText(bat, $"@echo off\r\nchcp 65001 >nul\r\n:wait\r\ntasklist /FI \"PID eq {pid}\" | find \"{pid}\" >nul && (timeout /t 1 /nobreak >nul & goto wait)\r\ntar -xf \"{Zip}\" -C \"{dir}\"\r\nif errorlevel 1 powershell -NoProfile -Command \"Expand-Archive -Force -LiteralPath '{Zip.Replace("'", "''")}' -DestinationPath '{dir.Replace("'", "''")}'\"\r\ndel \"{Zip}\"\r\nstart \"\" \"{exe}\"\r\n", new UTF8Encoding(false));
                Process.Start(new ProcessStartInfo("cmd.exe", $"/c \"\"{bat}\"\"") { CreateNoWindow = true, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden }); Application.Quit();
            }
            catch (Exception e) { Fail(e.Message); }
        }
    }
}

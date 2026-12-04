// The shell's whole job: fetch the current game (DLLs, Lua, bundles) from the CDN and start it.
// Everything that changes with game updates lives in the hot-update assembly `Game` and in bundles, not here.
// Keep this file small and stable: a change here means a new APK/exe for every player.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Networking;

namespace Revival.Shell
{
    [Serializable]
    public class HotFile
    {
        public string name;   // path relative to the platform folder, e.g. "Game.dll.bytes", "bundles/ui_login"
        public string md5;
        public long size;
    }

    [Serializable]
    public class HotManifest
    {
        public string version;        // content version shown to players (e.g. 3.1.0-r1)
        public int minShell;          // lowest shell build that can run this content
        public string downloadUrl;    // where players get a new shell when minShell is above theirs
        public string entryAssembly;  // "Game"
        public string entryType;      // "Revival.Game.Entry"
        public string[] aotMetadata;  // IL2CPP: AOT assemblies to load metadata for (names in files)
        public HotFile[] files;
    }

    public class Boot : MonoBehaviour
    {
        // Bump when this binary changes in a way content depends on (a plugin, an AOT assembly, a native lib): content
        // built afterwards asks for at least this shell (NativeBuild writes it as the manifest's minShell).
        // 2: DOTween 1.3.045 instead of the ripped stubs. 3: SharpZipLib 1.4.2. 4: the original tags, layers, sorting
        // layers (TagManager) and quality level 0. 5: FMOD for Unity 2.00.09 (FMODUnity assembly, fmod native libraries,
        // the original FMODStudioSettings): music and sound effects.
        public const int ShellVersion = 5;
        public const string DefaultCdn = "http://127.0.0.1:10824/native/";

        public static string Cdn { get; private set; }
        public static string HotDir => Path.Combine(Application.persistentDataPath, "hot");
        public static HotManifest Manifest { get; private set; }
        public static string Status = "";

        static string PlatformFolder()
        {
            switch (Application.platform)
            {
                case RuntimePlatform.Android: return "Android";
                case RuntimePlatform.WindowsPlayer:
                case RuntimePlatform.WindowsEditor: return "StandaloneWindows64";
                case RuntimePlatform.OSXPlayer:
                case RuntimePlatform.OSXEditor: return "StandaloneOSX";
                default: return "StandaloneLinux64";
            }
        }

        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }

        static string ReadCdn()
        {
            string c = Arg("-cdn");
            if (string.IsNullOrEmpty(c))
            {
                var cfg = Resources.Load<TextAsset>("shell_cdn");   // Assets/Shell/Resources/shell_cdn.txt (build-time)
                c = cfg != null ? cfg.text.Trim() : DefaultCdn;
            }
            return c.EndsWith("/") ? c : c + "/";
        }

        IEnumerator Start()
        {
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            Cdn = ReadCdn();
            string baseUrl = Cdn + PlatformFolder() + "/";
            Directory.CreateDirectory(HotDir);
            Log($"shell {ShellVersion}, cdn {baseUrl}");

            // 1. manifest (fall back to the last one we ran with when offline)
            string localManifest = Path.Combine(HotDir, "manifest.json");
            string json = null;
            using (var req = UnityWebRequest.Get(baseUrl + "manifest.json?t=" + DateTime.UtcNow.Ticks))
            {
                req.timeout = 15;
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success) json = req.downloadHandler.text;
                else Log("manifest download failed: " + req.error);
            }
            if (json == null && File.Exists(localManifest)) json = File.ReadAllText(localManifest);
            if (json == null) { Fail("cannot reach the update server"); yield break; }
            Manifest = JsonUtility.FromJson<HotManifest>(json);
            if (Manifest.minShell > ShellVersion)
            {
                Fail($"this version of the app is too old (needs {Manifest.minShell}, have {ShellVersion}); get the new one: {Manifest.downloadUrl}");
                if (!string.IsNullOrEmpty(Manifest.downloadUrl)) Application.OpenURL(Manifest.downloadUrl);
                yield break;
            }

            // 2. changed files only. A file the last complete update wrote with the same md5 is trusted without hashing it
            //    again (hashing all of them on every start is slow on phones); anything else is checked or downloaded.
            var known = new Dictionary<string, string>();
            if (File.Exists(localManifest))
            {
                try { foreach (var f in JsonUtility.FromJson<HotManifest>(File.ReadAllText(localManifest)).files) known[f.name] = f.md5; }
                catch (Exception e) { Log("old manifest unreadable: " + e.Message); }
            }
            var todo = new List<HotFile>();
            foreach (var f in Manifest.files)
            {
                string path = Path.Combine(HotDir, f.name);
                if (File.Exists(path) && new FileInfo(path).Length == f.size &&
                    ((known.TryGetValue(f.name, out var m) && m == f.md5) || Md5(path) == f.md5)) continue;
                todo.Add(f);
            }
            if (todo.Count > 0)
            {
                long total = todo.Sum(f => f.size), done = 0;
                int next = 0, running = 0, finished = 0;
                string error = null;
                Log($"updating {todo.Count} files ({total / 1048576.0:F1} MB)");
                IEnumerator Get(HotFile f)
                {
                    for (int attempt = 0; attempt < 2; attempt++)
                    {
                        using (var req = UnityWebRequest.Get(baseUrl + f.name + "?v=" + f.md5))
                        {
                            req.timeout = 120;
                            yield return req.SendWebRequest();
                            if (req.result == UnityWebRequest.Result.Success && Md5(req.downloadHandler.data) == f.md5)
                            {
                                string path = Path.Combine(HotDir, f.name);
                                Directory.CreateDirectory(Path.GetDirectoryName(path));
                                File.WriteAllBytes(path, req.downloadHandler.data);
                                done += f.size;
                                finished++;
                                running--;
                                yield break;
                            }
                            if (attempt == 1)
                                error = $"download {f.name}: " + (req.result == UnityWebRequest.Result.Success ? "checksum mismatch" : req.error);
                        }
                    }
                    running--;
                }
                const int Parallel = 8;
                while ((next < todo.Count || running > 0) && error == null)
                {
                    while (running < Parallel && next < todo.Count)
                    {
                        running++;
                        StartCoroutine(Get(todo[next++]));
                    }
                    Status = $"downloading {finished}/{todo.Count} ({done / 1048576.0:F1} / {total / 1048576.0:F1} MB)";
                    yield return null;
                }
                if (error != null) { Fail(error); yield break; }
                Log($"updated {todo.Count} files");
            }
            File.WriteAllText(localManifest, json);

            // 3. code
            Assembly game;
#if ENABLE_IL2CPP && !UNITY_EDITOR
            foreach (var aot in Manifest.aotMetadata ?? new string[0])
            {
                var err = HybridCLR.RuntimeApi.LoadMetadataForAOTAssembly(File.ReadAllBytes(Path.Combine(HotDir, aot)),
                                                                         HybridCLR.HomologousImageMode.SuperSet);
                if (err != HybridCLR.LoadImageErrorCode.OK) Log($"AOT metadata {aot}: {err}");
            }
#endif
#if UNITY_EDITOR
            game = AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == Manifest.entryAssembly);
#else
            game = Assembly.Load(File.ReadAllBytes(Path.Combine(HotDir, Manifest.entryAssembly + ".dll.bytes")));
#endif
            var entry = game.GetType(Manifest.entryType, true);
            Log($"starting {Manifest.entryType} (content {Manifest.version})");
            Status = "";
            entry.GetMethod("Start", BindingFlags.Public | BindingFlags.Static)
                 .Invoke(null, new object[] { HotDir, Manifest.version, ShellVersion });
        }

        static string Md5(string path) { using (var s = File.OpenRead(path)) return Md5Of(MD5.Create().ComputeHash(s)); }
        static string Md5(byte[] data) => Md5Of(MD5.Create().ComputeHash(data));
        static string Md5Of(byte[] h) => string.Concat(h.Select(b => b.ToString("x2")));

        static void Log(string s) => Debug.Log("[Shell] " + s);
        void Fail(string s) { Status = s; Debug.LogError("[Shell] " + s); }

        void OnGUI()
        {
            if (string.IsNullOrEmpty(Status)) return;
            GUI.Label(new Rect(20, Screen.height - 40, Screen.width - 40, 30), Status);
        }
    }
}

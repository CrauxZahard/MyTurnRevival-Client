// Entry point of the hot-update assembly. The shell (Revival.Shell.Boot) calls Entry.Start after downloading this DLL.
// Starts the original game: loads our scene bundle and opens Scene_Main, whose MainScene (ported) does the original boot:
// managers, main manifest + base bundles, configs, Lua, server list, then Scene_Login.
// Test hooks: -autoLogin <s> presses the login button after <s> seconds (guest login, as a player would);
// -shot <png> [-shotDelay <s>] [-quitAfterShot] saves a screenshot.
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Revival.Game
{
    public static class Entry
    {
        public const string GameCodeVersion = "p1-10";   // changes with this DLL; logged at start

        public const string SceneBundle = "scenes.bundle";
        public const string FirstScene = "Scene_Main";

        public static string HotDir { get; private set; }
        public static string ContentVersion { get; private set; }
        public static int ShellVersion { get; private set; }

        public static void Start(string hotDir, string contentVersion, int shellVersion)
        {
            HotDir = hotDir;
            ContentVersion = contentVersion;
            ShellVersion = shellVersion;
            Debug.Log($"[Game] content {contentVersion}, code {GameCodeVersion}, shell {shellVersion}, server {RevivalConfig.Server}");
            var go = new GameObject("RevivalEntry");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<GameRunner>();
        }

        public static AssetBundle LoadBundle(string name) => AssetBundle.LoadFromFile(Path.Combine(HotDir, "bundles", name));
    }

    public class GameRunner : MonoBehaviour
    {
        IEnumerator Start()
        {
            // scenes use hot-update scripts, so they come from a bundle loaded after Game.dll (kept loaded for the session)
            var scenes = Entry.LoadBundle(Entry.SceneBundle);
            if (scenes == null) Debug.LogError("[Game] no " + Entry.SceneBundle);
            SceneManager.LoadScene(Entry.FirstScene);

            if (float.TryParse(Arg("-autoLogin"), out var loginAfter)) StartCoroutine(AutoLogin(loginAfter));

            string shot = Arg("-shot");
            if (shot != null)
            {
                float delay = float.TryParse(Arg("-shotDelay"), out var d) ? d : 10f;
                yield return new WaitForSecondsRealtime(delay);
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(shot, tex.EncodeToPNG());
                Debug.Log("[Game] screenshot " + shot);
                if (Array.IndexOf(Environment.GetCommandLineArgs(), "-quitAfterShot") >= 0)
                    Application.Quit();
            }
        }

        IEnumerator AutoLogin(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            var layer = FindFirstObjectByType<global::Game.UI.Logic.LoginLayer>();
            Debug.Log("[Game] autoLogin: " + (layer != null ? "pressing start" : "no login layer"));
            if (layer != null) layer.OnClickStart();
        }

        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length && !a[i + 1].StartsWith("-") ? a[i + 1] : null;
        }
    }
}

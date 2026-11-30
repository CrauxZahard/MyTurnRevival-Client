// Entry point of the hot-update assembly. The shell (Revival.Shell.Boot) calls Entry.Start after downloading this DLL.
// P0: start Lua from the lua bundle, show the login screen from the ui_login bundle, show both versions on it.
using System;
using System.Collections;
using System.IO;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

namespace Revival.Game
{
    public static class Entry
    {
        public const string GameCodeVersion = "p0-3";   // changes with this DLL; shown on screen to prove hot updates

        public static string HotDir { get; private set; }
        public static string ContentVersion { get; private set; }
        public static int ShellVersion { get; private set; }
        public static LuaState Lua { get; private set; }

        public static void Start(string hotDir, string contentVersion, int shellVersion)
        {
            HotDir = hotDir;
            ContentVersion = contentVersion;
            ShellVersion = shellVersion;
            var go = new GameObject("Game");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<GameRunner>();
        }

        public static AssetBundle LoadBundle(string name) => AssetBundle.LoadFromFile(Path.Combine(HotDir, "bundles", name));
    }

    public class GameRunner : MonoBehaviour
    {
        IEnumerator Start()
        {
            string luaInfo;
            try { luaInfo = StartLua(); }
            catch (Exception e) { luaInfo = "Lua failed: " + e.Message; Debug.LogException(e); }

            var cam = new GameObject("UICamera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;
            DontDestroyOnLoad(cam.gameObject);

            var root = new GameObject("UIRoot", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            DontDestroyOnLoad(root);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 1f;

            var ui = Entry.LoadBundle("ui_login");
            var prefab = ui.LoadAsset<GameObject>("UI_Login_LoginLayer_Prefab");
            var login = Instantiate(prefab, root.transform);
            var layer = login.GetComponentInChildren<global::Game.UI.Logic.LoginLayer>(true);
            string info = $"v{Entry.ContentVersion}  code {Entry.GameCodeVersion}  shell {Entry.ShellVersion}  |  {luaInfo}";
            if (layer != null && layer.TextVer != null) layer.TextVer.text = info;
            Debug.Log("[Game] login screen up: " + info + (layer == null ? " (no LoginLayer component!)" : ""));

            string shot = Arg("-shot");
            if (shot != null)
            {
                yield return new WaitForSeconds(1.5f);
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(shot, tex.EncodeToPNG());
                Debug.Log("[Game] screenshot " + shot);
                if (Arg("-quitAfterShot") != null || Array.IndexOf(Environment.GetCommandLineArgs(), "-quitAfterShot") >= 0)
                    Application.Quit();
            }
        }

        static string StartLua()
        {
            var bundle = Entry.LoadBundle("lua");
            var loader = new BundleLuaLoader(bundle);
            var L = new LuaState();
            L.Start();
            string v = L.DoString<string>("return (jit and jit.version or _VERSION) .. ', tolua ' .. tostring(tolua and tolua.version or '?')", "p0");
            Debug.Log($"[Game] Lua up: {v}, {loader.Count} files");
            return "Lua " + v;
        }

        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length && !a[i + 1].StartsWith("-") ? a[i + 1] : null;
        }
    }
}

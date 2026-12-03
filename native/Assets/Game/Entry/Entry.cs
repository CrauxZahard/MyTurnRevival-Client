// Entry point of the hot-update assembly. The shell (Revival.Shell.Boot) calls Entry.Start after downloading this DLL.
// Starts the original game: loads our scene bundle and opens Scene_Main, whose MainScene (ported) does the original boot:
// managers, main manifest + base bundles, configs, Lua, server list, then Scene_Login.
// Test hooks: -autoLogin <s> presses the login button after <s> seconds (guest login, as a player would);
// -autoClick <Method> then calls that button handler on the lobby's UI (e.g. OnClickEnterShop, OnClickSetting);
// -shot <png> [-shotDelay <s>] [-quitAfterShot] [-dumpUI] saves a screenshot (and logs the canvases and layers).
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Revival.Game
{
    public static class Entry
    {
        public const string GameCodeVersion = "p1-50";   // changes with this DLL; logged at start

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
            go.AddComponent<ScreenAspect>();   // desktop: keep 16:9 across resizes and fullscreen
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
                // -shotEvery <s> -shotCount <n>: n shots <shot>_1.png .. _n.png, <s> seconds apart (follow a whole battle)
                int count = int.TryParse(Arg("-shotCount"), out var c0) ? c0 : 1;
                float every = float.TryParse(Arg("-shotEvery"), out var e0) ? e0 : 0f;
                for (int i = 1; i <= count; i++)
                {
                    if (i > 1) yield return new WaitForSecondsRealtime(every);
                    yield return new WaitForEndOfFrame();
                    string file = count > 1 ? Path.Combine(Path.GetDirectoryName(shot) ?? "", Path.GetFileNameWithoutExtension(shot) + "_" + i + Path.GetExtension(shot)) : shot;
                    // -batchmode (no window, for tests): there is no screen to read, so render the cameras into a texture
                    // the size the game lays itself out for (batch mode defaults to 1721x720: pass -screen-width/-screen-height)
                    var tex = Application.isBatchMode ? RenderCameras(Screen.width, Screen.height) : ScreenCapture.CaptureScreenshotAsTexture();
                    File.WriteAllBytes(file, tex.EncodeToPNG());
                    Destroy(tex);
                    Debug.Log($"[Game] screenshot {file} (screen {Screen.width}x{Screen.height}, cameras: {string.Join(", ", Array.ConvertAll(Camera.allCameras, c => c.name + " aspect " + c.aspect.ToString("0.00")))})");
                }
                if (Array.IndexOf(Environment.GetCommandLineArgs(), "-dumpUI") >= 0) DumpUI();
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

            // -autoClick <Method>[,<Method>...]: once the lobby is up, call those button handlers one after another,
            // 3 s apart, each on the first active component that has it (as taps would). A parameter of the
            // component's own type gets the component (CommonCardItem.OnClick(CommonCardItem)); others get defaults.
            string clicks = Arg("-autoClick");
            if (clicks == null) yield break;
            global::Game.UI.Logic.UILobbyMainUILayer lobby = null;
            for (float t = 0; t < 60 && lobby == null; t += 0.5f)
            {
                yield return new WaitForSecondsRealtime(0.5f);
                lobby = FindFirstObjectByType<global::Game.UI.Logic.UILobbyMainUILayer>();
            }
            yield return new WaitForSecondsRealtime(2f);
            foreach (string click in clicks.Split(','))
            {
                // "~<s>": wait that many seconds before the next step (e.g. for a battle to end)
                if (click.StartsWith("~") && float.TryParse(click.Substring(1), out var wait)) { yield return new WaitForSecondsRealtime(wait); continue; }
                // "?<Type>": wait (up to 10 min) until an active component of that type exists (e.g. ?UxBattleResultLayer)
                if (click.StartsWith("?"))
                {
                    string type = click.Substring(1);
                    for (float t = 0; t < 600 && !HasActive(type); t += 1f) yield return new WaitForSecondsRealtime(1f);
                    Debug.Log($"[Game] autoClick waited for {type}: {(HasActive(type) ? "there" : "timed out")}");
                    continue;
                }
                if (!Click(click)) Debug.Log($"[Game] autoClick {click}: no active component has it");
                yield return new WaitForSecondsRealtime(3f);
            }
        }

        static bool HasActive(string type)
        {
            foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                if (mb.isActiveAndEnabled && mb.GetType().Name == type) return true;
            return false;
        }

        // <Method> or <Type>.<Method> (e.g. CommonCardItem.OnClick); among several, the one highest up, then leftmost
        // on screen (the first card of a list)
        static bool Click(string step)
        {
            const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            // <...>:<int> passes that number as the first int parameter (UITabGroup.SelectTabIndex:2)
            // <...>@<n>: the n-th match on screen (0-based), e.g. CommonCardItem.OnClick@3
            int at = step.IndexOf('@');
            int nth = at > 0 && int.TryParse(step.Substring(at + 1), out var nv2) ? nv2 : 0;
            if (at > 0) step = step.Substring(0, at);
            int colon = step.IndexOf(':');
            int? number = colon > 0 && int.TryParse(step.Substring(colon + 1), out var nv) ? nv : (int?)null;
            if (colon > 0) step = step.Substring(0, colon);
            int dot = step.LastIndexOf('.');
            string type = dot > 0 ? step.Substring(0, dot) : null, method = dot > 0 ? step.Substring(dot + 1) : step;
            var all = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
            Array.Sort(all, (a, b) =>
            {
                Vector3 pa = a.transform.position, pb = b.transform.position;
                return pa.y != pb.y ? pb.y.CompareTo(pa.y) : pa.x.CompareTo(pb.x);
            });
            foreach (var mb in all)
            {
                if (!mb.isActiveAndEnabled || (type != null && mb.GetType().Name != type)) continue;
                var m = Array.Find(mb.GetType().GetMethods(F), x => x.Name == method);
                if (m == null) continue;
                if (nth-- > 0) continue;
                var ps = m.GetParameters();
                var args = new object[ps.Length];
                for (int i = 0; i < ps.Length; i++)
                {
                    if (number != null && ps[i].ParameterType == typeof(int)) { args[i] = number.Value; number = null; continue; }
                    args[i] = ps[i].ParameterType.IsInstanceOfType(mb) ? mb
                        : ps[i].ParameterType.IsValueType ? Activator.CreateInstance(ps[i].ParameterType) : null;
                }
                Debug.Log($"[Game] autoClick {method} on {mb.GetType().Name} ({mb.name})");
                m.Invoke(mb, args);
                return true;
            }
            return false;
        }

        // -dumpUI: log every canvas and its direct children (active, scale, alpha), to see what a shot should contain
        static void DumpUI()
        {
            var sb = new System.Text.StringBuilder("[Game] UI dump\n");
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!c.isRootCanvas) continue;
                sb.Append($"canvas {c.name} active={c.gameObject.activeInHierarchy} mode={c.renderMode} cam={(c.worldCamera ? c.worldCamera.name : "-")} order={c.sortingOrder}\n");
                foreach (Transform t in c.transform)
                    DumpNode(sb, t, 1, t.name.StartsWith("UI_Lobby_Main") ? 2 : 14);
            }
            Debug.Log(sb.ToString());
        }

        static void DumpNode(System.Text.StringBuilder sb, Transform t, int depth, int maxDepth)
        {
            var g = t.GetComponent<CanvasGroup>();
            var cv = t.GetComponent<Canvas>();
            var gr = t.GetComponent<UnityEngine.UI.Graphic>();
            sb.Append(new string(' ', depth * 2)).Append($"{t.name} active={t.gameObject.activeSelf} layer={t.gameObject.layer} scale={t.localScale} pos={t.localPosition}")
              .Append(g ? $" groupAlpha={g.alpha}" : "").Append(cv ? $" canvas(override={cv.overrideSorting} order={cv.sortingOrder} layer={cv.sortingLayerName})" : "")
              .Append(gr ? $" {gr.GetType().Name}(color={gr.color} enabled={gr.enabled} mat={(gr.material ? gr.material.name + "/" + gr.material.shader.name : "-")}" +
                    (gr is UnityEngine.UI.Image im ? $" sprite={(im.sprite ? im.sprite.name + "[" + (im.sprite.texture ? im.sprite.texture.name + " " + im.sprite.texture.format + " " + im.sprite.textureRect : "no texture") + "]" : "-")}" : "") + ")" : "").AppendLine();
            if (depth >= maxDepth) return;
            foreach (Transform c in t) DumpNode(sb, c, depth + 1, maxDepth);
        }

        static Texture2D RenderCameras(int w, int h)
        {
            var rt = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.ARGB32);
            var cams = Camera.allCameras;
            Array.Sort(cams, (a, b) => a.depth.CompareTo(b.depth));
            foreach (var cam in cams)
            {
                var prev = cam.targetTexture;
                cam.targetTexture = rt;
                cam.Render();
                cam.targetTexture = prev;
            }
            var old = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = old;
            RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length && !a[i + 1].StartsWith("-") ? a[i + 1] : null;
        }
    }
}

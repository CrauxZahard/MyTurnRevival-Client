// Batch-mode check for ripped prefabs: instantiate one under a 1280x720 canvas, count missing scripts, render it to a PNG.
// Usage: Unity -batchmode -projectPath <p> -executeMethod RipPreview.Run -prefab <Assets/...prefab> -out <png> [-w 1280 -h 720]
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class RipPreview
{
    static string Arg(string name, string def)
    {
        var a = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(a, name);
        return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
    }

    public static void Run()
    {
        int code = 0;
        try
        {
            string path = Arg("-prefab", null), outPng = Arg("-out", "preview.png");
            int w = int.Parse(Arg("-w", "1280")), h = int.Parse(Arg("-h", "720"));
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) throw new Exception("prefab not found: " + path);

            var camGo = new GameObject("PreviewCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;

            var root = prefab.GetComponentInChildren<Canvas>(true) != null ? null : new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler));
            GameObject inst;
            if (root != null)
            {
                var canvas = root.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                var scaler = root.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1280, 720);
                inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform);
            }
            else
            {
                inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                foreach (var c in inst.GetComponentsInChildren<Canvas>(true).Where(c => c.isRootCanvas))
                {
                    c.renderMode = RenderMode.ScreenSpaceCamera;
                    c.worldCamera = cam;
                }
            }

            int missing = 0, objects = 0;
            foreach (var t in inst.GetComponentsInChildren<Transform>(true))
            {
                objects++;
                missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
            }
            var counts = inst.GetComponentsInChildren<Component>(true).Where(c => c != null)
                .GroupBy(c => c.GetType().FullName).OrderByDescending(g => g.Count()).Take(25)
                .Select(g => g.Key + "=" + g.Count());
            Debug.Log($"[RipPreview] {path}: {objects} objects, {missing} missing scripts; components: {string.Join(", ", counts)}");

            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(outPng, tex.EncodeToPNG());
            RenderTexture.active = null;
            Debug.Log("[RipPreview] wrote " + outPng);
        }
        catch (Exception e)
        {
            Debug.LogError("[RipPreview] " + e);
            code = 1;
        }
        EditorApplication.Exit(code);
    }
}

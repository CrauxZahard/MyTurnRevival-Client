// Builds the battleground prefabs of our own from content/native/battlegrounds/<stage>: board.json (meshes, made by the
// stage's export.py), plate.png (the painting) and Board.shader. The result is committed under <stage>/Assets and copied
// into the project by the import (tools/native_import.py). Run it after the painting or the meshes change:
//
//   Unity.exe -batchmode -quit -projectPath native -executeMethod StageBoards.Build -logFile <log>
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class StageBoards
{
    // stage folder under content/native/battlegrounds, prefab name
    static readonly string[][] Stages =
    {
        new[] { "christmas_stage", "Battleground_ChristmasStage" },
    };

    [Serializable]
    class Board
    {
        public Part[] parts;
    }

    [Serializable]
    class Part
    {
        public string name;
        public float[] vertices;   // x, y, z, x, y, z, ...
        public float[] uvs;        // u, v, u, v, ...
        public int[] triangles;
    }

    static string Project => Path.GetFullPath(Application.dataPath + "/..").Replace('\\', '/');

    [MenuItem("Revival/Build Stage Boards")]
    public static void Build()
    {
        foreach (string[] stage in Stages) BuildStage(Project + "/../content/native/battlegrounds/" + stage[0], stage[1]);
    }

    static void BuildStage(string source, string name)
    {
        string folder = "Assets/hotres/battleground/" + name.ToLowerInvariant();
        string full = Project + "/" + folder;
        string store = source + "/" + folder;
        Directory.CreateDirectory(full);
        // the committed copy first: its .meta files keep the GUIDs the same from one build to the next
        if (Directory.Exists(store))
            foreach (string f in Directory.GetFiles(store)) File.Copy(f, full + "/" + Path.GetFileName(f), true);
        File.Copy(source + "/Board.shader", full + "/Board.shader", true);
        Vector2Int size = SavePlate(source + "/plate.png", full + "/plate.png");
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        var importer = (TextureImporter)AssetImporter.GetAtPath(folder + "/plate.png");
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.maxTextureSize = 4096;
        // NativeBuild's compression pass keeps each platform's own size limit (2048 unless set here); these are the settings
        // it wants, so it leaves them alone
        foreach (string platform in new[] { "Standalone", "Android" })
        {
            TextureImporterPlatformSettings s = importer.GetPlatformTextureSettings(platform);
            s.overridden = true;
            s.maxTextureSize = 4096;
            s.crunchedCompression = true;
            s.compressionQuality = 50;
            if (platform == "Standalone") s.format = TextureImporterFormat.DXT1;   // the painting is opaque
            importer.SetPlatformTextureSettings(s);
        }
        importer.SaveAndReimport();

        Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(folder + "/Board.shader");
        Texture2D plate = AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/plate.png");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(folder + "/Board.mat");
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, folder + "/Board.mat");
        }
        material.shader = shader;
        material.mainTexture = plate;
        EditorUtility.SetDirty(material);

        var root = new GameObject(name);
        try
        {
            foreach (Part part in Read(source + "/board.json").parts)
            {
                var go = new GameObject(part.name);
                go.transform.SetParent(root.transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = SaveMesh(part, folder + "/" + go.name + ".asset");
                go.AddComponent<MeshRenderer>().sharedMaterial = material;
            }
            // where PvpScene.InitBattleBg hangs a curtain (same place as the original boards)
            var location = new GameObject("Location");
            location.transform.SetParent(root.transform, false);
            location.transform.localPosition = new Vector3(0f, 1f, 1.5f);
            PrefabUtility.SaveAsPrefabAsset(root, folder + "/" + name + ".prefab");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
        AssetDatabase.SaveAssets();

        Check(folder + "/" + name + ".prefab", plate, size);

        Directory.CreateDirectory(store);
        foreach (string f in Directory.GetFiles(full)) File.Copy(f, store + "/" + Path.GetFileName(f), true);
        Debug.Log($"stage board {name}: {Directory.GetFiles(store).Length} files -> {store}");
    }

    // The painting with its sides rounded up to multiples of 4 (DXT and ETC need that; the meshes' UVs are fractions of
    // the picture, so the few resampled pixels change nothing on screen).
    static Vector2Int SavePlate(string from, string to)
    {
        var source = new Texture2D(2, 2);
        source.LoadImage(File.ReadAllBytes(from));
        source.wrapMode = TextureWrapMode.Clamp;
        var size = new Vector2Int((source.width + 3) / 4 * 4, (source.height + 3) / 4 * 4);
        var pixels = new Color[size.x * size.y];
        for (int y = 0; y < size.y; y++)
            for (int x = 0; x < size.x; x++)
                pixels[y * size.x + x] = source.GetPixelBilinear((x + 0.5f) / size.x, (y + 0.5f) / size.y);
        var plate = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
        plate.SetPixels(pixels);
        File.WriteAllBytes(to, plate.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(source);
        UnityEngine.Object.DestroyImmediate(plate);
        return size;
    }

    // JsonUtility has no nested arrays: the lists of points are flattened first
    static Board Read(string path)
    {
        string json = File.ReadAllText(path);
        json = Regex.Replace(json, @"\]\s*,\s*\[(?=\s*-?\d)", ",");
        json = Regex.Replace(json, @"\[\s*\[", "[");
        json = Regex.Replace(json, @"\]\s*\]", "]");
        return JsonUtility.FromJson<Board>(json);
    }

    static Mesh SaveMesh(Part part, string path)
    {
        var vertices = new List<Vector3>();
        for (int i = 0; i < part.vertices.Length; i += 3)
            vertices.Add(new Vector3(part.vertices[i], part.vertices[i + 1], part.vertices[i + 2]));
        var uvs = new List<Vector2>();
        for (int i = 0; i < part.uvs.Length; i += 2) uvs.Add(new Vector2(part.uvs[i], part.uvs[i + 1]));

        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool isNew = mesh == null;
        if (isNew) mesh = new Mesh();
        mesh.Clear();
        mesh.name = Path.GetFileNameWithoutExtension(path);
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(part.triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        if (isNew) AssetDatabase.CreateAsset(mesh, path);
        else EditorUtility.SetDirty(mesh);
        return mesh;
    }

    static void Check(string prefabPath, Texture2D plate, Vector2Int size)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) Fail(prefabPath + ": no prefab");
        if (prefab.transform.Find("Location") == null) Fail(prefabPath + ": no Location child");
        MeshRenderer[] renderers = prefab.GetComponentsInChildren<MeshRenderer>();
        if (renderers.Length != 2) Fail(prefabPath + ": " + renderers.Length + " renderers, want 2");
        foreach (MeshRenderer r in renderers)
            if (r.sharedMaterial == null || !r.sharedMaterial.HasProperty("_Color") || r.sharedMaterial.mainTexture == null)
                Fail(prefabPath + ": " + r.name + " material without _Color or picture");
        if (plate.width != size.x || plate.height != size.y) Fail($"plate is {plate.width}x{plate.height}, want {size.x}x{size.y}");
    }

    static void Fail(string message) => throw new Exception(message);
}

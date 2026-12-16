// Builds the battleground prefabs of our own from content/native/battlegrounds/<stage>: board.json (meshes, made by the
// stage's export.py), plate.png (the painting) and Board.shader. The result is committed under <stage>/Assets and copied
// into the project by the import (ImportHeroes). Run it after the painting or the meshes change:
//
//   Unity.exe -batchmode -quit -projectPath native -executeMethod Revival.Pipeline.StageBoards.Build -logFile <log>
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Revival.Pipeline
{
    public static class StageBoards
    {
        // stage folder under content/native/battlegrounds, prefab name
        static readonly string[][] Stages =
        {
            new[] { "christmas_stage", "Battleground_ChristmasStage" },
        };

        [MenuItem("Revival/Pipeline/Build Stage Boards")]
        public static void Build()
        {
            foreach (string[] stage in Stages) BuildStage(Pipe.Content + "/native/battlegrounds/" + stage[0], stage[1]);
        }

        static void BuildStage(string source, string name)
        {
            string folder = "Assets/hotres/battleground/" + name.ToLowerInvariant();
            string full = Pipe.Native + "/" + folder;
            string store = source + "/" + folder;
            Directory.CreateDirectory(full);
            // the committed copy first: its .meta files keep the GUIDs the same from one build to the next
            if (Directory.Exists(store))
                foreach (string f in Directory.GetFiles(store)) File.Copy(f, full + "/" + Path.GetFileName(f), true);
            File.Copy(source + "/Board.shader", full + "/Board.shader", true);
            File.Copy(source + "/plate.png", full + "/plate.png", true);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            var importer = (TextureImporter)AssetImporter.GetAtPath(folder + "/plate.png");
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 4096;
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
                var board = (JObj)Json.Parse(File.ReadAllText(source + "/board.json"));
                foreach (object o in board.Arr("parts"))
                {
                    var part = (JObj)o;
                    var go = new GameObject(part.Str("name"));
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

            Check(folder + "/" + name + ".prefab", plate);

            Directory.CreateDirectory(store);
            foreach (string f in Directory.GetFiles(full)) File.Copy(f, store + "/" + Path.GetFileName(f), true);
            Pipe.Log($"stage board {name}: {Directory.GetFiles(store).Length} files -> {store}");
        }

        static Mesh SaveMesh(JObj part, string path)
        {
            var vertices = new List<Vector3>();
            foreach (List<object> v in part.Arr("vertices")) vertices.Add(new Vector3(F(v[0]), F(v[1]), F(v[2])));
            var uvs = new List<Vector2>();
            foreach (List<object> v in part.Arr("uvs")) uvs.Add(new Vector2(F(v[0]), F(v[1])));
            var triangles = new List<int>();
            foreach (object i in part.Arr("triangles")) triangles.Add((int)Convert.ToInt64(i));

            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool isNew = mesh == null;
            if (isNew) mesh = new Mesh();
            mesh.Clear();
            mesh.name = Path.GetFileNameWithoutExtension(path);
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if (isNew) AssetDatabase.CreateAsset(mesh, path);
            else EditorUtility.SetDirty(mesh);
            return mesh;
        }

        static float F(object number) => Convert.ToSingle(number);

        static void Check(string prefabPath, Texture2D plate)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) Pipe.Fail(prefabPath + ": no prefab");
            if (prefab.transform.Find("Location") == null) Pipe.Fail(prefabPath + ": no Location child");
            MeshRenderer[] renderers = prefab.GetComponentsInChildren<MeshRenderer>();
            if (renderers.Length != 2) Pipe.Fail(prefabPath + ": " + renderers.Length + " renderers, want 2");
            foreach (MeshRenderer r in renderers)
                if (r.sharedMaterial == null || !r.sharedMaterial.HasProperty("_Color") || r.sharedMaterial.mainTexture == null)
                    Pipe.Fail(prefabPath + ": " + r.name + " material without _Color or picture");
            if (plate.width != 2232 || plate.height != 1281) Pipe.Fail($"plate is {plate.width}x{plate.height}, want 2232x1281");
        }
    }
}

// Batch-mode build steps for the native client (see native/README.md). Each step is a static method for -executeMethod.
//   NativeBuild.Setup         player settings, HybridCLR install + settings, boot scene        (once / after Unity upgrades)
//   NativeBuild.BuildContent  Game.dll + AOT metadata + bundles (native/BundleMap.json) + manifest.json -> Build/cdn/native/<Platform>/
//   NativeBuild.BuildShell    HybridCLR generate + player build -> Build/shell/<Platform>/
//   NativeBuild.GenLua        tolua wraps + LuaBinder for the original export list -> Assets/Game/LuaWrap/ (after import)
// Common args: -buildTarget Win64|Android (Unity's own switch), -contentVersion <v>, -out <dir>, -gameServer <usercenter url>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using HybridCLR.Commands;
using HybridCLR.Settings;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;

public static class NativeBuild
{
    const string BootScene = "Assets/Shell/Boot.unity";
    const string GameAsmdef = "Assets/Game/Game.asmdef";
    const string Company = "Eclip5e", Product = "My Turn Revival";

    // bundle name -> asset paths: written by tools/native_import.py (the original bundles at their original asset paths +
    // our scene bundle). The main manifest bundle must be called "Android" on every platform: AssetBundleModel loads
    // <hot>/bundles/Android (the original's name for it).
    const string BundleMapFile = "BundleMap.json";
    const string ManifestName = "Android";

    static string Arg(string name, string def = null)
    {
        var a = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(a, name);
        return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
    }

    static string PlatformFolder(BuildTarget t) =>
        t == BuildTarget.Android ? "Android" : t == BuildTarget.StandaloneWindows64 ? "StandaloneWindows64" : t.ToString();

    static string ProjectDir => Path.GetDirectoryName(Application.dataPath);

    [MenuItem("Revival/Setup")]
    public static void Setup()
    {
        PlayerSettings.companyName = Company;
        PlayerSettings.productName = Product;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.eclip5e.myturn.port");
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.eclip5e.myturn.port");
        foreach (var t in new[] { NamedBuildTarget.Standalone, NamedBuildTarget.Android })
        {
            PlayerSettings.SetScriptingBackend(t, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetApiCompatibilityLevel(t, ApiCompatibilityLevel.NET_Unity_4_8);
            PlayerSettings.SetManagedStrippingLevel(t, ManagedStrippingLevel.Minimal);
        }
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.stripEngineCode = false;          // hot code may use any engine API
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;
        PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;   // dev CDN is plain http; release uses https

        // HybridCLR: Game is the hot-update assembly
        var settings = HybridCLRSettings.instance;
        settings.enable = true;
        settings.hotUpdateAssemblyDefinitions = new[] { AssetDatabase.LoadAssetAtPath<AssemblyDefinitionAsset>(GameAsmdef) };
        HybridCLRSettings.Save();
        var installer = new HybridCLR.Installer.InstallerController();
        if (!installer.HasInstalledHybridCLR())
        {
            Debug.Log("[NativeBuild] installing HybridCLR (il2cpp_plus + hybridclr sources)");
            installer.InstallDefaultHybridCLR();
        }

        // (TextMesh Pro essentials: unpacked by tools/native_import.py; AssetDatabase.ImportPackage is async in batch mode)

        // boot scene: one GameObject with the shell's Boot component
        if (!File.Exists(BootScene))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Boot").AddComponent<Revival.Shell.Boot>();
            EditorSceneManager.SaveScene(scene, BootScene);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(BootScene, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("[NativeBuild] setup done");
    }

    [MenuItem("Revival/Generate Lua wraps")]
    public static void GenLua()
    {
        // tolua's generator (Assets/ToLua/Editor) with CustomSettings from tools/native_tolua_settings.py
        // tolua skips a step while the editor is compiling (each step refreshes the AssetDatabase) unless its auto-generate
        // flag is set, as for its own first-run generation
        typeof(ToLuaMenu).GetField("beAutoGen", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, true);
        ToLuaMenu.GenLuaDelegates();      // -> GameDelegateFactory.cs (registers into the shell's DelegateFactory.dict)
        ToLuaMenu.GenerateClassWraps();
        ToLuaMenu.GenLuaBinder();
        // GetComponent("Name") from Lua must also find the game's hot-update classes: route the string overloads through
        // Revival.Game.LuaCompat (Unity resolves names only in the player's own assemblies)
        foreach (var wrap in new[] { "UnityEngine_ComponentWrap.cs", "UnityEngine_GameObjectWrap.cs" })
        {
            string file = CustomSettings.saveDir + wrap;
            if (!File.Exists(file)) continue;
            string text = File.ReadAllText(file);
            string patched = Regex.Replace(text,
                @"(string arg0 = ToLua\.\w+\(L, 2\);\s*\r?\n\s*UnityEngine\.Component o = )obj\.GetComponent\(arg0\);",
                "$1Revival.Game.LuaCompat.GetComponent(obj, arg0);");
            if (patched != text) File.WriteAllText(file, patched);
        }
        AssetDatabase.Refresh();
        Debug.Log("[NativeBuild] Lua wraps generated -> " + CustomSettings.saveDir);
    }

    [MenuItem("Revival/Build Content (active target)")]
    // Material keywords = what each .mat file lists (the rip's m_ShaderKeywords, or m_ValidKeywords/m_InvalidKeywords once
    // Unity has re-saved it), checked against the shader the material uses now. A material imported while its shader was
    // still AssetRipper's dummy (or an older rewrite without those keywords) keeps them as "invalid" in memory, and replacing
    // the shader file does not reimport the material: e.g. the login dust (Effect/Additive, _USEMASK_ON _USEDISSOLVE_ON)
    // then rendered with neither mask nor dissolve.
    static void SyncMaterialKeywords()
    {
        int changed = 0;
        var legacyFiles = new List<string>();
        foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".mat")) continue;
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null || mat.shader == null) continue;
            string text = File.ReadAllText(Path.Combine(ProjectDir, path));
            var want = new HashSet<string>();
            var legacy = Regex.Match(text, @"\n  m_ShaderKeywords: ?([^\n]*)");
            if (legacy.Success) foreach (string k in legacy.Groups[1].Value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) want.Add(k);
            foreach (Match list in Regex.Matches(text, @"\n  m_(?:Valid|Invalid)Keywords:((?:\n  - [^\n]+)*)"))
                foreach (Match k in Regex.Matches(list.Groups[1].Value, @"\n  - ([^\n]+)")) want.Add(k.Groups[1].Value.Trim());
            bool dirty = false;
            foreach (var kw in mat.shader.keywordSpace.keywords)
            {
                bool on = want.Contains(kw.name);
                if (mat.IsKeywordEnabled(kw) != on) { mat.SetKeyword(kw, on); dirty = true; }
            }
            if (dirty) { EditorUtility.SetDirty(mat); changed++; }
            else if (!text.Contains("m_ValidKeywords")) legacyFiles.Add(path);
        }
        if (changed > 0) AssetDatabase.SaveAssets();
        // the bundle build takes shader variants from the materials' serialized keyword state: files still in the rip's
        // format (m_ShaderKeywords only) are rewritten in this Unity's format, or their keyword variants are left out
        if (legacyFiles.Count > 0) AssetDatabase.ForceReserializeAssets(legacyFiles);
        Debug.Log($"[NativeBuild] material keywords: {legacyFiles.Count} materials re-serialized");
        Debug.Log($"[NativeBuild] material keywords: {changed} materials updated from their files");
    }

    public static void BuildContent()
    {
        var target = EditorUserBuildSettings.activeBuildTarget;
        string version = Arg("-contentVersion", DateTime.UtcNow.ToString("yyyyMMdd.HHmm"));
        string outDir = Path.GetFullPath(Arg("-out", Path.Combine(ProjectDir, "Build", "cdn", "native")));
        string dir = Path.Combine(outDir, PlatformFolder(target));
        if (Directory.Exists(dir)) Directory.Delete(dir, true);
        Directory.CreateDirectory(Path.Combine(dir, "bundles"));

        // 1. hot-update code
        CompileDllCommand.CompileDll(target);
        string dllDir = HybridCLR.SettingsUtil.GetHotUpdateDllsOutputDirByTarget(target);
        File.Copy(Path.Combine(dllDir, "Game.dll"), Path.Combine(dir, "Game.dll.bytes"));

        // 2. AOT metadata for generics used by hot code (IL2CPP); comes from the last shell build of this target
        var aot = new List<string>();
        string stripDir = HybridCLR.SettingsUtil.GetAssembliesPostIl2CppStripDir(target);
        string refs = "Assets/" + HybridCLRSettings.instance.outputAOTGenericReferenceFile;
        if (File.Exists(refs) && Directory.Exists(stripDir))
        {
            Directory.CreateDirectory(Path.Combine(dir, "aot"));
            foreach (Match m in Regex.Matches(File.ReadAllText(refs), "\"([\\w.]+\\.dll)\""))
            {
                string src = Path.Combine(stripDir, m.Groups[1].Value);
                if (!File.Exists(src)) continue;
                string name = "aot/" + m.Groups[1].Value + ".bytes";
                File.Copy(src, Path.Combine(dir, name), true);
                aot.Add(name);
            }
        }
        else Debug.LogWarning("[NativeBuild] no AOT metadata yet (build the shell for this target first)");

        // 3. bundles
        SyncMaterialKeywords();
        var map = (Dictionary<string, object>)MiniJson(File.ReadAllText(Path.Combine(ProjectDir, BundleMapFile)));
        var builds = map.Select(kv => new AssetBundleBuild
        {
            assetBundleName = kv.Key,
            assetNames = ((List<object>)kv.Value).Cast<string>().ToArray(),
        }).ToArray();
        var tmp = Path.Combine(ProjectDir, "Build", "bundles", PlatformFolder(target) + "-out", ManifestName);
        Directory.CreateDirectory(tmp);
        var manifest = BuildPipeline.BuildAssetBundles(tmp, builds, BuildAssetBundleOptions.ChunkBasedCompression, target);
        if (manifest == null) throw new Exception("bundle build failed");
        foreach (var b in manifest.GetAllAssetBundles().Append(ManifestName))
        {
            string dst = Path.Combine(dir, "bundles", b);
            Directory.CreateDirectory(Path.GetDirectoryName(dst));
            File.Copy(Path.Combine(tmp, b), dst, true);
        }

        // 3a. asset -> bundle index (lowercased asset path, tab, bundle name) for AssetBundleManager: the game learns an
        //     asset's bundle only once that bundle is loaded, so an asset whose bundle no earlier step loaded was not found
        File.WriteAllLines(Path.Combine(dir, "assetmap.tsv"), builds.SelectMany(b => b.assetNames.Select(a =>
            a.ToLowerInvariant() + "\t" + b.assetBundleName)));

        // 3b. server address for the hot code (Revival.Game.RevivalConfig): -gameServer http://host:port
        string server = Arg("-gameServer");
        if (server != null) File.WriteAllText(Path.Combine(dir, "server.txt"), server);

        // 4. manifest.json
        var files = Directory.GetFiles(dir, "*", SearchOption.AllDirectories).Select(p => new
        {
            name = p.Substring(dir.Length + 1).Replace('\\', '/'),
            md5 = Md5(p),
            size = new FileInfo(p).Length,
        }).OrderBy(f => f.name).ToList();
        string json = "{\n  \"version\": \"" + version + "\",\n  \"minShell\": " + Revival.Shell.Boot.ShellVersion + ",\n  \"downloadUrl\": \"https://myturn.eclip5e.com/\",\n" +
                      "  \"entryAssembly\": \"Game\",\n  \"entryType\": \"Revival.Game.Entry\",\n" +
                      "  \"aotMetadata\": [" + string.Join(", ", aot.Select(a => "\"" + a + "\"")) + "],\n  \"files\": [\n" +
                      string.Join(",\n", files.Select(f => $"    {{\"name\": \"{f.name}\", \"md5\": \"{f.md5}\", \"size\": {f.size}}}")) +
                      "\n  ]\n}\n";
        File.WriteAllText(Path.Combine(dir, "manifest.json"), json);
        Debug.Log($"[NativeBuild] content {version} for {target}: {files.Count} files -> {dir}");
    }

    [MenuItem("Revival/Build Shell (active target)")]
    public static void BuildShell()
    {
        var target = EditorUserBuildSettings.activeBuildTarget;
        string outDir = Path.GetFullPath(Arg("-out", Path.Combine(ProjectDir, "Build", "shell", PlatformFolder(target))));
        // CDN baked into the shell (Android has no command line): -cdn <url>; without it Boot.DefaultCdn is used
        const string cdnFile = "Assets/Shell/Resources/shell_cdn.txt";
        string cdn = Arg("-cdn");
        if (cdn != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(cdnFile));
            File.WriteAllText(cdnFile, cdn);
            AssetDatabase.ImportAsset(cdnFile);
        }
        else if (File.Exists(cdnFile)) AssetDatabase.DeleteAsset(cdnFile);
        PrebuildCommand.GenerateAll();
#if UNITY_EDITOR_WIN
        // HybridCLR's AOT-strip step builds with "create Visual Studio solution" on; make sure the real build is an exe
        UnityEditor.WindowsStandalone.UserBuildSettings.createSolution = false;
#endif
        EditorUserBuildSettings.buildScriptsOnly = false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        string path = target == BuildTarget.Android ? Path.Combine(outDir, "MyTurnRevival.apk") : Path.Combine(outDir, "MyTurnRevival.exe");
        var opts = new BuildPlayerOptions
        {
            scenes = new[] { BootScene },
            locationPathName = path,
            target = target,
            options = Arg("-development") != null || Environment.GetCommandLineArgs().Contains("-development") ? BuildOptions.Development : BuildOptions.None,
        };
        var report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new Exception("shell build failed: " + report.summary.result);
        Debug.Log($"[NativeBuild] shell -> {path} ({report.summary.totalSize / 1048576} MB)");
    }

    // Minimal JSON reader for BundleMap.json (objects, arrays, strings).
    static object MiniJson(string s)
    {
        int i = 0;
        return Value(s, ref i);
    }

    static object Value(string s, ref int i)
    {
        while (char.IsWhiteSpace(s[i])) i++;
        if (s[i] == '{')
        {
            var d = new Dictionary<string, object>();
            i++;
            while (true)
            {
                while (char.IsWhiteSpace(s[i]) || s[i] == ',') i++;
                if (s[i] == '}') { i++; return d; }
                string k = (string)Value(s, ref i);
                while (char.IsWhiteSpace(s[i]) || s[i] == ':') i++;
                d[k] = Value(s, ref i);
            }
        }
        if (s[i] == '[')
        {
            var l = new List<object>();
            i++;
            while (true)
            {
                while (char.IsWhiteSpace(s[i]) || s[i] == ',') i++;
                if (s[i] == ']') { i++; return l; }
                l.Add(Value(s, ref i));
            }
        }
        if (s[i] == '"')
        {
            var sb = new System.Text.StringBuilder();
            i++;
            while (s[i] != '"')
            {
                if (s[i] == '\\') { i++; sb.Append(s[i] == 'n' ? '\n' : s[i] == 't' ? '\t' : s[i]); }
                else sb.Append(s[i]);
                i++;
            }
            i++;
            return sb.ToString();
        }
        throw new Exception("BundleMap.json: unexpected '" + s[i] + "' at " + i);
    }

    static string Md5(string path)
    {
        using (var s = File.OpenRead(path)) return string.Concat(MD5.Create().ComputeHash(s).Select(b => b.ToString("x2")));
    }
}

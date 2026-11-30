// Lua source comes from the hot-updated `lua` bundle (TextAssets named "<file>.lua", stored as .lua.bytes).
// The game's require paths ("UnityEngine.Mathf", "protobuf/encoder", "socket.core" ...) are resolved by file name, like the
// original client's flat lua bundle.
using System.Collections.Generic;
using System.IO;
using LuaInterface;
using UnityEngine;

namespace Revival.Game
{
    public class BundleLuaLoader : LuaFileUtils
    {
        readonly Dictionary<string, byte[]> files = new Dictionary<string, byte[]>();

        public BundleLuaLoader(AssetBundle bundle)
        {
            foreach (var t in bundle.LoadAllAssets<TextAsset>())
            {
                string name = t.name.EndsWith(".lua") ? t.name.Substring(0, t.name.Length - 4) : t.name;
                files[name] = t.bytes;
            }
            beZip = false;
        }

        public int Count => files.Count;

        static string Key(string fileName)
        {
            string n = fileName.Replace('\\', '/');
            if (n.EndsWith(".lua")) n = n.Substring(0, n.Length - 4);
            int slash = n.LastIndexOf('/');
            if (slash >= 0) n = n.Substring(slash + 1);
            return n;
        }

        public override byte[] ReadFile(string fileName)
        {
            if (files.TryGetValue(Key(fileName), out var b)) return b;
            // dotted module names: "UnityEngine.Mathf" -> "Mathf", "socket.core" -> "core"
            string n = fileName.EndsWith(".lua") ? fileName.Substring(0, fileName.Length - 4) : fileName;
            int dot = n.LastIndexOf('.');
            if (dot >= 0 && files.TryGetValue(n.Substring(dot + 1), out b)) return b;
            return null;
        }

        public override string FindFileError(string fileName) => $"\n\tno '{fileName}' in the lua bundle";
    }
}

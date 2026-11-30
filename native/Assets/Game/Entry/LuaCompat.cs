// Things the game's Lua does that behave differently in the HybridCLR build.
// GetComponent("TypeName"): Unity resolves the name only in the assemblies the player was built with, not in the hot-update
// Game.dll, so the game's own MonoBehaviours (LoopListView, ToggleButton, HyperlinkText, ...) come back as nil. The tolua
// wraps call this instead (NativeBuild.GenLua rewrites the string overloads of Component/GameObject.GetComponent).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Revival.Game
{
    public static class LuaCompat
    {
        static readonly Dictionary<string, Type> byName = new Dictionary<string, Type>();

        public static Component GetComponent(Component c, string type) => c == null ? null : GetComponent(c.gameObject, type);

        public static Component GetComponent(GameObject go, string type)
        {
            if (go == null) return null;
            var found = go.GetComponent(type);
            if (found != null) return found;
            var t = Find(type);
            return t != null ? go.GetComponent(t) : null;
        }

        static Type Find(string name)
        {
            if (byName.TryGetValue(name, out var t)) return t;
            foreach (var type in typeof(LuaCompat).Assembly.GetTypes())   // Game.dll: the game's own classes
            {
                if (typeof(Component).IsAssignableFrom(type) && (type.Name == name || type.FullName == name))
                {
                    t = type;
                    break;
                }
            }
            byName[name] = t;
            return t;
        }
    }
}

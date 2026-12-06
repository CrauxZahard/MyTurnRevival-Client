// REVIVAL: events for Lua mods, so a Lua module can change any screen without polling for it.
//
// C# calls Lua's RevivalHooks.Fire(event, name, gameObject) (content/lua/RevivalUI.lua) when:
//   LayerEnter   a screen/dialog opened: after its own OnEnter + OnRegisterEvent, in the same frame, before it is drawn
//   LayerPause   a screen was covered by another one
//   LayerResume  a screen is on top again
//   LayerExit    a screen closed (its GameObject is destroyed at the end of the frame)
//   LayerDestroy a screen's GameObject is being destroyed
//   SceneLoaded  a Unity scene finished loading (name = the scene's name, gameObject = null)
// name = the layer's prefab name (LayerType name, e.g. "UI_Lobby_Main_Prefab"). Lua side:
//   RevivalHooks.On('LayerEnter', 'UI_Lobby_Main_Prefab', function(name, go) ... end)   -- or name nil for every layer
// Called from LayerManager (enter/pause/resume/exit) and BaseLayer.OnDestroy; scenes via SceneManager.sceneLoaded (from the
// first event after Lua started on). Errors in Lua handlers are
// caught on the Lua side; a missing RevivalHooks (old content) costs one lookup per event.
using LuaInterface;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Revival.Game
{
    public static class LuaHooks
    {
        static LuaFunction _fire;
        static bool _scenes;

        public static void Layer(string evt, Component layer)
        {
            if (layer == null) return;
            string name = layer.gameObject.name;
            if (name.EndsWith("(Clone)")) name = name.Substring(0, name.Length - "(Clone)".Length);
            Fire("Layer" + evt, name, layer.gameObject);
        }

        public static void Fire(string evt, string name, GameObject go)
        {
            if (!global::Game.Manager.LuaManager.HasLua) return;   // before Lua starts (boot screens) and after it closed
            if (!_scenes)
            {
                _scenes = true;
                SceneManager.sceneLoaded += (scene, mode) => Fire("SceneLoaded", scene.name, null);
            }
            if (_fire == null)
            {
                _fire = global::Game.Manager.LuaManager.Instance.GetFunctionQuiet("RevivalHooks.Fire");
                if (_fire == null) return;
            }
            try
            {
                _fire.Call(evt, name, go);
            }
            catch (System.Exception e)
            {
                Debug.LogError("[LuaHooks] " + evt + " " + name + ": " + e.Message);
            }
        }

        /// <summary>Lua was restarted (LuaManager.Close): the cached function belongs to the old state.</summary>
        public static void Reset()
        {
            if (_fire != null)
            {
                try { _fire.Dispose(); } catch (System.Exception) { }
            }
            _fire = null;
        }
    }
}

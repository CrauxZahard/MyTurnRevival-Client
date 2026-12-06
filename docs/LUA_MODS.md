# Lua mods in the port

The port runs the original game's Lua (tolua) plus the revival modules in `content/lua/` (stored in unused script slots, see
`cdn/build.py` `LUA_SLOTS`, and loaded as managers from `content/lua/Module.lua`). Bigger features belong in C# (the game
code ships as content too); Lua is for quick additions that should not need a code release. This page lists what C# offers
Lua for that.

## Screen events: `RevivalHooks`

Defined in `content/lua/RevivalUI.lua`, fired from C# (`native/Assets/Game/Revival/LuaHooks.cs`). No timers or scanning
needed to notice a screen.

```lua
-- a screen opened: it is set up (its own OnEnter ran), not drawn yet, so changes never pop in
local h = RevivalHooks.On('LayerEnter', 'UI_Lobby_Main_Prefab', function(name, go)
	-- go: the screen's GameObject
end)
RevivalHooks.Off(h)
RevivalHooks.On('LayerExit', nil, function(name, go) end)   -- nil: every screen
```

| Event | When |
|---|---|
| `LayerEnter` | a screen/dialog opened (after its own setup, same frame, before drawing) |
| `LayerPause` / `LayerResume` | covered by another screen / on top again |
| `LayerExit` | closed (the GameObject goes at the end of the frame) |
| `LayerDestroy` | its GameObject is destroyed |
| `SceneLoaded` | a Unity scene finished loading (`name` = scene name, `go` = nil) |

Names are the prefab names (`UI_Common_Setting_Prefab`, `UI_Battle_ResultLayer_Prefab`, ...); the client log prints them
(`BaseLayer OnEnter:<name>`). Each handler runs in a pcall: a broken handler is logged (`[RevivalHooks]`) and the rest go on.

## Name badges: `Revival.Game.NameBadges`

The server appends a mark to a badge wearer's name (U+2063 + one key character, `server/src/names.ts`). The fonts draw the
mark as nothing; the name label (`PlayerName`) shows the badge's icon. Built in: developer U+200B, moderator U+200C, tester
U+200D, official U+2060. Free keys for new badges: U+2061, U+2062, U+2064, U+206A to U+206F (only these are in the fonts).

```lua
local NB = Revival.Game.NameBadges
local EVENT = '\226\129\161'   -- U+2061 as UTF-8
NB.Register(EVENT, 'halloween', 1, 0.55, 0.2, 1)              -- the gold icon, tinted
NB.Register(EVENT, 'halloween', mySprite, 1, 1, 1, 1)         -- own sprite (e.g. AssetBundleManager.Instance:LuaLoadSprite(path))
NB.Unregister(EVENT)
NB.Strip(name)      -- name without marks (for your own labels)
NB.BadgeOf(name)    -- 'developer', 'halloween', ... or nil
NB.Show(iconGameObject, name)   -- puts the name's badge on an Image object of yours (off when the name has none)
```

The server side of a new badge: give `names.ts` the key character for it (who wears it is the server's decision).

## Types Lua can use beyond the original export list

`native/ToLuaTypes.txt` is the 2.1 client's list; `tools/native_tolua_settings.py` `REVIVAL` adds:
`Revival.Game.NameBadges`, `TMPro.TMP_Text` / `TMPro.TextMeshProUGUI` (TextMesh Pro labels, e.g. lobby titles),
`UnityEngine.UI.GridLayoutGroup`, `LanguageTextTools` (the component that writes a language text into a label: disable or
destroy it before changing that label). Add a type there (and run `NativeBuild.GenLua`) when a mod needs another one.

## Messages

Revival messages use ids 9100-9199: `RevivalUI.Proto(protoText, name, { [id] = 'responseN' })`, `RevivalUI.On('responseN', fn)`,
`RevivalUI.Send(id, 'Protocol.requestN', table)`. Every message the client receives also reaches Lua (`Game.OnReceiveMsg`).

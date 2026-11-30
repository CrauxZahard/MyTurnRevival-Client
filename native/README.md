# native/: the Unity rebuild of the client

One Unity 6.3 project (6000.3.29f1) that builds the **shell** for Windows and Android (later macOS/Linux). The game itself
(C#, Lua, assets) is downloaded by the shell from the CDN and updated in-game, so a new APK/exe is rarely needed.
Plan and background: `docs/WINDOWS_PORT.md`; how the original assets were ripped: `docs/ASSET_RIP.md`.

## Layout
| Path | What | In git |
|---|---|---|
| `Assets/Shell/` | Shell (AOT, in the binary): `Boot.cs` = manifest -> download changed files -> AOT metadata -> load `Game.dll` -> `Revival.Game.Entry.Start`. `link.xml` keeps engine APIs for future hot code | yes |
| `Assets/ToLua/` | tolua# runtime (MIT, upstream `topameng/tolua`), native libs for Win64 + Android; `DelegateFactory` is filled by the game at runtime | yes |
| `Assets/Game/` | Hot-update assembly `Game` (HybridCLR). `Entry/` = our code (start, `RevivalConfig`) | yes |
| `Assets/Game/Ported/` | The original game's C#, ported from the arm64 code (`PORTING.md`), same paths and GUIDs as the stubs | yes |
| `Assets/Game/Generated/` | The not-yet-ported classes as stubs (from the rip) + `Protocol/` (protoc output) | no (generated) |
| `Assets/hotres/` | The original bundles' assets at their original paths (`Assets/HotRes/...`), global 2.1 Lua/cfg + `content/` | no (generated) |
| `Assets/Ripped/` | Everything those assets and the scenes reference that has no bundle path | no (generated) |
| `BundleMap.json` | Bundle name -> asset paths, read by `BuildContent` | no (generated) |
| `Assets/Plugins/Protobuf/` | Google.Protobuf 3.21.12 + System.Runtime.CompilerServices.Unsafe 4.5.3 (nuget.org; BSD-3 / MIT) | yes |
| `Assets/Plugins/Ripped/` | Third-party DLL stubs from the original build (DOTween, spine-unity, ...) | no (generated) |
| `Assets/Editor/` | `NativeBuild.cs` (build steps), `RipPreview.cs` (render a ripped prefab) | yes |
| `Build/` | Output: `shell/<Platform>/`, `cdn/native/<Platform>/` | no |

## Build
Prerequisites: Unity 6000.3.29f1 with Windows IL2CPP + Android modules, Visual Studio Build Tools with C++ (IL2CPP Windows),
the AssetRipper export (`tools/rip_assets.py`), the extracted 2.1 Lua and cfg (`tools/rebuild.py extracted` -> `extracted/2.1/`)
and protoc (`tools/bin/protoc/`: the official Google.Protobuf.Tools 3.21.12 package from nuget.org, unpacked).
```
python -I tools/native_import.py     # rip -> Assets/hotres, Assets/Ripped, Game/Generated (+ protoc), Plugins/Ripped
Unity -batchmode -quit -projectPath native -buildTarget Win64 -executeMethod NativeBuild.Setup
Unity -batchmode -quit -projectPath native -buildTarget Win64 -executeMethod NativeBuild.BuildShell -development
Unity -batchmode -quit -projectPath native -buildTarget Win64 -executeMethod NativeBuild.BuildContent -contentVersion 3.1.0-r1 [-gameServer http://127.0.0.1:10819]
python -m http.server 10824 --bind 127.0.0.1 --directory native/Build/cdn    # dev CDN (10822 is the test server's WebSocket port)
native/Build/shell/StandaloneWindows64/MyTurnRevival.exe -cdn http://127.0.0.1:10824/native/ [-gameServer http://host:port] [-autoLogin 8] [-shot x.png -shotDelay 30 -quitAfterShot]
```
Same with `-buildTarget Android` for the APK (add `-cdn http://10.0.2.2:10822/native/` for the emulator: Android has no
command line, so BuildShell bakes the CDN into `Assets/Shell/Resources/shell_cdn.txt`). Dev package id: `com.eclip5e.myturn.port`. Build the shell before the first content build of a platform: the content
build takes the AOT metadata HybridCLR produced for that shell.

## Updates
- **Content** (`BuildContent`): `Game.dll` (all game C#), Lua, bundles, AOT metadata, `manifest.json` (md5 per file). The shell
  downloads only changed files on start. This is the normal way to ship anything.
- **Shell** (`BuildShell`): only for engine upgrades, new native plugins, store requirements, or changes to `Assets/Shell`,
  `Assets/ToLua`. Bump `Boot.ShellVersion`; content that needs the new shell sets `minShell` and players get `downloadUrl`.
- Hot code can only call engine APIs the shell kept: `Assets/Shell/link.xml` keeps whole modules for that reason.

## Status
P0 done (2026-11-30): shell + hot update on Windows and Android.
P1 in progress (2026-11-30): the original boot runs on Windows from ported C# (`Assets/Game/Ported`, 228 classes): Scene_Main ->
bundles, configs (with `content/` patches and English) -> server list -> Scene_Login with the original login layer -> guest login
(usercenter loginWeb) -> TCP -> 1002 -> the server's player record arrives. Open: the models `LoginController.InitData` fills
(cards, heroes, items, ...), the Lua start (`protoc.lua` needs the newer lua-protobuf the game's libtolua had: rebuild libtolua),
the tolua wraps + `LuaBinder` (placeholder in `Entry/`), UI texts baked into the CN prefabs (`content/ui_text.json`), Android.

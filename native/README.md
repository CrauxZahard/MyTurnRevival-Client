# native/: the Unity rebuild of the client

One Unity 6.3 project (6000.3.29f1) that builds the **shell** for Windows and Android (later macOS/Linux). The game itself
(C#, Lua, assets) is downloaded by the shell from the CDN and updated in-game, so a new APK/exe is rarely needed.
Plan and background: `docs/WINDOWS_PORT.md`; how the original assets were ripped: `docs/ASSET_RIP.md`.

## Layout
| Path | What | In git |
|---|---|---|
| `Assets/Shell/` | Shell (AOT, in the binary): `Boot.cs` = manifest -> download changed files -> AOT metadata -> load `Game.dll` -> `Revival.Game.Entry.Start`. `link.xml` keeps engine APIs for future hot code | yes |
| `Assets/ToLua/` | tolua# runtime (MIT, upstream `topameng/tolua`), native libs for Win64 + Android; `DelegateFactory` is filled by the game at runtime | yes |
| `Assets/Game/` | Hot-update assembly `Game` (HybridCLR). `Entry/` = our code | yes |
| `Assets/Game/Generated/` | The original game's C# as stubs (from the rip), compiled into `Game`; ported method by method | no (generated) |
| `Assets/Ripped/` | Ripped assets used so far + `Lua/` (the game's Lua and `content/lua`) | no (generated) |
| `Assets/Plugins/Ripped/` | Third-party DLL stubs from the original build (DOTween, spine-unity, ...) | no (generated) |
| `Assets/Editor/` | `NativeBuild.cs` (build steps), `RipPreview.cs` (render a ripped prefab) | yes |
| `Build/` | Output: `shell/<Platform>/`, `cdn/native/<Platform>/` | no |

## Build
Prerequisites: Unity 6000.3.29f1 with Windows IL2CPP + Android modules, Visual Studio Build Tools with C++ (IL2CPP Windows),
the AssetRipper export (`tools/rip_assets.py`) and the extracted Lua (`tools/rebuild.py extracted`).
```
python -I tools/native_import.py --lua extracted/cn_2.1/lua/TextAsset     # rip -> Assets/Ripped, Game/Generated, Plugins/Ripped
Unity -batchmode -quit -projectPath native -buildTarget Win64 -executeMethod NativeBuild.Setup
Unity -batchmode -quit -projectPath native -buildTarget Win64 -executeMethod NativeBuild.BuildShell -development
Unity -batchmode -quit -projectPath native -buildTarget Win64 -executeMethod NativeBuild.BuildContent -contentVersion 3.1.0-r1
python -m http.server 10822 --directory native/Build/cdn                     # dev CDN (the shell's default)
native/Build/shell/StandaloneWindows64/MyTurnRevival.exe [-cdn http://host:port/native/]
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
P0 done (2026-11-30): login screen on Windows and Android from CDN content, hot update of code + assets verified on both
(`docs/WINDOWS_PORT.md`). Next: P1 (real login: port the net layer and `LoginController`, regenerate the tolua wraps).

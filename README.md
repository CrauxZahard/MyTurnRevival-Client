# My Turn Revival: client

Fan revival of **My Turn: Infinite Magic Duel** (Feiyu / Face Slap Studio, 2019–2022), a card-duel game whose official servers
shut down. This repository has everything needed to build the revival's game client from the original game files:

- a script that downloads the original Android packages it is built from (`tools/fetch_apks.py`, from the revival server),
- the patches that point the client at the revival server and keep it working on current Android (`client/`),
- the revival's game content: translations, config changes, Lua changes, English images (`content/`),
- the content build that turns the original asset bundles plus that content into what the client downloads (`cdn/`),
- a **local test server** to run the client against (`server/`, see `docs/TEST_SERVER.md`),
- the protocol schema the client speaks (`server/proto_cs/Protocol.proto`),
- notes for a **native Windows version** (`docs/WINDOWS_PORT.md`).

A `release` client talks to the public revival server (`myturn.eclip5e.com`); a `dev` client talks to the test server on
your PC.

## Quick start (Windows)
See [docs/BUILDING.md](docs/BUILDING.md) for the details. In short:

```
git lfs install
git clone <this repo>
py -3.13 -m venv .venv
.venv\Scripts\pip install -r tools\requirements.txt
.venv\Scripts\python -I tools\fetch_apks.py                 # the original APKs -> original\ (~600 MB)
.venv\Scripts\python -I tools\rebuild.py raw extracted      # unpack the APKs and dump their configs / Lua
# run Il2CppDumper once (docs/BUILDING.md, step 3)
.venv\Scripts\python -I cdn\build.py                        # content build -> dist\res
.venv\Scripts\python -I client\build.py dev                 # patched client -> dist\client\MyTurn-dev.apk
cd server && npm ci && npm start                            # local test server for the dev client (docs/TEST_SERVER.md)
```

## Documentation
| File | What |
|---|---|
| [docs/BUILDING.md](docs/BUILDING.md) | Tools to install, every build step, what each produces |
| [docs/HOW_IT_WORKS.md](docs/HOW_IT_WORKS.md) | How the game is put together (engine, bundles, Lua, configs, login, hot update, network protocol) and how the revival changes it |
| [docs/CLIENT_PATCHES.md](docs/CLIENT_PATCHES.md) | Every change made to the original client, with the reason for each |
| [docs/TEST_SERVER.md](docs/TEST_SERVER.md) | The local test server: what it covers, how to run it and connect a client |
| [docs/WINDOWS_PORT.md](docs/WINDOWS_PORT.md) | What a native Windows build involves and where to start |
| [docs/PORT.md](docs/PORT.md) | The Unity port (Android + Windows): how it works, where things are, how to build, test and change it |
| [docs/SERVER_API.md](docs/SERVER_API.md) | Every server call: usercenter HTTP, website API, game-socket framing and every message (request, reply, effects) |
| [docs/LAUNCH.md](docs/LAUNCH.md) | Releasing the port: build, server deploy, content upload, apps, checks |
| [docs/LUA_MODS.md](docs/LUA_MODS.md) | What Lua mods can use in the port: screen hooks, name badges, extra types, messages |
| [docs/ASSET_RIP.md](docs/ASSET_RIP.md) | Turning the original build into a Unity project with AssetRipper (`tools/rip_assets.py`) and what comes out |

## Layout
| Path | What |
|---|---|
| `original/` | The two original APKs, downloaded by `tools/fetch_apks.py` (not in git): the global 2.1 release (the base of the client) and the Chinese 2.1 release (source of most asset bundles) |
| `client/` | Client build: `build.py`, IL2CPP string-literal patcher, arm64 byte patches, Java/smali replacements for the dead SDK parts |
| `cdn/` | Content build: asset bundles + `content/` → `dist/res` (what the client downloads, also embedded in the APK) |
| `content/` | The revival's content: `cfg_patches/` (config tables), `lang/` (translations), `lua/` (Lua overrides), `images_en/` (English images), `bundles/` (13 rule-page bundles only found in a 2020 build), UI text and layout data |
| `lists/` | The 2.1 client's list of all 3,642 asset bundles |
| `tools/` | Python tools used by the builds (unpacking, Unity asset dumping, bundle editing, IL2CPP disassembly) |
| `server/` | Local test server (Node.js/TypeScript); `server/proto_cs/Protocol.proto` = all network messages, generated from the client's own protobuf classes |

Folders the tools create (`original/`, `raw/`, `extracted/`, `work/`, `dist/`, `server/data/`) are not in git.

## Legal
See [NOTICE.md](NOTICE.md). The game and its assets belong to their owners; this is a non-commercial fan preservation project.

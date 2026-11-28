# Local test server

`server/` is a local copy of the revival server for client development: build a `dev` client, run this on your PC, and test
against it instead of the live server. It is the revival's real game server with the parts that only make sense on the live
service replaced by stand-ins, so game behaviour (login, lobby, collection, shop, tasks, events, battles) matches the live
server.

## What it does and doesn't do
| Works | Not included (stand-ins) |
|---|---|
| Server list, guest login (device id), player record, lobby, profile | Admin panel, bans, maintenance mode (`src/admin.ts`) |
| Hot-update CDN (serves `dist/res` from the content build) | Website accounts and account linking (the redeem-code box answers "Incorrect code") |
| Collection, card upgrades, talents, skins, shop (paid with in-game currency), mail | APK downloads |
| Tasks, sign-in rewards, Season Pass, events, tutorial | Following / fans / visitors, the Circle (posts, card trades, challenges), card comments, friend battles |
| Battles: tutorial, practice, Standard / Ranked (against the AI when nobody else is queued), Draft, event stages | Scheduled backups |

Stand-ins are in `server/src` under the same file names (`admin.ts`, `social.ts`, `circle.ts`, ...); each says what it replaces.

## Run it
Needs **Node.js 22 or newer**, and steps 2 and 4 of `docs/BUILDING.md` done (the server reads the game's config tables from
`extracted/2.1/` and serves the content build from `dist/res/`).
```
cd server
npm ci
npm start
```
It listens on:
| Port | What |
|---|---|
| 10819 | HTTP usercenter (server list, login, notices) |
| 10820 | game connection (raw TCP) |
| 10821 | CDN: `http://<host>:10821/res/...` |
| 10822 | game connection over WebSocket (`/ws`), what the client's relay uses |

Player data goes to `server/data/` (delete it to start over). The log is printed to the console.

## Connect a client
- **Android emulator** on the same PC: build the `dev` profile (`client\build.py dev`). It talks to `10.0.2.2`, which is the PC as
  seen from the emulator, so it finds the server with no further setup.
- **A phone on your network**: the `release` profile expects HTTPS on port 443 at `MT_SERVER_HOST`, so pointing it at your PC
  also needs an HTTPS proxy there (usercenter → 10819, `/ws` → 10822). The emulator is simpler.
- **No client at all**: `server/tools/fakeclient.ts` logs in like the real client and plays a battle:
  `npx tsx tools/fakeclient.ts --name bot1` (from `server/`).

## Settings
Environment variables (defaults in `src/config.ts`):
| Variable | Default | |
|---|---|---|
| `MT_SKIP_TUTORIAL` | `1` | `0` = new players start in the tutorial |
| `MT_PUBLIC_GAME_HOST` | `10.0.2.2` | game server address handed to clients; `127.0.0.1` makes the client use its WebSocket relay |
| `MT_RES_URL` | `http://10.0.2.2:10821/res/` | CDN address handed to clients |
| `MT_USERCENTER_PORT`, `MT_GAME_PORT`, `MT_CDN_PORT`, `MT_WS_PORT` | 10819–10822 | ports |
| `MT_LOG_FRAMES` | `1` | log every decoded game message (`0` = quieter) |

## Reading it
Start at `src/index.ts` (login and wiring), `src/usercenter.ts` (HTTP), `src/game.ts` (framing), `src/players.ts` (the player
record), `src/battle.ts` (battle flow, AI) and `src/battle/engine.ts` (the rules engine that runs the game's own effect scripts
from `Cfg_SkillEffect_Json`). Message schemas: `proto_cs/Protocol.proto`.

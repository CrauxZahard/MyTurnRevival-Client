# My Turn revival server (TypeScript / Node 22+)

```
npm install
npm run dev     # usercenter :10819 + game TCP :10820, auto-reload
npm test        # smoke test: getSvrList, loginWeb, framed request1010 round-trip
```
Config via env vars (`src/config.ts`): `MT_PUBLIC_GAME_HOST` (default `10.0.2.2` = host PC seen from the Android emulator),
`MT_RES_URL`, `MT_RES_VERSION`, `MT_SERVER_STATUS` (1 normal, 20 maintenance, 30 forced update), `MT_LOG_FRAMES`,
`MT_DATA_DIR` (accounts/players/battles, default `server/data`), `MT_CONTENT_DIR`, `MT_ECONOMY_FILE`, `MT_SESSION_TTL_HOURS`.
Accounts (`src/accounts.ts`): loginWeb maps the device to a stored user id and issues a random session token; the TCP login
(request1002) is refused unless it presents that userid + logintoken pair. Container: `deploy/README.md`.
Protocol: `../docs/PROTOCOL.md`. Schemas: `proto/` (decoded from the client).

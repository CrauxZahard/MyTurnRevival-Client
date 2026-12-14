// Runtime configuration. Precedence: MT_* environment variables > config.json in the repo root (deployment URLs:
// CDN links, server host/ports) > the defaults in this file (see server/README.md).
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const env = (k: string, d: string) => process.env[k] ?? d;
/** Repo-root config.json (../../ from server/src/); {} when missing/unreadable, so the defaults below apply. */
const repoRoot = fileURLToPath(new URL('../../', import.meta.url));
const fileConfig: Record<string, any> = (() => {
  try {
    return JSON.parse(fs.readFileSync(path.join(repoRoot, 'config.json'), 'utf8'));
  } catch {
    return {};
  }
})();
function cfg(...keys: string[]): any {
  let cur: any = fileConfig;
  for (const k of keys) {
    if (cur === null || typeof cur !== 'object') return undefined;
    cur = cur[k];
  }
  return cur;
}
/** Content version handed to clients: content/res_version.txt (the same file the native import writes into the config). */
const builtResVersion = (() => {
  try {
    return fs.readFileSync(path.join(repoRoot, 'content', 'res_version.txt'), 'utf8').trim();
  } catch {
    return '3.1.0';
  }
})();
/** Built game content (what the in-app updater downloads), one folder for both platforms: <root>/<Android|StandaloneWindows64>/. */
const nativeCdnRoot: string = process.env.MT_NATIVE_CDN_ROOT ?? path.resolve(repoRoot, String(cfg('nativeCdn', 'root') ?? 'build/native/cdn'));
const num = (k: string, d: number) => Number(process.env[k] ?? d);

export const config = {
  /** Persistent state (players/, battles/, accounts.json). Production: a mounted volume. */
  dataDir: env('MT_DATA_DIR', path.join(repoRoot, 'build', 'server-data')),
  /** Repository content (notices.json, cfg_patches/) and the economy settings file. */
  contentDir: env('MT_CONTENT_DIR', fileURLToPath(new URL('../../content', import.meta.url))),
  economyFile: env('MT_ECONOMY_FILE', fileURLToPath(new URL('../economy.json', import.meta.url))),
  /** Penumbra (accounts.eclip5e.com): account linking and admin sign-in. */
  penumbraUrl: env('MT_PENUMBRA_URL', 'https://accounts.eclip5e.com'),
  penumbraAppId: env('MT_PENUMBRA_APP_ID', '000016'),
  /** Penumbra user ids allowed into the admin interface (comma separated); role "admin" is also accepted. */
  adminPenumbraIds: env('MT_ADMIN_PENUMBRA_IDS', '').split(',').map((x) => Number(x.trim())).filter(Boolean),
  /** Admin API (LAN/localhost only, behind its own Penumbra sign-in). */
  adminPort: num('MT_ADMIN_PORT', 10823),
  /** How long a loginWeb session token stays valid for TCP logins and reconnects (sliding, renewed on each login). */
  sessionTtlHours: num('MT_SESSION_TTL_HOURS', 24 * 7),
  /** HTTP usercenter (getSvrList, loginWeb, ...). The 2.1 client uses port 10819 unless the literal is patched. */
  usercenterPort: num('MT_USERCENTER_PORT', 10819),
  /** Plain TCP game server port (local dev; production goes through the TLS/WebSocket shim). */
  gamePort: num('MT_GAME_PORT', 10820),
  /** Game socket over WebSocket (production: Cloudflare tunnel -> here; ws.ts). Bind to the LAN/loopback, never public. */
  wsPort: num('MT_WS_PORT', Number(cfg('server', 'wsPort') ?? 10822)),
  wsHost: env('MT_WS_HOST', '0.0.0.0'),
  wsPath: env('MT_WS_PATH', '/ws'),
  /** Address the *client* should connect to for the game server. 10.0.2.2 = host PC as seen from the Android emulator. */
  publicGameHost: env('MT_PUBLIC_GAME_HOST', '10.0.2.2'),
  publicGamePort: num('MT_PUBLIC_GAME_PORT', 10820),
  /** Hot-update CDN base URL and current resource version handed to clients. */
  resUrl: env('MT_RES_URL', String(cfg('cdn', 'nativeUrl') ?? 'http://127.0.0.1:10824/native/')),
  obbUrl: env('MT_OBB_URL', ''),
  resVersion: env('MT_RES_VERSION', builtResVersion),
  nativeCdnRoot,
  /** Where players are sent for a forced app update / maintenance page. */
  appUrl: env('MT_APP_URL', String(cfg('server', 'downloadUrl') ?? 'https://myturn.eclip5e.com/')),
  maintainUrl: env('MT_MAINTAIN_URL', String(cfg('server', 'downloadUrl') ?? 'https://myturn.eclip5e.com/')),
  serverId: num('MT_SERVER_ID', 1),
  serverName: env('MT_SERVER_NAME', 'Revival'),
  /** LoginModel.ServerStatus: 1 normal, 20 maintenance, 30 forced update, 40 update prompt. */
  serverStatus: num('MT_SERVER_STATUS', 1),
  /** New players start with tutorial levels 1-5 completed (TutorialModel.IsTutorialLevel == no record for id 5).
   *  On until the battle engine exists (M2); then the tutorial battles become the real onboarding. */
  skipTutorial: env('MT_SKIP_TUTORIAL', '1') === '1',
  /** Dev: the server plays the human side of battles with the AI too (watch a whole battle unattended). */
  autoplay: env('MT_AUTOPLAY', '0') === '1',
  /** Log every decoded game frame. */
  logFrames: env('MT_LOG_FRAMES', '1') === '1',
  /** Max accepted frame size (bytes), protects against garbage/abuse. */
  maxFrame: num('MT_MAX_FRAME', 1024 * 1024),
};

// Penumbra account linking and gift codes, both through the game's existing gift-code box (Settings -> Gift code).
//   Website (account.html): the player signs in with Penumbra (OAuth2 + PKCE, penumbra.js) and calls
//     POST /usercenter/linkCode  (Authorization: Bearer <penumbra access token>)  -> {code, expires}
//   The server checks the token with Penumbra (GET <base>/api/userinfo.php, must belong to our app) and issues a one-time
//   8-character code (10 minutes). In the game, receiveCdKey {userId, cdKeyCode} with that code:
//     - Penumbra user not linked yet: the current game account is linked to it (recoverable on any device from now on);
//     - already linked to another game account (save A) while this device plays save B:
//         * B is brand new (level 1, no wins, no stars, no rank points) or linked to a different Penumbra account: the device
//           switches to A at once (nothing is lost);
//         * otherwise nothing happens yet: the game says "choose on the account page" (160494) and the website shows both saves.
//           Keep A: the device switches to A and B is detached. Use B: the Penumbra account moves to B, A is detached and every
//           device of A follows to B. Detached saves stay on disk (accounts.json `detached`, admin recovery). account.ts.
//   Gift codes (admin.ts) go through the same box: their items arrive by mail, once per account.
// Replies use error-code language keys (LanguageMgr.LanguageErrorCode): 1604xx are the game's own, 1604 9x ours (cfg patch).
import crypto from 'node:crypto';
import { config } from './config.ts';
import { log } from './log.ts';
import { sessionOf } from './game.ts';
import { linkPenumbra, accountOfPenumbra, penumbraOf, moveDevice, deviceOfUser } from './accounts.ts';
import { loadPlayer, savePlayer, type PlayerRecord } from './players.ts';
import { sendMail } from './mail.ts';
import { redeemGiftCode } from './admin.ts';
import { arenaOf, rankOf, STANDARD } from './arena.ts';

export const CD = {
  ok: 0,
  wrong: 160401, // "Incorrect code"
  expired: 160402,
  used: 160406,
  linked: 160490, // "Account linked to Penumbra"
  switched: 160491, // "Linked account selected, restart the game"
  gift: 160492, // "Gift sent to your mail"
  alreadyLinked: 160493, // "This game account is already linked to another Penumbra account"
  choose: 160494, // "Your Penumbra account already has a save: choose which one to keep on the account page"
} as const;

/** A link that would replace a save: waits for the player's choice on the website (account.ts). Per Penumbra user. */
export interface PendingLink { pid: number; device: string; deviceSave: number; linkedSave: number; exp: number }
export const pendingLinks = new Map<number, PendingLink>();
const PENDING_MS = 30 * 60_000;
export function pendingOf(pid: number): PendingLink | undefined {
  const x = pendingLinks.get(pid);
  if (x && x.exp < Date.now()) { pendingLinks.delete(pid); return undefined; }
  return x;
}

/** A save with nothing to lose: level 1, no wins, no Star Road stars, no Standard rank points. */
function isFresh(userId: number): boolean {
  const p = loadPlayer(userId);
  if (!p) return true;
  const a = arenaOf(p);
  return p.playerLv <= 1 && !a.winBattleCount && !a.stars && !rankOf(p, STANDARD).score;
}

const ALPHABET = 'BCDFGHJKLMNPQRSTVWXZ23456789';
const codes = new Map<string, { pid: number; name: string; exp: number }>();

/** Penumbra user behind an access token, or null. The token must have been issued to our app. */
async function penumbraUser(token: string): Promise<{ id: number; username: string; role: string } | null> {
  if (!token) return null;
  try {
    const r = await fetch(`${config.penumbraUrl}/api/userinfo.php`, { headers: { Authorization: `Bearer ${token}` }, signal: AbortSignal.timeout(8000) });
    if (!r.ok) return null;
    const j = (await r.json()) as { user?: { id: number; username: string; role: string }; app?: string };
    return j.user && String(j.app) === config.penumbraAppId ? j.user : null;
  } catch (e) {
    log.warn(`penumbra userinfo failed: ${(e as Error).message}`);
    return null;
  }
}
export { penumbraUser };

/** POST /usercenter/linkCode handler body. */
export async function issueLinkCode(bearer: string): Promise<{ status: number; body: Record<string, unknown> }> {
  const u = await penumbraUser(bearer);
  if (!u) return { status: 401, body: { error: 'invalid_token' } };
  for (const [c, v] of codes) if (v.pid === u.id || v.exp < Date.now()) codes.delete(c);
  let code = '';
  for (let i = 0; i < 8; i++) code += ALPHABET[crypto.randomInt(ALPHABET.length)];
  const exp = Date.now() + 10 * 60_000;
  codes.set(code, { pid: u.id, name: u.username, exp });
  const linked = accountOfPenumbra(u.id);
  return { status: 200, body: { code, expires: Math.floor(exp / 1000), linkedUserId: linked ?? null, username: u.username } };
}

/** Link game save `userId` (playing now) to Penumbra user `pid`. Shared by the gift-code box, the website's link button
 *  (linkwindow.ts) and returns one of CD.linked / switched / choose / alreadyLinked / wrong. */
export function applyLink(pid: number, name: string, userId: number): number {
  const s = sessionOf(userId);
  const owner = accountOfPenumbra(pid);
  if (owner === undefined) {
    if (penumbraOf(userId) !== undefined) return CD.alreadyLinked;
    linkPenumbra(pid, userId);
    setPenumbraName(userId, name);
    log.info(`user ${userId} linked to penumbra ${pid} (${name})`);
    return CD.linked;
  }
  if (owner === userId) { setPenumbraName(userId, name); return CD.linked; }
  const dev = deviceOfUser(userId);
  if (!dev) return CD.wrong;
  if (penumbraOf(userId) === undefined && !isFresh(userId)) {
    // the device's save would be left behind: ask first (website or the game's Link Account window)
    pendingLinks.set(pid, { pid, device: dev, deviceSave: userId, linkedSave: owner, exp: Date.now() + PENDING_MS });
    log.info(`link of penumbra ${pid}: device save ${userId} vs linked save ${owner}, waiting for the choice`);
    return CD.choose;
  }
  moveDevice(dev, owner);
  setPenumbraName(owner, name);
  log.info(`device of user ${userId} switched to linked account ${owner} (penumbra ${pid})`);
  if (s) setTimeout(() => s.socket.destroy(), 1500); // the client reconnects and logs in as the linked account
  return CD.switched;
}

/** The Penumbra user name shown in the game's Link Account window (PlayerRecord.penumbraName; saved at link time). */
export function setPenumbraName(userId: number, name: string) {
  const p = loadPlayer(userId) as (PlayerRecord & { penumbraName?: string }) | null;
  if (!p || !name || p.penumbraName === name) return;
  p.penumbraName = name;
  savePlayer(p);
}

/** receiveCdKey {userId, cdKeyCode}: only from the address of that player's live game session. */
export function receiveCdKey(req: Record<string, unknown>, ip: string): { code: number } {
  const userId = Number(req.userId) || 0;
  const raw = String(req.cdKeyCode ?? '').trim().toUpperCase().replace(/[^A-Z0-9]/g, '');
  const s = sessionOf(userId);
  if (!s || s.ip !== ip || !raw) return { code: CD.wrong };
  const link = codes.get(raw);
  if (link) {
    codes.delete(raw);
    if (link.exp < Date.now()) return { code: CD.expired };
    return { code: applyLink(link.pid, link.name, userId) };
  }
  const gift = redeemGiftCode(raw, userId);
  if (gift === 'unknown') return { code: CD.wrong };
  if (gift === 'expired') return { code: CD.expired };
  if (gift === 'used') return { code: CD.used };
  const p = loadPlayer(userId);
  if (!p) return { code: CD.wrong };
  sendMail(p, gift.title, gift.text, gift.items);
  savePlayer(p);
  return { code: CD.gift };
}

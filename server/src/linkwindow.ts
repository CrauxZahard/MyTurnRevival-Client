// The game's Link Account window (content/lua/LinkAccount.lua; Settings -> "Link Account"). Replaces typing a code from the
// website into the gift-code box (that still works, link.ts):
//   1. the window asks for the link state (9110) and shows this save and its Penumbra account (or "Not linked");
//   2. "Link Account" asks for a one-time token (9111, 10 minutes, bound to this save and its live session) and opens
//      <appUrl>account.html#link=<token> in the browser;
//   3. the page signs in with Penumbra and posts linkConfirm {token} (account.ts) -> applyLink (link.ts), the same rules as a
//      code: link, switch the device to the already linked save (the client reconnects), or ask which save to keep;
//   4. the result is pushed to the game (9112); for "choose" the window shows both saves and the player picks one (9113),
//      the same choice the account page offers (account.ts resolvePending).
// Revival-only messages (9100-9199):
//   9110 {} -> {linked, penumbraName, userId, nickname, level, pending, pendLinked, pendDevice, result, resultName}
//              (result: a link result the window has not shown yet, once; the window asks every few seconds while open)
//   9111 {} -> {url}
//   push 9112 {result, username}   result = link.ts CD code (160490 linked, 160491 switched, 160494 choose, 160493 already linked)
//   9113 {choice 1 keep the linked save / 2 keep this device's save} -> {ok, error}
import crypto from 'node:crypto';
import protobuf from 'protobufjs';
import { config } from './config.ts';
import { log } from './log.ts';
import { on, sessionOf } from './game.ts';
import { root } from './proto.ts';
import { loadPlayer, type PlayerRecord } from './players.ts';
import { penumbraOf } from './accounts.ts';
import { applyLink, penumbraUser, pendingOf, setPenumbraName, CD } from './link.ts';
import { resolvePending, summaryOf } from './account.ts';

export const LINK_WINDOW_PROTO = `syntax = "proto3";
package Protocol;
message LinkSave { int32 userId = 1; string nickname = 2; int32 level = 3; int32 wins = 4; string ranked = 5; int32 heroes = 6; }
message request9110 { }
message response9110 { int32 linked = 1; string penumbraName = 2; int32 userId = 3; string nickname = 4; int32 level = 5;
  int32 pending = 6; LinkSave pendLinked = 7; LinkSave pendDevice = 8; int32 result = 9; string resultName = 10; }
message request9111 { }
message response9111 { string url = 1; }
message response9112 { int32 result = 1; string username = 2; }
message request9113 { int32 choice = 1; }
message response9113 { int32 ok = 1; string error = 2; }
`;
protobuf.parse(LINK_WINDOW_PROTO, root, { keepCase: true });
root.resolveAll();

const TOKEN_MS = 10 * 60_000;
/** One-time link tokens: token -> the save that asked. */
const tokens = new Map<string, { userId: number; exp: number }>();
/** Results the window has not seen yet (the game is usually in the background, often disconnected, while the player signs in on
 *  the website): save -> result, handed out once with the next 9110. */
const results = new Map<number, { result: number; username: string }>();
/** The pending choice of a device save (for 9113): device save -> Penumbra user. */
const choosing = new Map<number, { pid: number; name: string }>();

function linkSave(userId: number) {
  const s = summaryOf(userId);
  return s ? { userId: s.userId, nickname: s.nickname, level: s.level, wins: s.wins, ranked: s.ranked.name, heroes: s.heroes } : undefined;
}

export function linkState(userId: number) {
  const p = loadPlayer(userId) as (PlayerRecord & { penumbraName?: string }) | null;
  const ch = choosing.get(userId);
  const pend = ch ? pendingOf(ch.pid) : undefined;
  const live = !!pend && pend.deviceSave === userId;
  const res = results.get(userId);
  results.delete(userId);
  return {
    linked: penumbraOf(userId) !== undefined ? 1 : 0,
    penumbraName: p?.penumbraName ?? '',
    userId,
    nickname: p?.nickname ?? '',
    level: p?.playerLv ?? 0,
    pending: live ? 1 : 0,
    pendLinked: live ? linkSave(pend!.linkedSave) : undefined,
    pendDevice: live ? linkSave(pend!.deviceSave) : undefined,
    result: res?.result ?? 0,
    resultName: res?.username ?? '',
  };
}

/** A one-time token for save `userId` (9111). */
export function newLinkToken(userId: number): string {
  for (const [k, v] of tokens) if (v.userId === userId || v.exp < Date.now()) tokens.delete(k);
  const token = crypto.randomBytes(18).toString('base64url');
  tokens.set(token, { userId, exp: Date.now() + TOKEN_MS });
  return token;
}

const RESULT_TEXT: Record<number, string> = {
  [CD.linked]: 'Linked! You can go back to the game.',
  [CD.switched]: 'This phone now plays your linked profile. Go back to the game: it reconnects by itself.',
  [CD.choose]: 'Your Penumbra account already has another profile. Go back to the game and choose which one to keep.',
  [CD.alreadyLinked]: 'This game profile is already linked to another Penumbra account.',
};

/** linkConfirm with a Penumbra user already checked (the HTTP route checks the bearer first). */
export function confirmFor(user: { id: number; username: string }, token: string): { status: number; body: Record<string, unknown> } {
  const t = tokens.get(token);
  if (!t || t.exp < Date.now()) {
    tokens.delete(token);
    return { status: 410, body: { error: 'This link has expired. Tap "Link Account" in the game again.' } };
  }
  tokens.delete(token);
  const result = applyLink(user.id, user.username, t.userId);
  if (result === CD.choose) choosing.set(t.userId, { pid: user.id, name: user.username });
  log.info(`link window: save ${t.userId} + penumbra ${user.id} (${user.username}) -> ${result}`);
  // the game may be in the background and disconnected: push when connected, otherwise the window gets it with its next 9110
  const s = sessionOf(t.userId);
  if (s && result !== CD.switched) s.send(9112, { result, username: user.username });
  else results.set(t.userId, { result, username: user.username });
  return { status: 200, body: { result, username: user.username, message: RESULT_TEXT[result] ?? 'Something went wrong. Try again in the game.' } };
}

/** POST /usercenter/linkConfirm {token} with the Penumbra bearer (account.ts). */
export async function confirmGameLink(bearer: string, token: string): Promise<{ status: number; body: Record<string, unknown> }> {
  const u = await penumbraUser(bearer);
  if (!u) return { status: 401, body: { error: 'Sign in again.' } };
  return confirmFor(u, token);
}

/** 9113: the player's choice in the window (1 keep the linked save, 2 keep this device's save). */
export function chooseFor(userId: number, choiceNum: number): { ok: number; error?: string } {
  const ch = choosing.get(userId);
  const choice = choiceNum === 1 ? 'keep' : choiceNum === 2 ? 'device' : '';
  if (!ch || !choice) return { ok: 0, error: 'Nothing to choose any more. Tap "Link Account" again.' };
  const r = resolvePending(ch.pid, choice);
  choosing.delete(userId);
  if (!r.ok) return { ok: 0, error: r.error };
  setPenumbraName(r.kept, ch.name);
  return { ok: 1 }; // the save that lost is kicked by resolvePending; its client reconnects
}

export const _test = { tokens, results, choosing };

export function registerLinkWindow() {
  on(9110, (s, _req, hdr) => {
    if (!s.userId) return s.send(9110, {}, { uid: hdr.uid, errcode: 1 });
    s.send(9110, linkState(s.userId), { uid: hdr.uid });
  });
  on(9111, (s, _req, hdr) => {
    if (!s.userId) return s.send(9111, {}, { uid: hdr.uid, errcode: 1 });
    s.send(9111, { url: `${config.appUrl.replace(/\/?$/, '/')}account.html#link=${newLinkToken(s.userId)}` }, { uid: hdr.uid });
  });
  on(9113, (s, req, hdr) => {
    s.send(9113, chooseFor(s.userId, Number((req as { choice?: number }).choice) || 0), { uid: hdr.uid });
  });
}

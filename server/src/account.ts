// Website account page API (website/account.html; same origin through Cloudflare's /usercenter/ route). All POST, JSON.
//   webConfig                         -> {penumbraUrl, appId}                         (public: for the Penumbra sign-in)
//   globalStats                       -> players, online, battles, top heroes, top 10 (public, cached 5 min)
//   downloadState                     -> {on, message}                                (public: APK downloads on/off)
//   account      Bearer <Penumbra>    -> {user, staff, save, devices, pending}        (the signed-in player's linked save)
//   linkCode     Bearer <Penumbra>    -> {code, expires}                              (link.ts; for the game's gift-code box)
//   linkConfirm  Bearer, {token}      -> {result, username, message}                  (linkwindow.ts: the game's Link Account button)
//   linkResolve  Bearer, {choice}     -> {ok, save}                                   (answer a pending link, see link.ts)
//      choice "keep":   keep the linked save; the device that asked switches to it, its own save is detached.
//      choice "device": the Penumbra account moves to the device's save; the old linked save is detached and every device
//                       that played it follows to the new one.
// Model: Penumbra account <-> save is one-to-one (accounts.json `penumbra`); a device plays one save (`devices`). Detached
// saves stay on disk and are listed in `detached` for admin recovery.
import { config } from './config.ts';
import { log } from './log.ts';
import { table } from './cfg.ts';
import { sessionOf, sessions } from './game.ts';
import { loadPlayer, type PlayerRecord } from './players.ts';
import { accountOfPenumbra, accountStats, devicesOfUser, deviceOfUser, linkPenumbra, markDetached, moveDevice } from './accounts.ts';
import { penumbraUser, pendingOf, pendingLinks, issueLinkCode, setPenumbraName } from './link.ts';
import { confirmGameLink } from './linkwindow.ts';
import { arenaOf, rankOf, STANDARD, PEAK } from './arena.ts';
import { currentChapter } from './career.ts';
import { leaderboard } from './ranking.ts';
import { stats, event, staffRole, downloadsState } from './admin.ts';

type Reply = { status: number; body: unknown };
const ok = (body: unknown): Reply => ({ status: 200, body });

// Penumbra tokens are checked with Penumbra once a minute at most per token.
const userCache = new Map<string, { u: Awaited<ReturnType<typeof penumbraUser>>; until: number }>();
async function who(bearer: string) {
  if (!bearer) return null;
  const c = userCache.get(bearer);
  if (c && c.until > Date.now()) return c.u;
  const u = await penumbraUser(bearer);
  if (userCache.size > 5000) userCache.clear();
  userCache.set(bearer, { u, until: Date.now() + 60_000 });
  return u;
}

const lang = (key: unknown) => String(table('Cfg_Language_Json')[String(key)]?.en ?? '');
function rankName(mode: number, rank: number) {
  if (mode === PEAK) return `Tier ${rank}`;
  const row = Object.values(table('Cfg_Rank_Json')).find((r) => Number(r.mods) === mode && Number(r.rank) === rank);
  return lang(row?.rankName_language) || `Tier ${rank}`;
}
function starRoadLevel(stars: number) {
  let lv = 1;
  for (const r of Object.values(table('Cfg_ArenaStarTotal_Json'))) if (Number(r.totalStar) <= stars) lv = Math.max(lv, Number(r.lv));
  return lv;
}

/** What the account page shows about a save (read-only: rankOf's season rollover is not saved here). */
export function saveSummary(p: PlayerRecord) {
  const item = (id: number) => p.items.find((i) => i.itemid === id)?.itemnum ?? 0;
  const a = arenaOf(p);
  const std = rankOf(p, STANDARD);
  const draft = rankOf(p, PEAK);
  const x = p as PlayerRecord & { likes?: number; cards?: unknown[] };
  return {
    userId: p.userId,
    nickname: p.nickname,
    level: p.playerLv,
    createdAt: p.createdAt,
    lastLogin: p.lastLoginDate,
    loginDays: p.loginDays,
    online: !!sessionOf(p.userId),
    heroes: p.roles.length,
    skins: p.roles.reduce((n, r) => n + (r.skins?.length ?? 0), 0),
    gold: item(120600),
    crystals: item(120601),
    likes: x.likes ?? 0,
    chapter: currentChapter(p),
    wins: a.winBattleCount ?? 0,
    starRoad: { stars: a.stars ?? 0, level: starRoadLevel(a.stars ?? 0) },
    ranked: { rank: std.rank, name: rankName(STANDARD, std.rank), points: std.score, best: std.maxScore, season: std.season },
    draft: { rank: draft.rank, name: rankName(PEAK, draft.rank), points: draft.score },
  };
}

export function summaryOf(userId: number) {
  const p = loadPlayer(userId);
  return p ? saveSummary(p) : null;
}

export async function accountApi(name: string, bearer: string, body: Record<string, unknown>): Promise<Reply | null> {
  switch (name) {
    case 'webConfig':
      return ok({ penumbraUrl: config.penumbraUrl, appId: config.penumbraAppId });
    case 'globalStats':
      return ok(globalStats());
    case 'downloadState': { // the website's download button (download.ts serves the APK only while on)
      const d = downloadsState();
      return ok({ on: d.on, message: d.message });
    }
    case 'linkConfirm': { // the game's Link Account window opened the page with a one-time token (linkwindow.ts)
      const r = await confirmGameLink(bearer, String(body.token ?? ''));
      return { status: r.status, body: r.body };
    }
    case 'linkCode': {
      const r = await issueLinkCode(bearer);
      return { status: r.status, body: r.body };
    }
    case 'account': {
      const u = await who(bearer);
      if (!u) return { status: 401, body: { error: 'Sign in again.' } };
      const saveId = accountOfPenumbra(u.id);
      const pend = pendingOf(u.id);
      return ok({
        user: { id: u.id, username: u.username },
        staff: staffRole(u), // owner / admin / moderator: the page shows a button to the admin panel
        save: saveId ? summaryOf(saveId) : null,
        devices: saveId ? devicesOfUser(saveId).length : 0,
        pending: pend ? { linked: summaryOf(pend.linkedSave), device: summaryOf(pend.deviceSave), expires: Math.floor(pend.exp / 1000) } : null,
      });
    }
    case 'linkResolve': {
      const u = await who(bearer);
      if (!u) return { status: 401, body: { error: 'Sign in again.' } };
      const r = resolvePending(u.id, String(body.choice ?? ''));
      if (r.ok) setPenumbraName(r.kept, u.username);
      return r.ok ? ok({ ok: true, save: r.save }) : { status: r.status, body: { error: r.error } };
    }
  }
  return null;
}

/** Answer a pending link of Penumbra user `pid` (website linkResolve, or the game's Link Account window: linkwindow.ts).
 *  "keep": keep the linked save, the asking device switches to it and its own save is detached. "device": the Penumbra account
 *  moves to the device's save, the old linked save is detached and its devices follow. */
export function resolvePending(pid: number, choice: string):
  { ok: true; save: ReturnType<typeof summaryOf>; kept: number } | { ok: false; status: number; error: string } {
  const pend = pendingOf(pid);
  if (!pend) return { ok: false, status: 409, error: 'There is no link waiting for a choice (it may have expired). Start the link again.' };
  pendingLinks.delete(pid);
  // the situation must still be the one the player saw
  if (accountOfPenumbra(pid) !== pend.linkedSave || deviceOfUser(pend.deviceSave) === undefined) {
    return { ok: false, status: 409, error: 'Something changed in the meantime. Start the link again.' };
  }
  if (choice === 'keep') {
    moveDevice(pend.device, pend.linkedSave);
    markDetached(pend.deviceSave, pid, 'link choice: kept the linked save');
    event('link', pend.deviceSave, { penumbra: pid, choice, kept: pend.linkedSave, detached: pend.deviceSave });
    log.info(`penumbra ${pid}: kept save ${pend.linkedSave}; device save ${pend.deviceSave} detached`);
    kick(pend.deviceSave);
    return { ok: true, save: summaryOf(pend.linkedSave), kept: pend.linkedSave };
  }
  if (choice === 'device') {
    linkPenumbra(pid, pend.deviceSave);
    for (const d of devicesOfUser(pend.linkedSave)) moveDevice(d, pend.deviceSave);
    markDetached(pend.linkedSave, pid, 'link choice: replaced by a device save');
    event('link', pend.deviceSave, { penumbra: pid, choice, kept: pend.deviceSave, detached: pend.linkedSave });
    log.info(`penumbra ${pid}: moved to save ${pend.deviceSave}; old save ${pend.linkedSave} detached`);
    kick(pend.linkedSave);
    return { ok: true, save: summaryOf(pend.deviceSave), kept: pend.deviceSave };
  }
  pendingLinks.set(pid, pend); // unknown choice: keep waiting
  return { ok: false, status: 400, error: 'Unknown choice.' };
}

/** End a save's live connection; its client reconnects and logs in with whatever its device now points at. */
function kick(userId: number) {
  const s = sessionOf(userId);
  if (s) setTimeout(() => s.socket.destroy(), 1000);
}

let statsCache: { at: number; v: unknown } | null = null;
function globalStats() {
  if (statsCache && Date.now() - statsCache.at < 5 * 60_000) return statsCache.v;
  const week = stats(7);
  const today = stats(1);
  const acc = accountStats();
  const top = leaderboard(STANDARD).slice(0, 10).map((r, i) => ({ place: i + 1, nickname: r.nickname, points: r.score,
    rank: rankName(STANDARD, Number(Object.values(table('Cfg_Rank_Json')).filter((x) => Number(x.mods) === STANDARD && Number(x.totalPoint) <= r.score)
      .reduce((m, x) => Math.max(m, Number(x.rank)), 1))) }));
  const v = {
    players: acc.accounts,
    online: [...sessions].filter((s) => s.userId).length,
    battlesToday: today.days.reduce((n, d) => n + d.battles, 0),
    battlesWeek: week.days.reduce((n, d) => n + d.battles, 0),
    activeWeek: week.activeUsers,
    topHeroes: week.heroes.slice(0, 5).map((h) => ({ name: h.name, played: h.played, winRate: Math.round(h.winRate * 100) })),
    leaderboard: top,
    updated: Math.floor(Date.now() / 1000),
  };
  statsCache = { at: Date.now(), v };
  return v;
}

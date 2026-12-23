// Ranking / Star Road requests (NewArenaController): 1441 info, 1442 leaderboard, 1446/1447 Star Road claims, 1449 season reward.
import { newPeakMsg } from './peak_state.ts';
import { on } from './game.ts';
import { loadPlayer, savePlayer, playerViews, boardVersion } from './players.ts';
import {
  STANDARD, RANKED, arenaOf, rankOf, newArenaMsg, rankingMsg, claimStarReward, claimSeasonReward, claimRankChest, itemRecords,
} from './arena.ts';
import { shownName } from './names.ts';
import { jsonStore } from './social_store.ts';
import { seasonKeyNow, type RankRecord } from './arena.ts';
import { cardsOf, cardStar } from './cards.ts';

export function registerRanking() {
  // request1441: arena overview (stars, Star Road, both rank records, own leaderboard position).
  on(1441, (s, _req, hdr) => {
    const p = loadPlayer(s.userId);
    if (!p) return s.send(1441, {}, { uid: hdr.uid, errcode: 1 });
    s.send(1441, { newArena: newArenaMsg(p), rankOrder: leaderboardPosition(STANDARD, p.userId),
      rank: rankingMsg(p, RANKED), standard: rankingMsg(p, STANDARD), newPeak: newPeakMsg(p) }, { uid: hdr.uid });
    savePlayer(p);
  });

  // request1442 {month, battleType}: leaderboard of a season (Cfg_GlobalConfig *RankingListNumber = 200 entries).
  on(1442, (s, req, hdr) => {
    const mode = Number((req as { battleType?: number }).battleType) === RANKED ? RANKED : STANDARD;
    const list = seasonBoard(mode, askedSeason((req as { month?: string }).month, mode));
    const ranks = list.slice(0, 200).map((r, i) => ({ ...r, order: i + 1 }));
    const mine = ranks.find((r) => r.userId === s.userId);
    s.send(1442, { ranks, selfRank: mine ?? { order: 0, userId: s.userId, nickname: '', signature: '', avatar: '', rank: tierPoints(0), score: 0, ty: mode === RANKED ? 5 : 7, star: 0 },
      months: seasonList(mode).map(monthLabel), battleType: mode }, { uid: hdr.uid });
  });

  // request3000 {rankType, rankId, month}: lobby Leaderboard. EnumRankType 7 = StandardRank, 5 = RankingRank; the others (hero /
  // equip / item / peak / pvp boards) have no data yet and answer an empty list.
  on(3000, (s, req, hdr) => {
    const rankType = Number((req as { rankType?: number }).rankType) || 0;
    const mode = rankType === 7 ? STANDARD : rankType === 5 ? RANKED : 0;
    const p = loadPlayer(s.userId);
    // 1 HeroRank / 2 EquipRank / 3 ItemRank: a card's board (hero details > Rankings, "<card> Wins leaderboard")
    if (rankType >= 1 && rankType <= 3) {
      const cardId = Number((req as { rankId?: number }).rankId) || 0;
      const months = boardMonths();
      const raw = String((req as { month?: string }).month ?? '');
      const asked = raw === ALL_OPTION ? ALL_TIME : raw.replace(/\/$/, '');
      const month = months.includes(asked) ? asked : ALL_TIME; // nothing picked yet: all time (the list's default)
      const ranks = cardBoard(cardId, month).slice(0, 200).map((r, i) => ({ ...r, ty: rankType, order: i + 1 }));
      const mine = ranks.find((r) => r.userId === s.userId);
      const own = p ? cardWins(p, cardId, month) : 0;
      return s.send(3000, {
        rankType, ranks,
        selfRank: mine ?? { order: 0, userId: s.userId, nickname: p ? shownName(p.userId, p.nickname, p) : '', signature: p?.signature ?? '',
          avatar: p?.avatar ?? '', rank: 0, score: own, ty: rankType, star: own },
        months: months.map((m) => (m === ALL_TIME ? ALL_OPTION : monthOption(m))), nextRefreshTime: seasonEnd(),
      }, { uid: hdr.uid });
    }
    const season = mode ? askedSeason((req as { month?: string }).month, mode) : seasonKeyNow();
    const ranks = mode ? seasonBoard(mode, season).slice(0, 200).map((r, i) => ({ ...r, order: i + 1 })) : [];
    const mine = ranks.find((r) => r.userId === s.userId);
    const rec = p && mode ? rankOf(p, mode) : null;
    const past = season !== seasonKeyNow();
    s.send(3000, {
      rankType, ranks,
      selfRank: mine ?? { order: 0, userId: s.userId, nickname: p ? shownName(p.userId, p.nickname, p) : '', signature: p?.signature ?? '', avatar: p?.avatar ?? '',
        rank: tierPoints(past ? 0 : rec?.score ?? 0), score: past ? 0 : rec?.score ?? 0, ty: rankType, star: p ? arenaOf(p).stars : 0 },
      months: mode ? seasonList(mode).map(monthLabel) : [],
      nextRefreshTime: p ? rankingMsg(p, mode || STANDARD).nextSeasonEndTime : 0, // shown as "Season ends after"
    }, { uid: hdr.uid });
  });

  // Star Road: request1446 {module 1 = StarReward, param = tier} claims a tier, request1447 {module, param, sItemId} a choice tier.
  on(1446, (s, req, hdr) => {
    const r = req as { module?: number; param?: number };
    const p = loadPlayer(s.userId);
    const res = p && (r.module ?? 1) === 1 ? claimStarReward(p, Number(r.param)) : null;
    if (!p || !res) return s.send(1446, { rewardType: r.module ?? 0, module: r.module ?? 0, awards: [], items: [] }, { uid: hdr.uid, errcode: 1 });
    savePlayer(p);
    s.send(1446, { rewardType: r.module ?? 1, module: r.module ?? 1, awards: res.awards, items: itemRecords(res.items), newArena: newArenaMsg(p),
      rank: rankingMsg(p, RANKED), dcAwards: [], unlock: 0 }, { uid: hdr.uid });
  });
  on(1447, (s, req, hdr) => {
    const r = req as { module?: number; param?: number; sItemId?: number; animType?: number };
    const p = loadPlayer(s.userId);
    const res = p && (r.module ?? 1) === 1 ? claimStarReward(p, Number(r.param), Number(r.sItemId) || 0) : null;
    if (!p || !res) return s.send(1447, { awards: [], animType: r.animType ?? 0, itemId: r.sItemId ?? 0 }, { uid: hdr.uid, errcode: 1 });
    savePlayer(p);
    s.send(1447, { awards: res.awards, newArena: newArenaMsg(p), rank: rankingMsg(p, RANKED), animType: r.animType ?? 0, itemId: res.dustItemId || (r.sItemId ?? 0),
      showAwards: [], secondAwards: [] }, { uid: hdr.uid });
  });

  // request1449 {module, battleType, id}: module 2 = Rank Chest tier (id = Cfg_RankReward id), otherwise the finished season's reward.
  // request1448 {type} "receive season reward": no caller in 2.1 and its response handler ignores the body; season rewards go by mail.
  on(1448, (s, _req, hdr) => s.send(1448, { award: [] }, { uid: hdr.uid }));

  on(1449, (s, req, hdr) => {
    const r = req as { module?: number; battleType?: number; id?: number };
    const mode = Number(r.battleType) === RANKED ? RANKED : STANDARD;
    const p = loadPlayer(s.userId);
    const awards = !p ? null : r.module === 2 ? claimRankChest(p, mode, Number(r.id)) : claimSeasonReward(p, mode);
    if (!p || !awards) return s.send(1449, { battleType: mode, awards: [] }, { uid: hdr.uid, errcode: 1 });
    savePlayer(p);
    // The Rank Chest refreshes from `ranking` (the requested mode), not from `standard`.
    s.send(1449, { battleType: mode, awards, ranking: rankingMsg(p, mode), standard: rankingMsg(p, STANDARD) }, { uid: hdr.uid });
  });
}

/**
 * NewArenaRank.rank: the points the client picks the tier icon from. UILobbyArenaNormalRankItem only sets the icon when rank >= 1,
 * and the list reuses its rows, so a player at 0 points (not played since the season reset) showed the icon of whoever that row
 * showed before: ZyRule at 0 points with Blazing Sun, below an Oak player (live report 2026-12-13); the profile showed Oak. 0 and 1
 * are the same lowest tier, and the score column shows `score`, so 1 is sent instead of 0.
 */
const tierPoints = (score: number) => Math.max(1, score);

/** All players by score (desc) for a mode, as Protocol.NewArenaRank without order. */
/**
 * Boards are built from the in-memory player views (players.ts playerViews, no disk reads) and kept until a view changes
 * (boardVersion), the season / month changes (part of the key) or 30 s pass (names carry staff badges from outside the save,
 * names.ts caches those for 30 s too). Callers must not change the returned rows.
 */
const boardCache = new Map<string, { ver: number; at: number; rows: unknown[]; pos?: Map<number, number> }>();
function cachedBoard<T>(key: string, build: () => T[]): { rows: T[]; pos: () => Map<number, number> } {
  const ver = boardVersion();
  let e = boardCache.get(key);
  if (!e || e.ver !== ver || Date.now() - e.at > 30_000) {
    if (boardCache.size > 500) boardCache.clear(); // card boards: one per card and month
    e = { ver, at: Date.now(), rows: build() };
    boardCache.set(key, e);
  }
  const hit = e;
  return { rows: hit.rows as T[], pos: () => (hit.pos ??= new Map((hit.rows as { userId: number }[]).map((r, i) => [r.userId, i + 1]).reverse())) };
}

/** A player's place on the current board of a mode (1 = first), 0 if not on it. */
export function leaderboardPosition(mode: number, userId: number): number {
  return cachedBoard(`lb:${mode}:${seasonKeyNow()}`, () => buildLeaderboard(mode)).pos().get(userId) ?? 0;
}

export function leaderboard(mode: number) {
  return cachedBoard(`lb:${mode}:${seasonKeyNow()}`, () => buildLeaderboard(mode)).rows;
}

function buildLeaderboard(mode: number) {
  return playerViews()
    .map((p) => {
      const rec = rankOf(p, mode);
      // The client reads NewArenaRank.rank as POINTS (MatchLevelModel.GetRankDataFromPoint picks the tier icon) and ty as
      // EnumRankType (7 = StandardRank -> Cfg_Rank mods 5, 5 = RankingRank -> mods 7). UILobbyArenaNormalRankItem.ShowPersonalInfo.
      return { userId: p.userId, nickname: shownName(p.userId, p.nickname, p), signature: p.signature, avatar: p.avatar, rank: tierPoints(rec.score), score: rec.score,
        ty: mode === RANKED ? 5 : 7, star: arenaOf(p).stars };
    })
    .filter((r) => r.score > 0 || r.star > 0)
    .sort((a, b) => b.score - a.score || b.star - a.star);
}

// ---------------------------------------------------------------------------------------------- past seasons
/**
 * Final boards of past seasons (Standard / Ranked), so the leaderboard's month dropdown can show them. Scores reset lazily per
 * player at the month change (arena.ts rankOf: the old score moves to lastMonthScore), so during a month the previous one can
 * still be rebuilt completely: a player who has not played since still holds it as `score`, one who has as `lastMonthScore`.
 * It is saved the first time a board is asked for in the new month and kept from then on.
 */
type BoardRow = ReturnType<typeof leaderboard>[number];
const archive = jsonStore<Record<string, Record<string, BoardRow[]>>>('rank_history', () => ({}));
const prevSeason = (season: string) => {
  const y = Number(season.slice(0, 4)), m = Number(season.slice(4));
  return m === 1 ? `${y - 1}12` : `${y}${String(m - 1).padStart(2, '0')}`;
};
function archiveSeasons(mode: number) {
  const db = archive.get();
  const now = seasonKeyNow();
  const prev = prevSeason(now);
  const done = (db[mode] ??= {});
  if (done[prev]) return;
  const rows: BoardRow[] = [];
  for (const p of playerViews()) {
    const rec = (p as { arena?: { modes?: Record<string, RankRecord> } }).arena?.modes?.[mode];
    if (!rec) continue;
    const score = rec.season === prev ? rec.score : rec.season === now && (rec.lastSeason ?? prevSeason(rec.season)) === prev ? rec.lastMonthScore : 0;
    if (score <= 0) continue;
    rows.push({ userId: p.userId, nickname: shownName(p.userId, p.nickname, p), signature: p.signature, avatar: p.avatar, rank: tierPoints(score), score,
      ty: mode === RANKED ? 5 : 7, star: arenaOf(p).stars });
  }
  done[prev] = rows.sort((a, b) => b.score - a.score || b.star - a.star).slice(0, 200);
  archive.save();
}
/** A player's best final score in the saved past-season boards (the profile's all-time "Highest" rank, arena.ts). */
export function archivedBest(mode: number, userId: number): number {
  let best = 0;
  for (const rows of Object.values(archive.get()[mode] ?? {})) for (const r of rows) if (r.userId === userId) best = Math.max(best, r.score);
  return best;
}
/** The board of a season (YYYYMM): live for the current one, the saved final board for a past one. */
function seasonBoard(mode: number, season: string): BoardRow[] {
  archiveSeasons(mode);
  if (season === seasonKeyNow()) return leaderboard(mode);
  return archive.get()[mode]?.[season] ?? [];
}
/** Seasons offered in the dropdown: the current one first, then the saved ones, newest first. */
function seasonList(mode: number): string[] {
  archiveSeasons(mode);
  const past = Object.keys(archive.get()[mode] ?? {}).filter((x) => archive.get()[mode][x].length).sort().reverse();
  return [seasonKeyNow(), ...past.filter((x) => x !== seasonKeyNow())];
}
/** The season a request names ("2026-11/", "2026-11" or empty = current). */
function askedSeason(raw: unknown, mode: number): string {
  const m = /^(\d{4})-(\d{2})/.exec(String(raw ?? ''));
  const season = m ? `${m[1]}${m[2]}` : seasonKeyNow();
  return seasonList(mode).includes(season) ? season : seasonKeyNow();
}

const ALL_TIME = 'All time';
const thisMonth = () => new Date().toISOString().slice(0, 7);
/** The server opened in November 2026; per-month counts only start on 2026-11-28, so that month counts all earlier wins too. */
const FIRST_MONTH = '2026-11';

type CardRecLike = { standardWinCount: number; rankingWinCount: number; seasons?: Record<string, number[]>; months?: Record<string, number> };
/** Wins with a card in a month ("YYYY-MM") or in total (ALL_TIME). Standard + Ranked wins are counted since the start, Draft wins
 *  (no card stars: the deck is borrowed) since 2026-11-28. */
function cardWins(p: Parameters<typeof cardsOf>[0], cardId: number, month: string): number {
  const c = cardsOf(p)[cardId] as CardRecLike | undefined;
  if (!c) return 0;
  const draft = Object.values(c.seasons ?? {}).reduce((n, r) => n + (r[4] ?? 0), 0);
  const recorded = Object.values(c.seasons ?? {}).reduce((n, r) => n + (r[0] ?? 0) + (r[2] ?? 0) + (r[4] ?? 0), 0);
  const all = Math.max(c.standardWinCount + c.rankingWinCount + draft, recorded);
  if (month === ALL_TIME) return all;
  if (month === FIRST_MONTH) {
    const later = Object.entries(c.months ?? {}).filter(([m]) => m > FIRST_MONTH).reduce((n, [, v]) => n + v, 0);
    return Math.max(c.months?.[FIRST_MONTH] ?? 0, all - later);
  }
  return c.months?.[month] ?? 0;
}

/** A card's leaderboard ("<card> Wins leaderboard") for a month or all time: players with wins, most first. The row's badge
 *  shows `star`, so it carries the wins (a card gains one star per win); ties go to the card's total stars. */
function cardBoard(cardId: number, month: string) {
  return cachedBoard(`card:${cardId}:${month}:${thisMonth()}`, () => buildCardBoard(cardId, month)).rows;
}
function buildCardBoard(cardId: number, month: string) {
  return playerViews()
    .map((p) => ({ userId: p.userId, nickname: shownName(p.userId, p.nickname, p), signature: p.signature, avatar: p.avatar,
      rank: 0, score: cardWins(p, cardId, month), star: cardWins(p, cardId, month), cardStars: cardStar(p, cardId) }))
    .filter((r) => r.score > 0)
    .sort((a, b) => b.score - a.score || b.cardStars - a.cardStars)
    .map(({ cardStars: _, ...r }) => r);
}

/** The month list of a card board: all time first (the client opens the first entry), then this month and the earlier months
 *  since the server opened (sent through monthOption / ALL_OPTION). */
function boardMonths(): string[] {
  const out: string[] = [];
  for (let m = thisMonth(); m >= FIRST_MONTH; ) {
    out.push(m);
    const [y, mo] = m.split('-').map(Number);
    m = mo === 1 ? `${y - 1}-12` : `${y}-${String(mo - 1).padStart(2, '0')}`;
  }
  return [ALL_TIME, ...out];
}

/** End of the current month (the first of next month, UTC): the board's "Season ends in". */
function seasonEnd(): number {
  const d = new Date();
  return Math.floor(Date.UTC(d.getUTCFullYear(), d.getUTCMonth() + 1, 1) / 1000);
}

/** A month as a leaderboard dropdown entry. The client (UIRankView / UILobbyArenaNormalRankLayer.FormatMonth) only lists entries
 *  that contain '-', splits them there and shows UI_Lobby_PVPNew_14 = "{1}{0}" (content/lang/en.json): "2026-11/" -> "11/2026",
 *  "-All time" -> "All time". The pick comes back as written in request3000.month. */
const monthLabel = (season: string) => `${season.slice(0, 4)}-${season.slice(4)}/`;
const monthOption = (ym: string) => `${ym}/`;
const ALL_OPTION = '-All time';

/** Tests only (tools/test_rank_history.ts). */
export const seasonBoardForTest = (mode: number, season: string) => seasonBoard(mode, season);
export const seasonListForTest = (mode: number) => seasonList(mode);

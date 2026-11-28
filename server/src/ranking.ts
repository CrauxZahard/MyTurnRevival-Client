// Ranking / Star Road requests (NewArenaController): 1441 info, 1442 leaderboard, 1446/1447 Star Road claims, 1449 season reward.
import { newPeakMsg } from './peak_state.ts';
import { on } from './game.ts';
import { loadPlayer, savePlayer, allPlayers } from './players.ts';
import {
  STANDARD, RANKED, arenaOf, rankOf, newArenaMsg, rankingMsg, claimStarReward, claimSeasonReward, claimRankChest, itemRecords,
} from './arena.ts';

export function registerRanking() {
  // request1441: arena overview (stars, Star Road, both rank records, own leaderboard position).
  on(1441, (s, _req, hdr) => {
    const p = loadPlayer(s.userId);
    if (!p) return s.send(1441, {}, { uid: hdr.uid, errcode: 1 });
    s.send(1441, { newArena: newArenaMsg(p), rankOrder: leaderboard(STANDARD).findIndex((r) => r.userId === p.userId) + 1,
      rank: rankingMsg(p, RANKED), standard: rankingMsg(p, STANDARD), newPeak: newPeakMsg(p) }, { uid: hdr.uid });
    savePlayer(p);
  });

  // request1442 {month, battleType}: leaderboard (current season only; Cfg_GlobalConfig *RankingListNumber = 200 entries).
  on(1442, (s, req, hdr) => {
    const mode = Number((req as { battleType?: number }).battleType) === RANKED ? RANKED : STANDARD;
    const list = leaderboard(mode);
    const ranks = list.slice(0, 200).map((r, i) => ({ ...r, order: i + 1 }));
    const mine = ranks.find((r) => r.userId === s.userId);
    s.send(1442, { ranks, selfRank: mine ?? { order: 0, userId: s.userId, nickname: '', signature: '', avatar: '', rank: 0, score: 0, ty: mode === RANKED ? 5 : 7, star: 0 },
      months: [rankOf(loadPlayer(s.userId)!, mode).season], battleType: mode }, { uid: hdr.uid });
  });

  // request3000 {rankType, rankId, month}: lobby Leaderboard. EnumRankType 7 = StandardRank, 5 = RankingRank; the others (hero /
  // equip / item / peak / pvp boards) have no data yet and answer an empty list.
  on(3000, (s, req, hdr) => {
    const rankType = Number((req as { rankType?: number }).rankType) || 0;
    const mode = rankType === 7 ? STANDARD : rankType === 5 ? RANKED : 0;
    const p = loadPlayer(s.userId);
    const ranks = mode ? leaderboard(mode).slice(0, 200).map((r, i) => ({ ...r, order: i + 1 })) : [];
    const mine = ranks.find((r) => r.userId === s.userId);
    const rec = p && mode ? rankOf(p, mode) : null;
    s.send(3000, {
      rankType, ranks,
      selfRank: mine ?? { order: 0, userId: s.userId, nickname: p?.nickname ?? '', signature: p?.signature ?? '', avatar: p?.avatar ?? '',
        rank: rec?.score ?? 0, score: rec?.score ?? 0, ty: rankType, star: p ? arenaOf(p).stars : 0 },
      months: rec ? [monthLabel(rec.season)] : [], // "YYYY-MM": FormatMonth splits on '-'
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
    s.send(1447, { awards: res.awards, newArena: newArenaMsg(p), rank: rankingMsg(p, RANKED), animType: r.animType ?? 0, itemId: r.sItemId ?? 0,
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

/** All players by score (desc) for a mode, as Protocol.NewArenaRank without order. */
export function leaderboard(mode: number) {
  return allPlayers()
    .map((p) => {
      const rec = rankOf(p, mode);
      // The client reads NewArenaRank.rank as POINTS (MatchLevelModel.GetRankDataFromPoint picks the tier icon) and ty as
      // EnumRankType (7 = StandardRank -> Cfg_Rank mods 5, 5 = RankingRank -> mods 7). UILobbyArenaNormalRankItem.ShowPersonalInfo.
      return { userId: p.userId, nickname: p.nickname, signature: p.signature, avatar: p.avatar, rank: rec.score, score: rec.score,
        ty: mode === RANKED ? 5 : 7, star: arenaOf(p).stars };
    })
    .filter((r) => r.score > 0 || r.star > 0)
    .sort((a, b) => b.score - a.score || b.star - a.star);
}

const monthLabel = (season: string) => `${season.slice(0, 4)}-${season.slice(4)}`;

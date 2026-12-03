// Headless checks for arena.ts / awards.ts / talents (run: npx tsx tools/test_progression.ts). Uses a throwaway in-memory player.
import { arenaOf, applyResult, claimStarReward, rankOf, claimSeasonReward, newArenaMsg, STANDARD, RANKED } from '../src/arena.ts';
import { talentsOf, type PlayerRecord } from '../src/players.ts';
const p = { userId: 1, roles: [{ roleuid: '1_110001', rolecfgid: 110001, rolelv: 1, skin: 1100010, skins: [1100010] }], equips: [], items: [],
  lineups: [], nickname: 't' } as unknown as PlayerRecord;
for (let i = 0; i < 6; i++) applyResult(p, STANDARD, true);
const a = arenaOf(p);
console.log('stars', a.stars, 'starLv', a.starLv, 'standard', rankOf(p, STANDARD));
console.log('tiers', newArenaMsg(p).rewards);
const c = claimStarReward(p, 50);
console.log('claim 50 ->', c?.items, 'items now', p.items);
console.log('claim again ->', claimStarReward(p, 50));
for (let i = 0; i < 3; i++) applyResult(p, RANKED, false);
console.log('ranked after 3 losses', rankOf(p, RANKED).score);
const rec = rankOf(p, STANDARD); rec.season = '202601'; // force a finished season
const r2 = rankOf(p, STANDARD);
console.log('rollover ->', r2.monthRewardSt, r2.pendingReward, 'claim ->', claimSeasonReward(p, STANDARD)?.length, 'items', p.items.length);
console.log('talents', talentsOf(p.roles[0]).slice(0, 3));

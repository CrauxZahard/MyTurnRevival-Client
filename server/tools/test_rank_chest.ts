// Rank Chest across the month boundary: the client shows the rows of its local month, the server's season is the UTC month.
// A claim of another month's row takes the same tier of the season month, and a taken tier is reported under both months' ids.
import { loadPlayer, type PlayerRecord } from '../src/players.ts';
import { rankOf, rankingMsg, claimRankChest, STANDARD } from '../src/arena.ts';
const p = structuredClone(loadPlayer(Number(process.argv[2]) || 1000015)!) as PlayerRecord;
const rec = rankOf(p, STANDARD);
rec.maxScore = rec.score = 1000; // every tier reached
rec.chest = [];
const m = Number(rec.season.slice(4));
const next = m === 12 ? 1 : m + 1;
const id = (month: number, tier: number) => 1000000 + month * 10000 + STANDARD * 100 + tier;
const checks: [string, boolean][] = [];
checks.push(['claim next month row (tier 1) gives the season tier', (claimRankChest(p, STANDARD, id(next, 1))?.length ?? 0) > 0]);
checks.push(['stored as the season row', rec.chest!.includes(id(m, 1))]);
checks.push(['same tier again (season id) refused', claimRankChest(p, STANDARD, id(m, 1)) === null]);
checks.push(['same tier again (next month id) refused', claimRankChest(p, STANDARD, id(next, 1)) === null]);
const taken = new Set(rankingMsg(p, STANDARD).seasonRewards.map((x) => x.index));
checks.push(['reported as taken under both months', taken.has(id(m, 1)) && taken.has(id(next, 1))]);
checks.push(['tier 2 of the season month still claimable', (claimRankChest(p, STANDARD, id(m, 2))?.length ?? 0) > 0]);
checks.push(['other mode row refused', claimRankChest(p, STANDARD, id(m, 1) + 200) === null]);
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
process.exit(checks.every((c) => c[1]) ? 0 : 1);

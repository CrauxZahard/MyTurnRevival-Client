// Profile "Card stats": recordCardBattle fills Card.battleWinData per season and mode, and response1608 encodes it.
import { loadPlayer } from '../src/players.ts';
import { recordCardBattle, profileCardsMsg, deckCardIds } from '../src/cards.ts';
import { msgType } from '../src/proto.ts';
import { currentSeason } from '../src/active.ts';
const id = Number(process.argv[2]) || 1000015;
const p = structuredClone(loadPlayer(id)!);
const deck = deckCardIds(p);
// the account's own battles are in its card records: count from zero
for (const id of deck) delete (p as unknown as { cards?: Record<string, unknown> }).cards?.[id];
const season = currentSeason();
recordCardBattle(p, 0, true, deck, season);
recordCardBattle(p, 0, false, deck, season);
recordCardBattle(p, 1, true, deck, season);
recordCardBattle(p, 2, true, [deck[0]], season);
const t = msgType('response', 1608)!;
const back = t.toObject(t.decode(t.encode(t.fromObject({ userId: id, cards: profileCardsMsg(p) })).finish())) as { cards: { cardId: number; battleWinData?: Record<string, number>[] }[] };
const hero = back.cards.find((c) => c.cardId === deck[0])!;
const w = hero.battleWinData?.[0] ?? {};
const checks: [string, boolean][] = [
  [`season ${w.seasonId} = ${season}`, w.seasonId === season],
  [`Standard 1 of 2 (${w.arenaWinCount}/${w.arenaBattleCount})`, w.arenaWinCount === 1 && w.arenaBattleCount === 2],
  [`Ranked 1 of 1 (${w.rankingWinCount}/${w.rankBattleCount})`, w.rankingWinCount === 1 && w.rankBattleCount === 1],
  [`Draft 1 of 1 for the first hero only (${w.peakWinCount}/${w.peakBattleCount}, second card ${back.cards.find((c) => c.cardId === deck[1])?.battleWinData?.[0]?.peakBattleCount ?? 0})`,
    w.peakWinCount === 1 && w.peakBattleCount === 1 && !(back.cards.find((c) => c.cardId === deck[1])?.battleWinData?.[0]?.peakBattleCount)],
];
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
process.exit(checks.every((c) => c[1]) ? 0 : 1);

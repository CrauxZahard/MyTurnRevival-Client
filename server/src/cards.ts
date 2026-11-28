// Card stars ("the total stars of the ten cards in your deck"): every hero, gear and battle item card collects stars by winning
// with it. Player.cards = {cardId, star, ...WinCount}; ids are the hero id (1100xx), gear id (1099xx) or battle item id
// (CardModel keys, checked in the client: Chef 110021 / Fruit of Life 109909 show their stars).
// A win gives every card of the active deck 1 star, in every mode (the account's Star Road gain, Cfg_ArenaStar winStarChange, is up to
// +10 per win and is not the card's: tasks like "Get 10 cards to 3 stars" show cards grow slowly). Stars never go down. The result screen gets the old value and the gain (GrStar.cardOriginalStars / cardStars).
import type { PlayerRecord } from './players.ts';
import { globalStr } from './cfg.ts';

interface CardRec {
  star: number;
  standardWinCount: number;
  rankingWinCount: number;
}
type Cards = Record<string, CardRec>;

export function cardsOf(p: PlayerRecord): Cards {
  const r = p as PlayerRecord & { cards?: Cards; cardStars?: Record<string, number>; cardStarFix?: number };
  if (!r.cards) {
    r.cards = {};
    for (const [id, star] of Object.entries(r.cardStars ?? {})) r.cards[id] = { star, standardWinCount: 0, rankingWinCount: 0 };
    delete r.cardStars;
  }
  if (!r.cardStarFix) {
    // once: cards had the Star Road gain (up to +10 per Standard win); bring them back to 1 per counted win
    for (const c of Object.values(r.cards)) c.star = Math.min(c.star, c.standardWinCount + c.rankingWinCount);
    r.cardStarFix = 1;
  }
  return r.cards;
}

/** The active deck's card ids (heroes, their gear, battle items). */
export function deckCardIds(p: PlayerRecord): number[] {
  const lineup = p.lineups.find((l) => l.used === 1 && l.itype === 1) ?? p.lineups[0];
  if (!lineup) return [];
  const heroes = lineup.members.map((m) => p.roles.find((r) => r.roleuid === m.roleuid)?.rolecfgid ?? 0);
  const gear = lineup.members.map((m) => m.equipId);
  return [...heroes, ...gear, ...lineup.itemsid].filter(Boolean);
}

/** Apply a battle result to the deck's cards. Returns GrStar maps: before = cardOriginalStars, after = cardStars, which the
 *  client ADDS to the original (UIBattleResultInfoHeroPos shows old + cardStars), so it is the gain, not the new total. */
export function applyCardStars(p: PlayerRecord, battleType: number, won: boolean, starGain: number) {
  const cards = cardsOf(p);
  const before: Record<number, number> = {};
  const after: Record<number, number> = {};
  const cap = Number(globalStr('starUpperLimit')) || 9999999;
  void starGain;
  const gain = won ? 1 : 0;
  for (const id of deckCardIds(p)) {
    const c = (cards[id] ??= { star: 0, standardWinCount: 0, rankingWinCount: 0 });
    before[id] = c.star;
    c.star = Math.min(cap, c.star + gain);
    if (won && battleType === 5) c.standardWinCount++;
    if (won && battleType === 7) c.rankingWinCount++;
    after[id] = c.star - before[id];
  }
  return { before, after };
}

/** Player.cards */
export function cardsMsg(p: PlayerRecord) {
  return Object.entries(cardsOf(p)).map(([id, c]) => ({ cardId: Number(id), star: c.star, standardWinCount: c.standardWinCount,
    rankingWinCount: c.rankingWinCount }));
}

export const cardStar = (p: PlayerRecord, id: number) => cardsOf(p)[id]?.star ?? 0;

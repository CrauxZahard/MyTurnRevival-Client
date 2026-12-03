// Ranked mode (revival feature): the mode panel's Standard card is split in two. Both play battleType 5 with the player's
// saved deck (card stars, Star Road stars and gold as before); only a Ranked battle moves the Standard rank (Cfg_Rank mods 5:
// the lobby badge, rank chest, monthly leaderboard and season reward). Casual Standard leaves the rank alone.
// Client side: content/lua/RankedMode.lua (tolua, no C# changes) clones the Standard card into a Ranked card, makes the
// panel scroll and tells the server which of the two was picked.
//
// Revival-only message (ids 9100-9199, see homehero.ts):
//   9103 {set 0 query / 1 set, ranked 0|1} -> {ranked}   the player's choice, stored as PlayerRecord.rankedMode
//   push 9104 {ranked, battleId, crystals} right before every battle result (1444): whether that battle was
//                                                          Ranked (the result screen's title; the choice may differ by then)
// Matchmaking (battle.ts joinQueue): Ranked players wait in their own queue (RANKED_QUEUE), so ranked only meets ranked; the
// AI fallback is the same. The battle remembers it (BattleRec.ranked), so a later switch or a server restart changes nothing.
import protobuf from 'protobufjs';
import { on } from './game.ts';
import { root } from './proto.ts';
import { loadPlayer, savePlayer, type PlayerRecord } from './players.ts';

export const RANKED_MODE_PROTO = `syntax = "proto3";
package Protocol;
message request9103 { int32 set = 1; int32 ranked = 2; }
message response9103 { int32 ranked = 1; }
message response9104 { int32 ranked = 1; string battleId = 2; int32 crystals = 3; }
`;
protobuf.parse(RANKED_MODE_PROTO, root, { keepCase: true });
root.resolveAll();

type WithMode = PlayerRecord & { rankedMode?: boolean };

/** Queue key for Ranked Standard players (battle.ts keys casual queues by battleType). */
export const RANKED_QUEUE = -5;

export const isRankedMode = (p: PlayerRecord | null | undefined) => !!(p as WithMode | null)?.rankedMode;

export function registerRankedMode() {
  on(9103, (s, req, hdr) => {
    const r = req as { set?: number; ranked?: number };
    const p = loadPlayer(s.userId) as WithMode | null;
    if (!p) return s.send(9103, { ranked: 0 }, { uid: hdr.uid });
    if (r.set === 1) {
      p.rankedMode = r.ranked === 1;
      savePlayer(p);
    }
    s.send(9103, { ranked: p.rankedMode ? 1 : 0 }, { uid: hdr.uid });
  });
}

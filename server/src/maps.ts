// Battle maps: a cosmetic (Cfg_Item type 19, para1 = Cfg_BattleScene row). Both players of a battle see the same map:
//   one player has a map equipped -> that map; both -> one of the two at random; nobody -> the season's map (schedule.ts FESTIVE),
//   else the default one. Against an AI it is therefore always the player's own.
// The map is picked once, when the battle starts, and kept in its record (BattleRec.map), so a reconnect, a spectator, a server
// restart and the replay show the same one. The client gets it as a map item in both teams' BTeam.myCollects (a client without
// maps skips the unknown item). Equipping: request1613 with the other cosmetics (collects.ts).
import { table } from './cfg.ts';
import { seasonMap } from './schedule.ts';
import type { PlayerRecord } from './players.ts';

export const MAP_TYPE = 19;
/** "Default": owned by everyone, no bag item. Equipped it means "no map of my own". */
export const DEFAULT_MAP = 128001;

export const isMap = (id: number) => Number(table('Cfg_Item_Json')[id]?.itemType) === MAP_TYPE;

/** The map a player brings into a battle (0 = none). */
export function equippedMap(p: PlayerRecord): number {
  const id = ((p as PlayerRecord & { myCollects?: number[] }).myCollects ?? []).find(isMap) ?? 0;
  return id !== DEFAULT_MAP && p.items.some((i) => i.itemid === id && i.itemnum > 0) ? id : 0;
}

export function battleMap(players: PlayerRecord[], now?: number): number {
  const own = players.map(equippedMap).filter(Boolean);
  return own.length ? own[Math.floor(Math.random() * own.length)] : seasonMap(now) || DEFAULT_MAP;
}

// The new-player tutorial (off while config.skipTutorial): four scripted battles (Cfg_NewerLevel 1-4 against Cfg_ArenaNPC
// 9001-9004), Lia's hints during them are client-side (TutorialController / Cfg_Tutorial), then the guided lobby steps
// (client-side too, remembered on the phone).
//
// Progress = player.tutorials, one record per level reached: {tutorialID: level, num: tries}. The client
// (TutorialModel.CurTutorialLevel) plays the highest level 1..4 it has a record of (none = 1); a record for 5 ends the tutorial
// (TutorialModel.IsTutorialLevel). Messages (TutorialController):
//   request2201 {tutorialID}  start (or retry) that level: response2201 {tutorial} then the battle's response1111 (type 4,
//                             levelId = level). Sent after login while in the tutorial (LoginLayer.ReplaceScene) and after
//                             each result (OnNext); on a battle reconnect the client leaves the fight and asks again, so a
//                             running tutorial battle is dropped and the level restarts.
//   response2202 (push)       the result: endType 2 + res 1 (won) / 2 (lost) shows the result screen; tutorials = all records;
//                             awards = Cfg_NewerLevel.certainReward; lups = the player's lineups. Won or lost, the level counts
//                             as done and the next one follows. skipType 1 = skipped:
//                             the client leaves any fight and goes on (OnNext -> lobby once level 5 is reached).
//   request2203 {}            Settings > Skip tutorial: every level reward not earned yet, the normal starting deck, record 5.
import { on, type Session } from './game.ts';
import { table } from './cfg.ts';
import { loadPlayer, savePlayer, finishTutorialGrant, type PlayerRecord } from './players.ts';
import { grant, resolveAward } from './awards.ts';
import { startBattle, abandonBattle, registerResultSender } from './battle.ts';
import { event } from './admin.ts';
import { log } from './log.ts';

export const TUTORIAL_BATTLE = 4; // BattleType.PVPTutorial
const LEVELS = 4;

const rec = (p: PlayerRecord, id: number) => p.tutorials.find((t) => t.tutorialID === id);
/** The level the player is on: the highest record 1..4 (none = 1), or 5 when the tutorial is done. */
export function tutorialLevel(p: PlayerRecord): number {
  for (let id = LEVELS + 1; id >= 1; id--) if (rec(p, id)) return id;
  return 1;
}
export const inTutorial = (p: PlayerRecord) => !rec(p, LEVELS + 1);

/** The player as they play a level: Cfg_NewerLevel's heroes, equips and battle items in one deck (for this battle only). */
function levelRecord(p: PlayerRecord, level: number): PlayerRecord {
  const row = table('Cfg_NewerLevel_Json')[level] ?? {};
  const q = structuredClone(p);
  const heroes = ((row.lineUpHeroes as number[]) ?? []).map(Number);
  const equips = ((row.lineUpEquips as number[]) ?? []).map(Number);
  const heroCfg = table('Cfg_Hero_Json');
  const members = heroes.map((heroId, i) => {
    if (!heroId || !heroCfg[heroId]) return null;
    let r = q.roles.find((x) => x.rolecfgid === heroId);
    if (!r) {
      r = { roleuid: `${q.userId}_${heroId}`, rolecfgid: heroId, rolelv: Number(heroCfg[heroId].initLevel) || 1, skin: heroId * 10, skins: [heroId * 10] };
      q.roles.push(r);
    }
    const equipId = equips[i] || 0;
    if (equipId && !q.equips.some((e) => e.equipId === equipId)) q.equips.push({ equipId, equipLv: 1 });
    return { roleuid: r.roleuid, equipId, talentId: 0 };
  }).filter((m): m is { roleuid: string; equipId: number; talentId: number } => !!m);
  q.lineups = [{ itype: 1, lineupId: 0, used: 1, name: '', members, itemsid: ((row.lineUpItems as number[]) ?? []).map(Number) }];
  return q;
}

function result(p: PlayerRecord, fields: Record<string, unknown>, level = tutorialLevel(p)) {
  return { endType: 2, res: 0, tutorials: p.tutorials, awards: [], packAwards: [], battleCount: rec(p, level)?.num ?? 0,
    lups: p.lineups, showlogs: [], skipType: 0, ...fields };
}

/** A level was played (won or lost): its reward, and the next level (after the last one: the normal starting deck). */
function winLevel(p: PlayerRecord, level: number): Record<string, unknown>[] {
  if (rec(p, level + 1)) return []; // already won once (a replay pays nothing)
  const reward = Number(table('Cfg_NewerLevel_Json')[level]?.certainReward) || 0;
  const awards = reward ? grant(p, resolveAward(reward)) : [];
  p.tutorials.push({ tutorialID: level + 1, num: 0 });
  if (level >= LEVELS) finishTutorialGrant(p);
  return awards;
}

function startLevel(s: Session, level: number, uid: unknown) {
  const p = loadPlayer(s.userId);
  if (!p) return;
  const cur = tutorialLevel(p);
  if (cur > LEVELS) { // done already: answer with the finished state so the client goes to the lobby
    s.send(2201, { tutorial: { tutorialID: cur, num: rec(p, cur)?.num ?? 0 } }, { uid: uid as number });
    s.send(2202, result(p, { skipType: 1 }));
    return;
  }
  const lv = Math.min(Math.max(1, level || cur), cur); // never past the level reached
  let r = rec(p, lv);
  if (!r) p.tutorials.push((r = { tutorialID: lv, num: 0 }));
  r.num++;
  savePlayer(p);
  abandonBattle(s.userId); // a reconnect restarts the level
  s.send(2201, { tutorial: { tutorialID: lv, num: r.num } }, { uid: uid as number });
  log.game(`#${s.id} tutorial level ${lv} (try ${r.num}) for ${p.userId}`);
  event('tutorial', p.userId, { level: lv, try: r.num });
  startBattle([s], TUTORIAL_BATTLE, undefined, { prep: (x) => levelRecord(x, lv), tutorial: lv });
}

export function registerTutorial() {
  on(2201, (s, req, hdr) => startLevel(s, Number((req as { tutorialID?: number }).tutorialID) || 0, hdr.uid));

  on(2203, (s, _req, hdr) => {
    const p = loadPlayer(s.userId);
    s.send(2203, {}, { uid: hdr.uid });
    if (!p || !inTutorial(p)) return; // only from inside the tutorial (never drops a normal battle)
    abandonBattle(s.userId);
    const awards: Record<string, unknown>[] = [];
    for (let lv = tutorialLevel(p); lv <= LEVELS; lv++) awards.push(...winLevel(p, lv));
    savePlayer(p);
    log.game(`#${s.id} tutorial skipped by ${p.userId}`);
    event('tutorial', p.userId, { skipped: true });
    s.send(2202, result(p, { skipType: 1, awards }));
  });

  registerResultSender(TUTORIAL_BATTLE, (s, userId, won, level) => {
    const p = loadPlayer(userId);
    if (!p) return;
    // every level moves on, won or lost (user decision 2026-11-28): the result screen shows the real outcome, the level's reward
    // and the next record are given either way, so the client's OnNext starts the next level (or the lobby after level 4)
    const awards = winLevel(p, level);
    savePlayer(p);
    event('tutorial', p.userId, { level, won });
    s.send(2202, result(p, { res: won ? 1 : 2, awards }, level)); // battleCount = tries of the level just played
  });
}

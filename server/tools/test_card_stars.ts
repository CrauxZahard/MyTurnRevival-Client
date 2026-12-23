// Card stars: a win gives each deck card 1 star (not the Star Road gain); inflated old values are brought back to the win count once;
// claimed daily tasks are not sent again.
import { applyCardStars, cardsOf } from '../src/cards.ts';
import { activeTasksMsg } from '../src/tasks.ts';
import type { PlayerRecord } from '../src/players.ts';
const p = { userId: 1, items: [], equips: [], roles: [{ roleuid: '1_110001', rolecfgid: 110001, rolelv: 1, skin: 1100010, skins: [] }],
  lineups: [{ itype: 1, lineupId: 0, used: 1, name: '', members: [{ roleuid: '1_110001', equipId: 109913, talentId: 0 }], itemsid: [] }],
  cards: { 110001: { star: 10, standardWinCount: 1, rankingWinCount: 0 } },
  passTasks: { 0: { until: 9999999999, tasks: [{ id: 210001, step: 1, state: 1 }, { id: 210003, step: 1, state: -1 }] },
    1: { until: 9999999999, tasks: [] }, 2: { until: 9999999999, tasks: [] } } } as unknown as PlayerRecord;
const repaired = cardsOf(p)[110001].star;
const r = applyCardStars(p, 5, true, 10);
const after = cardsOf(p)[110001].star;
const tasks = activeTasksMsg(p).dayTasks[0].tasks.map((t) => t.id);
console.log(`repaired 10 -> ${repaired}; a Standard win with a +10 Star Road gain -> ${after} (gain ${r.after[110001]}); daily tasks sent: ${tasks}`);
const ok = repaired === 1 && after === 2 && r.after[110001] === 1 && tasks.join() === '210003';
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);

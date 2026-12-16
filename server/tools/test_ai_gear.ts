// PvP AIs never carry the same gear twice (41 rows of the 2.1 table do; live report: 823 "Marco" with two Merry's Clays), the
// choice is the same on every rebuild, scripted NPCs and battles from before the change keep their gear.
//   npx tsx tools/test_ai_gear.ts
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';

const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-aigear-'));
process.env.MT_DATA_DIR = tmp;
const { rebuild, aiGear } = await import('../src/battle.ts');
const { table } = await import('../src/cfg.ts');
let fails = 0;
const check = (ok: boolean, what: string) => { console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`); if (!ok) fails++; };
const raw = (r: Record<string, unknown>) => [0, 1, 2, 3].map((i) => Number(r[`equip${i}`]) || 0);
const twice = (g: number[]) => { const x = g.filter(Boolean); return new Set(x).size < x.length; };

const all = Object.values(table('Cfg_ArenaNPC_Json'));
const pvp = all.filter((r) => r.matchNpc === 1 && r.isPvpAI === 1);
const bad = pvp.filter((r) => twice(raw(r)));
check(bad.length > 0, `${bad.length} of ${pvp.length} PvP AIs have duplicate gear in the table`);
check(!pvp.some((r) => twice(aiGear(r))), 'none has it in battle');
check(pvp.every((r) => aiGear(r).every((id) => table('Cfg_Equip_Json')[id])), 'every gear exists');
check(pvp.filter((r) => !bad.includes(r)).every((r) => String(aiGear(r)) === String(raw(r))), 'the other PvP AIs are unchanged');
check(all.filter((r) => !pvp.includes(r)).every((r) => String(aiGear(r)) === String(raw(r))), 'scripted NPCs are unchanged');

const battle = (flag: boolean) => {
  const b = rebuild({ battleId: 'bt_1', battleType: 5, seed: 1, teams: [{ npc: 823 }, { npc: 1 }], mulligan: false, drawInit: 5, actions: [],
    lvStats: true, ...(flag ? { aiGear: true } : {}) } as Parameters<typeof rebuild>[0]);
  return b.engine.teams.find((t) => t.teamid === '823')!.cells.map((c) => c.initItems[0] ?? 0);
};
const now = battle(true);
console.log(`     823: ${raw(table('Cfg_ArenaNPC_Json')[823])} -> ${now}`);
check(now.filter((x) => x === 109801).length === 1 && !twice(now), 'AI 823 has one Merry\'s Clay');
check(String(battle(true)) === String(now), 'the same gear when rebuilt');
check(String(battle(false)) === String(raw(table('Cfg_ArenaNPC_Json')[823])), 'an older battle is rebuilt with the gear it was played with');
check(String(battle(true)) === String(now), 'a new battle after that is right again');

fs.rmSync(tmp, { recursive: true, force: true });
console.log(fails ? `FAILED: ${fails}` : 'all ok');
process.exit(fails ? 1 : 0);

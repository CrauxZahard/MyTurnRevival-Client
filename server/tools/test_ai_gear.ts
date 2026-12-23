// PvP AIs never carry the same gear twice (41 rows of the 2.1 table do; live report: 823 "Marco" with two Merry's Clays): corrected in
// content/cfg_patches/Cfg_ArenaNPC_Json.json.   npx tsx tools/test_ai_gear.ts
import { baseTable, table } from '../src/cfg.ts';
let fails = 0;
const check = (ok: boolean, what: string) => { console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`); if (!ok) fails++; };
const gear = (r: Record<string, unknown>) => [0, 1, 2, 3].map((i) => Number(r[`equip${i}`]) || 0);
const twice = (r: Record<string, unknown>) => { const x = gear(r).filter(Boolean); return new Set(x).size < x.length; };
const pvp = (r: Record<string, unknown>) => r.matchNpc === 1 && r.isPvpAI === 1;

const now = table('Cfg_ArenaNPC_Json'), was = Object.values(baseTable('Cfg_ArenaNPC_Json')).filter(pvp);
const bad = was.filter(twice);
check(bad.length === 41, `${bad.length} of ${was.length} PvP AIs have duplicate gear in the 2.1 table`);
check(!Object.values(now).filter(pvp).some(twice), 'none has it in battle');
check(bad.every((r) => gear(now[String(r.id)]).every((id) => table('Cfg_Equip_Json')[id])), 'every gear exists');
const rest = (r: Record<string, unknown>) => JSON.stringify({ ...r, equip0: 0, equip1: 0, equip2: 0, equip3: 0 });
check(bad.every((r) => rest(r) === rest(now[String(r.id)])), 'nothing else about them changed');
console.log(fails ? `FAILED: ${fails}` : 'all ok');
process.exit(fails ? 1 : 0);

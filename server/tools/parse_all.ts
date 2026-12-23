// Parses every battle script in the configs (smoke test for src/battle/script.ts).
import { table } from '../src/cfg.ts';
import { compile } from '../src/battle/script.ts';
let ok = 0, bad = 0;
const fields: [string, string[]][] = [['Cfg_SkillEffect_Json', ['para1', 'para2', 'para3']], ['Cfg_SkillDefine_Json', ['AITarget', 'AIWeight', 'AITargetHard', 'AIWeightHard']]];
for (const [t, fs] of fields) for (const [id, r] of Object.entries(table(t))) for (const f of fs) {
  const src = String(r[f] ?? ''); if (!src.trim()) continue;
  try { compile(src); ok++; } catch (e) { bad++; if (bad < 15) console.log(t, id, f, (e as Error).message.slice(0, 200)); }
}
console.log(`parsed ${ok}, failed ${bad}`);

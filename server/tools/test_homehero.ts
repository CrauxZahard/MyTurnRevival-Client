// Home character check (npx tsx tools/test_homehero.ts [userId]): owned-hero list, default choice and the 9102 validation,
// on a copy of a player record (nothing is saved). Set MT_DATA_DIR / MT_CDN_ROOT to use another checkout's data and dist.
import { loadPlayer } from '../src/players.ts';
import { ownedHeroes, homeHeroOf } from '../src/homehero.ts';
import { msgType } from '../src/proto.ts';

const id = Number(process.argv[2] ?? 1000001);
const p = loadPlayer(id);
if (!p) throw new Error(`no player ${id}`);
const owned = ownedHeroes(p);
console.log(`player ${id}: ${p.roles.length} roles, ${owned.length} with a painting, ${owned.reduce((n, h) => n + h.skins.length, 0)} skins`);
console.log('first:', JSON.stringify(owned[0]));
console.log('default home hero:', homeHeroOf(p));
const t = msgType('response', 9101)!;
const bytes = t.encode(t.fromObject({ ...homeHeroOf(p), heroes: owned })).finish();
console.log(`response9101 ${bytes.length} B`);
// the saved choice wins when valid, falls back when not
const h = owned.at(-1)!;
(p as { homeHero?: unknown }).homeHero = { heroId: h.heroId, skinId: h.skins.at(-1)!.skinId };
console.log('saved valid ->', homeHeroOf(p));
(p as { homeHero?: unknown }).homeHero = { heroId: h.heroId, skinId: 999 };
console.log('saved invalid ->', homeHeroOf(p));

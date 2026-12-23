// Draft pools: three heroes of each of four colours (the client shows them as four columns of three, one colour each), every colour
// and every released hero comes up, both sides can always field four different colours, 9 gear and 5 items, nothing twice.
//   npx tsx tools/test_peak_colors.ts
const { makePool } = await import('../src/peak.ts');
const { table } = await import('../src/cfg.ts');
let ok = true;
const check = (what: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${what}`); ok &&= cond; };
const color = (h: number) => Number(table('Cfg_Hero_Json')[h]?.heroType);
const N = 5000, left = new Map<number, number>(), seen = new Set<number>();
let bad = 0, sizes = 0, twice = 0;
for (let i = 0; i < N; i++) {
  const pool = makePool(Math.random), heroes = pool.filter((id) => table('Cfg_Hero_Json')[id]);
  const n = new Map<number, number>();
  for (const h of heroes) { n.set(color(h), (n.get(color(h)) ?? 0) + 1); seen.add(h); }
  if (n.size !== 4 || [...n.values()].some((x) => x !== 3)) bad++;
  if (heroes.length !== 12 || pool.length !== 26) sizes++;
  if (new Set(pool).size !== pool.length) twice++;
  for (const c of [1, 2, 3, 4, 5]) if (!n.has(c)) left.set(c, (left.get(c) ?? 0) + 1);
}
check(`${N} pools: 3 heroes of each of 4 colours (${bad} wrong)`, bad === 0);
check(`12 heroes + 14 other cards (${sizes} wrong), nothing twice (${twice} wrong)`, sizes === 0 && twice === 0);
check(`every colour sits out about as often: ${[1, 2, 3, 4, 5].map((c) => left.get(c) ?? 0)}`, [1, 2, 3, 4, 5].every((c) => Math.abs((left.get(c) ?? 0) - N / 5) < N / 25));
check(`${seen.size} different heroes came up`, seen.size >= 45);
const a = () => { let x = 5; return () => (x = (x * 16807) % 2147483647) / 2147483647; };
check('the same seed gives the same pool', String(makePool(a())) === String(makePool(a())));
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);

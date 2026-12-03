// Summon banners: the standard pool always plus one banner per rotating type a week (featured hero; the featured-gear banners
// have no Cfg_Draw tables in any build and are not offered, shop.ts activePools), no two weeks alike in a row.
import { activePools } from '../src/shop.ts';
const ids = () => activePools().map((x) => Number(x.row.id)).sort((a, b) => a - b);
const now = Date.now;
const weeks: number[][] = [];
for (let w = 0; w < 3; w++) {
  const t = Date.UTC(2026, 10, 30) + w * 7 * 86400_000 + 3600_000;
  Date.now = () => t;
  weeks.push(ids());
}
Date.now = now;
console.log(weeks.map((w) => w.join(',')).join(' | '));
const ok = weeks.every((w) => w.includes(27) && w.includes(2) && w.length === 3) && weeks[0].join() !== weeks[1].join();
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);

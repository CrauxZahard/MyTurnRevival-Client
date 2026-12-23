// Sign-in week 1 day 2 gives "Star Pick: Silver Hero" (choice box 120628, Cfg_SelectAward 101): the claim carries the picked
// option (the client's picker sends the option row id); the picked hero card is given, never the box, and a claim without a
// valid pick is refused (the day stays claimable). A box given before the fix is taken back once and the day reopens.
import { getOrCreatePlayer } from '../src/players.ts';
import { claim, repairSignInBoxes } from '../src/signin.ts';
const BOX = 120628, ROW = 101002, CARD = 120213; // option row 101002 = Silver hero card 120213
const yesterday = new Date(Date.now() - 86400_000).toISOString().slice(0, 10);
const mk = (name: string) => {
  const p = getOrCreatePlayer(980001 + Math.floor(Math.random() * 10000), { uuid: 't', deviceUuid: 't', nickname: name });
  (p as any).signIn = { section: 1, day: 1, last: yesterday }; // day 1 done yesterday: today is day 2
  p.items = p.items.filter((i) => i.itemid !== BOX && i.itemid !== CARD);
  return p;
};
const have = (p: any, id: number) => p.items.find((i: any) => i.itemid === id)?.itemnum ?? 0;
let ok = true;
const check = (name: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${name}`); ok &&= cond; };

const a = mk('pick');
check('claim without a pick is refused', claim(a, 0, 0) === null && (a as any).signIn.day === 1);
check('claim with an invalid pick is refused', claim(a, 0, 999999) === null);
const got = claim(a, 0, ROW);
check(`claim with a pick gives the card (card ${have(a, CARD)}, box ${have(a, BOX)})`, !!got && have(a, CARD) >= 1 && have(a, BOX) === 0
  && (a as any).signIn.day === 2);

const b = mk('repair');
Object.assign((b as any).signIn, { day: 2, last: new Date().toISOString().slice(0, 10) });
b.items.push({ itemid: BOX, itemnum: 1 });
repairSignInBoxes(b);
check(`repair takes the box back and reopens day 2 (box ${have(b, BOX)}, signIn ${JSON.stringify((b as any).signIn)})`,
  have(b, BOX) === 0 && (b as any).signIn.day === 1 && (b as any).signIn.last === '');
check('reclaiming day 2 with a pick works', !!claim(b, 0, ROW) && have(b, CARD) >= 1);
repairSignInBoxes(b);
check('repair runs once', (b as any).signIn.day === 2);

console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);

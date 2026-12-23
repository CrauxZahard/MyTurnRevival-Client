// One-time repair (2026-12-14): rewards from guild chests claimed more than once. Before the fix in guild.ts a player could claim
// last week's and this week's chest in turns without limit; two players did (live event log, every claim after the first of
// each chest and period: 1000006 2,725 times, 1000017 909 times). At their next login this takes those rewards back:
// currencies down to 0 at most (what was already spent stays spent; the shortfall is logged and kept in the save), each extra
// cosmetic out of the bag and off wherever it was in use (portrait / avatar frame, hero skin and its portrait, emote and chat slots).
import { table, globalInts } from './cfg.ts';
import type { PlayerRecord } from './players.ts';
import { portraitOf } from './portraits.ts';
import { pstatsOf } from './pstats.ts';
import { ITEM_CRYSTAL } from './economy.ts';
const ITEM_GOLD = 120600; // players.ts (not imported from there: players.ts imports this file's caller)
import { log } from './log.ts';
import { n } from './util.ts';

/** userId -> item id -> amount the repeated claims gave (the live event log, type "guild"). */
const EXTRA: Record<string, Record<string, number>> = {"1000006":{"120110":1,"120111":1,"120301":1,"120302":1,"120307":1,"120308":1,"120309":1,"120310":1,"120311":1,"120312":1,"120313":1,"120314":1,"120317":1,"120318":1,"120319":1,"120321":1,"120322":1,"120323":1,"120324":1,"120325":1,"120327":1,"120329":1,"120330":1,"120331":1,"120332":1,"120333":1,"120334":1,"120336":1,"120337":1,"120338":1,"120340":1,"120343":1,"120344":1,"120345":1,"120346":1,"120347":1,"120348":1,"120349":1,"120350":1,"120351":1,"120352":1,"120353":1,"120357":1,"120358":1,"120359":1,"120361":1,"120365":1,"120366":1,"120369":1,"120374":1,"120378":1,"120379":1,"120383":1,"120384":1,"120388":1,"120389":1,"120393":1,"120600":4087500,"120601":81750,"120608":2725,"120632":1,"120637":13625,"121009":1,"121010":1,"121011":1,"121108":1,"121109":1,"121111":1,"121112":1,"125001":1,"125002":1,"125004":1,"125005":1,"125009":1,"125010":1,"125015":1,"125021":1,"125022":1,"125023":1,"125024":1,"125025":1,"125026":1,"125027":1,"125031":1,"125032":1,"125033":1,"125034":1,"125035":1,"125036":1,"125039":1,"125040":1,"125044":1,"125045":1,"125049":1,"125050":1,"125051":1,"125052":1,"125053":1,"125054":1,"125057":1,"125058":1,"125059":1,"125060":1,"125061":1,"125062":1,"125063":1,"125064":1,"125065":1,"125066":1,"125070":1,"125071":1,"125074":1,"125081":1,"125082":1,"125083":1,"125084":1,"125085":1,"125088":1,"125089":1,"125092":1,"125093":1,"125098":1,"125099":1,"125100":1,"125109":1,"125113":1,"125114":1,"125119":1,"125121":1,"125122":1,"125123":1,"125124":1,"125125":1,"125128":1,"125129":1,"125130":1,"125131":1,"125132":1,"125133":1,"125137":1,"125138":1,"125139":1,"125140":1,"125141":1,"125142":1,"125143":1,"125144":1,"125146":1,"125147":1,"125148":1,"125149":1,"125150":1,"125151":1,"125152":1,"125153":1,"125154":1,"125155":1,"125156":1,"125158":1,"125159":1,"125160":1,"125167":1,"125194":1,"126093":1,"126095":1,"126097":1,"126099":1,"126100":1,"126101":1,"126102":1,"126103":1,"126104":1,"126105":1,"126106":1,"126108":1,"126110":1,"126111":1,"126112":1,"126113":1,"126114":1,"126115":1,"126116":1,"126117":1,"126118":1,"126119":1,"126121":1,"126122":1,"126123":1,"126124":1,"126125":1,"126126":1,"126127":1,"126128":1,"126129":1,"126130":1,"126132":1,"126133":1,"126134":1,"126136":1},"1000017":{"120109":1,"120110":1,"120111":1,"120112":1,"120318":1,"120324":1,"120330":1,"120334":1,"120340":1,"120347":1,"120350":1,"120359":1,"120365":1,"120366":1,"120367":1,"120368":1,"120374":1,"120384":1,"120389":1,"120390":1,"120393":1,"120600":1363500,"120601":27270,"120608":909,"120632":3,"120637":4545,"121009":1,"121011":1,"121108":1,"121109":1,"121110":1,"121111":1,"125003":1,"125025":1,"125034":1,"125039":1,"125045":1,"125057":1,"125060":1,"125080":1,"125081":1,"125083":1,"125084":1,"125100":1,"125108":1,"125113":1,"125129":1,"125142":1,"125144":1,"125151":1,"125155":1,"125157":1,"125192":1,"125193":1,"126094":1,"126097":1,"126099":1,"126100":1,"126101":1,"126104":1,"126107":1,"126108":1,"126118":1,"126119":1,"126123":1,"126125":1,"126126":1,"126127":1,"126128":1,"126129":1,"126132":1,"126135":1,"126136":1}};

type Repaired = PlayerRecord & { guildChestRepair?: { at: number; short: Record<string, number>; bagCleaned?: boolean }; myCollects?: number[] };
const have = (p: PlayerRecord, id: number) => p.items.find((i) => i.itemid === id)?.itemnum ?? 0;
/** Takes up to num; returns how many were not there any more (spent). */
function take(p: PlayerRecord, id: number, num: number): number {
  const it = p.items.find((i) => i.itemid === id);
  const got = Math.min(num, Math.max(0, it?.itemnum ?? 0));
  if (it) it.itemnum -= got;
  return num - got;
}

/** Returns true when it changed the save (the login handler saves it). */
export function repairGuildChestClaims(p: PlayerRecord): boolean {
  const r = p as Repaired;
  const extra = EXTRA[String(p.userId)];
  if (!extra) return false;
  // Items taken back down to 0 stayed in the bag as 0-count entries, and the client lists a portrait, frame or other cosmetic
  // whenever its entry is there (live report 2026-12-14: 1000017 still saw the Mini portraits under Change portrait). Drop them,
  // as shop.ts / signin.ts do; also for a player the first version already repaired.
  const dropEmpty = () => { p.items = p.items.filter((i) => i.itemnum > 0); }; // the skins' portraits went to 0 too
  if (r.guildChestRepair) {
    if (r.guildChestRepair.bagCleaned) return false;
    dropEmpty();
    r.guildChestRepair.bagCleaned = true;
    log.info(`user ${p.userId}: emptied guild chest rewards dropped from the bag`);
    return true;
  }
  const items = table('Cfg_Item_Json');
  const short: Record<string, number> = {};
  for (const [k, num] of Object.entries(extra)) {
    const id = Number(k);
    if (n(items[id]?.itemType) === 8) { // a skin: off the hero too, with the portrait it brought (awards.ts grant)
      const skin = n(items[id]!.para1);
      const hero = n(table('Cfg_HeroSkin_Json')[skin]?.heroId);
      const role = p.roles.find((x) => x.rolecfgid === hero);
      if (role && skin && skin !== hero * 10) {
        role.skins = (role.skins ?? []).filter((s) => s !== skin);
        if (role.skin === skin) role.skin = hero * 10;
      }
      const portrait = portraitOf(skin);
      if (portrait) take(p, portrait, 1);
    }
    const left = take(p, id, num);
    if (left) short[k] = left;
  }
  // what is not owned any more comes off: avatar "<portrait>_<frame>" (collects.ts 1607), emote / chat slots (1613)
  const [portrait, frame] = String(p.avatar || '').split('_').map(Number);
  const okPortrait = portrait && have(p, portrait) > 0 ? portrait : globalInts('defaultPlayerIcon')[0] || 126085;
  const okFrame = frame && have(p, frame) > 0 ? frame : 0;
  p.avatar = `${okPortrait}_${okFrame}`;
  if (r.myCollects) r.myCollects = r.myCollects.filter((id) => have(p, id) > 0);
  // Profile > Career "earned" totals
  const st = pstatsOf(p);
  st.gold = Math.max(0, st.gold - (extra[String(ITEM_GOLD)] ?? 0));
  st.crystals = Math.max(0, st.crystals - (extra[String(ITEM_CRYSTAL)] ?? 0));
  dropEmpty();
  r.guildChestRepair = { at: Date.now(), short, bagCleaned: true };
  log.info(`user ${p.userId}: repeated guild chest rewards taken back (${Object.keys(extra).length} item kinds); already spent: ${JSON.stringify(short)}`);
  return true;
}

/** Tests only. */
export const extraForTest = EXTRA;

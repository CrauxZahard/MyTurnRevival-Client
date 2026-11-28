// Home character (revival feature, not in any original build): a hero painting on the lobby whose hero and skin the player
// picks. Client side: content/lua/HomeHero.lua (Lua runs in the 2.1 client through tolua; no C# changes).
//
// The client's C# message table has no such messages, so they use revival-only ids (9100-9199 reserved for Lua-side
// features). The C# dispatcher hands every frame to Lua (ProtoDispatcher.OnDispatch -> _LuaReceive -> Net:ProcessMsg) and
// skips its own handler lookup for unknown ids; HomeHero.lua registers the same schema below with lua-protobuf's protoc.
//   9101 {}                -> {heroId, skinId, heroes[{heroId, nameKey, skins[{skinId, nameKey, tex}]}]}
//                              the current choice plus every owned hero with its owned skins (the picker's data)
//   9102 {heroId, skinId}  -> {heroId, skinId, ok}  save; refused (ok 0, old values) unless the hero is owned and the skin
//                              is owned by that hero or is its base skin (<heroId>0)
// Stored as PlayerRecord.homeHero = {heroId, skinId}. Unset (or no longer valid) = the hero in the first slot of the
// player's deck in use, wearing its current skin.
import fs from 'node:fs';
import path from 'node:path';
import protobuf from 'protobufjs';
import { on } from './game.ts';
import { root } from './proto.ts';
import { table } from './cfg.ts';
import { config } from './config.ts';
import { loadPlayer, savePlayer, type PlayerRecord } from './players.ts';

export const HOME_HERO_PROTO = `syntax = "proto3";
package Protocol;
message HomeHeroSkin { int32 skinId = 1; string nameKey = 2; string tex = 3; }
message HomeHeroOwned { int32 heroId = 1; string nameKey = 2; repeated HomeHeroSkin skins = 3; }
message request9101 { int32 reserved = 1; }
message response9101 { int32 heroId = 1; int32 skinId = 2; repeated HomeHeroOwned heroes = 3; }
message request9102 { int32 heroId = 1; int32 skinId = 2; }
message response9102 { int32 heroId = 1; int32 skinId = 2; int32 ok = 3; }
`;
protobuf.parse(HOME_HERO_PROTO, root, { keepCase: true });
root.resolveAll();

type HomeHero = { heroId: number; skinId: number };
type WithHome = PlayerRecord & { homeHero?: HomeHero };

/** Full painting texture of a skin: Cfg_HeroSkin.uiem without the sprite index (the whole 1024x1024 texture). */
const texOf = (skinId: number) => String(table('Cfg_HeroSkin_Json')[skinId]?.uiem ?? '').split('|')[0];

/** Skins whose painting bundle is not on the CDN (some CharL bundles were never recovered) are left out. */
const bundleDir = path.resolve(config.cdnRoot, 'Assetbundles', 'Android');
const hasCdn = fs.existsSync(bundleDir);
const available = (tex: string) =>
  !!tex && (!hasCdn || fs.existsSync(path.join(bundleDir, tex.toLowerCase().replace(/\.png$/, '.bundle'))));

export function ownedHeroes(p: PlayerRecord) {
  const skins = table('Cfg_HeroSkin_Json');
  const heroes = table('Cfg_Hero_Json');
  return p.roles
    .filter((r) => heroes[r.rolecfgid])
    .map((r) => {
      const ids = [...new Set([r.rolecfgid * 10, ...(r.skins ?? [])])]
        // isActive 0: hidden placeholder rows (content/cfg_patches/Cfg_HeroSkin_Json.json) that only borrow H001's art
        .filter((id) => Number(skins[id]?.heroId) === r.rolecfgid && Number(skins[id].isActive) !== 0 && available(texOf(id)))
        .sort((a, b) => (Number(skins[a].order) || 0) - (Number(skins[b].order) || 0) || a - b);
      return {
        heroId: r.rolecfgid,
        nameKey: String(heroes[r.rolecfgid].hero_name_language ?? ''),
        skins: ids.map((id) => ({ skinId: id, nameKey: String(skins[id].skinName_language ?? ''), tex: texOf(id) })),
      };
    })
    .filter((h) => h.skins.length);
}

function valid(p: PlayerRecord, h: HomeHero | undefined): h is HomeHero {
  if (!h) return false;
  return ownedHeroes(p).some((o) => o.heroId === h.heroId && o.skins.some((s) => s.skinId === h.skinId));
}

/** The saved choice, or the first hero of the deck in use (its current skin), or the first owned hero. */
export function homeHeroOf(p: PlayerRecord): HomeHero {
  const saved = (p as WithHome).homeHero;
  if (valid(p, saved)) return saved;
  const owned = ownedHeroes(p);
  const deck = p.lineups.find((l) => l.used) ?? p.lineups[0];
  const first = p.roles.find((r) => r.roleuid === deck?.members?.[0]?.roleuid);
  for (const r of [first, ...p.roles]) {
    const o = r && owned.find((x) => x.heroId === r.rolecfgid);
    if (o) return { heroId: o.heroId, skinId: o.skins.some((s) => s.skinId === r.skin) ? r.skin : o.skins[0].skinId };
  }
  return { heroId: 0, skinId: 0 };
}

export function registerHomeHero() {
  on(9101, (s, _req, hdr) => {
    const p = loadPlayer(s.userId);
    if (!p) return s.send(9101, { heroId: 0, skinId: 0, heroes: [] }, { uid: hdr.uid });
    s.send(9101, { ...homeHeroOf(p), heroes: ownedHeroes(p) }, { uid: hdr.uid });
  });

  on(9102, (s, req, hdr) => {
    const p = loadPlayer(s.userId) as WithHome | null;
    const want = { heroId: Number((req as Partial<HomeHero>).heroId) || 0, skinId: Number((req as Partial<HomeHero>).skinId) || 0 };
    // errcode stays 0 (a non-zero one makes the client show an error toast); the reply says whether it was taken
    if (!p || !valid(p, want)) return s.send(9102, { ...(p ? homeHeroOf(p) : { heroId: 0, skinId: 0 }), ok: 0 }, { uid: hdr.uid });
    p.homeHero = want;
    savePlayer(p);
    s.send(9102, { ...want, ok: 1 }, { uid: hdr.uid });
  });
}

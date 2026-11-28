"""Small, documented arm64 byte patches for libil2cpp.so and libunity.so (2.1 client, arm64-v8a).

Every patch names the method, its RVA (from Il2CppDumper, work/il2cpp_2.1/script.json), the exact original bytes it expects, and
the replacement. The build refuses to patch if the original bytes don't match, so a different libil2cpp.so cannot be patched
by accident. Add new patches here, never ad hoc.
"""
import struct

from elftools.elf.elffile import ELFFile

RET = bytes.fromhex('c0035fd6')          # ret
MOV_W0_0 = bytes.fromhex('00008052')     # mov w0, #0
MOV_W0_1 = bytes.fromhex('20008052')     # mov w0, #1

PATCHES = [
    {
        'name': 'UISettingsLayer.Init: BtnSkipTutorial.SetActive(TutorialModel.IsTutorialLevel())',
        'why': 'The 2.1 client always hid Settings > Skip tutorial (SetActive(false)); it is shown again while the player is in the '
               'tutorial. It sends request2203, which the server answers with every tutorial reward and the normal starting deck '
               '(server/src/tutorial.ts). Code: adrp/ldr/ldr Singleton<TutorialModel>.Ref method (copied from 0xF21534, same '
               'page); bl Ref; bl IsTutorialLevel; and w1,w0,#1; ldr x0,[x19,#0x90]; mov x2,xzr; bl GameObject.SetActive '
               '(replaces the null check and SetActive(false), 9 instructions).',
        'rva': 0xF21444,
        'orig': bytes.fromhex('20010036744a40f9740000b5e0031faa6220f397e00314aae1031f2ae2031faad31b1d94'),
        'new': bytes.fromhex('883401f0087542f9000140f978ef3d942805039401000012604a40f9e2031faad31b1d94'),
    },
    {
        'name': 'Game.Model.ShopModel.ParseCollectingItem: price item = 120600 + buyType',
        'why': 'The shop’s limited-time Appearance offers (Cfg_Discount discountType 3) took their price currency from buyType as '
               '"2 = Crystals, anything else = Gold", so a skin could not be sold for Fantasy Plumes. Now the price item is 120600 + '
               'buyType (0 Gold, 1 Crystals, 7 Fantasy Plumes); content/cfg_patches/Cfg_Discount_Json.json sets the offers’ buyType '
               'to match and server/src/shop.ts charges the same item. Code: mov w9,#0xd718; movk w9,#1,lsl#16; add w0,w9,w8; nop '
               '(replaces cmp w8,#2; mov w8,#0xd718; movk w8,#1,lsl#16; cinc w0,w8,eq; w8 = cfg.buyType).',
        'rva': 0x107CC4C,
        'orig': bytes.fromhex('1f09007108e39a522800a0720015881a'),
        'new': bytes.fromhex('09e39a522900a0722001080b1f2003d5'),
    },
    {
        'name': 'Game.Model.CardModel.HeroCard.<ResetSkins>b__15_0: unowned skins Locked (4) instead of Hide (5)',
        'why': 'ParseHeroCard resets every skin before marking the owned ones (Role.skins): the base skin to Activated, all others to '
               'Hide, which overrode the Skin.ctor patch. Now the others become Locked, so they show (view only). Code: mov w9,#4 '
               '(was mov w9,#5; csel picks it for non-base skins).',
        'rva': 0x111619C,
        'orig': bytes.fromhex('a9008052'),
        'new': bytes.fromhex('89008052'),
    },
    {
        'name': 'Game.UI.Logic.UISkinOverviewLayer.GenerateDataSet: list skins with status 1-4 (was 1-2)',
        'why': 'The hero’s skin list only took skins in use or owned (status 1-2), so with unowned skins now Locked (4, see the '
               'Skin.ctor patch) they still did not show. Now everything but Hide (5) is listed; a locked one only shows its tip. '
               'Code: cmp w8,#3 (was cmp w8,#1; w8 = status - 1).',
        'rva': 0xFC94E0,
        'orig': bytes.fromhex('1f050071'),
        'new': bytes.fromhex('1f0d0071'),
    },
    {
        'name': 'Game.Model.SkinModel.Skin.ctor: status Locked (4) instead of Hide (5)',
        'why': 'Every skin starts hidden and only the owned ones (Role.skins) become visible, so the Collection and the hero’s skin '
               'menu never showed skins a player does not have. Unowned skins now show as locked: visible, not equippable. They are '
               'bought in the shop only (server/src/collects.ts refuses request1611 for skins). Code: mov w8,#4 (was mov w8,#5).',
        'rva': 0x1082D88,
        'orig': bytes.fromhex('a8008052'),
        'new': bytes.fromhex('88008052'),
    },
    {
        'name': 'UnityEngine.Screen.get_safeArea -> Rect(0, 0, Screen.width, Screen.height)',
        'why': 'Tools.UIResolutionAdapt shrinks the UI to the safe area and mirrors the margin, so on phones with a camera '
               'cut-out (and with Android 15 edge-to-edge, target 35) the game showed dark bars on both sides. The whole '
               'screen is used instead. Code: stp; bl get_width; str w0,[sp,#16]; bl get_height; scvtf s3,w0; ldr s2,'
               '[sp,#16]; scvtf s2,s2; movi d0,#0; movi d1,#0; ldp; ret (fits the 44-byte original exactly).',
        'rva': 0x1DFE744,
        'orig': bytes.fromhex('ff8300d1fd7b01a9fd430091e0030091ff7f00a906000094e007402de20f412dfd7b41a9ff830091c0035fd6'),
        'new': bytes.fromhex('fd7bbea965feff97e01300b979feff970300221ee21340bd42d8215e00e4002f01e4002ffd7bc2a8c0035fd6'),
    },
    {
        'name': 'Game.UI.Logic.MainScene.InitBugly -> return',
        'why': 'Tencent Bugly crash reporting (BuglyAgent.InitWithAppId) would send crash data to Tencent; its Java code is removed '
               'from the APK (client/build.py strip_sdks).',
        'rva': 0xEA1364,
        'orig': bytes.fromhex('f30f1ef8'),  # str x19, [sp, #-0x20]!
        'new': RET,
    },
    {
        'name': 'Game.SysPlatform.IsUsingSDK -> false',
        'why': 'Feiyu SDK login servers are dead; with the SDK off the client uses its built-in device-UUID login path.',
        'rva': 0xFE3520,
        'orig': bytes.fromhex('f30f1ef8fd7b01a9fd430091'),  # str x19,[sp,#-0x20]! ; stp x29,x30,[sp,#0x10] ; add x29,sp,#0x10
        'new': MOV_W0_0 + RET,
    },
    {
        'name': 'Game.SDK.SDKFeiyu.DoPay: always build the order and call FYCombine doPay (ignore IsUsingSDK)',
        'why': 'With IsUsingSDK patched to false (login), DoPay returned before building the order, so purchases never left the '
               'client. The Java doPay is redirected to RevivalPay (client/smali), which pays with crystals on our server.',
        'rva': 0xFE485C,
        'orig': bytes.fromhex('40340036'),  # tbz w0, #0, 0xfe4ee4   (skip when not using the SDK)
        'new': bytes.fromhex('1f2003d5'),   # nop
    },
    {
        'name': 'Game.Manager.Net.CheckDownloadMgr.CheckObb -> false (no OBB needed)',
        'why': 'Skip the monolithic main_<pkg>_<ver>_<svn>_Android.zip base pack; every bundle comes through the per-file '
               'hot-update list (updateFiles) from resUrl instead, which is incremental and MD5-checked.',
        'rva': 0x117BF60,
        'orig': bytes.fromhex('ff0301d1f65701a9f44f02a9'),  # sub sp,sp,#0x40 ; stp x22,x21,[sp,#0x10] ; stp x20,x19,[sp,#0x20]
        'new': MOV_W0_0 + RET,
    },
    {
        'name': 'Game.UI.Logic.LoginLayer.CheckName -> true',
        'why': 'Non-SDK login reads a dev username field (only visible to whitelisted/debug builds) and rejects empty names. '
               'Accepting it lets players log in as a guest: the server identifies them by loginWeb.phoneUuid.',
        'rva': 0xFA1C74,
        'orig': bytes.fromhex('f44fbea9fd7b01a9fd430091'),  # stp x20,x19,[sp,#-0x20]! ; stp x29,x30,[sp,#0x10] ; add x29,sp,#0x10
        'new': MOV_W0_1 + RET,
    },
    {
        'name': 'Game.Manager.LoadConfigMgr.LoadAll: load configs sequentially (LoadCfg instead of LoadCfgAsync)',
        'why': 'LoadCfgAsync starts one Task per config table and each Task calls CfgMgr.Add -> Dictionary<string,CfgFileBase>.Add '
               'without a lock. Concurrent Adds corrupt the dictionary and silently lose tables (more cores = more losses); a lost '
               'Cfg_HeroSkin makes CardModel.HeroCard.InitSkin throw NRE while parsing response1002, so login never finishes. '
               'LoadCfgAsync blocks on Task.WaitAll anyway, so the sequential LoadCfg (same signature) only gives up parallel parsing.',
        'rva': 0x1177320,
        'orig': bytes.fromhex('89feff17'),  # b LoadConfigMgr.LoadCfgAsync (0x1176d44), tail call
        'new': bytes.fromhex('cdfdff17'),   # b LoadConfigMgr.LoadCfg      (0x1176a54)
    },
    {
        'name': 'Game.UI.Logic.CommonCardSimple.SetGray: tolerate missing TalentIcon',
        'why': 'UI prefabs come from CN 1.6, which predates the talent system: CommonCardSimple.TalentIcon (2.1 field, +0x80) is '
               'null, and SetGray throws NRE while the home scene preloads card widgets. If it is null, tint ImgCardRare (x20, '
               'already tinted with the same colour) again instead. See docs/LOG.md "UI field gap" for the general problem.',
        'rva': 0xF8B7DC,
        'orig': bytes.fromhex('e0031faa7f77f197'),  # mov x0, xzr ; bl ThrowNullReferenceException (0xbe95dc)
        'new': bytes.fromhex('f30314aa1f2003d5'),  # mov x19, x20 ; nop
    },
    {
        'name': 'Game.UI.UIMgr.GameSceneManager.EnableLog -> no-op (dev builds only)',
        'why': 'Release client switches Debug.unityLogger off, hiding all game logs. Keeping Unity\'s default (on) in dev '
               'builds makes `adb logcat -s Unity` show the game\'s own Debug.Log lines.',
        'rva': 0xEDEF40,
        'orig': bytes.fromhex('f30f1ef8fd7b01a9fd430091'),  # str x19,[sp,#-0x20]! ; stp x29,x30,[sp,#0x10] ; add x29,sp,#0x10
        'new': RET,
        'profiles': ['dev'],
    },
    {
        'name': 'Game.SDK.SDKFeiyu.DoUserCenter: call the Java bridge even with the SDK off',
        'why': 'Settings / login "User center" ended here (IsUsingSDK is patched to false). The Java side (FYCombine.bridgeCallFunc '
               '"doUserCenter") is redirected to client/smali/RevivalWeb.smali, which opens the website account page.',
        'rva': 0xFE5C84,
        'orig': bytes.fromhex('80150036'),  # tbz w0, #0, 0xfe5f34   (not using the SDK -> return)
        'new': bytes.fromhex('1f2003d5'),   # nop
    },
    {
        'name': 'Game.SDK.SDKFeiyu.ServiceShowService: call the Java bridge even with the SDK off',
        'why': '"Contact support" (login / settings) ended here. FYService.bridgeCallFunc "showService" is redirected to '
               'RevivalWeb.support (the website).',
        'rva': 0xFE6708,
        'orig': bytes.fromhex('40290036'),  # tbz w0, #0, 0xfe6c30   (not using the SDK -> return)
        'new': bytes.fromhex('1f2003d5'),   # nop
    },
    {
        'name': 'Game.UI.Logic.UIShopMagicLimbecItem.Init: price label = UI_Shop_UIActivityMagicLimbec_5 instead of the recharge price',
        'why': 'Glowspar is earned through the Limited Set, not bought (user decision 2026-11-26), but the shop tile showed the '
               'old price of Cfg_Recharge 12 ("2.99 US dollar"; GetRechargeAmountFormat always prints "<number> <currency>", so '
               'data alone cannot change it). The tile Price text is BuyInfoModel.ExtensionField, filled here from '
               'GetRechargeAmountText; this passes the _5 text instead (x22, looked up a few lines earlier; the key is used only '
               'here, as the unused SubTitle). content/cfg_patches Cfg_Language sets _5 to "Reward".',
        'rva': 0xFC66B0,
        'orig': bytes.fromhex('f70300aa'),  # mov x23, x0    (GetRechargeAmountText result -> extensionField)
        'new': bytes.fromhex('f70316aa'),   # mov x23, x22   (LanguageUI("UI_Shop_UIActivityMagicLimbec_5"))
    },
]


# libunity.so (Unity 2018.4.25f1, 2.1 client). Applied with apply(..., patches=LIBUNITY_PATCHES).
LIBUNITY_PATCHES = [
    {
        'name': 'UnityDefaultAllocator page table: 32 GB regions instead of 4 GB ("more that 16GB" crash)',
        'why': 'The allocator records every allocation in a radix table with only 5 top-level slots, keyed by address >> 32. '
               'A 6th distinct 4 GB region logs "Using memoryadresses from more that 16GB of memory" and then indexes slot -1 '
               '-> SIGSEGV in libunity (pc 0x346c90 via 0x6df5fc). On x86_64 emulators with ARM translation (47-bit address '
               'space, scudo + translator mappings) the heap spans 6+ such regions, so the game crashed at random, more often '
               'with more cores/RAM. Fix: key = address >> 35 and widen the level-1 index from 7 to 10 bits (bits 25-34), so '
               'every address bit is still covered exactly; level-1 table 0x81 -> 0x401 entries, its counter moved from +0x400 '
               'to +0x2000, sized free updated. Touches the three functions that use the table: lookup 0xa0d96c, register '
               '0xa0da38, unregister 0xa0dc90 (also checked: no other code indexes it).',
        'words': [
            (0xa0d96c, '28fc60d3', '28fc63d3'),  # lookup:     lsr  x8, x1, #0x20          -> #0x23
            (0xa0d9d4, '297c59d3', '298859d3'),  #             ubfx x9, x1, #0x19, #7      -> #0x19, #10
            (0xa0da50, '89fe60d3', '89fe63d3'),  # register:   lsr  x9, x20, #0x20         -> #0x23
            (0xa0db18, '20108052', '20808052'),  #             mov  w0, #0x81 (L1 entries) -> #0x401
            (0xa0db38, '1f0102f9', '1f0110f9'),  #             str  xzr, [x8, #0x400]      -> [x8, #0x2000]
            (0xa0db40, '957e59d3', '958a59d3'),  #             ubfx x21, x20, #0x19, #7    -> #0x19, #10
            (0xa0dc4c, '090144b9', '090160b9'),  #             ldr  w9, [x8, #0x400]       -> [x8, #0x2000]
            (0xa0dc5c, '090104b9', '090120b9'),  #             str  w9, [x8, #0x400]       -> [x8, #0x2000]
            (0xa0dca8, '89fe60d3', '89fe63d3'),  # unregister: lsr  x9, x20, #0x20         -> #0x23
            (0xa0dd6c, '967e59d3', '968a59d3'),  #             ubfx x22, x20, #0x19, #7    -> #0x19, #10
            (0xa0de6c, '090144b9', '090160b9'),  #             ldr  w9, [x8, #0x400]       -> [x8, #0x2000]
            (0xa0de74, '090104b9', '090120b9'),  #             str  w9, [x8, #0x400]       -> [x8, #0x2000]
            (0xa0de80, '01818052', '01018452'),  #             mov  w1, #0x408 (free size) -> #0x2008
        ],
    },
]


def _va2off(path, va):
    with open(path, 'rb') as f:
        for seg in ELFFile(f).iter_segments():
            if seg['p_type'] == 'PT_LOAD' and seg['p_vaddr'] <= va < seg['p_vaddr'] + seg['p_filesz']:
                return va - seg['p_vaddr'] + seg['p_offset']
    raise ValueError(f'VA {va:#x} not in a PT_LOAD segment')


def apply(so_path, profile='release', patches=PATCHES):
    data = bytearray(open(so_path, 'rb').read())
    for p in patches:
        if 'profiles' in p and profile not in p['profiles']:
            continue
        if 'words' in p:
            _apply_words(so_path, data, p)
            continue
        off = _va2off(so_path, p['rva'])
        cur = bytes(data[off:off + len(p['orig'])])
        if cur[:len(p['new'])] == p['new']:
            print(f"already patched: {p['name']}")
            continue
        if cur != p['orig']:
            raise SystemExit(f"original bytes mismatch for {p['name']} at {p['rva']:#x}: {cur.hex()}")
        data[off:off + len(p['new'])] = p['new']
        print(f"patched: {p['name']}")
    open(so_path, 'wb').write(data)


def _apply_words(so_path, data, p):
    """Multi-site patch: every site must be original (-> patch all) or every site already patched."""
    sites = [(_va2off(so_path, rva), bytes.fromhex(o), bytes.fromhex(n)) for rva, o, n in p['words']]
    cur = [bytes(data[off:off + len(o)]) for off, o, _ in sites]
    if all(c == n for c, (_, _, n) in zip(cur, sites)):
        print(f"already patched: {p['name']}")
        return
    bad = [hex(rva) for (rva, _, _), c, (_, o, _) in zip(p['words'], cur, sites) if c != o]
    if bad:
        raise SystemExit(f"original bytes mismatch for {p['name']} at {', '.join(bad)}")
    for off, _, n in sites:
        data[off:off + len(n)] = n
    print(f"patched: {p['name']} ({len(sites)} sites)")

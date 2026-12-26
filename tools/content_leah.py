"""Config rows and texts of Leah (H058, hero 110058, silver, healer) -> content/cfg_patches and content/lang. Pictures: tools/make_leah.py.

  Ale (state 105801)      after playing a card the hero drinks one: 8 HP and 5 Energy, up to 3 held
  105830 House Ale        1 mana: heal an ally 1.5x, 1 Ale
  105840 Tray Bash        2 mana: 1.3x damage, Weaken
  105850 On the House     3 mana: 1 Ale to every ally, draw a card
  105820 Cheers! (EX)     allies who hold Ale gain Empower; heal every ally 1.5x, 1 Ale each
  talents                 105831 two Ales, 105841 the bash earns her an Ale, 105851 the round costs 2 but draws nothing

She is in the two summons that are always open (2 Star, 27 Cosmic: their rate texts are updated) and in the hero chests (drop groups 106-111).

    python tools/content_leah.py
"""
from __future__ import annotations

import json
import re

import content_xmas_event as patches
from content_xmas_event import LANG, LANGS, PATCH, Table

patches.NOTE = "Leah (tools/content_leah.py): "
HERO, LIKE = 110058, 110021                                             # the Chef: same rarity and role, the rows are shaped after hers
CARD, STONE, PORTRAIT_ITEM, PORTRAIT = 120258, 127258, 126958, 958
ALE, KEYWORD = 105801, 150038
HIT = "Assets/HotRes/Hero/Hero_Com_Hit_{0}/Hero_Com_Hit_{0}.prefab"
SND = "Assets/HotRes/Audio/Audio_BattleSound/Audio_BattleSound_Hit/Audio_BattleSound_Hit_{0}_Wav.wav"
CHAR = "Assets/HotRes/Char/Char_H058_S0/Char_H058_S0_X0_"
K = lambda s: f"<color=#fbc535>{s}</color>"
ALE_NAME = ("麦酒", "麥酒", "Ale", "エール", "Ale")
A = [K(x) for x in ALE_NAME]
WEAKEN = [K(x) for x in ("虚弱", "虛弱", "Weaken", "脱力", "Schwäche")]
EMPOWER = [K(x) for x in ("强化", "強化", "Empower", "強化", "Stärke")]

TEXT = {
    "itemName_H058": ("酒馆女仆", "酒館女僕", "Tavern Maid", "酒場のメイド", "Schankmaid"),
    "itemDesc_H058": ("莉雅是一位用麦酒为全队持续恢复生命与能量的治疗英雄。", "莉雅是一位用麥酒為全隊持續恢復生命與能量的治療英雄。",
                      "Leah is a healer hero who serves Ale to keep the whole team's HP and Energy up.",
                      "リアは、エールを振る舞って味方全体のHPとエネルギーを支えるヒーラーヒーロー。",
                      "Leah ist eine Heilerin, die mit Ale die HP und Energie des ganzen Teams auffrischt."),
    "itemName_portrait_H058": ("酒馆女仆头像", "酒館女僕頭像", "Tavern Maid Portrait", "酒場のメイド", "Porträt: Schankmaid"),
    "itemDesc_portrait_H058": ("莉雅的头像。", "莉雅的頭像。", "A portrait of Leah.", "リアのアイコン。", "Ein Porträt von Leah."),
    "heroBirth_H058": ("{m}月{d}日",) * 2 + ("{m}/{d}", "{m}月{d}日", "{d}.{m}."),
    "heroAligment_H058": ("守序·善", "守序·善", "Lawful Good", "秩序・善", "Rechtschaffen Gut"),
    "skinName_H058_S0_X0": ("经典", "經典", "Classic", "クラシック", "Klassisch"),
    "skinTips_H058_S0_X0": ("万象酒馆的制服，丝带每天早上都重新系过。\n围裙上没有一滴酒渍，这是她的骄傲。", "萬象酒館的制服，絲帶每天早上都重新繫過。\n圍裙上沒有一滴酒漬，這是她的驕傲。",
                            "The uniform of the Cosmic Tavern, its ribbons tied afresh every morning.\nNot one drop of ale on the apron: she is proud of that.",
                            "万象酒場の制服。リボンは毎朝結び直している。\nエプロンに染みひとつないのが、彼女の誇り。",
                            "Die Uniform der Kosmischen Taverne, die Schleifen jeden Morgen neu gebunden.\nKein Tropfen Ale auf der Schürze: Darauf ist sie stolz."),
    "story_H058": ("　　万象酒馆全年无休的女仆，曾在万书馆工作。洗牌、收桌、端酒，再忙也不会忘记任何一位客人的口味。有人在店里闹事？她手里的托盘可不只是用来端酒的。",
                   "　　萬象酒館全年無休的女僕，曾在萬書館工作。洗牌、收桌、端酒，再忙也不會忘記任何一位客人的口味。有人在店裡鬧事？她手裡的托盤可不只是用來端酒的。",
                   "　　The maid of the Cosmic Tavern, who never takes a day off. She once worked at the Wonder Library. She shuffles the decks, clears the tables and serves the drinks, and however busy it gets she remembers what every guest likes. Trouble in the tavern? That tray is good for more than carrying mugs.",
                   "　　年中無休で働く万象酒場のメイド。以前は万書館に勤めていた。カードを切り、テーブルを片付け、お酒を運び、どんなに忙しくてもお客様の好みは決して忘れない。店で暴れる人がいたら？あのトレイの使い道は、お酒を運ぶだけではない。",
                   "　　Die Schankmaid der Kosmischen Taverne nimmt sich nie einen Tag frei. Früher arbeitete sie in der Wunderbibliothek. Sie mischt die Karten, räumt die Tische ab und bringt die Getränke, und so voll es auch wird, sie weiß, was jeder Gast gern trinkt. Ärger in der Taverne? Ihr Tablett taugt nicht nur zum Servieren."),
    "skillName_H058EX": ("干杯！", "乾杯！", "Cheers!", "乾杯！", "Prost!"),
    "skillDesc_H058EX": tuple(s.format(a=a, e=e, **{"n": "{0}"}) for s, a, e in zip((
        "持有{a}的友方获得{e}\n为全体友方回复 {n} 生命\n并给予 1 层{a}", "持有{a}的友方獲得{e}\n為全體友方回復 {n} 生命\n並給予 1 層{a}",
        "Allies with {a} gain {e}\nHeal all allies for {n} HP\nand give each 1 {a}", "{a}を持つ味方に{e}を付与\n味方全体のHPを {n} 回復し\n{a}を1つ付与",
        "Verbündete mit {a} erhalten {e}\nHeile alle Verbündeten um {n} HP\nund gib jedem 1 {a}"), A, EMPOWER)),
    "skillName_H058C1": ("招牌麦酒", "招牌麥酒", "House Ale", "自慢のエール", "Hausbräu"),
    "skillDesc_H058C1": tuple(s.format(a=a, n="{0}") for s, a in zip((
        "为一名友方回复 {n} 生命\n并给予 1 层{a}", "為一名友方回復 {n} 生命\n並給予 1 層{a}", "Heal an ally for {n} HP\nand give them 1 {a}",
        "味方1体のHPを {n} 回復し\n{a}を1つ付与", "Heile einen Verbündeten um {n} HP\nund gib ihm 1 {a}"), A)),
    "skillName_H058C2": ("托盘重击", "托盤重擊", "Tray Bash", "トレイアタック", "Tablettschlag"),
    "skillDesc_H058C2": tuple(s.format(w=w, n="{0}") for s, w in zip((
        "造成 {n} 伤害\n并使目标{w}", "造成 {n} 傷害\n並使目標{w}", "Deal {n} damage\nand apply {w}", "{n} ダメージを与え\n{w}を付与", "Verursache {n} Schaden\nund wirke {w}"), WEAKEN)),
    "skillName_H058C3": ("本店请客", "本店請客", "On the House", "店のおごり", "Aufs Haus"),
    "skillDesc_H058C3": tuple(s.format(a=a) for s, a in zip((
        "给予全体友方 1 层{a}\n抽 1 张牌", "給予全體友方 1 層{a}\n抽 1 張牌", "Give all allies 1 {a}\nDraw 1 card", "味方全体に{a}を1つ付与\nカードを1枚引く",
        "Gib allen Verbündeten 1 {a}\nZiehe 1 Karte"), A)),
    "skillDesc_H058C1T": tuple(s.format(a=a, n="{0}") for s, a in zip((
        "为一名友方回复 {n} 生命\n并给予 2 层{a}", "為一名友方回復 {n} 生命\n並給予 2 層{a}", "Heal an ally for {n} HP\nand give them 2 {a}",
        "味方1体のHPを {n} 回復し\n{a}を2つ付与", "Heile einen Verbündeten um {n} HP\nund gib ihm 2 {a}"), A)),
    "skillDesc_H058C2T": tuple(s.format(a=a, w=w, n="{0}") for s, a, w in zip((
        "造成 {n} 伤害\n并使目标{w}\n自身获得 1 层{a}", "造成 {n} 傷害\n並使目標{w}\n自身獲得 1 層{a}", "Deal {n} damage\nand apply {w}\nGain 1 {a}",
        "{n} ダメージを与え\n{w}を付与\n自身に{a}を1つ付与", "Verursache {n} Schaden\nund wirke {w}\nErhalte 1 {a}"), A, WEAKEN)),
    "skillDesc_H058C3T": tuple(s.format(a=a) for s, a in zip((
        "给予全体友方 1 层{a}", "給予全體友方 1 層{a}", "Give all allies 1 {a}", "味方全体に{a}を1つ付与", "Gib allen Verbündeten 1 {a}"), A)),
    f"skillState_name_{ALE}": ALE_NAME,
    f"skillState_desc_{ALE}": ("使用卡牌后喝掉 1 层：回复 8 生命并获得 5 能量。可叠加 3 层。", "使用卡牌後喝掉 1 層：回復 8 生命並獲得 5 能量。可疊加 3 層。",
                               "After playing a card, this hero drinks 1 Ale: heals 8 HP and gains 5 Energy. Stacks up to 3.",
                               "カードを使用した後、エールを1つ飲み、HPを8回復して5エネルギーを得る。最大3スタック。",
                               "Trinkt nach dem Ausspielen einer Karte 1 Ale: heilt 8 HP und erhält 5 Energie. Bis zu 3-mal stapelbar."),
    "keyWordName_38": ALE_NAME,
    "keyWordDesc_38": ("持有者使用卡牌后喝掉 1 层，回复 8 生命并获得 5 能量。可叠加 3 层。", "持有者使用卡牌後喝掉 1 層，回復 8 生命並獲得 5 能量。可疊加 3 層。",
                       "After playing a card, the holder drinks 1 Ale, heals 8 HP and gains 5 Energy. Stacks up to 3.",
                       "持ち主はカードを使用した後に1つ飲み、HPを8回復して5エネルギーを得る。最大3スタック。",
                       "Wer es hat, trinkt nach dem Ausspielen einer Karte 1 Ale, heilt 8 HP und erhält 5 Energie. Bis zu 3-mal stapelbar."),
    f"HeroTalent_name_{HERO}001": ("满满一大杯", "滿滿一大杯", "Generous Pour", "なみなみ一杯", "Randvoll"),
    f"HeroTalent_desc_{HERO}001": ("招牌麦酒给予 2 层麦酒。", "招牌麥酒給予 2 層麥酒。", "House Ale gives 2 Ale.", "「自慢のエール」で付与するエールが2つになる。", "Hausbräu gibt 2 Ale."),
    f"HeroTalent_story_{HERO}001": ("她说这只是手滑，但每次都滑得刚刚好。", "她說這只是手滑，但每次都滑得剛剛好。", "She says her hand slipped. It slips just right every time.",
                                    "手が滑っただけ、と彼女は言う。毎回ちょうどよく滑るのだ。", "Ihr sei die Hand ausgerutscht, sagt sie. Sie rutscht jedes Mal genau richtig aus."),
    f"HeroTalent_name_{HERO}002": ("工间小酌", "工間小酌", "One for Me", "自分にも一杯", "Eins für mich"),
    f"HeroTalent_desc_{HERO}002": ("托盘重击使自身获得 1 层麦酒。", "托盤重擊使自身獲得 1 層麥酒。", "Tray Bash gives Leah 1 Ale.", "「トレイアタック」で自身にエールを1つ付与する。", "Tablettschlag gibt Leah 1 Ale."),
    f"HeroTalent_story_{HERO}002": ("请走闹事的客人以后，总得润润嗓子。", "請走鬧事的客人以後，總得潤潤嗓子。", "Showing a rowdy guest the door is thirsty work.",
                                    "暴れるお客様にお帰りいただくと、喉が渇くもの。", "Randalierer vor die Tür zu setzen macht durstig."),
    f"HeroTalent_name_{HERO}003": ("畅饮时段", "暢飲時段", "Happy Hour", "ハッピーアワー", "Happy Hour"),
    f"HeroTalent_desc_{HERO}003": ("本店请客的法力消耗变为 2，但不再抽牌。", "本店請客的法力消耗變為 2，但不再抽牌。", "On the House costs 2 Mana but no longer draws a card.",
                                   "「店のおごり」のコストが2になるが、カードを引かなくなる。", "Aufs Haus kostet 2 Mana, zieht aber keine Karte mehr."),
    f"HeroTalent_story_{HERO}003": ("每天黄昏，酒馆的铃一响，所有人都知道该做什么。", "每天黃昏，酒館的鈴一響，所有人都知道該做什麼。",
                                    "When the tavern bell rings at dusk, everyone knows what to do.", "夕暮れに酒場の鐘が鳴ると、誰もがやるべきことを知っている。",
                                    "Wenn abends die Glocke der Taverne läutet, weiß jeder, was zu tun ist."),
}
BIRTH = (9, 16)                                                         # the birthday post of the tavern's circle (UI_OfficialCircle_Content292)

# Her voice: the lines she already speaks in the game (daily gift window), by the moment they fit. No line of hers fits a hit or a defeat.
VOICE = dict(ready=1, victory=4, new=8, unlock=8, thinking=10, mana=11, banning=11, levelup=2, bound1=7, bound2=9, bound3=10, bound4=3, bound5=5, likes=7, dislikes=11)

HEAL, BASH, WEAK, BUFF = "HealLight", "DmgBash", "SpDispellBuff", "SpDispellDebuff"
AMOUNT = "toCeil(getCellAttr(theAtkCell(),atkNow)*a)"


def every(body: str) -> str:
    return "showId=showPkgId();\nshowPkgStart(showId);\nfor(t:liveAtkCells()){\n" + body + "\n}\nshowPkgEnd(showId);"


def one(target: str, n: int = 1) -> tuple:
    return (f"target={target};", "", f"addState(target,{ALE},{n});\nshowHitFx(target);", None, "", "", 0.25)


def scripts() -> dict:
    """effect id -> its steps: para1, para2, script, hit effect, colour flash, hit animation, seconds."""
    at = "target=skillTarget();"
    heal = (at, "a=1.5;", f"healCal(1,target,{AMOUNT});", HEAL, "green", "", 0.25)
    bash = (at, "a=1.3;", f"damageCal(0,target,{AMOUNT},AF,all);", BASH, "red", "Hit", 0.25)
    # Weaken and Empower cancel each other, as in every script of the game
    weaken = (at, "", "states1=getCellAttr(target,states);\nstates2=stateFilter(states1,stateId,EQ,22);\nif(size(states2)>0){\n    setCellAttr(target,states,diff(states1,states2));\n"
              "}elseif(TRUE){\n    addState(target,12,1);\n}\nshowHitFx(target);", WEAK, "", "", 0.25)
    round_ = ("", "", every(f"    addState(t,{ALE},1);\n    showHitFx(t);"), HEAL, "green", "", 0.25)
    empower = ("", "", every(f"    states1=getCellAttr(t,states);\n    if(size(stateFilter(states1,stateId,EQ,{ALE}))>0){{\n        states2=stateFilter(states1,stateId,EQ,12);\n"
                             "        if(size(states2)>0){\n            setCellAttr(t,states,diff(states1,states2));\n        }elseif(TRUE){\n            addState(t,22,1);\n        }\n        showHitFx(t);\n    }"),
               BUFF, "", "", 0.25)
    heal_all = ("", "a=1.5;", every(f"    healCal(1,t,{AMOUNT});\n    addState(t,{ALE},1);"), HEAL, "green", "", 0.25)
    me = "target=stateOwner(getNowState());"
    return {
        ALE: [(me, "", "delayHeal(target,8,getNowState());", HEAL, "green", "", 0.25),
              (me, "", "s=getNowState();\naddCellAnger(target,5);\nsetStateAttr(s,nowStack,getStateAttr(s,nowStack)-1);", None, "", "", 0.0)],
        105820: [empower, heal_all],
        105830: [heal, one("skillTarget()")],
        105831: [heal, one("skillTarget()", 2)],
        105840: [bash, weaken],
        105841: [bash, weaken, one("theAtkCell()")],
        105850: [round_, ("", "", "drawCard(theAtkTeam(),1);", None, "", "", 0.25)],
        105851: [round_],
    }


def swap(x, pairs):
    """The row with ids and names of the template hero replaced."""
    s = json.dumps(x, ensure_ascii=False)
    for a, b in pairs:
        s = s.replace(str(a), str(b))
    return json.loads(s)


def hero(t) -> None:
    pairs = [(LIKE, HERO), ("H037", "H058"), (120221, CARD), (127221, STONE), (126521, PORTRAIT_ITEM)]
    row = swap(t["Hero"].rows[str(LIKE)], pairs)
    row |= dict(camp=6, campName_language="campName_4", campIcon="Assets/HotRes/UI/UI_Lobby/UI_Lobby_Basic/UI_Lobby_Basic_TotemFalconFederation.png",   # as the Tavern Keeper
                heroBirthMonth=BIRTH[0], heroBirthDay=BIRTH[1], heroDimensional_con=2, heroDimensional_str=1, heroDimensional_dex=3, heroDimensional_int=2,
                heroDimensional_wis=3, heroDimensional_ext=5, skills="105810;105820;105830;105840;105850", graduationAward=0)
    t["Hero"].put(HERO, row)
    for r in [r for r in t["HeroLvUp"].rows.values() if r["hero_id"] == LIKE]:
        t["HeroLvUp"].put(r["id"] + (HERO - LIKE) * 100, swap(r, pairs))
    for i in range(1, 10):                                              # 110066 (silver): stickers, dust, talent stones
        t["Award"].put(HERO * 10 + i, swap(t["Award"].rows[f"110066{i}"], [(110066, HERO), (127266, STONE)]))
    for old, new, gm in ((120221, CARD, "Leah"), (127221, STONE, "Leah talent stone"), (126521, PORTRAIT_ITEM, "Leah portrait")):
        r = swap(t["Item"].rows[str(old)], pairs) | {"itemName_gm": gm, "itemUnlock_language": ""}
        if new == PORTRAIT_ITEM:
            r["para1"] = PORTRAIT
        t["Item"].put(new, r)
    r = swap(t["Portrait"].rows["521"], pairs)
    t["Portrait"].put(PORTRAIT, r | {"id": PORTRAIT, "order": 577})
    skin = swap(t["HeroSkin"].rows["1100210"], pairs) | {"order": 361}
    for k in skin:
        if k.endswith(("Voice_vlanguage", "Words_language")):
            n = VOICE.get(re.sub(r"(Voice_v|Words_)language$", "", k))
            skin[k] = f"triggerVoice_activity1_{n:03d}" if n else ""
    t["HeroSkin"].put(HERO * 10, skin)
    t["HeroStory"].put(HERO * 10, swap(t["HeroStory"].rows["1100210"], pairs))
    for i, (skills, icon) in enumerate((("105810;105820;105831;105840;105850", 11), ("105810;105820;105830;105841;105850", 9), ("105810;105820;105830;105840;105851", 4)), 1):
        r = swap(t["HeroTalent"].rows[f"{LIKE}00{i}"], pairs)
        t["HeroTalent"].put(f"{HERO}00{i}", r | dict(skill=skills, effectId=0, A="", descPara1="",
                            icon=f"Assets/HotRes/UI/UI_Common/UI_Common_Talent/UI_Common_Talent_Icon{icon}.png",
                            icon_small=f"Assets/HotRes/UI/UI_Common/UI_Common_Talent/UI_Common_Talent_SmallIcon{icon}.png"))


def skills(t) -> None:
    d = t["SkillDefine"]
    art = "Assets/HotRes/SglPic/SglPic_Card/SglPic_Card_H058C{}.png"
    ai = lambda i: {k: d.rows[str(i)][k] for k in ("AITarget", "AIWeight", "AITargetHard", "AIWeightHard")}
    heal, dmg = "toClamp(toCeil(A*attacker.curAtk)*Heal)", "toCeil(A*attacker.curAtk)*Damage"
    swing, pour = [CHAR + "C1_CastVFX.prefab", ""], [CHAR + "CastVFX.prefab", ""]
    d.put(105810, d.rows["102110"] | dict(skill_id=105810, owner=HERO, skillFx=swing))
    d.put(105820, d.rows["102120"] | ai(100220) | dict(
        skill_id=105820, owner=HERO, name_language="skillName_H058EX", skillDesc_language="skillDesc_H058EX", skillDesc_extra_language="", skillFx=pour, rightFx=[],
        leftFx=[CHAR + "C2_AreaVFX.prefab", ""], skillTarget=103, AITarget="", AITargetHard="", inst_effect=105820, keyWords=[KEYWORD, 150012], A="1.5", descPara1=heal,
        atkTips1_language="skillAtkTips_3"))
    base = d.rows["100230"] | dict(owner=HERO, skillDesc_extra_language="")
    c1 = base | dict(skill_id=105830, name_language="skillName_H058C1", skillDesc_language="skillDesc_H058C1", image=art.format(1), skillFx=pour, inst_effect=105830, keyWords=[KEYWORD],
                     A="1.5", skillIndex=3)
    c2 = base | ai(100150) | dict(skill_id=105840, name_language="skillName_H058C2", skillDesc_language="skillDesc_H058C2", image=art.format(2), skillFx=swing, skillAnim="Attack", mp=2,
                                  skillTarget=1, inst_effect=105840, keyWords=[150003], A="1.3", descPara1=dmg, atkTips1_language="skillAtkTips_1", skillIndex=4)
    c3 = base | ai(100750) | dict(skill_id=105850, name_language="skillName_H058C3", skillDesc_language="skillDesc_H058C3", image=art.format(3), skillFx=pour, mp=3, skillTarget=0,
                                  AITarget="", AITargetHard="", inst_effect=105850, keyWords=[KEYWORD], A="", descPara1="", atkTips1_language="", skillIndex=5)
    for row, more in ((c1, {}), (c2, dict(keyWords=[150003, KEYWORD])), (c3, dict(mp=2))):
        d.put(row["skill_id"], row)
        i = row["skill_id"] + 1
        d.put(i, row | dict(skill_id=i, inst_effect=i, skillDesc_language=row["skillDesc_language"] + "T") | more)
    e = t["SkillEffect"]
    for eid, steps in scripts().items():
        first = 2000000 + (eid % 10000) * 100
        for n, (p1, p2, p3, hit, flash, anim, secs) in enumerate(steps, 1):
            old = e.rows.get(str(first + n))
            assert old is None or old["effect_id"] == eid, (first + n, old)
            e.put(first + n, {"id": first + n, "effect_id": eid, "needShow": 0, "para1": p1, "para2": p2, "para3": p3, "hitFx": [HIT.format(hit)] if hit else [], "colorAnim": flash,
                              "hitAudio": [SND.format(hit)] if hit else [], "hitAnim": anim, "showInterval": secs})
    row = dict(e.rows["2001010"])                                       # the Attack card's hit effect goes by a list of skill ids: a bash
    if "105810" not in row["para3"]:
        row["para3"], n = re.subn(r"(DmgBash=\[[\d,]+)", r"\1,105810", row["para3"])
        assert n == 1
    e.put(2001010, row)
    t["SkillState"].put(ALE, t["SkillState"].rows["56"] | dict(
        state_id=ALE, icon="Assets/HotRes/UI/UI_Common/UI_Common_State/UI_Common_State_Ale.png", lastingFx=[], toast_language="", name_language=f"skillState_name_{ALE}",
        desc_language=f"skillState_desc_{ALE}", hide=0, hidestatusbar=0, mark=0, positive=1, remove=1, dead_clear=1, duration=-1, stack_effet=2, stack_type=3, stack_limit=3,
        dur_effect=0, trigger="trigAfterSkillType:0", stackImpact=1, trig_times=1, trig_pro=10000, trig_effect=ALE, priority=5, durationPoint=2, ownerDeadValid=0))
    t["KeyWord"].put(KEYWORD, {"keyWord_id": KEYWORD, "image": "", "name_language": "keyWordName_38", "desc_language": "keyWordDesc_38"})


def summon(t, lang) -> None:
    drop = t["Drop"]
    for group in (106, 107, 108, 109, 110, 111, 10023, 10273):
        rows = [r for r in drop.rows.values() if r["dropId"] == group]
        like = next((r for r in rows if r["itemId"] == 120221), rows[0])
        key = group * 1000 + 958
        assert str(key) not in drop.rows or drop.rows[str(key)]["itemId"] == CARD
        drop.put(key, like | {"id": key, "itemId": CARD})
    # the shown rates: 14% of silver heroes shared by one more
    extra = {g: LANG / f"{g}.json" for g in ("en", "ja", "de")}
    raw = {g: f.read_bytes().decode("utf-8") for g, f in extra.items()}
    texts = {g: json.loads(s) for g, s in raw.items()}
    for key in ("cardPoolProDesc_Basic", "cardPoolProDesc_Advanced17"):
        row = dict(lang.rows[key])
        for i, g in enumerate(LANGS):
            old = texts[g][key] if g in texts else row[g]
            name, out, at = TEXT["itemName_H058"][i], [], []
            for line in old.split("\n"):
                m = re.match(r"^( ·)(.+?)( ?[(（][^()（）]+[)）] ?[:：] ?)(1\.40|1\.27)%(\r?)$", line)
                if m and m[2] == name:
                    continue
                if m:
                    at.append((len(out), m))
                    line = f"{m[1]}{m[2]}{m[3]}{14 / 11:.2f}%{m[5]}"
                out.append(line)
            assert len(at) == 10 and at[-1][0] - at[0][0] == 9, (key, g, len(at))
            k, m = at[-1]
            out.insert(k + 1, f"{m[1]}{name}{m[3]}{14 / 11:.2f}%{m[5]}")
            new = "\n".join(out)
            if g in texts:
                a, b = (json.dumps(x, ensure_ascii=False) for x in (old, new))
                assert raw[g].count(a) == 1, (key, g)
                raw[g] = raw[g].replace(a, b)
            if g in row or g in ("zh", "zht"):
                row[g] = new
        lang.put(key, row)
    for g, f in extra.items():
        json.loads(raw[g])
        f.write_bytes(raw[g].encode("utf-8"))


def main() -> None:
    for name in ("HeroTalent", "KeyWord"):                              # tables that had no patch so far
        f = PATCH / f"Cfg_{name}_Json.json"
        if not f.exists():
            f.write_bytes(b'{\n "_comment": ""\n}\n')
    t = {n: Table(n) for n in ("Hero", "HeroLvUp", "HeroSkin", "HeroStory", "HeroTalent", "Award", "Item", "Portrait", "Drop", "SkillDefine", "SkillEffect", "SkillState", "KeyWord", "Language")}
    lang = t["Language"]
    for key, texts in TEXT.items():
        texts = [x.format(m=BIRTH[0], d=BIRTH[1]) if key.startswith("heroBirth") else x for x in texts]
        lang.put(key, {"id": key, **dict(zip(LANGS, texts))})
    lang.put("cv_ja_H058", {"id": "cv_ja_H058", **{g: "" for g in LANGS}})
    hero(t)
    skills(t)
    summon(t, lang)
    for n, x in t.items():
        x.save("hero 110058." if n != "Drop" else "her card in the hero chests (106-111) and in the Star and Cosmic Summon (10023, 10273).")
    print("Leah's rows written to", PATCH.relative_to(patches.ROOT).as_posix())


if __name__ == "__main__":
    main()

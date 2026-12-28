"""Config rows of the card back "Winter Wreath" (Cfg_CardBack 17, item 121017) -> content/cfg_patches (rows of the same id are replaced,
everything else in the files stays). It is sold like the other card backs: it turns up among the shop's cosmetics (drop group 123), for Gold.
The pictures are made by tools/make_xmas_cardback.py.

    python tools/content_xmas_cardback.py
"""
from __future__ import annotations

from content_xmas_event import LANGS, Table

ID, ITEM, DROP = 17, 121017, 123006
PIC = "Assets/HotRes/SglPic/SglPic_{0}/SglPic_{0}_017.png"
NAME = ("冬日花环", "冬日花環", "Winter Wreath", "冬のリース", "Winterkranz")
DESC = ("冬日花环卡背，可以使用金币购买。", "冬日花環卡背，可以使用金幣購買。", "Winter Wreath card back. Can be bought with Gold.",
        "カード裏面「冬のリース」。ゴールドで購入できます。", "Kartenrücken „Winterkranz“. Kann mit Gold gekauft werden.")


def main() -> None:
    back, item, drop, lang = Table("CardBack"), Table("Item"), Table("Drop"), Table("Language")
    back.put(ID, {"id": ID, "order": ID, "defaultPossess": 0, "tips_language": "lockTip_shop", "cardBack": PIC.format("CardBack"),
                  "cardLibrary": PIC.format("CardLibrary"), "activeItem": ITEM, "resourceType": 120601, "consume": 500, "resourceType2": 120601,
                  "consume2": 500, "beginPurchase": 1924984800, "beginDate": 0})
    item.put(ITEM, {"itemId": ITEM, "itemName_language": f"itemName_cardBack_{ID}", "itemName_gm": "Card back Winter Wreath",
                    "itemDesc_language": f"itemDesc_cardBack_{ID}", "itemUnlock_language": "lockTip_shop", "itemType_gm": 7,
                    "icon": PIC.format("CardLibrary"), "icon2": "", "avatarIcon": "", "itemType": 14, "para1": ID, "para2": 0, "para3": 0,
                    "overflowLimit": 1, "overflowChangeItem": 120600, "overflowChangeItemNum": 2500.0, "dropWeightPara": 0, "dropWeightPara2": 0,
                    "peakRandom": 0, "beginDate": 0})
    drop.put(DROP, {"id": DROP, "dropId": 123, "itemId": ITEM, "dropWeight": 100, "itemNum": 1, "ownFilter": 1, "levelFilter": 0, "needOwnItem": 0})
    for key, texts in (("itemName_cardBack_", NAME), ("itemDesc_cardBack_", DESC)):
        lang.put(f"{key}{ID}", {"id": f"{key}{ID}", **dict(zip(LANGS, texts))})
    for t in (back, item, drop, lang):
        t.path.write_bytes(t.text().encode("utf-8"))
    print(f"card back {ID}, item {ITEM}, drop {DROP} written")


if __name__ == "__main__":
    main()

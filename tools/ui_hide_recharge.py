"""Hide the real-money crystal packs: switch every UIRechargeItem tile in ui_lobby.bundle inactive.

The SHOP page's "Resources" section lists Cfg_Recharge crystal packs (1.99-99.99 USD). The revival has no real money and does
not sell crystals, so the tiles are turned off (GameObject.m_IsActive = 0). Nothing is deleted: the objects stay in the prefab,
and the original bundle is untouched in raw/apk_cn_2.1_unpacked/ (the CDN build writes a patched copy into dist/res/).
UIGeneralShopView.InitRechargeItem only activates the container, never the tiles, so they stay hidden.

Usage: python -I tools/ui_hide_recharge.py <in.bundle> <out.bundle>     (used by cdn/build.py)
Treat bundles as untrusted data: run with -I.
"""
import sys
from pathlib import Path

import UnityPy


def hide_recharge(src: str, dst: str) -> int:
    env = UnityPy.load(Path(src).read_bytes())  # from memory: the file is replaced afterwards
    objs = {o.path_id: o for o in env.objects}
    hidden = 0
    for o in env.objects:
        if o.type.name != 'MonoBehaviour':
            continue
        try:
            t = o.read_typetree()
        except Exception:
            continue
        if 'FirstRechargeBonusObj' not in t or 'AnimEventID' not in t:  # UIRechargeItem
            continue
        go = objs.get(t['m_GameObject']['m_PathID'])
        if go is None:
            continue
        g = go.read_typetree()
        if g.get('m_IsActive'):
            g['m_IsActive'] = False
            go.save_typetree(g)
            hidden += 1
    hidden += close_gap(objs)
    if hidden:
        Path(dst).write_bytes(env.file.save(packer='lz4'))
    return hidden


def _rect(objs, go_tt):
    for c in go_tt['m_Component']:
        o = objs.get(c['component']['m_PathID'])
        if o is not None and o.type.name == 'RectTransform':
            return o
    return None


def close_gap(objs) -> int:
    """SHOP "Resources" row (CurrencyItems: OtherGroup | RechargeGroup | CoinsGroup, placed by hand): move CoinsGroup into the
    emptied RechargeGroup's place and shrink the row, so the HorizontalLayoutGroup around it closes up."""
    changed = 0
    for o in list(objs.values()):
        if o.type.name != 'GameObject' or o.read_typetree().get('m_Name') != 'CurrencyItems':
            continue
        row = _rect(objs, o.read_typetree())
        r = row.read_typetree()
        kids = {}
        for ch in r['m_Children']:
            ko = objs[ch['m_PathID']]
            kids[objs[ko.read_typetree()['m_GameObject']['m_PathID']].read_typetree()['m_Name']] = ko
        if 'RechargeGroup' not in kids or 'CoinsGroup' not in kids:
            continue
        rg, cg = kids['RechargeGroup'].read_typetree(), kids['CoinsGroup'].read_typetree()
        shift = cg['m_AnchoredPosition']['x'] - rg['m_AnchoredPosition']['x']
        if shift <= 0:
            continue
        cg['m_AnchoredPosition']['x'] -= shift
        kids['CoinsGroup'].save_typetree(cg)
        rg['m_SizeDelta']['x'] = 0
        kids['RechargeGroup'].save_typetree(rg)
        r['m_SizeDelta']['x'] -= shift
        row.save_typetree(r)
        changed += 1
    return changed


if __name__ == '__main__':
    print(hide_recharge(sys.argv[1], sys.argv[2]), 'recharge tiles hidden')

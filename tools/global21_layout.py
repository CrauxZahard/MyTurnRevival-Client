"""native/Global21Layout.json: where the global 2.1 APK's copy of a bundle lays out UI differently from the CN 2.1 copy the rip
comes from. The global APK ships only six bundles (cfg, lua, shaders, fmod master x2, ui_maincommon); the live client takes
those from global. cfg/lua come from global anyway (native_import steps 2a/2b), shaders and fmod are identical, and in
ui_maincommon only the login layer differs: four buttons sit 142 units lower (plus a BtnUserAge icon that 2.1's
LoginLayer.SetUserAgeIcon always hides). This writes the RectTransforms that differ, keyed by hierarchy path, for
tools/native_import.py to apply to the ripped prefabs.

Run with the main repo's venv (UnityPy):
  /e/Documents/Docs/MyTurnRevival/.venv/Scripts/python.exe -I tools/global21_layout.py
"""
import json
from pathlib import Path

import UnityPy

ROOT = Path(__file__).resolve().parent.parent
AB = 'assets/Assetbundles/Android/assets/hotres/'
RAW = ROOT.parent / 'MyTurnRevival' / 'raw'
BUNDLES = ['ui/ui_maincommon.bundle']
FIELDS = ['m_AnchorMin', 'm_AnchorMax', 'm_AnchoredPosition', 'm_SizeDelta', 'm_Pivot']


def objects(path):
    return {o.path_id: o for o in UnityPy.load(str(path)).objects}


def main():
    out = {}
    for b in BUNDLES:
        g, c = objects(RAW / 'apk_2.1_unpacked' / AB / b), objects(RAW / 'apk_cn_2.1_unpacked' / AB / b)
        names = {pid: o.read_typetree()['m_Name'] for pid, o in g.items() if o.type.name == 'GameObject'}
        rts = {pid: o.read_typetree() for pid, o in g.items() if o.type.name == 'RectTransform'}

        def path(pid):
            t = rts[pid]
            name = names.get(t['m_GameObject']['m_PathID'], '?')
            father = t['m_Father']['m_PathID']
            return f'{path(father)}/{name}' if father in rts else name
        for pid, t in rts.items():
            if pid not in c or c[pid].type.name != 'RectTransform':
                continue
            tc = c[pid].read_typetree()
            diff = {k: t[k] for k in FIELDS if t[k] != tc[k]}
            if diff:
                out[path(pid)] = diff
    f = ROOT / 'native' / 'Global21Layout.json'
    f.write_text(json.dumps(out, indent=1, sort_keys=True) + '\n', encoding='utf-8')
    print(f'{len(out)} RectTransforms -> {f}')


if __name__ == '__main__':
    main()

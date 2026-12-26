"""Leah (H058, hero 110058), the tavern's maid, as a playable hero: every picture and effect of hers.

Her official portrait (SglPic_CharL_Multiple_H058_S0_X0, already in the game) is the source: tools/leah/ cuts head, bodice and skirt out of it
and draws limbs, tray, tankard and ponytail in the same line and tones, so the battle poses match the hero sprites. As templates it
reads the Chef's files (H037) of the imported project (native/Assets/hotres, git-ignored: run the Import first).
Writes content/native/heroes/h058 (committed); the Import copies it into native/Assets.

    python tools/make_leah.py            config rows: tools/content_leah.py
"""
from __future__ import annotations

import re
import shutil
import sys
from pathlib import Path

import cv2
import numpy as np
from PIL import Image

sys.path[:0] = [str(Path(__file__).resolve().parent), str(Path(__file__).resolve().parent / "leah")]
import make_char_art as m  # noqa: E402
import make_xmas_fx as fx  # noqa: E402
import pictures  # noqa: E402
import poses  # noqa: E402
import story  # noqa: E402

HERO, LIKE = "H058", "H037"
OUT = m.ROOT / "content/native/heroes/h058/Assets/hotres"
CELL, PPU = (680, 460), 192                                             # twice the original sprites' resolution, as the Christmas skins
WAIST = (512 + 250) * 0.243 * 2                                         # the x that stands on the hero's spot, in every pose
LIFT = {"Cast": 16}                                                     # the cheer is a hop

# Her effects are the Chef's (a swing, a splash of something golden, a burst over a whole team) as ale and foam. The layers that are cut in
# the outline of the Chef's own poses are switched off.
GOLD = (1, 0.72, 0.24)
AMBER = fx.ramp((170, 92, 14), (250, 176, 52), (255, 222, 112), (255, 250, 226))
EFFECTS = dict(
    hue=(-1, 2),
    tex={"Texture001": AMBER, "Texture005": AMBER, "Texture_1": fx.one(pictures.fx_comet), "Texture_2": lambda im: pictures.fx_burst(), "Texture_9": pictures.fx_column,
         "Texture006": fx.sheet((384, 384), 3, 3, {0: pictures.fx_drop, 1: pictures.fx_mug, 2: pictures.fx_bubble, 3: pictures.fx_bubble, 4: pictures.fx_drop,
                                                   5: pictures.fx_mug, 6: pictures.fx_bubble, 7: pictures.fx_drop, 8: pictures.fx_bubble}, 0.8, 0)},
    blend={"Texture_1"},
    mats={"Texture_11_11": GOLD},
    prefabs={"C1_CastVFX": dict(col=GOLD, off={"juese_guang1"}), "CastVFX": dict(col=GOLD, off={"fanguang"}, shift=(-0.36, -0.5)),   # on her tankard
            
             "C2_AreaVFX": dict(col=GOLD, layers={"gst": dict(tint=(1, 1, 1))})})


def pose_sprites() -> None:
    old, new = f"Char_{LIKE}_S0_X0", f"Char_{HERO}_S0_X0"
    src, dst = f"char/char_{LIKE.lower()}_s0", f"char/char_{HERO.lower()}_s0"
    guids = {}
    for name, draw in poses.P.items():
        im = poses.finish(draw(), 2)
        x0, y0, x1, y1 = im.getbbox()
        at = (round(CELL[0] / 2 - WAIST) + x0, CELL[1] - 4 - LIFT.get(name, 0) - (y1 - y0))
        assert at[0] >= 0 and at[1] >= 0 and at[0] + x1 - x0 <= CELL[0], (name, at, im.getbbox())
        cell = Image.new("RGBA", CELL)
        cell.paste(im.crop((x0, y0, x1, y1)), at)
        rel = f"{dst}/{new}_{name}.png"
        m.save_png(cell, rel)
        guids[name] = m.guid_of(rel)
        m.write_text(OUT / (rel + ".meta"), m.single_meta(rel, f"assets/hotres/{dst}", f"{new}_{name}", (0, 0, *CELL), PPU))
    prefab = m.tmpl(f"{src}/{old}_Bip.prefab").replace(old, new)
    for name, guid in guids.items():
        g = re.search(r"guid: (\w+)", m.tmpl(f"{src}/{old}_{name}.asset.meta"))[1]
        assert f"guid: {g}, type: 2" in prefab, name
        prefab = prefab.replace(f"guid: {g}, type: 2", f"guid: {guid}, type: 3")            # 3: a sprite of an imported PNG
    sprite = re.search(r"--- !u!1 &(\d+)\nGameObject:(?:(?!--- ).*\n)*?  m_Name: Sprite\n", prefab)[1]
    prefab, n = re.subn(r"(m_GameObject: \{fileID: " + sprite + r"\}\n  m_LocalRotation: .*\n  m_LocalPosition: \{x: )[-\d.e]+(, y: )[\d.]+",
                        lambda k: f"{k[1]}0{k[2]}{CELL[1] / 2 / PPU:.5f}", prefab)
    assert n == 1, "sprite transform"
    for name, text in ((f"{new}_Bip.prefab", prefab), (f"{new}_Bip_Asset.asset", m.tmpl(f"{src}/{old}_Bip_Asset.asset").replace(old, new))):
        rel = f"{dst}/{name}"
        m.write_text(OUT / rel, text)
        meta = m.tmpl(f"{src}/{name.replace(new, old)}.meta").replace(src.split("/")[1], dst.split("/")[1])
        m.write_text(OUT / (rel + ".meta"), re.sub(r"^guid: \w+", "guid: " + m.guid_of(rel), meta, count=1, flags=re.M))


def pictures_2d() -> None:
    # CharM: her official portrait, framed like the other heroes' (face at 128, 112, eyes as far apart as theirs)
    big = Image.open(m.HOT / "sglpic/sglpic_charl/SglPic_CharL_Multiple_H058_S0_X0.png").convert("RGBA")
    a = np.asarray(big).astype(np.float32) / 255
    a = np.dstack([a[..., :3] * a[..., 3:], a[..., 3:]])                 # premultiplied: no dark or light seam at the edge
    k = 0.93
    face = (512, 292)
    s = cv2.warpAffine(cv2.GaussianBlur(a, (0, 0), 0.45), np.float32([[k, 0, 128 - face[0] * k], [0, k, 112 - face[1] * k]]), (256, 256), flags=cv2.INTER_LINEAR)
    s = np.dstack([s[..., :3] / np.maximum(s[..., 3:], 1e-4), s[..., 3:]])
    for stem, pic in (("sglpic_charm/SglPic_CharM_Multiple", Image.fromarray((s.clip(0, 1) * 255).astype(np.uint8))),
                      ("sglpic_illustration/SglPic_Illustration", story.story().convert("RGBA"))):
        rel = f"sglpic/{stem}_{HERO}_S0_X0.png"
        m.save_png(pic, rel)
        m.write_text(OUT / (rel + ".meta"), m.renamed_meta(f"sglpic/{stem}_{LIKE}_S0_X0.png.meta", LIKE, rel))
    bg = pictures.green()
    for i, draw in enumerate((pictures.card1, pictures.card2, pictures.card3), 1):
        rel = f"sglpic/sglpic_card/SglPic_Card_{HERO}C{i}.png"
        m.save_png(draw(bg), rel)
        rect = tuple(round(float(re.search(rf"rect:\n\s+serializedVersion: 2\n(?:\s+\w+: [\d.]+\n)*?\s+{q}: ([\d.]+)",
                                           m.tmpl(f"sglpic/sglpic_card/SglPic_Card_{LIKE}C{i}.png.meta"))[1])) for q in ("x", "y", "width", "height"))
        m.write_text(OUT / (rel + ".meta"), m.single_meta(rel, f"assets/hotres/{rel[:-4]}".lower(), f"SglPic_Card_{HERO}C{i}_0", rect, 120.0))
    rel = "ui/ui_common/ui_common_state/UI_Common_State_Ale.png"
    m.save_png(pictures.icon(), rel)
    m.write_text(OUT / (rel + ".meta"), m.single_meta(rel, f"assets/hotres/{rel[:-4]}".lower(), "UI_Common_State_Ale", (0, 0, 128, 128), 320.0))


def main() -> None:
    m.H, m.OUT = HERO, OUT
    shutil.rmtree(OUT.parent.parent, ignore_errors=True)
    pose_sprites()
    pictures_2d()
    fx.FX[HERO] = EFFECTS
    fx.build(HERO, "S0_X0", OUT, like=LIKE)
    print("wrote", OUT.relative_to(m.ROOT).as_posix())


if __name__ == "__main__":
    main()

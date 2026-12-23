"""Aether (H053) art: cuts the user's two sheets into the Unity files the game loads for a hero.

Reads  content/native/aether_sheet.png   (skin S0_X0, 1312x1199: four poses on a transparent background: idle top-left, hit
                                          top-right, attack bottom-left, cast bottom-right)
       content/native/aether_sheet_s1.png (skin S0_X1, 1536x1024, the same four poses in a 2x2 grid of equal cells)
       content/native/aether_icons.png   (12 mechanic-term icons, 1536x1024 on a transparent background, 4 x 3 in reading order)
       content/native/aether_skills.png  (four skill icons: Unwritten Destiny TL, Irminsul Rejection TR,
                                          Power Beyond This World BL, Genesis BR)
       and, as templates, files of the imported project (native/Assets/hotres, git-ignored: run the Import first).
Writes content/native/heroes/h053/Assets/hotres/** (committed); the Import copies it into native/Assets.
Shares its helpers with tools/make_char_art.py (Neuvillette).

    python tools/make_aether_art.py
"""
from __future__ import annotations

import re
import shutil
import sys
from pathlib import Path

from PIL import Image

sys.path.insert(0, str(Path(__file__).resolve().parent))
import make_char_art as m  # noqa: E402

ROOT = m.ROOT
SHEET = ROOT / "content/native/aether_sheet.png"
SKILLS = ROOT / "content/native/aether_skills.png"
SHEET_S1 = ROOT / "content/native/aether_sheet_s1.png"
ICON_SHEET = ROOT / "content/native/aether_icons.png"
m.H = H = "H053"
m.OUT = OUT = ROOT / "content/native/heroes/h053/Assets/hotres"

CELL_W, CELL_H = 700, 500
PPU = m.PPU
# (x0, y0, x1, y1) of each pose in the sheet (split at 656, 599)
POSES = {"Idle": (0, 0, 656, 599), "Hit": (656, 0, 1312, 599), "Atk": (0, 599, 656, 1199), "Cast": (656, 599, 1312, 1199)}
POSES_S1 = {"Idle": (0, 0, 768, 512), "Hit": (768, 0, 1536, 512), "Atk": (0, 512, 768, 1024), "Cast": (768, 512, 1536, 1024)}
# (variant suffix, sheet, pose boxes): the skins of the hero, X0 is the default one
SKINS = (("X0", SHEET, POSES), ("X1", SHEET_S1, POSES_S1))
# mechanic-term icons of the icon sheet, in reading order (4 columns x 3 rows). Used by the skill states 105300..105306
# (Cfg_SkillState); the rest are spare. Output: UI_Common_State_Aether<Name>.png next to the game's own state icons.
TERM_ICONS = ("Star", "Swirl", "Hourglass", "Shield", "Sword", "Shards", "Orbit", "Silhouette", "Cards", "Portal", "Cross", "Shatter")
# skill state -> icon (state 105300 is the hidden shard-gaining passive)
STATE_ICONS = {105300: "Star", 105301: "Shards", 105302: "Swirl", 105303: "Hourglass", 105304: "Cards", 105305: "Sword", 105306: "Shield"}
# skill icon quadrants (x0, y0, x1, y1)
ICONS = {"C1": (0, 0, 768, 512), "C2": (768, 0, 1536, 512), "C3": (0, 512, 768, 1024), "EX": (768, 512, 1536, 1024)}


def trimmed(im: Image.Image) -> Image.Image:
    return im.crop(im.getbbox())


def clean(im: Image.Image) -> Image.Image:
    """The sheet's poses spill across the quadrant lines (sword arcs, halos): drop every piece that touches the crop's edge
    except the main body, so a pose does not carry its neighbour's fragments."""
    import cv2
    import numpy as np
    a = np.array(im)
    mask = (a[..., 3] > 16).astype(np.uint8)
    n, lab, stats, _ = cv2.connectedComponentsWithStats(cv2.dilate(mask, np.ones((9, 9), np.uint8)), connectivity=8)
    main = 1 + int(np.argmax(stats[1:, cv2.CC_STAT_AREA]))
    h, w = mask.shape
    keep = np.zeros(n, bool)
    keep[main] = True
    for i in range(1, n):
        x, y, bw, bh, _ = stats[i]
        if not (x <= 0 or y <= 0 or x + bw >= w or y + bh >= h):
            keep[i] = True
    a[..., 3] = np.where(keep[lab], a[..., 3], 0)
    return Image.fromarray(a)


def build_skin(variant: str, sheet_path: Path, boxes: dict) -> Image.Image:
    """One skin: four pose sprites + Bip prefab/asset + illustration, CharL and CharM portraits. Returns the idle pose."""
    CHAR = f"Char_{H}_S0_{variant}"
    sheet = m.solid_alpha(Image.open(sheet_path).convert("RGBA"))

    # ---- four pose sprites: one scale for all, feet on the same baseline, centred ------------------------------------------
    crops = {p: trimmed(clean(sheet.crop(b))) for p, b in boxes.items()}
    scale = min(490 / crops["Idle"].height * 0.97, 490 / max(c.height for c in crops.values()), 690 / max(c.width for c in crops.values()))
    char_dir = f"char/char_{H.lower()}_s0"
    bundle = f"assets/hotres/{char_dir}"
    guids: dict[str, str] = {}
    for pose, c in crops.items():
        c = c.resize((round(c.width * scale), round(c.height * scale)), Image.LANCZOS)
        cell = Image.new("RGBA", (CELL_W, CELL_H), (0, 0, 0, 0))
        cell.alpha_composite(c, ((CELL_W - c.width) // 2, CELL_H - c.height - 4))
        rel = f"{char_dir}/{CHAR}_{pose}.png"
        m.save_png(cell, rel)
        guids[pose] = m.guid_of(rel)
        m.write_text(OUT / (rel + ".meta"), m.single_meta(rel, bundle, f"{CHAR}_{pose}", (0, 0, CELL_W, CELL_H), PPU))

    src_dir = "char/char_h001_s0"
    old_guids = {p: re.search(r"guid: (\w+)", m.tmpl(f"{src_dir}/Char_H001_S0_X0_{p}.asset.meta"))[1] for p in POSES}
    prefab = m.tmpl(f"{src_dir}/Char_H001_S0_X0_Bip.prefab").replace("Char_H001_S0_X0", CHAR)
    for pose in POSES:
        prefab = prefab.replace(old_guids[pose], guids[pose])
    rel = f"{char_dir}/{CHAR}_Bip.prefab"
    m.write_text(OUT / rel, prefab)
    meta = m.tmpl(f"{src_dir}/Char_H001_S0_X0_Bip.prefab.meta").replace("h001", H.lower())
    m.write_text(OUT / (rel + ".meta"), re.sub(r"^guid: \w+", "guid: " + m.guid_of(rel), meta, count=1, flags=re.M))
    rel = f"{char_dir}/{CHAR}_Bip_Asset.asset"
    m.write_text(OUT / rel, m.tmpl(f"{src_dir}/Char_H001_S0_X0_Bip_Asset.asset").replace("Char_H001_S0_X0", CHAR))
    meta = m.tmpl(f"{src_dir}/Char_H001_S0_X0_Bip_Asset.asset.meta").replace("h001", H.lower())
    m.write_text(OUT / (rel + ".meta"), re.sub(r"^guid: \w+", "guid: " + m.guid_of(rel), meta, count=1, flags=re.M))

    idle = crops["Idle"]

    def portrait_meta(src: str, old: str, rel: str) -> str:
        return m.renamed_meta(src, old, rel).replace("_S0_X0", f"_S0_{variant}")

    # ---- illustration 600x780 ----------------------------------------------------------------------------------------------
    ill = Image.new("RGBA", (600, 780), (0, 0, 0, 0))
    art = m.fit(idle, 580, 760)
    ill.alpha_composite(art, ((600 - art.width) // 2, 780 - art.height - 8))
    rel = f"sglpic/sglpic_illustration/SglPic_Illustration_{H}_S0_{variant}.png"
    m.save_png(ill, rel)
    m.write_text(OUT / (rel + ".meta"), portrait_meta("sglpic/sglpic_illustration/SglPic_Illustration_H001_S0_X0.png.meta", "H001", rel))

    # ---- CharL 1024x1024 ---------------------------------------------------------------------------------------------------
    big = Image.new("RGBA", (1024, 1024), (0, 0, 0, 0))
    k = 940 / idle.height
    art = idle.resize((round(idle.width * k), round(idle.height * k)), Image.LANCZOS)
    big.alpha_composite(art, ((1024 - art.width) // 2, 1024 - art.height - 40))
    rel = f"sglpic/sglpic_charl/SglPic_CharL_Multiple_{H}_S0_{variant}.png"
    m.save_png(big, rel)
    m.write_text(OUT / (rel + ".meta"), portrait_meta("sglpic/sglpic_charl/SglPic_CharL_Multiple_H051_S0_X0.png.meta", "H051", rel))

    # ---- CharM 256x256: head and shoulders (upper ~40% of the idle pose) ------------------------------------------------------
    head = trimmed(idle.crop((0, 0, idle.width, round(idle.height * 0.42))))
    face = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    s = min(240 / head.width, 240 / head.height)
    head = head.resize((round(head.width * s), round(head.height * s)), Image.LANCZOS)
    face.alpha_composite(head, ((256 - head.width) // 2, 8))
    rel = f"sglpic/sglpic_charm/SglPic_CharM_Multiple_{H}_S0_{variant}.png"
    m.save_png(face, rel)
    m.write_text(OUT / (rel + ".meta"), portrait_meta("sglpic/sglpic_charm/SglPic_CharM_Multiple_H051_S0_X0.png.meta", "H051", rel))
    print(f"skin {variant}: scale {scale:.3f}")
    return idle


def term_icons() -> None:
    """Cuts the 12 icons of the icon sheet (one connected glow-blob each) into 128x128 sprites: 128 px at 320 px per unit shows as
    large as the game's own 48 px state icons (120 px per unit)."""
    import cv2
    import numpy as np
    sheet = Image.open(ICON_SHEET).convert("RGBA")
    a = np.array(sheet)
    mask = (a[..., 3] > 40).astype(np.uint8)
    n, lab, stats, _ = cv2.connectedComponentsWithStats(cv2.dilate(mask, np.ones((25, 25), np.uint8)), connectivity=8)
    blobs = [i for i in range(1, n) if stats[i, cv2.CC_STAT_AREA] > 2000]
    assert len(blobs) == len(TERM_ICONS), f"expected {len(TERM_ICONS)} icons, found {len(blobs)}"
    # reading order: rows by centre y (3 rows), then x
    rows = sorted(blobs, key=lambda i: stats[i, cv2.CC_STAT_TOP] + stats[i, cv2.CC_STAT_HEIGHT] / 2)
    ordered = [i for r in range(3) for i in sorted(rows[r * 4:(r + 1) * 4], key=lambda i: stats[i, cv2.CC_STAT_LEFT])]
    for name, i in zip(TERM_ICONS, ordered):
        b = a.copy()
        b[..., 3] = np.where(lab == i, b[..., 3], 0)
        im = Image.fromarray(b)
        im = m.solid_alpha(im.crop(im.getbbox()))
        art = m.fit(im, 120, 120)
        out = Image.new("RGBA", (128, 128), (0, 0, 0, 0))
        out.alpha_composite(art, ((128 - art.width) // 2, (128 - art.height) // 2))
        rel = f"ui/ui_common/ui_common_state/UI_Common_State_Aether{name}.png"
        m.save_png(out, rel)
        m.write_text(OUT / (rel + ".meta"), m.single_meta(rel, f"assets/hotres/{rel[:-4]}".lower(), f"UI_Common_State_Aether{name}", (0, 0, 128, 128), 320.0))
    print("term icons:", len(TERM_ICONS))


def main() -> None:
    icons = Image.open(SKILLS).convert("RGBA")
    if OUT.parent.parent.exists():
        shutil.rmtree(OUT.parent.parent)
    for variant, sheet_path, boxes in SKINS:
        build_skin(variant, sheet_path, boxes)

    # ---- skill cards 512x256: the icon in the template's sprite rect, on a gold/violet panel -------------------------------------
    for card in ("C1", "C2", "C3"):
        src_rel = f"sglpic/sglpic_card/SglPic_Card_H001{card}.png.meta"
        mm = re.search(r"rect:\n\s+serializedVersion: 2\n\s+x: ([\d.]+)\n\s+y: ([\d.]+)\n\s+width: ([\d.]+)\n\s+height: ([\d.]+)", m.tmpl(src_rel))
        x, y, w, h = (round(float(v)) for v in mm.groups())
        im = Image.new("RGBA", (512, 256), (0, 0, 0, 0))
        top = 256 - (y + h)
        bg = Image.new("RGBA", (w, h))
        px = bg.load()
        for yy in range(h):
            t = yy / max(1, h - 1)
            for xx in range(w):
                px[xx, yy] = (round(40 + 60 * t), round(28 + 30 * t), round(86 + 60 * t), 255)
        im.paste(bg, (x, top))
        icon = trimmed(icons.crop(ICONS[card]))
        art = m.fit(icon, w - 8, h - 8)
        im.alpha_composite(art, (x + (w - art.width) // 2, top + (h - art.height) // 2))
        rel = f"sglpic/sglpic_card/SglPic_Card_{H}{card}.png"
        m.save_png(im, rel)
        m.write_text(OUT / (rel + ".meta"),
                     m.single_meta(rel, f"assets/hotres/{rel[:-4]}".lower(), f"SglPic_Card_{H}{card}_0", (x, y, w, h), 120.0))
    term_icons()
    print("wrote", OUT)


if __name__ == "__main__":
    main()

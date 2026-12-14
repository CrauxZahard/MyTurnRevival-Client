"""Neuvillette (H052) art: cuts the user's four-pose sheet into the Unity files the game loads for a hero.

Reads  content/native/neuvillette_sheet.png (1536x1024, transparent background, poses: idle top-left, attack top-right,
       hit bottom-left, cast bottom-right) and, as templates, files of the imported project (native/Assets/hotres, git-ignored:
       run the Import first) for the .meta layout and the Bip prefab.
Writes content/native/heroes/h052/Assets/hotres/** (committed). The Import copies that folder into native/Assets and adds the
       bundles to the bundle map (Revival.Pipeline.ContentHeroes), because Import wipes native/Assets/hotres.

    python tools/make_char_art.py
"""
from __future__ import annotations

import hashlib
import re
import shutil
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
SHEET = ROOT / "content/native/neuvillette_sheet.png"
OUT = ROOT / "content/native/heroes/h052/Assets/hotres"
HOT = ROOT / "native/Assets/hotres"
H = "H052"
CHAR = f"Char_{H}_S0_X0"

# Pose cells in the sheet (x, y), all 700x500; the poses sit well inside them (checked on the alpha channel).
CELLS = {"Idle": (120, 16), "Atk": (820, 16), "Hit": (120, 516), "Cast": (820, 516)}
CELL_W, CELL_H = 700, 500
PPU = 215  # idle body ~492 px -> 2.29 units, as tall as Char_H001's idle sprite


def guid_of(rel: str) -> str:
    return hashlib.md5(("revival hero " + rel).encode()).hexdigest()


def sprite_id(key: str) -> str:
    return hashlib.md5(("revival sprite " + key).encode()).hexdigest()


def write_text(p: Path, s: str) -> None:
    p.parent.mkdir(parents=True, exist_ok=True)
    p.write_text(s.replace("\r\n", "\n"), encoding="utf-8", newline="\n")


def solid_alpha(im: Image.Image) -> Image.Image:
    """The sheet's opaque pixels are alpha 254: make them 255."""
    r, g, b, a = im.split()
    a = a.point(lambda v: 255 if v >= 250 else v)
    return Image.merge("RGBA", (r, g, b, a))


def fit(im: Image.Image, w: int, h: int) -> Image.Image:
    box = im.getbbox()
    im = im.crop(box)
    s = min(w / im.width, h / im.height)
    return im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.LANCZOS)


# ---- meta files ------------------------------------------------------------------------------------------------------
def tmpl(p: str) -> str:
    """A file of the imported project. Its .meta may carry the per-platform overrides the build's compression pass wrote (Standalone
    DXT1 + crunch: a sprite with transparent corners then renders with a black box), so those blocks are dropped."""
    s = (HOT / p).read_text(encoding="utf-8")
    return re.sub(r"  - serializedVersion: \d+\n    buildTarget: (?:Standalone|Android)\n(?:    .*\n)+", "", s)


def single_meta(rel: str, bundle: str, name: str, rect: tuple[int, int, int, int], ppu: float) -> str:
    """A one-sprite TextureImporter .meta from the card template."""
    s = tmpl("sglpic/sglpic_card/SglPic_Card_H001C1.png.meta")
    s = re.sub(r"^guid: \w+", "guid: " + guid_of(rel), s, count=1, flags=re.M)
    s = re.sub(r"(rect:\n\s+serializedVersion: 2\n\s+x: )[\d.]+(\n\s+y: )[\d.]+(\n\s+width: )[\d.]+(\n\s+height: )[\d.]+",
               lambda m: f"{m[1]}{rect[0]}.0{m[2]}{rect[1]}.0{m[3]}{rect[2]}.0{m[4]}{rect[3]}.0", s, count=1)
    s = s.replace("SglPic_Card_H001S1_0", name)
    s = re.sub(r"spriteID: [0-9a-f]{32}", "spriteID: " + sprite_id(rel), s, count=1)
    s = re.sub(r"spritePixelsToUnits: [\d.]+", f"spritePixelsToUnits: {ppu}", s)
    s = re.sub(r"assetBundleName: \S+", "assetBundleName: " + bundle, s)
    s = re.sub(r"timeCreated: \d+", "timeCreated: 1796648728", s)
    return s


def renamed_meta(src: str, old: str, rel: str) -> str:
    """Copy a multi-sprite .meta of another hero: new GUID, sprite names, sprite IDs, bundle name."""
    s = tmpl(src)
    s = re.sub(r"^guid: \w+", "guid: " + guid_of(rel), s, count=1, flags=re.M)
    s = s.replace(old, H).replace(old.lower(), H.lower())
    n = [0]

    def sid(m):
        n[0] += 1
        return "spriteID: " + sprite_id(f"{rel}#{n[0]}")

    return re.sub(r"spriteID: [0-9a-f]{32}", sid, s)


def save_png(im: Image.Image, rel: str) -> Path:
    p = OUT / rel
    p.parent.mkdir(parents=True, exist_ok=True)
    im.save(p, optimize=True)
    return p


def main() -> None:
    sheet = solid_alpha(Image.open(SHEET).convert("RGBA"))
    if OUT.parent.parent.exists():
        shutil.rmtree(OUT.parent.parent)  # content/native/heroes/h052

    # ---- character: four pose sprites, Bip prefab and Bip_Asset ---------------------------------------------------------
    char_dir = f"char/char_{H.lower()}_s0"
    bundle = f"assets/hotres/{char_dir}"
    poses: dict[str, Image.Image] = {}
    guids: dict[str, str] = {}
    for pose, (x, y) in CELLS.items():
        cell = sheet.crop((x, y, x + CELL_W, y + CELL_H))
        poses[pose] = cell
        rel = f"{char_dir}/{CHAR}_{pose}.png"
        save_png(cell, rel)
        guids[pose] = guid_of(rel)
        write_text(OUT / (rel + ".meta"), single_meta(rel, bundle, f"{CHAR}_{pose}", (0, 0, CELL_W, CELL_H), PPU))

    src_dir = "char/char_h001_s0"
    old_guids = {p: re.search(r"guid: (\w+)", tmpl(f"{src_dir}/Char_H001_S0_X0_{p}.asset.meta"))[1] for p in CELLS}
    prefab = tmpl(f"{src_dir}/Char_H001_S0_X0_Bip.prefab").replace("Char_H001_S0_X0", CHAR)
    for pose in CELLS:
        prefab = prefab.replace(old_guids[pose], guids[pose])
    # the sprite is 3.26 x 2.33 units: the head/middle anchors of H001 (2.05 / 1.29 above the feet) stay as they are
    rel = f"{char_dir}/{CHAR}_Bip.prefab"
    write_text(OUT / rel, prefab)
    meta = tmpl(f"{src_dir}/Char_H001_S0_X0_Bip.prefab.meta").replace("h001", H.lower())
    write_text(OUT / (rel + ".meta"), re.sub(r"^guid: \w+", "guid: " + guid_of(rel), meta, count=1, flags=re.M))
    rel = f"{char_dir}/{CHAR}_Bip_Asset.asset"
    write_text(OUT / rel, tmpl(f"{src_dir}/Char_H001_S0_X0_Bip_Asset.asset").replace("Char_H001_S0_X0", CHAR))
    meta = tmpl(f"{src_dir}/Char_H001_S0_X0_Bip_Asset.asset.meta").replace("h001", H.lower())
    write_text(OUT / (rel + ".meta"), re.sub(r"^guid: \w+", "guid: " + guid_of(rel), meta, count=1, flags=re.M))

    idle = sheet.crop((233 - 4, 21 - 4, 647 + 4, 513 + 4))  # the idle pose with a small margin
    attack = poses["Atk"]
    cast = poses["Cast"]

    # ---- illustration 600x780 (sprites 0: whole, 1: the 366x430 part) -----------------------------------------------------
    ill = Image.new("RGBA", (600, 780), (0, 0, 0, 0))
    art = fit(idle, 580, 760)
    ill.alpha_composite(art, ((600 - art.width) // 2, 780 - art.height - 8))
    rel = f"sglpic/sglpic_illustration/SglPic_Illustration_{H}_S0_X0.png"
    save_png(ill, rel)
    write_text(OUT / (rel + ".meta"), renamed_meta("sglpic/sglpic_illustration/SglPic_Illustration_H001_S0_X0.png.meta", "H001", rel))

    # ---- CharL 1024x1024 (portrait big): the character left of centre, head inside the sprite rects of the template ------------
    big = Image.new("RGBA", (1024, 1024), (0, 0, 0, 0))
    art = idle.resize((round(idle.width * 1.75), round(idle.height * 1.75)), Image.LANCZOS)
    big.alpha_composite(art, ((1024 - art.width) // 2, 190))
    rel = f"sglpic/sglpic_charl/SglPic_CharL_Multiple_{H}_S0_X0.png"
    save_png(big, rel)
    write_text(OUT / (rel + ".meta"), renamed_meta("sglpic/sglpic_charl/SglPic_CharL_Multiple_H051_S0_X0.png.meta", "H051", rel))

    # ---- CharM 256x256 (portrait small): head and shoulders ---------------------------------------------------------------
    face = sheet.crop((337, 15, 517, 195)).resize((256, 256), Image.LANCZOS)
    rel = f"sglpic/sglpic_charm/SglPic_CharM_Multiple_{H}_S0_X0.png"
    save_png(face, rel)
    write_text(OUT / (rel + ".meta"), renamed_meta("sglpic/sglpic_charm/SglPic_CharM_Multiple_H051_S0_X0.png.meta", "H051", rel))

    # ---- cards 512x256 (the art sits in the template's sprite rect) --------------------------------------------------------
    for card, art_src in (("C1", attack), ("C2", cast), ("C3", idle)):
        src_rel = f"sglpic/sglpic_card/SglPic_Card_H001{card}.png.meta"
        m = re.search(r"rect:\n\s+serializedVersion: 2\n\s+x: ([\d.]+)\n\s+y: ([\d.]+)\n\s+width: ([\d.]+)\n\s+height: ([\d.]+)", tmpl(src_rel))
        x, y, w, h = (round(float(v)) for v in m.groups())
        im = Image.new("RGBA", (512, 256), (0, 0, 0, 0))
        top = 256 - (y + h)  # Unity's rect y counts from the bottom
        bg = Image.new("RGBA", (w, h))
        px = bg.load()
        for yy in range(h):
            t = yy / max(1, h - 1)
            for xx in range(w):
                px[xx, yy] = (round(24 + 40 * t), round(54 + 80 * t), round(120 + 70 * t), 255)
        im.paste(bg, (x, top))
        art = fit(art_src, w - 8, h - 8)
        im.alpha_composite(art, (x + (w - art.width) // 2, top + (h - art.height) // 2))
        rel = f"sglpic/sglpic_card/SglPic_Card_{H}{card}.png"
        save_png(im, rel)
        write_text(OUT / (rel + ".meta"),
                   single_meta(rel, f"assets/hotres/{rel[:-4]}".lower(), f"SglPic_Card_{H}{card}_0", (x, y, w, h), 120.0))
    print("wrote", OUT)


if __name__ == "__main__":
    main()

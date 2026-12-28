r"""Card back "Winter Wreath" of the Christmas event: a snowy fir wreath on a wooden door with the game's sign, drawn like the
card back Christmas Celebration (16).

The scene is tools/xmas_cardback_scene.py, rendered by Blender (5.2; another place than the usual one: set BLENDER). The render is then
finished as a painting: brush strokes along the shapes, warm lights and cool shadows, falling snow, the black frame.
Writes content/native/pictures/SglPic_CardBack/SglPic_CardBack_017.png (512x512, the card at 133,71 as in the original ones) and
       SglPic_CardLibrary/SglPic_CardLibrary_017.png (64x64, the pile of cards in battle); tools\pipeline.ps1 own puts them into the project.
The rows are made by tools/content_xmas_cardback.py.

    python tools/make_xmas_cardback.py            (about a minute)
    python tools/make_xmas_cardback.py <render>   (only the finish, on a render made before)
"""
from __future__ import annotations

import os
import subprocess
import sys
import tempfile
from pathlib import Path

import cv2
import numpy as np
from PIL import Image

HERE = Path(__file__).resolve().parent
OUT = HERE.parent / "content/native/pictures"
BLENDER = os.environ.get("BLENDER", r"C:\Program Files\Blender Foundation\Blender 5.2\blender.exe")
W, H = 246, 370
AT = (133, 71)


def render(to: Path) -> Path:
    subprocess.run([BLENDER, "-b", "--factory-startup", "--python-exit-code", "1", "-P", str(HERE / "xmas_cardback_scene.py"), "--", str(to), "300", "96"],
                   check=True, stdout=subprocess.DEVNULL)
    return to


def strokes(a: np.ndarray, r: int) -> np.ndarray:
    """Kuwahara filter with soft sectors: every point takes the mean of its calmest neighbourhood, which leaves dabs of paint with crisp edges."""
    k = 2 * r + 1
    y, x = np.mgrid[-r:r + 1, -r:r + 1].astype(np.float32)
    disc = np.exp(-(x * x + y * y) / (2 * (r * 0.55) ** 2)) * (x * x + y * y <= r * r + 1)
    num, den = 0, 0
    for i in range(8):
        d = np.angle(np.exp(1j * (np.arctan2(y, x) - i * np.pi / 4)))
        w = disc * np.clip(1.25 - np.abs(d) / (np.pi / 4), 0, 1)
        w[r, r] = disc[r, r]
        w = (w / w.sum()).astype(np.float32).reshape(k, k)
        m = cv2.filter2D(a, -1, w, borderType=cv2.BORDER_REFLECT)
        v = np.maximum(cv2.filter2D(a * a, -1, w, borderType=cv2.BORDER_REFLECT) - m * m, 0).sum(-1)
        g = 1 / (1 + (v * 900) ** 2)
        num, den = num + m * g[..., None], den + g[..., None]
    return num / den


def snowfall(a: np.ndarray) -> np.ndarray:
    """Falling snow in three depths: fine and dense far away, a few large soft flakes close by. Thin over the sign, so that it stays readable."""
    rng, z = np.random.default_rng(24), 4
    for count, r0, r1, soft, k in ((210, 0.6, 1.1, 0.3, 0.6), (95, 1.3, 2.2, 0.35, 0.9), (17, 3.0, 4.6, 1.1, 0.72)):
        m = np.zeros((H * z, W * z), np.float32)
        cell = np.sqrt(W * H / count)                                                 # one in each cell: evenly spread, no clumps
        for gy in np.arange(0, H, cell):
            for gx in np.arange(0, W, cell):
                x, y, r = gx + rng.uniform(0, cell), gy + rng.uniform(0, cell), rng.uniform(r0, r1)
                near = abs(x - W / 2) + abs(y - H / 2) < 60 + r
                if near and (r > 1.2 or rng.random() < 0.6):
                    continue
                at, size = (int(x * z * 16), int(y * z * 16)), (int(r * z * 16), int(r * rng.uniform(1.0, 1.25) * z * 16))
                cv2.ellipse(m, at, size, 18, 0, 360, rng.uniform(0.7, 1.0), -1, cv2.LINE_AA, 4)
        m = cv2.GaussianBlur(cv2.resize(m, (W, H), interpolation=cv2.INTER_AREA), (0, 0), soft)[..., None] * k
        a = a * (1 - m) + np.array((0.93, 0.965, 1.0), np.float32) * m
    return a


def finish(im: Image.Image) -> Image.Image:
    a = np.array(im.convert("RGB")).astype(np.float32) / 255
    z = a.shape[1] / W
    a = strokes(a, max(2, round(1.2 * z)))
    a = cv2.resize(a, (W, H), interpolation=cv2.INTER_AREA)
    lum = (a @ np.array((0.3, 0.59, 0.11), np.float32))[..., None]
    a = a + (1 - np.clip(lum * 2.2, 0, 1)) * np.array((-0.004, 0.006, 0.022)) + np.clip(lum - 0.35, 0, 1) * np.array((0.07, 0.025, -0.05))
    a = a + (a - cv2.GaussianBlur(a, (0, 0), 1.0)) * 0.45
    bright = cv2.GaussianBlur(np.clip(a - 0.6, 0, 1), (0, 0), 4)
    a = 1 - (1 - np.clip(a, 0, 1)) * (1 - np.clip(bright * np.array((1.3, 0.95, 0.4)), 0, 1))
    a = snowfall(a)
    y, x = np.mgrid[0:H, 0:W].astype(np.float32)
    a = a * (1 - 0.34 * np.clip(np.hypot((x - W / 2) / (W * 0.72), (y - H / 2) / (H * 0.68)) - 0.45, 0, 1))[..., None]
    a[:3], a[-3:], a[:, :3], a[:, -3:] = 0, 0, 0, 0
    return Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).convert("RGBA")


def library(c: Image.Image) -> Image.Image:
    """The pile of cards beside the battlefield: the card seen askew, three more under it."""
    k, art = 16, np.array(c.convert("RGB"))
    out = np.zeros((64 * k, 64 * k, 4), np.float32)
    face = np.float32([(16, 6.5), (43, 9), (53.5, 51.5), (22, 52.5)])
    for i in (3, 2, 1, 0):
        quad = (face + np.float32((-1.9, 1.75)) * i) * k
        M = cv2.getPerspectiveTransform(np.float32([(0, 0), (W, 0), (W, H), (0, H)]), quad)
        m = cv2.fillConvexPoly(np.zeros(out.shape[:2], np.uint8), np.int32(quad), 255, cv2.LINE_AA)
        edge = cv2.dilate(m, np.ones((k + 1, k + 1), np.uint8)) / 255
        v = cv2.warpPerspective(art, M, (64 * k, 64 * k), flags=cv2.INTER_AREA).astype(np.float32) * (1.12 if i == 0 else 0.7)
        out[..., :3] = out[..., :3] * (1 - edge[..., None])
        out[..., :3] += np.clip(v, 0, 255) * (m / 255)[..., None]
        out[..., 3] = np.maximum(out[..., 3], edge * 255)
    out = cv2.resize(out, (64, 64), interpolation=cv2.INTER_AREA)                      # colours are premultiplied, the edge is black: nothing to undo
    return Image.fromarray(np.clip(out, 0, 255).astype(np.uint8), "RGBA")


def main() -> None:
    with tempfile.TemporaryDirectory() as tmp:
        c = finish(Image.open(Path(sys.argv[1]) if len(sys.argv) > 1 else render(Path(tmp) / "render.png")))
    big = Image.new("RGBA", (512, 512))
    big.paste(c, AT)
    for name, im in (("CardBack", big), ("CardLibrary", library(c))):
        f = OUT / f"SglPic_{name}" / f"SglPic_{name}_017.png"
        f.parent.mkdir(parents=True, exist_ok=True)
        im.save(f)
        print(f.relative_to(OUT.parent.parent.parent).as_posix(), im.size)


if __name__ == "__main__":
    main()

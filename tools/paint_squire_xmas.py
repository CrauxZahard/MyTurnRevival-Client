"""Paints "Nutcracker Guard", the Christmas skin of Squire (H001), over the hero's own pictures: battle poses and the big portrait.

Reads  the imported project (native/Assets, git-ignored: run the Import first).
Writes content/native/squire_xmas_sheet.png (2x2 poses, 4 px per original pixel / 2) and squire_xmas_portrait.png, which
       make_xmas_skins.py turns into the skin.

Cloth, steel and leather are told apart by colour inside hand-drawn outlines (original pixels), recoloured with their shading kept;
hat, key, stripes and snowflake are drawn new.

    python tools/paint_squire_xmas.py
"""
from __future__ import annotations

import re
import sys
from pathlib import Path

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageOps

sys.path.insert(0, str(Path(__file__).resolve().parent))
import make_char_art as m  # noqa: E402
import make_xmas_fx as fx  # noqa: E402

GREEN = ((20, 38, 42), (44, 98, 74), (92, 150, 104))
WOOL = ((66, 54, 66), (168, 150, 156), (226, 214, 204), (250, 244, 232))
BOOT = ((22, 18, 26), (56, 50, 62), (134, 130, 146))
CRIMSON = ((52, 18, 32), (142, 40, 50), (196, 78, 76))
CANDY = ((70, 24, 40), (168, 46, 54), (222, 96, 88))
GILT = ((112, 72, 50), (196, 146, 86), (246, 222, 160))
FELT = ((34, 28, 42), (66, 58, 76), (112, 104, 124))
INK = (58, 46, 56)


def step(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def ramp(t, stops):
    xs = np.linspace(0, 1, len(stops))
    return np.dstack([np.interp(t, xs, [s[c] for s in stops]) for c in range(3)])


class Canvas:
    """A picture enlarged z times; outlines are given in original pixels."""

    def __init__(self, im: Image.Image, z: int, pad: tuple[int, int, int, int], soft: float = 1.0):
        self.soft = soft * z
        l, t, r, b = pad
        big = Image.new("RGBA", (im.width + l + r, im.height + t + b))
        big.paste(im, (l, t))
        a = np.array(big).astype(np.float32)
        a[..., :3] *= a[..., 3:] / 255
        a = cv2.resize(a, None, fx=z, fy=z, interpolation=cv2.INTER_CUBIC if z > 1 else cv2.INTER_NEAREST)
        al = np.clip(a[..., 3:], 0, 255)
        self.rgb, self.a = np.clip(a[..., :3] / np.maximum(al, 1) * 255, 0, 255), al[..., 0]
        self.z, self.o = z, np.array((l, t), float)
        self.src = self.rgb.copy()
        hi, lo = self.src.max(-1), self.src.min(-1)
        self.lum, self.sat, self.rb = self.src @ np.array((0.3, 0.59, 0.11), np.float32), (hi - lo) / np.maximum(hi, 1), self.src[..., 0] - self.src[..., 2]
        self.done = np.zeros(self.a.shape, np.float32)

    def even(self, k):
        """The texture's compression frays the borders between colours: round them off."""
        w = cv2.GaussianBlur((self.a > 40).astype(np.float32), (0, 0), self.soft)
        return step(cv2.GaussianBlur(k.astype(np.float32) * (self.a > 40), (0, 0), self.soft) / np.maximum(w, 1e-3), 0.36, 0.62)

    def pt(self, p):
        return tuple((np.asarray(p, float) + self.o) * self.z)

    def poly(self, *polys, soft=0.6):
        im = Image.new("L", self.a.shape[::-1])
        for p in polys:
            ImageDraw.Draw(im).polygon([self.pt(q) for q in p], fill=255)
        k = np.array(im).astype(np.float32) / 255
        return cv2.GaussianBlur(k, (0, 0), soft * self.z) if soft else k

    def paint(self, mask, colour, claim=True):
        """Puts colour (picture) under mask where nothing was painted before."""
        k = mask * (1 - self.done)
        self.rgb = self.rgb * (1 - k[..., None]) + colour * k[..., None]
        if claim:
            self.done = np.maximum(self.done, step(mask, 0.3, 0.7))

    def tone(self, lo, hi):
        return np.clip((self.lum - lo) / (hi - lo), 0, 1)

    # materials of the original picture
    def blue(self):
        return self.even(step(self.sat, 0.28, 0.42) * step(-self.rb, 25, 50))

    def steel(self):
        return self.even(step(-self.rb, -8, 4) * (1 - step(self.sat, 0.42, 0.55)))

    def grey(self):
        return self.even(step(self.rb, -6, 2) * (1 - step(self.sat, 0.24, 0.32)) * (1 - step(self.lum, 140, 160)))

    def coords(self):
        yy, xx = np.mgrid[0:self.a.shape[0], 0:self.a.shape[1]].astype(np.float32)
        return xx / self.z - self.o[0], yy / self.z - self.o[1]

    def image(self) -> Image.Image:
        return fx.rgba(self.rgb, self.a / 255)

    def soften(self, im: Image.Image, width: float) -> Image.Image:
        """The drawn piece as unsharp as the picture it goes on."""
        a = np.array(im).astype(np.float32)
        a[..., :3] *= a[..., 3:] / 255
        a = cv2.GaussianBlur(a, (0, 0), im.width / width * (0.42 if self.z > 1 else 0.5))
        return fx.rgba(a[..., :3] / np.maximum(a[..., 3:], 1) * 255, a[..., 3] / 255)

    def stamp(self, im: Image.Image, centre, width: float, angle: float, behind=False, clip=None):
        """A drawn piece, `width` original pixels wide, turned clockwise by angle."""
        s = width * self.z / im.width
        art = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS).rotate(-angle, Image.BICUBIC, expand=True)
        x, y = self.pt(centre)
        layer = Image.new("RGBA", self.a.shape[::-1])
        layer.paste(art, (round(x - art.width / 2), round(y - art.height / 2)))
        if clip is not None:
            layer.putalpha(Image.fromarray((np.array(layer.getchannel("A")) * clip).astype(np.uint8)))
        under, over = (layer, self.image()) if behind else (self.image(), layer)
        under.alpha_composite(over)
        v = np.array(under).astype(np.float32)
        self.rgb, self.a = v[..., :3], v[..., 3]


# ---- new pieces -------------------------------------------------------------------------------------------------------------------
def layer(size, draw, blur: float) -> np.ndarray:
    im = Image.new("L", size)
    draw(ImageDraw.Draw(im))
    return cv2.GaussianBlur(np.array(im).astype(np.float32) / 255, (0, 0), blur)


def hat(soft: float) -> Image.Image:
    """A felt soldier's hat, seen like the hero's head from the right front. 800x800, 16 px per original pixel; the middle of its lower edge is
    at (400, 560). soft: 0 = two flat tones like the battle sprites, 1 = blended like the portrait."""
    size, k = (800, 800), 3 + 16 * soft
    yy, xx = np.mgrid[0:800, 0:800].astype(np.float32)
    ink = 13
    crown = [(124, 540), (104, 250), (112, 226), (160, 204), (260, 188), (400, 182), (540, 190), (640, 208), (686, 230), (694, 254), (668, 540),
             (560, 588), (400, 606), (240, 590)]
    top = [(112, 236), (200, 202), (400, 184), (600, 202), (688, 238), (600, 262), (400, 276), (200, 262)]
    visor = [(392, 584), (520, 574), (640, 520), (672, 512), (742, 586), (752, 622), (716, 650), (620, 664), (500, 654), (420, 622)]
    rgb, a = np.zeros((800, 800, 3), np.float32), np.zeros((800, 800), np.float32)

    def put(poly, t, stops, line=ink):
        """A piece in three tones (t: brightness picture) with an ink line round it."""
        nonlocal rgb, a
        body = layer(size, lambda d: d.polygon(poly, fill=255), 1.5)
        rim = layer(size, lambda d: (d.polygon(poly, fill=255), d.line([*poly, poly[0], poly[1]], fill=255, width=line * 2, joint="curve")), 1.5)
        for m_, c in ((rim, np.ones_like(rgb) * np.array(INK)), (body, ramp(np.clip(t, 0, 1), stops))):
            rgb = rgb * (1 - m_[..., None]) + c * m_[..., None]
            a = np.maximum(a, m_)

    def tones(*steps):
        """Light from the right front: (edge, brightness) from left to right, edges bent with the hat's round side."""
        x = (xx - 400) / 290 + 0.05 * np.cos((yy - 380) / 200)
        t = np.full_like(xx, steps[0][1])
        for e, v in steps[1:]:
            t += (v - t) * step(x, e - 0.02 - 0.22 * soft, e + 0.02 + 0.22 * soft)
        return t

    feather = [(476, 262), (440, 196), (430, 120), (452, 56), (490, 10), (520, 60), (540, 130), (536, 200), (516, 262)]
    f = 0.62 - 0.4 * step(-(xx - 482 - (yy - 130) * 0.05), -6 - 20 * soft, 6 + 20 * soft)
    f += 0.12 * (np.abs(((yy + np.abs(xx - 486) * 0.9) / 34) % 1 - 0.5) < 0.12) * (yy < 230)
    put(feather, f, CANDY)
    put(crown, tones((-1, 0.2), (-0.42, 0.42), (0.36, 0.66), (0.62, 0.45)), FELT)
    put(top, 0.62 + 0.12 * step(xx, 300, 500), FELT, 5)
    bend = lambda y, x0, x1, dip: [(x, y + dip * (1 - ((x - 400) / 290) ** 2)) for x in np.linspace(x0, x1, 24)]
    gilt = tones((-1, 0.3), (-0.42, 0.55), (0.3, 0.9), (0.62, 0.6))
    for y, x0, x1, dip, w in ((250, 104, 694, 26, 30), (490, 122, 670, 62, 40)):
        put([*bend(y, x0, x1, dip), *bend(y + w, x0, x1, dip)[::-1]], gilt, GILT, 6)
    plate = [(470, 330), (540, 372), (536, 446), (478, 500), (416, 456), (408, 380)]
    put(plate, 0.45 + 0.45 * step(xx - 474 + (yy - 415) * 0.3, -4 - 30 * soft, 4 + 30 * soft), GILT, 8)
    put([(474, 368), (508, 412), (476, 462), (440, 418)], 0.75 - 0.35 * step(yy, 410, 420 + 20 * soft), CANDY, 5)
    put(visor, 0.3 + 0.36 * step(-(yy - 604 + (xx - 580) * 0.12), -6 - 20 * soft, 6 + 20 * soft), FELT)
    return fx.rgba(rgb, a)


def holly() -> Image.Image:
    """Two leaves and three berries. 400x260."""
    im = Image.new("RGBA", (400, 260))
    d = ImageDraw.Draw(im)
    leaf = [(0, 0), (30, -34), (58, -22), (88, -48), (112, -28), (170, -34), (122, 2), (112, 30), (84, 20), (56, 40), (32, 20)]
    for s, lit, dim in ((-1, (76, 134, 90), (44, 92, 68)), (1, (92, 150, 100), (54, 108, 76))):
        pts = [(200 + s * x, 130 + y - 0.2 * x) for x, y in leaf]
        d.polygon(pts, fill=dim)
        d.polygon([pts[0], *pts[1:6]], fill=lit)
    for x, y in ((178, 146), (220, 150), (200, 116)):
        d.ellipse((x - 25, y - 25, x + 25, y + 25), fill=(150, 38, 48))
        d.ellipse((x - 17, y - 23, x + 21, y + 13), fill=(200, 66, 66))
        d.ellipse((x - 4, y - 16, x + 8, y - 6), fill=(244, 200, 186))
    return fx.outlined(im, 10, INK)


def shadow(im: Image.Image) -> Image.Image:
    return fx.rgba(np.zeros((im.height, im.width, 3)), np.array(im.getchannel("A")) / 255.0)


# ---- the figure ------------------------------------------------------------------------------------------------------------------
def dress(c: Canvas, s: dict) -> None:
    xx, yy = c.coords()
    face = c.poly(s["face"])
    # sword: candy cane
    blade = c.poly(s["blade"], soft=0.25 * c.soft / c.z) * (1 - c.even(step(c.rb, 15, 35)))
    ax = np.subtract(s["blade_to"], s["blade_from"]).astype(float)
    ax /= np.hypot(*ax)
    along = (xx - s["blade_from"][0]) * ax[0] + (yy - s["blade_from"][1]) * ax[1]
    across = (yy - s["blade_from"][1]) * ax[0] - (xx - s["blade_from"][0]) * ax[1]
    w = s["stripe"]
    red = step(np.abs(((along + 0.7 * across + 0.3 * np.abs(across)) / w) % 1 - 0.5), 0.27, 0.33)[..., None]
    lit = c.tone(*s.get("steel", (70, 226)))
    candy = ramp(lit, CANDY) * red + ramp(lit, WOOL) * (1 - red)
    depth = cv2.distanceTransform((c.poly(s["blade"], soft=0) > 0.5).astype(np.uint8), cv2.DIST_L2, 5) / w   # steel edge, inlay, a dark line between
    c.paint(blade * step(depth, 0.17, 0.2), candy * (1 - 0.35 * (1 - step(depth, 0.21, 0.26)))[..., None])
    c.done = np.maximum(c.done, blade)
    # shield: crimson, on the front a snowflake
    shield = c.poly(s["shield"], soft=0.9 if s.get("big") else 0.25)
    c.paint(shield * c.steel(), ramp(c.tone(50, 200), CRIMSON))
    # scarf: knitted, red and white
    sc = c.poly(s["scarf"]) * (1 - step(c.rb, *s.get("scarf_rb", (38, 50)))) * (1 - step(-c.rb, 8, 20)) * step(c.lum, 78, 112)
    c.paint(sc, ramp(c.tone(70, 205), WOOL))
    # coat, hem of white fur, sleeves
    coat = c.blue() * (1 - face)
    hem = Image.new("L", c.a.shape[::-1])
    pts = np.array([c.pt(p) for p in s["hem"]])
    t = np.linspace(0, 1, 160)
    seg = np.linspace(0, 1, len(pts))
    hx, hy = np.interp(t, seg, pts[:, 0]), np.interp(t, seg, pts[:, 1])
    hd = ImageDraw.Draw(hem)
    for i, (x, y) in enumerate(zip(hx, hy)):
        r = c.z * s["fur"] * (1 + 0.12 * np.sin(i * 1.9))
        hd.ellipse((x - r, y - r, x + r, y + r), fill=255)
    fur = cv2.GaussianBlur(np.array(hem) / 255.0, (0, 0), 0.3 * c.soft + 0.4)
    line = cv2.dilate(fur.astype(np.float32), np.ones((3, 3)), iterations=max(1, round(c.z * s["fur"] * 0.16))) - fur
    region = step(cv2.GaussianBlur(coat, (0, 0), c.z * 0.4), 0.3, 0.6)
    c.paint(fur * region, ramp(np.clip(c.tone(20, 135) + 0.3, 0, 1), WOOL))
    c.paint(line * region, np.ones_like(c.rgb) * np.array((36, 62, 56)))
    c.paint(coat, ramp(c.tone(*s.get("coat", (28, 135))), GREEN))
    # legs: black boots, white trousers
    legs = c.poly(*s["legs"])
    c.paint(legs * c.steel(), ramp(c.tone(50, 205), BOOT))
    if s.get("big"):                                                                 # portrait: purple shades, and a black shadow to keep
        ink = step(c.lum, 20, 36)
        c.paint(c.poly(*s["dark"]) * ink * (1 - c.even(step(c.sat, 0.42, 0.5) + step(c.lum, 100, 120))), ramp(c.tone(18, 90), GREEN))
        trousers = ink * (1 - c.even(step(c.sat, 0.3, 0.4) + step(c.rb, 30, 45)))
    else:
        trousers = c.grey()
    c.paint(c.poly(*s["pants"]) * trousers, ramp(c.tone(40, 128), WOOL))
    c.paint(c.grey() * (1 - face) * (1 - c.poly(s["scarf"])) * c.poly(*s["sleeves"]), ramp(c.tone(40, 150), GREEN))
    for p in s["cheeks"]:                                                            # painted cheeks
        g = np.exp(-(((xx - p[0]) ** 2 + (yy - p[1]) ** 2) / p[2] ** 2) ** 2) * 0.22 * step(c.rb, 25, 45)
        c.paint(g, np.ones_like(c.rgb) * np.array((236, 84, 84)), claim=False)
    if not s.get("big"):                                                             # ink line round the figure, lost where cloth became white
        inner = cv2.GaussianBlur((c.a > 128).astype(np.float32), (0, 0), 0.8 * c.z)
        c.rgb = c.rgb * (1 - (0.85 * step(1 - inner, 0.2, 0.42))[..., None]) + np.array(INK) * (0.85 * step(1 - inner, 0.2, 0.42))[..., None]
    x, y, wide, ang = s["hat"]
    art = hat(1.0 if s.get("big") else 0.0)
    if s.get("big"):
        art = ImageOps.mirror(art)
    r, turn = np.radians(ang), -1 if s.get("big") else 1                             # u to the hero's front, v up, in hat widths of 1
    dx, dy = (xx - x) / wide, (yy - y) / wide
    u, v = (dx * np.cos(r) + dy * np.sin(r)) * turn, dx * np.sin(r) - dy * np.cos(r)
    at = np.array((x + 0.2 * wide * np.sin(r), y - 0.2 * wide * np.cos(r)))          # (x, y) is the middle of the lower edge
    if not s.get("hat_off"):
        head = step(0.62 - np.abs(u), 0, 0.02) * (1 - c.poly(s["keep"]) if "keep" in s else 1)
        edge = -0.075 * (1 - np.clip(u / 0.42, -1, 1) ** 2)                          # the hat's lower edge
        shade = step(v, edge - 0.17, edge - 0.05) * step(0.5 - np.abs(u), 0, 0.12) * head * step(c.a, 100, 200)
        c.rgb = c.rgb * (1 - np.array((0.34, 0.42, 0.34)) * shade[..., None])         # its shadow on hair and forehead
        c.a = c.a * (1 - step(v, 0.02, 0.05) * head)
    if s.get("big"):
        c.stamp(shadow(art), at + SHADOW, wide, ang, behind=True)
    c.stamp(c.soften(art, wide), at, wide, ang)
    h = np.array((-0.3, 0.05)) * wide                                                # holly behind the ear, over band and hair
    at = (x + turn * h[0] * np.cos(r) + h[1] * np.sin(r), y + turn * h[0] * np.sin(r) - h[1] * np.cos(r))
    c.stamp(c.soften(holly(), wide * 0.36), at, wide * 0.36, ang)


POSES = {
    "Idle": dict(face=[(97, 30), (122, 28), (121, 52), (100, 54), (92, 40)],
                 blade=[(48.5, 122.5), (75, 140), (102, 157.5), (125, 170), (141, 191), (118, 187.5), (95, 171), (41, 136.5)],
                 blade_from=(46, 130), blade_to=(140, 190), stripe=14,
                 shield=[(126, 76), (143, 76), (158, 101), (150, 125), (133, 137), (122, 104)],
                 scarf=[(82, 42), (96, 42), (108, 54), (120, 52), (120, 62), (108, 72), (96, 70), (84, 62)],
                 hem=[(46, 119), (56, 129), (67, 134), (77, 136), (90, 129), (102, 119)], fur=3.0,
                 legs=[[(3, 219), (3, 196), (24, 160), (34, 152), (62, 147), (62, 166), (34, 198), (33, 219)],
                       [(88, 219), (88, 196), (96, 162), (105, 150), (130, 144), (130, 165), (110, 185), (110, 196), (130, 219)]],
                 pants=[[(38, 128), (62, 128), (125, 122), (125, 150), (98, 156), (40, 152)]],
                 sleeves=[[(36, 66), (66, 66), (66, 90), (40, 90)], [(100, 72), (122, 72), (124, 104), (104, 104)]],
                 cheeks=[(102.5, 44.5, 3.4), (116.5, 45.5, 2.4)], hat=(103.5, 18.5, 45, 9)),
    "Hit": dict(face=[(88, 38), (116, 36), (114, 56), (96, 58), (86, 48)],
                blade=[(50, 105.5), (75, 122), (100, 137), (128, 146), (145, 163.5), (122, 162), (100, 150), (74, 134), (42, 119.5)],
                blade_from=(46, 113), blade_to=(143, 163), stripe=14,
                shield=[(138, 34.5), (153, 38.5), (159, 65), (157, 94.5), (139, 84), (127, 60)],
                scarf=[(78, 40), (88, 40), (96, 54), (110, 52), (118, 62), (104, 68), (92, 69), (80, 62)],
                hem=[(44, 116), (60, 122), (80, 124), (92, 112), (103, 101)], fur=2.8,
                legs=[[(66, 178), (66, 160), (76, 154), (82, 158), (88, 138), (106, 146), (106, 180), (118, 205), (146, 228), (100, 228), (74, 184)],
                      [(96, 140), (98, 128), (112, 122.5), (140, 122), (138, 134), (118, 142)]],
                pants=[[(50, 122), (84, 116), (100, 100), (136, 114), (134, 126), (100, 130), (88, 140), (84, 162), (72, 162)]],
                sleeves=[[(30, 54), (62, 54), (62, 72), (46, 86), (38, 66)], [(98, 62), (124, 62), (124, 76), (98, 76)]],
                cheeks=[(98, 50, 3.2)], hat=(60, -10, 45, -34), hat_off=1),
    "Atk": dict(face=[(196, 30), (222, 24), (221, 50), (200, 52), (192, 42)],
                blade=[(92, 75), (99, 86), (60, 111), (25, 139), (0, 145), (14, 123.5), (45, 108)],
                blade_from=(96, 80), blade_to=(2, 144), stripe=14,
                shield=[(236, 46), (248, 65), (246, 90), (236, 111), (226, 82), (228, 56)],
                scarf=[(181, 40), (194, 40), (204, 52), (214, 50), (216, 60), (200, 69), (190, 66), (181, 58)],
                hem=[(135, 113), (145, 120), (160, 124), (176, 122), (190, 117), (206, 109)], fur=3.0,
                legs=[[(68, 198), (68, 176), (100, 156), (118, 144), (130, 144), (156, 150), (156, 170), (120, 174), (100, 186), (100, 198)],
                      [(204, 134), (236, 126), (236, 154), (230, 176), (254, 194), (212, 194), (212, 176), (204, 158)]],
                pants=[[(126, 116), (150, 122), (206, 106), (230, 128), (222, 138), (200, 136), (176, 126), (164, 126), (152, 153), (128, 150)]],
                sleeves=[[(134, 54), (180, 54), (170, 66), (134, 72)], [(200, 60), (232, 60), (228, 84), (200, 76)]],
                cheeks=[(203, 44.5, 3.2), (216.5, 44, 2.2)], hat=(202.5, 18.5, 45, 9)),
    "Cast": dict(face=[(64, 44), (86, 34), (85, 58), (70, 62), (60, 52)],
                 blade=[(59.5, 137.5), (80, 149), (105, 164), (136, 179), (150.5, 197), (128, 192), (100, 174), (55, 147.5)],
                 blade_from=(58, 143), blade_to=(149, 196), stripe=14,
                 shield=[(102, 18), (123, 12.5), (146, 26), (154, 43), (124, 45), (102, 36)],
                 scarf=[(55, 58), (66, 60), (78, 62), (89, 56), (91, 66), (84, 77), (70, 74), (58, 66)],
                 hem=[(50, 134), (62, 141), (75, 145), (86, 144.5), (94, 136), (96, 126)], fur=3.0,
                 legs=[[(0, 237), (0, 218), (28, 174), (36, 158), (54, 152), (54, 178), (36, 206), (32, 237)],
                       [(84, 170), (90, 162), (108, 156), (108, 200), (132, 226), (94, 226), (94, 200)]],
                 pants=[[(38, 144), (56, 144), (66, 150), (82, 144), (100, 128), (106, 162), (96, 168), (52, 178), (42, 158)]],
                 sleeves=[[(30, 84), (62, 84), (48, 104), (30, 98)], [(86, 36), (122, 36), (122, 50), (92, 76), (88, 70)]],
                 cheeks=[(69.5, 54, 3.2), (83, 53, 2.0)], hat=(69.5, 35.5, 45, -3),
                 keep=[(92, 0), (170, 0), (170, 60), (92, 60)]),
}
PORTRAIT = dict(
    big=1, face=[(466, 270), (560, 262), (592, 300), (572, 345), (545, 362), (520, 356), (480, 340), (462, 300)],
    blade=[(190, 253), (290, 291), (400, 349), (480, 394), (530, 424), (562, 440), (540, 452), (537, 478), (484, 460), (470, 440), (440, 425), (330, 366), (234, 311)],
    blade_from=(545, 455), blade_to=(191, 254), stripe=50,
    shield=[(347, 370), (310, 455), (327, 570), (402, 549), (455, 522), (472, 440), (480, 400), (474, 384), (452, 357), (400, 348)],
    scarf=[(503, 352), (528, 357), (546, 362), (562, 345), (580, 312), (592, 303), (603, 315), (588, 335), (569, 365), (557, 395), (550, 432), (530, 426), (502, 402), (500, 375)],
    scarf_rb=(72, 92), coat=(16, 178),
    hem=[(400, 641), (425, 657), (455, 679), (480, 690), (500, 689), (530, 674), (565, 657), (590, 649), (611, 651)], fur=11,
    legs=[[(322, 745), (400, 790), (450, 800), (490, 850), (490, 1024), (300, 1024)], [(572, 832), (592, 784), (606, 800), (655, 812), (690, 830), (780, 1024), (640, 1024)]],
    pants=[[(395, 640), (620, 640), (625, 700), (665, 780), (662, 814), (585, 802), (572, 832), (556, 780), (505, 690), (480, 702), (442, 745), (446, 790), (400, 797), (338, 765)]],
    dark=[[(372, 458), (402, 448), (450, 466), (482, 440), (482, 505), (455, 528), (425, 520), (395, 495)], [(636, 445), (748, 450), (742, 516), (660, 512), (650, 500), (728, 490), (712, 452), (650, 470)]],
    sleeves=[],
    cheeks=[(553, 326, 12), (490, 338, 7)], hat=(529, 258, 184, -8), keep=[(0, 262), (400, 262), (400, 600), (0, 600)])
SHADOW = (-10, 6)
SHEET = {"Idle": (0, 0), "Hit": (1, 0), "Atk": (0, 1), "Cast": (1, 1)}


def pose(name: str) -> Image.Image:
    """The hero's original battle sprite, cut out of its atlas (neighbours that reach into the rectangle are dropped)."""
    s = (m.HOT / f"char/char_h001_s0/Char_H001_S0_X0_{name}.asset").read_text(encoding="utf-8")
    atlas = next((m.HOT.parent / "Ripped/Bundled/assets/hotres/char/char_h001_s0/Texture2D").glob("*Char_H001_S0_X0_Atlas*.png"))
    im = Image.open(atlas).convert("RGBA")
    x, y, w, h = (float(v) for v in re.search(r"m_Rect:\n.*\n\s+x: (.*)\n\s+y: (.*)\n\s+width: (.*)\n\s+height: (.*)", s).groups())
    x0, y0, x1, y1 = int(x), int(y), int(x + w + 0.99), int(y + h + 0.99)
    a = np.array(im.crop((x0, im.height - y1, x1, im.height - y0)))
    _, lab, st, _ = cv2.connectedComponentsWithStats((a[..., 3] > 0).astype(np.uint8), connectivity=8)
    a[lab != 1 + np.argmax(st[1:, cv2.CC_STAT_AREA])] = 0
    return Image.fromarray(a)


def figure(name: str) -> Image.Image:
    c = Canvas(pose(name), 4, (30, 70, 12, 6))
    dress(c, POSES[name])
    return c.image()


def portrait() -> Image.Image:
    c = Canvas(Image.open(m.HOT / "sglpic/sglpic_charl/SglPic_CharL_Multiple_H001_S0_X0.png").convert("RGBA"), 1, (0, 0, 0, 0), 1.6)
    dress(c, PORTRAIT)
    return c.image()


if __name__ == "__main__":
    out = m.ROOT / "content/native"
    grid = Image.new("RGBA", (1300, 1280))
    for name, (qx, qy) in SHEET.items():
        im = figure(name)
        a = np.array(im).astype(np.float32)                                          # half size, colours weighted by alpha
        a[..., :3] *= a[..., 3:] / 255
        a = cv2.resize(a, (im.width // 2, im.height // 2), interpolation=cv2.INTER_AREA)
        im = fx.rgba(a[..., :3] / np.maximum(a[..., 3:], 1) * 255, a[..., 3] / 255)
        grid.paste(im, (qx * 650 + 20, (qy + 1) * 640 - im.height))
    grid.save(out / "squire_xmas_sheet.png", optimize=True)
    portrait().save(out / "squire_xmas_portrait.png", optimize=True)

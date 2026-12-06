"""Give the game's fonts empty zero-width glyphs for the name-badge characters.

The server marks staff (and other badge) names with U+2063 + one key character (server/src/names.ts; the client side is
native/Assets/Game/Revival/NameBadges.cs). The game's fonts have none of these characters, so Unity draws them with an OS
fallback font: on Windows the invisible separator came out as a dashed box. With an empty glyph of advance 0 in the font
itself, every Text and InputField shows a marked name as the plain name.

Deterministic: the same input font gives the same bytes (no timestamp update), and a font that already maps all the
characters is left alone, so the import does not touch it again (tools/native_import.py keeps unchanged files' timestamps).

Usage: python -I tools/native_fonts.py <font.ttf> [...]     (the import calls patch_fonts() on native/Assets)
"""
import io
import sys
from pathlib import Path

# NameBadges.Mark and NameBadges.KeyChars
CODEPOINTS = [0x2063, 0x200B, 0x200C, 0x200D, 0x2060, 0x2061, 0x2062, 0x2064, 0x206A, 0x206B, 0x206C, 0x206D, 0x206E, 0x206F]
GLYPH = 'revival.zerowidth'


def patch_font(path: Path) -> bool:
    """Adds the glyph and its mappings; returns whether the file changed."""
    from fontTools.ttLib import TTFont
    from fontTools.pens.ttGlyphPen import TTGlyphPen
    data = path.read_bytes()
    font = TTFont(io.BytesIO(data), recalcTimestamp=False, recalcBBoxes=False)
    tables = [t for t in font['cmap'].tables if t.isUnicode() and t.format != 0]   # format 0 (bytes) cannot hold them
    if not tables:
        return False

    # already done: every code point maps to an empty glyph of advance 0 (fonts whose post table keeps no glyph names give
    # it another name when read back, e.g. uni200B, so the glyph is recognised by what it is)
    def empty(name):
        return name is not None and font['hmtx'][name][0] == 0 and font['glyf'][name].numberOfContours == 0
    if all(empty(t.cmap.get(cp)) for t in tables for cp in CODEPOINTS):
        return False

    order = font.getGlyphOrder() + [GLYPH]
    font.setGlyphOrder(order)
    glyf = font['glyf']
    glyf.glyphOrder = order
    glyf[GLYPH] = TTGlyphPen(None).glyph()   # no contours
    font['hmtx'][GLYPH] = (0, 0)              # advance 0, lsb 0
    if 'vmtx' in font:
        font['vmtx'][GLYPH] = (0, 0)
    font['maxp'].numGlyphs = len(order)
    for t in tables:
        for cp in CODEPOINTS:
            t.cmap[cp] = GLYPH
    out = io.BytesIO()
    font.save(out)
    new = out.getvalue()
    if new == data:
        return False
    path.write_bytes(new)
    return True


def patch_fonts(assets: Path) -> int:
    """Every game .ttf/.otf under assets (TextMesh Pro's own fonts excluded); returns how many changed."""
    n = 0
    for f in sorted([*assets.rglob('*.ttf'), *assets.rglob('*.otf')]):
        if 'TextMesh Pro' in f.parts:
            continue
        if patch_font(f):
            n += 1
    return n


if __name__ == '__main__':
    for p in sys.argv[1:]:
        print(p, 'patched' if patch_font(Path(p)) else 'unchanged')

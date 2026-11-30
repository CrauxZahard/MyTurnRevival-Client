"""Copy a self-contained subset of a ripped Unity project: the given assets plus everything they reference (by GUID), plus all
scripts/plugins and ProjectSettings. For quick test imports of single screens.

Usage: python -I tools/rip_subset.py <ExportedProject> <out_dir> <asset path relative to project> [...]
"""
import os
import re
import shutil
import sys
from pathlib import Path

GUID_RE = re.compile(r'guid: ([0-9a-f]{32})')
YAML_EXT = {'.prefab', '.unity', '.asset', '.mat', '.anim', '.controller', '.overrideController', '.spriteatlas',
            '.mask', '.playable', '.physicMaterial', '.guiskin', '.fontsettings', '.flare', '.renderTexture', '.cubemap'}


def main():
    src, out = Path(sys.argv[1]).resolve(), Path(sys.argv[2]).resolve()
    roots = [src / p for p in sys.argv[3:]]
    if out.exists():
        raise SystemExit(f'{out} exists')
    guid_to_path = {}
    for meta in (src / 'Assets').rglob('*.meta'):
        m = GUID_RE.search(meta.read_text(encoding='utf-8', errors='replace'))
        if m:
            guid_to_path[m.group(1)] = meta.with_suffix('')
    want, todo = set(), list(roots)
    while todo:
        p = todo.pop()
        if p in want or not p.exists():
            continue
        want.add(p)
        if p.is_file() and p.suffix in YAML_EXT:
            for g in set(GUID_RE.findall(p.read_text(encoding='utf-8', errors='replace'))):
                t = guid_to_path.get(g)
                if t is not None:
                    todo.append(t)
    for d in ('Assets/Scripts', 'Assets/Plugins', 'ProjectSettings'):
        if (src / d).exists():
            shutil.copytree(src / d, out / d)
    n = 0
    for p in want:
        if p.is_file():
            for f in (p, Path(str(p) + '.meta')):
                if f.exists():
                    dst = out / f.relative_to(src)
                    dst.parent.mkdir(parents=True, exist_ok=True)
                    shutil.copy2(f, dst)
            n += 1
    print(f'{n} assets (+ scripts, plugins, settings) -> {out}')


if __name__ == '__main__':
    main()

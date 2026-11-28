"""Dump all assets from Unity bundles/files into an output folder.
usage: dump.py <out_dir> <file> [file...]"""
import sys, os, UnityPy
from collections import Counter

out = sys.argv[1]
stats = Counter()
srcs = []
for a in sys.argv[2:]:
    if os.path.isdir(a):
        for r, _, fs in os.walk(a):
            srcs += [os.path.join(r, f) for f in fs if f.endswith('.bundle')]
    else:
        srcs.append(a)
for src in srcs:
    try:
        env = UnityPy.load(src)
    except Exception:
        stats["bundle (load error)"] += 1
        continue
    tag = os.path.basename(src).replace('.bundle', '')
    if len(sys.argv) > 2 and os.path.isdir(sys.argv[2]):
        rel = os.path.relpath(os.path.dirname(src), sys.argv[2])
        tag = os.path.join(rel, tag)
    for path, obj in env.container.items() if env.container else []:
        pass
    for obj in env.objects:
        t = obj.type.name
        try:
            if t in ("Texture2D", "Sprite"):
                d = obj.read()
                name = getattr(d, "m_Name", "") or f"{obj.path_id}"
                p = os.path.join(out, tag, t, name + ".png")
                os.makedirs(os.path.dirname(p), exist_ok=True)
                d.image.save(p)
            elif t == "TextAsset":
                d = obj.read()
                name = d.m_Name or str(obj.path_id)
                p = os.path.join(out, tag, t, name)
                os.makedirs(os.path.dirname(p), exist_ok=True)
                data = d.m_Script
                if isinstance(data, str):
                    data = data.encode("utf-8", "surrogateescape")
                open(p, "wb").write(data)
            elif t == "AudioClip":
                d = obj.read()
                for n, b in d.samples.items():
                    p = os.path.join(out, tag, t, n)
                    os.makedirs(os.path.dirname(p), exist_ok=True)
                    open(p, "wb").write(b)
            elif t == "Font":
                d = obj.read()
                if d.m_FontData:
                    p = os.path.join(out, tag, t, d.m_Name + ".ttf")
                    os.makedirs(os.path.dirname(p), exist_ok=True)
                    open(p, "wb").write(bytes(d.m_FontData))
            else:
                stats[t + " (skipped)"] += 1
                continue
            stats[t] += 1
        except Exception as e:
            stats[t + " (error)"] += 1
for k, v in sorted(stats.items()):
    print(f"{v:6d} {k}")

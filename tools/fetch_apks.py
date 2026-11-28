"""Download the original APKs the builds need into original/ (from the revival server's download mirror) and check them.

The APKs are not kept in the public client repository; this fetches them. Interrupted downloads resume. Files already present
with the right SHA-256 are left alone.

Usage: python -I tools/fetch_apks.py [--mirror URL]   (default mirror: https://myturn.eclip5e.com/usercenter/download/)
"""
import hashlib
import os
import sys
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
MIRROR = 'https://myturn.eclip5e.com/usercenter/download/'
# local name (what tools/rebuild.py and client/build.py expect) -> (file on the mirror, size, SHA-256)
APKS = {
    'MyTurn_2.1_com.zxhd.projectc2_APKPure.apk':
        ('MyTurn-original-2.1-global.apk', 103559467, '22570da370eb956167c560cb4e9f67911ec41becdcf9e78617a044e46ae84817'),
    'NiZhuanHuiHe_CN_2.1_29917.apk':
        ('MyTurn-original-2.1-cn.apk', 508932576, 'd23fa7114c5c5ab20d58dab6c6623215c8e59f34d27af962f184515c365294d9'),
}


def sha256(path: Path) -> str:
    h = hashlib.sha256()
    with open(path, 'rb') as f:
        for b in iter(lambda: f.read(1 << 20), b''):
            h.update(b)
    return h.hexdigest()


def fetch(url: str, dst: Path, size: int):
    part = dst.with_suffix(dst.suffix + '.part')
    have = part.stat().st_size if part.exists() else 0
    if have >= size:
        return part
    req = urllib.request.Request(url, headers={'User-Agent': 'myturn-client-build', **({'Range': f'bytes={have}-'} if have else {})})
    with urllib.request.urlopen(req, timeout=60) as r:
        if have and r.status != 206:  # no resume support: start over
            have = 0
        with open(part, 'ab' if have else 'wb') as f:
            done = have
            while chunk := r.read(1 << 20):
                f.write(chunk)
                done += len(chunk)
                print(f'\r  {done / 1e6:7.1f} / {size / 1e6:.1f} MB', end='', flush=True)
    print()
    return part


def main():
    mirror = MIRROR
    if '--mirror' in sys.argv:
        mirror = sys.argv[sys.argv.index('--mirror') + 1]
    if not mirror.endswith('/'):
        mirror += '/'
    out = ROOT / 'original'
    out.mkdir(exist_ok=True)
    bad = 0
    for local, (remote, size, digest) in APKS.items():
        dst = out / local
        if dst.exists() and dst.stat().st_size == size and sha256(dst) == digest:
            print(f'{local}: present, checksum ok')
            continue
        print(f'{local} <- {mirror}{remote}')
        part = fetch(mirror + remote, dst, size)
        if part.stat().st_size != size or sha256(part) != digest:
            print(f'{local}: checksum mismatch, deleting the download; run again')
            part.unlink()
            bad += 1
            continue
        os.replace(part, dst)
        print(f'{local}: ok')
    sys.exit(1 if bad else 0)


if __name__ == '__main__':
    main()

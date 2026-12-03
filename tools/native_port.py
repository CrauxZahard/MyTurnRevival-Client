"""Start porting stub classes: move them from native/Assets/Game/Generated/ to native/Assets/Game/Ported/ (same relative path,
same .meta, so prefabs keep finding the script). tools/native_import.py then leaves them out of Generated/.

Usage: python -I tools/native_port.py <path relative to Generated/ or a class file name>...
  e.g. python -I tools/native_port.py Assembly-CSharp/Game/Manager/PBNetMgr.cs ClientSocket.cs
"""
import shutil
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
GEN = ROOT / 'native' / 'Assets' / 'Game' / 'Generated'
PORTED = ROOT / 'native' / 'Assets' / 'Game' / 'Ported'


def main():
    for arg in sys.argv[1:]:
        hits = [GEN / arg] if (GEN / arg).is_file() else sorted(GEN.rglob(arg))
        if len(hits) != 1:
            sys.exit(f'{arg}: {len(hits)} matches ' + ' '.join(str(h.relative_to(GEN)) for h in hits[:10]))
        src = hits[0]
        rel = src.relative_to(GEN)
        dst = PORTED / rel
        if dst.exists():
            print(f'{rel}: already ported')
            continue
        dst.parent.mkdir(parents=True, exist_ok=True)
        shutil.move(src, dst)
        if Path(str(src) + '.meta').exists():   # plain (non-MonoBehaviour) classes may have none
            shutil.move(str(src) + '.meta', str(dst) + '.meta')
        print(f'{rel} -> Ported/')


if __name__ == '__main__':
    main()

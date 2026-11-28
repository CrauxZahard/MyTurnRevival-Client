"""Replace the video of a VideoClip bundle (the tutorial cinematics) with another file.

Unity keeps the video bytes in the bundle's .resource stream; the VideoClip points at them (m_ExternalResources offset/size).
The new video goes into that stream and the size is updated; the bundle is written uncompressed like the original
(hotres/uncompressed/*.bundle).

Usage: python -I tools/video_bundle.py <in.bundle> <video file> <out.bundle>
"""
import sys

import UnityPy
from UnityPy.streams import EndianBinaryReader


def replace_video(src, video, dst):
    with open(src, 'rb') as f:  # from memory: the caller replaces src afterwards (Windows can't delete an open file)
        env = UnityPy.load(f.read())
    data = open(video, 'rb').read()
    clips = [o for o in env.objects if o.type.name == 'VideoClip']
    if len(clips) != 1:
        raise SystemExit(f'{src}: expected one VideoClip, found {len(clips)}')
    obj = clips[0]
    tree = obj.read_typetree()
    res = tree['m_ExternalResources']
    name = res['m_Source'].split('/')[-1]
    files = env.file.files
    if name not in files:
        raise SystemExit(f'{src}: resource {name} not in the bundle ({list(files)})')
    old = files[name]
    new = EndianBinaryReader(data)
    for a in ('flags', 'name'):  # the bundle writer reads these from each entry
        if hasattr(old, a):
            setattr(new, a, getattr(old, a))
    files[name] = new
    res['m_Offset'] = 0
    res['m_Size'] = len(data)
    obj.save_typetree(tree)
    out = env.file.save(packer='none')
    open(dst, 'wb').write(out)
    return len(data)


if __name__ == '__main__':
    n = replace_video(sys.argv[1], sys.argv[2], sys.argv[3])
    print(f'{sys.argv[3]}: video {n} bytes')

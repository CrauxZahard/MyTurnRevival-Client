"""Battle maps with a 3D scene of their own: content/native/boards/<Name>/ (board.prefab, its meshes, materials, pictures and shader, all with
their .meta files) -> content/native/maps/<Name>/<platform>.bundle, which tools/native_fast_update.py ships like the repainted maps.

Needs Unity, but only for the board: a throw-away project outside this one, under a minute per platform and no full content build. The bundles are
kept in git, so nobody else has to build them. board.prefab needs a child "Location" (PvpScene hangs the curtain there); the board brings its
own curtain, so an empty one is added.

Usage: python -I tools/native_board.py Christmas2026
"""
import json
import os
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(ROOT / 'tools'))
from native_build import NO_WINDOW, UNITY  # noqa: E402

PLATFORMS = {'Android': 'Android', 'StandaloneWindows64': 'Win64'}
MAKE = '''using System;
using UnityEditor;
using UnityEngine;
public static class Make
{
    public static void Build()
    {
        var empty = new GameObject("Curtain");
        PrefabUtility.SaveAsPrefabAsset(empty, "Assets/board/Curtain.prefab");
        UnityEngine.Object.DestroyImmediate(empty);
        if (AssetDatabase.LoadAssetAtPath<GameObject>("Assets/board/board.prefab").transform.Find("Location") == null) throw new Exception("no Location");
        string dir = "assets/hotres/battleground/battleground_NAME";
        var made = BuildPipeline.BuildAssetBundles("out", new[] { new AssetBundleBuild { assetBundleName = dir + ".bundle",
            assetNames = new[] { "Assets/board/board.prefab", "Assets/board/Curtain.prefab" },
            addressableNames = new[] { dir + "/battleground_NAME.prefab", dir + "/curtain/battleground_NAMEcurtain.prefab" } } },
            BuildAssetBundleOptions.ChunkBasedCompression, EditorUserBuildSettings.activeBuildTarget);
        if (made == null) throw new Exception("bundle build failed");
    }
}
'''


def main():
    name = sys.argv[1]
    src, out = ROOT / 'content' / 'native' / 'boards' / name, ROOT / 'content' / 'native' / 'maps' / name
    with tempfile.TemporaryDirectory(prefix='board_', ignore_cleanup_errors=True) as tmp:
        p = Path(tmp)
        shutil.copytree(src, p / 'Assets' / 'board', ignore=shutil.ignore_patterns('*.md'))
        for d in ('Assets/Editor', 'Packages', 'ProjectSettings', 'out'):
            (p / d).mkdir(parents=True)
        (p / 'Assets/Editor/Make.cs').write_text(MAKE.replace('NAME', name.lower()), encoding='utf-8')
        (p / 'Packages/manifest.json').write_text(json.dumps({'dependencies': {'com.unity.modules.assetbundle': '1.0.0'}}), encoding='utf-8')
        shutil.copy2(ROOT / 'native/ProjectSettings/ProjectVersion.txt', p / 'ProjectSettings')
        out.mkdir(parents=True, exist_ok=True)
        for folder, target in PLATFORMS.items():
            log = p / f'{target}.log'
            r = subprocess.run([UNITY, '-batchmode', '-quit', '-nographics', '-projectPath', str(p), '-buildTarget', target, '-executeMethod', 'Make.Build',
                                '-logFile', str(log)], creationflags=NO_WINDOW, stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
            made = p / 'out/assets/hotres/battleground' / f'battleground_{name.lower()}.bundle'
            if r.returncode or not made.exists():
                sys.exit(f'{target} failed (exit {r.returncode}):\n' + '\n'.join(log.read_text(encoding='utf-8', errors='replace').splitlines()[-30:]))
            data = made.read_bytes()
            for secret in (os.environ.get('USERNAME', ''), str(p), 'AppData'):
                if secret and secret.lower().encode() in data.lower():
                    sys.exit(f'{target}: the bundle contains "{secret}"')
            (out / f'{folder}.bundle').write_bytes(data)
            made.unlink()
            print(f'{folder}: {len(data)} B')
    (out / 'map.json').write_text(json.dumps({'board': name}, indent=1) + '\n', encoding='utf-8', newline='\n')


if __name__ == '__main__':
    main()

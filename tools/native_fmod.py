"""Install FMOD for Unity 2.00.09 (the version the 2.1 client shipped: libfmod*.so 2.00.09, banks built with FMOD Studio
2.00) into the native project: native/Assets/Plugins/FMOD (gitignored: FMOD's EULA allows shipping it in the game, not
republishing the SDK, so each checkout installs it from the package).

  python -I tools/native_fmod.py <path to fmodstudio20009.unitypackage>      (fmod.com, "FMOD for Unity" 2.00.09)

What goes in (the runtime the original used, in the player/shell, not in the hot-update assembly: HybridCLR does not
run P/Invoke from hot-update code):
  - src/Runtime (FMODUnity: RuntimeManager, Settings, StudioListener, ...), src/Runtime/wrapper (fmod*.cs), Timeline
  - addons/ResonanceAudio/Scripts (the original had FmodResonanceAudio too)
  - lib/win/x86_64, lib/android/arm64-v8a + armeabi-v7a + fmod.jar (org.fmod.FMOD: RuntimeManager initialises FMOD with
    the activity through it), with the package's import settings (.meta)
  - FMODUnity.asmdef (Game references it), Resources/FMODStudioSettings.asset = the original's settings (decoded from
    the 2.1 player data: project "MytrunFmod", BankLoadType None: the game loads its banks itself from the bundles)
Patched: RuntimeUtils.EnforceLibraryOrder loads the libraries through native/Assets/Plugins/Android/NativeLibs.java
(see there; Unity 6 runs the player on a native thread).
Not installed: the editor integration (event browser, bank import; the banks come from the asset bundles), other
platforms, fmodplugins.cpp (iOS).
tools/native_import.py drops the rip's FMOD stubs and points scene references at these scripts.
"""
import shutil
import sys
import tarfile
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
DEST = ROOT / 'native' / 'Assets' / 'Plugins' / 'FMOD'
KEEP = ('Assets/Plugins/FMOD/src/Runtime/', 'Assets/Plugins/FMOD/addons/ResonanceAudio/Scripts/',
        'Assets/Plugins/FMOD/lib/win/x86_64/', 'Assets/Plugins/FMOD/lib/android/arm64-v8a/',
        'Assets/Plugins/FMOD/lib/android/armeabi-v7a/', 'Assets/Plugins/FMOD/lib/android/fmod.jar',
        'Assets/Plugins/FMOD/LICENSE.TXT')
SKIP = ('fmodplugins.cpp',)
SETTINGS_GUID = 'eef8d824ea7b63742966aaa0e94ac383'   # src/Runtime/Settings.cs in the 2.00.09 package

# The original FMODStudioSettings (2.1 player data, resources: "fmodstudiosettings"), platform ids = Settings.FMODPlatform
ORIGINAL_SETTINGS = {
    'HasSourceProject': 1, 'HasPlatforms': 1, 'sourceProjectPath': 'MytrunFmod/Mytrun Fmod.fspro',
    'sourceBankPath': 'MytrunFmod\\Build', 'SourceBankPathUnformatted': '', 'AutomaticEventLoading': 0,
    'BankLoadType': 2, 'AutomaticSampleLoading': 0, 'EncryptionKey': '', 'ImportType': 0, 'TargetAssetPath': 'FmodAudio',
    'LoggingLevel': 2,
    'SpeakerModeSettings': [(2, 3), (20, 3)],
    'SampleRateSettings': [(1, 48000), (2, 0), (20, 0)],
    'LiveUpdateSettings': [(1, 0), (2, 0), (20, 0), (3, 0)],
    'OverlaySettings': [(1, 0), (2, 0), (20, 0), (3, 0)],
    'LoggingSettings': [(1, 1), (2, 0), (20, 0)],
    'BankDirectorySettings': [(2, 'Desktop')],
    'VirtualChannelSettings': [(1, 1024), (2, 128), (20, 128)],
    'RealChannelSettings': [(1, 256), (2, 32), (20, 32)],
    'Plugins': [], 'MasterBanks': ['Master'],
    'Banks': ['Bnk_H001', 'Bnk_H002', 'Bnk_H003', 'Bnk_H004', 'Bnk_H006', 'Bnk_H007', 'Bnk_H008', 'Bnk_H010', 'Bnk_H014',
              'Bnk_H015', 'Bnk_H016', 'Bnk_H020', 'Bnk_H021', 'Bnk_H022', 'Bnk_H023', 'Bnk_H024', 'Bnk_H025', 'Bnk_H026',
              'Bnk_H028', 'Bnk_H029', 'Bnk_H030', 'Bnk_H031', 'Bnk_H032', 'Bnk_H033', 'Bnk_H036', 'Bnk_H040', 'Bnk_H041',
              'Bnk_H042', 'Bnk_H043', 'Bnk_H044', 'Bnk_H050', 'Bnk_H056', 'Main', 'Music', 'Ui'],
    'BanksToLoad': [], 'LiveUpdatePort': 9264,
}

ASMDEF = '''{
    "name": "FMODUnity",
    "rootNamespace": "",
    "references": [
        "Unity.Timeline"
    ],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": true,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}
'''


def yaml_str(s):
    return "''" if s == '' else ("'" + s.replace("'", "''") + "'" if any(c in s for c in ':#\\{}[],&*?|<>=!%@`') else s)


def settings_asset():
    s = ORIGINAL_SETTINGS
    lines = ['%YAML 1.1', '%TAG !u! tag:unity3d.com,2011:', '--- !u!114 &11400000', 'MonoBehaviour:',
             '  m_ObjectHideFlags: 0', '  m_CorrespondingSourceObject: {fileID: 0}', '  m_PrefabInstance: {fileID: 0}',
             '  m_PrefabAsset: {fileID: 0}', '  m_GameObject: {fileID: 0}', '  m_Enabled: 1', '  m_EditorHideFlags: 0',
             f'  m_Script: {{fileID: 11500000, guid: {SETTINGS_GUID}, type: 3}}', '  m_Name: FMODStudioSettings',
             '  m_EditorClassIdentifier: ', '  SwitchSettingsMigration: 1']
    for k, v in s.items():
        if isinstance(v, list):
            if not v:
                lines.append(f'  {k}: []')
                continue
            lines.append(f'  {k}:')
            for item in v:
                if isinstance(item, tuple):
                    lines.append(f'  - Platform: {item[0]}')
                    lines.append(f'    Value: {yaml_str(item[1]) if isinstance(item[1], str) else item[1]}')
                else:
                    lines.append(f'  - {yaml_str(item)}')
        elif isinstance(v, str):
            lines.append(f'  {k}: {yaml_str(v)}')
        else:
            lines.append(f'  {k}: {v}')
    return '\n'.join(lines) + '\n'


def meta(guid, folder=False):
    return (f'fileFormatVersion: 2\nguid: {guid}\n' + ('folderAsset: yes\n' if folder else '') +
            'DefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')


def main():
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    pkg = Path(sys.argv[1])
    with tempfile.TemporaryDirectory() as tmp:
        with tarfile.open(pkg, 'r:gz') as t:
            t.extractall(tmp, filter='data')
        if DEST.exists():
            shutil.rmtree(DEST)
        n = 0
        for d in Path(tmp).iterdir():
            pn = d / 'pathname'
            if not pn.exists() or not (d / 'asset').exists():
                continue
            path = pn.read_text(encoding='utf-8').splitlines()[0].strip()
            if not path.startswith(KEEP) or path.endswith(SKIP):
                continue
            dst = DEST / path[len('Assets/Plugins/FMOD/'):]
            dst.parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(d / 'asset', dst)
            if (d / 'asset.meta').exists():
                shutil.copyfile(d / 'asset.meta', Path(str(dst) + '.meta'))
            n += 1
    if n < 20:
        sys.exit(f'{pkg}: only {n} files matched; is this the FMOD for Unity 2.00.09 package?')
    # Android: RuntimeUtils.EnforceLibraryOrder loads libfmod/libfmodstudio with java.lang.System.loadLibrary through JNI.
    # From Unity 6's main thread (a native thread under GameActivity) that searches the system namespace and fails;
    # native/Assets/Plugins/Android/NativeLibs.java does the same System.loadLibrary as a class of the app.
    ru = DEST / 'src' / 'Runtime' / 'RuntimeUtils.cs'
    src = ru.read_text(encoding='utf-8')
    old_call = 'new AndroidJavaClass("java.lang.System");'
    if src.count(old_call) != 1:
        sys.exit(f'{ru}: expected one {old_call} (FMOD for Unity 2.00.09)')
    ru.write_text(src.replace(old_call, 'new AndroidJavaClass("com.eclip5e.revival.NativeLibs");   // REVIVAL: tools/native_fmod.py'),
                  encoding='utf-8')
    (DEST / 'FMODUnity.asmdef').write_text(ASMDEF, encoding='utf-8')
    res = DEST / 'Resources'
    res.mkdir(exist_ok=True)
    (res / 'FMODStudioSettings.asset').write_text(settings_asset(), encoding='utf-8')
    (res / 'FMODStudioSettings.asset.meta').write_text(
        'fileFormatVersion: 2\nguid: 6b1c1f0d1a2e4b3c9d8e7f6a5b4c3d21\nNativeFormatImporter:\n  externalObjects: {}\n'
        '  mainObjectFileID: 11400000\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n', encoding='utf-8')
    print(f'FMOD 2.00.09: {n} files -> {DEST.relative_to(ROOT)} (+ FMODUnity.asmdef, Resources/FMODStudioSettings.asset)')


if __name__ == '__main__':
    main()

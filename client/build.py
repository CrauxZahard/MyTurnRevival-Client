"""Build a patched, re-signed My Turn client APK from the original 2.1 APK.

Usage: python -I client/build.py [dev|release]

Profiles are in PROFILES below. Steps:
 1. apktool decode original/…2.1….apk -> work/client_build/<profile>/src
 2. patch global-metadata.dat string literals (login host, port, scheme) + arm64 native patches (client/native_patches.py)
    + payments: FYCombine doPay -> client/smali/RevivalPay.smali (crystals on our server, no real money)
    + user center / contact support -> website: client/smali/RevivalWeb.smali
    + game-socket relay: client/java RevivalNet (127.0.0.1 -> WebSocket), started in ProjectCActivity.onCreate
    + boot splash: splash_2 (developer logo) in data.unity3d -> content/splash/splash_2.png (revival notice; Feiyu stays)
 3. rename the Android package (manifest package, provider authorities, package-scoped permissions) and the app label
 4. apktool build -> zipalign -> apksigner (dev: auto-generated client/keys/dev.jks, release: keystore from env, never in git)
Output: dist/client/MyTurn-<profile>.apk
"""
import os
import re
import shutil
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(ROOT / 'client'))
from patch_metadata import patch  # noqa: E402
import native_patches  # noqa: E402

ORIGINAL_APK = ROOT / 'original' / 'MyTurn_2.1_com.zxhd.projectc2_APKPure.apk'
APKTOOL = ROOT / 'tools' / 'bin' / 'apktool.jar'
BUILD_TOOLS = ROOT / 'tools' / 'bin' / 'android-14'
OLD_PKG = 'com.zxhd.projectc'

# App version of the revival client (continues the original 2.1): shown by Android and on the download page. The login
# screen shows the *content* version (content/res_version.txt, 3.0.x, bumped with every content update).
APP_VERSION = '3.0.5'
APP_VERSION_CODE = 30105  # must keep growing (Android refuses to install a lower code over a higher one); 2.1 was 30014

# Android target API. The original targets 29 (Android 10), which makes Play Protect warn on install ("built for an older
# version of Android"). 35 is Google's current requirement. Needs: android:exported on every component with an intent filter
# (Android 12+; only ProjectCActivity lacked it), app-specific storage only (the game uses getExternalFilesDir).
TARGET_SDK = 35

# Literals patched in every profile. LoginLayer.CreateVersionInfo formats "{0} {1} ({2})  {3}" = OS, content version,
# build code 30014, build date 2021/10/14; the revival shows just "v<content version>", e.g. "v3.0.1".
COMMON_LITERALS = {'{0} {1} ({2})  {3}': 'v{1}'}
# The revival server the release build talks to (usercenter HTTPS on 443, game socket over wss://<host>/ws). MT_SERVER_HOST
# points a build at another server.
SERVER_HOST = os.environ.get('MT_SERVER_HOST', 'myturn.eclip5e.com')

PROFILES = {
    # Android emulator -> host PC is 10.0.2.2; plain HTTP usercenter on :10819 (local server/).
    'dev': {
        'literals': {'mtlogin.feiyuapi.com': '10.0.2.2'},
        'package': 'com.eclip5e.myturn.dev',
        'label': 'My Turn (dev)',
        'debuggable': True,  # lets `adb shell run-as` inspect the app's files
        'pay_url': 'http://10.0.2.2:10819/usercenter/pay',
        'site_url': f'https://{SERVER_HOST}',
        # game-socket relay (client/java RevivalNet): used when the server's loginWeb says 127.0.0.1 (MT_PUBLIC_GAME_HOST);
        # with the default 10.0.2.2 the client talks raw TCP to the dev server as before
        'ws_url': 'ws://10.0.2.2:10822/ws',
    },
    # Production: HTTPS through the Cloudflare tunnel on 443.
    'release': {
        'literals': {'mtlogin.feiyuapi.com': SERVER_HOST, ':10819': ':443', 'http://': 'https://'},
        'package': 'com.eclip5e.myturn',
        'label': 'My Turn',
        'pay_url': f'https://{SERVER_HOST}/usercenter/pay',
        'site_url': f'https://{SERVER_HOST}',
        'ws_url': f'wss://{SERVER_HOST}/ws',  # Cloudflare tunnel -> server ws.ts; server sets MT_PUBLIC_GAME_HOST=127.0.0.1
    },
}


def run(*cmd, **kw):
    print('$', ' '.join(str(c) for c in cmd))
    subprocess.run([str(c) for c in cmd], check=True, **kw)


def rename_package(src: Path, new_pkg: str, label: str):
    man = src / 'AndroidManifest.xml'
    t = man.read_text(encoding='utf-8')
    t = t.replace(f'package="{OLD_PKG}"', f'package="{new_pkg}"', 1)
    # Package-scoped names must change too, or two installs collide: provider authorities and custom permissions.
    t = re.sub(r'(android:authorities="[^"]*?)' + re.escape(OLD_PKG) + r'\.', lambda m: m.group(1) + new_pkg + '.', t)
    t = re.sub(r'(<(?:uses-)?permission android:name=")' + re.escape(OLD_PKG) + r'\.', lambda m: m.group(1) + new_pkg + '.', t)
    # The (switched off) Facebook SDK's provider is named after the Facebook app id, not the package: dev and release would
    # collide (INSTALL_FAILED_CONFLICTING_PROVIDER), so it gets a package-scoped name too.
    t = re.sub(r'android:authorities="com\.facebook\.app\.FacebookContentProvider\d+"',
               f'android:authorities="{new_pkg}.FacebookContentProvider"', t)
    man.write_text(t, encoding='utf-8')
    # Keep the resource table's package name (smali R classes reference it); only the manifest package is renamed.
    yml = src / 'apktool.yml'
    y = yml.read_text(encoding='utf-8')
    if 'renameManifestPackage' in y:
        y = re.sub(r'renameManifestPackage:.*', f'renameManifestPackage: {new_pkg}', y)
    else:
        y = re.sub(r'(packageInfo:\s*\n)', rf'\1  renameManifestPackage: {new_pkg}\n', y)
    yml.write_text(y, encoding='utf-8')
    for strings in src.glob('res/values*/strings.xml'):
        s = strings.read_text(encoding='utf-8')
        s2 = re.sub(r'(<string name="app_name">)[^<]*(</string>)', rf'\g<1>{label}\g<2>', s)
        if s2 != s:
            strings.write_text(s2, encoding='utf-8')


def embed_bundles(src: Path):
    """Ship every CDN bundle inside the APK (as the CN 1.6 build did). The client reads bundles from the APK when they are not
    in persistentDataPath, and the hot-update flow itself needs UI bundles (confirm dialog) before it can download anything.
    Bundles must be stored uncompressed so Unity can read them in place."""
    cdn = ROOT / 'dist' / 'res' / 'Assetbundles' / 'Android'
    if not (cdn / 'updateFiles').exists():
        raise SystemExit('run cdn/build.py first')
    dst_root = src / 'assets' / 'Assetbundles' / 'Android'
    n = 0
    for f in cdn.rglob('*.bundle'):
        rel = f.relative_to(cdn)
        d = dst_root / rel
        # Overwrite the APK's own copy too (cfg.bundle/lua.bundle are rebuilt; a stale cfg version makes the client wipe its
        # downloads on every start).
        if not d.exists() or d.stat().st_size != f.stat().st_size or d.read_bytes() != f.read_bytes():
            d.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(f, d)
            n += 1
    yml = src / 'apktool.yml'
    y = yml.read_text(encoding='utf-8')
    if '\n- bundle\n' not in y:
        y = y.replace('doNotCompress:\n', 'doNotCompress:\n- bundle\n', 1)
        yml.write_text(y, encoding='utf-8')
    print(f'embedded {n} bundles')


def patch_splash(src: Path):
    """Swap the second boot logo (Texture2D splash_2 in data.unity3d) for content/splash/splash_2.png (tools/make_splash.py).
    The texture keeps its size and format slot; the pixels go inline (RGBA32) instead of the .resS stream."""
    import UnityPy  # repo venv (pc/dev.py runs builds with it)
    from PIL import Image
    from UnityPy.enums import TextureFormat
    data = src / 'assets' / 'bin' / 'Data' / 'data.unity3d'
    png = ROOT / 'content' / 'splash' / 'splash_2.png'
    env = UnityPy.load(data.read_bytes())
    img = Image.open(png).convert('RGBA')
    done = 0
    for o in env.objects:
        if o.type.name == 'Texture2D':
            tex = o.read()
            if tex.m_Name != 'splash_2':
                continue
            if img.size != (tex.m_Width, tex.m_Height):
                raise SystemExit(f'{png}: size {img.size} != {(tex.m_Width, tex.m_Height)}')
            tex.set_image(img, target_format=TextureFormat.RGBA32, mipmap_count=1)
            sd = getattr(tex, 'm_StreamData', None)
            if sd is not None:
                sd.path, sd.offset, sd.size = '', 0, 0
            tex.save()
            done += 1
    if done != 1:
        raise SystemExit(f'splash_2 not found in {data}')
    data.write_bytes(env.file.save(packer='lz4'))
    print('splash_2 replaced')


PAY_CALL = """    invoke-static {}, Lcom/stars/combine/FYCombine;->getInstance()Lcom/stars/combine/FYCombine;

    move-result-object v2

    invoke-virtual {v2, v1}, Lcom/stars/combine/FYCombine;->doPay(Lcom/stars/combine/model/FYCombinePayInfo;)V"""


def patch_payments(src: Path, pay_url: str):
    """No real money: FYCombine.bridgeCallFunc("doPay") hands the order JSON (v0) to RevivalPay, which posts it to our
    usercenter (crystals are charged there) instead of opening the Feiyu payment SDK."""
    fy = src / 'smali_classes2' / 'com' / 'stars' / 'combine' / 'FYCombine.smali'
    text = fy.read_text(encoding='utf-8')
    if text.count(PAY_CALL) != 1:
        raise SystemExit('FYCombine doPay call site not found exactly once')
    fy.write_text(text.replace(PAY_CALL, '    invoke-static {v0}, Lcom/eclip5e/myturn/RevivalPay;->pay(Lorg/json/JSONObject;)V'),
                  encoding='utf-8')
    dst = src / 'smali_classes2' / 'com' / 'eclip5e' / 'myturn' / 'RevivalPay.smali'
    dst.parent.mkdir(parents=True, exist_ok=True)
    dst.write_text((ROOT / 'client' / 'smali' / 'RevivalPay.smali').read_text(encoding='utf-8').replace('__PAY_URL__', pay_url),
                   encoding='utf-8')
    print('payments -> crystals via', pay_url)


LINK_CALLS = {
    # (smali file, original call) -> RevivalWeb method
    ('com/stars/combine/FYCombine.smali',
     '    invoke-virtual {v2, v1}, Lcom/stars/combine/FYCombine;->doUserCenter(Lcom/stars/combine/model/FYCombineUserCenterInfo;)V'):
        'userCenter',
    ('com/stars/service/FYService.smali',
     '    invoke-virtual {p0, p1}, Lcom/stars/service/FYService;->showService(Lcom/stars/service/model/FYServiceInfo;)V'):
        'support',
}


# Third-party SDKs the revival doesn't use: their code is deleted, their manifest components and permissions removed.
# Kept on purpose: Feiyu (com/stars; the bridge is still called), Google Play Services (referenced by Feiyu code paths),
# Adjust (the game's C# calls its Java classes directly; it never starts without an app token and sends nothing), UniWebView.
SDK_DIRS = ['com/facebook', 'bolts', 'com/google/firebase', 'com/firebase', 'com/tencent/bugly', 'com/android/billingclient']
# manifest components (android:name prefixes) and meta-data to drop
SDK_COMPONENTS = ('com.facebook.', 'com.google.firebase.', 'com.firebase.', 'com.google.android.gms.measurement.',
                  'com.google.android.gms.auth.api.signin.', 'com.adjust.sdk.', 'com.android.billingclient.',
                  'com.tencent.bugly.')
SDK_META = ('com.facebook.sdk.', 'com.google.firebase.')
DROP_PERMISSIONS = ['android.permission.READ_PHONE_STATE', 'android.permission.READ_EXTERNAL_STORAGE',
                    'android.permission.WRITE_EXTERNAL_STORAGE', 'android.permission.CHANGE_WIFI_STATE',
                    'android.permission.ACCESS_WIFI_STATE', 'com.android.vending.BILLING',
                    'com.google.android.finsky.permission.BIND_GET_INSTALL_REFERRER_SERVICE',
                    'com.google.android.c2dm.permission.RECEIVE']


def strip_sdks(src: Path):
    """Remove the analytics / crash-report / social / billing SDKs (Facebook, Firebase, Bugly, Google billing): they only
    phoned home (Facebook app events, Firebase Analytics, Bugly crash reports) or served Feiyu features that are gone."""
    # the game's own Java: no Facebook/Firebase start-up or event logging
    app = next(src.glob('smali*/com/zxhd/projectc/GameApplication.smali'))
    t = app.read_text(encoding='utf-8')
    for line in ('invoke-static {p0}, Lcom/facebook/appevents/AppEventsLogger;->activateApp(Landroid/app/Application;)V',
                 'invoke-static {v0}, Lcom/facebook/FacebookSdk;->setIsDebugEnabled(Z)V',
                 'sget-object v0, Lcom/facebook/LoggingBehavior;->APP_EVENTS:Lcom/facebook/LoggingBehavior;',
                 'invoke-static {v0}, Lcom/facebook/FacebookSdk;->addLoggingBehavior(Lcom/facebook/LoggingBehavior;)V'):
        if line not in t:
            raise SystemExit(f'GameApplication: {line[:60]} not found')
        t = t.replace(line, '# revival (strip_sdks): ' + line.split(',')[-1].strip(), 1)
    app.write_text(t, encoding='utf-8')
    util = next(src.glob('smali*/com/zxhd/projectc/AndroidUtil.smali'))
    t = util.read_text(encoding='utf-8')
    for sig in ('InitFaceBookLogger(Landroid/content/Context;)V', 'SetLogger(Ljava/lang/String;)V',
                'SetParamLogger(Ljava/lang/String;F)V', 'SetParmsLogger(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V'):
        start = t.find(f'.method public static {sig}')
        end = t.find('.end method', start)
        if start < 0:
            raise SystemExit(f'AndroidUtil.{sig} not found')
        t = t[:start] + f'.method public static {sig}\n    .locals 0\n\n    # revival (strip_sdks): no analytics\n    return-void\n' + t[end:]
    t = t.replace('Lcom/facebook/appevents/AppEventsLogger;', 'Ljava/lang/Object;').replace(
        'Lcom/google/firebase/analytics/FirebaseAnalytics;', 'Ljava/lang/Object;')  # the two (now unused) static fields
    util.write_text(t, encoding='utf-8')
    # code
    n = 0
    for d in SDK_DIRS:
        for root in src.glob('smali*'):
            p = root / d
            if p.is_dir():
                n += sum(1 for _ in p.rglob('*.smali'))
                shutil.rmtree(p)
    # manifest
    man = src / 'AndroidManifest.xml'
    t = man.read_text(encoding='utf-8')
    names = '|'.join(re.escape(x) for x in SDK_COMPONENTS)
    comps = 0
    for tag in ('activity', 'activity-alias', 'service', 'receiver', 'provider'):
        pat = re.compile(r'\s*<%s\b[^>]*android:name="(?:%s)[^"]*"[^>]*?(?:/>|>.*?</%s>)' % (tag, names, tag), re.S)
        t, k = pat.subn('', t)
        comps += k
    t, k = re.subn(r'\s*<meta-data android:name="(?:%s)[^"]*"[^>]*/>' % '|'.join(re.escape(x) for x in SDK_META), '', t)
    perms = 0
    for perm in DROP_PERMISSIONS:
        t, c = re.subn(r'\s*<uses-permission android:name="%s"[^>]*/>' % re.escape(perm), '', t)
        perms += c
    man.write_text(t, encoding='utf-8')
    print(f'SDKs stripped: {n} classes, {comps} manifest components, {k} meta-data, {perms} permissions')


def patch_phone_listener(src: Path):
    """Unity 2018's UnityPlayer.addPhoneCallListener (called from native audio code to pause during phone calls) registers a
    PhoneStateListener for LISTEN_CALL_STATE. From target API 31 that needs READ_PHONE_STATE (compat change 157233955,
    ENABLE_GET_CALL_STATE_PERMISSION_PROTECTION); without it the call throws inside a JNI call and the engine waits forever
    (grey screen after start-up step 101, found by toggling compat changes). The method becomes a no-op: no permission
    prompt for players; Android's audio focus still quiets the game during calls."""
    f = src / 'smali_classes2' / 'com' / 'unity3d' / 'player' / 'UnityPlayer.smali'
    t = f.read_text(encoding='utf-8')
    start = t.find('.method protected addPhoneCallListener()V')
    end = t.find('.end method', start)
    if start < 0 or 'PhoneStateListener;I)V' not in t[start:end]:
        raise SystemExit('UnityPlayer.addPhoneCallListener not found')
    t = t[:start] + ('.method protected addPhoneCallListener()V\n    .locals 0\n\n'
                     '    # revival: no call-state listener (client/build.py patch_phone_listener)\n    return-void\n') + t[end:]
    f.write_text(t, encoding='utf-8')
    print('UnityPlayer.addPhoneCallListener -> no-op')


def patch_links(src: Path, site_url: str):
    """User center (settings / login) and Contact support open the revival website instead of the dead Feiyu SDK pages
    (client/smali/RevivalWeb.smali; the native patches in native_patches.py let the calls reach Java with the SDK off)."""
    for (rel, call), method in LINK_CALLS.items():
        f = src / 'smali_classes2' / rel
        text = f.read_text(encoding='utf-8')
        if text.count(call) != 1:
            raise SystemExit(f'{rel}: call site not found exactly once')
        f.write_text(text.replace(call, f'    invoke-static {{}}, Lcom/eclip5e/myturn/RevivalWeb;->{method}()V'), encoding='utf-8')
    dst = src / 'smali_classes2' / 'com' / 'eclip5e' / 'myturn' / 'RevivalWeb.smali'
    dst.parent.mkdir(parents=True, exist_ok=True)
    dst.write_text((ROOT / 'client' / 'smali' / 'RevivalWeb.smali').read_text(encoding='utf-8').replace('__SITE_URL__', site_url),
                   encoding='utf-8')
    print('user center / support ->', site_url)


RELAY_PORT = 10820  # 127.0.0.1 port of the in-app relay; the server's MT_PUBLIC_GAME_PORT must match


def patch_net(src: Path, ws_url: str) -> Path:
    """Game-socket relay: compile client/java/.../RevivalNet.java (java.* only, so no android.jar) with the profile's
    WebSocket URL, dex it with d8, and start it first thing in ProjectCActivity.onCreate. Returns the dex to add to the APK."""
    out = src.parent / 'relay'
    shutil.rmtree(out, ignore_errors=True)
    (out / 'java' / 'com' / 'eclip5e' / 'myturn').mkdir(parents=True)
    (out / 'classes').mkdir()
    (out / 'dex').mkdir()
    java = (ROOT / 'client' / 'java' / 'com' / 'eclip5e' / 'myturn' / 'RevivalNet.java').read_text(encoding='utf-8')
    java = java.replace('__WS_URL__', ws_url).replace('__LISTEN_PORT__', str(RELAY_PORT))
    jf = out / 'java' / 'com' / 'eclip5e' / 'myturn' / 'RevivalNet.java'
    jf.write_text(java, encoding='utf-8')
    run('javac', '--release', '8', '-Xlint:-options', '-d', out / 'classes', jf)
    classes = sorted((out / 'classes').rglob('*.class'))
    run(BUILD_TOOLS / 'd8.bat', '--release', '--min-api', '21', '--output', out / 'dex', *classes)

    act = src / 'smali_classes2' / 'com' / 'zxhd' / 'projectc' / 'ProjectCActivity.smali'
    t = act.read_text(encoding='utf-8')
    head = '.method protected onCreate(Landroid/os/Bundle;)V\n    .locals 0\n'
    if head not in t:
        raise SystemExit('ProjectCActivity.onCreate not found')
    t = t.replace(head, head + '\n    invoke-static {}, Lcom/eclip5e/myturn/RevivalNet;->start()V\n', 1)
    act.write_text(t, encoding='utf-8')
    print('game-socket relay: 127.0.0.1:%d ->' % RELAY_PORT, ws_url)
    return out / 'dex' / 'classes.dex'


def add_dex(apk: Path, dex: Path):
    """Add a dex as the next classesN.dex (multidex is native on API 21+)."""
    import zipfile
    with zipfile.ZipFile(apk) as z:
        names = set(z.namelist())
    n = 2
    while f'classes{n}.dex' in names:
        n += 1
    with zipfile.ZipFile(apk, 'a', compression=zipfile.ZIP_DEFLATED) as z:
        z.write(dex, f'classes{n}.dex')
    print(f'added classes{n}.dex')


def ensure_dev_keystore() -> tuple[Path, str, str]:
    ks = ROOT / 'client' / 'keys' / 'dev.jks'
    if not ks.exists():
        ks.parent.mkdir(parents=True, exist_ok=True)
        run('keytool', '-genkeypair', '-keystore', ks, '-alias', 'dev', '-keyalg', 'RSA', '-keysize', '2048',
            '-validity', '10000', '-storepass', 'devdev', '-keypass', 'devdev', '-dname', 'CN=MyTurn Revival Dev')
    return ks, 'dev', 'devdev'


def main():
    profile = sys.argv[1] if len(sys.argv) > 1 else 'dev'
    p = PROFILES[profile]
    work = ROOT / 'work' / 'client_build' / profile
    src = work / 'src'
    if work.exists():
        shutil.rmtree(work)
    work.mkdir(parents=True)
    run('java', '-jar', APKTOOL, 'd', '-f', '-o', src, ORIGINAL_APK)

    meta = src / 'assets' / 'bin' / 'Data' / 'Managed' / 'Metadata' / 'global-metadata.dat'
    out, hits = patch(meta.read_bytes(), {**COMMON_LITERALS, **p['literals']})
    missing = [k for k, n in hits.items() if not n]
    if missing:
        raise SystemExit(f'literals not found: {missing}')
    meta.write_bytes(out)
    print('metadata patched:', hits)

    # Native patches (arm64 only). 32-bit ARM is dropped: every patch would need a second armv7 version, and all
    # current phones and emulators run arm64.
    native_patches.apply(src / 'lib' / 'arm64-v8a' / 'libil2cpp.so', profile)
    native_patches.apply(src / 'lib' / 'arm64-v8a' / 'libunity.so', profile, native_patches.LIBUNITY_PATCHES)
    shutil.rmtree(src / 'lib' / 'armeabi-v7a', ignore_errors=True)

    patch_payments(src, p['pay_url'])
    patch_links(src, p['site_url'])
    strip_sdks(src)
    patch_splash(src)
    relay_dex = patch_net(src, p['ws_url'])
    rename_package(src, p['package'], p['label'])
    yml = src / 'apktool.yml'
    y = re.sub(r"versionCode: '?\d+'?", f'versionCode: {APP_VERSION_CODE}', yml.read_text(encoding='utf-8'))
    y = re.sub(r"versionName: [^\r\n]+", f"versionName: '{APP_VERSION}'", y)
    y = re.sub(r"targetSdkVersion: '?\d+'?", f"targetSdkVersion: '{TARGET_SDK}'", y)
    yml.write_text(y, encoding='utf-8')
    man = src / 'AndroidManifest.xml'
    t = man.read_text(encoding='utf-8')
    i = t.find('android:name="com.zxhd.projectc.ProjectCActivity"')
    start = t.rfind('<activity', 0, i)
    if i < 0 or 'android:exported' in t[start:i]:
        raise SystemExit('ProjectCActivity not found or already has android:exported')
    t = t[:start] + '<activity android:exported="true"' + t[start + len('<activity'):]
    man.write_text(t, encoding='utf-8')
    patch_phone_listener(src)
    print('app version', APP_VERSION, APP_VERSION_CODE, 'target SDK', TARGET_SDK)
    if p.get('debuggable'):
        man = src / 'AndroidManifest.xml'
        man.write_text(man.read_text(encoding='utf-8').replace('<application ', '<application android:debuggable="true" ', 1), encoding='utf-8')
    if p.get('embed_bundles', True):
        embed_bundles(src)

    unsigned = work / 'unsigned.apk'
    aligned = work / 'aligned.apk'
    run('java', '-jar', APKTOOL, 'b', '-o', unsigned, src)
    add_dex(unsigned, relay_dex)
    run(BUILD_TOOLS / 'zipalign.exe', '-f', '-p', '4', unsigned, aligned)

    if profile == 'release':
        # Release key lives outside git (back it up!): MT_KEYSTORE, else the path in client/keys/release_keystore.txt, else
        # client/keys/release.jks; its password file is <keystore>.password (client/keys/ is gitignored).
        local = ROOT / 'client' / 'keys' / 'release_keystore.txt'
        ks = Path(os.environ.get('MT_KEYSTORE') or (local.read_text(encoding='utf-8').strip() if local.exists() else '')
                  or ROOT / 'client' / 'keys' / 'release.jks')
        alias = os.environ.get('MT_KEY_ALIAS', 'myturn')
        pw_file = Path(os.environ.get('MT_KEYSTORE_PASS_FILE', str(ks) + '.password'))
        if not ks.exists() or not pw_file.exists():
            raise SystemExit(f'release keystore or its password file missing: {ks}')
        pw = None
    else:
        ks, alias, pw = ensure_dev_keystore()
    dist = ROOT / 'dist' / 'client'
    dist.mkdir(parents=True, exist_ok=True)
    final = dist / f'MyTurn-{profile}.apk'
    ks_pass = f'pass:{pw}' if pw is not None else f'file:{pw_file}'  # release: the password never appears on a command line
    run(BUILD_TOOLS / 'apksigner.bat', 'sign', '--ks', ks, '--ks-key-alias', alias, '--ks-pass', ks_pass,
        '--out', final, aligned)  # key password = keystore password (one password file)
    run(BUILD_TOOLS / 'apksigner.bat', 'verify', final)
    print('built', final)


if __name__ == '__main__':
    main()

"""Build tolua.dll (Windows x64) for native/ with the lua-protobuf the game's own libtolua had (0.3.2: pb, pb.io,
pb.conv, pb.buffer, pb.slice, pb.unsafe; the game's protoc.lua needs it). Android arm64 uses the game's original
libtolua.so, which already has all of it.

Sources (MIT, cloned by hand into work/deps/src, not in git):
  git clone https://github.com/topameng/tolua_runtime.git      (LuaJIT 2.1 + tolua C side + lpeg/cjson/struct/luasocket)
  git clone https://github.com/starwing/lua-protobuf.git        (pb.c/pb.h, tag 0.3.2)
Needs Visual Studio Build Tools (C++). Every function the C# side (native/Assets/ToLua/Core/LuaDLL.cs) imports is
exported through a .def built from LuaDLL.cs plus the pb module entry points.

Usage: python -I tools/build_tolua.py [--src work/deps/src] [--pb-tag 0.3.2]
"""
import argparse
import re
import shutil
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
VCVARS = Path(r'C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\VC\Auxiliary\Build\vcvars64.bat')
OUT = ROOT / 'native' / 'Assets' / 'ToLua' / 'Plugins' / 'x86_64' / 'tolua.dll'
SOURCES = ['tolua.c', 'int64.c', 'uint64.c', 'pb.c', 'lpeg.c', 'struct.c', 'cjson/strbuf.c', 'cjson/lua_cjson.c',
           'cjson/fpconv.c'] + [f'luasocket/{n}.c' for n in ('auxiliar', 'buffer', 'except', 'inet', 'io', 'luasocket',
                                                              'mime', 'options', 'select', 'tcp', 'timeout', 'udp',
                                                              'wsocket')]
EXTRA_EXPORTS = ['luaopen_pb', 'luaopen_pb_io', 'luaopen_pb_conv', 'luaopen_pb_buffer', 'luaopen_pb_slice',
                 'luaopen_pb_unsafe', 'luaopen_lpeg', 'luaopen_cjson', 'luaopen_cjson_safe', 'luaopen_struct',
                 'luaopen_socket_core', 'luaopen_mime_core', 'luaopen_bit', 'luaopen_ffi']
NO_WINDOW = getattr(subprocess, 'CREATE_NO_WINDOW', 0)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--src', default=str(ROOT / 'work' / 'deps' / 'src'))
    ap.add_argument('--pb-tag', default='0.3.2')
    a = ap.parse_args()
    src = Path(a.src)
    rt, pbrepo = src / 'tolua_runtime', src / 'lua-protobuf'
    build = ROOT / 'work' / 'build' / 'tolua_win64'
    if build.exists():
        shutil.rmtree(build)
    shutil.copytree(rt, build, ignore=shutil.ignore_patterns('.git', 'Plugins', 'android', 'iOS', 'ubuntu', 'macjit',
                                                            'macnojit', 'window'))
    # lua-protobuf of the game's era instead of tolua_runtime's 2017 pb.c
    for name in ('pb.c', 'pb.h'):
        data = subprocess.run(['git', '-C', str(pbrepo), 'show', f'{a.pb_tag}:{name}'], capture_output=True, check=True).stdout
        if name == 'pb.c':
            # as in the game's own libtolua: luaopen_pb / luaopen_pb_io register themselves by name ("pb", "pb.io": strings
            # in its .rodata), so `require 'pb'` finds them in package.loaded (LuaManager.OpenLibs doesn't put them there)
            text = data.decode('utf-8')
            for fn, mod in (('luaopen_pb', 'pb'), ('luaopen_pb_io', 'pb.io')):
                i = text.index(f'LUALIB_API int {fn}(lua_State *L) {{')
                j = text.index('luaL_newlib(L, libs);', i)
                text = text[:j] + f'luaL_register(L, "{mod}", libs);' + text[j + len('luaL_newlib(L, libs);'):]
            data = text.encode('utf-8')
        (build / name).write_bytes(data)

    # exports: everything LuaDLL.cs imports + the module openers
    luadll = (ROOT / 'native' / 'Assets' / 'ToLua' / 'Core' / 'LuaDLL.cs').read_text(encoding='utf-8')
    names = sorted(set(re.findall(r'public static extern \S+ (\w+)\(', luadll)) | set(EXTRA_EXPORTS))
    (build / 'tolua.def').write_text('LIBRARY tolua\nEXPORTS\n' + ''.join(f'  {n}\n' for n in names), encoding='ascii')

    bat = build / 'build.bat'
    bat.write_text('\r\n'.join([
        '@echo off',
        'set "PATH=%PATH%;C:\\Program Files (x86)\\Microsoft Visual Studio\\Installer"',
        f'call "{VCVARS}" >nul || exit /b 1',
        'cd /d "%~dp0"',                   # vcvars may change the directory
        'cd luajit-2.1\\src',
        'call msvcbuild.bat gc64 static || exit /b 1',
        'cd ..\\..',
        'cl /nologo /O2 /MT /c /DLUA_COMPAT_APIINTCASTS /D_CRT_SECURE_NO_WARNINGS /DWIN32 /D_WINDOWS /Dstrncasecmp=_strnicmp '
        '/I. /Iluajit-2.1\\src /Iluasocket ' + ' '.join(s.replace('/', '\\') for s in SOURCES) + ' || exit /b 1',
        'link /nologo /DLL /OUT:tolua.dll /DEF:tolua.def *.obj /WHOLEARCHIVE:luajit-2.1\\src\\lua51.lib ws2_32.lib || exit /b 1',
    ]) + '\r\n', encoding='ascii', newline='')
    # a plain Windows environment: vcvars64.bat fails on what a Git Bash / MSYS shell puts into it
    import os
    keep = ('SYSTEMROOT', 'WINDIR', 'COMSPEC', 'TEMP', 'TMP', 'USERPROFILE', 'USERNAME', 'APPDATA', 'LOCALAPPDATA',
            'PROGRAMDATA', 'PROGRAMFILES', 'PROGRAMFILES(X86)', 'PROGRAMW6432', 'COMMONPROGRAMFILES',
            'COMMONPROGRAMFILES(X86)', 'NUMBER_OF_PROCESSORS', 'PROCESSOR_ARCHITECTURE', 'SYSTEMDRIVE', 'PATHEXT')
    env = {k: v for k, v in os.environ.items() if k.upper() in keep}
    sysroot = env.get('SYSTEMROOT', r'C:\Windows')
    env['PATH'] = rf'{sysroot}\system32;{sysroot};{sysroot}\System32\Wbem;{sysroot}\System32\WindowsPowerShell\v1.0'
    r = subprocess.run(['cmd', '/c', str(bat)], cwd=build, capture_output=True, text=True, creationflags=NO_WINDOW, env=env)
    log = ROOT / 'work' / 'logs' / 'build_tolua_win64.log'
    log.write_text(r.stdout + r.stderr, encoding='utf-8')
    if r.returncode != 0 or not (build / 'tolua.dll').exists():
        print((r.stdout + r.stderr)[-3000:])
        sys.exit(f'build failed, see {log}')
    shutil.copy2(build / 'tolua.dll', OUT)
    print(f'tolua.dll ({(build / "tolua.dll").stat().st_size // 1024} KB, {len(names)} exports, lua-protobuf {a.pb_tag}) -> {OUT}')


if __name__ == '__main__':
    main()

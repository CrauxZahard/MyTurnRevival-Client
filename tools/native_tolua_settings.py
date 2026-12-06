"""Write tolua's CustomSettings.cs for native/ from the original game's list of Lua wraps.

The original client exported 351 types to Lua (its *Wrap classes; their names are in native/ToLuaTypes.txt). This
resolves each wrap name back to a C# type (`Game_Manager_PBNetMgr` -> `Game.Manager.PBNetMgr`, generic ones like
`System_Collections_Generic_Dictionary_int_Game_Config_Cfg_Hero_JsonData` -> `Dictionary<int, Game.Config.Cfg_Hero_JsonData>`)
with the class list in Il2CppDumper's dump.cs, and writes upstream tolua's CustomSettings.cs (work/deps/src/tolua) with
that customTypeList and the wrap output folder Assets/Game/LuaWrap/.

Usage: python -I tools/native_tolua_settings.py [--dump <dump.cs>] [--tolua work/deps/src/tolua]
"""
import argparse
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / 'native' / 'Assets' / 'ToLua' / 'Editor' / 'Custom' / 'CustomSettings.cs'
# tolua's own base types (Assets/ToLua/BaseType, ToLuaMenu.baseType) and types gone in Unity 6
SKIP = {'System_Array', 'System_NullObject', 'System_Object', 'System_String', 'System_Delegate', 'System_Enum', 'System_Type',
        'System_Collections_IEnumerator', 'UnityEngine_Object', 'System_Collections_Generic_Dictionary',
        'System_Collections_Generic_Dictionary_KeyCollection', 'System_Collections_Generic_Dictionary_ValueCollection',
        'System_Collections_Generic_KeyValuePair', 'System_Collections_Generic_List',
        'System_Collections_ObjectModel_ReadOnlyCollection', 'LuaInterface_EventObject', 'LuaInterface_LuaMethod',
        'LuaInterface_LuaProperty', 'LuaInterface_LuaField', 'LuaInterface_LuaConstructor', 'LuaInterface_LuaOut',
        'LuaProfiler', 'UnityEngine_BlendWeights'}
SPECIAL = {'LuaInterface_Debugger': '_GT(typeof(LuaInterface.Debugger)).SetNameSpace(null)'}
# revival types for Lua (not in the original export list): the name-badge registry (Lua modules register event badges)
REVIVAL = ['_GT(typeof(Revival.Game.NameBadges))',
           # types the 2.1 export list lacks that Lua mods kept working around: TextMesh Pro texts (the lobby titles), the grid
           # layout (mode panel), the game's language-text component (it writes its text back over a changed label)
           '_GT(typeof(TMPro.TMP_Text))', '_GT(typeof(TMPro.TextMeshProUGUI))', '_GT(typeof(UnityEngine.UI.GridLayoutGroup))',
           '_GT(typeof(LanguageTextTools))']
PRIMS = {'int': 'int', 'string': 'string', 'bool': 'bool', 'float': 'float', 'long': 'long', 'double': 'double'}
GENERICS = [  # wrap-name prefix -> C# generic with {0}/{1}
    ('System_Collections_Generic_Dictionary_', 'System.Collections.Generic.Dictionary<{0}, {1}>', 2),
    ('System_Collections_Generic_KeyValuePair_', 'System.Collections.Generic.KeyValuePair<{0}, {1}>', 2),
    ('System_Collections_Generic_List_', 'System.Collections.Generic.List<{0}>', 1),
    ('Google_Protobuf_Collections_RepeatedField_', 'Google.Protobuf.Collections.RepeatedField<{0}>', 1),
    ('Tools_Singleton_', 'Tools.Singleton<{0}>', 1),
    ('UnityEngine_Events_UnityEvent_', 'UnityEngine.Events.UnityEvent<{0}>', 1),
]


def load_types(dump: Path):
    names, top = {}, {}
    ns = ''
    for line in dump.open(encoding='utf-8', errors='replace'):
        if line.startswith('// Namespace: '):
            ns = line[len('// Namespace: '):].strip()
            continue
        m = re.match(r'^(?:public|internal|private|protected)[\w ]* (?:class|struct|enum|interface) ([\w.]+)(?:<[^>]*>)?\b', line)
        if m and '`' not in m.group(1):
            name = m.group(1)
            if not ns and '.' in name:          # nested types are listed without a namespace: take the outer type's
                outer = top.get(name.split('.')[0])
                full = (outer.rsplit('.', 1)[0] + '.' if outer and '.' in outer else '') + name
            else:
                full = (ns + '.' if ns else '') + name
                top.setdefault(name, full)
            names.setdefault(full.replace('.', '_'), full)
    return names


def resolve(wrap, types):
    if wrap in SPECIAL:
        return SPECIAL[wrap]
    if wrap in types:
        return f'_GT(typeof({types[wrap]}))'
    if wrap.startswith('UnityEngine_') and wrap.count('_') == 1:   # engine types stripped from the 2.1 build
        return f'_GT(typeof({wrap.replace("_", ".")}))'
    for prefix, pattern, n in GENERICS:
        if wrap.startswith(prefix):
            rest = wrap[len(prefix):]
            if n == 1:
                arg = PRIMS.get(rest) or types.get(rest)
                if arg:
                    return f'_GT(typeof({pattern.format(arg)}))'
            else:
                k, _, v = rest.partition('_')
                if k in PRIMS and (types.get(v) or PRIMS.get(v)):
                    return f'_GT(typeof({pattern.format(PRIMS[k], types.get(v) or PRIMS[v])}))'
    return None


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--dump', default=r'E:\Documents\Docs\MyTurnRevival\work\il2cpp_2.1\dump.cs')
    ap.add_argument('--tolua', default=str(ROOT / 'work' / 'deps' / 'src' / 'tolua'))
    a = ap.parse_args()
    types = load_types(Path(a.dump))
    wraps = (ROOT / 'native' / 'ToLuaTypes.txt').read_text(encoding='utf-8').split()
    lines, missing = [], []
    for w in wraps:
        if w in SKIP:
            continue
        r = resolve(w, types)
        if r:
            lines.append(f'        {r},')
        else:
            missing.append(w)
    if missing:
        print('unresolved:', ' '.join(missing))
    src = (Path(a.tolua) / 'Assets' / 'Editor' / 'Custom' / 'CustomSettings.cs').read_text(encoding='utf-8-sig')
    src = src.replace('public static string saveDir = Application.dataPath + "/Source/Generate/";',
                      'public static string saveDir = Application.dataPath + "/Game/LuaWrap/";   // Revival: in the hot-update assembly')
    start = src.index('    public static BindType[] customTypeList =')
    body_start = src.index('{', start)
    depth, i = 0, body_start
    while True:
        if src[i] == '{':
            depth += 1
        elif src[i] == '}':
            depth -= 1
            if depth == 0:
                break
        i += 1
    # upstream entries that don't exist here: tolua's demo LuaClient (the game has LuaManager), Unity 6 renames
    src = re.sub(r'\n\s*typeof\(BlendWeights\),', '', src)
    src = src.replace('LuaClient.Instance.AttachProfiler();', '// (Revival: no LuaClient) AttachProfiler')
    src = src.replace('LuaClient.Instance.DetachProfiler();', '// (Revival: no LuaClient) DetachProfiler')
    header = ('// tolua CustomSettings (upstream topameng/tolua 729e306, MIT) with the original game\'s export list: written by\n'
              '// tools/native_tolua_settings.py from native/ToLuaTypes.txt (the wraps the 2.1 client had). Do not edit by hand.\n')
    lines += [f'        {r},   // revival' for r in REVIVAL]
    src = header + src[:body_start] + '{\n' + '\n'.join(lines) + '\n    ' + src[i:]
    OUT.parent.mkdir(parents=True, exist_ok=True)
    OUT.write_text(src, encoding='utf-8')
    print(f'CustomSettings.cs: {len(lines)} types ({len(missing)} unresolved, {len([w for w in wraps if w in SKIP])} base/skipped)')


if __name__ == '__main__':
    main()

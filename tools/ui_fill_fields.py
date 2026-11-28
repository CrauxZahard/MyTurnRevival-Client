"""Fill 2.1 UI script fields that the older (CN 1.6) UI prefabs don't have.

Why: 2.1 lost its ui_* bundles, so we ship CN 1.6's. 2.1's C# added serialized fields (talent icons, social buttons, ...) that
those prefabs don't contain, so they deserialize as null and the 2.1 code throws NullReferenceException (e.g.
CommonCardSimple.TalentIcon during the home-scene preload). 2.1 classes expect 101 such reference fields in 42 classes.

What it does, per MonoBehaviour in a bundle:
  expected = serialized object-reference fields of its 2.1 class incl. base classes (from Il2CppDumper's dump.cs)
  present  = field names in the bundle's typetree for that script
  for each missing field of a supported type it adds an INACTIVE placeholder child under the MonoBehaviour's GameObject:
  GameObject "_rv_<field>" + RectTransform (+ CanvasRenderer + a cloned component for Graphic/Selectable/etc. types), then
  appends the field to the script's typetree and points it at the placeholder. Cloned Graphics are made transparent, and
  cloned UnityEvents lose their persistent calls, so a placeholder never shows up or triggers anything by itself.
Unsupported fields (lists, custom classes without a donor component in the same bundle) are reported, not touched.

Usage: python -I tools/ui_fill_fields.py <dump.cs> <in.bundle> <out.bundle> [--report]
Library: fill_bundle(dump_path, src, dst) -> stats dict   (used by cdn/build.py)
"""
from __future__ import annotations

import copy
import re
import sys
from collections import defaultdict
from functools import lru_cache
from pathlib import Path

# Types that may replace a present-but-null reference: plain, inert placeholders only.
NULL_FILL_TYPES = {'GameObject', 'Transform', 'RectTransform', 'Image', 'RawImage', 'Text', 'TextMeshProUGUI', 'Button'}
GAME_CLASSES: set[str] = set()  # classes from Assembly-CSharp (filled by load_dump); only these get fields filled
ENGINE_GO = {'GameObject'}
ENGINE_TRANSFORM = {'Transform', 'RectTransform'}
PREFIX = '_rv_'
import os
FILL_NULL = os.environ.get('MT_UI_FILL_NULL', '1') == '1'  # also fill fields that exist but are null
_FILL_NULL_NOW = FILL_NULL
# Unity/TMP UI components: a single cloned component is enough. Anything else (game views) gets a full subtree clone.
BUILTIN_UI = {'Image', 'RawImage', 'Text', 'TextMeshProUGUI', 'Button', 'Toggle', 'Slider', 'ScrollRect', 'Scrollbar',
              'InputField', 'Dropdown', 'Mask', 'RectMask2D', 'Outline', 'Shadow', 'LayoutElement', 'ContentSizeFitter',
              'HorizontalLayoutGroup', 'VerticalLayoutGroup', 'GridLayoutGroup', 'CanvasGroup', 'LanguageTextTools',
              'IgnoreAutoScaleText', 'UIPlaySound', 'UiParticles'}


# ------------------------------------------------------------------------------------------------ dump.cs model
@lru_cache(maxsize=2)
def load_dump(path: str):
    """{class_name: (base_name, [(field_name, type_name, serialized)])} for every class in dump.cs."""
    classes: dict[str, tuple[str, list]] = {}
    cur = None
    attrs: list[str] = []
    cls_re = re.compile(r'^(?:public|internal|private|protected)[\w ]* class ([\w.`<>]+)(?: : ([\w.<>`, ]+?))? // TypeDefIndex: (\d+)')
    game_from = None  # first TypeDefIndex of Assembly-CSharp
    fld_re = re.compile(r'^\t(public|private|protected|internal)( static| const| readonly)* ([\w.<>\[\], `]+?) (\w+);')
    for line in open(path, encoding='utf-8'):
        if game_from is None and line.startswith('// Image ') and 'Assembly-CSharp.dll' in line:
            game_from = int(line.rsplit('- ', 1)[1])
        m = cls_re.match(line)
        if m:
            name = _plain(m.group(1))
            base = _plain((m.group(2) or '').split(',')[0])  # UIView<MatchLevelInfo> -> UIView
            cur = (name, base, [])
            classes[name] = (base, cur[2])
            if game_from is not None and int(m.group(3)) >= game_from:
                GAME_CLASSES.add(name)
            attrs = []
            continue
        if line.startswith(('}', '// Namespace')) or 'TypeDefIndex' in line:
            cur = None if line.startswith('}') else cur
            continue
        if cur is None:
            continue
        s = line.strip()
        if s.startswith('['):
            attrs.append(s)
            continue
        m = fld_re.match(line)
        if m:
            vis, mods, typ, fname = m.group(1), m.group(2) or '', m.group(3), m.group(4)
            serial = (vis == 'public' or any('SerializeField' in a for a in attrs)) and not mods \
                and not any('NonSerialized' in a for a in attrs)
            cur[2].append((fname, typ.split('.')[-1], serial))
        attrs = []
    return classes


def _plain(t: str) -> str:
    return re.sub(r'<.*', '', t.strip()).split('.')[-1]


def is_component_type(classes, typ: str) -> bool:
    seen = set()
    while typ and typ not in seen:
        if typ in ('MonoBehaviour', 'Behaviour', 'Component', 'UIBehaviour'):
            return True
        seen.add(typ)
        typ = classes.get(typ, ('', []))[0]
    return False


def expected_ref_fields(classes, cls: str) -> list[tuple[str, str]]:
    """Serialized single object-reference fields of cls and its bases (GameObject / Transform / Component-derived)."""
    out, seen = [], set()
    while cls in classes and cls not in seen and cls not in ('MonoBehaviour', 'Behaviour'):
        seen.add(cls)
        base, fields = classes[cls]
        for name, typ, serial in fields:
            if not serial or '<' in typ or '[' in typ:
                continue
            if typ in ENGINE_GO or typ in ENGINE_TRANSFORM or is_component_type(classes, typ):
                out.append((name, typ))
        cls = base
    return out


def expected_array_fields(classes, cls: str) -> list[tuple[str, str]]:
    """Serialized array fields (T[]) of cls and bases whose element is Color, Sprite, GameObject/Transform or a component."""
    out, seen = [], set()
    while cls in classes and cls not in seen and cls not in ('MonoBehaviour', 'Behaviour'):
        seen.add(cls)
        base, fields = classes[cls]
        for name, typ, serial in fields:
            if not serial or not typ.endswith('[]') or '<' in typ or typ.count('[') > 1:
                continue
            el = typ[:-2]
            if el in ('Color', 'Sprite') or el in ENGINE_GO or el in ENGINE_TRANSFORM or is_component_type(classes, el):
                out.append((name, typ))
        cls = base
    return out


ARRAY_DEFAULTS_FILE = Path(__file__).resolve().parent.parent / 'content' / 'ui_field_defaults.json'


@lru_cache(maxsize=1)
def array_defaults() -> dict:
    """content/ui_field_defaults.json: {"Class.field": {"count": n, "colors": [[r,g,b,a], ...]}}; default 10 elements."""
    import json
    return json.loads(ARRAY_DEFAULTS_FILE.read_text(encoding='utf-8')) if ARRAY_DEFAULTS_FILE.exists() else {}


# ------------------------------------------------------------------------------------------------ bundle editing
class Trees:
    """Current typetree of every object we touch. UnityPy's read_typetree() always re-reads the ORIGINAL bytes, even after
    save_typetree(), so all reads/writes go through here. get() returns a private copy; put() writes and records it."""

    def __init__(self):
        self.c: dict[int, dict] = {}
        self.added: dict[int, set] = defaultdict(set)  # id(SerializedType) -> field names we appended (pass 2 may fill them)

    def get(self, o) -> dict:
        t = self.c.get(o.path_id)
        if t is None:
            t = self.c[o.path_id] = o.read_typetree()
        return copy.deepcopy(t)

    def put(self, o, t: dict):
        o.save_typetree(t)
        self.c[o.path_id] = copy.deepcopy(t)


def _pptr(pid: int) -> dict:
    return {'m_FileID': 0, 'm_PathID': pid}


def _clear_events(tree):
    if isinstance(tree, dict):
        for k, v in tree.items():
            if k == 'm_PersistentCalls' and isinstance(v, dict):
                v['m_Calls'] = []
            else:
                _clear_events(v)
    elif isinstance(tree, list):
        for v in tree:
            _clear_events(v)


def _make_transparent(tree: dict):
    c = tree.get('m_Color')
    if isinstance(c, dict) and 'a' in c:
        c['a'] = 0.0
    for k in ('m_Text', 'm_text'):
        if k in tree:
            tree[k] = ''


def _walk_pptrs(tree, fn):
    """Apply fn to every local PPtr dict in a typetree value (in place)."""
    if isinstance(tree, dict):
        if set(tree) == {'m_FileID', 'm_PathID'}:
            fn(tree)
            return
        for v in tree.values():
            _walk_pptrs(v, fn)
    elif isinstance(tree, list):
        for v in tree:
            _walk_pptrs(v, fn)


def _subtree_size(T, objs, donor_comp) -> int:
    root_go = objs[T.get(donor_comp)['m_GameObject']['m_PathID']]
    n, stack = 0, [root_go]
    while stack:
        g = stack.pop()
        for c in T.get(g)['m_Component']:
            co = objs.get(c['component']['m_PathID'])
            n += 1
            if co is not None and co.type.name in ('RectTransform', 'Transform'):
                for ch in T.get(co)['m_Children']:
                    tf = objs.get(ch['m_PathID'])
                    if tf is not None:
                        stack.append(objs[T.get(tf)['m_GameObject']['m_PathID']])
    return n


def _clone_subtree(T, objs, donor_comp, parent_tf_id, name, new_obj, first_id):
    """Deep-copy the GameObject hierarchy that holds donor_comp. Returns (root RectTransform id, cloned donor_comp id, count)."""
    root_go = objs[T.get(donor_comp)['m_GameObject']['m_PathID']]
    gos, stack = [], [root_go]
    while stack:
        g = stack.pop()
        gos.append(g)
        for c in T.get(g)['m_Component']:
            co = objs.get(c['component']['m_PathID'])
            if co is not None and co.type.name in ('RectTransform', 'Transform'):
                for ch in T.get(co)['m_Children']:
                    tf = objs.get(ch['m_PathID'])
                    if tf is not None:
                        stack.append(objs[T.get(tf)['m_GameObject']['m_PathID']])
    members = []
    for g in gos:
        members.append(g)
        members += [objs[c['component']['m_PathID']] for c in T.get(g)['m_Component'] if c['component']['m_PathID'] in objs]
    trees = {o.path_id: T.get(o) for o in members}
    # reserve ids first so references can be remapped before writing
    base = first_id
    remap = {o.path_id: base + i for i, o in enumerate(members)}
    root_tf_old = None
    for o in members:
        t = trees[o.path_id]
        if o.type.name in ('RectTransform', 'Transform') and t['m_GameObject']['m_PathID'] == root_go.path_id:
            root_tf_old = o.path_id
        _walk_pptrs(t, lambda p: p.__setitem__('m_PathID', remap[p['m_PathID']]) if p['m_FileID'] == 0 and p['m_PathID'] in remap else None)
        _clear_events(t)
    rt = trees[root_tf_old]
    rt['m_Father'] = _pptr(parent_tf_id)
    rg = trees[root_go.path_id]
    rg['m_Name'] = name
    rg['m_IsActive'] = False
    for o in members:  # new_obj assigns ids sequentially from first_id, matching the reserved remap order
        n = new_obj(o, trees[o.path_id])
        assert n.path_id == remap[o.path_id], 'id allocation out of sync'
    return remap[root_tf_old], remap[donor_comp.path_id], len(members)


def _clone_node(n, shift=0, **override):
    from UnityPy.helpers.TypeTreeNode import TypeTreeNode, TYPETREENODE_KEYS
    kw = {k: getattr(n, k) for k in TYPETREENODE_KEYS if k != 'm_Children'}
    kw['m_Level'] = n.m_Level + shift
    kw.update(override)
    out = TypeTreeNode(**kw)
    out.m_Children = [_clone_node(c, shift) for c in n.m_Children]
    return out


def _find_node(sf, pred):
    for typ in sf.types:
        node = getattr(typ, 'node', None)
        if node is None:
            continue
        for n in node.traverse():
            if pred(n):
                return n
    return None


def _array_node(sf, field_proto, fname, el):
    """Build a 'vector' field node for T[] from templates in this file: any vector/Array node for the shape, a ColorRGBA
    node (Color) or the script's own PPtr field node (references) for the element."""
    vec = _find_node(sf, lambda n: n.m_Type == 'vector' and n.m_Children and n.m_Children[0].m_Type == 'Array'
                     and len(n.m_Children[0].m_Children) == 2)
    if vec is None:
        return None
    if el == 'Color':
        elem = _find_node(sf, lambda n: n.m_Type == 'ColorRGBA')
        if elem is None:
            return None
        etype = 'ColorRGBA'
    else:
        elem = field_proto
        etype = f'PPtr<{el}>' if el in ENGINE_GO | ENGINE_TRANSFORM else f'PPtr<${el}>'
    lvl = field_proto.m_Level
    v = _clone_node(vec, shift=lvl - vec.m_Level, m_Name=fname)
    arr = v.m_Children[0]
    size = arr.m_Children[0]
    arr.m_Children = [size, _clone_node(elem, shift=(lvl + 2) - elem.m_Level, m_Name='data', m_Type=etype)]
    return v


def fill_bundle(dump_path: str, src: str, dst: str | None = None, report: bool = False, fill_null: bool | None = None) -> dict:
    """fill_null: also fill fields that exist but are null (default FILL_NULL). Off for prefabs built for 2.1 (CN 2.1)."""
    global _FILL_NULL_NOW
    _FILL_NULL_NOW = FILL_NULL if fill_null is None else fill_null
    import UnityPy
    classes = load_dump(dump_path)
    env = UnityPy.load(Path(src).read_bytes())  # from memory: the file handle must not stay open (cdn/build.py replaces it)
    stats = defaultdict(int)
    unsupported: dict[str, set] = defaultdict(set)
    for sf in env.assets:  # serialized files inside the bundle
        # pass 2 fills the fields of view panels that pass 1 deep-cloned (their new fields start out null)
        T = Trees()
        for _ in range(2):
            _fill_file(T, sf, classes, stats, unsupported)
        _localize_file(T, sf, stats)
        _layout_file(T, sf, stats)
    if report:
        for cls, names in sorted(unsupported.items()):
            print(f'  unsupported {cls}: {sorted(names)}')
    if dst and (stats['fields'] or stats['texts'] or stats['layout']):
        Path(dst).write_bytes(env.file.save(packer='lz4'))
    stats['unsupported'] = sum(len(v) for v in unsupported.values())
    return dict(stats)


def _fill_file(T, sf, classes, stats, unsupported):
    objs = sf.objects
    by_type = defaultdict(list)
    for o in objs.values():
        by_type[o.type.name].append(o)
    if not by_type['MonoBehaviour']:
        return
    next_id = [max(objs) + 1]
    created = []  # (MonoBehaviour object, tree) made by new_obj; rewritten if their script typetree gets extended

    def new_obj(donor, tree):
        o = copy.copy(donor)
        o.path_id = next_id[0]
        next_id[0] += 1
        o.data = None
        objs[o.path_id] = o
        T.put(o, tree)
        if o.type.name == 'MonoBehaviour':
            created.append(o)
        return o

    # script class per MonoBehaviour, and one donor MonoBehaviour per script class
    script_cls = {}
    donor_mb = {}
    for o in by_type['MonoBehaviour']:
        try:
            tree = T.get(o)  # current (possibly already patched) contents
            sc = sf.objects.get(tree['m_Script']['m_PathID']) if tree['m_Script']['m_FileID'] == 0 else None
            name = sc.read().m_ClassName if sc is not None else None
            if name is None:  # script lives in another file of the bundle set: resolve through the reader
                name = o.read().m_Script.read().m_ClassName
        except Exception:
            continue
        script_cls[o.path_id] = (name, tree)
        donor_mb.setdefault(name, o)
    donors = {'GameObject': (by_type['GameObject'] or [None])[0], 'RectTransform': (by_type['RectTransform'] or [None])[0],
              'CanvasRenderer': (by_type['CanvasRenderer'] or [None])[0]}
    if not donors['GameObject'] or not donors['RectTransform']:
        return
    # phase 1: which supported fields are missing, per script type (SerializedType is shared by all objects of a script)
    plan = {}  # pid -> [(fname, ftype)]
    type_fields: dict[int, dict[str, str]] = defaultdict(dict)
    for pid, (cls, tree) in script_cls.items():
        miss = []
        if cls not in GAME_CLASSES:  # Unity UI / TMP / plugins: unchanged between versions, nulls there are intentional
            continue
        added = T.added.get(id(objs[pid].serialized_type), set())
        for fname, ftype in expected_ref_fields(classes, cls):
            cur = tree.get(fname)
            if fname in added and cur == _pptr(0):
                cur = None  # appended by pass 1 but left null (clone of a patched view): fill now
            if isinstance(cur, dict):
                if cur.get('m_PathID') or cur.get('m_FileID') or not _FILL_NULL_NOW:
                    continue  # present and set (or present-null and FILL_NULL off)
                if ftype not in NULL_FILL_TYPES:
                    continue  # present-null of a view/group type: likely optional on purpose, cloning would change behaviour
            if ftype not in ENGINE_GO and ftype not in ENGINE_TRANSFORM and ftype not in donor_mb:
                unsupported[cls].add(f'{fname}:{ftype}')
                continue
            miss.append((fname, ftype))
        for fname, ftype in expected_array_fields(classes, cls):
            mc = array_defaults().get(f'{cls}.{fname}', {}).get('min_count')
            if fname in tree and mc and isinstance(tree[fname], list) and len(tree[fname]) < mc:
                miss.append((fname, ftype + '+'))  # present but too short: pad
                continue
            if fname in tree and not (fname in added and tree[fname] == []):
                continue
            el = ftype[:-2]
            if el not in ('Color', 'Sprite') and el not in ENGINE_GO | ENGINE_TRANSFORM and el not in BUILTIN_UI:
                ftype = el + '[]!'  # custom view elements: ship an empty array (no sensible count to clone)
            miss.append((fname, ftype))
        if miss:
            plan[pid] = miss
            for fname, ftype in miss:
                type_fields[id(objs[pid].serialized_type)][fname] = ftype

    def simple_placeholder(parent_tf, ptf_tree, fname, ftype):
        """Inactive GameObject + RectTransform (+ CanvasRenderer + cloned builtin component). Returns the referenced id."""
        comp_donor = None if ftype in ENGINE_GO or ftype in ENGINE_TRANSFORM else donor_mb[ftype]
        g = T.get(donors['GameObject'])
        g.update({'m_Name': PREFIX + fname, 'm_IsActive': False, 'm_Component': []})
        g_obj = new_obj(donors['GameObject'], g)
        rt = T.get(donors['RectTransform'])
        rt.update({'m_GameObject': _pptr(g_obj.path_id), 'm_Children': [], 'm_Father': _pptr(parent_tf.path_id)})
        for k, v in (('m_LocalPosition', {'x': 0.0, 'y': 0.0, 'z': 0.0}),
                     ('m_LocalScale', {'x': 1.0, 'y': 1.0, 'z': 1.0}),
                     ('m_LocalRotation', {'x': 0.0, 'y': 0.0, 'z': 0.0, 'w': 1.0}),
                     ('m_AnchoredPosition', {'x': 0.0, 'y': 0.0}), ('m_SizeDelta', {'x': 40.0, 'y': 40.0}),
                     ('m_AnchorMin', {'x': 0.5, 'y': 0.5}), ('m_AnchorMax', {'x': 0.5, 'y': 0.5}),
                     ('m_Pivot', {'x': 0.5, 'y': 0.5})):
            if k in rt:
                rt[k] = v
        rt_obj = new_obj(donors['RectTransform'], rt)
        comps = [rt_obj]
        target = g_obj if ftype in ENGINE_GO else rt_obj
        if comp_donor is not None:
            if donors['CanvasRenderer'] is not None:
                cr = T.get(donors['CanvasRenderer'])
                cr['m_GameObject'] = _pptr(g_obj.path_id)
                comps.append(new_obj(donors['CanvasRenderer'], cr))
            ct = script_cls[comp_donor.path_id][1]
            ct = copy.deepcopy(ct)
            if ftype in ('Button', 'Toggle') and 'Image' in donor_mb:
                # selectables normally sit on an Image (code does GetComponent<Image>() on them): add a transparent one
                it = copy.deepcopy(script_cls[donor_mb['Image'].path_id][1])
                it['m_GameObject'] = _pptr(g_obj.path_id)
                _make_transparent(it)
                img = new_obj(donor_mb['Image'], it)
                comps.append(img)
                if 'm_TargetGraphic' in ct:
                    ct['m_TargetGraphic'] = _pptr(img.path_id)
            ct['m_GameObject'] = _pptr(g_obj.path_id)
            if 'm_Enabled' in ct:
                ct['m_Enabled'] = 1
            _clear_events(ct)
            _make_transparent(ct)
            target = new_obj(comp_donor, ct)
            comps.append(target)
        g['m_Component'] = [{'component': _pptr(c.path_id)} for c in comps]
        T.put(g_obj, g)
        ptf_tree['m_Children'].append(_pptr(rt_obj.path_id))
        vals[fname] = _pptr(target.path_id)
        stats['objects'] += 1 + len(comps)
        stats['fields'] += 1
        return target.path_id

    # phase 2: placeholders
    values: dict[int, dict[str, dict]] = {}
    for pid, miss in plan.items():
        tree = script_cls[pid][1]
        go = objs.get(tree['m_GameObject']['m_PathID'])
        if go is None:
            continue
        go_tree = T.get(go)
        parent_tf = next((objs[c['component']['m_PathID']] for c in go_tree['m_Component']
                          if objs.get(c['component']['m_PathID']) is not None
                          and objs[c['component']['m_PathID']].type.name in ('RectTransform', 'Transform')), None)
        if parent_tf is None:
            continue
        ptf_tree = T.get(parent_tf)
        vals = values.setdefault(pid, {})
        for fname, ftype in miss:
            if ftype.endswith('[]+'):
                el, have = ftype[:-3], list(tree[fname])
                mc = array_defaults()[f'{script_cls[pid][0]}.{fname}']['min_count']
                vals[fname] = have + [_pptr(simple_placeholder(parent_tf, ptf_tree, f'{fname}{i}', el))
                                      for i in range(len(have), mc)]
                stats['fields'] += 1
                continue
            if ftype.endswith('[]!'):
                vals[fname] = []
                stats['fields'] += 1
                continue
            if ftype.endswith('[]'):
                el = ftype[:-2]
                conf = array_defaults().get(f'{script_cls[pid][0]}.{fname}', {})
                n = int(conf.get('count', 10))
                if el == 'Color':
                    cols = conf.get('colors') or [[1.0, 1.0, 1.0, 1.0]] * n
                    vals[fname] = [dict(zip('rgba', map(float, c))) for c in cols]
                elif el == 'Sprite' or (el not in ENGINE_GO | ENGINE_TRANSFORM and el not in donor_mb):
                    vals[fname] = [_pptr(0)] * n
                else:
                    vals[fname] = [_pptr(simple_placeholder(parent_tf, ptf_tree, f'{fname}{i}', el)) for i in range(n)]
                stats['fields'] += 1
                continue
            comp_donor = None if ftype in ENGINE_GO or ftype in ENGINE_TRANSFORM else donor_mb[ftype]
            if comp_donor is not None and ftype not in BUILTIN_UI:
                # custom view: clone the donor's whole GameObject subtree (internal references remapped), so the copy
                # owns its own children instead of driving the donor's.
                if os.environ.get('MT_UI_DEBUG'):
                    print(f'    clone {script_cls[pid][0]}.{fname}:{ftype} size={_subtree_size(T, objs, comp_donor)}')
                root_rt, target_id, n = _clone_subtree(T, objs, comp_donor, parent_tf.path_id, PREFIX + fname, new_obj, next_id[0])
                ptf_tree['m_Children'].append(_pptr(root_rt))
                vals[fname] = _pptr(target_id)
                stats['objects'] += n
                stats['fields'] += 1
                continue
            vals[fname] = _pptr(simple_placeholder(parent_tf, ptf_tree, fname, ftype))
            stats['fields'] += 1
        T.put(parent_tf, ptf_tree)

    # phase 3: extend each affected script typetree, then rewrite every object of that script type
    types = {}
    for pid in script_cls:
        st = objs[pid].serialized_type
        if id(st) in type_fields:
            types[id(st)] = st
    for tid, st in types.items():
        root = st.node
        proto = next((c for c in root.m_Children if c.m_Type.startswith('PPtr<')), None)
        if proto is None:
            continue
        present = {c.m_Name for c in root.m_Children}
        for fname, ftype in type_fields[tid].items():
            if fname in present:
                continue
            T.added[tid].add(fname)
            if ftype.endswith(('[]', '[]!', '[]+')):
                node = _array_node(sf, proto, fname, ftype.rstrip('!')[:-2])
                if node is None:
                    print(f'  WARNING no typetree template for {fname}:{ftype}')
                    continue
                root.m_Children.append(node)
                continue
            typ = f'PPtr<{ftype}>' if ftype in ENGINE_GO | ENGINE_TRANSFORM else f'PPtr<${ftype}>'
            root.m_Children.append(_clone_node(proto, m_Name=fname, m_Type=typ))
        for i, n in enumerate(root.traverse()):  # keep the flat node indices consistent
            if n.m_Index is not None:
                n.m_Index = i
        stats['scripts'] += 1
    for pid, (cls, tree) in script_cls.items():
        tid = id(objs[pid].serialized_type)
        if tid not in types:
            continue
        t = dict(tree)
        for fname in type_fields[tid]:
            if fname in values.get(pid, {}):
                t[fname] = values[pid][fname]
            else:
                t.setdefault(fname, [] if type_fields[tid][fname].endswith(('[]', '[]!', '[]+')) else _pptr(0))
        T.put(objs[pid], t)
        stats['rewritten'] += 1
    for o in created:
        tid = id(o.serialized_type)
        if tid in types:
            t = T.get(o)
            for fname in type_fields[tid]:
                t.setdefault(fname, [] if type_fields[tid][fname].endswith(('[]', '[]!', '[]+')) else _pptr(0))
            T.put(o, t)
            stats['rewritten'] += 1


CJK = re.compile(r'[぀-ヿ㐀-鿿]')
REPO = Path(__file__).resolve().parent.parent


@lru_cache(maxsize=1)
def text_map() -> dict:
    """Chinese/Japanese -> English: content/ui_text.json (hand-made) over Cfg_Language zh->en (2.1 table, exact matches)."""
    import json
    out = {}
    lang = REPO / 'extracted' / '2.1' / 'cfg' / 'TextAsset' / 'Cfg_Language_Json'
    if lang.exists():
        for row in json.loads(lang.read_text(encoding='utf-8')).values():
            z, e = row.get('zh'), row.get('en')
            if isinstance(z, str) and z.strip() and isinstance(e, str) and e:
                out.setdefault(z.strip(), e)
    f = REPO / 'content' / 'ui_text.json'
    if f.exists():
        out.update({k: v for k, v in json.loads(f.read_text(encoding='utf-8')).items() if not k.startswith('_')})
    return out


_LAYOUT = None


def _layout_file(T, sf, stats):
    """content/ui_layout.json: {"<prefab root>/<child>/...": {"m_AnchorMin": {x, y}, "m_SizeDelta": ...}} sets RectTransform
    fields, e.g. to stretch panels built for at most 19.5:9 to wider screens."""
    import json
    global _LAYOUT
    if _LAYOUT is None:
        f = REPO / 'content' / 'ui_layout.json'
        _LAYOUT = json.loads(f.read_text(encoding='utf-8')) if f.exists() else {}
    if not _LAYOUT:
        return
    full = float(_LAYOUT.get('_stretch_width') or 0)
    cover = float(_LAYOUT.get('_cover_aspect') or 2.25)
    scripts = {pid: o.read().m_ClassName for pid, o in sf.objects.items() if o.type.name == 'MonoScript'}
    images = {}  # GameObject id -> Image typetree
    for o in sf.objects.values():
        if o.type.name == 'MonoBehaviour':
            try:
                mt = T.get(o)
            except Exception:
                continue
            if scripts.get(mt.get('m_Script', {}).get('m_PathID')) == 'Image':
                images[mt['m_GameObject']['m_PathID']] = mt

    def keep_aspect(go_id):
        """Sprite width/height of the GameObject's Image if it preserves aspect, else None."""
        im = images.get(go_id)
        if not im or not im.get('m_PreserveAspect'):
            return None
        sp = sf.objects.get(im.get('m_Sprite', {}).get('m_PathID'))
        if sp is None or im['m_Sprite'].get('m_FileID'):
            return None
        r = T.get(sp)['m_Rect']
        return r['width'] / r['height'] if r['height'] else None
    rts = {pid: o for pid, o in sf.objects.items() if o.type.name == 'RectTransform'}
    gos = {pid: o for pid, o in sf.objects.items() if o.type.name == 'GameObject'}
    names = {}

    def path_of(pid):
        if pid in names:
            return names[pid]
        t = T.get(rts[pid])
        go = gos.get(t['m_GameObject']['m_PathID'])
        name = T.get(go)['m_Name'] if go else '?'
        father = t['m_Father']['m_PathID']
        names[pid] = f'{path_of(father)}/{name}' if father in rts else name
        return names[pid]

    for pid, o in rts.items():
        want = None if path_of(pid).startswith('_') else _LAYOUT.get(path_of(pid))
        t = T.get(o)
        if not want and full:
            # "_stretch_width": a centred element exactly that wide (the 19.5:9 design width) spans the screen instead, so wider
            # phones get no strips at the sides; its centre and height stay as they are.
            amn, amx, sd = t['m_AnchorMin'], t['m_AnchorMax'], t['m_SizeDelta']
            if amn['x'] == amx['x'] == 0.5 and abs(sd['x'] - full) < 0.5:
                aspect = keep_aspect(t['m_GameObject']['m_PathID'])
                if aspect:
                    # an Image with "preserve aspect" (backgrounds) would stay as narrow as its sprite inside any box: size it to
                    # cover a cover_aspect:1 frame of the box's height instead (centred; a little is cropped at top and bottom)
                    fw, fh = sd['y'] * cover, sd['y']
                    w, h = (fh * aspect, fh) if aspect >= cover else (fw, fw / aspect)
                    want = {'m_SizeDelta': {'x': round(w, 1), 'y': round(h, 1)}}
                else:
                    want = {'m_AnchorMin': {'x': 0.0, 'y': amn['y']}, 'm_AnchorMax': {'x': 1.0, 'y': amx['y']},
                            'm_SizeDelta': {'x': 0.0, 'y': sd['y']}}
        if not want:
            continue
        for k, v in want.items():
            t[k] = dict(v)
        T.put(o, t)
        stats['layout'] += 1


def _localize_file(T, sf, stats):
    """Replace CJK text baked into Text/TextMeshPro components that have no LanguageTextTools (those localize themselves)."""
    tm = text_map()
    scripts = {pid: o.read().m_ClassName for pid, o in sf.objects.items() if o.type.name == 'MonoScript'}
    mbs = []
    for o in sf.objects.values():
        if o.type.name != 'MonoBehaviour':
            continue
        try:
            t = T.get(o)
        except Exception:
            continue
        mbs.append((o, t, scripts.get(t['m_Script']['m_PathID'])))
    localized = {t['m_GameObject']['m_PathID'] for _, t, c in mbs if c == 'LanguageTextTools'}
    for o, t, cls in mbs:
        if cls not in ('Text', 'TextMeshProUGUI', 'IgnoreAutoScaleText', 'HyperlinkText'):
            continue
        key = 'm_Text' if 'm_Text' in t else 'm_text'
        txt = t.get(key)
        if not isinstance(txt, str) or not CJK.search(txt) or t['m_GameObject']['m_PathID'] in localized:
            continue
        en = tm.get(txt) or tm.get(txt.strip())
        if en is None:
            stats['texts_missing'] += 1
            continue
        t[key] = en
        T.put(o, t)
        stats['texts'] += 1


def main():
    if len(sys.argv) < 4:
        raise SystemExit(__doc__)
    s = fill_bundle(sys.argv[1], sys.argv[2], sys.argv[3], report='--report' in sys.argv)
    print(s)


if __name__ == '__main__':
    main()

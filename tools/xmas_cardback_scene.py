"""Blender scene of the card back "Winter Wreath": a fir wreath on a wooden door in the snow, the game's sign in its middle.
Cartoon shapes: few and thick needles, plain colours, a dark line around everything (hulls turned inside out).
Run by tools/make_xmas_cardback.py (headless, factory settings):

    blender -b --factory-startup --python-exit-code 1 -P tools/xmas_cardback_scene.py -- out.png [percent] [samples]

0.01 units are one pixel of the card (246x370). The camera looks along -Z at the door (the XY plane), up is +Y.
"""
import math
import random
import sys

import bmesh
import bpy
from mathutils import Euler, Matrix, Vector, noise

ARGS = sys.argv[sys.argv.index("--") + 1:]
OUT, PERCENT, SAMPLES = ARGS[0], int(ARGS[1]) if len(ARGS) > 1 else 300, int(ARGS[2]) if len(ARGS) > 2 else 96
R = random.Random(1225)
TAU = math.tau
for o in list(bpy.data.objects):
    bpy.data.objects.remove(o)
S = bpy.context.scene
COLL = S.collection


# ---- materials -------------------------------------------------------------------------------------------------------------------------
class Mat:
    """A Principled material with short names for the nodes it needs."""

    def __init__(self, name, colour=(0.5, 0.5, 0.5), rough=0.5, metal=0.0, **more):
        self.m = bpy.data.materials.new(name)
        self.m.use_nodes = True
        self.t = self.m.node_tree
        self.b = next(n for n in self.t.nodes if n.type == "BSDF_PRINCIPLED")
        self.set("Base Color", (*colour, 1)), self.set("Roughness", rough), self.set("Metallic", metal)
        for k, v in more.items():
            self.set(k.replace("_", " "), v)

    def set(self, k, v):
        s = self.b.inputs[k]
        self.t.links.new(v, s) if hasattr(v, "links") else setattr(s, "default_value", v)

    def node(self, kind, **inputs):
        n = self.t.nodes.new(kind)
        for k, v in inputs.items():
            k = k.replace("_", " ")
            self.t.links.new(v, n.inputs[k]) if hasattr(v, "links") else setattr(n.inputs[k], "default_value", v)
        return n

    def coord(self, scale=(1, 1, 1), world=False):
        src = self.node("ShaderNodeNewGeometry").outputs["Position"] if world else self.node("ShaderNodeTexCoord").outputs["Object"]
        return self.node("ShaderNodeMapping", Vector=src, Scale=scale).outputs["Vector"]

    def noise(self, scale, detail=5.0, vec=None, rough=0.55):
        return self.node("ShaderNodeTexNoise", Scale=scale, Detail=detail, Roughness=rough, Vector=vec or self.coord()).outputs[0]

    def ramp(self, fac, *stops):
        n = self.node("ShaderNodeValToRGB", Fac=fac)
        e = n.color_ramp.elements
        while len(e) < len(stops):
            e.new(0.5)
        for x, (p, c) in zip(e, stops):
            x.position, x.color = p, (*c, 1) if isinstance(c, tuple) else (c, c, c, 1)
        return n.outputs["Color"]

    def mix(self, fac, a, b):
        n = self.t.nodes.new("ShaderNodeMix")
        n.data_type = "RGBA"
        for s, v in ((n.inputs[0], fac), (n.inputs[6], a), (n.inputs[7], b)):
            if hasattr(v, "links"):
                self.t.links.new(v, s)
            else:
                s.default_value = (*v, 1) if isinstance(v, tuple) and len(v) == 3 else v
        return n.outputs[2]

    def math(self, op, a, b):
        n = self.t.nodes.new("ShaderNodeMath")
        n.operation = op
        for s, v in zip(n.inputs, (a, b)):
            self.t.links.new(v, s) if hasattr(v, "links") else setattr(s, "default_value", v)
        return n.outputs[0]

    def bump(self, height, strength=0.4, distance=0.02):
        self.set("Normal", self.node("ShaderNodeBump", Height=height, Strength=strength, Distance=distance).outputs["Normal"])

    def snowy(self, colour, lo=0.35, hi=0.6, patch=5.0):
        """Snow on what faces up (+Y), in patches."""
        n = self.node("ShaderNodeSeparateXYZ", Vector=self.node("ShaderNodeNewGeometry").outputs["Normal"]).outputs["Y"]
        k = self.math("ADD", self.math("MULTIPLY", n, 0.6), self.math("MULTIPLY", self.noise(patch, 3, self.coord(world=True)), 0.6))
        k = self.ramp(k, (lo, 0.0), (hi, 1.0))
        self.set("Base Color", self.mix(k, colour, (0.83, 0.88, 0.95)))
        return k


def door():
    m = Mat("Door", rough=0.8)
    grain = m.noise(3.2, 2, m.coord((3.2, 0.28, 1), True), 0.4)
    m.set("Base Color", m.ramp(grain, (0.36, (0.018, 0.062, 0.125)), (0.44, (0.035, 0.115, 0.2)), (0.6, (0.045, 0.145, 0.24)), (0.68, (0.07, 0.2, 0.3))))
    return m.m


def needles():
    m = Mat("Needles", rough=0.8)
    tone = m.node("ShaderNodeObjectInfo").outputs["Random"]
    m.snowy(m.ramp(tone, (0, (0.022, 0.125, 0.045)), (0.5, (0.05, 0.21, 0.055)), (1, (0.12, 0.31, 0.07))), 0.64, 0.68, 2.2)
    return m.m


def plain(name, colour, rough=0.6, **more):
    return Mat(name, colour, rough, **more).m


BRASS, OLD = plain("Gold", (0.83, 0.42, 0.075), 0.42), plain("GoldDark", (0.36, 0.14, 0.03))
SNOW, VELVET = plain("Snow", (0.92, 0.96, 1.0), 0.8), plain("Cloth", (0.56, 0.022, 0.03), 0.8)
BERRY, ENAMEL = plain("Berry", (0.66, 0.02, 0.025), 0.28), plain("Enamel", (0.3, 0.012, 0.03), 0.6)
HOLLY, LIGHT = plain("Holly", (0.035, 0.2, 0.075), 0.5), plain("Letter", (1.0, 0.8, 0.42), 0.5)


def ink():
    """The line: seen by the camera only, and only from inside the hull."""
    m = Mat("Ink")
    path, geo = m.node("ShaderNodeLightPath").outputs["Is Camera Ray"], m.node("ShaderNodeNewGeometry").outputs["Backfacing"]
    mix = m.node("ShaderNodeMixShader", Fac=m.math("MULTIPLY", path, m.math("SUBTRACT", 1.0, geo)))
    m.t.links.new(m.node("ShaderNodeBsdfTransparent").outputs[0], mix.inputs[1])
    m.t.links.new(m.node("ShaderNodeEmission", Color=(0.012, 0.014, 0.024, 1)).outputs[0], mix.inputs[2])
    out = next(n for n in m.t.nodes if n.type == "OUTPUT_MATERIAL")
    m.t.links.new(mix.outputs[0], out.inputs["Surface"])
    return m.m


INK = ink()
BARK = Mat("Bark", (0.06, 0.03, 0.016), 0.85).m
WIRE = Mat("Wire", (0.012, 0.02, 0.012), 0.5).m
BULB = Mat("Bulb", (1, 0.6, 0.25), 0.2, Emission_Color=(1, 0.72, 0.22, 1), Emission_Strength=1.3).m


# ---- meshes ----------------------------------------------------------------------------------------------------------------------------
def mesh(name, verts, faces, mats, smooth=True, index=None):
    me = bpy.data.meshes.new(name)
    me.from_pydata([tuple(v) for v in verts], [], faces)
    for x in mats:
        me.materials.append(x)
    me.polygons.foreach_set("use_smooth", [smooth] * len(faces))
    if index:
        me.polygons.foreach_set("material_index", index)
    bm = bmesh.new()                                                                 # the line needs every face to look outwards
    bm.from_mesh(me)
    if all(e.is_manifold for e in bm.edges):
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(me)
    bm.free()
    me.update()
    return me


def put(me, at=(0, 0, 0), rot=(0, 0, 0), scale=1.0, name=None):
    o = bpy.data.objects.new(name or me.name, me)
    o.matrix_world = Matrix.LocRotScale(Vector(at), Euler(rot), Vector((scale,) * 3) if isinstance(scale, (int, float)) else Vector(scale))
    COLL.objects.link(o)
    return o


def line(o, w=0.014):
    if o.data.materials[-1] != INK:
        o.data.materials.append(INK)
    h = o.modifiers.new("Line", "SOLIDIFY")
    h.thickness, h.offset, h.use_flip_normals, h.use_rim, h.material_offset = w, 1, True, False, 99
    return o


def bevel(o, w, seg=3):
    b = o.modifiers.new("Bevel", "BEVEL")
    b.width, b.segments, b.limit_method = w, seg, "ANGLE"
    return o


def tube(verts, faces, pts, r0, r1, n=6):
    """Adds a tube along the points to verts/faces."""
    base = len(verts)
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        u = d.orthogonal().normalized()
        v = d.cross(u)
        r = r0 + (r1 - r0) * i / (len(pts) - 1)
        verts += [p + (u * math.cos(TAU * k / n) + v * math.sin(TAU * k / n)) * r for k in range(n)]
    for i in range(len(pts) - 1):
        for k in range(n):
            a, b = base + i * n + k, base + i * n + (k + 1) % n
            faces.append((a, b, b + n, a + n))


def twig(seed, length):
    """A fir twig along +X with two side shoots, needles all around, the points forward."""
    r = random.Random(seed)
    V, F = [], []
    shoots = [(Vector((0, 0, 0)), Vector((1, 0, 0)), length)]
    for t, s in ((0.25, 1), (0.42, -1)):
        shoots.append((Vector((length * t, 0, 0)), Vector((0.78, 0.6 * s, r.uniform(-0.1, 0.25))).normalized(), length * r.uniform(0.42, 0.55)))
    spines = []
    for p, d, l in shoots:
        bend = Vector((0, r.uniform(-0.12, 0.12), r.uniform(0, 0.12)))
        pts = [p + d * l * i / 8 + bend * l * (i / 8) ** 2 for i in range(9)]
        tube(V, F, pts, 0.011, 0.004)
        spines.append((pts, l))
    bark = len(F)
    for pts, l in spines:
        k = int(l * 62)
        for i in range(k * 3):
            t = min((i // 3 + 0.5 + r.uniform(-0.2, 0.2)) / k, 0.99) * 8
            j = min(int(t), 7)
            p = pts[j].lerp(pts[j + 1], t - j)
            d = (pts[j + 1] - pts[j]).normalized()
            side = Vector((-d.y, d.x, 0)) * (1, -1, 0)[i % 3] + Vector((0, 0, (0.12, 0.12, 0.7)[i % 3]))
            aim = (d * r.uniform(0.85, 1.05) + side * r.uniform(0.75, 0.95)).normalized()
            ln, w = r.uniform(0.15, 0.185) * (1 - 0.45 * (t / 8) ** 2), r.uniform(0.0165, 0.02)
            x = Vector((-aim.y, aim.x, 0)).normalized() * w
            y = aim.cross(x) * 0.7
            b = len(V)
            for f, g in ((0, 0.55), (0.35, 1), (0.7, 0.8)):
                q = p + aim * ln * f + d * 0.03 * f * f
                V.extend([q + x * g, q + y * g, q - x * g, q - y * g])
            V.append(p + aim * ln + d * 0.03)
            F.extend([(b + 4 * h + q, b + 4 * h + (q + 1) % 4, b + 4 * h + 4 + (q + 1) % 4, b + 4 * h + 4 + q) for h in (0, 1) for q in range(4)] + [(b + 8 + q, b + 8 + (q + 1) % 4, b + 12) for q in range(4)])
    return mesh(f"Twig{seed}", V, F, [BARK, NEEDLE], True, [0] * bark + [1] * (len(F) - bark))


def holly_leaf():
    """A leaf along +X with points at its edge, bent down at the sides."""
    half = [(0, 0.012), (0.05, 0.05), (0.075, 0.1), (0.12, 0.065), (0.17, 0.115), (0.205, 0.062), (0.25, 0.08), (0.27, 0.03), (0.33, 0.0)]
    V = [(x, s * y, 0.035 * math.sin(x * 9.5) - 1.6 * y * y) for s in (1, 0, -1) for x, y in half]
    n = len(half)
    return mesh("HollyLeaf", V, [(j * n + i, (j + 1) * n + i, (j + 1) * n + i + 1, j * n + i + 1) for j in (0, 1) for i in range(n - 1)], [HOLLY], True)


def sphere(name, mat, squash=1.0, band=None):
    n, k = 24, 16
    V = [(math.sin(math.pi * j / k) * math.cos(TAU * i / n), math.sin(math.pi * j / k) * math.sin(TAU * i / n), math.cos(math.pi * j / k) * squash) for j in range(k + 1) for i in range(n)]
    return mesh(name, V, [(j * n + i, (j + 1) * n + i, (j + 1) * n + (i + 1) % n, j * n + (i + 1) % n) for j in range(k) for i in range(n)], [mat, band] if band else [mat], True,
                [int(j in (5, 6, 9, 10)) for j in range(k) for i in range(n)] if band else None)


def prism(name, rings, z0, z1, mat, w=0.01):
    """An extruded outline (counterclockwise); with a second ring of as many points, a frame."""
    n = len(rings[0])
    V = [(x, y, z) for z in (z0, z1) for ring in rings for x, y in ring]
    m, F = len(rings) * n, []
    if len(rings) == 1:
        F = [tuple(range(n))[::-1], tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    else:
        for i in range(n):
            j = (i + 1) % n
            F += [(m + i, m + j, m + n + j, m + n + i), (n + i, n + j, j, i), (i, j, m + j, m + i), (n + j, n + i, m + n + i, m + n + j)]
    return line(bevel(put(mesh(name, V, F, [mat], False)), w), 0.02)


def strip(name, pts, width, mat, normal=None, fold=0.0, seed=0):
    """A cloth ribbon along the points; `normal`: direction across it at each point (default: in the door's plane)."""
    r, V = random.Random(seed), []
    ph, k, n = r.uniform(0, 9), 15, len(pts)
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, n - 1)] - pts[max(i - 1, 0)]).normalized()
        a = (normal[i] if normal else d.cross(Vector((0, 0, 1)))).normalized()
        up = a.cross(d).normalized()
        w = width[i] if isinstance(width, list) else width
        for j in range(k):
            s = j / (k - 1) * 2 - 1
            V.append(p + a * s * w / 2 + up * fold * (math.sin(s * 4.2 + ph + i * 0.09) * (0.5 + 0.5 * abs(s)) + 0.5 * math.sin(s * 9 - ph + i * 0.21)))
    o = put(mesh(name, V, [(i * k + j, i * k + j + 1, (i + 1) * k + j + 1, (i + 1) * k + j) for i in range(n - 1) for j in range(k - 1)], [mat]))
    o.modifiers.new("Solid", "SOLIDIFY").thickness = 0.012
    s = o.modifiers.new("Smooth", "SUBSURF")
    s.levels = s.render_levels = 2
    return line(o)


def bezier(p, n=24):
    p = [Vector(x) for x in p]
    out = []
    for i in range(n):
        t, q = i / (n - 1), p
        while len(q) > 1:
            q = [a.lerp(b, t) for a, b in zip(q, q[1:])]
        out.append(q[0])
    return out


# ---- the scene -------------------------------------------------------------------------------------------------------------------------
NEEDLE, DOOR = needles(), door()

x = -1.62
while x < 1.5:                                                                       # planks
    w = R.uniform(0.5, 0.62)
    prism("Plank", [[(x + 0.012, -2.2), (x + w - 0.012, -2.2), (x + w - 0.012, 2.2), (x + 0.012, 2.2)]], -0.2, R.uniform(-0.02, 0.0), DOOR, 0.022)
    x += w
put(mesh("Behind", [(-3, -3, -0.12), (3, -3, -0.12), (3, 3, -0.12), (-3, 3, -0.12)], [(0, 1, 2, 3)], [Mat("Dark", (0.004, 0.004, 0.006), 0.9).m]))

C = Vector((0, 0.02, 0))                                                             # middle of the wreath (the sign is at 0,0)
TWIGS = [twig(i, 0.4 + 0.05 * (i % 3)) for i in range(7)]


def fir(at, angle, tilt, scale):
    line(put(R.choice(TWIGS), at, (R.uniform(-0.35, 0.35), -tilt, angle), scale), 0.011)


for i in range(54):                                                                 # the wreath, three rows: inside, outside, on top
    a, row = TAU * i / 54 + R.uniform(-0.03, 0.03), i % 3
    rad = (0.82, 0.93, 0.87)[row] + R.uniform(-0.02, 0.02)
    lean = (0.2, -0.52, -0.12)[row] + R.uniform(-0.16, 0.16)
    fir((C.x + rad * math.cos(a), C.y + rad * math.sin(a), (0.07, 0.07, 0.17)[row] + R.uniform(0, 0.03)), a + math.pi / 2 + lean, R.uniform(0.02, 0.24), R.uniform(0.72, 0.95))
for i in range(17):                                                                  # boughs over the door
    px = -1.45 + 2.9 * (i + R.uniform(0.3, 0.7)) / 17
    fir((px, 1.93 - 0.12 * math.cos(px * 1.2) + R.uniform(-0.04, 0.08), R.uniform(0.06, 0.24)), -math.pi / 2 + px * 0.42 + R.uniform(-0.6, 0.6), R.uniform(0, 0.25), R.uniform(0.75, 1.1))

BALL, LEAF = sphere("Berry", BERRY), holly_leaf()
V, F = [], []
tube(V, F, [Vector((x / 100, 0, 0.035 * math.sin(x / 100 * 9.5))) for x in range(0, 30, 3)], 0.009, 0.003)
VEIN = mesh("Vein", V, F, [plain("VeinGreen", (0.16, 0.42, 0.13))])
for ang, turn, s in ((2.3, 0.4, 1.0), (0.72, 2.5, 0.95), (3.62, -0.9, 0.9), (5.75, 1.2, 1.0)):                 # holly
    m = C + Vector((math.cos(ang), math.sin(ang), 0)) * 0.9 + Vector((0, 0, 0.36))
    for k in (0, 2.3, 4.2):
        leaf = put(LEAF, m + Vector((math.cos(turn + k), math.sin(turn + k), 0)) * 0.03, (0, 0, turn + k), s)
        leaf.modifiers.new("Solid", "SOLIDIFY").thickness = 0.012
        line(leaf, 0.017)
        put(VEIN, leaf.location + Vector((0, 0, 0.004)), (0, 0, turn + k), s)
    for k in range(3):
        line(put(BALL, m + Vector((math.cos(turn + 1.1 + k * 2.1), math.sin(turn + 1.1 + k * 2.1), 0)) * 0.062 * s + Vector((0, 0, 0.07 + 0.02 * k)), (0, 0, 0), 0.066 * s), 0.3)
BAUBLE, RED, CAP = sphere("Bauble", BRASS, 1.0, LIGHT), sphere("BaubleRed", BERRY, 1.0, SNOW), sphere("Cap", OLD)
for ang, ball, s in ((1.2, BAUBLE, 0.105), (2.95, BAUBLE, 0.11), (0.02, RED, 0.105), (3.98, RED, 0.092), (5.4, BAUBLE, 0.092), (1.88, RED, 0.088)):
    p, lean = C + Vector((0.89 * math.cos(ang), 0.89 * math.sin(ang), 0.34)), R.uniform(-0.5, 0.5)
    line(put(ball, p, (-1.25, 0, lean), s), 0.2)
    line(put(CAP, p + Vector((-math.sin(lean), math.cos(lean), 0.1)) * s, (0, 0, lean), (0.036, 0.03, 0.03)), 0.6)

LAMP = sphere("Bulb", BULB, 1.5)                                                     # a string of small lights
wire = []
for i in range(241):
    a = TAU * i / 240
    r = 0.88 + 0.12 * math.sin(a * 7)
    wire.append(C + Vector((r * math.cos(a), r * math.sin(a), 0.25 + 0.03 * math.sin(a * 23))))
V, F = [], []
tube(V, F, wire, 0.009, 0.009, 6)
put(mesh("WireString", V, F, [WIRE]))
for i in range(10, 240, 22):
    p = wire[i] + Vector((0, 0, 0.045))
    put(LAMP, p, (0, 0, 0), 0.032)
    l = bpy.data.lights.new("Glow", "POINT")
    l.energy, l.color, l.shadow_soft_size = 0.5, (1, 0.56, 0.22), 0.03
    put(l, p + Vector((0, 0, 0.05)))

sq = lambda r: [(0, -r), (r, 0), (0, r), (-r, 0)]                                    # the sign
prism("SignBack", [sq(0.565)], 0.035, 0.1, OLD, 0.012)
prism("SignFrame", [sq(0.57), sq(0.415)], 0.125, 0.25, BRASS, 0.028)
prism("SignField", [sq(0.41)], 0.05, 0.12, ENAMEL, 0.005)
prism("T", [[(-0.05, -0.31), (0.06, -0.22), (0.06, 0.055), (0.175, 0.055), (0.22, 0.145), (-0.22, 0.145), (-0.175, 0.055), (-0.06, 0.055)]], 0.15, 0.225, LIGHT, 0.02)
rivet = sphere("Rivet", BRASS, 0.6)
for px, py in ((0, 0.492), (0, -0.492), (0.492, 0), (-0.492, 0)):
    line(put(rivet, (px, py, 0.25), (0, 0, 0), 0.036), 0.25)

strip("Hanger", bezier([(0.02, 2.1, 0.03), (0.0, 1.6, 0.05), (0.0, 1.2, 0.08), (0, 0.98, 0.2)]), 0.2, VELVET, fold=0.012, seed=3)
K = Vector((0, -0.98, 0.36))                                                         # the bow
for s in (-1, 1):
    loop = bezier([K, K + Vector((0.3 * s, 0.34, 0.12)), K + Vector((0.72 * s, 0.3, 0.1)), K + Vector((0.74 * s, -0.16, -0.02)), K + Vector((0.34 * s, -0.16, -0.02)), K + Vector((0, 0, -0.03))], 40)
    n = len(loop)
    strip("Loop", loop, [0.1 + 0.15 * math.sin(math.pi * i / (n - 1)) ** 0.7 for i in range(n)], VELVET,
          [Vector((0.25 * s, 0.55, 1.0 - 0.3 * math.sin(math.pi * i / (n - 1)))) for i in range(n)], 0.021, 5 + s)
    tail = bezier([K + Vector((0, 0, -0.02)), K + Vector((0.12 * s, -0.2, 0.0)), K + Vector((0.16 * s, -0.36, -0.14)), K + Vector((0.34 * s, -0.5, -0.12)), K + Vector((0.3 * s, -0.7, -0.2))], 30)
    strip("Tail", tail, [0.09 + 0.12 * min(1, i / 12) for i in range(30)], VELVET, fold=0.03, seed=9 + s)
strip("Knot", bezier([K + Vector((0.01, 0.13, -0.06)), K + Vector((0.0, 0.12, 0.09)), K + Vector((0, 0, 0.11)), K + Vector((0.01, -0.12, 0.09)), K + Vector((0, -0.14, -0.06))], 24),
      [0.125 + 0.035 * abs(i / 11.5 - 1) for i in range(24)], VELVET, [Vector((1, 0.12, 0))] * 24, 0.016, 21)

nx, nz = 300, 60                                                                     # snow on the sill
V = []
for j in range(nz):
    for i in range(nx):
        px, t = -1.6 + 3.2 * i / (nx - 1), j / (nz - 1)
        h = -1.6 + 0.07 * math.sin(px * 1.9 + 0.8) + 0.12 * noise.noise((px * 1.7, 3.1, 0)) + 0.12 * abs(px / 1.3) ** 3
        a = t * math.pi / 2
        bump = 0.1 * noise.noise((px * 2.3, t * 2.0, 7))
        V.append((px, h - 0.5 * (1 - math.cos(a)) + bump * 0.7, 0.62 * math.sin(a) + bump - 0.02))
line(put(mesh("SillSnow", V, [(j * nx + i, (j + 1) * nx + i, (j + 1) * nx + i + 1, j * nx + i + 1) for j in range(nz - 1) for i in range(nx - 1)], [SNOW])), 0.016)


# ---- light, camera ---------------------------------------------------------------------------------------------------------------------
def area(at, size, energy, colour):
    l = bpy.data.lights.new("Area", "AREA")
    l.size, l.energy, l.color = size, energy, colour
    o = put(l, at)
    o.rotation_euler = (-Vector(at)).to_track_quat("-Z", "Y").to_euler()


area((-2.6, 3.2, 3.0), 1.3, 190, (1.0, 0.88, 0.7))                                    # porch lamp
area((-0.5, 0.9, 1.6), 0.25, 5.5, (1.0, 0.76, 0.46))                                 # a little more on the sign
area((3.4, 0.4, 3.0), 3.0, 34, (0.42, 0.62, 1.0))                                    # evening sky
S.world = S.world or bpy.data.worlds.new("World")
S.world.use_nodes = True
bg = next(n for n in S.world.node_tree.nodes if n.type == "BACKGROUND")
bg.inputs[0].default_value, bg.inputs[1].default_value = (0.5, 0.62, 0.9, 1), 0.52
cam = bpy.data.cameras.new("Cam")
cam.type, cam.ortho_scale = "ORTHO", 3.7
S.camera = put(cam, (0, 0, 8))
S.render.engine = "CYCLES"
S.render.resolution_x, S.render.resolution_y, S.render.resolution_percentage = 246, 370, PERCENT
c = S.cycles
c.samples, c.use_adaptive_sampling, c.adaptive_threshold, c.use_denoising, c.denoiser, c.max_bounces, c.seed = SAMPLES, True, 0.03, True, "OPENIMAGEDENOISE", 6, 25
c.sample_clamp_indirect, c.transparent_max_bounces = 4, 48
S.render.use_persistent_data = False
S.view_settings.view_transform = "Standard"
S.view_settings.look = "None"
S.view_settings.exposure = 0.0
S.render.image_settings.file_format = "PNG"
S.render.filepath = OUT
bpy.ops.render.render(write_still=True)

"""Builds christmas_stage.blend from stage.py and plate.png.

    blender --background --factory-startup --python-exit-code 1 --python build.py

Like the game's own boards, the look is painted into one texture and drawn without lighting.
"""
import math
import os
import sys

import bpy

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import stage  # noqa: E402
from stage import layout  # noqa: E402


def clear():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def plate_material():
    img = bpy.data.images.load(os.path.join(HERE, "plate.png"))
    img.pack()
    mat = bpy.data.materials.new("ChristmasStage")
    nt = mat.node_tree
    nt.nodes.clear()
    tex = nt.nodes.new("ShaderNodeTexImage")
    tex.image = img
    tex.extension = "EXTEND"
    emit = nt.nodes.new("ShaderNodeEmission")
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    nt.links.new(tex.outputs["Color"], emit.inputs["Color"])
    nt.links.new(emit.outputs["Emission"], out.inputs["Surface"])
    return mat


def add_part(name, verts, uvs, faces, mat, col):
    me = bpy.data.meshes.new(name)
    me.from_pydata(verts, [], faces)
    layer = me.uv_layers.new(name="UVMap")
    for loop in me.loops:
        layer.data[loop.index].uv = uvs[loop.vertex_index]
    me.materials.append(mat)
    me.validate()
    ob = bpy.data.objects.new(name, me)
    col.objects.link(ob)
    return ob


def add_camera(scene):
    cam = bpy.data.cameras.new("BattleCamera")
    cam.sensor_fit = "VERTICAL"
    cam.angle_y = math.radians(layout.VFOV_DEG)
    ob = bpy.data.objects.new("BattleCamera", cam)
    ob.location = layout.CAM_LOC
    ob.rotation_euler = (math.radians(layout.CAM_ROT_X_DEG), 0, 0)
    scene.collection.objects.link(ob)
    scene.camera = ob


def main():
    clear()
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE"
    scene.view_settings.view_transform = "Standard"
    scene.render.resolution_x, scene.render.resolution_y = 1920, 1080
    scene.render.filter_size = 0.5
    world = bpy.data.worlds.new("World")
    world.color = (0.05, 0.04, 0.04)
    scene.world = world
    col = bpy.data.collections.new("Board")
    scene.collection.children.link(col)
    mat = plate_material()
    for name, (verts, uvs, faces) in stage.parts().items():
        add_part(name, verts, uvs, faces, mat, col)
    add_camera(scene)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "christmas_stage.blend"), compress=True)
    print("built christmas_stage.blend")


main()

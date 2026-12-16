"""Renders christmas_stage.blend from the game camera and checks it against the plate.

    blender --background christmas_stage.blend --python-exit-code 1 --python check.py

16:9 must reproduce the painting; 21:9 phones and 4:3 tablets (the game keeps the 16:9 width there,
see PerspectiveResolutionAdapt.cs) must never see past the board.
"""
import math
import os
import sys
import tempfile

import bpy
import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import stage  # noqa: E402
from stage import layout  # noqa: E402

VOID = (1.0, 0.0, 1.0)
failures = []


def render(w, h, fit):
    scene = bpy.context.scene
    cam = scene.camera.data
    scene.render.resolution_x, scene.render.resolution_y = w, h
    scene.render.resolution_percentage = 100
    tan_v = math.tan(math.radians(layout.VFOV_DEG) / 2)
    if fit == "VERTICAL":
        cam.sensor_fit, cam.angle_y = "VERTICAL", math.radians(layout.VFOV_DEG)
    else:  # keep the 16:9 width, like the game does on narrower screens
        cam.sensor_fit, cam.angle_x = "HORIZONTAL", 2 * math.atan(tan_v * 16 / 9)
    path = os.path.join(tempfile.gettempdir(), f"stage_check_{w}x{h}.png")
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    img = bpy.data.images.load(path)
    px = np.array(img.pixels[:], dtype=np.float32).reshape(h, w, 4)[::-1, :, :3]
    bpy.data.images.remove(img)
    return px


def main():
    bpy.context.scene.world.color = VOID
    got = render(stage.REF_W, stage.REF_H, "VERTICAL")
    plate = bpy.data.images.load(os.path.join(HERE, "plate.png"))
    pw, ph = plate.size
    want = np.array(plate.pixels[:], dtype=np.float32).reshape(ph, pw, 4)[::-1, :, :3]
    want = want[stage.PAD_Y:stage.PAD_Y + stage.REF_H, stage.PAD_X:stage.PAD_X + stage.REF_W]
    diff = np.abs(got - want).mean() * 255
    print(f"16:9 render differs from the painting by {diff:.2f} levels on average")
    if diff > 4:
        failures.append(f"16:9 render is not the painting ({diff:.1f} levels)")
    for w, h, fit in ((2100, 900, "VERTICAL"), (1200, 900, "HORIZONTAL")):
        px = render(w, h, fit)
        void = (np.abs(px - VOID).sum(axis=2) < 0.05).mean()
        print(f"{w}x{h}: {void * 100:.2f}% void")
        if void > 0:
            failures.append(f"{w}x{h} sees past the board ({void * 100:.2f}%)")
    for f in failures:
        print("FAIL:", f)
    print(f"check: {len(failures)} failure(s)")
    if failures:
        sys.exit(1)


main()

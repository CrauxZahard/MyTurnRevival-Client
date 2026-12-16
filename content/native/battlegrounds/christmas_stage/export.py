"""Writes board.json: the stage's meshes as Unity takes them (x, up, depth; clockwise front faces).

    python export.py

StageBoards (native/Assets/Editor/Pipeline) turns it into the battleground prefab.
"""
import json
import os

import stage

HERE = os.path.dirname(os.path.abspath(__file__))


def board():
    parts = []
    for name, (verts, uvs, quads) in stage.parts().items():
        parts.append({
            "name": name,
            "vertices": [[round(x, 5), round(z, 5), round(y, 5)] for x, y, z in verts],
            "uvs": [[round(u, 6), round(v, 6)] for u, v in uvs],
            "triangles": [i for a, b, c, d in quads for i in (a, c, b, a, d, c)],
        })
    return {"parts": parts}


if __name__ == "__main__":
    with open(os.path.join(HERE, "board.json"), "w", newline="\n") as f:
        json.dump(board(), f, separators=(",", ":"))
    print("wrote board.json")

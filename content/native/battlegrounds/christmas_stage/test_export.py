"""The board as the game gets it: Unity axes (x, up, depth) and clockwise front faces."""
import unittest

import export
import stage
from stage import layout


def to_blender(v):
    return (v[0], v[2], v[1])


class Export(unittest.TestCase):
    def test_vertices_are_the_stage_with_y_and_z_swapped(self):
        for part in export.board()["parts"]:
            want = stage.parts()[part["name"]][0]
            self.assertEqual(len(part["vertices"]), len(want))
            for got, w in zip(part["vertices"], want):
                for a, b in zip(to_blender(got), w):
                    self.assertAlmostEqual(a, b, places=4)

    def test_both_parts_keep_their_uvs(self):
        parts = {p["name"]: p for p in export.board()["parts"]}
        self.assertEqual(sorted(parts), ["Backdrop", "Floor"])
        for name, part in parts.items():
            for got, want in zip(part["uvs"], stage.parts()[name][1]):
                self.assertAlmostEqual(got[0], want[0], places=5)
                self.assertAlmostEqual(got[1], want[1], places=5)

    def test_every_triangle_is_clockwise_on_screen(self):  # Unity's front face
        for part in export.board()["parts"]:
            t = part["triangles"]
            self.assertEqual(len(t), 6 * len(stage.parts()[part["name"]][2]))
            for i in range(0, len(t), 3):
                a, b, c = (layout.project(to_blender(part["vertices"][k]), 1672, 941) for k in t[i:i + 3])
                area = (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0])
                self.assertGreater(area, 0)  # pixel y points down


if __name__ == "__main__":
    unittest.main()

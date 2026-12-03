// Ported from the 2.1 arm64 build (Tools.UIPolygon). All methods ported, incl. ctor field initializers and the
// [Range] attributes the stub dropped (Sides 3..360, Rotation 0..360, VerticesDistances 0..1).
// Unity 6: UIVertex.uv0 is a Vector4 (2018: Vector2); the Vector2 uv converts implicitly (z = w = 0) as before.
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class UIPolygon : MaskableGraphic
	{
		public bool Fill = true;

		public float Thickness = 5f;

		[Range(3f, 360f)]
		public int Sides = 3;

		[Range(0f, 360f)]
		public float Rotation;

		[Range(0f, 1f)]
		public float[] VerticesDistances = new float[3];

		private float size;

		private UIVertex[] vbo = new UIVertex[4];

		public void DrawPolygon(int sides)
		{
			Sides = sides;
			VerticesDistances = new float[sides + 1];
			for (int i = 0; i < sides; i++)
			{
				VerticesDistances[i] = 1f;
			}
			Rotation = 0f;
		}

		public void DrawPolygon(int sides, float[] verticesDistances)
		{
			Sides = sides;
			VerticesDistances = verticesDistances;
			Rotation = 0f;
		}

		public void DrawPolygon(int sides, float[] verticesDistances, float rotation)
		{
			Sides = sides;
			VerticesDistances = verticesDistances;
			Rotation = rotation;
		}

		private void Update()
		{
			size = rectTransform.rect.width;
			if (rectTransform.rect.width > rectTransform.rect.height)
			{
				size = rectTransform.rect.height;
			}
			else
			{
				size = rectTransform.rect.width;
			}
			Thickness = Mathf.Clamp(Thickness, 0f, size * 0.5f);
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
			Vector2 prevX = Vector2.zero;
			Vector2 prevY = Vector2.zero;
			Vector2 uv0 = new Vector2(0f, 0f);
			Vector2 uv1 = new Vector2(0f, 1f);
			Vector2 uv2 = new Vector2(1f, 1f);
			Vector2 uv3 = new Vector2(1f, 0f);
			float degrees = 360f / Sides;
			int vertices = Sides + 1;
			if (VerticesDistances.Length != vertices)
			{
				VerticesDistances = new float[vertices];
				for (int i = 0; i < vertices - 1; i++)
				{
					VerticesDistances[i] = 1f;
				}
			}
			// last vertex is also the first
			VerticesDistances[vertices - 1] = VerticesDistances[0];
			for (int i = 0; i < vertices; i++)
			{
				float outer = -rectTransform.pivot.x * size * VerticesDistances[i];
				float inner = -rectTransform.pivot.x * size * VerticesDistances[i] + Thickness;
				float rad = (degrees * i + Rotation) * Mathf.Deg2Rad;
				float c = Mathf.Cos(rad);
				float s = Mathf.Sin(rad);
				uv0 = new Vector2(0f, 1f);
				uv1 = new Vector2(1f, 1f);
				uv2 = new Vector2(1f, 0f);
				uv3 = new Vector2(0f, 0f);
				Vector2 pos0 = prevX;
				Vector2 pos1 = new Vector2(outer * c, outer * s);
				Vector2 pos2;
				Vector2 pos3;
				if (Fill)
				{
					pos2 = Vector2.zero;
					pos3 = Vector2.zero;
				}
				else
				{
					pos2 = new Vector2(inner * c, inner * s);
					pos3 = prevY;
				}
				prevX = pos1;
				prevY = pos2;
				SetVbo(new Vector2[4] { pos0, pos1, pos2, pos3 }, new Vector2[4] { uv0, uv1, uv2, uv3 });
				vh.AddUIVertexQuad(vbo);
			}
		}

		private void SetVbo(Vector2[] vertices, Vector2[] uvs)
		{
			for (int i = 0; i < vertices.Length; i++)
			{
				UIVertex vert = UIVertex.simpleVert;
				vert.color = color;
				vert.position = vertices[i];
				vert.uv0 = uvs[i];
				vbo[i] = vert;
			}
		}
	}
}

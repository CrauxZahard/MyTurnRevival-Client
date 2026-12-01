// Ported from the 2.1 arm64 build (Tools.UIGradient). All methods ported (incl. ctor field initializer).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class UIGradient : BaseMeshEffect
	{
		public enum Type
		{
			Vertical = 0,
			Horizontal = 1
		}

		public Type GradientType;

		public float Offset;

		public Gradient gradient;

		private List<UIVertex> vertexList = new List<UIVertex>();

		public override void ModifyMesh(VertexHelper helper)
		{
			if (!IsActive() || helper.currentVertCount == 0)
			{
				return;
			}
			vertexList.Clear();
			helper.GetUIVertexStream(vertexList);
			int count = vertexList.Count;
			switch (GradientType)
			{
			case Type.Vertical:
			{
				float min = vertexList[0].position.y;
				float max = vertexList[0].position.y;
				for (int i = count - 1; i > 0; i--)
				{
					float y = vertexList[i].position.y;
					if (y > max)
					{
						max = y;
					}
					else if (y < min)
					{
						min = y;
					}
				}
				float scale = 1f / (max - min);
				UIVertex vertex = default(UIVertex);
				for (int j = 0; j < helper.currentVertCount; j++)
				{
					helper.PopulateUIVertex(ref vertex, j);
					vertex.color = gradient.Evaluate((vertex.position.y - min) * scale - Offset);
					helper.SetUIVertex(vertex, j);
				}
				break;
			}
			case Type.Horizontal:
			{
				float min = vertexList[0].position.x;
				float max = vertexList[0].position.x;
				for (int i = count - 1; i > 0; i--)
				{
					float x = vertexList[i].position.x;
					if (x > max)
					{
						max = x;
					}
					else if (x < min)
					{
						min = x;
					}
				}
				float scale = 1f / (max - min);
				UIVertex vertex = default(UIVertex);
				for (int j = 0; j < helper.currentVertCount; j++)
				{
					helper.PopulateUIVertex(ref vertex, j);
					vertex.color = gradient.Evaluate((vertex.position.x - min) * scale - Offset);
					helper.SetUIVertex(vertex, j);
				}
				break;
			}
			}
		}
	}
}

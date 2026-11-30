// Ported from the 2.1 arm64 IL2CPP code (UnityEngine.UI.TextSpacingEx). All ported.
using System.Collections.Generic;

namespace UnityEngine.UI
{
	public class TextSpacingEx : BaseMeshEffect
	{
		public float _textSpacing = 1f;

		private Text refText;

		protected override void Awake()
		{
			refText = GetComponent<Text>();
		}

		// PORT?: the code maps the triangle stream to characters as 6 vertices per character of refText.text. Unity
		// 2018 made a quad for every character; since 2019.1 Text skips whitespace and rich-text tags, so with spaces or
		// tags the spacing lands on the wrong characters. Kept as in 2.1.
		public override void ModifyMesh(VertexHelper vh)
		{
			if (!IsActive() || vh.currentVertCount == 0)
			{
				return;
			}
			List<UIVertex> list = new List<UIVertex>();
			vh.GetUIVertexStream(list);
			int currentIndexCount = vh.currentIndexCount;
			Vector3 vector = Vector3.zero;
			if (refText == null)
			{
				refText = GetComponent<Text>();
			}
			string text = refText.text;
			if (refText.alignment == TextAnchor.UpperRight || refText.alignment == TextAnchor.MiddleRight || refText.alignment == TextAnchor.LowerRight)
			{
				int num = 0;
				int num2 = -1;
				for (int i = currentIndexCount - 1; i >= 0; i--)
				{
					int num3 = i / 6;
					if (num3 >= text.Length)
					{
						break;
					}
					int num4 = (i + 1) % 6;
					if (num4 == 0 && text[num3] == '>' && refText.supportRichText && i >= 6)
					{
						num2 = text.LastIndexOf('<', num3);
					}
					if (num3 < num2)
					{
						num2 = -1;
					}
					if (num2 == -1 && num4 == 0 && num >= 6)
					{
						vector.x -= _textSpacing;
					}
					UIVertex vertex = list[i];
					vertex.position += vector;
					list[i] = vertex;
					SetQuadVertex(vh, vertex, i);
					if (num2 == -1)
					{
						num++;
					}
				}
			}
			else
			{
				int num5 = 0;
				int num6 = -1;
				for (int j = 0; j < currentIndexCount; j++)
				{
					int num7 = j / 6;
					if (num7 >= text.Length)
					{
						break;
					}
					int num8 = j % 6;
					if (num8 == 0 && text[num7] == '<' && refText.supportRichText)
					{
						num6 = text.IndexOf('>', num7);
					}
					if (num7 > num6)
					{
						num6 = -1;
					}
					if (num8 == 0 && num5 >= 6 && num6 == -1)
					{
						vector.x += _textSpacing;
					}
					UIVertex vertex2 = list[j];
					vertex2.position += vector;
					list[j] = vertex2;
					SetQuadVertex(vh, vertex2, j);
					if (num6 == -1)
					{
						num5++;
					}
				}
			}
			if (refText.alignment == TextAnchor.UpperCenter || refText.alignment == TextAnchor.MiddleCenter || refText.alignment == TextAnchor.LowerCenter)
			{
				vector *= -0.5f;
				for (int k = 0; k < currentIndexCount; k++)
				{
					UIVertex vertex3 = list[k];
					vertex3.position += vector;
					list[k] = vertex3;
					SetQuadVertex(vh, vertex3, k);
				}
			}
		}

		// Inlined in the original at each of the three loops: stream index (6 per quad) -> quad vertex (4 per quad).
		private static void SetQuadVertex(VertexHelper vh, UIVertex vertex, int streamIndex)
		{
			int num = streamIndex % 6;
			if (num <= 2)
			{
				vh.SetUIVertex(vertex, streamIndex / 6 * 4 + num);
			}
			else if (num == 4)
			{
				vh.SetUIVertex(vertex, streamIndex / 6 * 4 + 3);
			}
		}
	}
}

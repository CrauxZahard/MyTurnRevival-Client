// Ported from the 2.1 arm64 build (ImageUtil, global namespace: polygon intersection helpers).
// All methods ported. Revival: none needed.
using System.Collections.Generic;
using UnityEngine;

public class ImageUtil
{
	public static bool Contains(Vector2 p, List<Vector2> vertices)
	{
		int count = vertices.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			Vector2 vector = vertices[i];
			Vector2 vector2 = vertices[(i + 1) % count];
			if (((vector.y <= p.y && vector2.y > p.y) || (vector.y > p.y && vector2.y <= p.y)) && p.x < vector.x + (vector2.x - vector.x) * ((p.y - vector.y) / (vector2.y - vector.y)))
			{
				num++;
			}
		}
		return num % 2 == 1;
	}

	public static bool Between(float a, float X0, float X1)
	{
		double num = a - X0;
		double num2 = a - X1;
		if (num < 1E-08 && num2 > -1E-08)
		{
			return true;
		}
		if (num2 < 1E-06 && num > -1E-08)
		{
			return true;
		}
		return false;
	}

	public static bool GetIntersection(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, out Vector2 interPoint)
	{
		interPoint = Vector2.zero;
		if ((double)Mathf.Abs(p1.x - p2.x) < 1E-06 && (double)Mathf.Abs(p3.x - p4.x) < 1E-06)
		{
			return false;
		}
		if ((double)Mathf.Abs(p1.x - p2.x) < 1E-06)
		{
			// First segment vertical.
			if (Between(p1.x, p3.x, p4.x))
			{
				float num = (p1.x - p3.x) * ((p4.y - p3.y) / (p4.x - p3.x)) + p3.y;
				if (Between(num, p1.y, p2.y))
				{
					interPoint.x = p1.x;
					interPoint.y = num;
					return true;
				}
			}
			return false;
		}
		if ((double)Mathf.Abs(p3.x - p4.x) < 1E-06)
		{
			// Second segment vertical.
			if (Between(p3.x, p1.x, p2.x))
			{
				float num2 = (p2.y - p1.y) / (p2.x - p1.x) * (p3.x - p2.x) + p2.y;
				if (Between(num2, p3.y, p4.y))
				{
					interPoint.x = p3.x;
					interPoint.y = num2;
					return true;
				}
			}
			return false;
		}
		float num3 = (p2.y - p1.y) / (p2.x - p1.x);
		float num4 = (p4.y - p3.y) / (p4.x - p3.x);
		if ((double)Mathf.Abs(num3 - num4) < 1E-06)
		{
			return false;
		}
		float num5 = (p3.y - p1.y - (num4 * p3.x - num3 * p1.x)) / (num3 - num4);
		if (Between(num5, p1.x, p2.x) && Between(num5, p3.x, p4.x))
		{
			interPoint.x = num5;
			interPoint.y = p1.y + num3 * (num5 - p1.x);
			return true;
		}
		return false;
	}

	public static bool PolygonClip(List<Vector2> poly1, List<Vector2> poly2, out List<Vector2> interPoly)
	{
		interPoly = new List<Vector2>();
		if (poly1.Count < 3 || poly2.Count < 3)
		{
			return false;
		}
		Vector2 interPoint;
		// Intersections of the edges.
		for (int i = 0; i < poly1.Count; i++)
		{
			int index = (i + 1) % poly1.Count;
			for (int j = 0; j < poly2.Count; j++)
			{
				int index2 = (j + 1) % poly2.Count;
				if (GetIntersection(poly1[i], poly1[index], poly2[j], poly2[index2], out interPoint))
				{
					interPoly.Add(interPoint);
				}
			}
		}
		// Corners inside the other polygon.
		for (int k = 0; k < poly1.Count; k++)
		{
			if (Contains(poly1[k], poly2))
			{
				interPoly.Add(poly1[k]);
			}
		}
		for (int l = 0; l < poly2.Count; l++)
		{
			if (Contains(poly2[l], poly1))
			{
				interPoly.Add(poly2[l]);
			}
		}
		if (interPoly.Count <= 0)
		{
			return false;
		}
		interPoly = EdgeUtil.CreateConvexOutside(interPoly);
		return true;
	}
}

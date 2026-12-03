// Ported from the 2.1 arm64 build (EdgeUtil incl. <>c). All methods ported.
// Revival: none needed.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EdgeUtil
{
	private static Dictionary<Vector2, bool> pointCheckFlags;

	public static List<Vector2> GetPoints(Texture2D t2d)
	{
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < t2d.width; i++)
		{
			for (int j = 0; j < t2d.height; j++)
			{
				if (t2d.GetPixel(i, j).a > 0f)
				{
					list.Add(new Vector2(i, j));
				}
			}
		}
		return CreateConcaveOutside(list);
	}

	public static List<Vector2> CreateConcaveOutside(List<Vector2> corners)
	{
		List<Vector2> list = new List<Vector2>();
		Vector2 vector = corners.OrderBy((Vector2 a) => a.x).ToList()[0];
		Vector2 vector2 = Vector2.zero;
		Vector2 vector3 = new Vector2(0f, 1f);
		Vector2 vector4 = Vector2.zero;
		list.Add(vector);
		corners.Remove(vector);
		do
		{
			float num = 360f;
			int num2 = 0;
			bool flag;
			do
			{
				num2++;
				flag = false;
				foreach (Vector2 corner in corners)
				{
					if (!(corner == vector) && !(Vector2.SqrMagnitude(corner - vector) > (float)num2))
					{
						float num3 = Vector3.Angle(vector3, corner - vector);
						if (num3 < num)
						{
							flag = true;
							vector2 = corner;
							num = num3;
						}
					}
				}
			}
			while (!flag);
			if (list.Count >= 2)
			{
				vector4 = vector2 - list[list.Count - 2];
				if (Vector3.Angle(vector4, list[list.Count - 1] - list[list.Count - 2]) == 0f)
				{
					list.RemoveAt(list.Count - 1);
				}
			}
			list.Add(vector2);
			corners.Remove(vector2);
			vector3 = vector2 - vector;
			vector = vector2;
			vector2 = Vector2.zero;
		}
		while (corners.Count > 0);
		return list;
	}

	public static List<Vector2> CreateConvexOutside(List<Vector2> corners)
	{
		List<Vector2> list = new List<Vector2>();
		Vector2 vector = corners.OrderBy((Vector2 a) => a.x).ToList()[0];
		Vector2 vector2 = Vector2.zero;
		Vector2 vector3 = new Vector2(0f, 1f);
		Vector2 vector4 = Vector2.zero;
		list.Add(vector);
		Vector2 vector5 = vector;
		do
		{
			float num = 360f;
			foreach (Vector2 corner in corners)
			{
				if (!(corner == vector5))
				{
					float num2 = Vector3.Angle(vector3, corner - vector5);
					if (num2 < num)
					{
						num = num2;
						vector2 = corner;
					}
				}
			}
			if (list.Count >= 2)
			{
				vector4 = vector2 - list[list.Count - 2];
				if (Vector3.Angle(vector4, list[list.Count - 1] - list[list.Count - 2]) == 0f)
				{
					list.RemoveAt(list.Count - 1);
				}
			}
			list.Add(vector2);
			corners.Remove(vector2);
			vector3 = vector2 - vector5;
			vector5 = vector2;
			vector2 = Vector2.zero;
		}
		while (vector5 != vector);
		return list;
	}
}

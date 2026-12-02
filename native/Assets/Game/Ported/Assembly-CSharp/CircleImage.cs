// Ported from the 2.1 arm64 build (CircleImage). All methods ported (incl. ctor field initializers).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

public class CircleImage : BaseMeshEffect, ICanvasRaycastFilter
{
	public float fillPercent = 1f;

	public bool fill = true;

	public float thickness = 5f;

	public int segements = 30;

	protected Image image;

	private List<Vector3> innerVertices;

	private List<Vector3> outterVertices;

	protected override void Awake()
	{
		innerVertices = new List<Vector3>();
		outterVertices = new List<Vector3>();
		image = GetComponent<Image>();
	}

	private void Update()
	{
		thickness = Mathf.Clamp(thickness, 0f, image.rectTransform.rect.width * 0.5f);
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		vh.Clear();
		innerVertices.Clear();
		outterVertices.Clear();
		float degreeDelta = 6.2831855f / (float)segements;
		int curSegements = (int)(fillPercent * (float)segements);
		float tw = image.rectTransform.rect.width;
		float th = image.rectTransform.rect.height;
		float outerRadius = image.rectTransform.pivot.x * tw;
		float innerRadius = image.rectTransform.pivot.x * tw - thickness;
		Vector4 uv = (image.overrideSprite != null) ? DataUtility.GetOuterUV(image.overrideSprite) : Vector4.zero;
		float uvCenterX = (uv.x + uv.z) * 0.5f;
		float uvCenterY = (uv.y + uv.w) * 0.5f;
		float uvScaleX = (uv.z - uv.x) / tw;
		float uvScaleY = (uv.w - uv.y) / th;
		float curDegree = 0f;
		UIVertex uiVertex;
		int verticeCount;
		int triangleCount;
		Vector2 curVertice;
		if (fill)
		{
			curVertice = Vector2.zero;
			verticeCount = curSegements + 1;
			uiVertex = default(UIVertex);
			uiVertex.color = image.color;
			uiVertex.position = curVertice;
			uiVertex.uv0 = new Vector2(curVertice.x * uvScaleX + uvCenterX, curVertice.y * uvScaleY + uvCenterY);
			vh.AddVert(uiVertex);
			for (int i = 1; i < verticeCount; i++)
			{
				float cosA = Mathf.Cos(curDegree);
				float sinA = Mathf.Sin(curDegree);
				curVertice = new Vector2(cosA * outerRadius, sinA * outerRadius);
				curDegree += degreeDelta;
				uiVertex = default(UIVertex);
				uiVertex.color = image.color;
				uiVertex.position = curVertice;
				uiVertex.uv0 = new Vector2(curVertice.x * uvScaleX + uvCenterX, curVertice.y * uvScaleY + uvCenterY);
				vh.AddVert(uiVertex);
				outterVertices.Add(curVertice);
			}
			triangleCount = curSegements * 3;
			int j = 0;
			int vIdx = 1;
			while (j < triangleCount - 3)
			{
				vh.AddTriangle(vIdx, 0, vIdx + 1);
				j += 3;
				vIdx++;
			}
			if (fillPercent == 1f)
			{
				vh.AddTriangle(verticeCount - 1, 0, 1);
			}
			return;
		}
		verticeCount = curSegements * 2;
		for (int k = 0; k < verticeCount; k += 2)
		{
			float cosA = Mathf.Cos(curDegree);
			float sinA = Mathf.Sin(curDegree);
			curDegree += degreeDelta;
			curVertice = new Vector3(cosA * innerRadius, sinA * innerRadius);
			uiVertex = default(UIVertex);
			uiVertex.color = image.color;
			uiVertex.position = curVertice;
			uiVertex.uv0 = new Vector2(curVertice.x * uvScaleX + uvCenterX, curVertice.y * uvScaleY + uvCenterY);
			vh.AddVert(uiVertex);
			innerVertices.Add(curVertice);
			curVertice = new Vector3(cosA * outerRadius, sinA * outerRadius);
			uiVertex = default(UIVertex);
			uiVertex.color = image.color;
			uiVertex.position = curVertice;
			uiVertex.uv0 = new Vector2(curVertice.x * uvScaleX + uvCenterX, curVertice.y * uvScaleY + uvCenterY);
			vh.AddVert(uiVertex);
			outterVertices.Add(curVertice);
		}
		triangleCount = curSegements * 3 * 2;
		int m = 0;
		int vIdx2 = 0;
		while (m < triangleCount - 6)
		{
			vh.AddTriangle(vIdx2 + 1, vIdx2, vIdx2 + 3);
			vh.AddTriangle(vIdx2, vIdx2 + 2, vIdx2 + 3);
			m += 6;
			vIdx2 += 2;
		}
		if (fillPercent == 1f)
		{
			vh.AddTriangle(verticeCount - 1, verticeCount - 2, 1);
			vh.AddTriangle(verticeCount - 2, 0, 1);
		}
	}

	public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		if (image.overrideSprite == null)
		{
			return true;
		}
		Vector2 localPoint;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(image.rectTransform, screenPoint, eventCamera, out localPoint);
		return Contains(localPoint, outterVertices, innerVertices);
	}

	private bool Contains(Vector2 p, List<Vector3> outterVertices, List<Vector3> innerVertices)
	{
		int crossNumber = 0;
		RayCrossing(p, innerVertices, ref crossNumber);
		RayCrossing(p, outterVertices, ref crossNumber);
		return (crossNumber & 1) == 1;
	}

	private void RayCrossing(Vector2 p, List<Vector3> vertices, ref int crossNumber)
	{
		int i = 0;
		int count = vertices.Count;
		for (; i < count; i++)
		{
			Vector3 v1 = vertices[i];
			Vector3 v2 = vertices[(i + 1) % count];
			if (((v1.y <= p.y && v2.y > p.y) || (v1.y > p.y && v2.y <= p.y)) && p.x < v1.x + (p.y - v1.y) / (v2.y - v1.y) * (v2.x - v1.x))
			{
				crossNumber++;
			}
		}
	}
}

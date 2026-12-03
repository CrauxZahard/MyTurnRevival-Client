// Ported from the 2.1 arm64 build (MeshRawImage). All methods ported, incl. the ctor field initializers and the
// compiler-generated lambdas (<ModifyMesh>b__10_0 and <>c.<ModifyMesh>b__10_1): replaces the RawImage's quad with the
// MeshMask polygon (optionally clipped to this rect and re-triangulated), uv mapped through the raw image's uvRect.
// Unity 6: UIVertex.uv0 is a Vector4 (2018: Vector2); the Vector2 uv converts implicitly (z = w = 0) as before.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class MeshRawImage : BaseMeshEffect
{
	public MeshMask mask;

	public bool isRebuildMeshMask;

	private List<UIVertex> _uiVertices = new List<UIVertex>();

	private Vector3 lastPos = Vector3.zero;

	private Quaternion lastRot = Quaternion.identity;

	private Vector3 lastScale = Vector3.one;

	private RawImage _image;

	public RawImage image
	{
		get
		{
			if (_image == null)
			{
				_image = GetComponent<RawImage>();
			}
			return _image;
		}
	}

	private void Update()
	{
		if (transform.localPosition != lastPos || transform.localRotation != lastRot || transform.localScale != lastScale)
		{
			graphic.SetVerticesDirty();
			lastPos = transform.localPosition;
			lastRot = transform.localRotation;
			lastScale = transform.localScale;
		}
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		UIVertex vertex = default(UIVertex);
		List<Vector2> interPoly = null;
		if (!enabled)
		{
			return;
		}
		vh.Clear();
		_uiVertices.Clear();
		if (!mask)
		{
			return;
		}
		List<Vector2> vertices = mask.vertices.Select((Vector2 v) => transform.InverseTransformPoint(mask.transform.TransformPoint(v))).Select((Vector3 v) => new Vector2(v.x, v.y)).ToList();
		List<int> triangles = mask.triangles;
		if (isRebuildMeshMask)
		{
			List<Vector2> rectPoly = new List<Vector2>();
			Rect rect = transform.GetComponent<RectTransform>().rect;
			rectPoly.Add(new Vector2(rect.x, rect.y));
			rectPoly.Add(new Vector2(rect.x, rect.yMax));
			rectPoly.Add(new Vector2(rect.xMax, rect.yMax));
			rectPoly.Add(new Vector2(rect.xMax, rect.y));
			if (ImageUtil.PolygonClip(vertices, rectPoly, out interPoly))
			{
				if (interPoly[0] == interPoly[interPoly.Count - 1])
				{
					interPoly.RemoveAt(interPoly.Count - 1);
				}
				vertices = interPoly;
				triangles = new Triangulator(interPoly.ToArray()).Triangulate().ToList();
			}
		}
		if (triangles == null || vertices == null)
		{
			return;
		}
		float width = image.rectTransform.rect.width;
		float height = image.rectTransform.rect.height;
		Vector4 uv;
		if (image.texture != null)
		{
			// PORT?: the original really builds (uvRect.y, uvRect.x, uvRect.yMax, uvRect.xMax) — x/y swapped; harmless for
			// the usual square uvRect (0,0,1,1). Kept as in the arm64.
			uv = new Vector4(_image.uvRect.y, _image.uvRect.x, _image.uvRect.yMax, _image.uvRect.xMax);
		}
		else
		{
			uv = Vector4.zero;
		}
		Vector2 pivot = image.rectTransform.pivot;
		float pivotY = image.rectTransform.pivot.y;
		float uvWidth = uv.z - uv.x;
		float uvHeight = uv.w - uv.y;
		float scaleX = uvWidth / width;
		float scaleY = uvHeight / height;
		float centerX = uv.x + uvWidth * pivot.x;
		float centerY = uv.y + uvHeight * pivotY;
		for (int i = 0; i < vertices.Count; i++)
		{
			vertex = default(UIVertex);
			Color32 color = image.color;
			Vector3 position = vertices[i];
			vertex.position = position;
			vertex.color = color;
			vertex.uv0 = new Vector2(centerX + scaleX * position.x, centerY + scaleY * position.y);
			_uiVertices.Add(vertex);
		}
		vh.AddUIVertexStream(_uiVertices, triangles);
	}
}

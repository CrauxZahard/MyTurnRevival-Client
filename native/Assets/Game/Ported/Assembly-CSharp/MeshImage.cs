// Ported from the 2.1 arm64 build (MeshImage). All methods ported, incl. ctor initializers, the lambdas
// <ModifyMesh>b__10_0 / <>c.<ModifyMesh>b__10_1 and the attributes the stub dropped ([AddComponentMenu],
// [RequireComponent(Image)], [Tooltip] on isRebuildMeshMask; texts read from the .so).
// Unity 6: UIVertex.uv0 is a Vector4 (2018: Vector2); the Vector2 uv converts implicitly (z = w = 0) as before.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

[AddComponentMenu("UI/Custom/Mesh Image")]
[RequireComponent(typeof(Image))]
public class MeshImage : BaseMeshEffect
{
	public MeshMask mask;

	[Tooltip("每次ModifyMesh时让Mask与Image做差集重建网格，Mask会退化成凸边形，解决SpriteWrap问题(不建议勾选)")]
	public bool isRebuildMeshMask;

	private List<UIVertex> _uiVertices = new List<UIVertex>();

	private Vector3 lastPos = Vector3.zero;

	private Quaternion lastRot = Quaternion.identity;

	private Vector3 lastScale = Vector3.one;

	private Image _image;

	public Image image
	{
		get
		{
			if (_image == null)
			{
				_image = GetComponent<Image>();
			}
			return _image;
		}
	}

	private void Update()
	{
		if (base.transform.localPosition != lastPos || base.transform.localRotation != lastRot || base.transform.localScale != lastScale)
		{
			base.graphic.SetVerticesDirty();
			lastPos = base.transform.localPosition;
			lastRot = base.transform.localRotation;
			lastScale = base.transform.localScale;
		}
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		if (!base.enabled)
		{
			return;
		}
		vh.Clear();
		_uiVertices.Clear();
		if (!mask)
		{
			return;
		}
		List<Vector2> vertices = mask.vertices.Select((Vector2 x) => transform.InverseTransformPoint(mask.transform.TransformPoint(x))).Select((Vector3 x) => new Vector2(x.x, x.y)).ToList();
		List<int> triangles = mask.triangles;
		if (isRebuildMeshMask)
		{
			List<Vector2> rectPoly = new List<Vector2>();
			Rect rect = base.transform.GetComponent<RectTransform>().rect;
			rectPoly.Add(new Vector2(rect.xMin, rect.yMin));
			rectPoly.Add(new Vector2(rect.xMin, rect.yMax));
			rectPoly.Add(new Vector2(rect.xMax, rect.yMax));
			rectPoly.Add(new Vector2(rect.xMax, rect.yMin));
			List<Vector2> interPoly = null;
			if (ImageUtil.PolygonClip(vertices, rectPoly, out interPoly))
			{
				vertices = interPoly;
				if (vertices[0] == vertices[vertices.Count - 1])
				{
					vertices.RemoveAt(vertices.Count - 1);
				}
				triangles = new Triangulator(vertices.ToArray()).Triangulate().ToList();
			}
		}
		if (triangles == null || vertices == null)
		{
			return;
		}
		float width = image.rectTransform.rect.width;
		float height = image.rectTransform.rect.height;
		Vector4 outerUV = (image.overrideSprite != null) ? DataUtility.GetInnerUV(image.overrideSprite) : Vector4.zero;
		float pivotX = image.rectTransform.pivot.x;
		float pivotY = image.rectTransform.pivot.y;
		float uvWidth = outerUV.z - outerUV.x;
		float uvHeight = outerUV.w - outerUV.y;
		float scaleX = uvWidth / width;
		float scaleY = uvHeight / height;
		float offsetX = outerUV.x + uvWidth * pivotX;
		float offsetY = outerUV.y + uvHeight * pivotY;
		for (int i = 0; i < vertices.Count; i++)
		{
			UIVertex vertex = default(UIVertex);
			vertex.color = image.color;
			vertex.position = vertices[i];
			vertex.uv0 = new Vector2(offsetX + scaleX * vertex.position.x, offsetY + scaleY * vertex.position.y);
			_uiVertices.Add(vertex);
		}
		vh.AddUIVertexStream(_uiVertices, triangles);
	}
}

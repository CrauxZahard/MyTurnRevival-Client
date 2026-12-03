// Ported from the 2.1 arm64 build (MeshMask). All methods ported, incl. the attributes the stub dropped
// ([AddComponentMenu], [RequireComponent(PolygonCollider2D)], [Tooltip] on triangles/vertices, [ContextMenu] on the two
// Create* methods; texts read from the .so). CreateMeshMaskByImage / CreateMeshMaskByPolygonCollider2D are empty in the
// player build (their bodies were editor-only), so they stay empty.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("UI/Custom/Mesh Mask")]
[RequireComponent(typeof(PolygonCollider2D))]
public class MeshMask : MonoBehaviour
{
	[ReadOnly]
	[Tooltip("根据PolygonCollider2D自动算出")]
	public List<int> triangles;

	[ReadOnly]
	[Tooltip("根据PolygonCollider2D自动算出")]
	public List<Vector2> vertices;

	private Image _image;

	private PolygonCollider2D _polygon2d;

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

	public PolygonCollider2D polygon2d
	{
		get
		{
			if (_polygon2d == null)
			{
				_polygon2d = GetComponent<PolygonCollider2D>();
			}
			return _polygon2d;
		}
	}

	public void Awake()
	{
		foreach (Image child in GetComponentsInChildren<Image>().ToList())
		{
			if (child.gameObject != base.gameObject)
			{
				if (child.gameObject.GetComponent<MeshImage>() != null)
				{
					child.gameObject.GetComponent<MeshImage>().mask = this;
				}
				if (child.gameObject.GetComponent<MeshRawImage>() != null)
				{
					child.gameObject.GetComponent<MeshRawImage>().mask = this;
				}
				if (child.gameObject.GetComponent<MeshButton>() != null)
				{
					child.gameObject.GetComponent<MeshButton>().mask = this;
				}
			}
		}
	}

	[ContextMenu("根据Image组件生成Mask")]
	private void CreateMeshMaskByImage()
	{
	}

	[ContextMenu("根据Collider组件生成Mask")]
	private void CreateMeshMaskByPolygonCollider2D()
	{
	}
}

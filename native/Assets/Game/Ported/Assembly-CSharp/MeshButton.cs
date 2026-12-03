// Ported from the 2.1 arm64 build (MeshButton). All methods ported, incl. the compiler-generated lambda: a raycast filter
// that only accepts points inside the MeshMask polygon (mask vertices moved into this transform's space).
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MeshButton : UIBehaviour, ICanvasRaycastFilter
{
	public MeshMask mask;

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

	public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		Vector2 localPoint = default(Vector2);
		if (image.overrideSprite == null || mask == null || mask.vertices == null)
		{
			return true;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(image.rectTransform, screenPoint, eventCamera, out localPoint);
		return ImageUtil.Contains(localPoint, mask.vertices.Select((Vector2 v) => (Vector2)transform.InverseTransformPoint(mask.transform.TransformPoint(v))).ToList());
	}
}

// Ported from the 2.1 arm64 build (Tools.Common.ColorAnimation). All methods ported (incl. ctor field initializers).
using UnityEngine;
using UnityEngine.UI;

namespace Tools.Common
{
	public class ColorAnimation : CurveAdapt
	{
		public enum Type
		{
			ColorOnly = 0,
			ColorInImage = 1,
			ColorInRawImage = 2,
			ColorInSpriteRender = 3,
			ColorInMeshRender = 4
		}

		public Type type;

		public Color startColor = Color.white;

		public Color endColor = Color.white;

		public Color lerpColor;

		public bool IsChangeChildren = true;

		private RawImage[] rawImages;

		private Image[] images;

		private SpriteRenderer[] spriteRenderer;

		private MeshRenderer[] meshRenderer;

		private void Awake()
		{
		}

		private void Start()
		{
			UpdateActiveObjList();
		}

		public void UpdateColorToObjs()
		{
			switch (type)
			{
			case Type.ColorInImage:
				if (images != null)
				{
					for (int i = 0; i < images.Length; i++)
					{
						images[i].color = lerpColor;
					}
				}
				break;
			case Type.ColorInRawImage:
				if (rawImages != null)
				{
					for (int i = 0; i < rawImages.Length; i++)
					{
						rawImages[i].color = lerpColor;
					}
				}
				break;
			case Type.ColorInSpriteRender:
				if (spriteRenderer != null)
				{
					for (int i = 0; i < spriteRenderer.Length; i++)
					{
						spriteRenderer[i].color = lerpColor;
					}
				}
				break;
			case Type.ColorInMeshRender:
				if (meshRenderer != null)
				{
					for (int i = 0; i < meshRenderer.Length; i++)
					{
						meshRenderer[i].material.color = lerpColor;
					}
				}
				break;
			}
		}

		public void UpdateActiveObjList()
		{
			switch (type)
			{
			case Type.ColorInImage:
				UpdateImageList();
				break;
			case Type.ColorInRawImage:
				UpdateRawImageList();
				break;
			case Type.ColorInSpriteRender:
				UpdateSpriteRendererList();
				break;
			case Type.ColorInMeshRender:
				UpdateMeshRendererList();
				break;
			}
		}

		public void UpdateImageList()
		{
			if (IsChangeChildren)
			{
				images = transform.GetComponentsInChildren<Image>();
				return;
			}
			Image component = transform.GetComponent<Image>();
			if (component != null)
			{
				images = new Image[1] { component };
			}
		}

		public void UpdateRawImageList()
		{
			if (IsChangeChildren)
			{
				rawImages = transform.GetComponentsInChildren<RawImage>();
				return;
			}
			RawImage component = transform.GetComponent<RawImage>();
			if (component != null)
			{
				rawImages = new RawImage[1] { component };
			}
		}

		public void UpdateSpriteRendererList()
		{
			if (IsChangeChildren)
			{
				spriteRenderer = transform.GetComponentsInChildren<SpriteRenderer>();
				return;
			}
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				spriteRenderer = new SpriteRenderer[1] { component };
			}
		}

		public void UpdateMeshRendererList()
		{
			if (IsChangeChildren)
			{
				meshRenderer = transform.GetComponentsInChildren<MeshRenderer>();
				return;
			}
			MeshRenderer component = transform.GetComponent<MeshRenderer>();
			if (component != null)
			{
				meshRenderer = new MeshRenderer[1] { component };
			}
		}

		public override void DoUpdate(float CurValue)
		{
			lerpColor = Color.Lerp(startColor, endColor, CurValue);
			UpdateColorToObjs();
		}
	}
}

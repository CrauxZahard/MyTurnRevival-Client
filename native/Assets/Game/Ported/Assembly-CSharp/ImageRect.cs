// Ported from the 2.1 arm64 build (ImageRect). All methods ported, incl. the ctor initializer (rectData = Vector4.zero):
// gives the image its own copy of `material` and feeds it the sprite's atlas rect (normalized) as _SpriteRect.
using UnityEngine;
using UnityEngine.UI;

public class ImageRect : MonoBehaviour
{
	public Image image;

	public Material material;

	private Vector4 rectData = Vector4.zero;

	public void Awake()
	{
		if (image == null)
		{
			image = GetComponent<Image>();
		}
		if (image != null && material != null)
		{
			image.material = Object.Instantiate(material);
		}
	}

	public void Update()
	{
		if (image == null || image.sprite == null)
		{
			return;
		}
		Sprite sprite = image.sprite;
		Rect textureRect = sprite.textureRect;
		if (sprite.texture == null)
		{
			return;
		}
		rectData.x = sprite.textureRect.x / (float)sprite.texture.width;
		rectData.y = sprite.textureRect.y / (float)sprite.texture.height;
		rectData.z = sprite.textureRect.width / (float)sprite.texture.width;
		rectData.w = sprite.textureRect.height / (float)sprite.texture.height;
		image.material.SetVector("_SpriteRect", rectData);
	}
}

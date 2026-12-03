// Ported from the 2.1 arm64 build (ImageRectColor). All methods ported: writes the sprite's rect in its texture
// (normalized x, y, width, height) into the image's vertex color, for a shader to read.
using UnityEngine;
using UnityEngine.UI;

public class ImageRectColor : MonoBehaviour
{
	public Image image;

	public void Update()
	{
		if (image == null || image.sprite == null)
		{
			return;
		}
		Color color = Color.clear;
		color.r = image.sprite.rect.x / (float)image.sprite.texture.width;
		color.g = image.sprite.rect.y / (float)image.sprite.texture.height;
		color.b = image.sprite.rect.width / (float)image.sprite.texture.width;
		color.a = image.sprite.rect.height / (float)image.sprite.texture.height;
		image.color = color;
	}
}

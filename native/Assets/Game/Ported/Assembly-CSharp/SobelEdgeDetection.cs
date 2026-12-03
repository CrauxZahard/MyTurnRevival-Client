// Ported from the 2.1 arm64 build (SobelEdgeDetection). All methods ported, incl. the .cctor (Sobel kernels read from the
// metadata's static array data) and the default arguments (0.9, 0.01). Detect paints the alpha edge of a sprite red on a
// transparent ARGB32 texture.
using UnityEngine;

public class SobelEdgeDetection
{
	private float _alphaThreshold;

	private float _grayscaleThreshold;

	public static int[,] sobelRectGx = new int[3, 3]
	{
		{ -1, 0, 1 },
		{ -2, 0, 2 },
		{ -1, 0, 1 }
	};

	public static int[,] sobelRectGy = new int[3, 3]
	{
		{ -1, -2, -1 },
		{ 0, 0, 0 },
		{ 1, 2, 1 }
	};

	private Texture2D _sourceTexture;

	public Texture2D Detect(Texture2D sourceTexture, float alphaThreshold = 0.9f, float grayscaleThreshold = 0.01f)
	{
		_sourceTexture = sourceTexture;
		_alphaThreshold = alphaThreshold;
		_grayscaleThreshold = grayscaleThreshold;
		Texture2D texture = new Texture2D(sourceTexture.width, sourceTexture.height, TextureFormat.ARGB32, false);
		for (int i = 0; i < sourceTexture.width; i++)
		{
			for (int j = 0; j < sourceTexture.height; j++)
			{
				Color gx = sobelRectGx[0, 0] * GetBlackOrWhitePixel(i - 1, j - 1)
					+ sobelRectGx[0, 1] * GetBlackOrWhitePixel(i, j - 1)
					+ sobelRectGx[0, 2] * GetBlackOrWhitePixel(i + 1, j - 1)
					+ sobelRectGx[1, 0] * GetBlackOrWhitePixel(i - 1, j)
					+ sobelRectGx[1, 1] * GetBlackOrWhitePixel(i, j)
					+ sobelRectGx[1, 2] * GetBlackOrWhitePixel(i + 1, j)
					+ sobelRectGx[2, 0] * GetBlackOrWhitePixel(i - 1, j + 1)
					+ sobelRectGx[2, 1] * GetBlackOrWhitePixel(i, j + 1)
					+ sobelRectGx[2, 2] * GetBlackOrWhitePixel(i + 1, j + 1);
				Color gy = sobelRectGy[0, 0] * GetBlackOrWhitePixel(i - 1, j - 1)
					+ sobelRectGy[0, 1] * GetBlackOrWhitePixel(i, j - 1)
					+ sobelRectGy[0, 2] * GetBlackOrWhitePixel(i + 1, j - 1)
					+ sobelRectGy[1, 0] * GetBlackOrWhitePixel(i - 1, j)
					+ sobelRectGy[1, 1] * GetBlackOrWhitePixel(i, j)
					+ sobelRectGy[1, 2] * GetBlackOrWhitePixel(i + 1, j)
					+ sobelRectGy[2, 0] * GetBlackOrWhitePixel(i - 1, j + 1)
					+ sobelRectGy[2, 1] * GetBlackOrWhitePixel(i, j + 1)
					+ sobelRectGy[2, 2] * GetBlackOrWhitePixel(i + 1, j + 1);
				if (GetPixel(i, j).a < _alphaThreshold)
				{
					texture.SetPixel(i, j, Color.clear);
					continue;
				}
				texture.SetPixel(i, j, (gx.grayscale * gx.grayscale + gy.grayscale * gy.grayscale > _grayscaleThreshold) ? Color.red : Color.clear);
				if ((i == 0 || i == sourceTexture.width - 1 || j == 0 || j == sourceTexture.height - 1) && GetPixel(i, j).a >= _alphaThreshold)
				{
					texture.SetPixel(i, j, Color.red);
				}
			}
		}
		texture.Apply();
		return texture;
	}

	public Color GetBlackOrWhitePixel(int x, int y)
	{
		if (GetPixel(x, y).a < _alphaThreshold)
		{
			return Color.black;
		}
		return Color.white;
	}

	public Color GetPixel(int x, int y)
	{
		return _sourceTexture.GetPixel(x, y);
	}

	public double GetGray(Color c)
	{
		return 0.299 * (double)c.r + 0.587 * (double)c.g + 0.114 * (double)c.b;
	}
}

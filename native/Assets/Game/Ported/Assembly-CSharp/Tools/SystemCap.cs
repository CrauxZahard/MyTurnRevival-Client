// Ported from the 2.1 arm64 IL2CPP code (Tools.SystemCap). All ported.
using UnityEngine;

namespace Tools
{
	public class SystemCap
	{
		public static bool IsSupportHDR()
		{
			return SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB111110Float)
				&& SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RHalf)
				&& SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf)
				&& SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat)
				&& SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth);
		}
	}
}

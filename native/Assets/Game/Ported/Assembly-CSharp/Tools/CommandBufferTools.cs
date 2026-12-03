// Ported from the 2.1 arm64 build (Tools.CommandBufferTools). All methods ported.
using Game.Manager;
using UnityEngine;
using UnityEngine.Rendering;

namespace Tools
{
	public class CommandBufferTools
	{
		// Grabs the screen, downsamples it to half size and blurs it 2x2 times with the UI blur shader.
		public static RenderTexture ExcuteBlurEffect(int width, int height, out Material material)
		{
			Shader shader = AssetBundleManager.Instance.LoadAsset<Shader>(LoadConfigMgr.GetResourceCode("Shaders_UI_Blur_Shader"));
			material = new Material(shader);
			CommandBuffer commandBuffer = new CommandBuffer();
			commandBuffer.name = "GrabScreen";
			RenderTexture screen = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
			commandBuffer.Blit(BuiltinRenderTextureType.CurrentActive, screen);
			int halfWidth = width >> 1;
			int halfHeight = height >> 1;
			RenderTexture blur1 = RenderTexture.GetTemporary(halfWidth, halfHeight, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
			RenderTexture blur2 = RenderTexture.GetTemporary(halfWidth, halfHeight, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
			commandBuffer.Blit(screen, blur1);
			RenderTexture.ReleaseTemporary(screen);
			for (int i = 0; i < 2; i++)
			{
				commandBuffer.Blit(blur1, blur2, material);
				commandBuffer.Blit(blur2, blur1, material);
			}
			RenderTexture.ReleaseTemporary(blur2);
			Graphics.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			commandBuffer.Dispose();
			return blur1;
		}
	}
}

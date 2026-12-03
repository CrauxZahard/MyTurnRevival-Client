// Ported from the 2.1 arm64 build (Tools.RenderTextureManager). All methods ported, incl. the .cctor (empty table) and the
// ctor initializer (renderDepth = -3): one render-to-texture camera per layer, copying the first camera that renders
// CopyLayer, drawing into a screen-sized RenderTexture.
using System.Collections.Generic;
using UnityEngine;

namespace Tools
{
	public class RenderTextureManager : MonoBehaviour
	{
		private static RenderTextureManager msInstance = null;

		private static Dictionary<int, RenderToTextureInfo> msRenderToTextureTable = new Dictionary<int, RenderToTextureInfo>();

		public int renderDepth = -3;

		public static RenderTextureManager Instance
		{
			get
			{
				return msInstance;
			}
		}

		private void Awake()
		{
			if (msInstance != null)
			{
				Object.Destroy(gameObject);
				return;
			}
			msInstance = this;
			Object.DontDestroyOnLoad(gameObject);
		}

		public static RenderTextureManager Create()
		{
			if (Instance != null)
			{
				return Instance;
			}
			return new GameObject("RenderTextureManager").AddComponent<RenderTextureManager>();
		}

		public RenderToTextureInfo GetLayerRenderTextureInfo(int layer, int CopyLayer)
		{
			RenderToTextureInfo value = null;
			if (!msRenderToTextureTable.TryGetValue(layer, out value))
			{
				value = new RenderToTextureInfo();
				value.cullLayer = layer;
				msRenderToTextureTable.Add(layer, value);
			}
			if (value.camera == null)
			{
				Camera[] allCameras = Camera.allCameras;
				Camera copyCamera = null;
				for (int i = 0; i < allCameras.Length; i++)
				{
					if ((allCameras[i].cullingMask & (1 << CopyLayer)) != 0)
					{
						copyCamera = allCameras[i];
						break;
					}
				}
				value.camera = new GameObject("RenderToTextureCam").AddComponent<Camera>();
				value.camera.farClipPlane = copyCamera.farClipPlane;
				value.camera.nearClipPlane = copyCamera.nearClipPlane;
				value.camera.fieldOfView = copyCamera.fieldOfView;
				value.camera.rect = copyCamera.rect;
				value.camera.projectionMatrix = copyCamera.projectionMatrix;
				// As in the original: the mask is `layer` itself, not 1 << layer.
				value.camera.cullingMask = layer;
				value.camera.transform.position = copyCamera.transform.position;
				value.camera.transform.rotation = copyCamera.transform.rotation;
				value.camera.transform.localScale = copyCamera.transform.localScale;
				value.camera.depth = renderDepth;
				value.camera.allowHDR = copyCamera.allowHDR;
				value.camera.allowMSAA = copyCamera.allowMSAA;
				value.camera.clearFlags = CameraClearFlags.SolidColor;
				value.camera.backgroundColor = Color.clear;
			}
			if (value.texture == null)
			{
				value.texture = new RenderTexture(Screen.currentResolution.width, Screen.currentResolution.height, 24, RenderTextureFormat.ARGB32);
			}
			value.camera.targetTexture = value.texture;
			return value;
		}
	}
}

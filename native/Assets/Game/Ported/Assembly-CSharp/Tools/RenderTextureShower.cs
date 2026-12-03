// Ported from the 2.1 arm64 build (Tools.RenderTextureShower). All methods ported (OnDestroy is empty in the original):
// shows the RenderTextureManager camera of textureMask's layer in this RawImage, uvRect cropped to this rect's screen area.
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class RenderTextureShower : MonoBehaviour
	{
		public const string NameOfRenderTextureLayerOne = "UIParticleOne";

		public const string NameOfRenderTextureLayerTwo = "UIParticleTwo";

		public LayerMask textureMask;

		private RawImage rawImage;

		private RenderToTextureInfo bindInfo;

		public GameObject CreateObjectForShower(string path, Transform parentTransform)
		{
			return CreateObjectForShower(AssetBundleManager.Instance.LoadAsset<GameObject>(path), parentTransform);
		}

		public GameObject CreateObjectForShower(GameObject prefab, Transform parentTransform)
		{
			if (prefab == null)
			{
				return null;
			}
			GameObject gameObject = Object.Instantiate(prefab);
			if (parentTransform != null)
			{
				gameObject.transform.SetParent(parentTransform);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localScale = Vector3.one;
			}
			ResetGameObjectLayer(gameObject, (int)Mathf.Log(textureMask.value, 2f));
			return gameObject;
		}

		private void ResetGameObjectLayer(GameObject root, int layer)
		{
			if (root == null)
			{
				return;
			}
			if (root.GetComponent<Graphic>() == null)
			{
				root.layer = layer;
			}
			for (int i = 0; i < root.transform.childCount; i++)
			{
				ResetGameObjectLayer(root.transform.GetChild(i).gameObject, layer);
			}
		}

		private void Awake()
		{
			RenderTextureManager renderTextureManager = RenderTextureManager.Create();
			bindInfo = renderTextureManager.GetLayerRenderTextureInfo(textureMask.value, gameObject.layer);
			rawImage = GetComponent<RawImage>();
			rawImage.texture = bindInfo.texture;
		}

		private void Update()
		{
			RectTransform rectTransform = transform as RectTransform;
			if (rectTransform == null)
			{
				return;
			}
			Rect uvRect = rawImage.uvRect;
			Rect rect = rectTransform.rect;
			Vector3 min = Vector3.zero;
			Vector3 max = Vector3.zero;
			min.x = rect.x;
			min.y = rect.y;
			max.x = rect.xMax;
			max.y = rect.yMax;
			Vector3 worldMin = rectTransform.TransformPoint(min);
			Vector3 worldMax = rectTransform.TransformPoint(max);
			Vector3 screenMin = bindInfo.camera.WorldToScreenPoint(worldMin);
			Vector3 screenMax = bindInfo.camera.WorldToScreenPoint(worldMax);
			uvRect.x = screenMin.x / (float)Screen.currentResolution.width;
			uvRect.y = screenMin.y / (float)Screen.currentResolution.height;
			uvRect.width = (screenMax.x - screenMin.x) / (float)Screen.currentResolution.width;
			uvRect.height = (screenMax.y - screenMin.y) / (float)Screen.currentResolution.height;
			rawImage.uvRect = uvRect;
		}

		private void OnDestroy()
		{
		}
	}
}

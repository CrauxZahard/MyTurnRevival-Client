// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialTools). All methods ported.
using System;
using Game.Manager;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public static class UITutorialTools
	{
		public static void LoadEffect(string assetPath, Action<GameObject> onLoadFinished)
		{
			AssetBundleManager.Instance.LoadAssetAsync<GameObject>(assetPath, onLoadFinished);
		}

		public static void OnLoadFinished(GameObject prefab, RectTransform parent, Vector4 anchors, Vector2 pivot, Vector2 position)
		{
			if (prefab == null || parent == null)
			{
				return;
			}
			GameObject go = UnityEngine.Object.Instantiate(prefab);
			UITools.AddChildToParent(parent, go.transform);
			RectTransform rectTransform = go.GetComponent<RectTransform>();
			if (rectTransform != null)
			{
				rectTransform.anchorMin = new Vector2(anchors.x, anchors.y);
				rectTransform.anchorMax = new Vector2(anchors.z, anchors.w);
				rectTransform.pivot = pivot;
				rectTransform.anchoredPosition = position;
			}
		}

		public static GameObject OnLoadFinished(GameObject prefab, Transform parent, bool asFirstSibling)
		{
			if (prefab == null || parent == null)
			{
				return null;
			}
			GameObject go = UnityEngine.Object.Instantiate(prefab);
			if (go != null)
			{
				UITools.AddChildToParent(parent, go.transform);
				if (asFirstSibling)
				{
					go.transform.SetAsFirstSibling();
				}
			}
			return go;
		}
	}
}

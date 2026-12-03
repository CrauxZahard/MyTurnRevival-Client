// Ported from the 2.1 arm64 build (Game.UI.UIMgr.SceneExtendLoader). All methods ported.
// The two warnings are LogWarningFormat("{0} ...") with no arguments, as in the original (the format then throws a
// FormatException inside Unity's logger, exactly like the original build would).
using System.Collections.Generic;
using Game.Manager;
using UnityEngine;

namespace Game.UI.UIMgr
{
	public class SceneExtendLoader
	{
		public List<string> DynamicBundlePath;

		public string LoaderUIPrefabPath;

		public void Init(List<string> dynamicBundlePath, string loaderUIPrefabPath = null)
		{
			DynamicBundlePath = dynamicBundlePath;
			LoaderUIPrefabPath = loaderUIPrefabPath;
		}

		public BaseLoadingUI InitLoadingUI()
		{
			if (string.IsNullOrEmpty(LoaderUIPrefabPath))
			{
				return null;
			}
			GameObject prefab = AssetBundleManager.Instance.LoadAsset<GameObject>(LoaderUIPrefabPath);
			if (prefab == null)
			{
				Debug.LogWarningFormat("{0} loading failed, the file is not exist!");
				return null;
			}
			GameObject go = Object.Instantiate(prefab);
			BaseLoadingUI loadingUI = go.GetComponent<BaseLoadingUI>();
			if (loadingUI == null)
			{
				Debug.LogWarningFormat("{0} loading failed, it is not BaseLoadingUI obj!");
				Object.Destroy(go);
				return null;
			}
			return loadingUI;
		}
	}
}

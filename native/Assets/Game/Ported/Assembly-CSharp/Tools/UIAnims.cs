// Ported from the 2.1 arm64 build (Tools.UIAnims). All methods ported.
// Note: as in the original, the scale parameter of CardDispearEffect is unused and mCardDispearGoList is never filled.
using System.Collections.Generic;
using Game.Manager;
using UnityEngine;

namespace Tools
{
	public class UIAnims : MonoBehaviour
	{
		private static UIAnims instance;

		private GameObject cardDispearGo;

		private List<GameObject> mCardDispearGoList;

		public static UIAnims Instance
		{
			get
			{
				if (instance == null)
				{
					instance = Object.FindObjectOfType<UIAnims>();
					if (instance == null)
					{
						Create();
					}
				}
				return instance;
			}
		}

		public static UIAnims Create()
		{
			GameObject gameObject = new GameObject("UIAnims");
			Object.DontDestroyOnLoad(gameObject);
			instance = gameObject.AddComponent<UIAnims>();
			return instance;
		}

		private void Awake()
		{
			if (Instance != this)
			{
				Object.Destroy(base.gameObject);
				return;
			}
			mCardDispearGoList = new List<GameObject>();
		}

		public void CardDispearEffect(string prefabPath, Transform parent, RectTransform selectTarget, float scale = 1f)
		{
			CardDispearEffect(prefabPath, parent, selectTarget, Vector3.zero, Vector3.zero, scale);
		}

		public void Clear()
		{
			mCardDispearGoList.Clear();
		}

		public void CardDispearEffect(string prefabPath, Transform parent, RectTransform selectTarget, Vector3 offset, Vector3 rotationOffset, float scale = 1f)
		{
			if (selectTarget == null || string.IsNullOrEmpty(prefabPath))
			{
				return;
			}
			RecycleAsset recycleAsset = AssetBundleManager.Instance.LoadPrefab<RecycleAsset>(prefabPath, false);
			if (recycleAsset == null)
			{
				return;
			}
			cardDispearGo = recycleAsset.gameObject;
			cardDispearGo.transform.SetParent(parent, false);
			cardDispearGo.transform.localPosition = selectTarget.localPosition + offset;
			cardDispearGo.transform.localScale = selectTarget.localScale;
			cardDispearGo.transform.localEulerAngles = selectTarget.localEulerAngles + rotationOffset;
		}
	}
}

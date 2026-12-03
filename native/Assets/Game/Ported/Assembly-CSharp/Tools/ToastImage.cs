// Ported from the 2.1 arm64 build (Tools.ToastImage). All methods ported.
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class ToastImage : Toast
	{
		public Image image;

		public void Init(string path)
		{
			if (image == null)
			{
				Debug.LogWarningFormat("ToastImage's image component is null!");
				return;
			}
			image.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(path);
			image.SetNativeSize();
		}
	}
}

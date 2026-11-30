// Ported from the 2.1 arm64 build (Game.UI.Logic.UIActivityDrawItem). All methods ported.
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIActivityDrawItem : MonoBehaviour
	{
		public Image ImgBg;

		private int _index;

		private string _orderIconPath;

		public void OnInitUI(string iconPath, int index)
		{
			if (!string.Equals(_orderIconPath, iconPath))
			{
				LoadSprite(ImgBg, iconPath);
				_orderIconPath = iconPath;
			}
			_index = index;
		}

		private void LoadSprite(Image imgIcon, string path)
		{
			if (imgIcon != null)
			{
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(path);
				imgIcon.sprite = sprite;
				imgIcon.SetNativeSize();
			}
		}

		public void OnDrawItemClicked()
		{
			Singleton<ActiveTaskController>.Ref().ShowActiveLayer(_index);
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIActiveTaskTabEntry). All methods ported, field initializers from .ctor.
using Game.Manager;
using Game.Manager.RedMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIActiveTaskTabEntry : UITabEntry
	{
		public Image Icon;

		public Image HighlightIcon;

		public Image LineIcon;

		public Text Title;

		public Color TitleNormlColor = Color.white;

		public Color TitleHighlightColor = Color.yellow;

		public RectTransform RedPointTran;

		public override void SwapIn()
		{
			Title.color = TitleHighlightColor;
			if (Icon != null)
			{
				Icon.enabled = false;
			}
			if (HighlightIcon != null)
			{
				HighlightIcon.enabled = true;
			}
		}

		public override void SwapOut()
		{
			Title.color = TitleNormlColor;
			if (Icon != null)
			{
				Icon.enabled = true;
			}
			if (HighlightIcon != null)
			{
				HighlightIcon.enabled = false;
			}
		}

		public void InitUI(string tabName, int index, string iconName)
		{
			Title.text = tabName;
			TabIndex = index;
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(iconName));
			if (sprite != null)
			{
				LineIcon.sprite = sprite;
				LineIcon.SetNativeSize();
			}
		}

		// isNew is unused in the original (it only leaves a dead compare of num).
		public void RefreshRedPoint(int num, bool isNew = false)
		{
			Singleton<RedPointController>.Ref().CreateRedPoint(RedPointTran, RedPointType.Img, num, null);
		}
	}
}

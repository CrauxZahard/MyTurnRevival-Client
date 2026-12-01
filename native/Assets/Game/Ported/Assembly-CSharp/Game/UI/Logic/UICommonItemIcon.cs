// Ported from the 2.1 arm64 build (Game.UI.Logic.UICommonItemIcon). All methods ported.
using Game.Config;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICommonItemIcon : UICommonItemIconBase
	{
		public Image ImageFrameBg;

		public Image ImageIcon;

		public RectTransform ImageIconRectTransform;

		public Text textItemName;

		public Text textItemNum;

		private bool _isShowTips = true;

		private Cfg_Item_JsonData _itemCfg;

		public override void Init(int itemId, int num)
		{
			ItemId = itemId;
			_itemCfg = Cfg_Item_JsonReader.GetConfig(itemId);
			if (_itemCfg == null)
			{
				Debug.LogWarningFormat("UICommonItemIcon.Init Failed! {0} is not exist in item table.", itemId);
				return;
			}
			if (ImageIcon != null)
			{
				ImageIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_itemCfg.icon);
			}
			if (textItemName != null)
			{
				textItemName.text = _itemCfg.itemName;
			}
			if (textItemNum != null)
			{
				textItemNum.gameObject.SetActive(num > 1);
				textItemNum.text = num.ToString();
			}
		}

		public void HideFrameBg()
		{
			ImageFrameBg.color = Color.clear;
		}

		public override void SetGray(bool isGray)
		{
			if (isGray)
			{
				ImageFrameBg.color = Constant.GrayImageColor;
				ImageIcon.color = Constant.GrayImageColor;
			}
			else
			{
				ImageFrameBg.color = Constant.DefaultImageColor;
				ImageIcon.color = Constant.DefaultImageColor;
			}
		}

		public override void OnReset()
		{
			SetGray(false);
			if (ImageFrameBg != null)
			{
				ImageFrameBg.raycastTarget = true;
			}
		}

		public void SetShowTips(bool show)
		{
			_isShowTips = show;
		}

		public void RemoveClick()
		{
			if (ImageFrameBg != null)
			{
				ImageFrameBg.raycastTarget = false;
			}
		}

		public override void OnClick()
		{
			if (_isShowTips && _itemCfg != null)
			{
				UITools.ShowItemTips(_itemCfg.itemName, _itemCfg.itemDesc, 1);
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			}
		}
	}
}

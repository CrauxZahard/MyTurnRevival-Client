// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMailAttachment). All methods ported.
using Game.Config;
using Game.Model;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIMailAttachment : MonoBehaviour
	{
		[HideInInspector]
		public bool receiveAwardState;

		private UICommonItemIconBase _commonItemIcon;

		private MailModel.Attachment _attachment;

		public MailModel.Attachment attachment
		{
			get
			{
				return _attachment;
			}
			set
			{
				_attachment = value;
				Reset();
				InitUI();
			}
		}

		private void OnDestroy()
		{
			if (_commonItemIcon != null)
			{
				_commonItemIcon.DoRecycle();
				_commonItemIcon = null;
			}
		}

		private void InitUI()
		{
			if (_attachment == null)
			{
				return;
			}
			if (_commonItemIcon == null)
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_attachment.itemID);
				if (config != null)
				{
					if (config.GetItemType() == ItemType.TalentStone)
					{
						_commonItemIcon = UxShareManager.CreateShareUI<UICommonTalentItemIcon>("UICommonTalentStoneIconItem");
					}
					else
					{
						_commonItemIcon = UxShareManager.CreateShareUI<UICommonItemIcon>("ItemIcon");
					}
				}
				// with no config the original goes on with _commonItemIcon == null (and throws on it)
				RectTransform rectTransform = _commonItemIcon.GetComponent<RectTransform>();
				rectTransform.anchorMin = Vector3.one * 0.5f;
				rectTransform.anchorMax = Vector3.one * 0.5f;
				rectTransform.anchoredPosition = Vector2.zero;
				UITools.AddChildToParent(base.transform, rectTransform);
			}
			_commonItemIcon.Init(_attachment.itemID, _attachment.itemNum);
			_commonItemIcon.SetGray(receiveAwardState);
		}

		private void Reset()
		{
			if (_commonItemIcon != null && _attachment != null && _commonItemIcon.ItemId != _attachment.itemID)
			{
				_commonItemIcon.DoRecycle();
				_commonItemIcon = null;
			}
		}
	}
}

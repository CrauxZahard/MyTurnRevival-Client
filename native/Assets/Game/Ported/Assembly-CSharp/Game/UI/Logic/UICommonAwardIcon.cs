// Ported from the 2.1 arm64 build (Game.UI.Logic.UICommonAwardIcon). All methods ported.
using System;
using Game.Config;
using Game.Model;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UICommonAwardIcon : MonoBehaviour
	{
		private static UICommonItemIconBase _commonItemIcon;

		private Item _item;

		public Item Item
		{
			get
			{
				return _item;
			}
			set
			{
				_item = value;
				Reset();
				InitUI();
			}
		}

		public static void Create(Item item, Transform parent, float scaleFactor = 1f)
		{
			CreateCommonItemIcon(item, parent, scaleFactor);
		}

		public static void Dispose(Transform parent)
		{
			if (parent != null)
			{
				UICommonItemIconBase[] icons = parent.GetComponentsInChildren<UICommonItemIconBase>();
				if (icons != null)
				{
					Array.ForEach(icons, delegate(UICommonItemIconBase icon)
					{
						icon.DoRecycle();
					});
				}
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
			if (_item == null)
			{
				return;
			}
			if (_commonItemIcon == null)
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_item.ItemId);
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
				RectTransform rect = _commonItemIcon.GetComponent<RectTransform>();
				rect.anchorMin = Vector3.one * 0.5f;
				rect.anchorMax = Vector3.one * 0.5f;
				rect.anchoredPosition = Vector2.zero;
				UITools.AddChildToParent(transform, rect);
			}
			_commonItemIcon.Init(_item.ItemId, _item.ItemNum);
		}

		private void Reset()
		{
			if (_commonItemIcon != null && _item != null && _commonItemIcon.ItemId != _item.ItemId)
			{
				_commonItemIcon.DoRecycle();
				_commonItemIcon = null;
			}
		}

		private static void CreateCommonItemIcon(Item item, Transform parent, float scaleFactor = 1f)
		{
			if (item == null)
			{
				return;
			}
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(item.ItemId);
			if (config == null)
			{
				return;
			}
			UICommonItemIconBase icon = (config.GetItemType() != ItemType.TalentStone) ? ((UICommonItemIconBase)UxShareManager.CreateShareUI<UICommonItemIcon>("ItemIcon")) : ((UICommonItemIconBase)UxShareManager.CreateShareUI<UICommonTalentItemIcon>("UICommonTalentStoneIconItem"));
			RectTransform rect = icon.GetComponent<RectTransform>();
			rect.anchorMin = Vector3.one * 0.5f;
			rect.anchorMax = Vector3.one * 0.5f;
			rect.anchoredPosition = Vector2.zero;
			UITools.AddChildToParent(parent, rect);
			rect.localScale = scaleFactor * Vector3.one;
			icon.Init(item.ItemId, item.ItemNum);
		}
	}
}

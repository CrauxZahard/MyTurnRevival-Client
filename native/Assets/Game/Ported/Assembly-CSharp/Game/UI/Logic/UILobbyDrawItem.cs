// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyDrawItem). All methods ported.
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyDrawItem : MonoBehaviour
	{
		public const string InvalidEvent = "UILobbyDrawItem.InvalidEvent";

		public Image Image;

		public Image TitleIcon;

		public Image FeaturedIcon;

		public Vector2 FeaturedHeroPos = Vector2.zero;

		public Vector2 FeaturedEquipPos = Vector2.zero;

		public Image ThemeIcon;

		public Image TipsIcon;

		public RectTransform ItemListTrans;

		private ShopModel.DrawItem _drawItem;

		public ShopModel.DrawItem Item
		{
			get
			{
				return _drawItem;
			}
			set
			{
				_drawItem = value;
				Reset();
				Init();
			}
		}

		private void OnDestroy()
		{
			if (ItemListTrans != null)
			{
				UIDrawUpItem[] items = ItemListTrans.GetComponentsInChildren<UIDrawUpItem>();
				if (items != null)
				{
					Array.ForEach(items, (UIDrawUpItem item) =>
					{
						item.DoRecycle();
					});
				}
			}
		}

		private void Init()
		{
			if (_drawItem == null)
			{
				return;
			}
			if (Image != null)
			{
				Image.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_drawItem.ImagePath);
			}
			if (!string.IsNullOrEmpty(_drawItem.TitleImagePath))
			{
				TitleIcon.gameObject.SetActive(true);
				TitleIcon.sprite = UITools.LoadObject<Sprite>(_drawItem.TitleImagePath);
				TitleIcon.SetNativeSize();
			}
			if (!string.IsNullOrEmpty(_drawItem.FeaturedImagePath))
			{
				FeaturedIcon.gameObject.SetActive(true);
				FeaturedIcon.sprite = UITools.LoadObject<Sprite>(_drawItem.FeaturedImagePath);
				FeaturedIcon.SetNativeSize();
				FeaturedIcon.rectTransform.anchoredPosition = (_drawItem.CardPoolType == 4) ? FeaturedHeroPos : FeaturedEquipPos;
			}
			if (!string.IsNullOrEmpty(_drawItem.TipsImagePath))
			{
				TipsIcon.gameObject.SetActive(true);
				TipsIcon.sprite = UITools.LoadObject<Sprite>(_drawItem.TipsImagePath);
				TipsIcon.SetNativeSize();
			}
			if (_drawItem.UpItems != null)
			{
				_drawItem.UpItems.ForEach((ShopModel.DrawUpItem upItem) =>
				{
					UIDrawUpItem uIDrawUpItem = UxShareManager.CreateShareUI<UIDrawUpItem>("UIDrawCardUpItem", ItemListTrans);
					if (uIDrawUpItem != null)
					{
						uIDrawUpItem.Init(upItem.ID, upItem.IconPath, upItem.TypeIconPath, upItem.RarityIconPath);
						uIDrawUpItem.SetClickAction(OnDrawUpItemLongClicked);
					}
				});
			}
		}

		private void Reset()
		{
			if (TitleIcon != null)
			{
				TitleIcon.gameObject.SetActive(false);
			}
			if (FeaturedIcon != null)
			{
				FeaturedIcon.gameObject.SetActive(false);
			}
			if (TipsIcon != null)
			{
				TipsIcon.gameObject.SetActive(false);
			}
			if (ItemListTrans != null)
			{
				UIDrawUpItem[] items = ItemListTrans.GetComponentsInChildren<UIDrawUpItem>();
				if (items != null)
				{
					Array.ForEach(items, (UIDrawUpItem item) =>
					{
						item.DoRecycle();
					});
				}
			}
		}

		private void OnDrawUpItemLongClicked(UIDrawUpItem drawUpItem)
		{
			if (drawUpItem == null)
			{
				return;
			}
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(drawUpItem.ID);
			Singleton<CardController>.Ref().ShowCardDetailInfoLayer(baseCard);
		}
	}
}

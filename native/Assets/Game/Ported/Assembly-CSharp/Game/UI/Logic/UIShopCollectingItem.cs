// Ported from the 2.1 arm64 build (Game.UI.Logic.UIShopCollectingItem). All methods ported; Type and _scaleParams
// initializers from the .ctor. Revival: _scaleParams has a portrait (ItemType.Avatar) entry.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIShopCollectingItem : MonoBehaviour
	{
		public Image Icon;

		public Text Name;

		public GameObject CollectingTypeObj;

		public Text TypeTxt;

		public GameObject RelatedObj;

		public Image RelatedIcon;

		public GameObject TipsObj;

		public Text Tips;

		public Image ConsumeIcon;

		public Text Price;

		public ShopModel.ShopType Type = ShopModel.ShopType.Collection;

		public Action<int> CurrencyNotEnoughEvent;

		public Action<int> OnBuyConfirmedEvent;

		private Dictionary<ItemType, float> _scaleParams = new Dictionary<ItemType, float>
		{
			{
				ItemType.CardBack,
				0.5f
			},
			{
				ItemType.Monument,
				1f
			},
			{
				ItemType.FlashCard,
				1f
			},
			{
				ItemType.Coin,
				1f
			},
			{
				ItemType.Skin,
				0.92f
			},
			{
				ItemType.AvatarFrame,
				0.5f
			},
			{
				// REVIVAL: portraits (the original shop never sold them; without an entry a Mini portrait in the random cosmetic
				// slot got scale 0 and showed only the sunburst), at the monument's scale
				ItemType.Avatar,
				1f
			},
			{
				// REVIVAL: battle maps (their square icon)
				ItemType.Map,
				1f
			},
			{
				ItemType.BlindBox,
				1f
			},
			{
				ItemType.ItemPack,
				1f
			}
		};

		private ShopModel.CollectingItem _item;

		public ShopModel.CollectingItem Item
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

		public bool IsNew
		{
			get
			{
				return Singleton<RedPointModel>.Ref().GetRedPosDataTypeFromID((Type == ShopModel.ShopType.Collection) ? 1 : 13, _item.Id) != -1;
			}
		}

		public bool IsUnActive
		{
			get
			{
				if (_item != null && _item.ConsumeId == 120607)
				{
					return Singleton<ItemModel>.Ref().GetItem(120607) == null;
				}
				return false;
			}
		}

		private void Reset()
		{
			Name.text = string.Empty;
			CollectingTypeObj.SetActive(false);
			TypeTxt.text = string.Empty;
			Price.text = string.Empty;
		}

		private void InitUI()
		{
			float value = 0f;
			if (_item == null)
			{
				return;
			}
			Icon.sprite = UITools.LoadObject<Sprite>(_item.IconPath);
			Icon.SetNativeSize();
			_scaleParams.TryGetValue(_item.ItemType, out value);
			Icon.transform.localScale = Vector3.one * value;
			Name.text = _item.Name;
			SetType(_item.ItemType);
			RelatedObj.SetActive(_item.ItemType == ItemType.FlashCard);
			bool showTips;
			if (_item.ItemType == ItemType.Skin)
			{
				Cfg_HeroSkin_JsonData config = Cfg_HeroSkin_JsonReader.GetConfig(_item.Param);
				int heroId = (config != null) ? config.heroId : 0;
				showTips = Singleton<CardModel>.Ref().Get(heroId) == null;
			}
			else
			{
				showTips = false;
			}
			TipsObj.SetActive(showTips);
			if (!string.IsNullOrEmpty(_item.ExtensionField))
			{
				if (_item.ItemType == ItemType.FlashCard)
				{
					RelatedIcon.sprite = UITools.LoadObject<Sprite>(_item.ExtensionField);
				}
				else if (_item.ItemType == ItemType.Skin)
				{
					Tips.text = LanguageMgr.LanguageUI(_item.ExtensionField);
				}
			}
			ConsumeIcon.sprite = UITools.LoadObject<Sprite>(_item.ConsumeIconPath);
			Price.text = _item.Price.ToString();
		}

		private void SetType(ItemType itemType)
		{
			CollectingTypeObj.SetActive(itemType != ItemType.BlindBox && itemType != ItemType.Coin);
			TypeTxt.text = GetSubTitle(itemType);
		}

		private string GetSubTitle(ItemType itemType)
		{
			string text = string.Empty;
			switch (itemType)
			{
			case ItemType.Skin:
				if (_item != null)
				{
					text = _item.SubTitle;
				}
				return string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_16"), string.IsNullOrEmpty(text) ? string.Empty : text);
			case ItemType.CardBack:
				return LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_18");
			case ItemType.Map: // REVIVAL
				return LanguageMgr.LanguageUI("UI_Common_Award_Map");
			case ItemType.Monument:
				return LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_19");
			case ItemType.FlashCard:
				if (_item != null)
				{
					text = _item.SubTitle;
				}
				return string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_15"), string.IsNullOrEmpty(text) ? string.Empty : text);
			case ItemType.AvatarFrame:
				return LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_17");
			default:
				return text;
			}
		}

		private void OnBuy(int id, int consumeId, int price)
		{
			if (Singleton<ItemModel>.Ref().IsEnough(consumeId, price))
			{
				if (OnBuyConfirmedEvent != null)
				{
					OnBuyConfirmedEvent(id);
				}
			}
			else if (consumeId == 120600 || consumeId == 120601)
			{
				if (CurrencyNotEnoughEvent != null)
				{
					CurrencyNotEnoughEvent(consumeId);
				}
			}
			else
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(consumeId);
				ToastManage.MakeUIText(string.Format(LanguageMgr.LanguageUI("common_item_not_enough"), (config != null) ? config.itemName : string.Empty));
			}
		}

		public void OnBuyClicked()
		{
			if (_item == null || _item.Sellout)
			{
				return;
			}
			string description;
			if (_item.ItemType == ItemType.Skin)
			{
				Cfg_HeroSkin_JsonData config = Cfg_HeroSkin_JsonReader.GetConfig(_item.Param);
				description = (config != null) ? config.tips : null;
			}
			else
			{
				Cfg_Item_JsonData config2 = Cfg_Item_JsonReader.GetConfig(_item.ItemId);
				description = (config2 != null) ? config2.itemDesc : null;
			}
			BuyInfoModel buyInfoModel = new BuyInfoModel(_item.ItemType, _item.ItemId, _item.Param, _item.Name, GetSubTitle(_item.ItemType), description, _item.IconPath, _item.ConsumeId, _item.Price, _item.ConsumeIconPath, _item.ExtensionField);
			CollectingController.ShowBuyConfirmLayer(buyInfoModel, delegate
			{
				OnBuy(_item.Id, _item.ConsumeId, _item.Price);
				Singleton<PlayerController>.Ref().OnReq1618(208, null);
			});
		}
	}
}

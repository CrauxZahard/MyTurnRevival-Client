// Ported from the 2.1 arm64 build (Game.UI.Logic.UIShopCardItem incl. <>c, <>c__DisplayClass40_0). All methods ported;
// DisabledTextColor = Color.gray from the .ctor. Revival: none.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Google.Protobuf.Collections;
using Protocol;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIShopCardItem : MonoBehaviour
	{
		public GameObject Background;

		public Transform CardTrans;

		public Image Icon;

		public Text Name;

		public GameObject CardNumStyle;

		public Image CardNumStyleImg;

		public Text CardNum;

		public Text Num;

		public Text Price;

		public GameObject FreeObj;

		public GameObject LockedObj;

		public GameObject DisabledMask;

		public GameObject SelloutObj;

		public Material GrayMaterial;

		public Color DisabledColor;

		public Color DisabledTextColor = Color.gray;

		public GameObject NewObj;

		public GameObject DiscountObj;

		public TextMeshProUGUI TxtRealPrice;

		public Text TxtDiscount;

		public Action<int> CurrencyNotEnoughEvent;

		private CommonCardItem _commonCardItem;

		private int _discountValue;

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
				return Singleton<RedPointModel>.Ref().GetRedPosDataTypeFromID(0, _item.Id) != -1;
			}
		}

		private void Awake()
		{
			UITools.ReceiveMessage("Rsp2066", OnBattlePassStateChangedEvent);
			_discountValue = int.Parse(LoadConfigMgr.GetGlobalConfig("distillerMagicDustDiscount").value);
		}

		public void OnBuySucceeded()
		{
			_item.Sellout = true;
			if (_commonCardItem != null)
			{
				_commonCardItem.ShowProgress(false);
				_commonCardItem.HideProgressLevelUpIcon(true);
			}
			SetSellout(true);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("Rsp2066", OnBattlePassStateChangedEvent);
			DoRecycle();
		}

		private void Reset()
		{
			DoRecycle();
			Background.SetActive(false);
			Icon.gameObject.SetActive(false);
			Name.text = string.Empty;
			CardNumStyle.SetActive(false);
			CardNum.text = string.Empty;
			Num.text = string.Empty;
			Price.text = string.Empty;
			FreeObj.SetActive(false);
			LockedObj.SetActive(false);
			SetNewTag(false);
		}

		private void InitUI()
		{
			int price = 0;
			if (_item == null)
			{
				return;
			}
			ItemType itemType = _item.ItemType;
			if (itemType == ItemType.ActiveTask || itemType == ItemType.TargetedCard || itemType == ItemType.MiniDrawBox || _item.ItemId == 120637 || _item.ItemId == 120608)
			{
				SetCardName();
				Icon.sprite = UITools.LoadObject<Sprite>(_item.IconPath);
				Icon.gameObject.SetActive(true);
				Background.SetActive(true);
			}
			else
			{
				_commonCardItem = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", CardTrans);
				if (_commonCardItem != null)
				{
					_commonCardItem.Init(_item.ItemId, -1, -1, -1, -1);
					_commonCardItem.ShowProgress(false);
					_commonCardItem.SetShowAwardNum(false, 0);
					_commonCardItem.HideStar();
					_commonCardItem.HideProgressLevelUpIcon(true);
					_commonCardItem.SetTalentActive(false);
					if (_item.ItemType == ItemType.Battle)
					{
						_commonCardItem.HideRarity();
						ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(_item.ItemId);
						SetNewTag(IsNew && item == null);
					}
				}
			}
			CardNumStyle.SetActive(_item.ItemType == ItemType.Hero || _item.ItemType == ItemType.Equip);
			CardNum.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_2"), _item.ItemNum);
			Num.text = (_item.ItemNum > 1) ? _item.ItemNum.ToString() : string.Empty;
			price = GetItemPrice(_item.ItemType, _item.Price);
			Price.text = price.ToString();
			FreeObj.SetActive(_item.Price == 0);
			LockedObj.SetActive(_item.IsLocked);
			SetSellout(_item.Sellout);
		}

		private int GetItemPrice(ItemType itemType, int price)
		{
			if (itemType == ItemType.TargetedCard && !Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(Singleton<PlayerModel>.Ref().AccountInfo.subExpires / 1000))
			{
				return Mathf.CeilToInt((float)(_discountValue * price) / 100f);
			}
			return price;
		}

		private void SetDiscountStatus(bool show, int price)
		{
			TxtDiscount.text = string.Format("{0}%", 100 - _discountValue);
			TxtRealPrice.text = price.ToString();
			DiscountObj.SetActive(show);
			TxtRealPrice.gameObject.SetActive(show);
		}

		private void SetSellout(bool sellout = true)
		{
			if (_commonCardItem != null)
			{
				_commonCardItem.SetGray(sellout);
			}
			if (DisabledMask != null)
			{
				DisabledMask.SetActive(sellout);
			}
			if (SelloutObj != null && SelloutObj.activeSelf != sellout)
			{
				SelloutObj.SetActive(sellout);
			}
			if (CardNumStyleImg != null)
			{
				CardNumStyleImg.material = sellout ? GrayMaterial : null;
				CardNumStyleImg.color = sellout ? DisabledColor : Color.white;
			}
			if (CardNum != null)
			{
				CardNum.color = sellout ? DisabledTextColor : Color.white;
			}
		}

		private void SetCardName()
		{
			if (!(Name == null))
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_item.ItemId);
				if (config != null)
				{
					Name.text = config.itemName;
				}
			}
		}

		private void DoRecycle()
		{
			if (_commonCardItem != null)
			{
				_commonCardItem.DoRecycle();
				_commonCardItem = null;
			}
		}

		private void SetNewTag(bool show)
		{
			if (NewObj != null)
			{
				NewObj.SetActive(show);
			}
		}

		private void SelectTargetedCards(int shopId, int itemId, int itemNum)
		{
			RepeatedField<ItemRecord> targetedItems = Singleton<ItemModel>.Ref().GetTargetedItems(itemId, itemNum);
			if (targetedItems != null && targetedItems.Count >= 1)
			{
				AwardController.ShowSelectAwardLayer(itemId, targetedItems, null, delegate(int selectedItemId)
				{
					if (selectedItemId >= 1)
					{
						Singleton<ShopController>.Ref().OnReq1742(shopId, selectedItemId, Constant.EnumAnimType.Merge, null);
					}
				}, "", true, true);
			}
		}

		private void OnBuy()
		{
			if (_item == null)
			{
				return;
			}
			if (Singleton<ItemModel>.Ref().IsEnough(120600, _item.Price))
			{
				if (_item.ItemType == ItemType.TargetedCard)
				{
					UISelectAwardLayer.ResItemNum = _item.ItemNum;
					SelectTargetedCards(_item.Id, _item.ItemId, _item.ItemNum);
				}
				else
				{
					Singleton<ShopController>.Ref().OnReq1742(_item.Id, 0, Constant.EnumAnimType.None, null);
				}
			}
			else if (CurrencyNotEnoughEvent != null)
			{
				CurrencyNotEnoughEvent(120600);
			}
			Singleton<PlayerController>.Ref().OnReq1618(210, null);
		}

		public void OnBuyClicked()
		{
			if (_item == null || _item.Sellout)
			{
				return;
			}
			if (_item.IsLocked)
			{
				UITools.ShowConfirm(LanguageMgr.LanguageUI("system_1"), LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_24"), LanguageMgr.LanguageUI("system_11"), delegate
				{
					Singleton<ActiveTaskController>.Ref().ShowBattlePassBuyToast();
					Singleton<PlayerController>.Ref().OnReq1618(213, null);
				}, null, null, "");
			}
			else if (_item.Price >= 1)
			{
				BuyInfoModel buyInfoModel = CreateBuyInfoModel();
				if (_item.ItemType == ItemType.TargetedCard || _item.ItemType == ItemType.MiniDrawBox || _item.ItemId == 120608 || _item.ItemId == 120637)
				{
					ShopModel.DiscountItem.AwardItem item = new ShopModel.DiscountItem.AwardItem(_item.ItemType, _item.ItemId, _item.ItemNum, _item.IconPath);
					List<ShopModel.DiscountItem.AwardItem> awards = new List<ShopModel.DiscountItem.AwardItem>();
					awards.Add(item);
					ShopController.ShowMultiItemsBuyConfirmLayer(buyInfoModel, awards, OnBuy);
				}
				else
				{
					ShopController.ShowCardBuyConfirmLayer(buyInfoModel, _item.ItemNum, OnBuy);
				}
			}
			else
			{
				if (_item.ItemType == ItemType.ActiveTask)
				{
					ResourceAnimController.ResourceEvent resourceEvent = Singleton<ResourceAnimController>.Ref().CreateResourceEvent(18, base.transform.position);
					Singleton<ResourceAnimController>.Ref().AddEvent(resourceEvent, true);
				}
				OnBuy();
			}
		}

		public void OnLongClickEvent()
		{
			if (_commonCardItem != null)
			{
				Singleton<CardController>.Ref().ShowCardDetailInfoLayer(_commonCardItem.GetBaseCard());
			}
			else if (_item != null && (_item.ItemType == ItemType.TargetedCard || _item.ItemType == ItemType.MiniDrawBox))
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_item.ItemId);
				if (config != null)
				{
					UITools.ShowItemTips(config.itemName, config.itemDesc, 1);
				}
			}
		}

		private void OnBattlePassStateChangedEvent(params object[] param)
		{
			if (_item != null && _item.Locked && LockedObj != null)
			{
				LockedObj.SetActive(_item.IsLocked);
			}
		}

		private BuyInfoModel CreateBuyInfoModel()
		{
			if (_item == null)
			{
				return null;
			}
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_item.ItemId);
			string description = (config != null) ? config.itemDesc : null;
			return new BuyInfoModel(_item.ItemType, _item.ItemId, _item.Param, _item.Name, _item.SubTitle, description, _item.IconPath, _item.ConsumeId, _item.Price, _item.ConsumeIconPath, "");
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIShopExchangeItem incl. <>c__DisplayClass20_0, <>c__DisplayClass21_0).
// All methods ported. Revival: none.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIShopExchangeItem : MonoBehaviour
	{
		public Image Icon;

		public Text Name;

		public Text Num;

		public Text LeftCount;

		public Text Price;

		public GameObject CurrencyObj;

		public GameObject SelloutObj;

		public GameObject DisabledMask;

		public Action<int> CurrencyNotEnoughEvent;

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
				return Singleton<RedPointModel>.Ref().GetRedPosDataTypeFromID(12, _item.Id) != -1;
			}
		}

		public void OnBuySucceeded(int buyCount)
		{
			_item.BuyTimes = buyCount;
			SetLeftCount(_item.BuyTimes, _item.BuyTimesLimit);
			SetSellout(!_item.Available);
		}

		private void Reset()
		{
			Name.text = string.Empty;
			Num.text = string.Empty;
			LeftCount.text = string.Empty;
			Price.text = string.Empty;
		}

		private void InitUI()
		{
			if (_item == null)
			{
				return;
			}
			Name.text = _item.Name;
			Icon.sprite = UITools.LoadObject<Sprite>(_item.IconPath);
			Num.text = (_item.ItemNum > 1) ? _item.ItemNum.ToString() : string.Empty;
			SetLeftCount(_item.BuyTimes, _item.BuyTimesLimit);
			Price.text = _item.Price.ToString();
			SetSellout(!_item.Available);
		}

		private void SetLeftCount(int buyCount, int total)
		{
			if (LeftCount != null)
			{
				LeftCount.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_30"), total - buyCount);
			}
		}

		private void SetSellout(bool sellout = true)
		{
			if (DisabledMask != null)
			{
				DisabledMask.SetActive(sellout);
			}
			if (SelloutObj != null)
			{
				SelloutObj.SetActive(sellout);
			}
			if (CurrencyObj != null)
			{
				CurrencyObj.SetActive(!sellout);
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

		private void SelectOptionalCards(int shopId, int itemId)
		{
			RepeatedField<ItemRecord> targetedItems = Singleton<ItemModel>.Ref().GetTargetedItems(itemId, -1);
			if (targetedItems != null && targetedItems.Count >= 1)
			{
				AwardController.ShowSelectAwardLayer(itemId, targetedItems, null, delegate(int selectedItemId)
				{
					if (selectedItemId >= 1)
					{
						Singleton<ShopController>.Ref().OnReq1742(shopId, selectedItemId, Constant.EnumAnimType.None, null);
					}
				}, "", true, false);
			}
		}

		private void OnBuy()
		{
			if (_item == null)
			{
				return;
			}
			if (Singleton<ItemModel>.Ref().IsEnough(_item.ConsumeId, _item.Price))
			{
				if (_item.ItemType == ItemType.TargetedCard)
				{
					UISelectAwardLayer.ResItemNum = _item.ItemNum;
					SelectTargetedCards(_item.Id, _item.ItemId, _item.ItemNum);
				}
				else if (_item.ItemType == ItemType.Optional)
				{
					SelectOptionalCards(_item.Id, _item.ItemId);
				}
				else
				{
					Singleton<ShopController>.Ref().OnReq1742(_item.Id, 0, Constant.EnumAnimType.None, null);
				}
			}
			else
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_item.ConsumeId);
				ToastManage.MakeUIText(string.Format(LanguageMgr.LanguageUI("common_item_not_enough"), (config != null) ? config.itemName : string.Empty));
			}
		}

		public void OnBuyClicked()
		{
			if (_item != null && !_item.Sellout)
			{
				BuyInfoModel buyInfoModel = CreateBuyInfoModel();
				ShopModel.DiscountItem.AwardItem item = new ShopModel.DiscountItem.AwardItem(_item.ItemType, _item.ItemId, _item.ItemNum, _item.IconPath);
				List<ShopModel.DiscountItem.AwardItem> awards = new List<ShopModel.DiscountItem.AwardItem>();
				awards.Add(item);
				ShopController.ShowMultiItemsBuyConfirmLayer(buyInfoModel, awards, OnBuy);
			}
		}

		public void OnLongClickEvent()
		{
			if (_item != null)
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_item.ItemId);
				if (config != null)
				{
					UITools.ShowItemTips(config.itemName, config.itemDesc, 1);
				}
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

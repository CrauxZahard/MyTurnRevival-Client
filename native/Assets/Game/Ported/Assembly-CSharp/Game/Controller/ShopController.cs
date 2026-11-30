// Ported from the 2.1 arm64 build (Game.Controller.ShopController incl. <>c, <>c__DisplayClass39_0/42_0/47_0/47_1/49_0).
// All methods ported. Revival: none (SDK calls in OnRsp1730 kept as the original makes them unconditionally, marked // SDK).
using System;
using System.Collections.Generic;
using System.IO;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.SDK;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class ShopController
	{
		private const int PID1711 = 1711;

		private const int PID1712 = 1712;

		private const int PID1713 = 1713;

		private const int PID1714 = 1714;

		private const int PID1715 = 1715;

		private const int PID1716 = 1716;

		private const int PID1730 = 1730;

		private const int PID1740 = 1740;

		private const int PID1741 = 1741;

		private const int PID1742 = 1742;

		private const int PID1743 = 1743;

		public const string RefreshEvent = "ShopController.RefreshEvent";

		public const string UpdateShopItemEvent = "ShopController.UpdateShopItemEvent";

		public const string SellOutEvent = "ShopController.SellOutEvent";

		public const string DrawCardEvent = "ShopController.DrawCardEvent";

		public const string DrawCardAgainEvent = "ShopController.DrawCardAgainEvent";

		public const string RefreshDrawCardRecordListEvent = "ShopController.RefreshDrawCardRecordListEvent";

		public const string LoadMoreDrawCardRecordEvent = "ShopController.LoadMoreDrawCardRecordEvent";

		public const string BuyCoinsSuccessEvent = "ShopController.BuyCoinsSuccessEvent";

		public const string RechargeSuccessEvent = "ShopController.RechargeSuccessEvent";

		public const string RefreshGeneralShopEvent = "ShopController.RefreshGeneralShopEvent";

		public const string BuyCollectItemSuccessEvent = "ShopController.BuyCollectItemSuccessEvent";

		public const string CardSellOutEvent = "ShopController.CardSellOutEvent";

		public const string RedPointRefreshEvent = "ShopController.RedPointRefreshEvent";

		public const string BuyMiniDrawBoxSuccessEvent = "ShopController.BuyMiniDrawBoxSuccessEvent";

		public const string BuyTimeLimitedAppearanceSuccessEvent = "ShopController.BuyTimeLimitedAppearanceSuccessEvent";

		private PBNetMgr _pbNetMgr;

		private ShopModel _shopModel;

		public ShopController()
		{
			_pbNetMgr = Singleton<PBNetMgr>.Ref();
			_shopModel = Singleton<ShopModel>.Ref();
			_pbNetMgr.RegMessage(PID1711, OnRsp1711);
			_pbNetMgr.RegMessage(PID1712, OnRsp1712);
			_pbNetMgr.RegMessage(PID1713, OnRsp1713);
			_pbNetMgr.RegMessage(PID1714, OnRsp1714);
			_pbNetMgr.RegMessage(PID1715, OnRsp1715);
			_pbNetMgr.RegMessage(PID1716, OnRsp1716);
			_pbNetMgr.RegMessage(PID1730, OnRsp1730);
			_pbNetMgr.RegMessage(PID1740, OnRsp1740);
			_pbNetMgr.RegMessage(PID1741, OnRsp1741);
			_pbNetMgr.RegMessage(PID1742, OnRsp1742);
			_pbNetMgr.RegMessage(PID1743, OnRsp1743);
		}

		public void OnReq1711(Action<AddField> action = null)
		{
			request1711 proto = new request1711();
			_pbNetMgr.SendMessage(PID1711, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1712(int shopID, Action<AddField> action = null)
		{
			request1712 proto = new request1712();
			proto.ShopId = shopID;
			_pbNetMgr.SendMessage(PID1712, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1713(int shopID, int type, Action<AddField> action = null)
		{
			request1713 proto = new request1713();
			proto.ShopId = shopID;
			proto.Type = type;
			_pbNetMgr.SendMessage(PID1713, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1715(int shopID, Action<AddField> action = null)
		{
			request1715 proto = new request1715();
			proto.ShopId = shopID;
			_pbNetMgr.SendMessage(PID1715, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1716(int cardPoolType, int pageIndex, Action<AddField> action = null)
		{
			request1716 proto = new request1716();
			proto.CardPoolType = cardPoolType;
			proto.PageIndex = pageIndex;
			_pbNetMgr.SendMessage(PID1716, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1740(int index, Action<AddField> action = null)
		{
			request1740 proto = new request1740();
			proto.Index = index;
			_pbNetMgr.SendMessage(PID1740, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1741(Action<AddField> action = null)
		{
			request1741 proto = new request1741();
			_pbNetMgr.SendMessage(PID1741, proto, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1742(int shopId, int itemId = 0, Constant.EnumAnimType animType = Constant.EnumAnimType.None, Action<AddField> action = null)
		{
			request1742 proto = new request1742();
			proto.ShopId = shopId;
			proto.ItemId = itemId;
			proto.AnimType = (int)animType;
			_pbNetMgr.SendMessage(PID1742, proto, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1743(Action<AddField> action = null)
		{
			request1743 proto = new request1743();
			_pbNetMgr.SendMessage(PID1743, proto, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1711(AddField extMessage, Stream stream)
		{
			response1711 response = response1711.Parser.ParseFrom(stream);
			_shopModel.Init(response.Shop.DrawCards);
			UITools.DispatchMessage(RefreshEvent);
			return true;
		}

		private bool OnRsp1712(AddField extMessage, Stream stream)
		{
			UITools.HideCommonLoadingIcon();
			response1712 response = response1712.Parser.ParseFrom(stream);
			AwardController.RefreshAward(response.ShopResult.Cost);
			Action callback = delegate
			{
				_shopModel.Update(response.ShopResult.ShopData, ShopModel.Type.Discount);
				UITools.DispatchMessage(UpdateShopItemEvent, ShopModel.Type.Discount, (response.ShopResult.ShopData != null) ? response.ShopResult.ShopData.ShopId : 0);
				UITools.DispatchMessage(RedPointRefreshEvent, UILobbyMainUILayer.MainUITabType.Shop);
			};
			if (response.ShopResult.ShopData != null && response.ShopResult.ShopData.ShopId == 1)
			{
				AwardController.ShowSingleDrawCardLayer(response.ShopResult.Awards, null, true, callback);
			}
			else
			{
				Singleton<AwardController>.Ref().ShowCommonAward(response.ShopResult.Awards, true, "", true, callback);
			}
			return true;
		}

		private bool OnRsp1713(AddField extMessage, Stream stream)
		{
			ShopModel.DrawItem drawItem = null;
			_shopModel.DrawCardTimes++;
			response1713 response = response1713.Parser.ParseFrom(stream);
			AwardController.RefreshAward(response.ShopResult.Cost);
			if (_shopModel.Update(response.ShopResult.ShopData, ShopModel.Type.DrawCard, out drawItem) && (drawItem == null || drawItem.SellOut))
			{
				UITools.DispatchMessage(SellOutEvent);
			}
			UITools.DispatchMessage(DrawCardEvent, (response.ShopResult.ShopData != null) ? response.ShopResult.ShopData.ShopId : 0, response.ShopResult.Awards, response.BackAwards);
			return true;
		}

		private bool OnRsp1714(AddField extMessage, Stream stream)
		{
			UITools.HideCommonLoadingIcon();
			response1714 response = response1714.Parser.ParseFrom(stream);
			int rechargeId = response.RechargeId;
			if (rechargeId == ShopModel.RechargeID(12))
			{
				Singleton<AwardController>.Ref().ShowCommonAward(response.Awards, true, "", true, null);
			}
			else
			{
				Singleton<ShopModel>.Ref().AddRecharge(rechargeId);
				AwardController.RefreshAwardNotDispatchMessage(response.Awards);
				Singleton<ResourceAnimController>.Ref().Play(response.Awards[0], null);
			}
			UITools.DispatchMessage(RechargeSuccessEvent, ShopModel.RechargeItemID(rechargeId));
			return true;
		}

		private bool OnRsp1715(AddField extMessage, Stream stream)
		{
			response1715 response = response1715.Parser.ParseFrom(stream);
			AwardController.RefreshAward(response.ShopResult.Cost);
			Action callback = delegate
			{
				// PORT?: the original passes Type 1 (Discount) here although 1715 buys time-limited appearances.
				_shopModel.Update(response.ShopResult.ShopData, ShopModel.Type.Discount);
				UITools.DispatchMessage(BuyTimeLimitedAppearanceSuccessEvent, (response.ShopResult.ShopData != null) ? response.ShopResult.ShopData.ShopId : 0);
				UITools.DispatchMessage(RedPointRefreshEvent, UILobbyMainUILayer.MainUITabType.Shop);
			};
			Singleton<AwardController>.Ref().ShowCommonAward(response.ShopResult.Awards, true, "", true, callback);
			return true;
		}

		private bool OnRsp1716(AddField extMessage, Stream stream)
		{
			response1716 response = response1716.Parser.ParseFrom(stream);
			Singleton<DrawCardRecordModel>.Ref().Parse(response.CardPoolType, response.PageIndex, response.Count, response.DrawCardRecords);
			if (response.PageIndex != 0)
			{
				UITools.DispatchMessage(LoadMoreDrawCardRecordEvent, response.CardPoolType, response.Count);
			}
			else
			{
				UITools.DispatchMessage(RefreshDrawCardRecordListEvent, response.CardPoolType, response.Count);
			}
			return true;
		}

		private bool OnRsp1730(AddField extMessage, Stream stream)
		{
			response1730 response = response1730.Parser.ParseFrom(stream);
			AdjustSdkManager.TrackEventIncome(response.CurrencyNum, response.Currency); // SDK
			SDKManager.IsAddEventTotalPayment(response.TotalcurrencyNum - response.CurrencyNum, response.TotalcurrencyNum); // SDK
			SDKManager.GetInstance().EventPaySucc(response.CurrencyNum.ToString()); // SDK
			Singleton<AchieveTaskModel>.Ref().OnRefreshCostMoney(response.TotalcurrencyNum);
			return true;
		}

		private bool OnRsp1740(AddField extMessage, Stream stream)
		{
			response1740 response = response1740.Parser.ParseFrom(stream);
			AwardController.RefreshAward(response.Cost);
			AwardController.RefreshAwardNotDispatchMessage(response.Award);
			Singleton<ResourceAnimController>.Ref().Play(response.Award, null);
			UITools.DispatchMessage(BuyCoinsSuccessEvent);
			UITools.DispatchMessage(BuyMiniDrawBoxSuccessEvent, VoiceModel.ConditionType.Condtn_6001);
			return true;
		}

		private bool OnRsp1741(AddField extMessage, Stream stream)
		{
			response1741 data = response1741.Parser.ParseFrom(stream);
			ShopModel.GeneralShop generalShop = Singleton<ShopModel>.Ref().Parse(data);
			UITools.DispatchMessage(RefreshGeneralShopEvent, generalShop);
			UITools.DispatchMessage(RedPointRefreshEvent, UILobbyMainUILayer.MainUITabType.Shop);
			return true;
		}

		private bool OnRsp1742(AddField extMessage, Stream stream)
		{
			response1742 response = response1742.Parser.ParseFrom(stream);
			ShopModel.GeneralShop generalShop = Singleton<ShopModel>.Ref().generalShop;
			ShopModel.CollectingItem collectingItem = null;
			if (generalShop != null)
			{
				collectingItem = generalShop.FindCardItem(response.ShopId) ?? generalShop.FindExchangeItem(response.ShopId);
			}
			if (collectingItem != null && collectingItem.ItemType == ItemType.ActiveTask)
			{
				CAwardMsg award = (response.Cards != null && response.Cards.Count >= 1 && response.Cards[0] != null) ? response.Cards[0].Award : null;
				AwardController.RefreshAwardNotDispatchMessage(award);
				UITools.DispatchMessage("MainUIController.OnResetTaskProgressEvent");
				UIGeneralShopView layer = LayerManager.GetLayer<UIGeneralShopView>(LayerType.ShopLayer);
				int sortingOrder = (layer != null) ? (layer.GetUIRootCanvas().sortingOrder + 8) : 0;
				UITools.DispatchMessage("MainUIController.RefreshTaskEvent", sortingOrder);
				Singleton<ResourceAnimController>.Ref().Play(award, null);
			}
			else if (collectingItem != null && collectingItem.ItemType == ItemType.MiniDrawBox)
			{
				VoiceModel.ConditionType condition = GetDrawCardVoiceType(response.Cards);
				AwardController.ShowSingleDrawCardLayer(response.Cards, null, true, delegate
				{
					AwardController.RefreshAward(response.Cost);
					UITools.DispatchMessage(BuyMiniDrawBoxSuccessEvent, condition);
				});
			}
			else if (collectingItem != null && collectingItem.ItemType == ItemType.TargetedCard)
			{
				Singleton<AwardController>.Ref().ShowMergeAward(response.ItemId, response.Cards, true, delegate
				{
					AwardController.RefreshAward(response.Cost);
					UITools.DispatchMessage(BuyMiniDrawBoxSuccessEvent, VoiceModel.ConditionType.Condtn_6001);
				});
			}
			else
			{
				Singleton<AwardController>.Ref().ShowCommonAward(response.Cards, true, "", true, delegate
				{
					AwardController.RefreshAward(response.Cost);
					UITools.DispatchMessage(BuyMiniDrawBoxSuccessEvent, VoiceModel.ConditionType.Condtn_6001);
				});
			}
			Singleton<ShopModel>.Ref().SetSellCompleted(response.ShopId, response.BuyTimes);
			UITools.DispatchMessage(BuyCollectItemSuccessEvent, response.ShopId, response.BuyTimes);
			return true;
		}

		private VoiceModel.ConditionType GetDrawCardVoiceType(RepeatedField<AwardResult> awards)
		{
			Cfg_Item_JsonData value = null;
			AwardResult awardResult = Tools.Utility.Find(awards, (AwardResult s) => Singleton<ItemModel>.Ref().GetItem(s.Award.OriginAward.Bagitem.Itemid) == null);
			if (awardResult != null)
			{
				int itemid = awardResult.Award.OriginAward.Bagitem.Itemid;
				(Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader).DataInFile.TryGetValue(itemid, out value);
				if (value == null)
				{
					return VoiceModel.ConditionType.None;
				}
				if (value.itemType == 3)
				{
					return VoiceModel.ConditionType.Condtn_4001;
				}
				return (value.itemType == 5) ? VoiceModel.ConditionType.Condtn_4002 : VoiceModel.ConditionType.None;
			}
			int itemid2 = awards[0].Award.OriginAward.Bagitem.Itemid;
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().Get(itemid2);
			if (baseCard == null)
			{
				return VoiceModel.ConditionType.None;
			}
			if (baseCard.ty != CardModel.CardItemType.HeroCard && baseCard.ty != CardModel.CardItemType.EquipCard)
			{
				return VoiceModel.ConditionType.None;
			}
			switch (baseCard.rare)
			{
			case 2:
				return VoiceModel.ConditionType.Condtn_4004;
			case 3:
				return VoiceModel.ConditionType.Condtn_4003;
			case 1:
				return VoiceModel.ConditionType.Condtn_4005;
			default:
				return VoiceModel.ConditionType.None;
			}
		}

		private bool OnRsp1743(AddField extMessage, Stream stream)
		{
			response1743 response = response1743.Parser.ParseFrom(stream);
			Singleton<AwardController>.Ref().ShowCommonAward(response.Cheese, true, "", delegate
			{
				AwardController.RefreshAward(response.Cost);
			});
			return true;
		}

		public static void ShowCardBuyConfirmLayer(BuyInfoModel buyInfoModel, int itemNum, Action onBuyCallback = null)
		{
			if (buyInfoModel != null)
			{
				Intent intent = new Intent(LayerType.UI_Card_BuyConfirm_Layer);
				intent.SetAction(0x94);
				Bundle bundle = new Bundle();
				bundle.PutObject("BuyInfoModel", buyInfoModel);
				bundle.PutObject("OnBuyCallBack", onBuyCallback);
				bundle.PutObject("ItemNum", itemNum);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
		}

		public static void ShowMultiItemsBuyConfirmLayer(BuyInfoModel buyInfoModel, List<ShopModel.DiscountItem.AwardItem> awards, Action onBuyCallback = null)
		{
			if (buyInfoModel != null)
			{
				Intent intent = new Intent(LayerType.UI_MultiItems_BuyConfirm_Layer);
				intent.SetAction(0x94);
				Bundle bundle = new Bundle();
				bundle.PutObject("BuyInfoModel", buyInfoModel);
				bundle.PutObject("OnBuyCallBack", onBuyCallback);
				bundle.PutObject("AwardList", awards);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
		}

		public static void ShowDrawCardBuyConfirmLayer(BuyInfoModel buyInfoModel, Action<bool> callback)
		{
			Intent intent = new Intent(LayerType.UI_DrawCard_BuyConfirm_Layer);
			intent.SetAction(0x94);
			Bundle bundle = new Bundle();
			bundle.PutObject("BuyInfoModel", buyInfoModel);
			bundle.PutObject("CallBack", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}
	}
}

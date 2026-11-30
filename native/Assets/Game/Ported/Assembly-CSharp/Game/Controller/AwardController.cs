// Ported from the 2.1 arm64 build (Game.Controller.AwardController incl. <>c and <>c__DisplayClass28_0/28_1/29/30/31/32/33/38/39/42/48/49_0;
// closures are lambdas here). All methods ported. Revival: none.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Model;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Controller
{
	public class AwardController
	{
		private ConcurrentQueue<NewCardActivatingModel.NewCardItem> _newCardActivatingQueue = new ConcurrentQueue<NewCardActivatingModel.NewCardItem>();

		private static bool _existsNewGoldHeroCard;

		private static bool _existsGoldCardRare;

		public static bool ExistsNewGoldHeroCard
		{
			get
			{
				return _existsNewGoldHeroCard;
			}
			set
			{
				_existsNewGoldHeroCard = value;
			}
		}

		public static bool ExistsGoldCardRare
		{
			get
			{
				return _existsGoldCardRare;
			}
			set
			{
				_existsGoldCardRare = value;
			}
		}

		private void Enqueue(NewCardActivatingModel.NewCardItem newCardActivatingModel)
		{
			if (newCardActivatingModel != null)
			{
				_newCardActivatingQueue.Enqueue(newCardActivatingModel);
			}
		}

		private NewCardActivatingModel.NewCardItem Dequeue()
		{
			NewCardActivatingModel.NewCardItem result = null;
			if (_newCardActivatingQueue.IsEmpty)
			{
				return null;
			}
			_newCardActivatingQueue.TryDequeue(out result);
			return result;
		}

		private static void SetNewGoldHeroCard(AwardModel awardModel)
		{
			if (!_existsNewGoldHeroCard)
			{
				_existsNewGoldHeroCard = awardModel.Exists(delegate(AwardItem itemCard)
				{
					ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(itemCard.ItemId);
					CardModel.BaseCard baseCardByItemID = Singleton<CardModel>.Ref().GetBaseCardByItemID(itemCard.ItemId);
					if (baseCardByItemID == null || baseCardByItemID.ty != CardModel.CardItemType.HeroCard)
					{
						return false;
					}
					return baseCardByItemID.rare == 3 && item == null;
				});
			}
		}

		private static void SetGoldCardRare(AwardModel awardModel)
		{
			if (!_existsGoldCardRare)
			{
				_existsGoldCardRare = awardModel.Exists(delegate(AwardItem a)
				{
					Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(a.AwardId);
					return config != null && config.rare == 4;
				});
			}
		}

		public static void OnClear()
		{
			_existsGoldCardRare = false;
			_existsNewGoldHeroCard = false;
		}

		public static void OnRefreshAward(CAwardMsg award, out AwardModel awardModel)
		{
			awardModel = null;
			if (award != null)
			{
				awardModel = new AwardModel();
				awardModel.Init(award);
				RefreshAward(award);
			}
		}

		public static void OnRefreshAward(RepeatedField<CAwardMsg> awards, out AwardModel awardModel)
		{
			awardModel = null;
			if (awards != null && awards.Count >= 1)
			{
				awardModel = new AwardModel();
				awardModel.Init(awards);
				RefreshAward(awards);
			}
		}

		public static void OnRefreshAward(RepeatedField<AwardResult> awards, out AwardModel awardModel)
		{
			awardModel = null;
			if (awards == null || awards.Count < 1)
			{
				return;
			}
			awardModel = new AwardModel();
			awardModel.Init(awards);
			SetNewGoldHeroCard(awardModel);
			SetGoldCardRare(awardModel);
			RepeatedField<CAwardMsg> repeatedField = new RepeatedField<CAwardMsg>();
			foreach (AwardResult award in awards)
			{
				if (award.Award != null)
				{
					repeatedField.Add(award.Award);
				}
			}
			RefreshAward(repeatedField);
		}

		public static void RefreshAward(RepeatedField<AwardResult> awards)
		{
			RepeatedField<CAwardMsg> repeatedField = new RepeatedField<CAwardMsg>();
			foreach (AwardResult award in awards)
			{
				if (award.Award != null)
				{
					repeatedField.Add(award.Award);
				}
			}
			RefreshAward(repeatedField);
		}

		public static void RefreshAward(RepeatedField<CAwardMsg> awards)
		{
			if (awards != null)
			{
				Singleton<ItemModel>.Ref().ParseAwards(awards);
				DispatchMessage(awards);
			}
		}

		public static void RefreshAwardNotDispatchMessage(RepeatedField<CAwardMsg> awards)
		{
			if (awards != null)
			{
				Singleton<ItemModel>.Ref().ParseAwards(awards);
			}
		}

		public static void RefreshAward(CAwardMsg award)
		{
			if (award != null)
			{
				Singleton<ItemModel>.Ref().ParseAward(award);
				DispatchMessage(award);
			}
		}

		public static void RefreshAwardNotDispatchMessage(CAwardMsg award)
		{
			if (award != null)
			{
				Singleton<ItemModel>.Ref().ParseAward(award);
			}
		}

		public static void RefreshAward(ConvertMsg award)
		{
			if (award != null)
			{
				Singleton<ItemModel>.Ref().ParseAward(award);
				DispatchMessage(award);
			}
		}

		public static void RefreshAwardNotDispatchMessage(ConvertMsg award)
		{
			if (award != null)
			{
				Singleton<ItemModel>.Ref().ParseAward(award);
			}
		}

		private static void DispatchMessage(ConvertMsg award)
		{
			if (award == null)
			{
				return;
			}
			if (award.RealAward != null && award.RealAward.Bagitem != null)
			{
				int itemid = award.RealAward.Bagitem.Itemid;
				int itemnum = award.RealAward.Bagitem.Itemnum;
				int addedNum = (award.OriginAward != null && award.OriginAward.Bagitem != null) ? award.OriginAward.Bagitem.Itemnum : 0;
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemid);
				if (config != null)
				{
					ExcuteDispatchMessage((ItemType)config.itemType, itemid, itemnum, addedNum);
				}
			}
			if (award.ToRealAward != null && award.ToRealAward != null && award.ToRealAward.Bagitem != null)
			{
				int itemid2 = award.ToRealAward.Bagitem.Itemid;
				int itemnum2 = award.ToRealAward.Bagitem.Itemnum;
				int addedNum2 = (award.ToOriginAward != null && award.ToOriginAward.Bagitem != null) ? award.ToOriginAward.Bagitem.Itemnum : 0;
				Cfg_Item_JsonData config2 = Cfg_Item_JsonReader.GetConfig(itemid2);
				if (config2 != null)
				{
					ExcuteDispatchMessage((ItemType)config2.itemType, itemid2, itemnum2, addedNum2);
				}
			}
		}

		private static void DispatchMessage(CAwardMsg award)
		{
			if (award == null)
			{
				return;
			}
			if (award.ConvertMsg != null)
			{
				DispatchMessage(award.ConvertMsg);
			}
			else if (award.RealAward != null && award.RealAward.Bagitem != null)
			{
				int itemid = award.RealAward.Bagitem.Itemid;
				int itemnum = award.RealAward.Bagitem.Itemnum;
				int addedNum = (award.OriginAward != null && award.OriginAward.Bagitem != null) ? award.OriginAward.Bagitem.Itemnum : 0;
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemid);
				if (config != null)
				{
					ExcuteDispatchMessage((ItemType)config.itemType, itemid, itemnum, addedNum);
				}
			}
		}

		private static void DispatchMessage(RepeatedField<CAwardMsg> awards)
		{
			foreach (CAwardMsg award in awards)
			{
				DispatchMessage(award);
			}
		}

		private static void ExcuteDispatchMessage(ItemType itemType, int itemID, int itemNum, int addedNum)
		{
			string text = string.Empty;
			switch (itemType)
			{
			case ItemType.Hero:
			case ItemType.Equip:
			case ItemType.Battle:
				text = "CardController.OnRefreshCard";
				break;
			case ItemType.Coin:
				text = "PlayerController.RefreshPlayerInfo";
				break;
			case ItemType.TalentStone:
				text = "PlayerController.PlayerTalentStoneNumChangedEvent";
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				UITools.DispatchMessage(text, itemID, itemNum, addedNum);
			}
		}

		public void ShowSegmentedAwards(int awardId, int multiAwardId, RepeatedField<AwardResult> part1, RepeatedField<AwardResult> part2, RepeatedField<CAwardMsg> awards, Action callbackEvent = null)
		{
			Action callback = delegate
			{
				RefreshAward(awards);
				if (callbackEvent != null)
				{
					callbackEvent();
				}
			};
			if (part1 != null && Utility.Exists(part1, delegate(AwardResult ar)
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig((ar.Award != null && ar.Award.OriginAward != null && ar.Award.OriginAward.Bagitem != null) ? ar.Award.OriginAward.Bagitem.Itemid : 0);
				if (config == null)
				{
					return false;
				}
				ItemType itemType = config.GetItemType();
				return itemType == ItemType.BlindBox || itemType == ItemType.MiniDrawBox || itemType == ItemType.ItemPack;
			}))
			{
				// part1 holds the boxes: show it, then part2, then the conversions, then the callback
				Action lastCallback = delegate
				{
					RepeatedField<ConvertMsg> repeatedField = new RepeatedField<ConvertMsg>();
					foreach (CAwardMsg award in awards)
					{
						if (award.ConvertMsg != null)
						{
							repeatedField.Add(award.ConvertMsg);
						}
					}
					if (repeatedField.Count >= 1)
					{
						ShowAwardConvertOverviewLayer(repeatedField, callback);
					}
					else if (callback != null)
					{
						callback();
					}
				};
				ShowCommonAward(part1, false, "", false, delegate
				{
					if (Utility.Exists(part1, delegate(AwardResult ar)
					{
						Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig((ar.Award != null && ar.Award.OriginAward != null && ar.Award.OriginAward.Bagitem != null) ? ar.Award.OriginAward.Bagitem.Itemid : 0);
						return config != null && config.GetItemType() == ItemType.MiniDrawBox;
					}))
					{
						ShowSingleDrawCardLayer(part2, null, false, lastCallback);
					}
					else
					{
						ShowCommonAward(part2, false, "", false, lastCallback);
					}
				});
				return;
			}
			Cfg_Award_JsonData config2 = Cfg_Award_JsonReader.GetConfig(awardId);
			Cfg_Item_JsonData config3 = Cfg_Item_JsonReader.GetConfig((config2 != null) ? config2.itemId1 : 0);
			if (config3 != null)
			{
				if (config3.itemType == 22)
				{
					ShowSingleDrawCardLayer(part1, null, false, callback);
					return;
				}
				if (config3.itemType == 20)
				{
					ShowMergeAward(multiAwardId, awards, false, callback);
					return;
				}
			}
			ShowCommonAward(awards, true, "", true, delegate
			{
				if (callbackEvent != null)
				{
					callbackEvent();
				}
			});
		}

		public void ShowCommonAward(RepeatedField<CAwardMsg> awards, bool flushBag = true, string title = "", bool convertPreview = true, Action callback = null)
		{
			if (awards == null || awards.Count <= 0)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			AwardModel awardModel = new AwardModel();
			awardModel.Init(awards);
			SetNewGoldHeroCard(awardModel);
			if (flushBag)
			{
				RefreshAwardNotDispatchMessage(awards);
			}
			RepeatedField<ConvertMsg> repeatedField = null;
			if (convertPreview)
			{
				repeatedField = new RepeatedField<ConvertMsg>();
				foreach (CAwardMsg award in awards)
				{
					if (award.ConvertMsg != null)
					{
						repeatedField.Add(award.ConvertMsg);
					}
				}
			}
			ShowCommonAward(awardModel, repeatedField, title, delegate
			{
				if (flushBag)
				{
					DispatchMessage(awards);
				}
				if (callback != null)
				{
					callback();
				}
			});
		}

		public void ShowCommonAward(RepeatedField<AwardResult> awards, bool flushBag = true, string title = "", bool convertPreview = true, Action callback = null)
		{
			RepeatedField<CAwardMsg> awardMsgs;
			if (awards == null || awards.Count <= 0)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			AwardModel awardModel = new AwardModel();
			awardModel.Init(awards);
			SetNewGoldHeroCard(awardModel);
			SetGoldCardRare(awardModel);
			awardMsgs = null;
			if (flushBag)
			{
				awardMsgs = new RepeatedField<CAwardMsg>();
				foreach (AwardResult award in awards)
				{
					if (award.Award != null)
					{
						awardMsgs.Add(award.Award);
					}
				}
				RefreshAwardNotDispatchMessage(awardMsgs);
			}
			RepeatedField<ConvertMsg> repeatedField = null;
			if (convertPreview)
			{
				repeatedField = new RepeatedField<ConvertMsg>();
				foreach (AwardResult award2 in awards)
				{
					if (award2.Award != null && award2.Award.ConvertMsg != null)
					{
						repeatedField.Add(award2.Award.ConvertMsg);
					}
				}
			}
			ShowCommonAward(awardModel, repeatedField, title, delegate
			{
				if (flushBag)
				{
					DispatchMessage(awardMsgs);
				}
				if (callback != null)
				{
					callback();
				}
			});
		}

		public void ShowCommonAward(CAwardMsg award, bool flushBag = true, string title = "", Action callback = null)
		{
			if (award == null)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			AwardModel awardModel = new AwardModel();
			awardModel.Init(award);
			if (flushBag)
			{
				RefreshAwardNotDispatchMessage(award);
			}
			RepeatedField<ConvertMsg> repeatedField = null;
			if (award.ConvertMsg != null)
			{
				repeatedField = new RepeatedField<ConvertMsg>();
				repeatedField.Add(award.ConvertMsg);
			}
			ShowCommonAward(awardModel, repeatedField, title, delegate
			{
				if (flushBag)
				{
					DispatchMessage(award);
				}
				if (callback != null)
				{
					callback();
				}
			});
		}

		public void ShowMergeAward(int itemId, RepeatedField<AwardResult> awards, bool flushBag = true, Action callback = null)
		{
			RepeatedField<CAwardMsg> awardMsgs;
			if (awards != null && awards.Count > 0)
			{
				awardMsgs = new RepeatedField<CAwardMsg>();
				Utility.ForEach(awards, delegate(AwardResult ar)
				{
					if (ar.Award != null)
					{
						awardMsgs.Add(ar.Award);
					}
				});
				ShowMergeAward(itemId, awardMsgs, flushBag, callback);
			}
			else if (callback != null)
			{
				callback();
			}
		}

		public void ShowMergeAward(int itemId, RepeatedField<CAwardMsg> awards, bool flushBag = true, Action callback = null)
		{
			if (awards == null || awards.Count <= 0)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			AwardModel awardModel = new AwardModel();
			awardModel.Init(awards);
			ShowItemMergeLayer(itemId, awardModel, delegate
			{
				if (flushBag)
				{
					RefreshAward(awards);
				}
				if (callback != null)
				{
					callback();
				}
			});
		}

		public void ShowNewCardActivatingLayer(List<NewCardActivatingModel.NewCardItem> activatingCards, Action callback = null)
		{
			if (activatingCards != null && activatingCards.Count > 0)
			{
				NewCardActivatingModel.NewCardItem result = null;
				while (!_newCardActivatingQueue.IsEmpty)
				{
					_newCardActivatingQueue.TryDequeue(out result);
				}
				activatingCards.ForEach(delegate(NewCardActivatingModel.NewCardItem c)
				{
					_newCardActivatingQueue.Enqueue(c);
				});
				DequeueNewActivatingCard(callback);
			}
			else if (callback != null)
			{
				callback();
			}
		}

		public static BaseLayer ShowNewCardActivatingLayer(NewCardActivatingModel.NewCardItem newCardItem, Action callback = null)
		{
			LayerType layerType;
			switch (newCardItem.ItemType)
			{
			case ItemType.Hero:
				layerType = LayerType.UI_Hero_Activating_Prefab;
				break;
			case ItemType.Equip:
				layerType = LayerType.UI_Equip_Activating_Prefab;
				break;
			case ItemType.Battle:
				layerType = LayerType.UI_Item_Activating_Prefab;
				break;
			case ItemType.Skin:
				layerType = LayerType.UI_Skin_Activating_Prefab;
				break;
			default:
				layerType = null;
				break;
			}
			if (layerType == null)
			{
				if (callback != null)
				{
					callback();
				}
				return null;
			}
			Intent intent = new Intent(layerType);
			intent.SetAction(1034);
			Bundle bundle = new Bundle();
			bundle.PutObject("CardActivatingModel", newCardItem);
			bundle.PutObject("Callback", callback);
			intent.PutExtras(bundle);
			return LayerManager.ShowLayer(intent);
		}

		public static void ShowSelectItemLayer(RepeatedField<ItemRecord> Items, Action<int> callback = null, string tips = "", bool bottomTip = true)
		{
			// PORT?: bottomTip is unused in the original; the flag comes from IsAllSkinItem
			bool flag = SkinModel.IsAllSkinItem(Items.ToList());
			Intent intent = new Intent(LayerType.UI_SelectItemLayer_Prefab);
			intent.SetAction(34);
			Bundle bundle = new Bundle().PutObject("ItemRecord", Items.ToList());
			bundle.PutObject("callback", callback);
			bundle.PutString("noreceiveTips", tips);
			bundle.PutBool("bottonTipsVisible", !flag);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowSelectAwardLayer(int itemId, RepeatedField<ItemRecord> Items, Action onEmptyCallBack = null, Action<int> callback = null, string tips = "", bool bottomTip = true, bool isSmall = true)
		{
			if (Items.Count == 0)
			{
				if (onEmptyCallBack != null)
				{
					onEmptyCallBack();
				}
				return;
			}
			Intent intent = new Intent(LayerType.UI_SelectAwardLayer_Prefab);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutInt("ItemId", itemId);
			bundle.PutObject("ItemRecord", Items.ToList());
			bundle.PutObject("callback", callback);
			bundle.PutString("noreceiveTips", tips);
			bundle.PutBool("bottonTipsVisible", bottomTip);
			bundle.PutBool("isSmall", isSmall);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowDrawCardsLayer(RepeatedField<AwardResult> awards, bool flushBag = true, bool convertPreview = true, Action callback = null)
		{
			RepeatedField<ConvertMsg> convertMsgs;
			if (awards == null || awards.Count <= 0)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			AwardModel awardModel = new AwardModel();
			awardModel.Init(awards);
			SetNewGoldHeroCard(awardModel);
			SetGoldCardRare(awardModel);
			if (flushBag)
			{
				RepeatedField<CAwardMsg> repeatedField = new RepeatedField<CAwardMsg>();
				foreach (AwardResult award in awards)
				{
					if (award.Award != null)
					{
						repeatedField.Add(award.Award);
					}
				}
				RefreshAward(repeatedField);
			}
			convertMsgs = null;
			if (convertPreview)
			{
				convertMsgs = new RepeatedField<ConvertMsg>();
				foreach (AwardResult award2 in awards)
				{
					if (award2.Award != null && award2.Award.ConvertMsg != null)
					{
						convertMsgs.Add(award2.Award.ConvertMsg);
					}
				}
			}
			Action callback2 = (convertMsgs != null && convertMsgs.Count > 0) ? ((Action)delegate
			{
				ShowAwardConvertOverviewLayer(convertMsgs, callback);
			}) : callback;
			ShowDrawCardsLayer(awardModel, callback2);
		}

		public static void ShowDrawCardsLayer(CAwardMsg award, bool flushBag = true, Action callback = null)
		{
			RepeatedField<ConvertMsg> convertMsgs;
			if (award == null)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			AwardModel awardModel = new AwardModel();
			awardModel.Init(award);
			if (flushBag)
			{
				RefreshAward(award);
			}
			Action callback2;
			if (award.ConvertMsg != null)
			{
				convertMsgs = new RepeatedField<ConvertMsg>();
				convertMsgs.Add(award.ConvertMsg);
				callback2 = (convertMsgs.Count > 0) ? ((Action)delegate
				{
					ShowAwardConvertOverviewLayer(convertMsgs, callback);
				}) : callback;
			}
			else
			{
				convertMsgs = null;
				callback2 = callback;
			}
			ShowDrawCardsLayer(awardModel, callback2);
		}

		public static void ShowSingleDrawCardLayer(RepeatedField<AwardResult> awards, Item extraAwardItem = null, bool flushBag = true, Action callback = null)
		{
			if (awards != null && awards.Count > 0)
			{
				AwardModel awardModel = new AwardModel();
				awardModel.Init(awards);
				SetNewGoldHeroCard(awardModel);
				SetGoldCardRare(awardModel);
				if (flushBag)
				{
					RefreshAward(awards);
				}
				UnityEngine.Transform rootCanvas = LayerManager.GetInstance().GetRootCanvas();
				if (rootCanvas != null)
				{
					UIDrawCardSingleView uIDrawCardSingleView = UIView<UIDrawCardSingleView>.Load(rootCanvas.parent);
					if (uIDrawCardSingleView != null)
					{
						Bundle bundle = new Bundle();
						bundle.PutObject("Award", awardModel);
						bundle.PutObject("ExtraAward", extraAwardItem);
						bundle.PutObject("CallBack", callback);
						uIDrawCardSingleView.OnEnter(bundle);
						return;
					}
				}
			}
			if (callback != null)
			{
				callback();
			}
		}

		public static UIDrawCardView ShowDrawCardsLayer(RepeatedField<AwardResult> awards, Item extraAwardItem, int shopId, bool flushBag = true, Action callback = null)
		{
			if (awards != null && awards.Count > 0)
			{
				AwardModel awardModel = new AwardModel();
				awardModel.Init(awards);
				SetNewGoldHeroCard(awardModel);
				SetGoldCardRare(awardModel);
				if (flushBag)
				{
					RefreshAward(awards);
				}
				UnityEngine.Transform rootCanvas = LayerManager.GetInstance().GetRootCanvas();
				if (rootCanvas != null)
				{
					UIDrawCardView uIDrawCardView = UIView<UIDrawCardView>.Load(rootCanvas.parent);
					if (uIDrawCardView != null)
					{
						Bundle bundle = new Bundle();
						bundle.PutObject("Award", awardModel);
						bundle.PutObject("ExtraAward", extraAwardItem);
						bundle.PutObject("CallBack", callback);
						bundle.PutInt("ShopID", shopId);
						uIDrawCardView.OnEnter(bundle);
						return uIDrawCardView;
					}
				}
			}
			if (callback != null)
			{
				callback();
			}
			return null;
		}

		public static void ShowAwardConvertOverviewLayer(ConvertMsg convertMsg, bool flushBag = true, Action callback = null)
		{
			if (convertMsg == null || convertMsg.RealAward == null || convertMsg.ToOriginAward == null)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			if (flushBag)
			{
				RefreshAwardNotDispatchMessage(convertMsg);
			}
			RepeatedField<ConvertMsg> repeatedField = new RepeatedField<ConvertMsg>();
			repeatedField.Add(convertMsg);
			ShowAwardConvertOverviewLayer(repeatedField, delegate
			{
				if (flushBag)
				{
					DispatchMessage(convertMsg);
				}
				if (callback != null)
				{
					callback();
				}
			});
		}

		private static void ShowItemListLayer(AwardModel awardModel, string title = "", Action callback = null)
		{
			Intent intent = new Intent(LayerType.UI_ItemList_Prefab);
			intent.SetAction(162);
			Bundle bundle = new Bundle();
			bundle.PutObject("Title", title);
			bundle.PutObject("Award", awardModel);
			bundle.PutObject("OnClickCallBack", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private static void ShowItemMergeLayer(int itemId, AwardModel awardModel, Action callback = null)
		{
			Intent intent = new Intent(LayerType.UI_ItemMerge_Prefab);
			intent.SetAction(18);
			Bundle bundle = new Bundle();
			bundle.PutInt("MagicDustItemId", itemId);
			bundle.PutObject("Award", awardModel);
			bundle.PutObject("OnClickCallBack", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private static void ShowDrawCardsLayer(AwardModel awardModel, Action callback = null)
		{
			if (awardModel != null)
			{
				Intent intent = new Intent(LayerType.UI_DrawCards_Prefab);
				intent.SetAction(162);
				Bundle bundle = new Bundle();
				bundle.PutObject("Award", awardModel);
				bundle.PutObject("CallBack", callback);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
		}

		private static RepeatedField<ConvertMsg> LimitSpecialAwardConvert(RepeatedField<ConvertMsg> convertMsgs)
		{
			RepeatedField<ConvertMsg> repeatedField = new RepeatedField<ConvertMsg>();
			foreach (ConvertMsg convertMsg in convertMsgs)
			{
				if (convertMsg.RealAward != null && convertMsg.RealAward.Bagitem != null && convertMsg.RealAward.Bagitem.Itemid != 66)
				{
					repeatedField.Add(convertMsg);
				}
			}
			return repeatedField;
		}

		private static void ShowAwardConvertOverviewLayer(RepeatedField<ConvertMsg> convertMsgs, Action callback = null)
		{
			if (LimitSpecialAwardConvert(convertMsgs).Count == 0)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			Intent intent = new Intent(LayerType.UI_AwardConvert_Overview_Prefab);
			intent.SetAction(162);
			Bundle bundle = new Bundle();
			// the original hands the unfiltered list to the layer
			bundle.PutObject("ConvertMsgs", convertMsgs);
			bundle.PutObject("Callback", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private void ShowCommonAward(AwardModel awardModel, RepeatedField<ConvertMsg> convertMsgs, string title = "", Action callback = null)
		{
			if (awardModel == null)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			List<NewCardActivatingModel.NewCardItem> list = awardModel.CreateNewCardActivatingList();
			if (list != null && list.Count >= 1)
			{
				ShowNewCardActivatingLayer(list, delegate
				{
					if (awardModel.OverviewItemList != null && awardModel.OverviewItemList.Count >= 1)
					{
						Action callback3 = (convertMsgs != null && convertMsgs.Count > 0) ? ((Action)delegate
						{
							ShowAwardConvertOverviewLayer(convertMsgs, callback);
						}) : callback;
						ShowItemListLayer(awardModel, title, callback3);
					}
					else if (callback != null)
					{
						callback();
					}
				});
				return;
			}
			Action callback2 = (convertMsgs != null && convertMsgs.Count > 0) ? ((Action)delegate
			{
				ShowAwardConvertOverviewLayer(convertMsgs, callback);
			}) : callback;
			ShowItemListLayer(awardModel, title, callback2);
		}

		private void DequeueNewActivatingCard(Action callback = null)
		{
			NewCardActivatingModel.NewCardItem newCardItem = Dequeue();
			if (newCardItem != null)
			{
				ShowNewCardActivatingLayer(newCardItem, delegate
				{
					DequeueNewActivatingCard(callback);
				});
			}
			else if (callback != null)
			{
				callback();
			}
		}
	}
}

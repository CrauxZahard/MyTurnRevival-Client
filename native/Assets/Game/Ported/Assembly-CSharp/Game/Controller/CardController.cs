// Ported from the 2.1 arm64 build (Game.Controller.CardController incl. <>c). All methods ported.
using System;
using System.Collections.Generic;
using System.IO;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class CardController
	{
		private const int PID1301 = 1301;

		private const int PID1303 = 1303;

		private const int PID1304 = 1304;

		private const int PID1305 = 1305;

		private const int PID1306 = 1306;

		private const int PID1307 = 1307;

		private const int PID1308 = 1308;

		private const int PID4000 = 4000;

		private const int PID4001 = 4001;

		private const int PID4002 = 4002;

		private const int PID4003 = 4003;

		private const int PID4004 = 4004;

		private const int PID4005 = 4005;

		public const string EventCardUpgrade = "CardController.OnCardUpgrade";

		public const string EventRefreshCard = "CardController.OnRefreshCard";

		public const string EventRefreshSkin = "CardController.OnRefreshSkin";

		public const string EventRefreshHeroRank = "CardController.OnRefreshHeroRank";

		public const string CardOverFlowConvertSuccessEvent = "CardController.CardOverFlowConvertSuccessEvent";

		public const string RedPointRefreshEvent = "CardController.OnRedPointRefresh";

		public const string EventRefreshCardReward = "CardController.OnRefreshCardReward";

		public const string RefreshSkinRedPoint = "CardController.RefreshSkinRedPoint";

		public const string RefreshCommentListEvent = "CardController.RefreshCommentListEvent";

		public const string LoadMoreCommentsEvent = "CardController.LoadMoreCommentsEvent";

		public const string CardCommentLikesChanged = "CardController.CardCommentLikesChanged";

		public const string CardCommmentContentChanged = "CardController.CardCommmentContentChanged";

		public const string PostCommentSucceedEvent = "CardController.PostCommentSucceedEvent";

		public const string MyCommentChangedEvent = "CardController.MyCommentChangedEvent";

		public const string QueryMyCommentEvent = "CardController.QueryMyCommentEvent";

		public const string RemoveCardComment = "CardController.RemoveCardComment";

		private PBNetMgr _mPBNetMgr;

		private CardModel _cardModel;

		private ItemModel _itemModel;

		public CardController()
		{
			_mPBNetMgr = Singleton<PBNetMgr>.Ref();
			_cardModel = Singleton<CardModel>.Ref();
			_itemModel = Singleton<ItemModel>.Ref();
			_mPBNetMgr.RegMessage(PID1301, OnRsp1301);
			_mPBNetMgr.RegMessage(PID1303, OnRsp1303);
			_mPBNetMgr.RegMessage(PID1304, OnRsp1304);
			_mPBNetMgr.RegMessage(PID1305, OnRsp1305);
			_mPBNetMgr.RegMessage(PID1306, OnRsp1306);
			_mPBNetMgr.RegMessage(PID1307, OnRsp1307);
			_mPBNetMgr.RegMessage(PID1308, OnRsp1308);
			_mPBNetMgr.RegMessage(PID4000, OnRsp4000);
			_mPBNetMgr.RegMessage(PID4001, OnRsp4001);
			_mPBNetMgr.RegMessage(PID4002, OnRsp4002);
			_mPBNetMgr.RegMessage(PID4003, OnRsp4003);
			_mPBNetMgr.RegMessage(PID4004, OnRsp4004);
			_mPBNetMgr.RegMessage(PID4005, OnRsp4005);
		}

		public void OnReq1301(string roleUID, Action<AddField> action = null)
		{
			request1301 proto = new request1301();
			proto.Roleuid = roleUID;
			_mPBNetMgr.SendMessage(PID1301, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1301(AddField extMessage, Stream stream)
		{
			response1301 response = response1301.Parser.ParseFrom(stream);
			_cardModel.Refresh(_cardModel.ParseHeroCard(response.Role));
			AwardController.RefreshAward(response.Cost);
			Singleton<AwardController>.Ref().ShowCommonAward(response.Awards, true, "", true, null);
			UITools.DispatchMessage(EventCardUpgrade);
			Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Collect");
			return true;
		}

		public void OnReq1303(int id, Action<AddField> action = null)
		{
			request1303 proto = new request1303();
			proto.EquipId = id;
			_mPBNetMgr.SendMessage(PID1303, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1303(AddField extMessage, Stream stream)
		{
			response1303 response = response1303.Parser.ParseFrom(stream);
			CardModel.BaseCard baseCard = _cardModel.Refresh(_cardModel.ParseEquipCard(response.Equip));
			_itemModel.ParseAwards(response.Awards);
			AwardController.RefreshAward(response.Awards);
			UITools.DispatchMessage(EventCardUpgrade, baseCard);
			Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Collect");
			return true;
		}

		public void OnReq1304(string roleUID, int skinID, Action<AddField> action = null)
		{
			request1304 proto = new request1304();
			proto.Roleuid = roleUID;
			proto.Skin = skinID;
			_mPBNetMgr.SendMessage(PID1304, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1304(AddField extMessage, Stream stream)
		{
			response1304 response = response1304.Parser.ParseFrom(stream);
			CardModel.BaseCard baseCard = _cardModel.Refresh(_cardModel.ParseHeroCard(response.Role));
			UITools.DispatchMessage(EventRefreshSkin, baseCard);
			return true;
		}

		public void OnReq1305(int itemID, Action<AddField> action = null)
		{
			request1305 proto = new request1305();
			proto.ItemId = itemID;
			_mPBNetMgr.SendMessage(PID1305, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1305(AddField extMessage, Stream stream)
		{
			response1305 response = response1305.Parser.ParseFrom(stream);
			AwardController.ShowAwardConvertOverviewLayer(response.ConvertMsg, true, null);
			if (response.ConvertMsg.RealAward != null && response.ConvertMsg.RealAward.Bagitem != null)
			{
				UITools.DispatchMessage(CardOverFlowConvertSuccessEvent, response.ConvertMsg.RealAward.Bagitem.Itemid);
				Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Collect");
			}
			return true;
		}

		public void OnReq1306(string month, int id, Action<AddField> action = null)
		{
			request1306 proto = new request1306();
			proto.Month = month;
			proto.Id = id;
			_mPBNetMgr.SendMessage(PID1306, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1306(AddField extMessage, Stream stream)
		{
			response1306 response = response1306.Parser.ParseFrom(stream);
			UITools.DispatchMessage(EventRefreshHeroRank, response);
			return true;
		}

		public void OnReq1307(int cardID, int ty, Action<AddField> action = null)
		{
			request1307 proto = new request1307();
			proto.CardID = cardID;
			proto.Ty = ty;
			_mPBNetMgr.SendMessage(PID1307, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1307(AddField extMessage, Stream stream)
		{
			response1307 response = response1307.Parser.ParseFrom(stream);
			Singleton<CardModel>.Ref().ParseCardInfo(response.Cards);
			ShowAward(response.Awards);
			return true;
		}

		private bool OnRsp1308(AddField extMessage, Stream stream)
		{
			response1308 response = response1308.Parser.ParseFrom(stream);
			Singleton<CardModel>.Ref().ParseCardInfo(response.Cards);
			Singleton<NewArenaModel>.Ref().ParseNewArenaStars(response.Stars);
			UITools.DispatchMessage("PlayerController.RefreshStarInfo");
			UITools.DispatchMessage(EventRefreshCard);
			return true;
		}

		public void OnReq4000(int cardId, string comment, Action<AddField> action = null)
		{
			request4000 proto = new request4000();
			proto.CardId = cardId;
			proto.Comment = comment;
			_mPBNetMgr.SendMessage(PID4000, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp4000(AddField extMessage, Stream stream)
		{
			response4000 response = response4000.Parser.ParseFrom(stream);
			CardCommentModel.CardCommentItem cardCommentItem = Singleton<CardCommentModel>.Ref().ParseMyComment(response.CardId, response.CardComment);
			Singleton<CardCommentModel>.Ref().Insert(new CardCommentModel.CardCommentItem(cardCommentItem), 0);
			UITools.DispatchMessage(PostCommentSucceedEvent, response.CardId, cardCommentItem);
			return true;
		}

		public void OnReq4001(int cardId, string comment, Action<AddField> action = null)
		{
			request4001 proto = new request4001();
			proto.CardId = cardId;
			proto.Comment = comment;
			_mPBNetMgr.SendMessage(PID4001, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp4001(AddField extMessage, Stream stream)
		{
			response4001 response = response4001.Parser.ParseFrom(stream);
			CardCommentModel.CardCommentItem cardCommentItem = Singleton<CardCommentModel>.Ref().ParseMyComment(response.CardId, response.CardComment);
			UITools.DispatchMessage(MyCommentChangedEvent, response.CardId, cardCommentItem);
			return true;
		}

		public void OnReq4002(int cardId, Action<AddField> action = null)
		{
			request4002 proto = new request4002();
			proto.CardId = cardId;
			_mPBNetMgr.SendMessage(PID4002, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp4002(AddField extMessage, Stream stream)
		{
			response4002 response = response4002.Parser.ParseFrom(stream);
			int num = Singleton<CardCommentModel>.Ref().Remove(response.CardId, Singleton<PlayerModel>.Ref().AccountInfo.userId);
			UITools.DispatchMessage(RemoveCardComment, response.CardId, Singleton<PlayerModel>.Ref().AccountInfo.userId, num);
			return true;
		}

		public void OnReq4003(int cardId, Action<AddField> action = null)
		{
			request4003 proto = new request4003();
			proto.CardId = cardId;
			_mPBNetMgr.SendMessage(PID4003, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp4003(AddField extMessage, Stream stream)
		{
			response4003 response = response4003.Parser.ParseFrom(stream);
			CardCommentModel.CardCommentItem cardCommentItem = Singleton<CardCommentModel>.Ref().ParseMyComment(response.CardId, response.CardComment);
			UITools.DispatchMessage(QueryMyCommentEvent, response.CardId, cardCommentItem);
			return true;
		}

		public void OnReq4004(int cardId, int commentId, bool likeOp, Action<AddField> action = null)
		{
			request4004 proto = new request4004();
			proto.CardId = cardId;
			proto.CommentId = commentId;
			proto.Operation = likeOp;
			_mPBNetMgr.SendMessage(PID4004, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp4004(AddField extMessage, Stream stream)
		{
			response4004 response = response4004.Parser.ParseFrom(stream);
			int num = Singleton<CardCommentModel>.Ref().GiveALike(response.CardId, response.CommentId, response.Operation);
			UITools.DispatchMessage(CardCommentLikesChanged, response.CardId, response.CommentId, response.Operation, num);
			return true;
		}

		public void OnReq4005(int cardId, CardCommentType searchType, int pageIndex, Action<AddField> action = null)
		{
			request4005 proto = new request4005();
			proto.CardId = cardId;
			proto.CardType = (int)searchType;
			proto.PageIndex = pageIndex;
			_mPBNetMgr.SendMessage(PID4005, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp4005(AddField extMessage, Stream stream)
		{
			response4005 response = response4005.Parser.ParseFrom(stream);
			Singleton<CardCommentModel>.Ref().Parse(response.CardId, (CardCommentType)response.CardType, response.PageIndex, response.Count, response.CardComments);
			if (response.PageIndex != 0)
			{
				UITools.DispatchMessage(LoadMoreCommentsEvent);
			}
			else
			{
				UITools.DispatchMessage(RefreshCommentListEvent, response.CardId, (CardCommentType)response.CardType);
			}
			return true;
		}

		private void ShowAward(RepeatedField<CAwardMsg> awards)
		{
			if (awards == null)
			{
				return;
			}
			if (awards.Count < 2 && awards[0].RealAward.Bagitem != null && awards[0].RealAward.Bagitem.Itemid == 120607)
			{
				AwardController.RefreshAwardNotDispatchMessage(awards);
				Singleton<ResourceAnimController>.Ref().Play(awards[0], delegate
				{
					UITools.DispatchMessage(EventRefreshCard);
				});
			}
			else
			{
				Singleton<AwardController>.Ref().ShowCommonAward(awards, true, "", true, null);
				UITools.DispatchMessage(EventRefreshCard);
			}
		}

		public void ShowCardDetailInfoLayer(CardModel.BaseCard baseCard)
		{
			if (baseCard != null)
			{
				LayerType type;
				switch (baseCard.ty)
				{
				case CardModel.CardItemType.ItemCard:
					type = LayerType.UI_Lobby_Item_DetailInfo;
					break;
				case CardModel.CardItemType.EquipCard:
					type = LayerType.UI_Lobby_Equip_DetailInfo;
					break;
				default:
					type = LayerType.UI_Lobby_Hero_DetailInfo;
					break;
				}
				Intent intent = new Intent(type);
				intent.SetAction(1088);
				intent.PutExtras(new Bundle().PutObject("BaseCardKey", baseCard));
				LayerManager.ShowLayer(intent);
			}
		}

		public void ShowCardDetailDialog(int id, bool isJustLookOver = false)
		{
			Intent intent = new Intent(LayerType.UI_Lobby_CardDetail_Prefab);
			intent.SetAction(164);
			Bundle bundle = new Bundle();
			bundle.PutInt("id", id);
			bundle.PutBool("isJustLookOver", isJustLookOver);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowCardUpgradeDialog(int id, bool preview)
		{
			Intent intent = new Intent(LayerType.UI_Lobby_CardUpgrade_Award_Layer);
			intent.SetAction(76);
			Bundle bundle = new Bundle();
			bundle.PutInt("UICardUpgradeAwardLayer.ID", id);
			bundle.PutBool("UICardUpgradeAwardLayer.Preview", preview);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowHeroSkinDialog(int heroID)
		{
			Intent intent = new Intent(LayerType.UI_Lobby_HeroSkin_Prefab);
			intent.SetAction(148);
			intent.PutExtras(new Bundle().PutInt("id", heroID));
			LayerManager.ShowLayer(intent);
		}

		public void AddPreLoadCommonCardItem()
		{
			GameSceneManager.Instance.AddPreLoadFunc(delegate
			{
				List<CardModel.BaseCard> list = Singleton<CardModel>.Ref().Get();
				if (list != null)
				{
					List<CommonCardItem> list2 = new List<CommonCardItem>(list.Count);
					int num = -1;
					foreach (CardModel.BaseCard item in list)
					{
						num++;
						if (num >= 20)
						{
							break;
						}
						CommonCardItem commonCardItem = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", null);
						commonCardItem.Init(item.id, -1, -1, -1, -1);
						list2.Add(commonCardItem);
					}
					list2.ForEach(delegate(CommonCardItem c)
					{
						c.DoRecycle();
					});
					list2.Clear();
				}
				AddPreLoadCommonCardSpriteAsset();
			});
		}

		public void AddPreLoadCommonCardSpriteAsset()
		{
			CardModel cardModel = Singleton<CardModel>.Ref();
			List<CardModel.BaseCard> withSort = cardModel.GetWithSort();
			if (withSort == null)
			{
				return;
			}
			int num = 0;
			foreach (CardModel.BaseCard item in withSort)
			{
				if (num >= 20)
				{
					break;
				}
				string text = string.Empty;
				switch (item.ty)
				{
				case CardModel.CardItemType.HeroCard:
				{
					CardModel.HeroCard heroCard = item as CardModel.HeroCard;
					text = heroCard.cfg.GetBattleSettlementIcon(heroCard.activeSkinID);
					break;
				}
				case CardModel.CardItemType.EquipCard:
					text = (item as CardModel.EquipCard).cfg.icon;
					break;
				case CardModel.CardItemType.ItemCard:
					text = (item as CardModel.ItemCard).cfg.icon;
					break;
				}
				Sprite value = null;
				bool flag = cardModel.SpriteCaches.TryGetValue(text, out value);
				num++;
				if (!flag)
				{
					value = AssetBundleManager.Instance.LoadAsset<Sprite>(text);
					cardModel.SpriteCaches.Add(text, value);
				}
			}
		}
	}
}

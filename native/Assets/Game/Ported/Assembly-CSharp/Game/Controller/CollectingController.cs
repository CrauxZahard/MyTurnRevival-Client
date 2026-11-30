// Ported from the 2.1 arm64 build (Game.Controller.CollectingController). All methods ported.
using System;
using System.IO;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Controller
{
	public class CollectingController
	{
		private PBNetMgr _pbNetMgr;

		private const int PID1121 = 1121;

		private const int PID1611 = 1611;

		private const int PID1612 = 1612;

		private const int PID1613 = 1613;

		private const int PID1620 = 1620;

		private const int PID1621 = 1621;

		private const int PID1622 = 1622;

		public const string UseItemEvent = "CollectingController.UseItemEvent";

		public const string UpdateCollectingItemEvent = "CollectingController.UpdateCollectingItemEvent";

		public const string CollectionItemActivetedEvent = "CollectingController.CollectionItemActivetedEvent";

		public const string CollectionItemRelockedEvent = "CollectingController.CollectionItemRelockedEvent";

		public const string PlayEmojiEvent = "CollectingController.PlayEmojiEvent";

		public const string RefreshAvatarRedPoint = "CollectingController.RefreshAvatarRedPointEvent";

		public const string RefreshFlashCardRedPoint = "CollectingController.RefreshFlashRedPointEvent";

		public const string RefreshVoiceRedPoint = "CollectingController.RefreshVoiceRedPoint";

		public const string RefreshIllustrationRedPoint = "CollectingController.RefreshVoiceRedPoint";

		public const string PlayerTalentStoneNumChangedEvent = "PlayerController.PlayerTalentStoneNumChangedEvent";

		public CollectingController()
		{
			_pbNetMgr = Singleton<PBNetMgr>.Ref();
			_pbNetMgr.RegMessage(PID1121, OnRsp1121);
			_pbNetMgr.RegMessage(PID1611, OnRsp1611);
			_pbNetMgr.RegMessage(PID1612, OnRsp1612);
			_pbNetMgr.RegMessage(PID1613, OnRsp1613);
			_pbNetMgr.RegMessage(PID1620, OnRsp1620);
			_pbNetMgr.RegMessage(PID1621, OnRsp1621);
			_pbNetMgr.RegMessage(PID1622, OnRsp1622);
		}

		public void Req1121(int emojiID)
		{
			request1121 request = new request1121();
			request.Teamid = Singleton<PvpSceneModel>.Ref().GetMyTeam().TeamId;
			request.Emoji = emojiID;
			_pbNetMgr.SendMessage(PID1121, request, null, true, PBNetMgr.EnumLoadingStyle.WeakNetWorkLoading);
		}

		private bool OnRsp1121(AddField extMessage, Stream stream)
		{
			CollectingModel.EmojiIcon emojiIcon = null;
			response1121 data = response1121.Parser.ParseFrom(stream);
			bool isMyTeam = ParseEmoji(data, out emojiIcon);
			UITools.DispatchMessage(PlayEmojiEvent, emojiIcon, isMyTeam);
			return true;
		}

		public void OnReq1611(int itmeID, int consumeType, int type, Action<AddField> action = null)
		{
			request1611 request = new request1611();
			request.ItemId = itmeID;
			request.Consume = consumeType;
			request.Itype = type;
			// the original does not pass the action on
			_pbNetMgr.SendMessage(PID1611, request, null, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1611(AddField extMessage, Stream stream)
		{
			response1611 response = response1611.Parser.ParseFrom(stream);
			AwardController.RefreshAward(response.Cost);
			Singleton<AwardController>.Ref().ShowCommonAward(response.Award, true, "", null);
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(response.ItemId);
			UITools.DispatchMessage(CollectionItemActivetedEvent, response.Itype - 1, (config != null) ? config.para1 : response.ItemId);
			return true;
		}

		public void OnReq1612(int target, int itemID, int type, Action<AddField> action = null)
		{
			request1612 request = new request1612();
			request.Target = target;
			request.Itemid = itemID;
			request.Itype = type;
			// the original does not pass the action on
			_pbNetMgr.SendMessage(PID1612, request, null, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1612(AddField extMessage, Stream stream)
		{
			response1612 response = response1612.Parser.ParseFrom(stream);
			Singleton<CardModel>.Ref().Bind(response.Itemid, response.Target);
			UITools.DispatchMessage(UseItemEvent, CollectingType.FlashCard, response.Target, response.Itemid);
			return true;
		}

		public void OnReq1613(RepeatedField<int> myCollects, Action<AddField> action = null)
		{
			request1613 request = new request1613();
			request.MyCollects.AddRange(myCollects);
			// the original does not pass the action on
			_pbNetMgr.SendMessage(PID1613, request, null, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1613(AddField extMessage, Stream stream)
		{
			response1613 response = response1613.Parser.ParseFrom(stream);
			Singleton<CollectingModel>.Ref().Parse(response.MyCollects);
			return true;
		}

		public void OnReq1620(int talentId, int heroId, Action<AddField> action = null)
		{
			request1620 request = new request1620();
			request.TalentId = talentId;
			request.Rolecfgid = heroId;
			_pbNetMgr.SendMessage(PID1620, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1620(AddField extMessage, Stream stream)
		{
			response1620 response = response1620.Parser.ParseFrom(stream);
			AwardController.RefreshAward(response.Cost);
			int talentId = (response.Talent != null) ? response.Talent.TalentId : 0;
			Singleton<TalentModel>.Ref().LearnTalent(talentId);
			UITools.DispatchMessage(CollectionItemActivetedEvent, CollectingType.Talent, talentId, response.Rolecfgid);
			return true;
		}

		public void OnReq1621(int talentId, int heroId, Action<AddField> action = null)
		{
			request1621 request = new request1621();
			request.TalentId = talentId;
			request.Rolecfgid = heroId;
			_pbNetMgr.SendMessage(PID1621, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1621(AddField extMessage, Stream stream)
		{
			response1621 response = response1621.Parser.ParseFrom(stream);
			int talentId = (response.Talent != null) ? response.Talent.TalentId : 0;
			Singleton<TalentModel>.Ref().UseTalent(response.Rolecfgid, talentId);
			UITools.DispatchMessage(UseItemEvent, CollectingType.Talent, response.Rolecfgid, talentId);
			return true;
		}

		public void OnReq1622(int talentId, int heroId, Action<AddField> action = null)
		{
			request1622 request = new request1622();
			request.TalentId = talentId;
			request.Rolecfgid = heroId;
			_pbNetMgr.SendMessage(PID1622, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1622(AddField extMessage, Stream stream)
		{
			response1622 response = response1622.Parser.ParseFrom(stream);
			Singleton<AwardController>.Ref().ShowCommonAward(response.Back, true, "", null);
			bool forgotten = Singleton<TalentModel>.Ref().ForgetTalent(response.Talent);
			int talentId = (response.Talent != null) ? response.Talent.TalentId : 0;
			UITools.DispatchMessage(CollectionItemRelockedEvent, CollectingType.Talent, response.Rolecfgid, talentId, forgotten);
			return true;
		}

		public bool ParseEmoji(response1121 data, out CollectingModel.EmojiIcon emojiIcon)
		{
			Cfg_Emotion_JsonData value = null;
			int emoji = data.Emoji;
			emojiIcon = Singleton<CollectingModel>.Ref().GetInUsingEmoji(emoji);
			if (emojiIcon == null)
			{
				Cfg_Emotion_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Emotion_Json.json") as Cfg_Emotion_JsonReader;
				if (reader != null && reader.DataInFile.TryGetValue(emoji, out value))
				{
					emojiIcon = new CollectingModel.EmojiIcon(emoji, value.activeItem, value.image);
				}
			}
			return PlayerModel.IsMyTeam(data.Teamid);
		}

		public void Clear()
		{
		}

		public static void ShowMyCollectingLayer()
		{
			Intent intent = new Intent(LayerType.UI_MyCollecting_Layer);
			intent.SetAction(148);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowBuyOptionsLayer(BuyOptionsModel buyOptionsModel, Action callback = null)
		{
			if (buyOptionsModel == null)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			Intent intent = new Intent(LayerType.UI_BuyOptions_Layer);
			intent.SetAction(148);
			Bundle bundle = new Bundle();
			bundle.PutObject("BuyOptionsModel", buyOptionsModel);
			bundle.PutObject("CallBack", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowBuyConfirmLayer(BuyInfoModel buyInfoModel, Action onBuyCallback = null)
		{
			if (buyInfoModel != null)
			{
				Intent intent = new Intent(LayerType.UI_BuyConfirm_Layer);
				intent.SetAction(148);
				Bundle bundle = new Bundle();
				bundle.PutObject("BuyInfoModel", buyInfoModel);
				bundle.PutObject("OnBuyCallBack", onBuyCallback);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
		}

		public static void ShowBuySomethingConfirmLayer(BuyInfoModel buyInfoModel, Action onBuyCallback = null)
		{
			if (buyInfoModel != null)
			{
				Intent intent = new Intent(LayerType.UI_BuySomethingConfirm_Layer);
				intent.SetAction(148);
				Bundle bundle = new Bundle();
				bundle.PutObject("BuyInfoModel", buyInfoModel);
				bundle.PutObject("OnBuyCallBack", onBuyCallback);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
		}

		public static void ShowAvatarLayer()
		{
			Intent intent = new Intent(LayerType.UI_Profile_Avatar_Layer);
			intent.SetAction(148);
			Bundle extras = new Bundle();
			intent.PutExtras(extras);
			LayerManager.ShowLayer(intent);
		}
	}
}

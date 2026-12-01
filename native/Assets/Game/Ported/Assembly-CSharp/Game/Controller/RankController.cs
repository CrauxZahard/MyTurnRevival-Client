// Ported from the 2.1 arm64 build (Game.Controller.RankController). All methods ported, incl. the .ctor.
using System;
using System.IO;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using Tools;

namespace Game.Controller
{
	public class RankController
	{
		private PBNetMgr mPBNetMgr;

		public const int PID3000 = 3000;

		public const string EventRefreshRank = "RankController.EventRefreshRank";

		public RankController()
		{
			mPBNetMgr = Singleton<PBNetMgr>.Ref();
			mPBNetMgr.RegMessage(PID3000, OnRsp3000);
		}

		public void OnReq3000(EnumRankType rankType, int rankId = 0, string month = "", Action<AddField> action = null)
		{
			request3000 request = new request3000();
			request.RankType = (int)rankType;
			request.RankId = rankId;
			request.Month = month;
			mPBNetMgr.SendMessage(PID3000, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp3000(AddField extMessage, Stream stream)
		{
			response3000 response = response3000.Parser.ParseFrom(stream);
			UITools.DispatchMessage(EventRefreshRank, response);
			return true;
		}

		public EnumRankType GetRankType(CardModel.BaseCard card)
		{
			switch (card.ty)
			{
			case CardModel.CardItemType.EquipCard:
				return EnumRankType.EquipRank;
			case CardModel.CardItemType.ItemCard:
				return EnumRankType.ItemRank;
			default:
				return EnumRankType.HeroRank;
			}
		}

		public EnumRankType GetRankType(MainUIModel.PVPType pvpType)
		{
			switch (pvpType)
			{
			case MainUIModel.PVPType.Normal:
				return EnumRankType.StandardRank;
			case MainUIModel.PVPType.Arena:
				return EnumRankType.PeakRank;
			case MainUIModel.PVPType.Rank:
				return EnumRankType.RankingRank;
			default:
				return EnumRankType.PvpRank;
			}
		}

		public void ShowRankLayer(int currentSelectLobby)
		{
			Intent intent = new Intent(LayerType.RankingLayer);
			intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
			intent.PutExtras(new Bundle().PutInt("curLobbyType", currentSelectLobby));
			LayerManager.ShowLayer(intent);
		}
	}
}

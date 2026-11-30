// Ported from the 2.1 arm64 build (Game.Controller.PeakController incl. .cctor, <>c, <>c__DisplayClass33_0).
// All methods ported. Revival: none.
using System;
using System.Collections.Generic;
using System.IO;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class PeakController
	{
		private PBNetMgr _pBNetMgr;

		private PeakModel _peakModel;

		public static readonly int PID1451 = 1451;

		public static readonly int PID1452 = 1452;

		public static readonly int PID1453 = 1453;

		public static readonly int PID1470 = 1470;

		public static readonly int PID1471 = 1471;

		public static readonly int PID1472 = 1472;

		public static readonly int PID1473 = 1473;

		public static readonly int PID1475 = 1475;

		public static readonly int PID1480 = 1480;

		public static readonly int PID1481 = 1481;

		public static readonly int PID1482 = 1482;

		public const string ProtRsp1451 = "Rsp1451";

		public const string ProtRsp1452 = "Rsp1452";

		public static readonly string ProtRsp1453 = "Rsp1453";

		public static readonly string ProtRsp1470 = "Rsp1470";

		public static readonly string ProtRsp1471 = "Rsp1471";

		public static readonly string ProtRsp1472 = "Rsp1472";

		public static readonly string ProtRsp1473 = "Rsp1473";

		public static readonly string ProtRsp1475 = "Rsp1475";

		public static readonly string ProtRsp1480 = "Rsp1480";

		public static readonly string ProtRsp1481 = "Rsp1481";

		public static readonly string ProtRsp1482 = "Rsp1482";

		public const string RedPointRefreshEvent = "PeakController.RedPointRefreshEvent";

		public PeakController()
		{
			_peakModel = Singleton<PeakModel>.Ref();
			_pBNetMgr = Singleton<PBNetMgr>.Ref();
			_pBNetMgr.RegMessage(PID1451, OnRsp1451);
			_pBNetMgr.RegMessage(PID1452, OnRsp1452);
			_pBNetMgr.RegMessage(PID1453, OnRsp1453);
			_pBNetMgr.RegMessage(PID1470, OnRsp1470);
			_pBNetMgr.RegMessage(PID1471, OnRsp1471);
			_pBNetMgr.RegMessage(PID1472, OnRsp1472);
			_pBNetMgr.RegMessage(PID1473, OnRsp1473);
			_pBNetMgr.RegMessage(PID1475, OnRsp1475);
			_pBNetMgr.RegMessage(PID1480, OnRsp1480);
			_pBNetMgr.RegMessage(PID1481, OnRsp1481);
			_pBNetMgr.RegMessage(PID1482, OnRsp1482);
		}

		public void OnReq1451(PeakModel.BuyType buyType, int multiple, Action<AddField> action = null)
		{
			request1451 proto = new request1451();
			proto.Type = (int)buyType;
			proto.Multiple = multiple;
			_pBNetMgr.SendMessage(PID1451, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1452(int itemId, Action<AddField> action = null)
		{
			request1452 proto = new request1452();
			proto.ItemId = itemId;
			_pBNetMgr.SendMessage(PID1452, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1453(Action<AddField> action = null)
		{
			request1453 proto = new request1453();
			_pBNetMgr.SendMessage(PID1453, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1471(int carId, int ty, Action<AddField> action = null)
		{
			request1471 proto = new request1471();
			proto.CarId = carId;
			proto.State = ty;
			_pBNetMgr.SendMessage(PID1471, proto, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1475(int carId, int skinID, Action<AddField> action = null)
		{
			request1475 proto = new request1475();
			proto.CarId = carId;
			proto.Skin = skinID;
			_pBNetMgr.SendMessage(PID1475, proto, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1481(Lineup lineup, int ty, Action<AddField> action = null)
		{
			request1481 proto = new request1481();
			proto.Linedata = lineup;
			proto.State = ty;
			_pBNetMgr.SendMessage(PID1481, proto, action, ty == 2, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1451(AddField extMessage, Stream stream)
		{
			response1451 rsp = response1451.Parser.ParseFrom(stream);
			_peakModel.NewPeak = rsp.NewPeak;
			AwardController.RefreshAward(rsp.Awards);
			UITools.DispatchMessage("Rsp1451");
			return true;
		}

		private bool OnRsp1452(AddField extMessage, Stream stream)
		{
			response1452 rsp = response1452.Parser.ParseFrom(stream);
			_peakModel.NewPeak = rsp.NewPeak;
			Singleton<AwardController>.Ref().ShowMergeAward(rsp.ItemId, rsp.Awards, true, delegate
			{
				Singleton<AwardController>.Ref().ShowCommonAward(rsp.ExtAwards, true, "", true, null);
				UITools.DispatchMessage("Rsp1452");
			});
			return true;
		}

		private bool OnRsp1453(AddField extMessage, Stream stream)
		{
			response1453 rsp = response1453.Parser.ParseFrom(stream);
			_peakModel.ParseCardPool(rsp.Cards, rsp.HeroTalents, rsp.CardLv);
			UITools.DispatchMessage(ProtRsp1453, rsp.RefreshTime);
			return true;
		}

		private bool OnRsp1470(AddField extMessage, Stream stream)
		{
			response1470 rsp = response1470.Parser.ParseFrom(stream);
			_peakModel.ParsePeakStage(rsp.Stage);
			_peakModel.ParseCardPool(rsp.Cards, rsp.HeroTalents, rsp.CardLv);
			UITools.DispatchMessage(ProtRsp1470);
			StartPeak();
			return true;
		}

		private bool OnRsp1471(AddField extMessage, Stream stream)
		{
			response1471 rsp = response1471.Parser.ParseFrom(stream);
			_peakModel.ParsePeakStage(rsp.Stage);
			_peakModel.ParseSelectSkin(rsp.SCardId, rsp.SUserId, rsp.SSkinId);
			UITools.DispatchMessage(ProtRsp1471);
			return true;
		}

		private bool OnRsp1472(AddField extMessage, Stream stream)
		{
			response1472 rsp = response1472.Parser.ParseFrom(stream);
			_peakModel.ParseSelectCard(rsp.SCardId, rsp.SUserId);
			UITools.DispatchMessage(ProtRsp1472);
			return true;
		}

		private bool OnRsp1473(AddField extMessage, Stream stream)
		{
			response1473 rsp = response1473.Parser.ParseFrom(stream);
			_peakModel.ParseTurn(rsp.UserId, rsp.TotalCd, rsp.EndTime);
			UITools.DispatchMessage(ProtRsp1473);
			return true;
		}

		private bool OnRsp1475(AddField extMessage, Stream stream)
		{
			response1475 rsp = response1475.Parser.ParseFrom(stream);
			_peakModel.ParseSelectSkin(rsp.CarId, rsp.SUserId, rsp.Skin);
			Debug.Log(string.Format("OnRsp1475: CarId={0}, SUserId={1}, Skin={2}", rsp.CarId, rsp.SUserId, rsp.Skin));
			UITools.DispatchMessage(ProtRsp1475);
			return true;
		}

		private bool OnRsp1480(AddField extMessage, Stream stream)
		{
			response1480 rsp = response1480.Parser.ParseFrom(stream);
			_peakModel.ParsePeakStage(rsp.Stage);
			_peakModel.ParseReadyUserID(rsp.UserIds, rsp.TotalCd, rsp.EndTime);
			UITools.DispatchMessage(ProtRsp1480);
			return true;
		}

		private bool OnRsp1481(AddField extMessage, Stream stream)
		{
			response1481 rsp = response1481.Parser.ParseFrom(stream);
			UITools.DispatchMessage(ProtRsp1481, rsp.UserId);
			return true;
		}

		public void OnReq1482(int userID, int cardID, int telentID, Action<AddField> action = null)
		{
			request1482 proto = new request1482();
			proto.UserId = userID;
			proto.CarId = cardID;
			proto.TelentId = telentID;
			_pBNetMgr.SendMessage(PID1482, proto, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1482(AddField extMessage, Stream stream)
		{
			response1482 rsp = response1482.Parser.ParseFrom(stream);
			Debug.LogWarning(string.Format("OnRsp1482 UserId:{0}, CarId:{1},TelentId:{2},", rsp.UserId, rsp.CarId, rsp.TelentId));
			UITools.DispatchMessage(ProtRsp1482, rsp.UserId, rsp.CarId, rsp.TelentId);
			return true;
		}

		public void ClearForCardRecycle<T>(Transform[] trans) where T : RecycleAsset
		{
			for (int i = 0; i < trans.Length; i++)
			{
				// PORT?: rgctx call on each Transform; assumed GetComponent<T>()
				T component = trans[i].GetComponent<T>();
				if (component != null)
				{
					component.DoRecycle();
				}
			}
		}

		public void ShowPeakMainLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.Ux_PVP_Match_Prefab), true);
			Intent intent = new Intent(LayerType.UI_Lobby_Peak_MainLayer_Prefab);
			intent.SetAction(0x2402);
			LayerManager.ShowLayer(intent);
		}

		public void ShowPeakCardPoolLayer()
		{
			Intent intent = new Intent(LayerType.UI_Lobby_Peak_CardPool_Prefab);
			intent.SetAction(0x14);
			LayerManager.ShowLayer(intent);
		}

		public void ShowPeakBuyLayer()
		{
			int diamondPrice = 0;
			string title = LanguageMgr.LanguageUI("ui_lobby_peak_2");
			string msg = LanguageMgr.LanguageUI("ui_lobby_peak_3");
			int goldPrice;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("duelModeGoldTicketPrice").value, out goldPrice);
			int.TryParse(LoadConfigMgr.GetGlobalConfig("duelModeDiamondTicketPrice").value, out diamondPrice);
			Intent intent = new Intent(LayerType.UI_Lobby_Peak_Buy2_Dialog_Prefab);
			intent.SetAction(0x94);
			Bundle bundle = new Bundle();
			bundle.PutString("KeyTitle", title);
			bundle.PutString("KeyMsg", msg);
			bundle.PutInt("KeyValue1", goldPrice);
			bundle.PutInt("KeyValue2", diamondPrice);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private bool CheckInPeakMainLayer()
		{
			Intent curLayerIntent = LayerManager.GetCurLayerIntent();
			if (LayerType.UI_Lobby_Peak_MainLayer_Prefab.Name.Equals(curLayerIntent.LayerType.Name))
			{
				return true;
			}
			if (LayerType.Ux_PVP_Match_Prefab.Name.Equals(curLayerIntent.LayerType.Name))
			{
				return true;
			}
			if (Singleton<FriendController>.Ref().chooseBattleType == 11 || Singleton<FriendController>.Ref().chooseBattleType == 16 || Singleton<FriendController>.Ref().chooseBattleType == 14)
			{
				return true;
			}
			return Singleton<FriendController>.Ref().chooseBattleType == 17;
		}

		private void StartPeak()
		{
			if (CheckInPeakMainLayer())
			{
				ShowPeakMainLayer();
			}
		}

		private void StarFriendArenaVs()
		{
			ShowPeakMainLayer();
		}

		public bool StartPeakByReconnect()
		{
			if (_peakModel.peakStageObj.peakStage != null)
			{
				ShowPeakMainLayer();
				return true;
			}
			return false;
		}

		public void RotationStarButtonFunc()
		{
			NewPeak newPeak = Singleton<PeakModel>.Ref().NewPeak;
			if (newPeak == null)
			{
				return;
			}
			if (newPeak.CurrState == 1 || newPeak.CurrState == 0)
			{
				Singleton<PeakController>.Ref().ShowPeakBuyLayer();
			}
			else if (newPeak.CurrState == 3)
			{
				ShowSelectAward();
			}
			else
			{
				Singleton<NewArenaController>.Ref().OnReq1443(NewArenaModel.MatchType.BeginMatch, BattleType.Peak);
			}
		}

		public void ShowSelectAward()
		{
			int selectAward = Singleton<PeakModel>.Ref().GetSelectAward();
			if (selectAward == -1)
			{
				Singleton<PeakController>.Ref().OnReq1452(0);
				return;
			}
			Cfg_SelectAward_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SelectAward_Json.json") as Cfg_SelectAward_JsonReader;
			List<Cfg_SelectAward_JsonData> selectAwards = reader.GetSelectAwards(selectAward);
			if (selectAwards != null && selectAwards.Count >= 1)
			{
				UISelectAwardLayer.ResItemNum = selectAwards[0].itemNum;
			}
			RepeatedField<ItemRecord> items = Singleton<AchieveTaskModel>.Ref().GetMultiSelectAwardItems(selectAward);
			if (items == null)
			{
				return;
			}
			if (items.Count < 5)
			{
				AwardController.ShowSelectItemLayer(items, delegate(int itemId)
				{
					Singleton<PeakController>.Ref().OnReq1452(itemId);
				}, "", true);
			}
			else
			{
				AwardController.ShowSelectAwardLayer(0, items, null, delegate(int itemId)
				{
					Singleton<PeakController>.Ref().OnReq1452(itemId);
				}, "", true, true);
			}
		}

		public static bool IsRandomCardPool()
		{
			int result = 0;
			string value = LoadConfigMgr.GetGlobalConfig("duelModeDailyPlay").value;
			if (string.IsNullOrEmpty(value))
			{
				return false;
			}
			string[] array = value.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out result);
				if ((int)TimeTools.GetCurWeek() == result - 1)
				{
					return true;
				}
			}
			return false;
		}

		public static bool CheckIsArenaVs()
		{
			if (Singleton<FriendController>.Ref().chooseBattleType == 11)
			{
				return true;
			}
			return Singleton<FriendController>.Ref().chooseBattleType == 14;
		}
	}
}

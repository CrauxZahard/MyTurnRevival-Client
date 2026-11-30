// Ported from the 2.1 arm64 build (Game.Controller.NewArenaController incl. <>c, <>c__DisplayClass44_0, <>c__DisplayClass56_0).
// All methods ported. Revival: none (SDK calls kept where the original makes them unconditionally; SDKManager/SDKFeiyu
// are no-ops in the revival build).
using System;
using System.Collections.Generic;
using System.IO;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.SDK;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class NewArenaController
	{
		private PBNetMgr mPBNetMgr;

		public const int PID1441 = 1441;

		public const int PID1442 = 1442;

		public const int PID1443 = 1443;

		public const int PID1444 = 1444;

		public const int PID1445 = 1445;

		public const int PID1446 = 1446;

		public const int PID1447 = 1447;

		public const int PID1448 = 1448;

		public const int PID1449 = 1449;

		public const int PID1450 = 1450;

		public const string ProtRsp1441 = "Rsp1441";

		public const string ProtRsp1442 = "Rsp1442";

		public const string ProtRsp1443 = "Rsp1443";

		public const string ProtRsp1444 = "Rsp1444";

		public const string ProtRsp1445 = "Rsp1445";

		public const string ProtRsp1446 = "Rsp1446";

		public const string ProtRsp1447 = "Rsp1447";

		public const string ProtRsp1448 = "Rsp1448";

		public const string ProtRsp1449 = "Rsp1449";

		public const string ProtRsp1450 = "Rsp1450";

		public const string EnterTaskLayerEvent = "EnterTaskLayerEvent";

		public const string ChangeLobbyMainLayerBg = "NewArenaController.ChangeLobbyMainLayerBg";

		private List<int> TotalVictoryRounds = new List<int>();

		public NewArenaController()
		{
			mPBNetMgr = Singleton<PBNetMgr>.Ref();
			mPBNetMgr.RegMessage(PID1441, OnRsp1441);
			mPBNetMgr.RegMessage(PID1442, OnRsp1442);
			mPBNetMgr.RegMessage(PID1443, OnRsp1443);
			mPBNetMgr.RegMessage(PID1444, OnRsp1444);
			mPBNetMgr.RegMessage(PID1446, OnRsp1446);
			mPBNetMgr.RegMessage(PID1447, OnRsp1447);
			mPBNetMgr.RegMessage(PID1448, OnRsq1448);
			mPBNetMgr.RegMessage(PID1449, OnRsq1449);
			mPBNetMgr.RegMessage(PID1450, OnRsq1450);
		}

		private bool OnRsp1441(AddField extMessage, Stream stream)
		{
			response1441 response = response1441.Parser.ParseFrom(stream);
			Singleton<NewArenaModel>.Ref().ParseNewArena(response.NewArena);
			Singleton<NewArenaModel>.Ref().ParseRanking(response.Rank);
			Singleton<NewArenaModel>.Ref().ParseStandard(response.Standard);
			if (response.NewPeak != null || response.Rank != null)
			{
				Singleton<PeakModel>.Ref().NewPeak = response.NewPeak;
			}
			UITools.DispatchMessage(ProtRsp1441);
			UpdateRoleLevel();
			return true;
		}

		public void OnReq1442(string month, int battleType, Action<AddField> action = null)
		{
			request1442 request = new request1442();
			request.Month = month;
			request.BattleType = battleType;
			mPBNetMgr.SendMessage(PID1442, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1442(AddField extMessage, Stream stream)
		{
			response1442 response = response1442.Parser.ParseFrom(stream);
			Singleton<NewArenaModel>.Ref().ParseNewArenaRank(response);
			UITools.DispatchMessage(ProtRsp1442);
			return true;
		}

		public void OnReq1443(NewArenaModel.MatchType matchType, Action<AddField> action = null)
		{
			OnReq1443(matchType, BattleType.Training, action);
		}

		public void OnReq1443(NewArenaModel.MatchType matchType, BattleType battleType, Action<AddField> action = null)
		{
			request1443 request = new request1443();
			request.Itype = (int)matchType;
			request.BattleType = (int)battleType;
			mPBNetMgr.SendMessage(PID1443, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1443(AddField extMessage, Stream stream)
		{
			response1443 response = response1443.Parser.ParseFrom(stream);
			Debug.LogWarning(string.Format("OnRsp1443 Itype:{0}, BattleType:{1}, HaveBattle:{2}", response.Itype, response.BattleType, response.HaveBattle));
			UITools.DispatchMessage("MainUIController.OnMatchingEvent", response.Itype, response.BattleType, response.HaveBattle);
			return true;
		}

		public void OnReq1446(NewArenaModel.AreanRewardType areanRewardType, int star, Action<AddField> action = null)
		{
			Singleton<NewArenaModel>.Ref().starNumOfArenaReward = star;
			Singleton<NewArenaModel>.Ref().saveArenaRewardType = areanRewardType;
			request1446 request = new request1446();
			request.Module = (int)areanRewardType;
			request.Param = star;
			mPBNetMgr.SendMessage(PID1446, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1446(AddField extMessage, Stream stream)
		{
			response1446 response = response1446.Parser.ParseFrom(stream);
			Singleton<NewArenaModel>.Ref().ParseNewArena(response.NewArena);
			Singleton<NewArenaModel>.Ref().ParseRanking(response.Rank);
			if (response.Module != 2)
			{
				switch (response.RewardType)
				{
				case 1:
					ShowAward(response.Awards);
					UITools.DispatchMessage(ProtRsp1446, response.Awards);
					break;
				case 2:
					AwardController.ShowSelectAwardLayer(0, response.Items, () =>
					{
						UITools.DispatchMessage(ProtRsp1446, (object[])null);
					}, (int id) =>
					{
						OnReq1447(Singleton<NewArenaModel>.Ref().saveArenaRewardType, Singleton<NewArenaModel>.Ref().starNumOfArenaReward, id, Constant.EnumAnimType.Merge);
					}, "", true, true);
					break;
				case 3:
					AwardController.ShowSelectItemLayer(response.Items, (int id) =>
					{
						OnReq1447(Singleton<NewArenaModel>.Ref().saveArenaRewardType, Singleton<NewArenaModel>.Ref().starNumOfArenaReward, id, Constant.EnumAnimType.None);
					}, "", true);
					break;
				case 4:
					UITools.DispatchMessage("MainUIController.OnUnLockFuncEvent", response.Unlock);
					UITools.DispatchMessage(ProtRsp1446);
					SDKManager.AddSDKEvents("reportUnlockTask", response.Unlock, "");
					break;
				}
			}
			UpdateRoleLevel();
			return true;
		}

		private void ShowAward(RepeatedField<CAwardMsg> awards)
		{
			if (awards == null)
			{
				return;
			}
			if (awards.Count < 2)
			{
				CAwardMsg award = awards[0];
				if (award.RealAward.Bagitem != null && (award.RealAward.Bagitem.Itemid == 120600 || award.RealAward.Bagitem.Itemid == 120601 || award.RealAward.Bagitem.Itemid == 120607))
				{
					AwardController.RefreshAwardNotDispatchMessage(awards);
					Singleton<ResourceAnimController>.Ref().Play(award, () =>
					{
					});
					return;
				}
			}
			Singleton<AwardController>.Ref().ShowCommonAward(awards, true, "", true, null);
		}

		public void OnReq1447(NewArenaModel.AreanRewardType areanRewardType, int star, int itemID = 0, Constant.EnumAnimType animType = Constant.EnumAnimType.None, Action<AddField> action = null)
		{
			request1447 request = new request1447();
			request.Module = (int)areanRewardType;
			request.Param = star;
			request.SItemId = itemID;
			request.AnimType = (int)animType;
			mPBNetMgr.SendMessage(PID1447, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1447(AddField extMessage, Stream stream)
		{
			NewArenaModel.StarReward availableStarReward = Singleton<NewArenaModel>.Ref().newArena.GetAvailableStarReward();
			int awardId = (availableStarReward != null && availableStarReward.cfg != null) ? availableStarReward.cfg.commonAward : 0;
			response1447 response = response1447.Parser.ParseFrom(stream);
			Singleton<NewArenaModel>.Ref().ParseNewArena(response.NewArena);
			Singleton<NewArenaModel>.Ref().ParseRanking(response.Rank);
			RepeatedField<AwardResult> showAwards = response.ShowAwards;
			RepeatedField<AwardResult> secondAwards = response.SecondAwards;
			RepeatedField<CAwardMsg> awards = response.Awards;
			int itemId = response.ItemId;
			Singleton<AwardController>.Ref().ShowSegmentedAwards(awardId, itemId, showAwards, secondAwards, awards, () =>
			{
				UITools.DispatchMessage(ProtRsp1447);
			});
			UpdateRoleLevel();
			return true;
		}

		public void OnReq1448(int type, Action<AddField> action = null)
		{
			Singleton<NewArenaModel>.Ref().receiveSeasonWard = true;
			request1448 request = new request1448();
			request.Type = type;
			mPBNetMgr.SendMessage(PID1448, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsq1448(AddField extMessage, Stream stream)
		{
			return true;
		}

		public void OnReq1449(int type, int battleType, int id = 0, Action<AddField> action = null)
		{
			Debug.LogWarning(string.Format("OnReq1449 type:{0}, battleType:{1}, id:{2}", type, battleType, id));
			request1449 request = new request1449();
			request.Module = type;
			request.BattleType = battleType;
			request.Id = id;
			mPBNetMgr.SendMessage(PID1449, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsq1449(AddField extMessage, Stream stream)
		{
			response1449 response = response1449.Parser.ParseFrom(stream);
			if (response != null)
			{
				if (response.BattleType == 7)
				{
					Singleton<NewArenaModel>.Ref().ParseRanking(response.Ranking);
				}
				else if (response.BattleType == 5)
				{
					// Original passes response.Ranking (not Standard) here too.
					Singleton<NewArenaModel>.Ref().ParseStandard(response.Ranking);
				}
				else if (response.BattleType == 6)
				{
					Singleton<PeakModel>.Ref().NewPeak = response.NewPeak;
				}
				Singleton<AwardController>.Ref().ShowCommonAward(response.Awards, true, "", true, null);
				UITools.DispatchMessage(ProtRsp1449);
			}
			return true;
		}

		private bool OnRsq1450(AddField extMessage, Stream stream)
		{
			response1450 response = response1450.Parser.ParseFrom(stream);
			if (response != null)
			{
				if (Singleton<NewArenaModel>.Ref().ranking != null)
				{
					Singleton<NewArenaModel>.Ref().ranking.FreeTimes = response.FreeTimes;
					Singleton<NewArenaModel>.Ref().ranking.TotalTimes = response.TotalTimes;
				}
				UITools.DispatchMessage(ProtRsp1450);
			}
			return true;
		}

		private bool OnRsp1444(AddField extMessage, Stream stream)
		{
			response1444 response = response1444.Parser.ParseFrom(stream);
			Debug.LogWarning(string.Format("OnRsp1444 : {0}", response.BattleResult));
			if (response.BattleType == 5)
			{
				response.Standard = response.Ranking;
			}
			PvpSceneModel pvpSceneModel = Singleton<PvpSceneModel>.Ref();
			pvpSceneModel.ParseBattleShowLog(response.Showlogs);
			pvpSceneModel.battleStatus = (response.BattleResult == 1) ? BattleStatus.GameWin : BattleStatus.GameLose;
			pvpSceneModel.SetBattleResult(response.BattleResult == 1, response.EndType == 2, (BattleType)response.BattleType, null);
			pvpSceneModel.SetBattleGameResult(response.Result, response.DifficultUpStars);
			FightController.BattleResult();
			Debug.LogWarning("OnRsp1444:" + response.Result.ToString());
			if (Singleton<PvpSceneModel>.Ref().IsWatch || Singleton<PvpSceneModel>.Ref().IsTv)
			{
				return true;
			}
			if (response.Lineup != null)
			{
				TeamLineupModel.TeamLineup teamLineup =Singleton<TeamLineupModel>.Ref().ParseTeamLineup(response.Lineup);
				Singleton<TeamLineupModel>.Ref().UpdateTeamLineup(teamLineup);
			}
			Singleton<CardModel>.Ref().ParseCardInfo(response.Cards);
			if (response.Active != null)
			{
				Singleton<ActiveTaskModel>.Ref().ParseActive(response.Active);
			}
			AwardController.RefreshAward(response.Awards);
			ParseBattleInfo(response);
			if (response.Cheese != null)
			{
				Singleton<PlayerModel>.Ref().ParseCheese(response.Cheese);
			}
			Singleton<CardModel>.Ref().InitUnActiveCardItem();
			UITools.DispatchMessage("RoleEvent.BattleEndEvent");
			Singleton<NewArenaModel>.Ref().SetContinuousField(response.BattleResult == 1, (BattleType)response.BattleType);
			if (response.NewArena != null && response.Standard != null && response.NewPeak != null && response.Ranking != null)
			{
				int winBattleCount = response.NewArena.WinBattleCount;
				int standardWins = response.Standard.WinBattleCount;
				int accWins = response.NewPeak.AccWins;
				IsAddEventTotalVictoryRound(standardWins + winBattleCount + accWins + response.Ranking.WinBattleCount);
			}
			return true;
		}

		private static void ParseBattleInfo(response1444 response)
		{
			switch (response.BattleType)
			{
			case 7:
				if (response.Ranking.Rank >= 1)
				{
					Singleton<NewArenaModel>.Ref().SaveLastRankScore(Singleton<NewArenaModel>.Ref().ranking.Score);
					Singleton<NewArenaModel>.Ref().ParseRanking(response.Ranking);
					Singleton<NewArenaModel>.Ref().SaveLables(response.Lables);
				}
				break;
			case 6:
				Singleton<PeakModel>.Ref().NewPeak = response.NewPeak;
				break;
			case 5:
				if (response.Standard.Rank >= 1)
				{
					Singleton<NewArenaModel>.Ref().SaveLastStandardScore(Singleton<NewArenaModel>.Ref().standard.Score);
					Singleton<NewArenaModel>.Ref().ParseStandard(response.Standard);
					Singleton<NewArenaModel>.Ref().SaveLables(response.Lables);
				}
				break;
			}
			Singleton<NewArenaModel>.Ref().ParseNewArena(response.NewArena);
			UpdateRoleLevel();
			UITools.DispatchMessage("UILobbyMainLayer.StarRewardRedPointEvent", response.NewArena);
		}

		public static void UpdateRoleLevel()
		{
			NewArenaModel.NewArena newArena = Singleton<NewArenaModel>.Ref().newArena;
			if (newArena != null && newArena.lastStarLv != newArena.starLv)
			{
				// SDK (no-op in the revival build: SDKFeiyu.EventRoleLevel is empty, AddSDKEvents only logs analytics).
				SDKManager.GetInstance().EventRoleLevel(newArena.lastStarLv, newArena.starLv);
				SDKManager.AddSDKEvents("reportStarlevel", newArena.starLv, "");
				SDKManager.AddSDKEvents("reportStarUpGrade", 0f, "");
			}
		}

		private void IsAddEventTotalVictoryRound(int totalVicNum)
		{
			int result = 0;
			if (TotalVictoryRounds.Count == 0)
			{
				string[] array = LoadConfigMgr.GetGlobalConfig("totalVictoryRound").value.Split(';');
				result = 0;
				for (int i = 0; i < array.Length; i++)
				{
					int.TryParse(array[i], out result);
					TotalVictoryRounds.Add(result);
				}
			}
			if (TotalVictoryRounds.Find((int x) => x == totalVicNum) != 0)
			{
				SDKManager.AddSDKEvents("reportVictoryTotal", totalVicNum, "");
			}
		}

		public void ShowNewArenaStarRewardLayer()
		{
			Intent intent = new Intent(LayerType.UI_Lobby_NewArena_StarRewardLayer_Prefab);
			intent.SetAction(1026);
			LayerManager.ShowLayer(intent);
		}

		public void ShowNewArenaNormalRankLayer()
		{
			Intent intent = new Intent(LayerType.UI_Lobby_NewArena_NormalRank_Prefab);
			intent.SetAction(148);
			LayerManager.ShowLayer(intent);
		}

		public void ShowNewArenaGameResuleLayer()
		{
			Intent intent = new Intent(LayerType.UI_Battle_Star_Prefab);
			intent.SetAction(18);
			LayerManager.ShowLayer(intent);
		}

		public void ShowPVPMatchLayer(int battleType)
		{
			Intent intent = new Intent(LayerType.Ux_PVP_Match_Prefab);
			intent.SetAction(9290);
			Bundle bundle = new Bundle().PutInt("battleType", battleType);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowMainUIMatchInfoUI(MatchLevelInfo matchInfo)
		{
			Bundle bundle = new Bundle();
			bundle.PutInt("BattleType", 7);
			bundle.PutObject("RankData", Singleton<NewArenaModel>.Ref().ranking);
			matchInfo.OnEnter(bundle);
		}

		public void ShowMainUIMatchInfoStandardUI(MatchLevelInfo matchInfo)
		{
			Bundle bundle = new Bundle();
			bundle.PutInt("BattleType", 5);
			bundle.PutObject("RankData", Singleton<NewArenaModel>.Ref().standard);
			matchInfo.OnEnter(bundle);
		}

		public void OnChangeMainBackground(string path)
		{
			UITools.DispatchMessage(ChangeLobbyMainLayerBg, path);
		}

		public bool CheckHaveDuelReward()
		{
			List<NewArenaModel.DuelReward> duelRewards = Singleton<NewArenaModel>.Ref().DuelRewards;
			if (duelRewards == null)
			{
				return false;
			}
			return duelRewards.Exists((NewArenaModel.DuelReward s) => s.status == NewArenaModel.RewardStatus.Available);
		}

		public bool CheckHaveStandardReward()
		{
			List<NewArenaModel.DuelReward> standardRewards = Singleton<NewArenaModel>.Ref().StandardRewards;
			if (standardRewards == null)
			{
				return false;
			}
			return standardRewards.Exists((NewArenaModel.DuelReward s) => s.status == NewArenaModel.RewardStatus.Available);
		}

		public List<NewArenaModel.DuelReward> ParseDuelRewards(List<NewArenaModel.DuelReward> duelRewards, Ranking ranking, BattleType battleType)
		{
			if (RefreshDuelRewards(duelRewards, ranking) != null)
			{
				return duelRewards;
			}
			Singleton<CfgMgr>.Ref().GetFile("Cfg_DuelModeRankReward_Json.json");
			Cfg_Rank_JsonReader cfg_Rank_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Rank_Json.json") as Cfg_Rank_JsonReader;
			CfgFileBase file = Singleton<CfgMgr>.Ref().GetFile("Cfg_RankReward_Json.json");
			int curMonth = TimeTools.GetCurMonth();
			List<Cfg_RankReward_JsonData> rankRewardListFromMonth = (file as Cfg_RankReward_JsonReader).GetRankRewardListFromMonth(curMonth, (int)battleType);
			foreach (Cfg_RankReward_JsonData item in rankRewardListFromMonth)
			{
				Cfg_Rank_JsonData value = null;
				cfg_Rank_JsonReader.DataInFile.TryGetValue(item.rankId, out value);
				NewArenaModel.DuelReward duelReward = new NewArenaModel.DuelReward();
				duelReward.id = item.id;
				duelReward.rank = value.rank;
				duelReward.name = value.rankName;
				duelReward.icon = value.rankIconBig;
				CreateDuelRewardItemList(item.award, duelReward.duelRewardItems);
				duelRewards.Add(duelReward);
				RefreshRewardStatus(duelReward, ranking);
			}
			return duelRewards;
		}

		private List<NewArenaModel.DuelReward> RefreshDuelRewards(List<NewArenaModel.DuelReward> duelRewards, Ranking ranking)
		{
			if (duelRewards == null)
			{
				return null;
			}
			if (duelRewards.Count < 1)
			{
				return null;
			}
			foreach (NewArenaModel.DuelReward duelReward in duelRewards)
			{
				RefreshRewardStatus(duelReward, ranking);
			}
			return duelRewards;
		}

		private void RefreshRewardStatus(NewArenaModel.DuelReward duelReward, Ranking ranking)
		{
			if (ranking == null || ranking.SeasonRewards == null)
			{
				return;
			}
			if (ranking.SeasonRewards.Find((ItemRecord s) => s.Index == duelReward.id) != null)
			{
				duelReward.status = NewArenaModel.RewardStatus.Received;
				return;
			}
			MatchLevelModel.RankData rankDataFromPoint = Singleton<MatchLevelModel>.Ref().GetRankDataFromPoint(ranking.MaxScore, 7);
			if (rankDataFromPoint != null && rankDataFromPoint.cfgData.rank >= duelReward.rank)
			{
				duelReward.status = NewArenaModel.RewardStatus.Available;
			}
			else
			{
				duelReward.status = NewArenaModel.RewardStatus.UnAvailable;
			}
		}

		private void CreateDuelRewardItemList(int awardID, List<NewArenaModel.DuelRewardItem> duelRewardItems)
		{
			duelRewardItems.Clear();
			Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(awardID);
			NewArenaModel.DuelRewardItem duelRewardItem = CreateDuelRewardItem(config.itemId1, config.itemNum1);
			if (duelRewardItem != null)
			{
				duelRewardItems.Add(duelRewardItem);
			}
			duelRewardItem = CreateDuelRewardItem(config.itemId2, config.itemNum2);
			if (duelRewardItem != null)
			{
				duelRewardItems.Add(duelRewardItem);
			}
			duelRewardItem = CreateDuelRewardItem(config.itemId3, config.itemNum3);
			if (duelRewardItem != null)
			{
				duelRewardItems.Add(duelRewardItem);
			}
			duelRewardItem = CreateDuelRewardItem(config.itemId4, config.itemNum4);
			if (duelRewardItem != null)
			{
				duelRewardItems.Add(duelRewardItem);
			}
			duelRewardItem = CreateDuelRewardItem(config.itemId5, config.itemNum5);
			if (duelRewardItem != null)
			{
				duelRewardItems.Add(duelRewardItem);
			}
		}

		private NewArenaModel.DuelRewardItem CreateDuelRewardItem(int itemId, int num)
		{
			if (itemId < 1)
			{
				return null;
			}
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemId);
			NewArenaModel.DuelRewardItem duelRewardItem = new NewArenaModel.DuelRewardItem();
			duelRewardItem.icon = config.icon;
			duelRewardItem.num = num;
			duelRewardItem.id = config.itemId;
			return duelRewardItem;
		}

		public bool CheckFightCount()
		{
			Ranking ranking = Singleton<NewArenaModel>.Ref().ranking;
			if (ranking != null)
			{
				return ranking.FreeTimes > 0;
			}
			return false;
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Controller.MainUIController). All methods ported.
using System;
using Game.Model;
using Game.Model.PVP;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class MainUIController
	{
		public const string RefreshTaskEvent = "MainUIController.RefreshTaskEvent";

		public const string RefreshWarOrderEvent = "MainUIController.RefreshWarOrderEvent";

		public const string RefreshNormalLobbyDataEvent = "MainUIController.RefreshNormalLobbyDataEvent";

		public const string OnMatchingEvent = "MainUIController.OnMatchingEvent";

		public const string OnSelectLobbyTypeEvent = "MainUIController.OnSelectLobbyTypeEvent";

		public const string OnUnLockFuncEvent = "MainUIController.OnUnLockFuncEvent";

		public const string OnResetTaskProgressEvent = "MainUIController.OnResetTaskProgressEvent";

		public const string OnRefrshMainUIRedPointEvent = "MainUIController.OnRefrshMainUIRedPointEvent";

		public const string OnCreateMainUIRedPointEvent = "MainUIController.OnCreateMainUIRedPointEvent";

		public void OnShowGotoMarketDialog(Action gotoAction, Action callback)
		{
			Intent intent = new Intent(LayerType.ScoreInMarketLayer);
			intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
			Bundle bundle = new Bundle();
			bundle.PutObject<Action>("CloseAction", callback);
			bundle.PutObject<Action>("GotoMarketAction", gotoAction);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void OnShowShopLayer()
		{
			Intent intent = new Intent(LayerType.ShopLayer);
			intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_BG_NONE | Intent.ACTION_MASK_ALL);
			LayerManager.ShowLayer(intent);
		}

		public void OnShowCardPool(int drawShopId = 0)
		{
			Intent intent = new Intent(LayerType.DrawCardLayer);
			intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_BG_NONE | Intent.ACTION_MASK_ALL);
			Bundle bundle = new Bundle();
			bundle.PutInt("ScrollToCurrencyItemIDKey", drawShopId);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void OnShowCollect()
		{
			Intent intent = new Intent(LayerType.CardLayer);
			intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_BG_NONE | Intent.ACTION_MASK_ALL | Intent.ACTION_USE_ACTIVE);
			LayerManager.ShowLayer(intent);
		}

		public void OnShowSelectLobbyDialog()
		{
			Intent intent = new Intent(LayerType.UI_MainLobbyType_Dialog_Prefab);
			intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_BG_NONE | Intent.ACTION_MASK_ALL);
			LayerManager.ShowLayer(intent);
		}

		public void ShowMainUILayout()
		{
			Intent intent = new Intent(LayerType.UI_Lobby_Main_Prefab);
			intent.SetAction(Intent.ACTION_MASK_ALL | Intent.ACTION_ROOT_LAYER);
			LayerManager.ShowLayer(intent);
		}

		public void OnShowLobbyTips(MainUIModel.PVPType curTabType)
		{
			string[] tips = Singleton<MainUIModel>.Ref().GetTipsFromLobbyType(curTabType);
			if (tips != null && tips.Length >= 2)
			{
				UITools.ShowScrollDialog(tips[0], tips[1], null, "");
			}
		}

		public void OnEnterGameScene()
		{
			MainUIModel.PVPType curLobbyType = Singleton<MainUIModel>.Ref().CurrentSelectLobby;
			Debug.LogWarning(string.Format("OnEnterGameScene curLobbyType:{0}", curLobbyType));
			switch (curLobbyType)
			{
			case MainUIModel.PVPType.Normal:
				OnEnterTeamLineupChoose();
				Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.StandardModeMatch);
				break;
			case MainUIModel.PVPType.Rank:
				Singleton<NewArenaController>.Ref().OnReq1443(NewArenaModel.MatchType.BeginMatch, BattleType.Ranking);
				Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.RankMatch);
				break;
			case MainUIModel.PVPType.Arena:
				Singleton<PeakController>.Ref().RotationStarButtonFunc();
				Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.ArenaMatch);
				break;
			}
		}

		public void OnEnterTeamLineupChoose()
		{
			MainUIModel.PVPType curLobbyType = Singleton<MainUIModel>.Ref().CurrentSelectLobby;
			BattleType battleType = Singleton<MainUIModel>.Ref().GetBattleTypeFromLobbyType(curLobbyType);
			if (battleType != BattleType.None)
			{
				Singleton<TeamLineupController>.Ref().ShowTeamLineupChooseDialog((TeamLineupModel.TeamLineupChooseType)(curLobbyType != MainUIModel.PVPType.Normal ? 1 : 0), delegate
				{
					Singleton<NewArenaController>.Ref().OnReq1443(NewArenaModel.MatchType.BeginMatch, battleType);
				}, OnViewWillDismiss, "");
			}
		}

		private void OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(1206);
			LayerManager.CloseLayerJustName(new Intent(LayerType.TeamLineupChooseDialog), true);
		}

		public void ShowMainUILayout(MainUIModel.PVPType curLobbyType)
		{
			UITools.DispatchMessage("MainUIController.OnSelectLobbyTypeEvent", (int)curLobbyType);
		}

		public void ShowLobbyUI(MatchLevelInfo standard, MatchLevelInfo matchInfo)
		{
			MainUIModel.PVPType curLobbyType = Singleton<MainUIModel>.Ref().CurrentSelectLobby;
			if (curLobbyType == MainUIModel.PVPType.Rank)
			{
				ShowPeak(matchInfo);
			}
			else if (curLobbyType == MainUIModel.PVPType.Normal)
			{
				ShowStandard(standard);
			}
		}

		public void ShowStandard(MatchLevelInfo matchInfo)
		{
			if (matchInfo != null)
			{
				Singleton<NewArenaController>.Ref().ShowMainUIMatchInfoStandardUI(matchInfo);
			}
		}

		public void ShowPeak(MatchLevelInfo matchInfo)
		{
			if (matchInfo != null)
			{
				Singleton<NewArenaController>.Ref().ShowMainUIMatchInfoUI(matchInfo);
			}
		}
	}
}

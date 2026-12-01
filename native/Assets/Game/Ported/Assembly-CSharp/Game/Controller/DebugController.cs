// Ported from the 2.1 arm64 build (Game.Controller.DebugController). All methods ported (incl. <>c lambdas).
using System;
using Game.Manager;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class DebugController
	{
		public const string ShowFPSChange = "ShowFPSChange";

		public const string ShowCardChange = "ShowCardChange";

		public const string ShowBattleUIChange = "ShowBattleUIChange";

		public void ShowFightLog()
		{
			Intent intent = new Intent(LayerType.FightLogLayer);
			intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_BG_GRAY);
			intent.PutExtras(new Bundle());
			LayerManager.ShowLayer(intent);
		}

		public void OnClickWin()
		{
			if (!SysPlatform.IsDebug() || Singleton<PvpCardController>.Ref().CheckGameFinish())
			{
				return;
			}
			UITools.ShowConfirm(LanguageMgr.LanguageUI("ui_battle_5"), delegate
			{
				AudioMgr.StopEffect();
				Singleton<PvpSceneController>.Ref().OnReq1113(2, null);
			}, null, null, "");
		}

		public void OnClickExitWatch()
		{
			UITools.ShowConfirm(LanguageMgr.LanguageUI("ui_battle_6"), delegate
			{
				Singleton<PvpSceneController>.Ref().Req1130(Singleton<PvpSceneModel>.Ref().WatcherUserID, 2, delegate(AddField addField)
				{
					Singleton<PvpSceneController>.Ref().ExitFight();
					GameSceneManager.Instance.EnterHomeScene(true);
				});
			}, null, null, "");
		}

		public void OnClickExit()
		{
			string msg = LanguageMgr.LanguageUI("ui_battle_7");
			string buttonText = LanguageMgr.LanguageUI("UI_Common_Alert_Dialog_Prefab_2");
			UITools.ShowConfirm("", msg, buttonText, delegate
			{
				Singleton<CollectingController>.Ref().Req1121(0);
				BattleResult battleResult = Singleton<PvpSceneModel>.Ref().battleResult;
				if (!battleResult.HasResult || battleResult.IsShowResultImmd)
				{
					Singleton<PvpSceneController>.Ref().OnReq1113(1, null);
				}
				else
				{
					Debug.LogWarning("OnClickExit ShowEnd....................");
					battleResult.ShowEnd();
				}
			}, null, null, "");
		}

		public void OnExitTrialMode()
		{
			UITools.ShowConfirm(LanguageMgr.LanguageUI("ui_battle_41"), delegate
			{
				Singleton<PvpSceneController>.Ref().OnReq1113(1, null);
			}, null, null, "");
		}

		public void DispatchShowFPS()
		{
			UITools.DispatchMessage("ShowFPSChange", Array.Empty<object>());
		}

		public void DispatchShowBattleUIChange()
		{
			UITools.DispatchMessage("ShowBattleUIChange", Array.Empty<object>());
		}
	}
}

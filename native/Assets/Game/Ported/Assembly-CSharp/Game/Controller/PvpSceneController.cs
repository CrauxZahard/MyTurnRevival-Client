// Ported from the 2.1 arm64 build (Game.Controller.PvpSceneController incl. <>c, <>c__DisplayClass69_0, <>c__DisplayClass73_0
// and the <ProcressEvent1111>b__37_0 lambda). All methods ported.
// Revival: ShowPvpControlUILayer reports the battle screen to the server (request1605 ty 100), see there.
using System;
using System.Collections.Generic;
using System.IO;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Google.Protobuf.WellKnownTypes;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class PvpSceneController
	{
		private const int PID1111 = 1111;

		private const int PID1112 = 1112;

		private const int PID1113 = 1113;

		private const int PID1114 = 1114;

		private const int PID1117 = 1117;

		private const int PID1118 = 1118;

		private const int PID1200 = 1200;

		private const int PID1120 = 1120;

		private const int PID1122 = 1122;

		private const int PID1123 = 1123;

		private const int PID1130 = 1130;

		private const int PID1131 = 1131;

		private const int PID1140 = 1140;

		private const int PID1501 = 1501;

		private const int PID1502 = 1502;

		private const int PID1504 = 1504;

		private const int PID1505 = 1505;

		private const int PID1506 = 1506;

		private const int PID1507 = 1507;

		public const string ProtRsp1111 = "Rsp1111";

		public const string ProtRsp1112GetCardsEvent = "ProtRsp1112GetCardsEvent";

		public const string ProtRsp1112BattleEvent = "ProtRsp1112BattleEvent";

		public const string ProtRsp1112TurnEvent = "ProtRsp1112TurnEvent";

		public const string ProtRsp1112IdleNotice = "ProtRsp1112IdleNotice";

		public const string ProtRsp1122 = "ProtRsp1122";

		public const string ProtRsp1123Op1 = "ProtRsp1123Op1";

		public const string ProtRsp1123Op2 = "ProtRsp1123Op2";

		public const string ProtRsp1130 = "ProtRsp1130";

		public const string HeroPositionChangedEvent = "PvpSceneController.HeroPositionChangedEvent";

		public const string ClickEndTurnEvent = "PvpSceneController.ClickEndTurnEvent";

		public const string PrepareMyTurnEvent = "PvpSceneController.PrepareMyTurnEvent";

		public const string PlayMyTurnAnimEvent = "PvpSceneController.PlayMyTurnAnimEvent";

		private PBNetMgr mPBNetMgr;

		private PvpSceneModel mPvpSceneModel;

		public PvpSceneController()
		{
			mPvpSceneModel = Singleton<PvpSceneModel>.Ref();
			mPBNetMgr = Singleton<PBNetMgr>.Ref();
			mPBNetMgr.RegMessage(PID1111, OnRsp1111);
			mPBNetMgr.RegMessage(PID1112, OnRsp1112);
			mPBNetMgr.RegMessage(PID1113, OnRsp1113);
			mPBNetMgr.RegMessage(PID1114, OnRsp1114);
			mPBNetMgr.RegMessage(PID1117, OnRsp1117);
			mPBNetMgr.RegMessage(PID1118, OnRsp1118);
			mPBNetMgr.RegMessage(PID1200, OnRsp1200);
			mPBNetMgr.RegMessage(PID1120, OnRsp1120);
			mPBNetMgr.RegMessage(PID1122, OnRsp1122);
			mPBNetMgr.RegMessage(PID1130, OnRsp1130);
			mPBNetMgr.RegMessage(PID1131, OnRsp1131);
			mPBNetMgr.RegMessage(PID1140, OnRsp1140);
			mPBNetMgr.RegMessage(PID1501, OnRsp1501);
			mPBNetMgr.RegMessage(PID1502, OnRsp1502);
			mPBNetMgr.RegMessage(PID1505, OnRsp1505);
			mPBNetMgr.RegMessage(PID1506, OnRsp1506);
			mPBNetMgr.RegMessage(PID1507, OnRsp1507);
			mPBNetMgr.RegMessage(PID1123, OnRsp1123);
		}

		private bool OnRsp1120(AddField extMessage, Stream stream)
		{
			Singleton<PvpSceneModel>.Ref().IsBattleExist = false;
			string peakLayerName = LayerType.UI_Lobby_Peak_MainLayer_Prefab.Name;
			string curLayerName = LayerManager.GetCurLayerIntent().LayerType.Name;
			if (peakLayerName.Equals(curLayerName) || Singleton<BattleReconnectController>.Ref().IsBattleScene())
			{
				UITools.DispatchMessage("BattleReconnectController.BattleNotExistEvent", Array.Empty<object>());
				ShowReloginAlert();
			}
			return true;
		}

		public bool OnRsp1111(AddField extMessage, Stream stream)
		{
			Singleton<FightController>.Ref().ClearMsg();
			Singleton<PvpSceneModel>.Ref().IsTvForResource = false;
			ProcressEvent1111(response1111.Parser.ParseFrom(stream));
			return true;
		}

		private void ProcressEvent1111(response1111 rsp1111)
		{
			BattleType battleType = (BattleType)rsp1111.BattleType;
			int reconnect = rsp1111.Reconnect;
			if (reconnect == (int)BattleReconnectType.Reconnect || reconnect == (int)BattleReconnectType.Watch)
			{
				Singleton<BattleReconnectController>.Ref().DoBattleReconnect(rsp1111);
			}
			else if (reconnect == (int)BattleReconnectType.Common)
			{
				Singleton<PvpSceneModel>.Ref().Init(rsp1111);
				if (rsp1111.BattleType == (int)BattleType.PVPTutorial)
				{
					Action onStart = () => StartBattle(null);
					Singleton<TutorialController>.Ref().TriggerTutorial(TutorialController.TutorialType.Begin, new object[] { onStart });
				}
				else
				{
					StartBattle(null);
				}
			}
		}

		private void CloseLayerBeforeEnterBattle(BattleType battleType, BattleReconnectType battleReconnectType)
		{
			LayerManager.CloseLayerData(new Intent(LayerType.Ux_PVP_Match_Prefab));
			if (battleType == BattleType.Peak)
			{
				LayerManager.CloseLayerData(new Intent(LayerType.UI_Lobby_Peak_MainLayer_Prefab));
			}
		}

		public void StartBattle(Action onSceneLoadCompleted = null)
		{
			if (!Singleton<BattleReconnectController>.Ref().IsBattleScene())
			{
				StartFight(onSceneLoadCompleted);
			}
		}

		public bool OnRsp1112(AddField extMessage, Stream stream)
		{
			Debug.Log("OnRsp1112...");
			response1112 response = response1112.Parser.ParseFrom(stream);
			Singleton<FightController>.Ref().RecvPBFrameMsg(response.Srvevents);
			return true;
		}

		public bool OnRsp1113(AddField extMessage, Stream stream)
		{
			return true;
		}

		public bool OnRsp1114(AddField extMessage, Stream stream)
		{
			if (extMessage.Errcode != 0)
			{
				return false;
			}
			response1114 response = response1114.Parser.ParseFrom(stream);
			if (response.Itype != 1)
			{
				// PORT?: the original reads Itype a second time and discards it (a branch whose body was compiled away).
				_ = response.Itype;
			}
			return true;
		}

		public void ShowMatchLayer()
		{
		}

		public void ReqUseCardEvent(string cardId, string atkTeamId, string atkCellId, string defTeamId = "", string defCellId = "")
		{
			UseCardEvent useCardEvent = new UseCardEvent();
			useCardEvent.Cardid = cardId;
			useCardEvent.Atkteamid = atkTeamId;
			useCardEvent.Defteamid = defTeamId;
			useCardEvent.Atkcellid = atkCellId;
			useCardEvent.Defcellid = defCellId;
			OnReq1112(Any.Pack(useCardEvent));
		}

		public void ReqEndRoundEvent()
		{
			EndRoundEvent endRoundEvent = new EndRoundEvent();
			endRoundEvent.Teamid = mPvpSceneModel.GetMyTeam().TeamId;
			OnReq1112(Any.Pack(endRoundEvent));
		}

		public void ReqChooseCardEvent(string cardId, string defcellId = "")
		{
			ChooseCardEvent chooseCardEvent = new ChooseCardEvent();
			chooseCardEvent.Cardids.Add(cardId);
			chooseCardEvent.Defcellid = defcellId ?? "";
			OnReq1112(Any.Pack(chooseCardEvent));
		}

		public void ReqDiscardEvent(HashSet<string> cardIds)
		{
			DiscardEvent discardEvent = new DiscardEvent();
			discardEvent.Cardids.AddRange(cardIds);
			Any any = Any.Pack(discardEvent);
			Debug.Log("ReqDiscardEvent...");
			OnReq1112(any);
		}

		public void OnReq1111(Action<AddField> action = null)
		{
			request1111 request = new request1111();
			mPBNetMgr.SendMessage(PID1111, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1112(Any any, Action<AddField> action = null)
		{
			Debug.Log("OnReq1112...");
			request1112 request = new request1112();
			request.Clntevents.Add(any);
			mPBNetMgr.SendMessage(PID1112, request, action, true, PBNetMgr.EnumLoadingStyle.WeakNetWorkLoading);
		}

		public void OnReq1113(int op, Action<AddField> action = null)
		{
			request1113 request = new request1113();
			request.UserId = Singleton<PlayerModel>.Ref().AccountInfo.userId;
			request.Op = op;
			Debug.LogWarning("OnReq1113.....");
			mPBNetMgr.SendMessage(PID1113, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1117(AddField extMessage, Stream stream)
		{
			response1117 response = response1117.Parser.ParseFrom(stream);
			string teamid = response.Teamid;
			int endtime = response.Endtime;
			mPvpSceneModel.SetRoundTimeOut(teamid, endtime);
			UITools.DispatchMessage("RoleEvent.RoundTimer", teamid, endtime);
			return true;
		}

		public void Req1118(string cardUID, SortCardType ty = SortCardType.Auto)
		{
			request1118 request = new request1118();
			request.UserId = Singleton<PlayerModel>.Ref().AccountInfo.userId;
			request.Carduid = cardUID;
			request.Ty = (int)ty;
			mPBNetMgr.SendMessage(PID1118, request, null, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1118(AddField extMessage, Stream stream)
		{
			response1118 response = response1118.Parser.ParseFrom(stream);
			PvpCardModel pvpCardModel = Singleton<PvpCardModel>.Ref();
			SortCard sortCard = new SortCard();
			sortCard.id = response.Carduid;
			sortCard.ty = (SortCardType)response.Ty;
			pvpCardModel.AddSortCardData(sortCard);
			Singleton<PVPCardSortController>.Ref().PlaySortCard();
			return true;
		}

		public void Req1122(string cellID, int op)
		{
			request1122 request = new request1122();
			request.Op = op;
			request.Teamid = Singleton<PvpSceneModel>.Ref().GetMyTeam().TeamId;
			request.Cellid = cellID;
			mPBNetMgr.SendMessage(PID1122, request, null, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1122(AddField extMessage, Stream stream)
		{
			response1122 response = response1122.Parser.ParseFrom(stream);
			if (PlayerModel.IsMyTeam(response.Teamid))
			{
				return false;
			}
			UITools.DispatchMessage(ProtRsp1122, response.Op, response.Teamid, response.Cellid);
			return true;
		}

		public void Req1123(string teamID)
		{
			request1123 request = new request1123();
			request.Teamid = teamID;
			mPBNetMgr.SendMessage(PID1123, request, null, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1123(AddField extMessage, Stream stream)
		{
			response1123 response = response1123.Parser.ParseFrom(stream);
			if (response.Op == 1)
			{
				UITools.DispatchMessage(ProtRsp1123Op1, response.Teamid);
			}
			else
			{
				UITools.DispatchMessage(ProtRsp1123Op2, Array.Empty<object>());
			}
			return true;
		}

		private bool OnRsp1200(AddField extMessage, Stream stream)
		{
			response1200 response = response1200.Parser.ParseFrom(stream);
			string errormsg = response.Errormsg;
			Debug.Log("[server]:" + errormsg);
			UITools.ShowDialog(errormsg);
			return true;
		}

		public void Req1130(int lookUserID, int ty, Action<AddField> action = null)
		{
			request1130 request = new request1130();
			request.Ty = ty;
			request.Requserid = Singleton<PlayerModel>.Ref().AccountInfo.userId;
			request.Name = Singleton<PlayerModel>.Ref().AccountInfo.nickname;
			request.Lookuserid = lookUserID;
			mPBNetMgr.SendMessage(PID1130, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1130(AddField extMessage, Stream stream)
		{
			response1130 response = response1130.Parser.ParseFrom(stream);
			Singleton<PvpSceneModel>.Ref().WatcherUserID = response.Lookuserid;
			if (response.Ty == 1)
			{
				Singleton<PvpSceneModel>.Ref().AddWatcherRequser(response.Requserid, response.Name);
			}
			else if (response.Ty == 2)
			{
				Singleton<PvpSceneModel>.Ref().RemoveWatcherRequser(response.Requserid);
			}
			UITools.DispatchMessage(ProtRsp1130, Array.Empty<object>());
			return true;
		}

		private bool OnRsp1131(AddField extMessage, Stream stream)
		{
			return true;
		}

		public void Req1140(string battleID, int watcherUserID, Action<AddField> action = null)
		{
			Debug.LogWarning("Req1140.....");
			Singleton<PvpSceneModel>.Ref().WatcherUserID = watcherUserID;
			request1140 request = new request1140();
			request.BattleId = battleID;
			mPBNetMgr.SendMessage(PID1140, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1140(AddField extMessage, Stream stream)
		{
			Debug.LogWarning("OnRsp1140.....");
			Singleton<FightController>.Ref().ClearMsg();
			response1140 response = response1140.Parser.ParseFrom(stream);
			Singleton<FightController>.Ref().RecvPBFrameMsgTv(response.Srvevents);
			Singleton<PvpSceneModel>.Ref().IsTv = true;
			Singleton<PvpSceneModel>.Ref().IsTvForResource = true;
			ProcressEvent1111(response.Rsp1111);
			SetBattleTvResult(response);
			return true;
		}

		public void Req1501(int heroId, int skinId, Action<AddField> action = null)
		{
			request1501 request = new request1501();
			request.Ty = 9;
			request.Cfgid = heroId;
			request.SkinId = skinId;
			mPBNetMgr.SendMessage(PID1501, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1501(AddField extMessage, Stream stream)
		{
			response1501.Parser.ParseFrom(stream);
			return true;
		}

		private bool OnRsp1502(AddField extMessage, Stream stream)
		{
			response1502 response = response1502.Parser.ParseFrom(stream);
			PvpSceneModel pvpSceneModel = Singleton<PvpSceneModel>.Ref();
			pvpSceneModel.battleStatus = (response.Res == 1) ? BattleStatus.GameWin : BattleStatus.GameLose;
			pvpSceneModel.SetBattleResult(true, false, BattleType.Trial, null);
			ExitFight();
			GameSceneManager.Instance.EnterHomeScene(true);
			return true;
		}

		public void Req1504(Action<AddField> action = null)
		{
			request1504 request = new request1504();
			mPBNetMgr.SendMessage(PID1504, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void Req1505(int itemId, Action<AddField> action = null)
		{
			request1505 request = new request1505();
			request.ItemId = itemId;
			mPBNetMgr.SendMessage(PID1505, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void Req1506(in string[] roleuidArr, Action<AddField> action = null)
		{
			request1506 req = new request1506();
			Array.ForEach(roleuidArr, delegate(string roleuid)
			{
				req.Roleuids.Add(roleuid);
			});
			mPBNetMgr.SendMessage(PID1506, req, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void Req1507(int talentId, int heroId, Action<AddField> action = null)
		{
			request1507 request = new request1507();
			request.TalentId = talentId;
			request.Rolecfgid = heroId;
			mPBNetMgr.SendMessage(PID1507, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1505(AddField extMessage, Stream stream)
		{
			response1505 response = response1505.Parser.ParseFrom(stream);
			if (!string.IsNullOrEmpty(response.Roleuid) && response.EquipId >= 1)
			{
				Singleton<PvpSceneModel>.Ref().ReplaceRoleEquip(response.Roleuid, response.EquipId, response.EquipLv);
			}
			return true;
		}

		private bool OnRsp1506(AddField extMessage, Stream stream)
		{
			response1506 response = response1506.Parser.ParseFrom(stream);
			Singleton<PvpSceneModel>.Ref().ChangePosition(response.Roleuids);
			UITools.DispatchMessage(HeroPositionChangedEvent, new object[] { response.Roleuids });
			return true;
		}

		private bool OnRsp1507(AddField extMessage, Stream stream)
		{
			response1507 response = response1507.Parser.ParseFrom(stream);
			Singleton<TalentModel>.Ref().SetTrialModeInUseTalentId(response.TalentId);
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam != null)
			{
				Game.Model.PVP.Role role = Array.Find(myTeam.Roles, (Game.Model.PVP.Role r) => r.Id == response.Rolecfgid);
				if (role != null)
				{
					role.TalentID = response.TalentId;
				}
			}
			UITools.DispatchMessage("UICollectionOverviewLayer.UseItemEvent", CollectingType.Talent, response.Rolecfgid, response.TalentId);
			return true;
		}

		private void SetBattleTvResult(response1140 response)
		{
			PvpSceneModel pvpSceneModel = Singleton<PvpSceneModel>.Ref();
			bool isWin = PlayerModel.IsMyTeam(response.WinTeamid);
			pvpSceneModel.ParseBattleShowLog(response.Showlogs);
			pvpSceneModel.battleStatus = isWin ? BattleStatus.GameWin : BattleStatus.GameLose;
			pvpSceneModel.SetBattleResult(isWin, false, (BattleType)response.Rsp1111.BattleType, null);
		}

		public void ShowPvpControlUILayer()
		{
			Intent intent = new Intent(LayerType.UIBattleMainLayer);
			intent.SetAction(Intent.ACTION_ROOT_LAYER | Intent.ACTION_MASK_ALL | Intent.ACTION_TOUCH_NONE);
			bool wasUp = LayerManager.ExistsLayerByName(intent);   // REVIVAL (below)
			LayerManager.ShowLayer(intent);
			// REVIVAL: the battle screen is up: tell the server (request1605 ty 100), which then deals the opening hand. The client
			// reports its battle state by itself only in some modes; event stages and skin trials reported theirs before the battle
			// existed and sat on the server's 12 s fallback. Once per opening (a screen that stays open sends nothing more); sent
			// directly, as OnReq1605 skips a type equal to the last one it sent.
			if (!wasUp)
			{
				request1605 report = new request1605();
				report.Ty = 100;
				mPBNetMgr.SendMessage(1605, report, null, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
			}
		}

		public void ShowBattleStatusHelpLayer()
		{
			Intent intent = new Intent(LayerType.UIBattleStatusHelpLayer);
			intent.SetAction(Intent.ACTION_ANIM_SCALE | Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_CLOSE);
			LayerManager.ShowLayer(intent);
		}

		public void ShowBattleCardHistoryLayer()
		{
			Intent intent = new Intent(LayerType.UIBattleCardHistoryLayer);
			intent.SetAction(Intent.ACTION_ANIM_SCALE | Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_CLOSE);
			LayerManager.ShowLayer(intent);
		}

		public void ShowSuperSkillLayer()
		{
			Intent intent = new Intent(LayerType.PvpSuperSkillCardLayer);
			intent.SetAction(Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_CLOSE);
			LayerManager.ShowLayer(intent);
		}

		public void ShowOrHideHeroOptionBar(Game.Model.PVP.Role role, bool isShow)
		{
			role.heroPos.heroBar.gameObject.SetActive(isShow);
		}

		public void ShowFightLog()
		{
			Intent intent = new Intent(LayerType.FightLogLayer);
			intent.SetAction(Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_BLOCK);
			Bundle bundle = new Bundle();
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowWatcherListLayer()
		{
			Intent intent = new Intent(LayerType.UIBattleWatcherListLayer);
			intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_TOUCH_CLOSE);
			LayerManager.ShowLayer(intent);
		}

		public void ShowBattleResultRankLayer(BattleType battleType)
		{
			Intent intent = new Intent(LayerType.UIBattleResultRankLayer);
			intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_TOUCH_BLOCK);
			Bundle bundle = new Bundle();
			bundle.PutObject("battleType", battleType);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowBattleResultInfoLayer(BattleType battleType)
		{
			Intent intent = new Intent(LayerType.UIBattleResultInfoLayer);
			intent.SetAction(Intent.ACTION_MASK_ALL | Intent.ACTION_ANIM_NONE | Intent.ACTION_TOUCH_BLOCK);
			Bundle bundle = new Bundle();
			bundle.PutObject("battleType", battleType);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
			GameRecorderManager.Instance.StopAutoRecorder();
		}

		public void ShowBattleResultLayer(BattleType battleType, bool IsWin, object resultExtraData = null)
		{
			PvpScene.Instance.SetState(PvpScene.SceneState.EndFight, true);
			LayerManager.CloseLayerByName(new Intent(LayerType.UIBattleSuperSkillDialogLayer));
			Intent intent = new Intent(LayerType.Ux_Battle_ResultLayer_Prefab);
			intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_BLOCK);
			Bundle bundle = new Bundle();
			bundle.PutBool("IsWin", IsWin);
			bundle.PutObject("BattleType", battleType);
			if (resultExtraData != null)
			{
				bundle.PutObject("ResultExternData", resultExtraData);
			}
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void HeroTargetEffect(int pos, bool isShow, bool isIn = false, float scale = 1f)
		{
			if (PvpScene.Instance == null || PvpScene.Instance.fightRoot == null)
			{
				return;
			}
			if (pos < PvpScene.Instance.fightRoot.heroPositions.Length)
			{
				PvpScene.Instance.fightRoot.heroPositions[pos].SetHeroTargetEffect(isShow, isIn, scale, false);
			}
			else
			{
				Debug.LogWarning(string.Format("HeroTargetEffect pos out of range! pos == {0}", pos));
			}
		}

		public void SuperSkillTargetEffect(CardType ty, bool isShow, bool isIn = false)
		{
			if (PvpScene.Instance == null || PvpScene.Instance.fightRoot == null)
			{
				return;
			}
			PvpFightRoot fightRoot = PvpScene.Instance.fightRoot;
			Transform target = null;
			switch (ty)
			{
			case CardType.SkillAll:
			case CardType.OtherAll:
				target = fightRoot.OtherAllTargetAnim;
				break;
			case CardType.OtherRandom:
				target = fightRoot.OtherRandomTargetAnim;
				break;
			case CardType.MyAll:
				target = fightRoot.MyAllTargetAnim;
				break;
			}
			if (target != null)
			{
				target.gameObject.SetActive(isShow);
			}
		}

		public void HideAllHeroTargetAction()
		{
			if (mPvpSceneModel.teamList == null)
			{
				return;
			}
			Team[] teamList = mPvpSceneModel.teamList;
			for (int i = 0; i < teamList.Length; i++)
			{
				Team team = teamList[i];
				if (team == null)
				{
					continue;
				}
				Game.Model.PVP.Role[] roles = team.Roles;
				for (int j = 0; j < roles.Length; j++)
				{
					Game.Model.PVP.Role role = roles[j];
					if (role != null && role.heroPos != null)
					{
						role.heroPos.SetHeroTargetEffect(false, false, 1f, false);
						if (role.SuperSkillData != null)
						{
							SuperSkillTargetEffect(role.SuperSkillData.SuperSkillCardType, false, false);
						}
					}
				}
			}
		}

		public void HideAllHeroReadyEffect()
		{
			foreach (KeyValuePair<string, Game.Model.PVP.Role> item in mPvpSceneModel._mRoleDict)
			{
				item.Value.heroPos.HideAllFx();
			}
		}

		public void StopAllHeroChatTips()
		{
			foreach (KeyValuePair<string, Game.Model.PVP.Role> item in mPvpSceneModel._mRoleDict)
			{
				if (item.Value.heroVoiceAndTips != null)
				{
					item.Value.heroVoiceAndTips.Stop();
				}
			}
		}

		public void ClearAllTargetAction()
		{
			HideAllHeroTargetAction();
			PvpSuperSkillModel.ResetRoleLayer();
			PvpDirectivitySkillModel.ResetRoleLayer();
			PvpDirectivitySkillModel.ClearSelectTragets();
			PvpSuperSkillModel.ClearSelectSkill();
			LayerManager.CloseLayerByName(new Intent(LayerType.UIBattleSuperSkillDialogLayer));
			LayerManager.CloseLayerByName(new Intent(LayerType.UIBattleDirectivitySkillDialogLayer));
		}

		private List<Game.Model.PVP.Role> SelectSuperSkillTarget(Team team)
		{
			List<Game.Model.PVP.Role> list = new List<Game.Model.PVP.Role>();
			Game.Model.PVP.Role[] roles = team.Roles;
			for (int i = 0; i < roles.Length; i++)
			{
				Game.Model.PVP.Role role = roles[i];
				if (role.Status == RoleStatus.Alive)
				{
					list.Add(role);
				}
			}
			return list;
		}

		public List<Game.Model.PVP.Role> ShowSuerSkillTargetAction(CardType ty, Game.Model.PVP.Role role, bool bIsShow)
		{
			List<Game.Model.PVP.Role> unused = new List<Game.Model.PVP.Role>();
			List<Game.Model.PVP.Role> list = ShowHeroTargetAction(ty, role.Id, bIsShow, true);
			switch (ty)
			{
			case CardType.SkillAll:
			case CardType.OtherAll:
			case CardType.OtherRandom:
				SuperSkillTargetEffect(ty, bIsShow, false);
				return SelectSuperSkillTarget(mPvpSceneModel.GetOtherTeam());
			case CardType.MyAll:
				SuperSkillTargetEffect(CardType.MyAll, bIsShow, false);
				return SelectSuperSkillTarget(mPvpSceneModel.GetMyTeam());
			case CardType.MySelf:
				role.heroPos.SetHeroTargetEffectForSuperSkill(bIsShow);
				list.Add(role);
				return list;
			default:
				return list;
			}
		}

		public List<Game.Model.PVP.Role> ShowHeroTargetActionForSuperSkill(CardType ty, int roleID, bool bIsShow)
		{
			return ShowHeroTargetAction(ty, roleID, bIsShow, true);
		}

		public List<Game.Model.PVP.Role> ShowHeroTargetAction(CardType ty, int roleID, bool bIsShow, bool isSuerSkill = false)
		{
			List<Game.Model.PVP.Role> list = new List<Game.Model.PVP.Role>();
			switch (ty)
			{
			case CardType.OtherOne:
			{
				Team otherTeam = mPvpSceneModel.GetOtherTeam();
				if (GetTauntRoles(otherTeam, list, true))
				{
					break;
				}
				Game.Model.PVP.Role[] roles = otherTeam.Roles;
				for (int i = 0; i < roles.Length; i++)
				{
					Game.Model.PVP.Role role = roles[i];
					if (role.Status == RoleStatus.Alive)
					{
						if (isSuerSkill)
						{
							role.heroPos.SetHeroTargetEffectForSuperSkill(bIsShow);
						}
						else
						{
							role.heroPos.SetHeroTargetEffect(bIsShow, false, 1f, false);
						}
						list.Add(role);
					}
				}
				break;
			}
			case CardType.MyOne:
			{
				Game.Model.PVP.Role[] roles = mPvpSceneModel.GetMyTeam().Roles;
				for (int i = 0; i < roles.Length; i++)
				{
					Game.Model.PVP.Role role = roles[i];
					if (role.Status == RoleStatus.Alive)
					{
						role.heroPos.SetHeroTargetEffect(bIsShow, false, 1f, false);
						list.Add(role);
					}
				}
				break;
			}
			case CardType.MyOneNoMe:
			{
				Game.Model.PVP.Role[] roles = mPvpSceneModel.GetMyTeam().Roles;
				for (int i = 0; i < roles.Length; i++)
				{
					Game.Model.PVP.Role role = roles[i];
					if (role.Id != roleID && role.Status == RoleStatus.Alive)
					{
						if (isSuerSkill)
						{
							role.heroPos.SetHeroTargetEffectForSuperSkill(bIsShow);
						}
						else
						{
							role.heroPos.SetHeroTargetEffect(bIsShow, false, 1f, false);
						}
						list.Add(role);
					}
				}
				break;
			}
			case CardType.MyDieOne:
			{
				Game.Model.PVP.Role[] roles = mPvpSceneModel.GetMyTeam().Roles;
				for (int i = 0; i < roles.Length; i++)
				{
					Game.Model.PVP.Role role = roles[i];
					if (role.Status != RoleStatus.Alive)
					{
						if (isSuerSkill)
						{
							role.heroPos.SetHeroTargetEffectForSuperSkill(bIsShow);
						}
						else
						{
							role.heroPos.SetHeroTargetEffect(bIsShow, false, 1f, false);
						}
						list.Add(role);
					}
				}
				break;
			}
			case CardType.MyOneIncludeDead:
			{
				Game.Model.PVP.Role[] roles = mPvpSceneModel.GetMyTeam().Roles;
				for (int i = 0; i < roles.Length; i++)
				{
					Game.Model.PVP.Role role = roles[i];
					role.heroPos.SetHeroTargetEffect(bIsShow, false, 1f, false);
					list.Add(role);
				}
				break;
			}
			case CardType.AllTeamOne:
			{
				Team[] teamList = mPvpSceneModel.teamList;
				for (int i = 0; i < teamList.Length; i++)
				{
					Team team = teamList[i];
					if (!PlayerModel.IsMyTeam(team.TeamId) && GetTauntRoles(team, list, true))
					{
						continue;
					}
					Game.Model.PVP.Role[] roles = team.Roles;
					for (int j = 0; j < roles.Length; j++)
					{
						Game.Model.PVP.Role role = roles[j];
						if (role.Status == RoleStatus.Alive)
						{
							if (isSuerSkill)
							{
								role.heroPos.SetHeroTargetEffectForSuperSkill(bIsShow);
							}
							else
							{
								role.heroPos.SetHeroTargetEffect(bIsShow, false, 1f, false);
							}
							list.Add(role);
						}
					}
				}
				break;
			}
			case CardType.MyOneOrOtherOneIncludeDead:
			{
				Team[] teamList = mPvpSceneModel.teamList;
				for (int i = 0; i < teamList.Length; i++)
				{
					Team team = teamList[i];
					if (!PlayerModel.IsMyTeam(team.TeamId) && GetTauntRoles(team, list, false))
					{
						continue;
					}
					Game.Model.PVP.Role[] roles = team.Roles;
					for (int j = 0; j < roles.Length; j++)
					{
						Game.Model.PVP.Role role = roles[j];
						if (isSuerSkill)
						{
							role.heroPos.SetHeroTargetEffectForSuperSkill(bIsShow);
						}
						else
						{
							role.heroPos.SetHeroTargetEffect(bIsShow, false, 1f, false);
						}
						list.Add(role);
					}
				}
				break;
			}
			case CardType.NotMyOne:
			{
				Team otherTeam = mPvpSceneModel.GetOtherTeam();
				if (!GetTauntRoles(otherTeam, list, true))
				{
					Game.Model.PVP.Role[] otherRoles = otherTeam.Roles;
					for (int i = 0; i < otherRoles.Length; i++)
					{
						Game.Model.PVP.Role role = otherRoles[i];
						if (role.Status == RoleStatus.Alive)
						{
							if (isSuerSkill)
							{
								role.heroPos.SetHeroTargetEffectForSuperSkill(bIsShow);
							}
							else
							{
								role.heroPos.SetHeroTargetEffect(bIsShow, false, 1f, false);
							}
							list.Add(role);
						}
					}
				}
				Game.Model.PVP.Role[] myRoles = mPvpSceneModel.GetMyTeam().Roles;
				for (int i = 0; i < myRoles.Length; i++)
				{
					Game.Model.PVP.Role role = myRoles[i];
					if (role.Id != roleID && role.Status == RoleStatus.Alive)
					{
						if (isSuerSkill)
						{
							role.heroPos.SetHeroTargetEffectForSuperSkill(bIsShow);
						}
						else
						{
							role.heroPos.SetHeroTargetEffect(bIsShow, false, 1f, false);
						}
						list.Add(role);
					}
				}
				break;
			}
			case CardType.OtherFrontRow:
			{
				Team otherTeam = mPvpSceneModel.GetOtherTeam();
				if (GetTauntRoles(otherTeam, list, true))
				{
					break;
				}
				Game.Model.PVP.Role[] roles = otherTeam.Roles;
				for (int i = 0; i < roles.Length; i++)
				{
					Game.Model.PVP.Role role = roles[i];
					if (role.Status == RoleStatus.Alive)
					{
						if (isSuerSkill)
						{
							role.heroPos.SetHeroTargetEffectForSuperSkill(bIsShow);
						}
						else
						{
							role.heroPos.SetHeroTargetEffect(bIsShow, false, 1f, false);
						}
						list.Add(role);
						break;
					}
				}
				break;
			}
			}
			return list;
		}

		public bool GetTauntRoles(Team team, List<Game.Model.PVP.Role> roles, bool checkAlive = true)
		{
			List<Game.Model.PVP.Role> tauntRoles = team.GetHasStateTypeRole("LE19", false);
			if (tauntRoles.Count < 1)
			{
				return false;
			}
			foreach (Game.Model.PVP.Role role in tauntRoles)
			{
				if (!checkAlive || role.Status == RoleStatus.Alive)
				{
					role.heroPos.SetHeroTargetEffect(true, false, 1f, false);
					roles.Add(role);
				}
			}
			return true;
		}

		public CardType GetCardType(Game.Model.PVP.Card card)
		{
			Game.Model.PVP.Role role = Singleton<PvpSceneModel>.Ref().GetRole(card.OwnerCellId);
			CardType result = card.Type;
			if (role == null || role.GetStateTypeCount("LE109") != 0)
			{
				return result;
			}
			if (card.MagicCardType == null || card.MagicCardType.Count < 1)
			{
				return result;
			}
			foreach (KeyValuePair<int, int> item in card.MagicCardType)
			{
				if (PvpBuffController.GetBuffsStateID(role.Buffs, item.Key) != null)
				{
					result = (CardType)item.Value;
					break;
				}
			}
			return result;
		}

		public void ReadySuperSkill(string cellID)
		{
			Req1122(cellID, 1);
		}

		public void CancelSuperSkill()
		{
			Req1122("", 2);
		}

		public void ShowRoleSuperSkillReady(string cellID)
		{
			Game.Model.PVP.Role role = Singleton<PvpSceneModel>.Ref().GetRole(cellID);
			if (role != null && role.heroPos != null)
			{
				role.heroPos.ShowReadySuperSkilFx(true);
			}
		}

		public void HideRoleSuperSkillReady(string cellID)
		{
			bool hideAll = string.IsNullOrEmpty(cellID);
			PvpSceneModel pvpSceneModel = Singleton<PvpSceneModel>.Ref();
			if (hideAll)
			{
				Team otherTeam = pvpSceneModel.GetOtherTeam();
				if (otherTeam == null)
				{
					return;
				}
				Game.Model.PVP.Role[] roles = otherTeam.Roles;
				for (int i = 0; i < roles.Length; i++)
				{
					Game.Model.PVP.Role role = roles[i];
					if (role != null && role.heroPos != null)
					{
						role.heroPos.ShowReadySuperSkilFx(false);
					}
				}
			}
			else
			{
				Game.Model.PVP.Role role = pvpSceneModel.GetRole(cellID);
				if (role != null && role.heroPos != null)
				{
					role.heroPos.ShowReadySuperSkilFx(false);
				}
			}
		}

		public void ExitFight()
		{
			if (PvpScene.Instance != null)
			{
				PvpScene.Instance.Clear();
			}
			Singleton<PvpSceneModel>.Ref().ClearAllBattle();
			Singleton<FightController>.Ref().ExitFight();
			UITools.ClearALLMsgListener();
		}

		private void StartFight(Action onSceneLoadCompleted = null)
		{
			PvpSceneModel pvpSceneModel = Singleton<PvpSceneModel>.Ref();
			List<string> bundles = new List<string>();
			for (int i = 0; i < pvpSceneModel.RoleResPathes.Count; i++)
			{
				string path = pvpSceneModel.RoleResPathes[i];
				if (string.IsNullOrEmpty(path))
				{
					Debug.LogWarningFormat("{0} do not have model path in config file.", path);
					continue;
				}
				int index = path.LastIndexOf('_');
				string commonBundle = path.Substring(0, index) + AssetBundleModel.AssetBundleSuffix;
				string roleBundle = path + AssetBundleModel.AssetBundleSuffix;
				bundles.Add(commonBundle);
				bundles.Add(roleBundle);
			}
			GameSceneManager.Instance.AddPreLoadAssetBund(bundles);
			PreloadRoleFxAb();
			PreloadRoleFx();
			PreloadRoleDieFx(pvpSceneModel.teamList);
			BattleType battleType = pvpSceneModel.battleType;
			bool isShowVSLoading;
			if (battleType == BattleType.PVPTutorial && Singleton<TutorialController>.Ref().NeedVSLoading)
			{
				isShowVSLoading = true;
			}
			else
			{
				switch (battleType)
				{
				case BattleType.Training:
				case BattleType.PVPFriend:
				case BattleType.Standard:
				case BattleType.Peak:
				case BattleType.Ranking:
				case BattleType.UnlimitVs:
				case BattleType.ArenaVs:
				case BattleType.Psw_FairVs:
				case BattleType.Psw_UnlimitVs:
				case BattleType.Psw_ArenaVs:
				case BattleType.Activity_Battle:
				case BattleType.Arena2Vs:
				case BattleType.Psw_Arena2Vs:
					isShowVSLoading = true;
					break;
				default:
					isShowVSLoading = false;
					break;
				}
			}
			bool storeData;
			switch (battleType)
			{
			case BattleType.Training:
			case BattleType.PVPFriend:
			case BattleType.Peak:
			case BattleType.Trial:
			case BattleType.UnlimitVs:
			case BattleType.ArenaVs:
			case BattleType.Psw_FairVs:
			case BattleType.Psw_UnlimitVs:
			case BattleType.Psw_ArenaVs:
			case BattleType.Activity_Battle:
			case BattleType.Arena2Vs:
			case BattleType.Psw_Arena2Vs:
				storeData = true;
				break;
			default:
				storeData = false;
				break;
			}
			GameSceneManager.Instance.EnterBattleScene(true, isShowVSLoading, storeData, onSceneLoadCompleted);
		}

		public void PreloadRoleFx()
		{
			List<string> fxList = new List<string>();
			List<string> audioList = new List<string>();
			Cfg_SkillDefine_JsonReader skillDefineReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillDefine_Json.json") as Cfg_SkillDefine_JsonReader;
			foreach (KeyValuePair<string, Game.Model.PVP.Role> item in Singleton<PvpSceneModel>.Ref()._mRoleDict)
			{
				Game.Model.PVP.Role role = item.Value;
				if (role == null)
				{
					continue;
				}
				List<int> skillIds = Cfg_Hero_JsonReader.GetOwerSkillIDList(role.Id, false);
				if (skillIds == null)
				{
					continue;
				}
				for (int i = 0; i < skillIds.Count; i++)
				{
					if (!skillDefineReader.DataInFile.TryGetValue(skillIds[i], out Cfg_SkillDefine_JsonData skillData))
					{
						continue;
					}
					string skillFx = skillData.GetSkillFx(role.SkinID, -1);
					string leftFx = skillData.GetLeftFx(role.SkinID, -1);
					string rightFx = skillData.GetRightFx(role.SkinID, -1);
					string skillAudio = skillData.GetSkillAudio(role.SkinID, -1);
					if (!string.IsNullOrEmpty(skillFx))
					{
						fxList.Add(skillFx);
					}
					if (!string.IsNullOrEmpty(leftFx))
					{
						fxList.Add(leftFx);
					}
					if (!string.IsNullOrEmpty(rightFx))
					{
						fxList.Add(rightFx);
					}
					if (!string.IsNullOrEmpty(skillAudio))
					{
						string[] audioParts = skillAudio.Split('@');
						audioList.Add(audioParts[0]);
					}
					for (int j = 0; j < role.Cfg.specialState.Count; j++)
					{
						skillFx = skillData.GetSkillFx(role.SkinID, j);
						leftFx = skillData.GetLeftFx(role.SkinID, j);
						rightFx = skillData.GetRightFx(role.SkinID, j);
						if (!string.IsNullOrEmpty(skillFx))
						{
							fxList.Add(skillFx);
						}
						if (!string.IsNullOrEmpty(leftFx))
						{
							fxList.Add(leftFx);
						}
						if (!string.IsNullOrEmpty(rightFx))
						{
							fxList.Add(rightFx);
						}
					}
				}
				// The original adds the (growing) lists once per role, inside the role loop.
				GameSceneManager.Instance.AddPreLoadRecyclePrefab(fxList);
				GameSceneManager.Instance.AddPreLoadAsset(audioList);
			}
		}

		public void PreloadRoleFxAb()
		{
			string abPathShort = "assets/hotres/hero/";
			string realPath = AssetBundleModel.ResRealPath + "/" + abPathShort;
			string addPath = AssetBundleModel.ResAddPath + "/" + abPathShort;
			List<string> addFiles = GetPreloadRoleFxAbFile(addPath, abPathShort);
			List<string> realFiles = GetPreloadRoleFxAbFile(realPath, abPathShort);
			GameSceneManager.Instance.AddPreLoadAssetBund(addFiles);
			GameSceneManager.Instance.AddPreLoadAssetBund(realFiles);
		}

		public void PreloadRoleDieFx(Team[] teams)
		{
			if (teams == null || teams.Length < 1)
			{
				return;
			}
			for (int i = 0; i < teams.Length; i++)
			{
				string tombstonePath = teams[i].tombstonePath;
				if (string.IsNullOrEmpty(tombstonePath))
				{
					continue;
				}
				int index = tombstonePath.LastIndexOf('/');
				if (index != -1)
				{
					string abName = tombstonePath.Substring(0, index) + AssetBundleModel.AssetBundleSuffix;
					AssetBundleManager.Instance.LoadAssetBundle(abName);
					GameSceneManager.Instance.AddPreLoadPrefab(tombstonePath);
				}
			}
		}

		private List<string> GetPreloadRoleFxAbFile(string abPathFull, string abPathShort)
		{
			List<string> list = new List<string>();
			if (Directory.Exists(abPathFull))
			{
				string[] files = Directory.GetFiles(abPathFull, "*.bundle", SearchOption.AllDirectories);
				if (files != null && files.Length >= 1)
				{
					for (int i = 0; i < files.Length; i++)
					{
						string file = files[i];
						string abName = abPathShort + file.Substring(file.LastIndexOf('/') + 1);
						if (!list.Contains(abName))
						{
							list.Add(abName);
						}
					}
				}
			}
			return list;
		}

		public bool CheckIsNoAction()
		{
			Team myTeam = mPvpSceneModel.GetMyTeam();
			if (myTeam == null)
			{
				return false;
			}
			Game.Model.PVP.Role[] roles = myTeam.Roles;
			for (int i = 0; i < roles.Length; i++)
			{
				// As in the original: a hero with full anger makes this return true.
				if (roles[i].IsAngerFull())
				{
					return true;
				}
			}
			List<Game.Model.PVP.Card> cards = Singleton<PvpCardModel>.Ref().GetCards(TeamType.My);
			if (cards == null)
			{
				return false;
			}
			foreach (Game.Model.PVP.Card card in cards)
			{
				if (card.CardView != null && card.CardView.OutLineEffect.activeSelf)
				{
					return false;
				}
			}
			return true;
		}

		public void ShowReloginAlert()
		{
			UITools.ShowAlertBlock(LanguageMgr.LanguageUI("system_4"), delegate
			{
				LayerManager.CloseLayerJustName(new Intent(LayerType.AlertDialogLayer), true);
				Singleton<LoginController>.Ref().ClearData();
			});
		}
	}
}

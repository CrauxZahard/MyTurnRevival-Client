// Ported from the 2.1 arm64 build (Game.Controller.TeamLineupController incl. .cctor and <>c__DisplayClass22_0).
// All methods ported.
using System;
using System.Collections.Generic;
using System.IO;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class TeamLineupController
	{
		public static readonly string ProtRsp1201 = "Rsp1201";

		public static readonly int PID1201 = 1201;

		public static readonly int PID1202 = 1202;

		public const string EventQueryAllCardItem = "TeamLineupModel.OnQueryAllCardItem";

		public const string EventSaveTeamLineup = "TeamLineupModel.OnSaveTeamLineup";

		public const string EventExitAndSaveTeamLineup = "TeamLineupModel.OnEventExitAndSaveTeamLineup";

		public const string EventRefreshTeamLineup = "TeamLineupModel.OnRefreshTeamLineup";

		public const string EventRefreshTeamLineupCardColor = "TeamLineupModel.OnRefreshTeamLineupCardColor";

		public const string EventRefreshTeamLineMainUI = "TeamLineupModel.OnRefreshTeamLineMainUI";

		private PBNetMgr _mPBNetMgr;

		private TeamLineupModel _teamLineupModel;

		public TeamLineupController()
		{
			_teamLineupModel = Singleton<TeamLineupModel>.Ref();
			_mPBNetMgr = Singleton<PBNetMgr>.Ref();
			_mPBNetMgr.RegMessage(PID1201, OnRsp1201);
		}

		public void OnReq1202(string cardUid, int talentId, Action<AddField> action = null)
		{
			Debug.LogWarning(string.Format("OnReq1202 cardUid:{0}, talentId:{1}", cardUid, talentId));
			request1202 request = new request1202();
			request.CardUid = cardUid;
			request.TalentId = talentId;
			_mPBNetMgr.SendMessage(PID1202, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1201(Lineup lineup, Action<AddField> action = null, bool showLoading = true)
		{
			request1201 request = new request1201();
			request.Linedata = lineup;
			_mPBNetMgr.SendMessage(PID1201, request, action, showLoading, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1201(AddField extMessage, Stream stream)
		{
			response1201 response = response1201.Parser.ParseFrom(stream);
			TeamLineupModel.TeamLineup teamLineup = Singleton<TeamLineupModel>.Ref().ParseTeamLineup(response.Linedata);
			Singleton<TeamLineupModel>.Ref().UpdateTeamLineup(teamLineup);
			UITools.DispatchMessage("TeamLineupModel.OnSaveTeamLineup", Array.Empty<object>());
			return true;
		}

		public void ShowTeamLineupMainLayer(int battleType, string title = "")
		{
			Singleton<TeamLineupModel>.Ref().SwitchTeamLineupByBattleType(battleType);
			Intent intent = new Intent(LayerType.UI_Lobby_TeamLineup_Prefab);
			intent.SetAction(1024);
			Bundle bundle = new Bundle();
			bundle.PutString("title", title);
			bundle.PutInt("battleType", battleType);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowTeamLineupCreateDialog()
		{
			Intent intent = new Intent(LayerType.UI_Lobby_TeamLineupCreateDialog_Prefab);
			intent.SetAction(146);
			LayerManager.ShowLayer(intent);
		}

		public void ShowTeamLineupALert(string msg, Action onContinueCallback, Action onCancelCallback)
		{
			Intent intent = new Intent(LayerType.UI_Lobby_TeamLineupAlert_Prefab);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutString("msg", msg);
			bundle.PutObject("onCancelCallback", onCancelCallback);
			bundle.PutObject("onContinueCallback", onContinueCallback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayerForResult(intent, 1);
		}

		public void ShowTeamLineupReNameDialog(int id)
		{
			Intent intent = new Intent(LayerType.UI_Lobby_TeamLineupReName_Prefab);
			intent.SetAction(148);
			Bundle bundle = new Bundle().PutInt("id", id);
			intent.PutExtras(bundle);
			LayerManager.ShowLayerForResult(intent, 1);
		}

		public void ShowSelectBattleTypeDialog(Action<int, int, string> action = null, bool touchClose = true, int id = 0, string str = "", bool isPswMatch = false, bool isMoment = false)
		{
			Intent intent = new Intent(LayerType.UI_Lobby_Card_BattleType_Dialog_Prefab);
			intent.SetAction(touchClose ? 148 : 146);
			Bundle bundle = new Bundle();
			bundle.PutObject("action", action);
			bundle.PutInt("id", id);
			bundle.PutString("name", str);
			bundle.PutBool("pswbattle", isPswMatch);
			bundle.PutBool("isMoment", isMoment);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowTeamLineupChooseDialog(TeamLineupModel.TeamLineupChooseType type, Action action = null, Action cancel = null, string titileName = "")
		{
			Intent intent = new Intent(LayerType.TeamLineupChooseDialog);
			intent.SetAction(9226);
			Bundle bundle = new Bundle();
			bundle.PutInt("enterType", (int)type);
			bundle.PutObject("action", action);
			bundle.PutObject("cancel", cancel);
			bundle.PutObject("titileName", titileName);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public bool JudgeCardslevelIsSatisfy(int level)
		{
			bool result = false;
			foreach (TeamLineupModel.TeamLineupMember teamLineupMember in _teamLineupModel.GetCurTeamLineup().teamLineupMembers)
			{
				if (Singleton<CardModel>.Ref().Get(teamLineupMember.roleUid) is CardModel.HeroCard heroCard)
				{
					if (heroCard.lv < level)
					{
						return false;
					}
					result = true;
				}
				if (Singleton<CardModel>.Ref().Get(teamLineupMember.equipID) is CardModel.EquipCard equipCard)
				{
					result = true;
					if (equipCard.lv < level)
					{
						return false;
					}
				}
			}
			return result;
		}

		public void ResetTeamLineupTalentID(int heroID, int talentID)
		{
			foreach (KeyValuePair<Tuple<int, int>, TeamLineupModel.TeamLineup> teamLineup in Singleton<TeamLineupModel>.Ref().GetTeamLineups())
			{
				TeamLineupModel.TeamLineupMember teamLineupMember = teamLineup.Value.teamLineupMembers.Find((TeamLineupModel.TeamLineupMember m) => m.roleID == heroID);
				if (teamLineupMember != null)
				{
					teamLineupMember.talentID = (teamLineupMember.talentID == talentID) ? 0 : teamLineupMember.talentID;
					Debug.LogWarning(string.Format("ResetTeamLineupTalentID heroID:{0}, talentID:{1}, newtalentID:{2}", heroID, talentID, teamLineupMember.talentID));
				}
			}
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().Get(heroID);
			Singleton<TeamLineupController>.Ref().OnReq1202(baseCard?.uid, talentID);
			UITools.DispatchMessage("TeamLineupModel.OnSaveTeamLineup", Array.Empty<object>());
		}
	}
}

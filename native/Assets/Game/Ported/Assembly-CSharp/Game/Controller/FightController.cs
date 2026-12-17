// Ported from the 2.1 arm64 build (Game.Controller.FightController incl. <>c). All methods ported. Revival: none.
// AttributeEvent.Ty jump table read from the .so (0x26eeb60), StateEvent.Ty string table from 0x32700c0.
using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Logic.Fight;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.Logic;
using Google.Protobuf.Collections;
using Google.Protobuf.WellKnownTypes;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class FightController
	{
		private PvpSceneModel mPvpSceneModel;

		private FightModel mFightModel;

		public FightController()
		{
			mFightModel = Singleton<FightModel>.Ref();
			mPvpSceneModel = Singleton<PvpSceneModel>.Ref();
		}

		public void RecvPBFrameMsgTv(RepeatedField<Any> srvevents)
		{
			foreach (Any srvevent in srvevents)
			{
				mFightModel.EnqueueFrameMsg(srvevent);
			}
			Debug.Log("~~");
		}

		public void RecvPBFrameMsg(RepeatedField<Any> srvevents)
		{
			// REVIVAL: a "Choose" of mine is in these events: the hand stays locked until it is made (PvpChooseCardController.AwaitMyChoice)
			foreach (Any srvevent in srvevents)
			{
				if (srvevent.Is(ShowChooseCardEvent.Descriptor) && PlayerModel.IsMyTeam(srvevent.Unpack<ShowChooseCardEvent>().Teamid))
				{
					Singleton<PvpChooseCardController>.Ref().AwaitMyChoice();
				}
			}
			foreach (Any srvevent in srvevents)
			{
				DoSomethingForCard(srvevent);
				DoSomethingForRoleAttr(srvevent);
				mFightModel.EnqueueFrameMsg(srvevent);
			}
			Debug.Log("~~");
		}

		private void DoSomethingForCard(Any obj)
		{
			if (obj == null || !obj.Is(CardGroupEvent.Descriptor))
			{
				return;
			}
			CardGroupEvent cardGroupEvent = obj.Unpack<CardGroupEvent>();
			if (PlayerModel.IsMyTeam(cardGroupEvent.Teamid))
			{
				Singleton<PvpNCardController>.Ref().UnLockCard(TeamType.My);
				if (cardGroupEvent.Cards == null)
				{
					return;
				}
				BCard bCard = cardGroupEvent.Cards.ToList().Find((BCard c) => c.Ty == 3);
				if (bCard != null)
				{
					Game.Model.PVP.Card card = Singleton<PvpCardModel>.Ref().GetCard(bCard.Uid);
					if (card != null)
					{
						card.ServerReplaceCard = true;
					}
				}
			}
			else if (cardGroupEvent.Cards != null && cardGroupEvent.Cards.ToList().Find((BCard c) => c.Ty == 2) != null)
			{
				Singleton<PvpCardModel>.Ref().AddPlayEnemyFlopCardCount();
			}
		}

		private void DoSomethingForRoleAttr(Any obj)
		{
			if (obj == null || !obj.Is(AttributeEvent.Descriptor))
			{
				return;
			}
			AttributeEvent attributeEvent = obj.Unpack<AttributeEvent>();
			if (attributeEvent.Ty == 1 && attributeEvent.Fvalue == 0f)
			{
				Game.Model.PVP.Role role = Singleton<PvpSceneModel>.Ref().GetRole(attributeEvent.Defcell);
				if (role != null)
				{
					Debug.LogWarningFormat("role die!! {0}, {1}", role.Name, role.Status);
					UITools.DispatchMessage("CardEvent.CardOwnerDieEvent", role.CellId);
				}
			}
		}

		public bool PopMsg()
		{
			var battleResult = Singleton<PvpSceneModel>.Ref().battleResult;
			if (battleResult.HasResult && !battleResult.IsShowResultImmd && !mFightModel.HasFrameMsg() && PvpScene.Instance.GetState() != PvpScene.SceneState.EndFight)
			{
				Debug.LogWarning("PopMsg ShowEnd....................");
				battleResult.ShowEnd();
			}
			if (mFightModel.HasFrameMsg())
			{
				ExecutePopMsg(mFightModel.DequeueFrameMsg());
				return mFightModel.HasFrameMsg();
			}
			return false;
		}

		private void ExecutePopMsg(Any any)
		{
			if (any.Is(AttributeEvent.Descriptor))
			{
				OnMsgAttributeEventRsp(any);
			}
			else if (any.Is(StateEvent.Descriptor))
			{
				OnMsgStateEventRsp(any);
			}
			else if (any.Is(EndRoundEvent.Descriptor))
			{
				OnMsgEndRoundEventRsp(any);
			}
			else if (any.Is(TurnEvent.Descriptor))
			{
				OnMsgTurnEventRsp(any);
			}
			else if (any.Is(CardLibEvent.Descriptor))
			{
				OnMsgCardLibEventRsp(any);
			}
			else if (any.Is(ReplaceCardEvent.Descriptor))
			{
				OnMsgReplaceCardEventRsp(any);
			}
			else if (any.Is(CardGroupEvent.Descriptor))
			{
				OnMsgCardGroupEvent(any);
			}
			else if (any.Is(ShowPkgStartFragment.Descriptor))
			{
				OnDamageStartFragment(any);
			}
			else if (any.Is(ShowPkgEndFragment.Descriptor))
			{
				OnDamageEndFragment(any);
			}
			else if (any.Is(SkillStartFragment.Descriptor))
			{
				OnMsgSkillStartFragment(any);
			}
			else if (any.Is(SkillEndFragment.Descriptor))
			{
				OnMsgSkillEndFragment(any);
			}
			else if (any.Is(TriggerStartFragment.Descriptor))
			{
				OnMsgTriggerStartFragment(any);
			}
			else if (any.Is(TriggerEndFragment.Descriptor))
			{
				OnMsgTriggerEndFragment(any);
			}
			else if (any.Is(CardStartFragment.Descriptor))
			{
				OnMsgCardStartFragment(any);
			}
			else if (any.Is(CardEndFragment.Descriptor))
			{
				OnMsgCardEndFragment(any);
			}
			else if (any.Is(ShowChooseCardEvent.Descriptor))
			{
				OnMsgShowChooseCardEvent(any);
			}
			else if (any.Is(ShowChooseOneEvent.Descriptor))
			{
				OnMsgShowChooseOneEvent(any);
			}
			else if (any.Is(ResumeMPEvent.Descriptor))
			{
				OnMsgResumeMPEvent(any);
			}
			else if (any.Is(StartFightEvent.Descriptor))
			{
				OnMsgStartFightEvent(any);
			}
			else if (any.Is(EmtyCardLibEvent.Descriptor))
			{
				OnMsgEmtyCardLibEvent(any);
			}
			else if (any.Is(ShowCardInLibEvent.Descriptor))
			{
				OnMsgShowCardInLibEvent(any);
			}
			else if (any.Is(ShowCardDeadEvent.Descriptor))
			{
				OnMsgShowCardDeadEvent(any);
			}
			else if (any.Is(UseCardEvent.Descriptor))
			{
				OnMsgUseCardEventRsp(any);
			}
			else if (any.Is(ErrEvent.Descriptor))
			{
				OnMsgErrEvent(any);
			}
			else if (any.Is(TalentStartFragment.Descriptor))
			{
				OnMsgTalentStartFragment(any);
			}
			else if (any.Is(TalentEndFragment.Descriptor))
			{
				OnMsgTalentEndFragment(any);
			}
			else if (any.Is(NormalStartFragment.Descriptor))
			{
				OnMsgNormalStartFragment(any);
			}
			else if (any.Is(NormalEndFragment.Descriptor))
			{
				OnMsgNormalEndFragment(any);
			}
			else if (any.Is(ReplaceCellEvent.Descriptor))
			{
				OnReplaceCellEvent(any);
			}
			else if (any.Is(HeroHpEvent.Descriptor))
			{
				OnHeroHpEvent(any);
			}
			else
			{
				Debug.LogWarningFormat("ExecutePopMsg error :{0}", any.TypeUrl);
			}
		}

		public static void BattleResult()
		{
			UITools.DispatchMessage("RoleEvent.BattleResultEvent");
		}

		public bool TryPlayFight()
		{
			if (mFightModel.HasBuildingPerform())
			{
				return false;
			}
			mFightModel.PrepareToPlay(false);
			return true;
		}

		public bool TryPlayAllFight()
		{
			return TryPlayFight();
		}

		public bool ShowFight()
		{
			LinkedListNode<FightPerform> node = mFightModel.mPlayingPerformTable.First;
			while (node != null)
			{
				FightPerform value = node.Value;
				LinkedListNode<FightPerform> next = node.Next;
				if (value != null && value.OnPlaying())
				{
					mFightModel.mPlayingPerformTable.Remove(node);
				}
				node = next;
			}
			return mFightModel.mPlayingPerformTable.Count != 0;
		}

		public void ExitFight()
		{
			mFightModel.Clear();
		}

		public void DestoryFight()
		{
		}

		public void ClearMsg()
		{
			mFightModel.ClearMsg();
		}

		private void LogAttributeEvent(AttributeEvent _event)
		{
			Cfg_Hero_JsonData value = null;
			Game.Model.PVP.Role role = mPvpSceneModel.GetRole(_event.Defcell);
			string log = "";
			Cfg_Hero_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Hero_Json.json") as Cfg_Hero_JsonReader;
			value = null;
			if (role != null)
			{
				reader.DataInFile.TryGetValue(role.Id, out value);
			}
			string desc;
			switch (_event.Ty)
			{
			case 1:
				desc = _event.Strshowtype.Contains("B") ? "治疗, 生命恢复" : "攻击, 生命减少";
				break;
			case 2:
				desc = _event.Fvalueshow > 0f ? "增加法力，法力值恢复" : "减少法力,法力值减少";
				break;
			case 3:
				desc = _event.Fvalueshow > 0f ? "怒气提升，怒气增加" : "降低怒气，怒气减少";
				break;
			case 4:
				desc = _event.Fvalueshow > 0f ? "护盾加持，护盾增加" : "护盾削减，护盾减少";
				break;
			case 5:
				desc = "挂载特效，值(保留参数)改变";
				break;
			default:
				desc = "进行迷之操作？！！修改迷之属性";
				break;
			}
			if (value != null)
			{
				log = string.Format("对{0}({1}) 进行 {2}{3}{4}\r\n", value.hero_name, _event.Defcell, desc, Mathf.Abs(_event.Fvalueshow), (_event.Crit != 0) ? "(暴击)" : "");
			}
			FightLogLayer.AddFightLog(log);
		}

		private void OnMsgAttributeEventRsp(Any any)
		{
			AttributeEvent attributeEvent = any.Unpack<AttributeEvent>();
			mFightModel.AddEvent(attributeEvent);
		}

		private void OnMsgStateEventRsp(Any any)
		{
			StateEvent stateEvent = any.Unpack<StateEvent>();
			mFightModel.AddEvent(stateEvent);
		}

		private void LogStateEvent(StateEvent _event)
		{
			Cfg_Hero_JsonData installHero = null;
			Cfg_Hero_JsonData ownerHero = null;
			Cfg_SkillState_JsonData stateData = null;
			Game.Model.PVP.Role installRole = mPvpSceneModel.GetRole(_event.Installid);
			Game.Model.PVP.Role ownerRole = mPvpSceneModel.GetRole(_event.Ownerid);
			Cfg_Hero_JsonReader heroReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Hero_Json.json") as Cfg_Hero_JsonReader;
			Cfg_SkillState_JsonReader stateReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillState_Json.json") as Cfg_SkillState_JsonReader;
			if (installRole != null)
			{
				heroReader.DataInFile.TryGetValue(installRole.Id, out installHero);
			}
			if (ownerRole != null)
			{
				heroReader.DataInFile.TryGetValue(ownerRole.Id, out ownerHero);
			}
			stateReader.DataInFile.TryGetValue(_event.Statecfgid, out stateData);
			string stateName = (stateData != null) ? stateData.name : "迷之状态";
			string format;
			switch (_event.Ty)
			{
			case 1:
				format = "{0}对{1} 增加了{2},状态层数{3},持续{4}回合\r\n";
				break;
			case 2:
				format = "{0}对{1} 删除了{2},状态层数{3},持续{4}回合\r\n";
				break;
			case 3:
				format = "{0}对{1} 更新了{2},状态层数{3},持续{4}回合\r\n";
				break;
			default:
				format = "{0}对{1} 的{2}进行迷之操作！！,状态层数{3},持续{4}回合\r\n";
				break;
			}
			string installer = (installHero != null) ? string.Format("{0}({1})", installHero.hero_name, _event.Installid) : string.Format("{0}", _event.Installid);
			string owner = (ownerHero != null) ? string.Format("{0}({1})", ownerHero.hero_name, _event.Ownerid) : string.Format("{0}", _event.Ownerid);
			FightLogLayer.AddFightLog(string.Format(format, installer, owner, stateName, _event.Stacknum, _event.Duration));
		}

		private void OnMsgUseCardEventRsp(Any any)
		{
		}

		private void OnMsgEndRoundEventRsp(Any any)
		{
		}

		private void OnMsgTurnEventRsp(Any any)
		{
			TurnEvent turnEvent = any.Unpack<TurnEvent>();
			Singleton<PvpChooseCardController>.Ref().EndAwaitMyChoice(); // REVIVAL: no choice outlives its turn
			mPvpSceneModel.SetCurrentTeamID(turnEvent.Teamid);
			for (int i = 0; i < mPvpSceneModel.teamList.Length; i++)
			{
				if (mPvpSceneModel.teamList[i].TeamId.CompareTo(turnEvent.Teamid) == 0)
				{
					mPvpSceneModel.teamList[i].Mananow = turnEvent.Mp;
					mPvpSceneModel.teamList[i].Manamax = turnEvent.Mp;
					mPvpSceneModel.teamList[i].CardLibraryNum = turnEvent.Cardnum;
					mPvpSceneModel.teamList[i].CardNum = turnEvent.Cardnum;
					mPvpSceneModel.teamList[i].RoundTime = turnEvent.Roundtime;
					mPvpSceneModel.teamList[i].ClientMananow = turnEvent.Mp;
					mPvpSceneModel.teamList[i].ClientManamax = turnEvent.Mp;
					break;
				}
			}
			UITools.DispatchMessage("CardEvent.TurnEvent");
		}

		private void LogMsgTurnEvent(TurnEvent _event)
		{
			PvpSceneModel pvpSceneModel = Singleton<PvpSceneModel>.Ref();
			if (FightLogLayer.IsFirstTurn)
			{
				string log = string.Format("{0}获得先手\r\n", _event.Teamid);
				FightLogLayer.IsFirstTurn = false;
				FightLogLayer.AddFightLog(log);
			}
			else
			{
				string teamId = Singleton<PvpSceneModel>.Ref().GetMyTeam().TeamId;
				if (teamId.Equals(_event.Teamid))
				{
					teamId = Singleton<PvpSceneModel>.Ref().GetOtherTeam().TeamId;
				}
				FightLogLayer.AddFightLog(string.Format("================\t第{0}的回合({1})结束\t===============\r\n\r\n", pvpSceneModel.RoundNum + 1, teamId));
			}
			FightLogLayer.AddFightLog(string.Format("\r\n================\t第{0}的回合({1})开始\t===============\r\n", pvpSceneModel.RoundNum + 1, _event.Teamid));
		}

		private void OnMsgCardLibEventRsp(Any any)
		{
			CardLibEvent cardLibEvent = any.Unpack<CardLibEvent>();
			Game.Model.PVP.Team team = mPvpSceneModel.GetMyTeam();
			if (!cardLibEvent.Teamid.Equals(team.TeamId))
			{
				team = mPvpSceneModel.GetOtherTeam();
			}
			team.CardLibraryNum = cardLibEvent.Num;
			if (cardLibEvent.Ty == 0)
			{
				team.CardNum = team.CardLibraryNum;
			}
			else if (team.CardNum < team.CardLibraryNum)
			{
				team.CardNum = team.CardLibraryNum;
			}
			UITools.DispatchMessage("RoleEvent.UpdateUIState");
			if (PlayerModel.IsMyTeam(cardLibEvent.Teamid))
			{
				Game.Model.PVP.Team myTeam = mPvpSceneModel.GetMyTeam();
				if (myTeam != null)
				{
					myTeam.OnCardLibraryChanged(cardLibEvent.Cards);
				}
			}
		}

		private void OnMsgReplaceCardEventRsp(Any any)
		{
			ReplaceCardEvent replaceCardEvent = any.Unpack<ReplaceCardEvent>();
			bool isMyTeam = PlayerModel.IsMyTeam(replaceCardEvent.Teamid);
			replaceCardEvent.Newcard.Ty = 3;
			Singleton<PvpNCardController>.Ref().AddCard2Cache(new List<BCard> { replaceCardEvent.Newcard }, null, (!isMyTeam) ? TeamType.Other : TeamType.My);
			Singleton<PvpNCardController>.Ref().PlayCard();
		}

		private void OnMsgCardGroupEvent(Any any)
		{
			CardGroupEvent cardGroupEvent = any.Unpack<CardGroupEvent>();
			if (cardGroupEvent.Skuid != null && !cardGroupEvent.Skuid.Equals(""))
			{
				mFightModel.AddEvent(cardGroupEvent);
				return;
			}
			bool isMyTeam = PlayerModel.IsMyTeam(cardGroupEvent.Teamid);
			Singleton<PvpNCardController>.Ref().AddCard2Cache(cardGroupEvent.Cards.ToList(), cardGroupEvent.Skuid, (!isMyTeam) ? TeamType.Other : TeamType.My);
			Singleton<PvpNCardController>.Ref().PlayCard();
		}

		private void LogCardEvent(CardGroupEvent _event)
		{
			Cfg_SkillDefine_JsonData value = null;
			Cfg_SkillDefine_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillDefine_Json.json") as Cfg_SkillDefine_JsonReader;
			value = null;
			for (int i = 0; i < _event.Cards.Count; i++)
			{
				BCard bCard = _event.Cards[i];
				reader.DataInFile.TryGetValue(bCard.Cardid, out value);
				string op = "";
				switch (bCard.Ty)
				{
				case 3:
					op = "修改";
					break;
				case 2:
					op = "删除";
					break;
				case 1:
					op = "添加";
					break;
				}
				FightLogLayer.AddFightLog(string.Format("{0}对卡牌{1}({2})进行{3}\r\n", _event.Teamid, value.name, bCard.Uid, op));
			}
		}

		private void OnReplaceCellEvent(Any any)
		{
			ReplaceCellEvent replaceCellEvent = any.Unpack<ReplaceCellEvent>();
			mFightModel.AddEvent(replaceCellEvent);
		}

		private void LogReplaceCellEvent(ReplaceCellEvent _event)
		{
			Cfg_Hero_JsonData value = null;
			Cfg_Hero_JsonData value2 = null;
			// The original reads Pos1/Pos2 here and never uses the values.
			int pos1 = _event.Pos1;
			int pos2 = _event.Pos2;
			int teamIndex = Singleton<PvpSceneModel>.Ref().MyTeamIndex;
			if (!PlayerModel.IsMyTeam(_event.Teamid))
			{
				teamIndex = Singleton<PvpSceneModel>.Ref().OtherTeamIndex;
			}
			Game.Model.PVP.Team[] teamList = Singleton<PvpSceneModel>.Ref().teamList;
			Game.Model.PVP.Role role = teamList[teamIndex].Roles[_event.Pos1 - 1];
			Game.Model.PVP.Role role2 = teamList[teamIndex].Roles[_event.Pos2 - 1];
			Cfg_Hero_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Hero_Json.json") as Cfg_Hero_JsonReader;
			reader.DataInFile.TryGetValue(role.Id, out value);
			reader.DataInFile.TryGetValue(role2.Id, out value2);
			FightLogLayer.AddFightLog(string.Format("玩家{0}的角色{1}的位置转移到{2}\r\n", teamList[teamIndex].TeamId, value.hero_name, _event.Pos2));
			FightLogLayer.AddFightLog(string.Format("玩家{0}的角色{1}的位置转移到{2}\r\n", teamList[teamIndex].TeamId, value2.hero_name, _event.Pos1));
		}

		private void OnHeroHpEvent(Any any)
		{
			HeroHpEvent heroHpEvent = any.Unpack<HeroHpEvent>();
			Singleton<PvpSceneModel>.Ref().GetRole(heroHpEvent.Cellid).CurHp = heroHpEvent.Hpnow;
		}

		private void OnMsgTalentStartFragment(Any any)
		{
			mFightModel.PushFightFrament(FightFragment.Talent);
		}

		private void OnMsgTalentEndFragment(Any any)
		{
			FightFragment fightFragment = mFightModel.PopFightFrament();
			if (fightFragment != FightFragment.Talent)
			{
				Debug.LogWarningFormat("OnMsgTalentEndFragment Error! pop {0}!!", fightFragment.ToString());
			}
		}

		private void OnMsgNormalStartFragment(Any any)
		{
			mFightModel.PushFightFrament(FightFragment.Normal);
		}

		private void OnMsgNormalEndFragment(Any any)
		{
			FightFragment fightFragment = mFightModel.PopFightFrament();
			if (fightFragment != FightFragment.Normal)
			{
				Debug.LogWarningFormat("OnMsgNormalEndFragment Error! pop {0}!!", fightFragment.ToString());
			}
		}

		private void OnMsgTriggerStartFragment(Any any)
		{
			TriggerStartFragment triggerStartFragment = any.Unpack<TriggerStartFragment>();
			mFightModel.mTrigger = triggerStartFragment.Trigger;
			mFightModel.PushFightFrament(FightFragment.Trigger);
		}

		private void OnMsgTriggerEndFragment(Any any)
		{
			TriggerEndFragment triggerEndFragment = any.Unpack<TriggerEndFragment>();
			if (triggerEndFragment.Trigger.Equals("trigger_turn_start"))
			{
				Singleton<PvpSceneModel>.Ref().halfRoundNum++;
				Singleton<PvpSceneModel>.Ref().RoundNum = Singleton<PvpSceneModel>.Ref().halfRoundNum / 2;
			}
			mFightModel.mTrigger = "";
			FightFragment fightFragment = mFightModel.PopFightFrament();
			if (fightFragment != FightFragment.Trigger)
			{
				Debug.LogWarningFormat("OnMsgTriggerEndFragment Error! pop {0}!!", fightFragment.ToString());
			}
		}

		private void OnMsgCardStartFragment(Any any)
		{
		}

		private void OnMsgCardEndFragment(Any any)
		{
			UITools.DispatchMessage("CardEvent.CardEndFragment");
		}

		private void OnMsgSkillStartFragment(Any any)
		{
			SkillStartFragment skillStartFragment = any.Unpack<SkillStartFragment>();
			mFightModel.CreatePerform(skillStartFragment.Skuid, skillStartFragment.Skcfgid);
		}

		private void OnMsgSkillEndFragment(Any any)
		{
			SkillEndFragment skillEndFragment = any.Unpack<SkillEndFragment>();
			mFightModel.FinishBuildPerform(skillEndFragment.Skuid, skillEndFragment.Atkcell);
			UITools.DispatchMessage("CardEvent.SkillEndFragment");
		}

		private void OnDamageStartFragment(Any any)
		{
			ShowPkgStartFragment showPkgStartFragment = any.Unpack<ShowPkgStartFragment>();
			mFightModel.BeginDamage(showPkgStartFragment.Skillid, showPkgStartFragment.Skeffcfgid, showPkgStartFragment.Uid);
		}

		private void OnDamageEndFragment(Any any)
		{
			ShowPkgEndFragment showPkgEndFragment = any.Unpack<ShowPkgEndFragment>();
			mFightModel.EndDamage(showPkgEndFragment.Skillid, showPkgEndFragment.Skeffcfgid, showPkgEndFragment.Uid);
		}

		private void OnLogSkillFragment(int skillCfgid, bool IsStart)
		{
			Cfg_SkillDefine_JsonData value = null;
			Cfg_SkillDefine_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillDefine_Json.json") as Cfg_SkillDefine_JsonReader;
			value = null;
			reader.DataInFile.TryGetValue(skillCfgid, out value);
			string name = (value != null) ? value.name : "迷之技能";
			FightLogLayer.AddFightLog(string.Format(IsStart ? "\r\n****************\t{0}\t技能开始\t***************\r\n" : "****************\t{0}\t技能结束\t***************\r\n\r\n", name));
		}

		private void OnLogDamageFragment(long damageUid, bool IsStart)
		{
			string log = IsStart ? string.Format("\r\n****************\t{0}\t表现包开始\t***************\r\n", damageUid) : string.Format("****************\t{0}\t表现包结束\t***************\r\n\r\n", damageUid);
			FightLogLayer.AddFightLog(log);
		}

		private void OnMsgErrEvent(Any any)
		{
			ErrEvent errEvent = any.Unpack<ErrEvent>();
			if (errEvent.Ty == 6 && Singleton<PvpSceneModel>.Ref().CheckTurnMe())
			{
				Singleton<PvpNCardController>.Ref().UnLockCard(TeamType.My);
			}
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("ui_fight_errorcode_" + errEvent.Ty));
		}

		private void OnMsgShowChooseCardEvent(Any any)
		{
			Singleton<PvpChooseCardController>.Ref().AddChooseCardEventCache(any);
			Singleton<PvpChooseCardController>.Ref().PlayChooseCardEvent();
		}

		private void OnMsgShowChooseOneEvent(Any any)
		{
			Singleton<PvpChooseCardController>.Ref().AddChooseCardEventCache(any);
			Singleton<PvpChooseCardController>.Ref().PlayChooseCardEvent();
		}

		private void OnMsgResumeMPEvent(Any any)
		{
			ResumeMPEvent resumeMPEvent = any.Unpack<ResumeMPEvent>();
			if (resumeMPEvent != null && PlayerModel.IsMyTeam(resumeMPEvent.Teamid))
			{
				Game.Model.PVP.Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
				if (myTeam != null)
				{
					myTeam.Mananow = resumeMPEvent.Mp;
					myTeam.ClientMananow = resumeMPEvent.Mp;
					UITools.DispatchMessage("RoleEvent.UpdateMp");
				}
			}
		}

		private void OnMsgStartFightEvent(Any any)
		{
			StartFightEvent startFightEvent = any.Unpack<StartFightEvent>();
			if (startFightEvent != null)
			{
				Singleton<PvpNCardController>.Ref().AddStartFightCache(startFightEvent);
				Singleton<PvpNCardController>.Ref().PlayCard();
			}
		}

		private void OnMsgEmtyCardLibEvent(Any any)
		{
			EmtyCardLibEvent emtyCardLibEvent = any.Unpack<EmtyCardLibEvent>();
			if (emtyCardLibEvent != null)
			{
				UITools.DispatchMessage("RoleEvent.EmtyCardLibEvent", emtyCardLibEvent.Skillid);
			}
		}

		private void OnMsgShowCardInLibEvent(Any any)
		{
			ShowCardInLibEvent showCardInLibEvent = any.Unpack<ShowCardInLibEvent>();
			if (showCardInLibEvent != null)
			{
				Singleton<PvpNCardController>.Ref().AddCardInLibCardCache(showCardInLibEvent);
			}
		}

		private void OnMsgShowCardDeadEvent(Any any)
		{
			ShowCardDeadEvent showCardDeadEvent = any.Unpack<ShowCardDeadEvent>();
			if (showCardDeadEvent != null)
			{
				Singleton<PvpNCardController>.Ref().AddDeadCardCache(showCardDeadEvent);
			}
		}
	}
}

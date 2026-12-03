// Ported from the 2.1 arm64 build (Game.Logic.Fight.SkillEffectPerform). All methods ported, incl. the .ctor field
// initializers and the .cctor (netAttribTypeToLocalAttribEvent read from global-metadata:
// <PrivateImplementationDetails>.D4CBB97C... = 0, 1, 2, 3, 4, 8).
// Revival: none needed.
using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Manager;
using Game.Model.PVP;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Logic.Fight
{
	public class SkillEffectPerform
	{
		public float passTime;

		public float totalTime = 0.25f;

		public bool IsSingleEffectPerform;

		public string SkillUid = "";

		public int SkillCfgId;

		public int SkillEffectCfgId;

		public Cfg_SkillEffect_JsonData SkillEffectData;

		public long DamageUid;

		public static FrameEvent[] netAttribTypeToLocalAttribEvent = new FrameEvent[6]
		{
			FrameEvent.NULL,
			FrameEvent.HP,
			FrameEvent.MP,
			FrameEvent.Rage,
			FrameEvent.Shield,
			FrameEvent.FxEffect
		};

		public List<FrameEventInfo> mEventList = new List<FrameEventInfo>();

		public List<AttribEventInfo> mAttribEventList = new List<AttribEventInfo>();

		public void AddRoleEvent(AttributeEvent netEvent)
		{
			Cfg_SkillEffect_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillEffect_Json.json") as Cfg_SkillEffect_JsonReader;
			PvpSceneModel sceneModel = Singleton<PvpSceneModel>.Ref();
			AttribEventInfo attribEventInfo = new AttribEventInfo();
			if (netEvent.Ty >= netAttribTypeToLocalAttribEvent.Length)
			{
				Debug.LogWarningFormat("AddRoleEvent Error, Error Event Type: {0}", netEvent.Ty);
			}
			attribEventInfo.attribEvent = netAttribTypeToLocalAttribEvent[netEvent.Ty];
			reader.DataInFile.TryGetValue(netEvent.Skeffcfgid, out attribEventInfo.SkillEffectData);
			if (SkillEffectCfgId == 0)
			{
				SkillEffectCfgId = netEvent.Skeffcfgid;
				SkillEffectData = attribEventInfo.SkillEffectData;
			}
			if (SkillEffectCfgId != netEvent.Skeffcfgid)
			{
				Debug.LogWarningFormat("SkillEffectPerform Waring! EffectCfgId not matched! Perform Cfg == {0}, Event Cfg == {1}", SkillEffectCfgId, netEvent.Skeffcfgid);
			}
			attribEventInfo.hurtState = netEvent.Strshowtype;
			attribEventInfo.installerCellID = netEvent.ShowInstaller;
			attribEventInfo.defender = Singleton<PvpSceneModel>.Ref().GetRole(netEvent.Defcell);
			if (attribEventInfo.defender != null)
			{
				attribEventInfo.DefendTeamIndex = sceneModel.GetMyTeam().TeamId.Equals(attribEventInfo.defender.TeamId) ? sceneModel.MyTeamIndex : sceneModel.OtherTeamIndex;
			}
			else
			{
				Team team = Singleton<PvpSceneModel>.Ref().GetTeam(netEvent.Defcell);
				if (team != null)
				{
					attribEventInfo.DefendTeamIndex = sceneModel.GetMyTeam().TeamId.Equals(team.TeamId) ? sceneModel.MyTeamIndex : sceneModel.OtherTeamIndex;
				}
			}
			int.TryParse(netEvent.Skillid, out attribEventInfo.Skillid);
			attribEventInfo.SkillUid = netEvent.Skillid;
			attribEventInfo.effectValue = (int)netEvent.Fvalue;
			attribEventInfo.ShowValue = (int)netEvent.Fvalueshow;
			if (attribEventInfo.attribEvent == FrameEvent.HP)
			{
				if (attribEventInfo.defender.Status == RoleStatus.Alive && attribEventInfo.effectValue == 0)
				{
					attribEventInfo.defender.Status = RoleStatus.Die;
				}
				else if (attribEventInfo.defender.Status == RoleStatus.Die && attribEventInfo.effectValue != 0)
				{
					attribEventInfo.defender.Status = RoleStatus.Alive;
				}
			}
			mAttribEventList.Add(attribEventInfo);
		}

		public void AddRoleEvent(StateEvent netEvent)
		{
			mEventList.Add(CreateStateEventInfo(netEvent));
		}

		public void AddCardEvent(StateEvent netEvent)
		{
			mEventList.Add(CreateStateEventInfo(netEvent));
		}

		// PORT: AddRoleEvent(StateEvent) and AddCardEvent(StateEvent) have identical bodies in the original; shared here.
		private static StateEventInfo CreateStateEventInfo(StateEvent netEvent)
		{
			StateEventInfo stateEventInfo = new StateEventInfo();
			stateEventInfo.attribEvent = FrameEvent.BUFF;
			if (netEvent.Ownerid.StartsWith("skill"))
			{
				stateEventInfo.OwnerType = StateOwnerType.Card;
			}
			else if (netEvent.Ownerid.Contains("_"))
			{
				stateEventInfo.OwnerType = StateOwnerType.Role;
				stateEventInfo.defender = Singleton<PvpSceneModel>.Ref().GetRole(netEvent.Ownerid);
			}
			else
			{
				stateEventInfo.OwnerType = StateOwnerType.Team;
			}
			int.TryParse(netEvent.Skillid, out stateEventInfo.Skillid);
			stateEventInfo.SkillUid = netEvent.Skillid;
			stateEventInfo.StateUId = netEvent.StateUid;
			stateEventInfo.StateCfgId = netEvent.Statecfgid;
			stateEventInfo.actionType = (StateActionType)netEvent.Ty;
			stateEventInfo.stackNum = netEvent.Stacknum;
			stateEventInfo.duration = Mathf.CeilToInt(netEvent.Duration);
			stateEventInfo.InstallId = netEvent.Installid;
			stateEventInfo.OwnerId = netEvent.Ownerid;
			stateEventInfo.Seqtypes = netEvent.Seqtype.ToList();
			stateEventInfo.Seqvalues = netEvent.Seqvalue.ToArray();
			stateEventInfo.Disable = netEvent.Disable == 1;
			return stateEventInfo;
		}

		public void AddCardEvent(CardGroupEvent netEvent)
		{
			PvpSceneModel sceneModel = Singleton<PvpSceneModel>.Ref();
			CardEventInfo cardEventInfo = new CardEventInfo();
			int.TryParse(netEvent.Skuid, out cardEventInfo.Skillid);
			cardEventInfo.SkillUid = netEvent.Skuid;
			cardEventInfo.teamType = (!netEvent.Teamid.Equals(sceneModel.GetMyTeam().TeamId)) ? TeamType.Other : TeamType.My;
			cardEventInfo.attribEvent = FrameEvent.Card;
			cardEventInfo.Cards = netEvent.Cards.ToList();
			mEventList.Add(cardEventInfo);
		}

		public void AddRoleEvent(ReplaceCellEvent netEvent)
		{
			ReplaceCellEventInfo replaceCellEventInfo = new ReplaceCellEventInfo();
			replaceCellEventInfo.SkillUid = netEvent.Skuid;
			replaceCellEventInfo.attribEvent = FrameEvent.ReplaceCell;
			replaceCellEventInfo._Event = netEvent;
			mEventList.Add(replaceCellEventInfo);
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Logic.Fight.StateEventInfo). All methods ported, incl. the .ctor field
// initializers.
// Revival: none needed.
using System.Collections.Generic;
using Game.Controller;
using Game.Model.PVP;
using Tools;
using UnityEngine;

namespace Game.Logic.Fight
{
	public class StateEventInfo : FrameEventInfo
	{
		public StateActionType actionType;

		public int stackNum;

		public int duration;

		public string InstallId;

		public string OwnerId;

		public StateOwnerType OwnerType;

		public string StateUId = "";

		public int StateCfgId = -1;

		public List<string> Seqtypes;

		public float[] Seqvalues;

		public bool Disable;

		public override void Play()
		{
			switch (OwnerType)
			{
			case StateOwnerType.Role:
			{
				State state = defender.ProcessBuff(this);
				UITools.DispatchMessage("RoleEvent.UpdateBuff", this, state);
				break;
			}
			case StateOwnerType.Card:
			{
				State state = Singleton<PvpCardBuffController>.Ref().ProcessBuff(this);
				UITools.DispatchMessage("CardEvent.UpdateBuffEvent", this, state);
				break;
			}
			case StateOwnerType.Team:
			{
				Team team = Singleton<PvpSceneModel>.Ref().GetTeam(OwnerId);
				if (team == null)
				{
					Debug.LogWarningFormat("ProcessBuff Error, Team not found, Team id == {0}", OwnerId);
					break;
				}
				State state = team.ProcessBuff(this);
				UITools.DispatchMessage("RoleEvent.UpdateTeamBuffEvent", this, state);
				break;
			}
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Controller.PvpCardBuffController). All methods ported. Revival: none needed.
using System.Collections.Generic;
using Game.Logic.Fight;
using Game.Model.PVP;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class PvpCardBuffController
	{
		private PvpCardModel _cardModel = Singleton<PvpCardModel>.Ref();

		public State ProcessBuff(StateEventInfo buff)
		{
			Game.Model.PVP.Card card = _cardModel.GetCard(buff.OwnerId);
			if (card != null)
			{
				return PvpBuffController.ProcessBuff(card.Buffs, buff);
			}
			_cardModel.AddCardBuffCache(buff);
			return null;
		}

		public List<State> GetBuffs(TeamType ty, string uid, string stateType)
		{
			Game.Model.PVP.Card card = _cardModel.GetCard(ty, uid);
			if (card != null)
			{
				return PvpBuffController.GetBuffsByType(card.Buffs, stateType);
			}
			return null;
		}

		public bool CheckBuffByTypes(RepeatedField<BState> states, string stateType)
		{
			if (states == null || states.Count == 0)
			{
				return false;
			}
			foreach (BState state in states)
			{
				foreach (string seqtype in state.Seqtype)
				{
					if (seqtype == stateType)
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool CheckBuffByTypesJustOne(TeamType ty, string uid, params string[] stateTypes)
		{
			Game.Model.PVP.Card card = _cardModel.GetCard(ty, uid);
			if (card == null)
			{
				return false;
			}
			foreach (State buff in card.Buffs)
			{
				if (PvpBuffController.CheckBuffByTypesJustOne(buff, stateTypes))
				{
					return true;
				}
			}
			return false;
		}

		public float GetBuffValue(TeamType ty, string uid, string stateType)
		{
			Game.Model.PVP.Card card = _cardModel.GetCard(ty, uid);
			if (card != null)
			{
				return PvpBuffController.GetBuffValue(card.Buffs, stateType);
			}
			return 1f;
		}

		public float GetBuffValueAdd(TeamType ty, string uid, string stateType)
		{
			Game.Model.PVP.Card card = _cardModel.GetCard(ty, uid);
			if (card != null)
			{
				return PvpBuffController.GetBuffValueAdd(card.Buffs, stateType);
			}
			return 0f;
		}

		public int GetBuffValueResult(float oldValue, float valueAdd1, float valueAdd2, float valueAdd3, float valueAdd4, float valueAdd5, float valueAdd6, float valueAdd7, float valueAdd8, float valueAdd9, float valueAdd10)
		{
			return Mathf.Max(0, Mathf.CeilToInt(oldValue + valueAdd1 + valueAdd2 + valueAdd3 + valueAdd4 + valueAdd5 + valueAdd6 + valueAdd7 + valueAdd8 + valueAdd9 + valueAdd10));
		}

		public int ResetCardPower(Game.Model.PVP.Card card, TeamType ty)
		{
			float roleLE13 = 0f;
			float roleLE13All = 0f;
			float roleLE14 = 0f;
			float roleLE14All = 0f;
			Game.Model.PVP.Role role = Singleton<PvpSceneModel>.Ref().GetRole(card.OwnerCellId);
			if (role != null)
			{
				roleLE13 = role.GetBuffValueAdd(StateType.AddSuffix("LE13", card.CfgSkillType));
				roleLE13All = role.GetBuffValueAdd(StateType.AddSuffix("LE13", 0));
				roleLE14 = role.GetBuffValueAdd(StateType.AddSuffix("LE14", card.CfgSkillType));
				roleLE14All = role.GetBuffValueAdd(StateType.AddSuffix("LE14", 0));
			}
			float teamLE13 = 0f;
			float teamLE13All = 0f;
			float teamLE14 = 0f;
			float teamLE14All = 0f;
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam != null)
			{
				teamLE13 = myTeam.GetBuffValueAdd(StateType.AddSuffix("LE13", card.CfgSkillType));
				teamLE13All = myTeam.GetBuffValueAdd(StateType.AddSuffix("LE13", 0));
				teamLE14 = myTeam.GetBuffValueAdd(StateType.AddSuffix("LE14", card.CfgSkillType));
				teamLE14All = myTeam.GetBuffValueAdd(StateType.AddSuffix("LE14", 0));
			}
			float cardLE13 = GetBuffValueAdd(ty, card.Id, StateType.AddSuffix("LE13", card.CfgSkillType));
			float cardLE13All = GetBuffValueAdd(ty, card.Id, StateType.AddSuffix("LE13", 0));
			float cardLE14 = GetBuffValueAdd(ty, card.Id, StateType.AddSuffix("LE14", card.CfgSkillType));
			float cardLE14All = GetBuffValueAdd(ty, card.Id, StateType.AddSuffix("LE14", 0));
			int power = GetBuffValueResult(card.ServerPower, cardLE13, cardLE13All, roleLE13, roleLE13All, teamLE13, teamLE13All, cardLE14, cardLE14All, teamLE14, teamLE14All);
			card.Power = Mathf.Max(0, Mathf.CeilToInt((float)power + roleLE14 + roleLE14All));
			return card.Power;
		}
	}
}

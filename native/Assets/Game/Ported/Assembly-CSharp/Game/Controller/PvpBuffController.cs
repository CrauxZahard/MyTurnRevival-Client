// Ported from the 2.1 arm64 build (Game.Controller.PvpBuffController incl. <>c__DisplayClass2_0, 4_0, 5_0, 6_0, 8_0,
// 9_0, 10_0, 11_0, 12_0, 14_0, 15_0, written as lambdas). All methods ported. Revival: none needed.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Logic.Fight;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class PvpBuffController
	{
		public static State FixBuffData(StateEventInfo buff)
		{
			State state = new State();
			state.Uid = buff.StateUId;
			state.Installer = buff.InstallId;
			state.Owner = buff.OwnerId;
			state.NowStack = buff.stackNum;
			state.NowDuration = buff.duration;
			state.StateCfgId = buff.StateCfgId;
			state.Seqtypes = buff.Seqtypes;
			state.Seqvalues = buff.Seqvalues;
			state.Disable = buff.Disable;
			return state;
		}

		private static void UpdateBuffData(State buff, State newBuff)
		{
			buff.Installer = newBuff.Installer;
			buff.Owner = newBuff.Owner;
			buff.NowStack = newBuff.NowStack;
			buff.NowDuration = newBuff.NowDuration;
			buff.StateCfgId = newBuff.StateCfgId;
			buff.Seqtypes = newBuff.Seqtypes;
			buff.Seqvalues = newBuff.Seqvalues;
			buff.Disable = newBuff.Disable;
		}

		public static State ProcessBuff(List<State> buffs, StateEventInfo stateEventInfo)
		{
			State buff = null;
			if (buffs != null && stateEventInfo != null)
			{
				buff = buffs.Find((State s) => s.Uid.Equals(stateEventInfo.StateUId));
				switch (stateEventInfo.actionType)
				{
				case StateActionType.Add:
					if (buff == null)
					{
						buff = FixBuffData(stateEventInfo);
						if (CheckEquip(buff.StateCfgId))
						{
							buffs.Insert(0, buff);
						}
						else
						{
							buffs.Add(buff);
						}
						AddBuffEffect(stateEventInfo, buff);
					}
					break;
				case StateActionType.Set:
					if (buff != null)
					{
						UpdateBuffData(buff, FixBuffData(stateEventInfo));
					}
					break;
				case StateActionType.Del:
					if (buff != null)
					{
						RemoveBuffEffect(buff);
						buffs.Remove(buff);
					}
					break;
				}
			}
			return buff;
		}

		public static bool CheckEquip(int id)
		{
			Cfg_SkillState_JsonData value = null;
			if ((Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillState_Json.json") as Cfg_SkillState_JsonReader).DataInFile.TryGetValue(id, out value))
			{
				return value.mark == 5;
			}
			return false;
		}

		public static State GetBuffsByUID(List<State> buffs, string UID)
		{
			if (buffs == null)
			{
				return null;
			}
			return buffs.Find((State s) => UID.Equals(s.Uid));
		}

		public static State GetBuffsStateID(List<State> buffs, int stateID)
		{
			if (buffs == null)
			{
				return null;
			}
			return buffs.Find((State s) => stateID == s.StateCfgId);
		}

		public static int GetBuffsStateNum(List<State> buffs, int stateID)
		{
			if (buffs == null)
			{
				return 0;
			}
			State state = buffs.Find((State s) => stateID == s.StateCfgId);
			if (state == null)
			{
				return 0;
			}
			return state.NowStack;
		}

		public static int GetStateTypeCount(List<State> buffs, string stateType)
		{
			if (buffs == null)
			{
				return 0;
			}
			// as the original: Nullable<int>.Value (throws if the list were null, which FindAll never returns)
			return (GetBuffsByType(buffs, stateType)?.Count).Value;
		}

		public static List<State> GetBuffsByType(List<State> buffs, string stateType)
		{
			if (buffs == null)
			{
				return null;
			}
			Predicate<string> match = null;
			return buffs.FindAll(delegate(State s)
			{
				if (match == null)
				{
					match = (string t) => stateType.Equals(t);
				}
				if (s.Seqtypes == null)
				{
					return false;
				}
				return s.Seqtypes.Find(match) != null;
			});
		}

		public static bool CheckBuffByTypes(State buff, params string[] stateTypes)
		{
			if (buff.Seqtypes.Count != stateTypes.Length)
			{
				return false;
			}
			for (int i = 0; i < stateTypes.Length; i++)
			{
				string stateType = stateTypes[i];
				if (buff.Seqtypes != null && buff.Seqtypes.Find((string t) => stateType.Equals(t)) == null)
				{
					return false;
				}
			}
			return true;
		}

		public static bool CheckBuffByTypesJustOne(State buff, params string[] stateTypes)
		{
			if (buff == null)
			{
				return false;
			}
			for (int i = 0; i < stateTypes.Length; i++)
			{
				string stateType = stateTypes[i];
				if (buff.Seqtypes != null && buff.Seqtypes.Find((string t) => stateType.Equals(t)) != null)
				{
					return true;
				}
			}
			return false;
		}

		public static bool CheckBuffByTypesJustOne(List<State> buffs, params string[] stateTypes)
		{
			if (buffs == null)
			{
				return false;
			}
			for (int i = 0; i < stateTypes.Length; i++)
			{
				string stateType = stateTypes[i];
				Predicate<string> match = null;
				foreach (State buff in buffs)
				{
					if (buff.Seqtypes == null)
					{
						continue;
					}
					if (match == null)
					{
						match = (string t) => stateType.Equals(t);
					}
					if (buff.Seqtypes.Find(match) != null)
					{
						return true;
					}
				}
			}
			return false;
		}

		public static float GetBuffValueByType(List<State> buffsData, string stateType)
		{
			if (buffsData == null)
			{
				return 0f;
			}
			float value = 0f;
			List<State> buffs = GetBuffsByType(buffsData, stateType);
			if (buffs != null)
			{
				buffs.ForEach(delegate(State s)
				{
					for (int i = 0; i < s.Seqtypes.Count; i++)
					{
						if (stateType.Equals(s.Seqtypes[i]))
						{
							if (!s.Disable)
							{
								value = s.Seqvalues[i];
							}
							break;
						}
					}
				});
			}
			return value;
		}

		public static float GetBuffValueByType(RepeatedField<BState> buffsData, string stateType)
		{
			if (buffsData == null)
			{
				return 0f;
			}
			float value = 0f;
			foreach (BState buff in buffsData)
			{
				int count = buff.Seqtype.Count;
				for (int i = 0; i < count; i++)
				{
					if (stateType.Equals(buff.Seqtype[i]))
					{
						if (buff.Disable != 1)
						{
							value = buff.Seqvalue[i];
						}
						break;
					}
				}
			}
			return value;
		}

		public static float GetBuffValue(List<State> buffsData, string stateType)
		{
			if (buffsData == null)
			{
				return 0f;
			}
			float value = 1f;
			List<State> buffs = GetBuffsByType(buffsData, stateType);
			if (buffs != null)
			{
				buffs.ForEach(delegate(State s)
				{
					int count = s.Seqtypes.Count;
					for (int i = 0; i < count; i++)
					{
						if (stateType.Equals(s.Seqtypes[i]) && !s.Disable)
						{
							float factor = s.Seqvalues[i] * (float)s.NowStack + 1f;
							value *= Mathf.Clamp(factor, 0f, factor);
						}
					}
				});
			}
			return value;
		}

		public static float GetBuffValueAdd(List<State> buffsData, string stateType)
		{
			if (buffsData == null)
			{
				return 0f;
			}
			float value = 0f;
			List<State> buffs = GetBuffsByType(buffsData, stateType);
			if (buffs != null)
			{
				buffs.ForEach(delegate(State s)
				{
					int count = s.Seqtypes.Count;
					for (int i = 0; i < count; i++)
					{
						if (stateType.Equals(s.Seqtypes[i]) && !s.Disable)
						{
							value += s.Seqvalues[i] * (float)s.NowStack;
						}
					}
				});
			}
			return value;
		}

		private static void AddBuffEffect(StateEventInfo stateEventInfo, State buff)
		{
			if (stateEventInfo.OwnerType == StateOwnerType.Role)
			{
				CreateStateEffect4Role(buff);
				CreateStateEffect4CardOfRole(buff);
			}
		}

		private static void RemoveBuffEffect(State buff)
		{
			if (buff != null && buff.StateEffectObj != null)
			{
				buff.StateEffectObj.DoRecycle();
				buff.StateEffectObj = null;
			}
			RemoveBuffEffectCardOfRole(buff);
		}

		private static void RemoveBuffEffectCardOfRole(State buff)
		{
			List<Game.Model.PVP.Card> cards = Singleton<PvpCardModel>.Ref().GetCardsByCellID(TeamType.My, buff.Owner);
			if (cards == null || cards.Count < 1)
			{
				return;
			}
			foreach (Game.Model.PVP.Card card in cards)
			{
				if ((object)card.CardView != null)
				{
					card.CardView.FxRm(buff);
				}
			}
		}

		public static void CreateStateEffect4Card(State buff)
		{
		}

		public static void CreateStateEffect4CardOfRole(State buff)
		{
			List<Game.Model.PVP.Card> cards = Singleton<PvpCardModel>.Ref().GetCardsByCellID(TeamType.My, buff.Owner);
			if (cards == null)
			{
				return;
			}
			foreach (Game.Model.PVP.Card card in cards)
			{
				// plain C# null check on the view (not UnityEngine.Object ==), as the original
				if (card.Owner != 0 && (object)card.CardView != null)
				{
					card.CardView.FxAdd(buff);
				}
			}
		}

		public static void CreateStateEffect4Role(State buff)
		{
			Game.Model.PVP.Role role = Singleton<PvpSceneModel>.Ref().GetRole(buff.Owner);
			if (role == null || role.heroPos == null)
			{
				return;
			}
			Cfg_SkillState_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillState_Json.json") as Cfg_SkillState_JsonReader).DataInFile.TryGetValue(buff.StateCfgId, out value);
			if (value == null || value.hide == 1)
			{
				return;
			}
			if (buff.StateEffectObj != null)
			{
				buff.StateEffectObj.DoRecycle();
				buff.StateEffectObj = null;
			}
			string lastingFx = value.GetLastingFx(GetBuffInstallerSkinID(buff.Installer), role.SpecialStateFlag);
			if (string.IsNullOrEmpty(lastingFx))
			{
				return;
			}
			RecycleAsset fx = AssetBundleManager.Instance.LoadPrefab<RecycleAsset>(lastingFx);
			if (fx == null)
			{
				return;
			}
			fx.gameObject.SetActive(Singleton<DebugModel>.Ref().IsShowFx);
			buff.StateEffectObj = fx;
			role.heroPos.BindFx(fx.gameObject);
		}

		private static int GetBuffInstallerSkinID(string installer)
		{
			if (string.IsNullOrEmpty(installer))
			{
				return 0;
			}
			Game.Model.PVP.Role role = Singleton<PvpSceneModel>.Ref().GetRole(installer);
			if (role == null)
			{
				return 0;
			}
			return role.SkinID;
		}
	}
}

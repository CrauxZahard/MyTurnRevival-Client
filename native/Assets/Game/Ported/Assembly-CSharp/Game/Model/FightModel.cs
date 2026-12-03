// Ported from the 2.1 arm64 build (Game.Model.FightModel). All methods ported. Revival: none needed.
using System.Collections.Generic;
using Game.Controller;
using Game.Logic.Fight;
using Game.UI.Logic;
using Google.Protobuf.WellKnownTypes;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Model
{
	public class FightModel
	{
		public string mTrigger = "";

		public Queue<FightPerform> mFightPerformTable = new Queue<FightPerform>();

		private Dictionary<string, FightPerform> mBuildingPerformTable = new Dictionary<string, FightPerform>();

		public LinkedList<FightPerform> mPlayingPerformTable = new LinkedList<FightPerform>();

		private Stack<FightFragment> mFightFragmentStack = new Stack<FightFragment>();

		private bool IsSingleDamagePerform;

		private readonly Queue<Any> FrameMsgList = new Queue<Any>();

		public FightModel()
		{
			PushFightFrament(FightFragment.None);
		}

		public FightFragment fightFragment
		{
			get
			{
				return mFightFragmentStack.Peek();
			}
		}

		public void PushFightFrament(FightFragment fragment)
		{
			mFightFragmentStack.Push(fragment);
		}

		public FightFragment PopFightFrament()
		{
			return mFightFragmentStack.Pop();
		}

		public FightPerform CreatePerform(string SkillUid, int SkillCfgid)
		{
			FightPerform value = null;
			if (mBuildingPerformTable.TryGetValue(SkillUid, out value))
			{
				Debug.LogWarningFormat("Perform has the same key! Skilluid == {0}: Old one(SkillCfgid == {1}), New one(SkillCfgid == {2})", SkillUid, value.SkillCfgId, SkillCfgid);
				return null;
			}
			value = new FightPerform();
			FightFragment fragment = fightFragment;
			value.SkillUid = SkillUid;
			value.SkillCfgId = SkillCfgid;
			value.IsSkillPerform = fragment == FightFragment.None || fragment == FightFragment.Normal;
			mBuildingPerformTable.Add(SkillUid, value);
			mFightPerformTable.Enqueue(value);
			return value;
		}

		public void AddEvent(AttributeEvent _event)
		{
			FightPerform value = null;
			if (mBuildingPerformTable.TryGetValue(_event.Skillid, out value))
			{
				value.AddRoleEvent(_event);
				return;
			}
			value = CreatePerform(_event.Skillid, _event.Skcfgid);
			if (value != null)
			{
				value.AddRoleEvent(_event);
				FinishBuildPerform(_event.Skillid, _event.Atkcell);
				value.IsSkillPerform = false;
				Singleton<FightController>.Ref().TryPlayFight();
			}
		}

		public void AddEvent(StateEvent _event)
		{
			FightPerform value = null;
			bool created = false;
			if (!mBuildingPerformTable.TryGetValue(_event.Skillid, out value))
			{
				value = CreatePerform(_event.Skillid, _event.Skcfgid);
				if (value == null)
				{
					return;
				}
				value.AttackerUid = _event.Installid;
				created = true;
			}
			if (_event.Ownerid.Contains("skill"))
			{
				value.AddCardEvent(_event);
			}
			else
			{
				value.AddRoleEvent(_event);
			}
			if (created)
			{
				FinishBuildPerform(_event.Skillid, "");
				Singleton<FightController>.Ref().TryPlayFight();
			}
		}

		public void AddEvent(CardGroupEvent _event)
		{
			FightPerform value = null;
			if (mBuildingPerformTable.TryGetValue(_event.Skuid, out value))
			{
				value.AddCardEvent(_event);
				return;
			}
			value = CreatePerform(_event.Skuid, 0);
			if (value != null)
			{
				value.AddCardEvent(_event);
				FinishBuildPerform(_event.Skuid, "");
				Singleton<FightController>.Ref().TryPlayFight();
			}
		}

		public void AddEvent(ReplaceCellEvent _event)
		{
			FightPerform value = null;
			if (mBuildingPerformTable.TryGetValue(_event.Skuid, out value))
			{
				value.AddRoleEvent(_event);
				return;
			}
			value = CreatePerform(_event.Skuid, 0);
			if (value != null)
			{
				value.AddRoleEvent(_event);
				FinishBuildPerform(_event.Skuid, "");
				Singleton<FightController>.Ref().TryPlayFight();
			}
		}

		public void FinishBuildPerform(string SkillUid, string atkCell)
		{
			FightPerform value = null;
			if (mBuildingPerformTable.TryGetValue(SkillUid, out value))
			{
				value.AttackerUid = atkCell;
				value.Step = PerformStep.BuildCompleted;
				mBuildingPerformTable.Remove(SkillUid);
				Singleton<FightController>.Ref().TryPlayFight();
			}
			else
			{
				Debug.LogWarningFormat("FinishPerform can't find perform! Skilluid == {0}", SkillUid);
			}
		}

		public void BeginDamage(string skillUid, int skillEffectId, long damageUid)
		{
			IsSingleDamagePerform = false;
			FightPerform value = null;
			if (!mBuildingPerformTable.TryGetValue(skillUid, out value))
			{
				IsSingleDamagePerform = true;
				value = CreatePerform(skillUid, 0);
				if (value == null)
				{
					return;
				}
			}
			value.CreateOrGetBuildingSkillEffectPerform(damageUid);
		}

		public void EndDamage(string skillUid, int skillEffectId, long damageUid)
		{
			FightPerform value = null;
			if (mBuildingPerformTable.TryGetValue(skillUid, out value))
			{
				if (value != null)
				{
					value.FinishBuildingSkillEffectPerform();
					if (IsSingleDamagePerform)
					{
						FinishBuildPerform(skillUid, "");
						Singleton<FightController>.Ref().TryPlayFight();
						IsSingleDamagePerform = false;
					}
				}
				else
				{
					Debug.LogWarningFormat("EndDamage Perform == null! skillUid == '{0}'", skillUid);
				}
			}
			else
			{
				Debug.LogWarningFormat("No Perform Skilluid == '{0}'", skillUid);
			}
		}

		public bool HasBuildingPerform()
		{
			return mBuildingPerformTable.Count != 0;
		}

		public void PrepareToPlay(bool IsPlayAll = false)
		{
			if (IsPlayAll)
			{
				while (mFightPerformTable.Count != 0)
				{
					if (PvpScene.Instance != null)
					{
						PvpScene.Instance.SetState(PvpScene.SceneState.FightShow);
					}
					mPlayingPerformTable.AddLast(mFightPerformTable.Dequeue());
				}
			}
			else if (mFightPerformTable.Count != 0)
			{
				if (PvpScene.Instance != null)
				{
					PvpScene.Instance.SetState(PvpScene.SceneState.FightShow);
				}
				mPlayingPerformTable.AddLast(mFightPerformTable.Dequeue());
			}
		}

		public Queue<Any> GetFrameMsgList()
		{
			return FrameMsgList;
		}

		public bool HasFrameMsg()
		{
			return FrameMsgList.Count != 0;
		}

		public void EnqueueFrameMsg(Any msg)
		{
			FrameMsgList.Enqueue(msg);
		}

		public Any DequeueFrameMsg()
		{
			return FrameMsgList.Dequeue();
		}

		public void Clear()
		{
			mFightPerformTable.Clear();
			mBuildingPerformTable.Clear();
			foreach (FightPerform item in mPlayingPerformTable)
			{
				item.OnDispose();
			}
			mPlayingPerformTable.Clear();
			mFightFragmentStack.Clear();
			PushFightFrament(FightFragment.None);
			FrameMsgList.Clear();
		}

		public void ClearMsg()
		{
			FrameMsgList.Clear();
		}
	}
}

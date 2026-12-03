// Ported from the 2.1 arm64 build (Game.Logic.Fight.FightPerform). All methods ported, incl. the .ctor field initializers.
// Revival: none needed.
using System.Collections.Generic;
using Game.Controller;
using Game.UI.Logic;
using Protocol;
using Tools;

namespace Game.Logic.Fight
{
	public class FightPerform
	{
		public List<SkillEffectPerform> mSkillEffectPerformList = new List<SkillEffectPerform>();

		private SkillEffectPerform mBuildingSkillEffectPerform;

		public string SkillUid = "";

		public int SkillCfgId;

		public string AttackerUid = "";

		public bool IsSkillPerform = true;

		public PerformStep Step;

		public FightSkillPerformPlayer skillPerformController;

		public SkillEffectPerform CreateOrGetBuildingSkillEffectPerform(long DamageUid = 0L)
		{
			if (mBuildingSkillEffectPerform != null && (DamageUid == 0 || mBuildingSkillEffectPerform.DamageUid == DamageUid))
			{
				return mBuildingSkillEffectPerform;
			}
			mBuildingSkillEffectPerform = new SkillEffectPerform();
			mBuildingSkillEffectPerform.SkillUid = SkillUid;
			mBuildingSkillEffectPerform.DamageUid = DamageUid;
			mBuildingSkillEffectPerform.IsSingleEffectPerform = DamageUid == 0;
			mSkillEffectPerformList.Add(mBuildingSkillEffectPerform);
			return mBuildingSkillEffectPerform;
		}

		public void FinishBuildingSkillEffectPerform()
		{
			mBuildingSkillEffectPerform = null;
		}

		public void AddRoleEvent(AttributeEvent netEvent)
		{
			SkillEffectPerform perform = CreateOrGetBuildingSkillEffectPerform();
			perform.AddRoleEvent(netEvent);
			if (perform.DamageUid == 0)
			{
				mBuildingSkillEffectPerform = null;
			}
		}

		public void AddRoleEvent(StateEvent netEvent)
		{
			SkillEffectPerform perform = CreateOrGetBuildingSkillEffectPerform();
			perform.AddRoleEvent(netEvent);
			if (perform.DamageUid == 0)
			{
				mBuildingSkillEffectPerform = null;
			}
		}

		public void AddCardEvent(StateEvent netEvent)
		{
			SkillEffectPerform perform = CreateOrGetBuildingSkillEffectPerform();
			perform.AddCardEvent(netEvent);
			if (perform.DamageUid == 0)
			{
				mBuildingSkillEffectPerform = null;
			}
		}

		public void AddCardEvent(CardGroupEvent netEvent)
		{
			SkillEffectPerform perform = CreateOrGetBuildingSkillEffectPerform();
			perform.AddCardEvent(netEvent);
			if (perform.DamageUid == 0)
			{
				mBuildingSkillEffectPerform = null;
			}
		}

		public void AddRoleEvent(ReplaceCellEvent netEvent)
		{
			SkillEffectPerform perform = CreateOrGetBuildingSkillEffectPerform();
			perform.AddRoleEvent(netEvent);
			if (perform.DamageUid == 0)
			{
				mBuildingSkillEffectPerform = null;
			}
		}

		public bool PlayOrignPerform()
		{
			skillPerformController = FightSkillPerformPlayer.Create(this);
			return skillPerformController != null;
		}

		public bool OnPlaying()
		{
			switch (Step)
			{
			case PerformStep.BuildCompleted:
				skillPerformController = FightSkillPerformPlayer.Create(this);
				if (skillPerformController != null)
				{
					Step = PerformStep.PlayingOrignPerform;
				}
				return false;
			case PerformStep.PlayingOrignPerform:
				if (skillPerformController != null && skillPerformController.Update())
				{
					skillPerformController = null;
					Step = PerformStep.PlayEnd;
				}
				return false;
			case PerformStep.PlayEnd:
				Singleton<FightController>.Ref().TryPlayFight();
				PvpScene.Instance.PopState();
				return true;
			default:
				return false;
			}
		}

		public void OnDispose()
		{
			if (skillPerformController != null)
			{
				skillPerformController.OnDispose();
			}
		}
	}
}

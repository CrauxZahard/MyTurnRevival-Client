// Ported from the 2.1 arm64 build (Game.Model.PVP.PvpSuperSkillModel incl. SuperSkillExecuteStatus, SuperSkill). All methods ported.
// Revival: none needed.
using System.Collections.Generic;
using Game.Controller;
using Tools;
using UnityEngine;

namespace Game.Model.PVP
{
	public class PvpSuperSkillModel : BaseModel
	{
		public enum SuperSkillExecuteStatus
		{
			None = 0,
			Select = 1,
			Finish = 2
		}

		public class SuperSkill
		{
			public Role Owner { get; set; }

			public string SuperSkillId { get; set; }

			public string SuperSkillCfgId { get; set; }

			public CardType SuperSkillCardType { get; set; }

			public Card CardData { get; set; }

			public void ExecuteSuperSkill(Role targetRole = null)
			{
				PvpSceneController sceneController = Singleton<PvpSceneController>.Ref();
				if (targetRole != null)
				{
					sceneController.ReqUseCardEvent(SuperSkillId, Owner.TeamId, Owner.CellId, targetRole.TeamId, targetRole.CellId);
				}
				else
				{
					sceneController.ReqUseCardEvent(SuperSkillId, Owner.TeamId, Owner.CellId, "", "");
				}
			}
		}

		private static SuperSkill _selectSuperSkill;

		private static List<Role> _selectRoles;

		private static List<Role> _selectTargets = new List<Role>();

		public static void SetSelectSkill(SuperSkill skill)
		{
			_selectSuperSkill = skill;
		}

		public static void ClearSelectSkill()
		{
			_selectSuperSkill = null;
			ClearSetSelectRoles();
		}

		public static SuperSkill GetSelectSkill()
		{
			return _selectSuperSkill;
		}

		public static List<Role> GetSelectRoles()
		{
			return _selectRoles;
		}

		public static void SetSelectRoles(List<Role> roles)
		{
			_selectRoles = roles;
		}

		public static List<Role> GetSelectTargets()
		{
			return _selectTargets;
		}

		public static void SetSelectTargets(List<Role> targets)
		{
			if (_selectTargets != null)
			{
				_selectTargets.Clear();
				_selectTargets.AddRange(targets);
			}
		}

		public static void ClearSetSelectRoles()
		{
			if (_selectRoles != null)
			{
				_selectRoles.Clear();
			}
			_selectRoles = null;
			if (_selectTargets != null)
			{
				_selectTargets.Clear();
			}
		}

		public static void ResetRoleLayer()
		{
			Singleton<PvpCardController>.Ref().CheckCardPower();
			if (GetSelectRoles() == null)
			{
				return;
			}
			foreach (Role role in GetSelectRoles())
			{
				PvpFightRoot.ChangeLayer(role.heroPos.Actor.gameObject, LayerMask.NameToLayer("Default"));
				if (role.heroPos.ReadyFx2 != null)
				{
					Transform[] children = role.heroPos.ReadyFx2.GetComponentsInChildren<Transform>();
					for (int i = 0; i < children.Length; i++)
					{
						if (children[i].gameObject.layer != LayerMask.NameToLayer("UI"))
						{
							children[i].gameObject.layer = LayerMask.NameToLayer("Default");
						}
					}
				}
				Canvas canvas = role.heroPos.heroBar.GetComponent<Canvas>();
				if (canvas != null)
				{
					canvas.sortingOrder = 10;
				}
				role.heroPos.heroBar.superSkillTap.EnableSuperSkillButton(true);
			}
		}

		public static void SetRoleLayer()
		{
			Singleton<PvpCardController>.Ref().HideCardPower();
			if (GetSelectRoles() == null)
			{
				return;
			}
			foreach (Role role in GetSelectRoles())
			{
				PvpFightRoot.ChangeLayer(role.heroPos.Actor.gameObject, LayerMask.NameToLayer("SelectTarget"));
				if (role.heroPos.ReadyFx2 != null)
				{
					Transform[] children = role.heroPos.ReadyFx2.GetComponentsInChildren<Transform>();
					for (int i = 0; i < children.Length; i++)
					{
						if (children[i].gameObject.layer != LayerMask.NameToLayer("UI"))
						{
							children[i].gameObject.layer = LayerMask.NameToLayer("SelectTarget");
						}
					}
				}
				Canvas canvas = role.heroPos.heroBar.GetComponent<Canvas>();
				if (canvas != null)
				{
					canvas.sortingOrder = 21;
				}
				role.heroPos.heroBar.superSkillTap.EnableSuperSkillButton(false);
			}
		}
	}
}

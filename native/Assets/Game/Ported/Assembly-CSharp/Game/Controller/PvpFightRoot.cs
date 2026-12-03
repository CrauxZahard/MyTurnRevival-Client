// Ported from the 2.1 arm64 build (Game.Controller.PvpFightRoot incl. <>c__DisplayClass20_0).
// All methods ported. Revival: none needed.
using System;
using Game.Model.PVP;
using Google.Protobuf.Collections;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class PvpFightRoot : MonoBehaviour
	{
		public float PositionSpacing = 1.6f;

		public HeroPos[] heroPositions;

		public BoxCollider2D MyAllTarget;

		public BoxCollider2D MyRandomTarget;

		public BoxCollider2D OtherAllTarget;

		public BoxCollider2D OtherRandomTarget;

		public Transform MyAllTargetAnim;

		public Transform MyAllTargetAnimEnd;

		public Transform MyRandomTargetAnim;

		public Transform MyRandomTargetAnimEnd;

		public Transform OtherAllTargetAnim;

		public Transform OtherAllTargetAnimEnd;

		public Transform OtherRandomTargetAnim;

		public Transform OtherRandomTargetAnimEnd;

		private const int MAX_TEAM_HERO_COUNT = 4;

		public void Init()
		{
			if (heroPositions.Length != 8)
			{
				Debug.LogWarning("do not have 8 hero position,check the scene file!");
				return;
			}
			Team[] teamList = Singleton<PvpSceneModel>.Ref().teamList;
			if (teamList == null || teamList.Length < 1)
			{
				return;
			}
			for (int i = 0; i < teamList.Length; i++)
			{
				Role[] roles = teamList[i].Roles;
				for (int j = 0; j < roles.Length; j++)
				{
					Role role = roles[j];
					if (role == null)
					{
						continue;
					}
					if (role.Pos < heroPositions.Length)
					{
						heroPositions[role.Pos].LoadRole(role, role.Pos > 3);
					}
					else
					{
						Debug.LogWarning(string.Format("role id: {0}, teamIndex {1}, has wrong position:{2}", role.Id, i, role.Pos));
					}
				}
			}
		}

		public static void ChangeLayer(GameObject root, int layer)
		{
			int uiLayer = LayerMask.NameToLayer("UI");
			if (root.layer == uiLayer)
			{
				return;
			}
			root.layer = layer;
			for (int i = 0; i < root.transform.childCount; i++)
			{
				ChangeLayer(root.transform.GetChild(i).gameObject, layer);
			}
		}

		public Transform GetSuperSkillTarget(CardType ty)
		{
			switch (ty)
			{
			case CardType.SkillAll:
			case CardType.OtherAll:
				return OtherAllTargetAnim;
			case CardType.OtherRandom:
				return OtherRandomTargetAnim;
			case CardType.MyAll:
				return MyAllTargetAnim;
			default:
				return null;
			}
		}

		public void PlaySuperSkillTargetEnd(CardType ty)
		{
			Transform target = null;
			switch (ty)
			{
			case CardType.SkillAll:
			case CardType.OtherAll:
				target = OtherAllTargetAnimEnd;
				break;
			case CardType.OtherRandom:
				target = OtherRandomTargetAnimEnd;
				break;
			case CardType.MyAll:
				target = MyAllTargetAnimEnd;
				break;
			}
			if (target != null)
			{
				target.gameObject.SetActive(true);
			}
		}

		public void SetHerosActive(bool active = true)
		{
			for (int i = 0; i < heroPositions.Length; i++)
			{
				heroPositions[i].gameObject.SetActive(active);
			}
		}

		public void MovePosition(RepeatedField<string> roleuids)
		{
			if (roleuids == null || roleuids.Count < 1)
			{
				return;
			}
			for (int i = 0; i < roleuids.Count; i++)
			{
				string uid = roleuids[i];
				if (string.IsNullOrEmpty(uid))
				{
					continue;
				}
				int index = Array.FindIndex(heroPositions, (HeroPos h) => h != null && h.bindRole != null && uid.Equals(h.bindRole.UID));
				if (index != -1)
				{
					MovePosition(heroPositions[index], i);
				}
			}
		}

		private void MovePosition(HeroPos heroPos, int index)
		{
			if (heroPos == null || index < 0 || index > 3)
			{
				return;
			}
			Vector3 position = new Vector3(PositionSpacing * (float)(2 - index), 0f, (float)index * -0.001f);
			heroPos.transform.localPosition = position;
		}
	}
}

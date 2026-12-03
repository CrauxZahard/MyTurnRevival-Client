// Ported from the 2.1 arm64 build (Game.Model.Battle.Info.Role). All methods ported, incl. the .ctor initializers.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Game.Model.Battle.Info
{
	public class Role : SlotNode
	{
		public int MaxHP;

		public int CurHP;

		public Vector3[] PosSelfs = new Vector3[4];

		public List<BattleModel.ERoleStat> Statuss = new List<BattleModel.ERoleStat>();

		public Dictionary<string, GameObject> GObjects = new Dictionary<string, GameObject>();

		public Role(GameObject slot)
			: base(slot)
		{
		}

		public void SwitchStatus(BattleModel.ERoleStat status)
		{
			Animator.SetInteger("status", (int)status);
		}

		public void SwitchStatus()
		{
			if (Statuss.Count != 0)
			{
				Animator.SetInteger("status", (int)Statuss[0]);
			}
		}

		// The behaviour node (a PlayableDirector object) is kept under the key "CMD_BEHAVIOR"; a new one stops the old one.
		public void AddBehaviorNode(GameObject go)
		{
			if (GObjects.ContainsKey(BattleModel.ECmdAttr.CMD_BEHAVIOR.ToString()))
			{
				GameObject old = GObjects[BattleModel.ECmdAttr.CMD_BEHAVIOR.ToString()];
				if ((bool)old)
				{
					old.GetComponent<PlayableDirector>().Stop();
				}
				GObjects.Remove(BattleModel.ECmdAttr.CMD_BEHAVIOR.ToString());
			}
			if ((bool)go)
			{
				GObjects.Add(BattleModel.ECmdAttr.CMD_BEHAVIOR.ToString(), go);
			}
		}

		public bool IsCanBehavior()
		{
			if (GObjects.ContainsKey(BattleModel.ECmdAttr.CMD_BEHAVIOR.ToString()))
			{
				GameObject go = GObjects[BattleModel.ECmdAttr.CMD_BEHAVIOR.ToString()];
				if ((bool)go)
				{
					return go.GetComponent<PlayableDirector>().time != 0.0;
				}
			}
			return true;
		}

		public bool IsEqualBehavior(GameObject go)
		{
			if (GObjects.ContainsKey(BattleModel.ECmdAttr.CMD_BEHAVIOR.ToString()))
			{
				return GObjects[BattleModel.ECmdAttr.CMD_BEHAVIOR.ToString()] == go;
			}
			return false;
		}
	}
}

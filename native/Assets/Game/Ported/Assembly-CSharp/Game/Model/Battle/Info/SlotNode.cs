// Ported from the 2.1 arm64 build (Game.Model.Battle.Info.SlotNode). All methods ported.
using UnityEngine;

namespace Game.Model.Battle.Info
{
	public class SlotNode
	{
		public GameObject Slot;

		public GameObject Scale;

		public GameObject Rotate;

		public GameObject Container;

		public GameObject RoleModel;

		public Animator Animator;

		public SlotNode(GameObject slot)
		{
			Slot = slot;
			Scale = Slot.transform.Find("Scale").gameObject;
			Rotate = Slot.transform.Find("Scale/Rotate").gameObject;
			Container = Slot.transform.Find("Scale/Rotate/Container").gameObject;
			RoleModel = Slot.transform.Find("Scale/Rotate/Container/RoleModel").gameObject;
			Animator = RoleModel.GetComponent<Animator>();
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Model.BindInfo). All methods ported, incl. the .ctor field initializers.
// Revival: none needed.
using Game.Model.PVP;
using UnityEngine;

namespace Game.Model
{
	public class BindInfo : MonoBehaviour
	{
		public enum BindPosition
		{
			HeadBip = 0,
			MiddleBip = 1,
			LogicPositon = 2
		}

		public enum BindZOffset
		{
			Near = 0,
			Far = 1,
			AsValue = 2
		}

		public BindPosition bindPosition = BindPosition.MiddleBip;

		public BindZOffset bindZOffset;

		private float OffsetZLen;

		public Transform GetRoleBindPosition(Role role)
		{
			if (role == null)
			{
				return null;
			}
			switch (bindPosition)
			{
			case BindPosition.HeadBip:
				return role.heroPos.GetHeadBip();
			case BindPosition.MiddleBip:
				return role.heroPos.GetMiddleBip();
			case BindPosition.LogicPositon:
				return role.heroPos.GetLogicPositon();
			default:
				return null;
			}
		}

		public float GetZOffset()
		{
			if (bindZOffset == BindZOffset.Far)
			{
				return OffsetZLen;
			}
			return 0f - OffsetZLen;
		}
	}
}

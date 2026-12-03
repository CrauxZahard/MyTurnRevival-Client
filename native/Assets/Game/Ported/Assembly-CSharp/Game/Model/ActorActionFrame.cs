// Ported from the 2.1 arm64 build (Game.Model.ActorActionFrame). All methods ported (ctor field initializers).
using System;
using UnityEngine;

namespace Game.Model
{
	[Serializable]
	public class ActorActionFrame
	{
		public Sprite ActionSprite;

		public Vector3 HeadBipPos = Vector3.zero;

		public Vector3 MiddleBipPos = Vector3.zero;

		public Vector3 TargetPos = Vector3.zero;
	}
}

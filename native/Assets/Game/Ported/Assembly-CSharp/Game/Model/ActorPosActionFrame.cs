// Ported from the 2.1 arm64 build (Game.Model.ActorPosActionFrame). All methods ported. The copy ctor copies the three
// positions only, not ActionSprite (as the original).
using System;
using UnityEngine;

namespace Game.Model
{
	[Serializable]
	public class ActorPosActionFrame
	{
		public Sprite ActionSprite;

		public Vector3 HeadBipPos = Vector3.zero;

		public Vector3 MiddleBipPos = Vector3.zero;

		public Vector3 TargetPos = Vector3.zero;

		public ActorPosActionFrame(ActorPosActionFrame actorPosActionFrame)
		{
			HeadBipPos = actorPosActionFrame.HeadBipPos;
			MiddleBipPos = actorPosActionFrame.MiddleBipPos;
			TargetPos = actorPosActionFrame.TargetPos;
		}
	}
}

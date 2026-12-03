// Ported from the 2.1 arm64 build (Game.Model.GameActorFramePosObject). All methods ported (ctor field initializer).
using System.Collections.Generic;
using UnityEngine;

namespace Game.Model
{
	public class GameActorFramePosObject : ScriptableObject
	{
		public List<ActorPosActionFrame> ActorPosActionFrames = new List<ActorPosActionFrame>();
	}
}

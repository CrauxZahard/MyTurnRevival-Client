// Ported from the 2.1 arm64 build (Game.Model.GameActorFrameAnimObject). All methods ported (ctor field initializer).
using System.Collections.Generic;
using UnityEngine;

namespace Game.Model
{
	public class GameActorFrameAnimObject : ScriptableObject
	{
		public List<ActorActionAnimation> ActorActionAnimations = new List<ActorActionAnimation>();
	}
}

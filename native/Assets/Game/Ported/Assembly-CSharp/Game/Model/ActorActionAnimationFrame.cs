// Ported from the 2.1 arm64 build (Game.Model.ActorActionAnimationFrame). All methods ported (incl. totalTime = 1).
using System;

namespace Game.Model
{
	[Serializable]
	public class ActorActionAnimationFrame
	{
		public float totalTime = 1f;

		public GameActor.ActorAction actorAction;

		public ActorActionAnimationFrame(ActorActionAnimationFrame frame)
		{
			totalTime = frame.totalTime;
			actorAction = frame.actorAction;
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Model.ActorActionAnimation). All methods ported (incl. field initializers;
// the copy ctor deep-copies the frames).
using System;
using System.Collections.Generic;

namespace Game.Model
{
	[Serializable]
	public class ActorActionAnimation
	{
		public GameActor.ActorAction AnimationEnum;

		public string AnimationName = "";

		public bool IsLoop;

		public bool IsBackToIdleOnEnd = true;

		public List<ActorActionAnimationFrame> Frames = new List<ActorActionAnimationFrame>();

		public ActorActionAnimation(ActorActionAnimation animation)
		{
			AnimationEnum = animation.AnimationEnum;
			AnimationName = animation.AnimationName;
			IsLoop = animation.IsLoop;
			IsBackToIdleOnEnd = animation.IsBackToIdleOnEnd;
			Frames = new List<ActorActionAnimationFrame>(animation.Frames.Count);
			for (int i = 0; i < animation.Frames.Count; i++)
			{
				Frames.Add(new ActorActionAnimationFrame(animation.Frames[i]));
			}
		}
	}
}

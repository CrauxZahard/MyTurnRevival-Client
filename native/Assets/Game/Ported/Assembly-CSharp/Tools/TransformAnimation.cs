// Ported from the 2.1 arm64 build (Tools.TransformAnimation). All methods ported (field initializers; the copy ctor deep-copies
// the frames).
using System;
using System.Collections.Generic;

namespace Tools
{
	[Serializable]
	public class TransformAnimation
	{
		public string AnimationName = "";

		public bool IsLoop;

		public List<TransformAnimationFrame> FramesData = new List<TransformAnimationFrame>();

		public TransformAnimation()
		{
		}

		public TransformAnimation(TransformAnimation animation)
		{
			AnimationName = animation.AnimationName;
			IsLoop = animation.IsLoop;
			FramesData = new List<TransformAnimationFrame>(animation.FramesData.Count);
			for (int i = 0; i < animation.FramesData.Count; i++)
			{
				FramesData.Add(new TransformAnimationFrame(animation.FramesData[i]));
			}
		}
	}
}

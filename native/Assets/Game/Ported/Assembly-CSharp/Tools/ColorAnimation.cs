// Ported from the 2.1 arm64 build (Tools.ColorAnimation). All methods ported (field initializers; the copy ctor deep-copies
// the frames).
using System;
using System.Collections.Generic;

namespace Tools
{
	[Serializable]
	public class ColorAnimation
	{
		public string AnimationName = "";

		public bool IsLoop;

		public List<ColorAnimationFrame> FramesData = new List<ColorAnimationFrame>();

		public ColorAnimation()
		{
		}

		public ColorAnimation(ColorAnimation colorAnimation)
		{
			AnimationName = colorAnimation.AnimationName;
			IsLoop = colorAnimation.IsLoop;
			FramesData = new List<ColorAnimationFrame>(colorAnimation.FramesData.Count);
			for (int i = 0; i < colorAnimation.FramesData.Count; i++)
			{
				FramesData.Add(new ColorAnimationFrame(colorAnimation.FramesData[i]));
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Tools.ColorAnimationFrame). All methods ported (FramesTotalTime = 1, frameColor = new
// ColorAnimationFrameValue(); the copy ctor deep-copies the value).
using System;

namespace Tools
{
	[Serializable]
	public class ColorAnimationFrame
	{
		public float FramesTotalTime = 1f;

		public ColorAnimationFrameValue frameColor = new ColorAnimationFrameValue();

		public ColorAnimationFrame()
		{
		}

		public ColorAnimationFrame(ColorAnimationFrame frame)
		{
			FramesTotalTime = frame.FramesTotalTime;
			frameColor = new ColorAnimationFrameValue(frame.frameColor);
		}
	}
}

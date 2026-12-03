// Ported from the 2.1 arm64 build (Tools.TransformAnimationFrame). All methods ported, incl. the field initializers
// (FramesTotalTime 1, position/euler 0 and scale 1, each with curves (0,0,0,1)-(1,1,1,0)); the copy ctor deep-copies.
using System;
using UnityEngine;

namespace Tools
{
	[Serializable]
	public class TransformAnimationFrame
	{
		public float FramesTotalTime = 1f;

		public Vector3AnimationFrameValue framePosition = new Vector3AnimationFrameValue(Vector3.zero, NewCurve(), NewCurve(), NewCurve());

		public Vector3AnimationFrameValue frameEulerAngle = new Vector3AnimationFrameValue(Vector3.zero, NewCurve(), NewCurve(), NewCurve());

		public Vector3AnimationFrameValue frameScale = new Vector3AnimationFrameValue(Vector3.one, NewCurve(), NewCurve(), NewCurve());

		public TransformAnimationFrame()
		{
		}

		public TransformAnimationFrame(TransformAnimationFrame frame)
		{
			FramesTotalTime = frame.FramesTotalTime;
			framePosition = new Vector3AnimationFrameValue(frame.framePosition);
			frameEulerAngle = new Vector3AnimationFrameValue(frame.frameEulerAngle);
			frameScale = new Vector3AnimationFrameValue(frame.frameScale);
		}

		private static AnimationCurve NewCurve()
		{
			return new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));
		}
	}
}

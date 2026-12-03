// Ported from the 2.1 arm64 build (Tools.ColorAnimationFrameValue). All methods ported, incl. the .ctor field
// initializers (each curve a 0..1 ramp: Keyframe(0, 0, 0, 1), Keyframe(1, 1, 1, 0)).
// Revival: none needed.
using System;
using UnityEngine;

namespace Tools
{
	[Serializable]
	public class ColorAnimationFrameValue
	{
		public AnimationCurve m_CurveRGB = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		public AnimationCurve m_CurveA = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		public Color m_FrameVarData = Color.white;

		public ColorAnimationFrameValue()
		{
		}

		public ColorAnimationFrameValue(ColorAnimationFrameValue value)
		{
			m_FrameVarData = value.m_FrameVarData;
			m_CurveRGB = new AnimationCurve(value.m_CurveRGB.keys);
			m_CurveA = new AnimationCurve(value.m_CurveA.keys);
		}

		public ColorAnimationFrameValue(Color data, AnimationCurve curveRGB, AnimationCurve curveA)
		{
			m_FrameVarData = data;
			m_CurveRGB = curveRGB;
			m_CurveA = curveA;
		}

		public static Color Lerp(Color beginData, ColorAnimationFrameValue curFrame, float percent)
		{
			Color result = Color.white;
			float t = (curFrame.m_CurveRGB != null) ? curFrame.m_CurveRGB.Evaluate(percent) : percent;
			result.r = beginData.r * (1f - t) + t * curFrame.m_FrameVarData.r;
			result.g = beginData.g * (1f - t) + t * curFrame.m_FrameVarData.g;
			result.b = beginData.b * (1f - t) + t * curFrame.m_FrameVarData.b;
			float a = (curFrame.m_CurveA != null) ? curFrame.m_CurveA.Evaluate(percent) : percent;
			result.a = beginData.a * (1f - a) + a * curFrame.m_FrameVarData.a;
			return result;
		}
	}
}

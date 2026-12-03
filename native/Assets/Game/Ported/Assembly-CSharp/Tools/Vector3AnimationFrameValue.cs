// Ported from the 2.1 arm64 build (Tools.Vector3AnimationFrameValue). All methods ported, incl. the .ctor field
// initializers (each curve a 0..1 ramp: Keyframe(0, 0, 0, 1), Keyframe(1, 1, 1, 0)).
// Revival: none needed.
using System;
using UnityEngine;

namespace Tools
{
	[Serializable]
	public class Vector3AnimationFrameValue
	{
		public AnimationCurve m_CurveX = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		public AnimationCurve m_CurveY = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		public AnimationCurve m_CurveZ = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

		public Vector3 m_FrameVarData = Vector3.zero;

		public Vector3AnimationFrameValue()
		{
		}

		public Vector3AnimationFrameValue(Vector3AnimationFrameValue value)
		{
			m_FrameVarData = value.m_FrameVarData;
			m_CurveX = new AnimationCurve(value.m_CurveX.keys);
			m_CurveY = new AnimationCurve(value.m_CurveY.keys);
			m_CurveZ = new AnimationCurve(value.m_CurveZ.keys);
		}

		public Vector3AnimationFrameValue(Vector3 data, AnimationCurve curveX, AnimationCurve curveY, AnimationCurve curveZ)
		{
			m_FrameVarData = data;
			m_CurveX = curveX;
			m_CurveY = curveY;
			m_CurveZ = curveZ;
		}

		public static Vector3 Lerp(Vector3 beginData, Vector3AnimationFrameValue curFrame, float percent)
		{
			Vector3 result = Vector3.zero;
			float t = (curFrame.m_CurveX != null) ? curFrame.m_CurveX.Evaluate(percent) : percent;
			t = float.IsNaN(t) ? 0f : t;
			result.x = curFrame.m_FrameVarData.x * t + beginData.x * (1f - t);
			t = (curFrame.m_CurveY != null) ? curFrame.m_CurveY.Evaluate(percent) : percent;
			t = float.IsNaN(t) ? 0f : t;
			result.y = curFrame.m_FrameVarData.y * t + beginData.y * (1f - t);
			t = (curFrame.m_CurveZ != null) ? curFrame.m_CurveZ.Evaluate(percent) : percent;
			t = float.IsNaN(t) ? 0f : t;
			result.z = curFrame.m_FrameVarData.z * t + beginData.z * (1f - t);
			return result;
		}
	}
}

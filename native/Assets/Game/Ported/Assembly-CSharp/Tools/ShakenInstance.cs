// Ported from the 2.1 arm64 build (Tools.ShakenInstance). All methods ported, incl. the .ctor field initializers
// (both curves constant 1: Keyframe(0, 1), Keyframe(1, 1); TotalTime 1, DelayTime 0.1).
// Revival: none needed.
using UnityEngine;

namespace Tools
{
	public class ShakenInstance : MonoBehaviour
	{
		public int AffectCameraIndex;

		public AnimationCurve MagnitudeCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		public AnimationCurve RoughnessCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		public ShakenParams Params = new ShakenParams();

		public float TotalTime = 1f;

		public float DelayTime = 0.1f;

		private float passTime;

		private ShakenParams curParams = new ShakenParams();

		private void OnEnable()
		{
			OnInit();
		}

		private void OnDisable()
		{
			ShakenCamera.UnregShakenInstance(AffectCameraIndex, this);
		}

		private void OnInit()
		{
			ShakenCamera.RegShakenInstance(AffectCameraIndex, this);
			passTime = 0f;
		}

		public ShakenParams OnUpdateInstance(float deltaTime)
		{
			passTime += deltaTime;
			if (passTime < DelayTime)
			{
				curParams.Magnitude = 0f;
				curParams.Roughness = 0f;
				return curParams;
			}
			float percent = (TotalTime > 0f) ? ((passTime - DelayTime) / TotalTime) : 1f;
			curParams.Magnitude = Params.Magnitude * MagnitudeCurve.Evaluate(percent);
			curParams.Roughness = Params.Roughness * RoughnessCurve.Evaluate(percent);
			return curParams;
		}

		public bool IsOverLife()
		{
			return passTime >= TotalTime;
		}
	}
}

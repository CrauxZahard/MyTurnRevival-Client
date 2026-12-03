// Ported from the 2.1 arm64 build (Tools.Common.TransformAnimation). All methods ported, incl. the ctor field
// initializers (all three updates on, start/end scale one, positions/angles zero).
using UnityEngine;

namespace Tools.Common
{
	public class TransformAnimation : CurveAdapt
	{
		public bool IsUpdatePosition = true;

		public Vector3 startPosition = Vector3.zero;

		public bool IsUpdateRotation = true;

		public Vector3 startEulerAngle = Vector3.zero;

		public bool IsUpdateScale = true;

		public Vector3 startScale = Vector3.one;

		public Vector3 endPosition = Vector3.zero;

		public Vector3 endEulerAngle = Vector3.zero;

		public Vector3 endScale = Vector3.one;

		public override void DoUpdate(float CurValue)
		{
			if (IsUpdatePosition)
			{
				transform.localPosition = Vector3.Lerp(startPosition, endPosition, CurValue);
			}
			if (IsUpdateRotation)
			{
				Vector3 euler = Vector3.Lerp(startEulerAngle, endEulerAngle, CurValue);
				transform.localRotation = Quaternion.Euler(euler);
			}
			if (IsUpdateScale)
			{
				transform.localScale = Vector3.Lerp(startScale, endScale, CurValue);
			}
		}
	}
}

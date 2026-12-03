// Ported from the 2.1 arm64 build (Tools.CameraController). All methods ported, incl. the ctor's field initializers
// (both curves are two Keyframes (0,0,1,1) and (1,1,1,1)).
using UnityEngine;

namespace Tools
{
	public class CameraController : MonoBehaviour
	{
		public AnimationCurve RadiusAnimCurve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f, 1f, 1f));

		public AnimationCurve RotationAnimCurve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f, 1f, 1f));

		public float Radius = 1f;

		public Vector3 EulerAngle = Vector3.zero;

		[HideInInspector]
		public Vector3 AimTargetPosition = Vector3.zero;

		public bool IsUpdateAimTargetPositionWithObj;

		public GameObject AimTargetObj;

		private bool m_IsMoving;

		private float m_MoveToNewTansformPassTime;

		private float m_MoveToNewTansformTotalTime = 1f;

		private float m_LastRadius = 1f;

		private Vector3 m_LastEulerAngle = Vector3.zero;

		private float m_NewRadius = 1f;

		private Vector3 m_NewEulerAngle = Vector3.zero;

		public void UpdateAimPositionByObj()
		{
			if (IsUpdateAimTargetPositionWithObj && !(AimTargetObj == null))
			{
				AimTargetPosition = AimTargetObj.transform.position;
			}
		}

		public void UpdateTransform()
		{
			UpdateAimPositionByObj();
			transform.position = Quaternion.Euler(EulerAngle) * (Vector3.back * Radius) + AimTargetPosition;
			transform.LookAt(AimTargetPosition);
		}

		public void MoveFromToByAngleSpeed(float lastRadius, Vector3 lastEulerAngle, float newRadius, Vector3 newEulerAngle, float AngleSpeed)
		{
			float num = Quaternion.Angle(Quaternion.Euler(lastEulerAngle), Quaternion.Euler(newEulerAngle));
			MoveFromTo(lastRadius, lastEulerAngle, newRadius, newEulerAngle, num / AngleSpeed);
		}

		public void MoveToByAngleSpeed(float newRadius, Vector3 newEulerAngle, float AngleSpeed)
		{
			if (!m_IsMoving)
			{
				m_LastRadius = Radius;
				m_LastEulerAngle = EulerAngle;
			}
			float num = Quaternion.Angle(Quaternion.Euler(m_LastEulerAngle), Quaternion.Euler(newEulerAngle));
			MoveTo(newRadius, newEulerAngle, num / AngleSpeed);
		}

		public void MoveTo(float newRadius, Vector3 newEulerAngle, float totalTime)
		{
			if (!m_IsMoving)
			{
				m_LastRadius = Radius;
				m_LastEulerAngle = EulerAngle;
			}
			m_MoveToNewTansformPassTime = 0f;
			m_MoveToNewTansformTotalTime = totalTime;
			m_NewRadius = newRadius;
			m_NewEulerAngle = newEulerAngle;
			m_IsMoving = true;
		}

		public void MoveFromTo(float lastRadius, Vector3 lastEulerAngle, float newRadius, Vector3 newEulerAngle, float totalTime)
		{
			m_LastRadius = lastRadius;
			m_LastEulerAngle = lastEulerAngle;
			m_MoveToNewTansformPassTime = 0f;
			m_MoveToNewTansformTotalTime = totalTime;
			m_NewRadius = newRadius;
			m_NewEulerAngle = newEulerAngle;
			m_IsMoving = true;
		}

		public bool IsMoving()
		{
			return m_IsMoving;
		}

		private void Update()
		{
			if (m_IsMoving)
			{
				m_MoveToNewTansformPassTime += Time.deltaTime;
				float num = 1f;
				if (m_MoveToNewTansformTotalTime > 0f)
				{
					num = m_MoveToNewTansformPassTime / m_MoveToNewTansformTotalTime;
					if (num > 1f)
					{
						num = 1f;
					}
				}
				EulerAngle = Vector3.Lerp(m_LastEulerAngle, m_NewEulerAngle, RotationAnimCurve.Evaluate(num));
				float num2 = RadiusAnimCurve.Evaluate(num);
				Radius = m_LastRadius * (1f - num2) + num2 * m_NewRadius;
				UpdateTransform();
				m_IsMoving = num < 1f;
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Tools.TransformAnimationAtlas incl. <>c__DisplayClass12_0 / <>c__DisplayClass15_0,
// written as the lambdas they were compiled from). All methods ported, incl. the .ctor field initializers.
// Revival: none needed.
using System.Collections.Generic;
using UnityEngine;

namespace Tools
{
	public class TransformAnimationAtlas : AnimationAtlas
	{
		[HideInInspector]
		public List<TransformAnimation> Animations = new List<TransformAnimation>();

		public TransformAnimationAtlasObject AnimationAtlasObject;

		public Transform TargetTransform;

		private TransformAnimation m_PlayingAnimation;

		private Vector3 m_BeginPosition = Vector3.zero;

		private Vector3 m_BeginEulerAngle = Vector3.zero;

		private Vector3 m_BeginScale = Vector3.one;

		private Vector3 m_CurPosition = Vector3.zero;

		private Vector3 m_CurEulerAngle = Vector3.zero;

		private Vector3 m_CurScale = Vector3.one;

		private TransformAnimationFrame m_CurFrame;

		public override void Awake()
		{
			if (AnimationAtlasObject != null)
			{
				Animations = AnimationAtlasObject.Animations;
			}
			base.Awake();
		}

		public override bool PlayAnimation(string AnimName, bool IsHaltAlways)
		{
			if (string.IsNullOrEmpty(AnimName))
			{
				return false;
			}
			if (AnimName.Equals(PlayingAnimationName) && !IsHaltAlways)
			{
				return false;
			}
			TransformAnimation transformAnimation = Animations.Find((TransformAnimation a) => AnimName.Equals(a.AnimationName));
			if (transformAnimation == null)
			{
				StopAnim();
				return false;
			}
			m_PlayingAnimation = transformAnimation;
			PlayingAnimationName = AnimName;
			ResetAnim();
			IsPlaying = true;
			return true;
		}

		public override void ResetAnim()
		{
			base.ResetAnim();
			if (m_PlayingAnimation == null)
			{
				PlayAnimation(PlayingAnimationName, true);
				if (m_PlayingAnimation == null)
				{
					return;
				}
			}
			if (m_PlayingAnimation.FramesData.Count != 0)
			{
				m_CurFrame = m_PlayingAnimation.FramesData[0];
				m_BeginPosition = Vector3AnimationFrameValue.Lerp(Vector3.zero, m_CurFrame.framePosition, 0f);
				m_BeginEulerAngle = Vector3AnimationFrameValue.Lerp(Vector3.zero, m_CurFrame.frameEulerAngle, 0f);
				m_BeginScale = Vector3AnimationFrameValue.Lerp(Vector3.one, m_CurFrame.frameScale, 0f);
				m_CurPosition = m_BeginPosition;
				m_CurEulerAngle = m_BeginEulerAngle;
				m_CurScale = m_BeginScale;
				m_LastFramePassTime = 0f;
				m_TotalTime = 0f;
				for (int i = 0; i < m_PlayingAnimation.FramesData.Count; i++)
				{
					m_TotalTime += m_PlayingAnimation.FramesData[i].FramesTotalTime;
				}
			}
			else
			{
				m_BeginPosition = Vector3.zero;
				m_BeginEulerAngle = Vector3.zero;
				m_BeginScale = Vector3.one;
				m_CurPosition = Vector3.zero;
				m_CurEulerAngle = Vector3.zero;
				m_CurScale = Vector3.one;
			}
		}

		public override void StopAnim()
		{
			base.StopAnim();
			IsPlaying = false;
			TargetTransform.localPosition = Vector3.zero;
			TargetTransform.localRotation = Quaternion.identity;
			TargetTransform.localScale = Vector3.one;
		}

		public override bool HasAnimation(string AnimName)
		{
			return Animations.Find((TransformAnimation a) => AnimName.Equals(a.AnimationName)) != null;
		}

		public void UpdateCurFrameData()
		{
			if (m_CurFrame == null)
			{
				return;
			}
			float passTime = PassTime - m_LastFramePassTime;
			float percent = (m_TotalTime > 0f) ? (passTime / m_CurFrame.FramesTotalTime) : 1f;
			if (m_PlayingAnimation == null || m_PlayingAnimation.FramesData.Count == 0)
			{
				return;
			}
			List<TransformAnimationFrame> frames = m_PlayingAnimation.FramesData;
			if (percent > 1f)
			{
				// The current frame is over: fold it into the begin values and look for the frame the time is in now.
				m_LastFramePassTime += m_CurFrame.FramesTotalTime;
				m_BeginPosition = Vector3AnimationFrameValue.Lerp(m_BeginPosition, frames[m_FrameIndex].framePosition, 1f);
				m_BeginEulerAngle = Vector3AnimationFrameValue.Lerp(m_BeginEulerAngle, frames[m_FrameIndex].frameEulerAngle, 1f);
				m_BeginScale = Vector3AnimationFrameValue.Lerp(m_BeginScale, frames[m_FrameIndex].frameScale, 1f);
				if (m_FrameIndex == frames.Count - 1)
				{
					m_CurPosition = m_BeginPosition;
					m_CurEulerAngle = m_BeginEulerAngle;
					m_CurScale = m_BeginScale;
					IsPlaying = m_PlayingAnimation.IsLoop;
					if (m_PlayingAnimation.IsLoop)
					{
						ResetAnim();
					}
					return;
				}
				for (int i = m_FrameIndex + 1; i < frames.Count; i++)
				{
					TransformAnimationFrame frame = frames[i];
					passTime = PassTime - m_LastFramePassTime;
					if (frame.FramesTotalTime > passTime)
					{
						m_CurFrame = frame;
						m_FrameIndex = i;
						break;
					}
					m_LastFramePassTime += frame.FramesTotalTime;
					m_BeginPosition = Vector3AnimationFrameValue.Lerp(m_BeginPosition, frames[i].framePosition, 1f);
					m_BeginEulerAngle = Vector3AnimationFrameValue.Lerp(m_BeginEulerAngle, frames[i].frameEulerAngle, 1f);
					m_BeginScale = Vector3AnimationFrameValue.Lerp(m_BeginScale, frames[i].frameScale, 1f);
				}
				percent = passTime / m_CurFrame.FramesTotalTime;
			}
			m_CurPosition = Vector3AnimationFrameValue.Lerp(m_BeginPosition, frames[m_FrameIndex].framePosition, percent);
			m_CurEulerAngle = Vector3AnimationFrameValue.Lerp(m_BeginEulerAngle, frames[m_FrameIndex].frameEulerAngle, percent);
			m_CurScale = Vector3AnimationFrameValue.Lerp(m_BeginScale, frames[m_FrameIndex].frameScale, percent);
		}

		public void UpdateTransform(Transform targetTransform)
		{
			if (targetTransform == null)
			{
				return;
			}
			targetTransform.localPosition = m_CurPosition;
			Quaternion rotation = Quaternion.Euler(m_CurEulerAngle.x, m_CurEulerAngle.y, m_CurEulerAngle.z);
			if (float.IsNaN(rotation.x) || float.IsNaN(rotation.y) || float.IsNaN(rotation.z) || float.IsNaN(rotation.w))
			{
				rotation = Quaternion.identity;
			}
			targetTransform.localRotation = rotation;
			targetTransform.localScale = m_CurScale;
		}

		private void Update()
		{
			if (IsPlaying)
			{
				PassTime += Time.deltaTime;
				UpdateCurFrameData();
				UpdateTransform(TargetTransform);
			}
		}
	}
}

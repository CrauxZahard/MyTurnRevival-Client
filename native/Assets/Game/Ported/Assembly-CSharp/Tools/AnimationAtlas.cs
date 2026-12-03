// Ported from the 2.1 arm64 build (Tools.AnimationAtlas). All methods ported, incl. the .ctor field initializers.
// Revival: none needed.
using UnityEngine;

namespace Tools
{
	public abstract class AnimationAtlas : MonoBehaviour
	{
		public string PlayingAnimationName = "";

		public float PassTime;

		public bool IsPlaying;

		protected float m_LastFramePassTime;

		protected float m_TotalTime;

		protected int m_FrameIndex;

		public abstract bool PlayAnimation(string AnimName, bool IsHaltAlways);

		public abstract bool HasAnimation(string AnimName);

		public virtual void ResetAnim()
		{
			m_FrameIndex = 0;
			PassTime = 0f;
		}

		public virtual void StopAnim()
		{
			PlayingAnimationName = "";
		}

		public virtual void Awake()
		{
			ResetAnim();
		}
	}
}

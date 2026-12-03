// Ported from the 2.1 arm64 build (Tools.ColorAnimationAtlas incl. <>c__DisplayClass22_0 / <>c__DisplayClass25_0,
// written as the lambdas they were compiled from). All methods ported, incl. the .ctor field initializers; the
// type switches read from the .so jump tables (1 Image, 2 RawImage, 3 SpriteRenderer, 4 MeshRenderer).
// Revival: none needed.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class ColorAnimationAtlas : AnimationAtlas
	{
		public enum Type
		{
			ColorOnly = 0,
			ColorInImage = 1,
			ColorInRawImage = 2,
			ColorInSpriteRender = 3,
			ColorInMeshRender = 4
		}

		public Type type;

		public bool IsChangeChildren = true;

		public Color LerpColor = Color.white;

		[HideInInspector]
		public List<ColorAnimation> Animations = new List<ColorAnimation>();

		public ColorAnimationAtlasObject AnimationAtlasObject;

		public GameObject Target;

		private Color m_BeginColor = Color.white;

		private Color m_CurColor = Color.white;

		private ColorAnimationFrame m_CurFrame;

		private ColorAnimation m_PlayingAnimation;

		private RawImage[] m_RawImages;

		private Image[] m_Images;

		private SpriteRenderer[] m_SpriteRenderer;

		private MeshRenderer[] m_MeshRenderer;

		public void UpdateColorToObjs()
		{
			switch (type)
			{
			case Type.ColorInImage:
				if (m_Images != null)
				{
					for (int i = 0; i < m_Images.Length; i++)
					{
						m_Images[i].color = LerpColor;
					}
				}
				break;
			case Type.ColorInRawImage:
				if (m_RawImages != null)
				{
					for (int j = 0; j < m_RawImages.Length; j++)
					{
						m_RawImages[j].color = LerpColor;
					}
				}
				break;
			case Type.ColorInSpriteRender:
				if (m_SpriteRenderer != null)
				{
					for (int k = 0; k < m_SpriteRenderer.Length; k++)
					{
						m_SpriteRenderer[k].color = LerpColor;
					}
				}
				break;
			case Type.ColorInMeshRender:
				if (m_MeshRenderer != null)
				{
					for (int l = 0; l < m_MeshRenderer.Length; l++)
					{
						m_MeshRenderer[l].material.color = LerpColor;
					}
				}
				break;
			}
		}

		public void UpdateActiveObjList()
		{
			if (Target == null)
			{
				Target = base.gameObject;
			}
			switch (type)
			{
			case Type.ColorInImage:
				UpdateImageList();
				break;
			case Type.ColorInRawImage:
				UpdateRawImageList();
				break;
			case Type.ColorInSpriteRender:
				UpdateSpriteRendererList();
				break;
			case Type.ColorInMeshRender:
				UpdateMeshRendererList();
				break;
			}
		}

		public void UpdateImageList()
		{
			if (IsChangeChildren)
			{
				m_Images = Target.GetComponentsInChildren<Image>();
				return;
			}
			Image component = Target.GetComponent<Image>();
			if (component != null)
			{
				m_Images = new Image[1] { component };
			}
		}

		public void UpdateRawImageList()
		{
			if (IsChangeChildren)
			{
				m_RawImages = Target.GetComponentsInChildren<RawImage>();
				return;
			}
			RawImage component = Target.GetComponent<RawImage>();
			if (component != null)
			{
				m_RawImages = new RawImage[1] { component };
			}
		}

		public void UpdateSpriteRendererList()
		{
			if (IsChangeChildren)
			{
				m_SpriteRenderer = Target.GetComponentsInChildren<SpriteRenderer>();
				return;
			}
			SpriteRenderer component = Target.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				m_SpriteRenderer = new SpriteRenderer[1] { component };
			}
		}

		public void UpdateMeshRendererList()
		{
			if (IsChangeChildren)
			{
				m_MeshRenderer = Target.GetComponentsInChildren<MeshRenderer>();
				return;
			}
			MeshRenderer component = Target.GetComponent<MeshRenderer>();
			if (component != null)
			{
				m_MeshRenderer = new MeshRenderer[1] { component };
			}
		}

		public override void Awake()
		{
			if (AnimationAtlasObject != null)
			{
				Animations = AnimationAtlasObject.Animations;
			}
			base.Awake();
			UpdateActiveObjList();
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
			ColorAnimation colorAnimation = Animations.Find((ColorAnimation a) => AnimName.Equals(a.AnimationName));
			if (colorAnimation == null)
			{
				StopAnim();
				return false;
			}
			m_PlayingAnimation = colorAnimation;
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
				m_BeginColor = ColorAnimationFrameValue.Lerp(Color.white, m_CurFrame.frameColor, 0f);
				m_CurColor = m_BeginColor;
				m_LastFramePassTime = 0f;
				m_TotalTime = 0f;
				for (int i = 0; i < m_PlayingAnimation.FramesData.Count; i++)
				{
					m_TotalTime += m_PlayingAnimation.FramesData[i].FramesTotalTime;
				}
			}
			else
			{
				m_BeginColor = Color.white;
				m_CurColor = Color.white;
			}
		}

		public override void StopAnim()
		{
			base.StopAnim();
			IsPlaying = false;
			LerpColor = Color.white;
			m_BeginColor = Color.white;
			m_CurColor = Color.white;
			UpdateColorToObjs();
		}

		public override bool HasAnimation(string AnimName)
		{
			return Animations.Find((ColorAnimation a) => AnimName.Equals(a.AnimationName)) != null;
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
			List<ColorAnimationFrame> frames = m_PlayingAnimation.FramesData;
			if (percent > 1f)
			{
				// The current frame is over: fold it into the begin color and look for the frame the time is in now.
				m_LastFramePassTime += m_CurFrame.FramesTotalTime;
				m_BeginColor = ColorAnimationFrameValue.Lerp(m_BeginColor, frames[m_FrameIndex].frameColor, 1f);
				if (m_FrameIndex == frames.Count - 1)
				{
					m_CurColor = m_BeginColor;
					IsPlaying = m_PlayingAnimation.IsLoop;
					if (m_PlayingAnimation.IsLoop)
					{
						ResetAnim();
					}
					return;
				}
				for (int i = m_FrameIndex + 1; i < frames.Count; i++)
				{
					ColorAnimationFrame frame = frames[i];
					passTime = PassTime - m_LastFramePassTime;
					if (frame.FramesTotalTime > passTime)
					{
						m_CurFrame = frame;
						m_FrameIndex = i;
						break;
					}
					m_LastFramePassTime += frame.FramesTotalTime;
					m_BeginColor = ColorAnimationFrameValue.Lerp(m_BeginColor, frames[i].frameColor, 1f);
				}
				percent = passTime / m_CurFrame.FramesTotalTime;
			}
			m_CurColor = ColorAnimationFrameValue.Lerp(m_BeginColor, frames[m_FrameIndex].frameColor, percent);
		}

		public void UpdateColor()
		{
			LerpColor = m_CurColor;
			UpdateColorToObjs();
		}

		private void Update()
		{
			if (IsPlaying)
			{
				PassTime += Time.deltaTime;
				UpdateCurFrameData();
				UpdateColor();
			}
		}
	}
}

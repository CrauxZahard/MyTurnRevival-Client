// Ported from the 2.1 arm64 build (Game.Model.GameActor incl. <>c__DisplayClass24_0, written as the lambda it was
// compiled from). All methods ported, incl. the .ctor field initializers.
// Revival: none needed.
using System.Collections.Generic;
using Game.Model.PVP;
using Tools;
using UnityEngine;

namespace Game.Model
{
	public class GameActor : MonoBehaviour
	{
		public enum ActorAction
		{
			Idle = 0,
			Hit = 1,
			Atk = 2,
			Cast = 3,
			Count = 4
		}

		public ActorActionFrame[] ActorFrame;

		public List<ActorActionAnimation> ActorActionAnimations = new List<ActorActionAnimation>();

		public GameActorFrameAnimObject ActorFrameAnimObject;

		private TransformAnimationAtlas m_TransformAnimationAtlas;

		private ColorAnimationAtlas m_ColorAnimationAtlas;

		public GameObject ObjRoot;

		public SpriteRenderer spriteRenderer;

		public GameObject HeadBipObj;

		public GameObject MiddleBipObj;

		public GameObject TargetObj;

		public Role bindRole;

		public ActorAction actorAction;

		public bool IsPlaying;

		private ActorActionAnimation m_CurPlayingAnim;

		private int m_FrameIndex;

		private float m_PassTime;

		private float m_LastFrameTotalTime;

		private float m_TotalTime;

		public TransformAnimationAtlas transformAnimationAtlas
		{
			get
			{
				return m_TransformAnimationAtlas;
			}
		}

		public ColorAnimationAtlas colorAnimationAtlas
		{
			get
			{
				return m_ColorAnimationAtlas;
			}
		}

		public void Awake()
		{
			m_TransformAnimationAtlas = GetComponent<TransformAnimationAtlas>();
			m_ColorAnimationAtlas = GetComponent<ColorAnimationAtlas>();
			if (ActorFrameAnimObject != null)
			{
				ActorActionAnimations = ActorFrameAnimObject.ActorActionAnimations;
			}
		}

		public void PlayAction(ActorAction action, bool IsHaltAlways)
		{
			if (!IsHaltAlways && actorAction == action)
			{
				return;
			}
			actorAction = action;
			ActorActionAnimation actorActionAnimation = ActorActionAnimations.Find((ActorActionAnimation a) => a.AnimationEnum == action);
			if (actorActionAnimation == null)
			{
				return;
			}
			m_CurPlayingAnim = actorActionAnimation;
			string animName = action.ToString();
			if (m_TransformAnimationAtlas != null && m_TransformAnimationAtlas.HasAnimation(animName))
			{
				m_TransformAnimationAtlas.PlayAnimation(animName, IsHaltAlways);
			}
			IsPlaying = true;
			ResetAnim();
		}

		public void ResetAnim()
		{
			m_FrameIndex = 0;
			m_PassTime = 0f;
			m_LastFrameTotalTime = 0f;
			m_TotalTime = 0f;
			for (int i = 0; i < m_CurPlayingAnim.Frames.Count; i++)
			{
				m_TotalTime += m_CurPlayingAnim.Frames[i].totalTime;
			}
			SetAction(m_CurPlayingAnim.Frames[m_FrameIndex].actorAction);
		}

		public void StopPlay(bool IsBackToIdle = true)
		{
			IsPlaying = false;
		}

		public void BuildSubObject()
		{
			if (ActorFrame == null)
			{
				ActorFrame = new ActorActionFrame[4];
			}
			if (ObjRoot == null)
			{
				ObjRoot = new GameObject("ObjRoot");
				ObjRoot.layer = base.gameObject.layer;
				ObjRoot.transform.SetParent(base.gameObject.transform);
				ObjRoot.transform.localPosition = Vector3.zero;
				ObjRoot.transform.localScale = Vector3.one;
			}
			if (spriteRenderer == null)
			{
				GameObject spriteObj = new GameObject("SpriteRenderer");
				spriteRenderer = spriteObj.AddComponent<SpriteRenderer>();
				spriteObj.layer = base.gameObject.layer;
				spriteObj.transform.SetParent(ObjRoot.transform);
				spriteObj.transform.localScale = Vector3.one;
			}
			if (HeadBipObj == null)
			{
				HeadBipObj = new GameObject("HeadBipObj");
				HeadBipObj.transform.SetParent(ObjRoot.transform);
				HeadBipObj.transform.localScale = Vector3.one;
				HeadBipObj.transform.localPosition = Vector3.zero;
			}
			if (MiddleBipObj == null)
			{
				MiddleBipObj = new GameObject("MiddleBipObj");
				MiddleBipObj.transform.SetParent(ObjRoot.transform);
				MiddleBipObj.transform.localScale = Vector3.one;
				MiddleBipObj.transform.localPosition = Vector3.zero;
			}
			if (TargetObj == null)
			{
				TargetObj = new GameObject("TargetObj");
				TargetObj.transform.SetParent(ObjRoot.transform);
				TargetObj.transform.localScale = Vector3.one;
				TargetObj.transform.localPosition = Vector3.zero;
			}
			SetAction(ActorAction.Idle);
		}

		public void SetAction(ActorAction type)
		{
			if (ActorFrame.Length <= (int)type || spriteRenderer == null)
			{
				return;
			}
			int frameIndex = (int)type;
			if (bindRole != null && bindRole.SpecialStateFlag >= 0)
			{
				// Frames 0-3 are the normal actions, each special state adds another block of 4.
				frameIndex = (int)type + bindRole.SpecialStateFlag * 4 + 4;
			}
			spriteRenderer.sprite = ActorFrame[frameIndex].ActionSprite;
			if (spriteRenderer.sprite != null)
			{
				Vector3 zero = Vector3.zero;
				float y = spriteRenderer.sprite.rect.height * 0.5f / spriteRenderer.sprite.pixelsPerUnit;
				spriteRenderer.transform.localPosition = new Vector3(zero.x, y, zero.z);
			}
			HeadBipObj.transform.localPosition = ActorFrame[(int)type].HeadBipPos;
			MiddleBipObj.transform.localPosition = ActorFrame[(int)type].MiddleBipPos;
			TargetObj.transform.localPosition = ActorFrame[(int)type].TargetPos;
		}

		public void Update()
		{
			if (!IsPlaying || m_CurPlayingAnim == null || m_CurPlayingAnim.Frames.Count <= m_FrameIndex || m_FrameIndex < 0)
			{
				return;
			}
			// The original keeps the frame fetched here for the whole loop (it does not re-read it after advancing).
			ActorActionAnimationFrame frame = m_CurPlayingAnim.Frames[m_FrameIndex];
			m_PassTime += Time.deltaTime;
			while (m_PassTime - m_LastFrameTotalTime > frame.totalTime)
			{
				m_FrameIndex++;
				m_LastFrameTotalTime += frame.totalTime;
				if (m_FrameIndex >= m_CurPlayingAnim.Frames.Count)
				{
					if (m_CurPlayingAnim.IsLoop)
					{
						ResetAnim();
					}
					else if (m_CurPlayingAnim.IsBackToIdleOnEnd)
					{
						PlayAction(ActorAction.Idle, true);
					}
					else
					{
						m_FrameIndex = m_CurPlayingAnim.Frames.Count - 1;
					}
					break;
				}
				SetAction(m_CurPlayingAnim.Frames[m_FrameIndex].actorAction);
			}
		}
	}
}

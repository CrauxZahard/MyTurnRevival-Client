// Ported from the 2.1 arm64 build (Game.UI.Logic.HeroBarMp). All methods ported, incl. the lambdas of
// <>c__DisplayClass22_0/22_1 (SetProgress), <>c.<SetProgress>b__22_1 (empty), 24_0 (AddMpProgressAnim) and
// 25_0 (SubMpProgressAnim), and the [Header] the stub dropped on TutorialTips (text read from the .so).
// Tween duration 0.3f read from the .so.
using System;
using DG.Tweening;
using Game.Model;
using Game.Model.PVP;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class HeroBarMp : MonoBehaviour
	{
		private Role _role;

		public RectTransform MpBarBg;

		public RectTransform MpBar;

		public RectTransform MpBarFull;

		public RectTransform MpMask;

		public Image MpBarImage;

		public Text TextVal;

		public UINumberAnim NumberAnim;

		public RectTransform MpFx1;

		public RectTransform MpFx2;

		[Header("新手提示")]
		public GameObject TutorialTips;

		private float BarWidth;

		private float BarHeight;

		private float _lastProgress;

		private void Start()
		{
			BarWidth = MpBar.sizeDelta.x;
			BarHeight = MpBar.sizeDelta.y;
			SetProgressNoAnim(GetRoleMpProgress());
		}

		public void Init(Role role)
		{
			_role = role;
		}

		private void InitProgress()
		{
			SetProgressNoAnim(GetRoleMpProgress());
		}

		private void LoadMpBarAnim()
		{
		}

		private float GetRoleMpProgress()
		{
			return (float)_role.Anger / (float)_role.MaxAnger;
		}

		private void SetHpValue(bool anim)
		{
			if (anim)
			{
				NumberAnim.Do(TextVal, 0.3f, _role.Anger);
			}
			else
			{
				TextVal.text = _role.Anger.ToString();
			}
		}

		public void MaskHeroBar(bool isMask)
		{
			MpMask.gameObject.SetActive(isMask);
			if (isMask)
			{
				StopMpFullAnim();
			}
		}

		public void SetProgress()
		{
			SetProgress(GetRoleMpProgress());
		}

		public void SetProgress(float progress)
		{
			if (progress > _lastProgress)
			{
				float tw = BarWidth * progress;
				SetHpValue(true);
				AddMpProgressAnim(MpBar, tw, delegate
				{
					if (progress >= 1f)
					{
						MpBarFull.sizeDelta = new Vector2(tw, BarHeight);
					}
				});
			}
			else if (progress < _lastProgress)
			{
				float width = BarWidth;
				SetHpValue(true);
				MpBarFull.sizeDelta = new Vector2(0f, BarHeight);
				SubMpProgressAnim(MpBar, width * progress, delegate
				{
				});
			}
			_lastProgress = progress;
		}

		public void SetProgressNoAnim(float progress)
		{
			float width = BarWidth * progress;
			MpBarFull.sizeDelta = new Vector2((progress >= 1f) ? width : 0f, BarHeight);
			MpBar.sizeDelta = new Vector2(width, BarHeight);
			_lastProgress = progress;
			SetHpValue(false);
		}

		private void AddMpProgressAnim(RectTransform Bar, float toVal, Action callback = null)
		{
			DOTween.Kill("AddMpProgressAnim" + _role.CellId);
			DOTween.Kill("SubMpProgressAnim" + _role.CellId);
			Bar.DOSizeDelta(new Vector2(toVal, BarHeight), 0.3f).SetEase(Ease.OutQuad).SetId("AddMpProgressAnim" + _role.CellId).OnComplete(delegate
			{
				callback?.Invoke();
			});
		}

		private void SubMpProgressAnim(RectTransform Bar, float toVal, Action callback = null)
		{
			DOTween.Kill("SubMpProgressAnim" + _role.CellId);
			DOTween.Kill("AddMpProgressAnim" + _role.CellId);
			Bar.DOSizeDelta(new Vector2(toVal, BarHeight), 0.3f).SetEase(Ease.OutQuad).SetId("SubMpProgressAnim" + _role.CellId).OnComplete(delegate
			{
				callback?.Invoke();
			});
		}

		private void PlayMyMpFullAnim()
		{
			if (!Singleton<PvpSceneModel>.Ref().IsTv && _role.Status == RoleStatus.Alive)
			{
				MpFx1.gameObject.SetActive(true);
				MpFx2.gameObject.SetActive(true);
				SetTutorialTips(true);
				_role.heroPos.ShowRoleSuperSkillReadyFx();
			}
		}

		private void PlayEnemyMpFullAnim()
		{
			if (!Singleton<PvpSceneModel>.Ref().IsTv && _role.Status == RoleStatus.Alive)
			{
				MpFx1.gameObject.SetActive(true);
			}
		}

		private void StopMpFullAnim()
		{
			if (Singleton<PvpSceneModel>.Ref().IsTv)
			{
				return;
			}
			if (MpFx1.gameObject.activeSelf)
			{
				MpFx1.gameObject.SetActive(false);
			}
			if (MpFx2.gameObject.activeSelf)
			{
				MpFx2.gameObject.SetActive(false);
			}
			SetTutorialTips(false);
			_role.heroPos.HideRoleSuperSkillReadyFx();
		}

		public void MpTextMax()
		{
			StopMpFullAnim();
			PlayEnemyMpFullAnim();
		}

		public void MpTextTouch()
		{
			if (PlayerModel.IsMyTeam(_role.TeamId))
			{
				PlayMyMpFullAnim();
			}
			else
			{
				PlayEnemyMpFullAnim();
			}
		}

		public void MpTextNotFull()
		{
			StopMpFullAnim();
		}

		private void SetTutorialTips(bool active)
		{
			if (TutorialTips != null && TutorialTips.activeSelf != active)
			{
				TutorialTips.SetActive(active);
				if (active)
				{
					Revival.Game.SoftBackdrop.Behind(TutorialTips);   // REVIVAL: readable on a bright battle map
				}
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.HeroBarHp). All methods ported, incl. the ctor initializer
// (FlagUnit = 100) and the lambdas of <>c__DisplayClass30_0 (SetProgress), 33_0 (SetShielProgress),
// 35_0 (AddProgressAnim) and 36_0 (SubProgressAnim). Tween durations/delay read from the .so (0.3f, 0.2f).
using System;
using DG.Tweening;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class HeroBarHp : MonoBehaviour
	{
		private Role _role;

		public RectTransform HpBarPre;

		public RectTransform HpBar;

		public RectTransform ShieldBar;

		public RectTransform InvincibleBar;

		public RectTransform HpMask;

		public Text TextVal;

		public Image HpBarImg;

		public int FlagUnit = 100;

		private float BarWidth;

		private float BarHeight;

		private float _lastProgress;

		private float _lastShielProgress;

		private int _invincibleMax;

		private void Destory()
		{
		}

		private void Awake()
		{
			_invincibleMax = int.Parse(LoadConfigMgr.GetGlobalConfig("immuneStackLimit").value);
		}

		private void Start()
		{
			BarWidth = HpBarPre.sizeDelta.x;
			BarHeight = HpBarPre.sizeDelta.y;
			ChangeHpBarImage();
			InitProgress();
		}

		public void Init(Role role)
		{
			_role = role;
		}

		private void InitShieldValue()
		{
			_role.Shield = (int)_role.GetBuffValueAdd("LE18");
		}

		private void ChangeHpBarImage()
		{
			string key = PlayerModel.IsMyTeam(_role.TeamId) ? "UI_Battle_HPProgressBar1" : "UI_Battle_HPProgressBar2";
			HpBarImg.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(key));
		}

		private void InitProgress()
		{
			InitShieldValue();
			float hpProgress = GetRoleHpProgress();
			float shielProgress = GetRoleShielProgress();
			if (shielProgress > hpProgress)
			{
				SetShielProgressNoAnim(hpProgress, shielProgress);
			}
			else
			{
				SetProgressNoAnim(hpProgress);
			}
		}

		private float GetRoleHpProgress()
		{
			return (float)_role.CurHp / GetMaxHpProgress();
		}

		private float GetRoleShielProgress()
		{
			return (float)(_role.Shield + _role.CurHp) / GetMaxHpProgress();
		}

		private float GetMaxHpProgress()
		{
			if (_role.Shield + _role.CurHp > _role.MaxHp)
			{
				return _role.Shield + _role.CurHp;
			}
			return _role.MaxHp;
		}

		private void SetHpValue()
		{
			TextVal.text = (_role.Shield + _role.CurHp).ToString();
		}

		public void UpdateInvincible(bool isInvincible, int num = 0)
		{
			InvincibleBar.gameObject.SetActive(isInvincible);
			if (isInvincible)
			{
				InvincibleBar.sizeDelta = new Vector2(BarWidth * GetRoleShielProgress(), BarHeight);
			}
		}

		public void UpdateInvincibleNum(int num)
		{
		}

		public void UpdateInvincibleFroHeal()
		{
			if (InvincibleBar.gameObject.activeSelf)
			{
				InvincibleBar.sizeDelta = new Vector2(BarWidth * GetRoleShielProgress(), BarHeight);
			}
		}

		public void MaskHeroBar(bool isMask)
		{
			HpMask.gameObject.SetActive(isMask);
		}

		public void SetProgress()
		{
			SetProgress(GetRoleHpProgress());
		}

		public void SetProgress(float progress)
		{
			if (_role.Shield >= 1)
			{
				SetShielProgress();
				return;
			}
			UpdateInvincibleFroHeal();
			if (_lastProgress < progress)
			{
				float tw = BarWidth * progress;
				AddProgressAnim(HpBar, tw, delegate
				{
					HpBarPre.sizeDelta = new Vector2(tw, BarHeight);
					SetHpValue();
				});
			}
			else
			{
				float width = BarWidth * progress;
				HpBar.sizeDelta = new Vector2(width, BarHeight);
				if (_role.Shield == 0)
				{
					ShieldBar.sizeDelta = new Vector2(0f, BarHeight);
				}
				SubProgressAnim(HpBarPre, width);
				SetHpValue();
			}
			_lastProgress = progress;
		}

		public void SetProgressNoAnim(float progress)
		{
			UpdateInvincibleFroHeal();
			float width = BarWidth * progress;
			HpBar.sizeDelta = new Vector2(width, BarHeight);
			HpBarPre.sizeDelta = new Vector2(width, BarHeight);
			ShieldBar.sizeDelta = new Vector2(0f, BarHeight);
			_lastProgress = progress;
			SetHpValue();
		}

		public void SetShielProgress()
		{
			SetShielProgress(GetRoleHpProgress(), GetRoleShielProgress());
		}

		public void SetShielProgress(float hpProgress, float ShielProgress)
		{
			UpdateInvincibleFroHeal();
			if (_lastShielProgress < ShielProgress)
			{
				float shielWidth = BarWidth * ShielProgress;
				float hpWidth = BarWidth * hpProgress;
				HpBar.sizeDelta = new Vector2(hpWidth, BarHeight);
				ShieldBar.sizeDelta = new Vector2(hpWidth, BarHeight);
				AddProgressAnim(ShieldBar, shielWidth, delegate
				{
					HpBarPre.sizeDelta = new Vector2(shielWidth, BarHeight);
					SetHpValue();
				});
			}
			else
			{
				float shielWidth = BarWidth * ShielProgress;
				HpBar.sizeDelta = new Vector2(BarWidth * hpProgress, BarHeight);
				ShieldBar.sizeDelta = new Vector2(shielWidth, BarHeight);
				if (hpProgress == ShielProgress)
				{
					ShieldBar.sizeDelta = new Vector2(0f, BarHeight);
				}
				SubProgressAnim(HpBarPre, shielWidth);
				SetHpValue();
			}
			_lastProgress = hpProgress;
			_lastShielProgress = ShielProgress;
		}

		public void SetShielProgressNoAnim(float hpProgress, float ShielProgress)
		{
			UpdateInvincibleFroHeal();
			float shielWidth = BarWidth * ShielProgress;
			HpBar.sizeDelta = new Vector2(BarWidth * hpProgress, BarHeight);
			ShieldBar.sizeDelta = new Vector2(shielWidth, BarHeight);
			HpBarPre.sizeDelta = new Vector2(shielWidth, BarHeight);
			_lastProgress = hpProgress;
			_lastShielProgress = ShielProgress;
			SetHpValue();
		}

		private void AddProgressAnim(RectTransform Bar, float toVal, Action callback = null)
		{
			DOTween.Kill("AddProgressAnim_" + _role.CellId);
			DOTween.Kill("SubProgressAnim" + _role.CellId);
			Bar.DOSizeDelta(new Vector2(toVal, BarHeight), 0.3f).SetEase(Ease.OutQuad).SetId("AddProgressAnim_" + _role.CellId).OnComplete(delegate
			{
				callback?.Invoke();
			});
		}

		private void SubProgressAnim(RectTransform Bar, float toVal, Action callback = null)
		{
			DOTween.Kill("SubProgressAnim" + _role.CellId);
			DOTween.Kill("AddProgressAnim_" + _role.CellId);
			Bar.DOSizeDelta(new Vector2(toVal, BarHeight), 0.3f).SetDelay(0.2f).SetEase(Ease.OutQuad).SetId("SubProgressAnim" + _role.CellId).OnComplete(delegate
			{
				callback?.Invoke();
			});
		}

		private void BarBlingAnim(RectTransform Bar)
		{
		}
	}
}

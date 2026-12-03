// Ported from the 2.1 arm64 build (Game.UI.Logic.HeroBar). All methods ported.
// HeroBarHp.Init / HeroBarMp.Init and HeroPanelBuff.Reset (-> ShowEquipBuff) were inlined by IL2CPP; written as the calls.
using Game.Manager;
using Game.Model.PVP;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class HeroBar : MonoBehaviour
	{
		public const string HERO_BAR_PREFAB_PATH = "UI_Battle_HeroBar_Prefab";

		public const string HERO_BAR_HP_MYTEAM_PATH = "UI_Battle_HPProgressBar1";

		public const string HERO_BAR_HP_OTHERTEAM_PATH = "UI_Battle_HPProgressBar2";

		public HeroBarHp heroBarHp;

		public HeroBarMp heroBarMp;

		public HeroPanelBuff heroPanelBuff;

		public SuperSkillTap superSkillTap;

		public Vector3 offset;

		public Transform HeroTarget;

		public RectTransform BarTarget;

		public Image ImgHeroType;

		private Role _role;

		private Camera _Camera;

		private Vector3 _barTargetScale;

		private void Awake()
		{
			_Camera = PvpScene.Instance.SceneCamera;
		}

		private void Update()
		{
			UpdateBarPos();
		}

		private void UpdateBarPos()
		{
			if (HeroTarget != null)
			{
				Vector3 screenPos = _Camera.WorldToScreenPoint(HeroTarget.position);
				BarTarget.anchoredPosition = screenPos + offset;
				FixScale();
			}
		}

		private void FixScale()
		{
			float scale = Mathf.Min(Screen.height / Constant.DesignResolution.y, Screen.width / Constant.DesignResolution.x);
			BarTarget.localScale = _barTargetScale * scale;
		}

		public void Init(Role role)
		{
			_role = role;
			heroBarHp = GetComponent<HeroBarHp>();
			heroBarHp.Init(role);
			heroBarMp = GetComponent<HeroBarMp>();
			heroBarMp.Init(role);
			superSkillTap = GetComponent<SuperSkillTap>();
			superSkillTap.Init(role, heroBarMp);
			heroPanelBuff = GetComponent<HeroPanelBuff>();
			heroPanelBuff.Init(heroBarHp);
			heroPanelBuff.CreateTalentBuff(role.Id, role.TalentID);
			HeroTarget = _role.heroPos.transform;
			_barTargetScale = BarTarget.localScale;
			UpdateBarPos();
			RefreshHeroTpye();
		}

		public void ChangeRolePos(Role role)
		{
			Init(role);
		}

		public void ChangeRoleBarState(bool isDie)
		{
			heroBarHp.MaskHeroBar(isDie);
			heroBarMp.MaskHeroBar(isDie);
			superSkillTap.MaskTapButton(isDie);
			if (isDie)
			{
				heroPanelBuff.Clear();
			}
			else
			{
				heroPanelBuff.Reset();
			}
		}

		private void RefreshHeroTpye()
		{
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_role.Cfg.career_icon);
			if (sprite)
			{
				ImgHeroType.sprite = sprite;
			}
		}
	}
}

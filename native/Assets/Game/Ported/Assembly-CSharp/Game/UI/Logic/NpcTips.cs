// Ported from the 2.1 arm64 build (Game.UI.Logic.NpcTips). All methods ported, incl. the .cctor initializer.
using System.Text;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class NpcTips : BaseDialogLayer
	{
		public static readonly string PREFAB_NPC_TIPS_ITEM = "Ux_Npc_Tips_Item_prefab";

		public RectTransform TipsBg;

		public Text TextName;

		public Text TextLv;

		public Text TextHp;

		public Text TextAtk;

		public Image ImgIcon;

		public RectTransform PanelSkills;

		private CardModel.HeroCard _hero;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_hero = (CardModel.HeroCard)intent.GetExtras().GetObject("hero");
			FillUI();
			CreateSkills();
		}

		private void Start()
		{
			ResetTipsPostion();
		}

		// Puts the tips beside the touch / mouse position (left of it when it fits, else right of it).
		private void ResetTipsPostion()
		{
			Vector2 screenPos = (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
				? Input.GetTouch(0).position
				: (Vector2)Input.mousePosition;
			Vector2 size = TipsBg.sizeDelta;
			Canvas canvas = LayerManager.GetInstance().GetRootCanvas().GetComponent<Canvas>();
			CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
			Camera worldCamera = canvas.worldCamera;
			Vector2 localPoint = Vector2.zero;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, screenPos, worldCamera, out localPoint))
			{
				float x = (localPoint.x - size.x > scaler.referenceResolution.x * -0.5f)
					? localPoint.x - size.x * 0.5f + -10f
					: size.x * 0.5f + localPoint.x + 10f;
				TipsBg.anchoredPosition = new Vector2(x, 0f);
			}
		}

		private void FillUI()
		{
			// As in the original: the file is fetched but not used.
			Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroLvUp_Json.json");
			var cfgLvUp = _hero.cfgLvUp;
			TextName.text = _hero.cfg.hero_name;
			TextLv.text = string.Format("{0}{1}", _hero.lv, LanguageMgr.LanguageUI("battle_role_info_1"));
			TextLv.rectTransform.anchoredPosition = new Vector2(TextName.preferredWidth + 35f, TextLv.rectTransform.anchoredPosition.y);
			if (!string.IsNullOrEmpty(_hero.cfg.career_icon))
			{
				ImgIcon.sprite = UITools.LoadObject<Sprite>(_hero.cfg.career_icon);
			}
			StringBuilder hp = new StringBuilder();
			StringBuilder atk = new StringBuilder();
			hp.Append(LanguageMgr.LanguageUI("battle_role_info_2")).Append("<color=#F1E2C7FF>").Append(cfgLvUp.hpMax)
				.Append("</color> ");
			atk.Append(LanguageMgr.LanguageUI("battle_role_info_3")).Append("<color=#F1E2C7FF>").Append(cfgLvUp.attack)
				.Append("</color> ");
			TextHp.text = hp.ToString();
			TextAtk.text = atk.ToString();
		}

		// One item per skill, except skill types 6, 4, 7 and 1.
		private void CreateSkills()
		{
			foreach (CardModel.HeroCard.Skill skill in _hero.skills)
			{
				if (skill.cfgSkill.skill_type != 6 && skill.cfgSkill.skill_type != 4 && skill.cfgSkill.skill_type != 7 && skill.cfgSkill.skill_type != 1)
				{
					UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(PREFAB_NPC_TIPS_ITEM), PanelSkills, false).GetComponent<NpcTipsItem>().Init(skill, _hero);
				}
			}
		}
	}
}

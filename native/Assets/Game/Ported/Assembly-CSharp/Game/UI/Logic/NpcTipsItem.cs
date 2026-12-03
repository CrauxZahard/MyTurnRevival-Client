// Ported from the 2.1 arm64 build (Game.UI.Logic.NpcTipsItem). All methods ported.
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class NpcTipsItem : MonoBehaviour
	{
		public RectTransform PanelSkillIcon;

		public Text TextSkillDesc;

		private CardModel.HeroCard.Skill _skill;

		private CardModel.HeroCard _hero;

		public void Start()
		{
			FillUI();
		}

		public void Init(CardModel.HeroCard.Skill skill, CardModel.HeroCard hero)
		{
			_skill = skill;
			_hero = hero;
		}

		private void FillUI()
		{
			Cfg_HeroLvUp_JsonReader cfg_HeroLvUp_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroLvUp_Json.json") as Cfg_HeroLvUp_JsonReader;
			int num = 0;
			if (_hero != null)
			{
				num = cfg_HeroLvUp_JsonReader.GetHeroLvUpId(_hero.cfg.hero_id, _hero.lv);
			}
			ExpressionParam expressionParam = new ExpressionParam();
			expressionParam.CfgSkillDefine = _skill.cfgSkill;
			expressionParam.SkillLv = 1;
			expressionParam.CurAtk = (num != 0) ? cfg_HeroLvUp_JsonReader.DataInFile[num].attack : 0;
			expressionParam.PlayerLv = Singleton<PlayerModel>.Ref().BaseInfo.playerLv;
			TextSkillDesc.text = SkillDescExpression.RunParameterExpr(expressionParam);
		}

		private void CreateSkillIcon()
		{
		}
	}
}

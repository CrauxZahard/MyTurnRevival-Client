// Ported from the 2.1 arm64 build (Game.Config.Cfg_HeroTalent_JsonData, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.

namespace Game.Config
{
	public partial class Cfg_HeroTalent_JsonData
	{
		// Ported (2.1 arm64).
		public string GetTalentDescription()
		{
			Game.Model.CardModel.HeroCard heroCard = Tools.Singleton<Game.Model.CardModel>.Ref().GetBaseCard(heroId) as Game.Model.CardModel.HeroCard;
			int curAtk = 0;
			int num = 0;
			if (heroCard != null && heroCard.cfgLvUp != null)
			{
				curAtk = heroCard.cfgLvUp.attack;
				num = heroCard.cfgLvUp.hpMax;
			}
			return Game.Model.TalentDescExpression.RunParameterExpr(new Game.Model.TalentExpressionParam
			{
				CfgSkillDefine = this,
				CurAtk = curAtk,
				CurHp = num,
				MaxHp = num
			});
		}
	}
}

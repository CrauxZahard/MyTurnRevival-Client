// Not ported yet: the members of Cfg_HeroTalent_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using Game.Model;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_HeroTalent_JsonReader
	{
		public static List<CardModel.HeroCard.Skill> GetSkillList(int talentID)
		{
			return null;
		}

		public static bool TryGetHeroTalentBySkill(string skillStr, int heroID, out Cfg_HeroTalent_JsonData talentCfg)
		{
			talentCfg = null;
			return false;
		}

		public static bool TryGetHeroTalentBySkill(int skillID, int heroID, int talentID, out Cfg_HeroTalent_JsonData talentCfg)
		{
			talentCfg = null;
			return false;
		}

		public static Cfg_HeroTalent_JsonData GetConfig(int id)
		{
			return null;
		}

		private static List<int> GetHeroSkillList(int heroID)
		{
			return null;
		}
	}
}

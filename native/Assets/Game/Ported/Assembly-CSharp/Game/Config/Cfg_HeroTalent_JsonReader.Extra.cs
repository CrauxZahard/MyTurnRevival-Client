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

		// Ported (2.1 arm64).
		public static bool TryGetHeroTalentBySkill(int skillID, int heroID, int talentID, out Cfg_HeroTalent_JsonData talentCfg)
		{
			talentCfg = null;
			Cfg_SkillDefine_JsonData config = Cfg_SkillDefine_JsonReader.GetConfig(skillID);
			if (config == null)
			{
				return false;
			}
			if (config.skill_type == 7)
			{
				return false;
			}
			if (!GetHeroSkillList(heroID).Contains(skillID))
			{
				talentCfg = GetConfig(talentID);
			}
			return talentCfg != null;
		}

		// Ported (2.1 arm64).
		public static Cfg_HeroTalent_JsonData GetConfig(int id)
		{
			Cfg_HeroTalent_JsonData value = null;
			Cfg_HeroTalent_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_HeroTalent_Json.json") as Cfg_HeroTalent_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(id, out value);
			return value;
		}

		// Ported (2.1 arm64).
		private static List<int> GetHeroSkillList(int heroID)
		{
			List<int> skillList = new List<int>();
			Cfg_Hero_JsonData config = Cfg_Hero_JsonReader.GetConfig(heroID);
			if (config != null)
			{
				if (!string.IsNullOrEmpty(config.skills))
				{
					System.Array.ForEach(config.skills.Split(';'), (string s) =>
					{
						skillList.Add(int.Parse(s));
					});
				}
				if (!string.IsNullOrEmpty(config.derivedSkill))
				{
					string[] array = config.derivedSkill.Split(';');
					for (int i = 0; i < array.Length; i++)
					{
						skillList.Add(int.Parse(array[i]));
					}
				}
			}
			return skillList;
		}
	}
}

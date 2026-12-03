// Ported from the 2.1 arm64 build (Game.Config.Cfg_HeroTalent_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using Game.Model;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_HeroTalent_JsonReader
	{
		// Ported (2.1 arm64).
		public static List<CardModel.HeroCard.Skill> GetSkillList(int talentID)
		{
			List<int> list = new List<int>();
			Cfg_HeroTalent_JsonData config = GetConfig(talentID);
			if (config != null)
			{
				string text = config.skill;
				if (string.IsNullOrEmpty(text))
				{
					Cfg_Hero_JsonData heroConfig = Cfg_Hero_JsonReader.GetConfig(config.heroId);
					text = ((heroConfig != null) ? heroConfig.skills : string.Empty);
				}
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(';');
					for (int i = 0; i < array.Length; i++)
					{
						list.Add(int.Parse(array[i]));
					}
				}
				if (!string.IsNullOrEmpty(config.derivedSkill))
				{
					string[] array2 = config.derivedSkill.Split(';');
					for (int j = 0; j < array2.Length; j++)
					{
						list.Add(int.Parse(array2[j]));
					}
				}
			}
			List<CardModel.HeroCard.Skill> list2 = new List<CardModel.HeroCard.Skill>(list.Count);
			foreach (int item in list)
			{
				list2.Add(new CardModel.HeroCard.Skill(item));
			}
			return list2;
		}

		// Ported (2.1 arm64).
		public static bool TryGetHeroTalentBySkill(string skillStr, int heroID, out Cfg_HeroTalent_JsonData talentCfg)
		{
			int result = 0;
			talentCfg = null;
			if (string.IsNullOrEmpty(skillStr))
			{
				return false;
			}
			if (!int.TryParse(skillStr, out result))
			{
				return false;
			}
			Cfg_SkillDefine_JsonData config = Cfg_SkillDefine_JsonReader.GetConfig(result);
			if (config == null)
			{
				return false;
			}
			if (config.skill_type == 7)
			{
				return false;
			}
			if (!GetHeroSkillList(heroID).Contains(result))
			{
				Cfg_HeroTalent_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_HeroTalent_Json.json") as Cfg_HeroTalent_JsonReader;
				if (reader != null)
				{
					foreach (Cfg_HeroTalent_JsonData value in reader.mDataInFile.Values)
					{
						if (value.heroId == heroID && ((!string.IsNullOrEmpty(value.skill) && value.skill.Contains(skillStr)) || (!string.IsNullOrEmpty(value.derivedSkill) && value.derivedSkill.Contains(skillStr))))
						{
							talentCfg = value;
							break;
						}
					}
				}
			}
			return talentCfg != null;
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

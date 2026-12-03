// Ported from the 2.1 arm64 build (Game.Model.NpcModel). All methods ported. Revival: none needed.
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Tools;

namespace Game.Model
{
	public class NpcModel : BaseModel
	{
		public Cfg_ArenaNPC_JsonData GetCfg(int id)
		{
			Cfg_ArenaNPC_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_ArenaNPC_Json.json") as Cfg_ArenaNPC_JsonReader).DataInFile.TryGetValue(id, out value);
			return value;
		}

		public List<CardModel.HeroCard> CreateHerosFromNpc(int id)
		{
			Cfg_ArenaNPC_JsonData cfg = GetCfg(id);
			Cfg_Hero_JsonReader heroReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Hero_Json.json") as Cfg_Hero_JsonReader;
			List<CardModel.HeroCard> list = new List<CardModel.HeroCard>();
			if (cfg.heroId0 >= 1)
			{
				CardModel.HeroCard hero = new CardModel.HeroCard();
				hero.id = cfg.heroId0;
				hero.lv = cfg.heroLv0;
				hero.skills = CreateHerosSkillFromNpc(cfg.heroId0);
				heroReader.DataInFile.TryGetValue(cfg.heroId0, out hero.cfg);
				list.Add(hero);
			}
			if (cfg.heroId1 >= 1)
			{
				CardModel.HeroCard hero2 = new CardModel.HeroCard();
				hero2.id = cfg.heroId1;
				hero2.lv = cfg.heroLv1;
				hero2.skills = CreateHerosSkillFromNpc(cfg.heroId1);
				heroReader.DataInFile.TryGetValue(cfg.heroId1, out hero2.cfg);
				list.Add(hero2);
			}
			// The original adds heroes 3 and 4 to the list before looking up their config (same result).
			if (cfg.heroId2 >= 1)
			{
				CardModel.HeroCard hero3 = new CardModel.HeroCard();
				hero3.id = cfg.heroId2;
				hero3.lv = cfg.heroLv2;
				hero3.skills = CreateHerosSkillFromNpc(cfg.heroId2);
				list.Add(hero3);
				heroReader.DataInFile.TryGetValue(cfg.heroId2, out hero3.cfg);
			}
			if (cfg.heroId3 >= 1)
			{
				CardModel.HeroCard hero4 = new CardModel.HeroCard();
				hero4.id = cfg.heroId3;
				hero4.lv = cfg.heroLv3;
				hero4.skills = CreateHerosSkillFromNpc(cfg.heroId3);
				list.Add(hero4);
				heroReader.DataInFile.TryGetValue(cfg.heroId3, out hero4.cfg);
			}
			return list;
		}

		public List<CardModel.HeroCard.Skill> CreateHerosSkillFromNpc(int heroCfgID)
		{
			List<CardModel.HeroCard.Skill> list = new List<CardModel.HeroCard.Skill>();
			List<int> skillIDs = Cfg_Hero_JsonReader.GetOwerSkillIDList(heroCfgID);
			// As in the original, the loop starts at index 1.
			for (int i = 1; i < skillIDs.Count; i++)
			{
				list.Add(new CardModel.HeroCard.Skill(skillIDs[i]));
			}
			return list;
		}
	}
}

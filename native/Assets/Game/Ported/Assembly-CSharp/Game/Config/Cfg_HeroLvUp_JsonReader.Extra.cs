// Not ported yet: the members of Cfg_HeroLvUp_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_HeroLvUp_JsonReader
	{
		private Dictionary<int, List<Cfg_HeroLvUp_JsonData>> HeroIdToList;

		private Dictionary<int, int> HeroIdToMaxLv;

		public void BuildHeroIdToList()
		{
		}

		public List<Cfg_HeroLvUp_JsonData> GetHeroLvUps(int heroId)
		{
			return null;
		}

		public int GetHeroMaxLv(int heroId)
		{
			return 0;
		}

		// Ported (2.1 arm64).
		public int GetHeroLvUpId(int heroCfgId, int heroLv)
		{
			return heroCfgId * 100 + heroLv;
		}

		// Ported (2.1 arm64; GetHeroLvUpId inlined).
		public Cfg_HeroLvUp_JsonData GetHeroLvUpCfg(int heroCfgId, int heroLv)
		{
			Cfg_HeroLvUp_JsonData value = null;
			mDataInFile.TryGetValue(GetHeroLvUpId(heroCfgId, heroLv), out value);
			return value;
		}
	}
}

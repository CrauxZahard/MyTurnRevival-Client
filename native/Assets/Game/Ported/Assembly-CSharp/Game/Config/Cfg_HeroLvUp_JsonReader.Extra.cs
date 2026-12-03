// Ported from the 2.1 arm64 build (Game.Config.Cfg_HeroLvUp_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_HeroLvUp_JsonReader
	{
		// Ported (2.1 arm64): field initializers, .ctor, BuildHeroIdToList, GetHeroLvUps, GetHeroMaxLv.
		private Dictionary<int, List<Cfg_HeroLvUp_JsonData>> HeroIdToList = new Dictionary<int, List<Cfg_HeroLvUp_JsonData>>();

		private Dictionary<int, int> HeroIdToMaxLv = new Dictionary<int, int>();

		public Cfg_HeroLvUp_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(BuildHeroIdToList));
		}

		public void BuildHeroIdToList()
		{
			foreach (KeyValuePair<int, Cfg_HeroLvUp_JsonData> item in mDataInFile)
			{
				List<Cfg_HeroLvUp_JsonData> value = null;
				if (!HeroIdToList.TryGetValue(item.Value.hero_id, out value))
				{
					value = new List<Cfg_HeroLvUp_JsonData>();
					HeroIdToList.Add(item.Value.hero_id, value);
				}
				int value2 = 0;
				if (!HeroIdToMaxLv.TryGetValue(item.Value.hero_id, out value2))
				{
					HeroIdToMaxLv[item.Value.hero_id] = item.Value.heroLv;
				}
				if (item.Value.heroLv > value2)
				{
					HeroIdToMaxLv[item.Value.hero_id] = item.Value.heroLv;
				}
				value.Add(item.Value);
			}
		}

		public List<Cfg_HeroLvUp_JsonData> GetHeroLvUps(int heroId)
		{
			return HeroIdToList[heroId];
		}

		public int GetHeroMaxLv(int heroId)
		{
			int value = 1;
			HeroIdToMaxLv.TryGetValue(heroId, out value);
			return value;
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

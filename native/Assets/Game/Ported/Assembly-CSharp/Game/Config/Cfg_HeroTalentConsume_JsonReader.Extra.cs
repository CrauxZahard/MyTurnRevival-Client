// Ported from the 2.1 arm64 build (Game.Config.Cfg_HeroTalentConsume_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_HeroTalentConsume_JsonReader
	{
		// Ported (2.1 arm64).
		public static Cfg_HeroTalentConsume_JsonData GetConfig(int id)
		{
			Cfg_HeroTalentConsume_JsonData value = null;
			Cfg_HeroTalentConsume_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_HeroTalentConsume_Json.json") as Cfg_HeroTalentConsume_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(id, out value);
			return value;
		}

		// Ported (2.1 arm64).
		public static int GetTalentConsumeNum(int cfgID, int heroID)
		{
			Cfg_HeroTalentConsume_JsonData config = GetConfig(cfgID);
			if (config == null)
			{
				return 0;
			}
			Cfg_Hero_JsonData heroConfig = Cfg_Hero_JsonReader.GetConfig(heroID);
			if (heroConfig == null)
			{
				return config.bronzeCardConsume;
			}
			switch (heroConfig.rare)
			{
			case 1:
				return config.bronzeCardConsume;
			case 2:
				return config.silverCardConsume;
			case 3:
				return config.goldCardConsume;
			default:
				return 0;
			}
		}
	}
}

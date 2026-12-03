// Ported from the 2.1 arm64 build (Game.Config.Cfg_ActiveSeason_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_ActiveSeason_JsonReader
	{
		// Ported (2.1 arm64).
		public static Cfg_ActiveSeason_JsonData GetActiveSeasonConfig(int season)
		{
			Cfg_ActiveSeason_JsonData value = null;
			Cfg_ActiveSeason_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_ActiveSeason_Json.json") as Cfg_ActiveSeason_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(season, out value);
			return value;
		}

		// Ported (2.1 arm64).
		public static int GetActiveLevelLimit(int season)
		{
			Cfg_ActiveSeason_JsonData activeSeasonConfig = GetActiveSeasonConfig(season);
			if (activeSeasonConfig == null)
			{
				return 0;
			}
			return activeSeasonConfig.activeLevelLimit;
		}
	}
}

// Not ported yet: the members of Cfg_ActiveSeason_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_ActiveSeason_JsonReader
	{
		public static Cfg_ActiveSeason_JsonData GetActiveSeasonConfig(int season)
		{
			return null;
		}

		public static int GetActiveLevelLimit(int season)
		{
			return 0;
		}
	}
}

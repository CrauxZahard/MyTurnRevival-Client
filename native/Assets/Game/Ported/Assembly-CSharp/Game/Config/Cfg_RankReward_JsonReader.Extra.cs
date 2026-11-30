// Not ported yet: the members of Cfg_RankReward_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_RankReward_JsonReader
	{
		private Dictionary<int, List<Cfg_RankReward_JsonData>> dicItemlist;

		public Cfg_RankReward_JsonData GetRankRewardFromMonth(int month, int mods = 5)
		{
			return null;
		}

		public List<Cfg_RankReward_JsonData> GetRankRewardListFromMonth(int month, int mods)
		{
			return null;
		}

		private void BuildListData()
		{
		}
	}
}

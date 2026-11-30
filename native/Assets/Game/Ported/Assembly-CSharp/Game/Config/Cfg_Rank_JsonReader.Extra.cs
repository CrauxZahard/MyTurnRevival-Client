// Not ported yet: the members of Cfg_Rank_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Rank_JsonReader
	{
		public class RankModeBigRank
		{
			public int weekReward;

			public Cfg_Rank_JsonData rankData;
		}

		public Dictionary<int, List<Cfg_Rank_JsonData>> DicData;

		public Dictionary<int, List<RankModeBigRank>> DicModeBigRank;

		private void FillListData()
		{
		}

		public List<RankModeBigRank> GetBigRankFromMods(int mode)
		{
			return null;
		}

		public Cfg_Rank_JsonData[] GetRankTotalPoint(int point, int mode)
		{
			return null;
		}

		public Cfg_Rank_JsonData GetRankJsonDataFromRank(int rank, int mode)
		{
			return null;
		}
	}
}

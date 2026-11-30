// Not ported yet: the members of Cfg_ArenaRank_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_ArenaRank_JsonReader
	{
		public enum ArenaMode
		{
			Arena = 1,
			Peak = 2
		}

		private Cfg_ArenaRank_JsonData MinRankData;

		private Cfg_ArenaRank_JsonData PeakMinRankData;

		private Cfg_ArenaRank_JsonData MaxRankData;

		private Cfg_ArenaRank_JsonData PeakMaxRankData;

		private Dictionary<int, Cfg_ArenaRank_JsonData> RankToData;

		private Dictionary<int, Cfg_ArenaRank_JsonData> PeakRankToData;

		public Dictionary<int, Cfg_ArenaRank_JsonData> unlockItemIdToRankData;

		private void OnLoadCompleted()
		{
		}

		public Cfg_ArenaRank_JsonData GetRankData(int rank, ArenaMode mode = ArenaMode.Arena)
		{
			return null;
		}

		public Cfg_ArenaRank_JsonData GetMinRankData(ArenaMode mode = ArenaMode.Arena)
		{
			return null;
		}

		public Cfg_ArenaRank_JsonData GetMaxRankData(ArenaMode mode = ArenaMode.Arena)
		{
			return null;
		}

		public void GetStarNumAndGrade(int Score, out int StarNum, out int StarNumMax, out int Grade)
		{
			StarNum = default(int);
			StarNumMax = default(int);
			Grade = default(int);
		}

		public void GetStarNumAndGrade(int Score, ArenaMode mode, out int StarNum, out int StarNumMax, out int Grade)
		{
			StarNum = default(int);
			StarNumMax = default(int);
			Grade = default(int);
		}

		private void BuildRankToDataTable()
		{
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Config.Cfg_ArenaRank_JsonReader, the members outside the generated config pattern). All members ported.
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

		// Ported (2.1 arm64): field initializers, .ctor and all methods below.
		private Cfg_ArenaRank_JsonData MinRankData;

		private Cfg_ArenaRank_JsonData PeakMinRankData;

		private Cfg_ArenaRank_JsonData MaxRankData;

		private Cfg_ArenaRank_JsonData PeakMaxRankData;

		private Dictionary<int, Cfg_ArenaRank_JsonData> RankToData = new Dictionary<int, Cfg_ArenaRank_JsonData>();

		private Dictionary<int, Cfg_ArenaRank_JsonData> PeakRankToData = new Dictionary<int, Cfg_ArenaRank_JsonData>();

		public Dictionary<int, Cfg_ArenaRank_JsonData> unlockItemIdToRankData = new Dictionary<int, Cfg_ArenaRank_JsonData>();

		public Cfg_ArenaRank_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(OnLoadCompleted));
		}

		private void OnLoadCompleted()
		{
			BuildRankToDataTable();
		}

		public Cfg_ArenaRank_JsonData GetRankData(int rank, ArenaMode mode = ArenaMode.Arena)
		{
			Cfg_ArenaRank_JsonData value = null;
			if (mode == ArenaMode.Arena)
			{
				if (RankToData.TryGetValue(rank, out value))
				{
					return value;
				}
				UnityEngine.Debug.LogWarningFormat("ArenaRank Table Error! Rank:{0} do not contain data.", rank);
			}
			else
			{
				if (PeakRankToData.TryGetValue(rank, out value))
				{
					return value;
				}
				UnityEngine.Debug.LogWarningFormat("PeakArenaRank Table Error! Rank:{0} do not contain data.", rank);
			}
			return null;
		}

		public Cfg_ArenaRank_JsonData GetMinRankData(ArenaMode mode = ArenaMode.Arena)
		{
			if (mode != ArenaMode.Arena)
			{
				return PeakMinRankData;
			}
			return MinRankData;
		}

		public Cfg_ArenaRank_JsonData GetMaxRankData(ArenaMode mode = ArenaMode.Arena)
		{
			if (mode != ArenaMode.Arena)
			{
				return PeakMaxRankData;
			}
			return MaxRankData;
		}

		public void GetStarNumAndGrade(int Score, out int StarNum, out int StarNumMax, out int Grade)
		{
			GetStarNumAndGrade(Score, ArenaMode.Arena, out StarNum, out StarNumMax, out Grade);
		}

		// The rank lookups use RankToData whatever the mode (as in the original); only the min/max rank follow the mode.
		public void GetStarNumAndGrade(int Score, ArenaMode mode, out int StarNum, out int StarNumMax, out int Grade)
		{
			Cfg_ArenaRank_JsonData maxRankData = GetMaxRankData(mode);
			Cfg_ArenaRank_JsonData minRankData = GetMinRankData(mode);
			int maxRank = maxRankData.rank;
			Grade = minRankData.rank;
			StarNum = 0;
			StarNumMax = 0;
			int lastTotalPoint = 0;
			for (int i = minRankData.rank; i <= maxRank; i++)
			{
				Cfg_ArenaRank_JsonData value = null;
				if (RankToData.TryGetValue(i, out value))
				{
					if (value.totalPoint > Score)
					{
						StarNum = Score + 1 - lastTotalPoint;
						break;
					}
					Grade = value.rank;
					lastTotalPoint = value.totalPoint;
				}
			}
			if (Grade == maxRank)
			{
				StarNum = Score + 1 - maxRankData.totalPoint;
				StarNumMax = 0;
				return;
			}
			Cfg_ArenaRank_JsonData value2 = null;
			if (RankToData.TryGetValue(Grade, out value2))
			{
				Cfg_ArenaRank_JsonData value3 = null;
				if (RankToData.TryGetValue(Grade + 1, out value3))
				{
					StarNumMax = value3.totalPoint - value2.totalPoint;
					return;
				}
				UnityEngine.Debug.LogWarningFormat("ArenaRank Table Error! Rank:{0} do not contain data.", Grade + 1);
			}
			else
			{
				UnityEngine.Debug.LogWarningFormat("ArenaRank Table Error! Rank:{0} do not contain data.", Grade);
			}
			StarNumMax = 0;
		}

		private void BuildRankToDataTable()
		{
			int maxRank = 0;
			int minRank = int.MaxValue;
			int peakMaxRank = 0;
			int peakMinRank = int.MaxValue;
			foreach (Cfg_ArenaRank_JsonData value in mDataInFile.Values)
			{
				if (value.mode == 1)
				{
					if (value.rank > maxRank)
					{
						MaxRankData = value;
						maxRank = value.rank;
					}
					if (value.rank < minRank)
					{
						MinRankData = value;
						minRank = value.rank;
					}
					RankToData[value.rank] = value;
				}
				else
				{
					if (value.rank > peakMaxRank)
					{
						PeakMaxRankData = value;
						peakMaxRank = value.rank;
					}
					if (value.rank < peakMinRank)
					{
						PeakMinRankData = value;
						peakMinRank = value.rank;
					}
					PeakRankToData[value.rank] = value;
				}
			}
		}
	}
}

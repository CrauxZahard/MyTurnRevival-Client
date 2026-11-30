// Members of Cfg_Rank_JsonReader outside the generated config pattern.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
// Ported (2.1 arm64): .ctor (field initializers + FillListData as finish callback), FillListData, GetBigRankFromMods,
// GetRankTotalPoint, GetRankJsonDataFromRank. DicModeBigRank is never filled by the C# (only through the Lua wrap).
using System.Collections.Generic;
using System.Linq;
using MojoUnity;
using UnityEngine;

namespace Game.Config
{
	public partial class Cfg_Rank_JsonReader
	{
		public class RankModeBigRank
		{
			public int weekReward;

			public Cfg_Rank_JsonData rankData;
		}

		public Dictionary<int, List<Cfg_Rank_JsonData>> DicData = new Dictionary<int, List<Cfg_Rank_JsonData>>();

		public Dictionary<int, List<RankModeBigRank>> DicModeBigRank = new Dictionary<int, List<RankModeBigRank>>();

		public Cfg_Rank_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(FillListData));
		}

		private void FillListData()
		{
			List<Cfg_Rank_JsonData> value = new List<Cfg_Rank_JsonData>();
			foreach (KeyValuePair<int, Cfg_Rank_JsonData> item in mDataInFile)
			{
				Cfg_Rank_JsonData data = item.Value;
				if (DicData.TryGetValue(data.mods, out value))
				{
					value.Add(data);
				}
				else
				{
					DicData[data.mods] = new List<Cfg_Rank_JsonData>();
					DicData[data.mods].Add(data);
				}
			}
		}

		public List<RankModeBigRank> GetBigRankFromMods(int mode)
		{
			List<RankModeBigRank> value = new List<RankModeBigRank>();
			if (!DicModeBigRank.TryGetValue(mode, out value))
			{
				Debug.LogError("Rank Table is error!!!");
			}
			return value;
		}

		public Cfg_Rank_JsonData[] GetRankTotalPoint(int point, int mode)
		{
			List<Cfg_Rank_JsonData> list = DicData[mode];
			int lowIndex;
			int highIndex;
			if (point < 1)
			{
				lowIndex = 0;
				highIndex = 1;
			}
			else
			{
				highIndex = list.FindIndex((Cfg_Rank_JsonData x) => x.totalPoint > point);
				if (highIndex != -1)
				{
					lowIndex = System.Math.Max(highIndex - 1, 0);
				}
				else
				{
					lowIndex = list.Count() - 1;
					highIndex = lowIndex;
				}
			}
			Cfg_Rank_JsonData[] array = new Cfg_Rank_JsonData[2];
			array[0] = list[lowIndex];
			array[1] = list[highIndex];
			return array;
		}

		public Cfg_Rank_JsonData GetRankJsonDataFromRank(int rank, int mode)
		{
			List<Cfg_Rank_JsonData> list = DicData[mode];
			int num = list.FindIndex((Cfg_Rank_JsonData x) => x.rank == rank);
			if (num != -1)
			{
				return list[num];
			}
			return null;
		}
	}
}

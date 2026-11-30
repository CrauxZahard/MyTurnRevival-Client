// Ported: the members of Cfg_ArenaStarTotal_JsonReader outside the generated config pattern (constructor, BuildOwerData,
// GetArenaStarTotal, GetArenaStarDataFromLv). tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using System.Linq;
using Game.Model;
using MojoUnity;
using Tools;

namespace Game.Config
{
	public partial class Cfg_ArenaStarTotal_JsonReader
	{
		public List<Cfg_ArenaStarTotal_JsonData> ListData = new List<Cfg_ArenaStarTotal_JsonData>();

		public Cfg_ArenaStarTotal_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(BuildOwerData));
		}

		private void BuildOwerData()
		{
			foreach (KeyValuePair<int, Cfg_ArenaStarTotal_JsonData> item in mDataInFile)
			{
				ListData.Add(item.Value);
			}
			ListData.Sort((Cfg_ArenaStarTotal_JsonData a, Cfg_ArenaStarTotal_JsonData b) => a.totalStar.CompareTo(b.totalStar));
		}

		public Cfg_ArenaStarTotal_JsonData[] GetArenaStarTotal(int star)
		{
			int prevIndex;
			int nextIndex;
			if (star < 1)
			{
				prevIndex = 0;
				nextIndex = 1;
			}
			else
			{
				int index = ListData.FindIndex((Cfg_ArenaStarTotal_JsonData c) => c.totalStar > star);
				if (index == -1)
				{
					nextIndex = ListData.Count() - 1;
					prevIndex = nextIndex;
				}
				else
				{
					prevIndex = System.Math.Max(index - 1, 0);
					nextIndex = index;
					// PORT?: loop bound is literally Count() + ~index (= Count() - index - 1) in the arm64
					for (int i = index; i < ListData.Count() - index - 1; i++)
					{
						NewArenaModel.StarReward starReward = Singleton<NewArenaModel>.Ref().newArena.GetStarRewardByStar(ListData[i].totalStar);
						if (starReward != null && starReward.status != NewArenaModel.StarRewardStatus.Received)
						{
							nextIndex = i;
							break;
						}
					}
				}
			}
			return new Cfg_ArenaStarTotal_JsonData[2]
			{
				ListData[prevIndex],
				ListData[nextIndex]
			};
		}

		public Cfg_ArenaStarTotal_JsonData GetArenaStarDataFromLv(int lv)
		{
			return ListData.Find((Cfg_ArenaStarTotal_JsonData c) => c.lv == lv);
		}
	}
}

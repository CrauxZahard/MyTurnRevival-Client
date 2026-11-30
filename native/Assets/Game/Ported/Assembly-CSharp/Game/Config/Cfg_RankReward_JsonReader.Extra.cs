// Ported: the members of Cfg_RankReward_JsonReader outside the generated config pattern (constructor, field initializer,
// GetRankRewardFromMonth, GetRankRewardListFromMonth, BuildListData). tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_RankReward_JsonReader
	{
		private Dictionary<int, List<Cfg_RankReward_JsonData>> dicItemlist = new Dictionary<int, List<Cfg_RankReward_JsonData>>();

		public Cfg_RankReward_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(BuildListData));
		}

		public Cfg_RankReward_JsonData GetRankRewardFromMonth(int month, int mods = 5)
		{
			return null;
		}

		public List<Cfg_RankReward_JsonData> GetRankRewardListFromMonth(int month, int mods)
		{
			List<Cfg_RankReward_JsonData> value = null;
			dicItemlist.TryGetValue(mods, out value);
			return value.FindAll((Cfg_RankReward_JsonData s) => s.month == month);
		}

		private void BuildListData()
		{
			List<Cfg_RankReward_JsonData> value = null;
			foreach (KeyValuePair<int, Cfg_RankReward_JsonData> item in mDataInFile)
			{
				Cfg_RankReward_JsonData data = item.Value;
				if (dicItemlist.TryGetValue(data.mods, out value))
				{
					value.Add(data);
					continue;
				}
				value = new List<Cfg_RankReward_JsonData>();
				value.Add(data);
				dicItemlist.Add(data.mods, value);
			}
		}
	}
}

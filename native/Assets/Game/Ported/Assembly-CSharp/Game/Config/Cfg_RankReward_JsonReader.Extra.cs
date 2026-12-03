// Ported from the 2.1 arm64 build (Game.Config.Cfg_RankReward_JsonReader, the members outside the generated config pattern). All members ported.
// tools/native_gen_cfg.py creates this file once and never overwrites it.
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

		// Ported (RVA 0x120b2b4): the original body is only "return null" (mov x0, xzr; ret).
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

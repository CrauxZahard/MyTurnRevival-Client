// Ported from the 2.1 arm64 build (Game.Config.Cfg_ActiveReward_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_ActiveReward_JsonReader
	{
		// Ported (2.1 arm64): field initializers, .ctor, OnFinishReadDataFromFile, GetSortedAwardsCfgs, SortByLevel.
		public Dictionary<int, List<Cfg_ActiveReward_JsonData>> dicActiveReward = new Dictionary<int, List<Cfg_ActiveReward_JsonData>>();

		private List<Cfg_ActiveReward_JsonData> normalCfgs = new List<Cfg_ActiveReward_JsonData>();

		private List<Cfg_ActiveReward_JsonData> forPayCfgs = new List<Cfg_ActiveReward_JsonData>();

		public Cfg_ActiveReward_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(OnFinishReadDataFromFile));
		}

		private void OnFinishReadDataFromFile()
		{
			normalCfgs.Clear();
			forPayCfgs.Clear();
			foreach (Cfg_ActiveReward_JsonData value in mDataInFile.Values)
			{
				if (value.awardType == 1)
				{
					normalCfgs.Add(value);
				}
				else
				{
					forPayCfgs.Add(value);
				}
			}
		}

		// Ported (2.1 arm64).
		public static bool IsAwardValid(Cfg_ActiveReward_JsonData config)
		{
			if (config == null)
			{
				return false;
			}
			return config.commonAward != 0 || config.choiceAward1 != 0;
		}

		public void GetSortedAwardsCfgs(int month, out List<Cfg_ActiveReward_JsonData> normalCfgs, out List<Cfg_ActiveReward_JsonData> forPayCfgs)
		{
			normalCfgs = null;
			forPayCfgs = null;
			int levelLimit = Cfg_ActiveSeason_JsonReader.GetActiveLevelLimit(month);
			if (this.normalCfgs != null)
			{
				normalCfgs = this.normalCfgs.FindAll((Cfg_ActiveReward_JsonData c) => c.season == month && c.activeLv <= levelLimit);
				if (normalCfgs != null)
				{
					normalCfgs.Sort(SortByLevel);
				}
			}
			if (this.forPayCfgs != null)
			{
				forPayCfgs = this.forPayCfgs.FindAll((Cfg_ActiveReward_JsonData c) => c.season == month && c.activeLv <= levelLimit);
				if (forPayCfgs != null)
				{
					forPayCfgs.Sort(SortByLevel);
				}
			}
		}

		private int SortByLevel(Cfg_ActiveReward_JsonData a, Cfg_ActiveReward_JsonData b)
		{
			return a.activeLv.CompareTo(b.activeLv);
		}
	}
}

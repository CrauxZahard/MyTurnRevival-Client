// Not ported yet: the members of Cfg_ActiveReward_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_ActiveReward_JsonReader
	{
		public Dictionary<int, List<Cfg_ActiveReward_JsonData>> dicActiveReward;

		private List<Cfg_ActiveReward_JsonData> normalCfgs;

		private List<Cfg_ActiveReward_JsonData> forPayCfgs;

		private void OnFinishReadDataFromFile()
		{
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
		}

		private int SortByLevel(Cfg_ActiveReward_JsonData a, Cfg_ActiveReward_JsonData b)
		{
			return 0;
		}
	}
}

// Not ported yet: the members of Cfg_PeakAward_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_PeakAward_JsonReader
	{
		public Dictionary<int, Cfg_PeakAward_JsonData> winCountToPeakAwardData;

		private void BuildPeakWinCountToLvTable()
		{
		}

		public Cfg_PeakAward_JsonData GetPeakAwardDataByWinNum(int winNum)
		{
			return null;
		}
	}
}

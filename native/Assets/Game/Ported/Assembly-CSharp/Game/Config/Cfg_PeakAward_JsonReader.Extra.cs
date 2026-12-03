// Ported from the 2.1 arm64 build (Game.Config.Cfg_PeakAward_JsonReader, the members outside the generated config pattern). All members ported.
// tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_PeakAward_JsonReader
	{
		public Dictionary<int, Cfg_PeakAward_JsonData> winCountToPeakAwardData = new Dictionary<int, Cfg_PeakAward_JsonData>();

		// Ported (RVA 0x12090e0): the callback is assigned, not combined.
		public Cfg_PeakAward_JsonReader()
		{
			finishInitCallback = new OnFinishInitCallback(BuildPeakWinCountToLvTable);
		}

		// Ported (RVA 0x1209184).
		private void BuildPeakWinCountToLvTable()
		{
			foreach (Cfg_PeakAward_JsonData value in mDataInFile.Values)
			{
				winCountToPeakAwardData[value.winCount] = value;
			}
		}

		// Ported (RVA 0x120930c).
		public Cfg_PeakAward_JsonData GetPeakAwardDataByWinNum(int winNum)
		{
			Cfg_PeakAward_JsonData value = null;
			winCountToPeakAwardData.TryGetValue(winNum, out value);
			return value;
		}
	}
}

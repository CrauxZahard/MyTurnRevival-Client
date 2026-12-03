// Ported from the 2.1 arm64 build (Game.Config.Cfg_Equip_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Equip_JsonReader
	{
		// Ported (2.1 arm64): field initializer, .ctor, OnFinishReadDataFromFile, GetRankUnlockEquipIdList.
		// Nothing in the 2.1 code fills RankUnlockEquipCfgId: the finish callback only clears it, so the getter returns null.
		private Dictionary<int, List<int>> RankUnlockEquipCfgId = new Dictionary<int, List<int>>();

		public Cfg_Equip_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(OnFinishReadDataFromFile));
		}

		private void OnFinishReadDataFromFile()
		{
			RankUnlockEquipCfgId.Clear();
		}

		public List<int> GetRankUnlockEquipIdList(int rankGrade)
		{
			List<int> value = null;
			RankUnlockEquipCfgId.TryGetValue(rankGrade, out value);
			return value;
		}
	}
}

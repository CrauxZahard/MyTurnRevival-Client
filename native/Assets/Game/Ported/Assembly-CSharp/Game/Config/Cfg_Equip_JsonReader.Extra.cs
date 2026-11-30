// Not ported yet: the members of Cfg_Equip_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Equip_JsonReader
	{
		private Dictionary<int, List<int>> RankUnlockEquipCfgId;

		private void OnFinishReadDataFromFile()
		{
		}

		public List<int> GetRankUnlockEquipIdList(int rankGrade)
		{
			return null;
		}
	}
}

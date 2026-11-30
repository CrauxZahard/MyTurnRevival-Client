// Not ported yet: the members of Cfg_EquipLvUp_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_EquipLvUp_JsonReader
	{
		private Dictionary<int, int> EquipMaxLvTable;

		private void BuildMaxLvTable()
		{
		}

		public Cfg_EquipLvUp_JsonData GetData(int equipId, int lv)
		{
			return null;
		}

		public int GetEquipMaxLv(int equipId)
		{
			return 0;
		}

		// Ported (2.1 arm64).
		public int GetEquipLvUpId(int id, int lv)
		{
			return id * 100 + lv;
		}

		// Ported (2.1 arm64; GetEquipLvUpId inlined).
		public Cfg_EquipLvUp_JsonData GetEquipLvUpCfg(int id, int lv)
		{
			Cfg_EquipLvUp_JsonData value = null;
			mDataInFile.TryGetValue(GetEquipLvUpId(id, lv), out value);
			return value;
		}
	}
}

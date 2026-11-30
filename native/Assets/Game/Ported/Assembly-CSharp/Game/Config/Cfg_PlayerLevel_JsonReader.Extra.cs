// Not ported yet: the members of Cfg_PlayerLevel_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_PlayerLevel_JsonReader
	{
		public Dictionary<int, int> unlockItemIdToLv;

		private void BuildUnlockItemIdToLvTable()
		{
		}

		public int GetItemUnlockLv(int itemId)
		{
			return 0;
		}
	}
}

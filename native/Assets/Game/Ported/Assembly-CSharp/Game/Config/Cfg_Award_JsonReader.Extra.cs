// Not ported yet: the members of Cfg_Award_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using Game.Model;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Award_JsonReader
	{
		public List<ItemModel.Item> BuildAwardItemList(int rankAwardId)
		{
			return null;
		}

		public void AddAwardItemToList(int rankAwardId, ref List<ItemModel.Item> itemList)
		{
		}

		public static Cfg_Award_JsonData GetConfig(int id)
		{
			return null;
		}
	}
}

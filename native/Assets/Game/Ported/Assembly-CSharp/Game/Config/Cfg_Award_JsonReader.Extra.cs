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

		// Ported (2.1 arm64).
		public static Cfg_Award_JsonData GetConfig(int id)
		{
			Cfg_Award_JsonData value = null;
			Cfg_Award_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(id, out value);
			return value;
		}
	}
}

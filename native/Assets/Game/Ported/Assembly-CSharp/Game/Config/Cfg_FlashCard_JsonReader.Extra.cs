// Not ported yet: the members of Cfg_FlashCard_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_FlashCard_JsonReader
	{
		// Ported (2.1 arm64).
		public static Cfg_FlashCard_JsonData GetConfig(int id)
		{
			Cfg_FlashCard_JsonData value = null;
			Cfg_FlashCard_JsonReader cfg_FlashCard_JsonReader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_FlashCard_Json.json") as Cfg_FlashCard_JsonReader;
			if (cfg_FlashCard_JsonReader == null)
			{
				return null;
			}
			cfg_FlashCard_JsonReader.mDataInFile.TryGetValue(id, out value);
			return value;
		}
	}
}

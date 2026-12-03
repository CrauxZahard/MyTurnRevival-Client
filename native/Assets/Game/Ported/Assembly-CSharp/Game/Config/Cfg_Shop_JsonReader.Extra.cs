// Ported from the 2.1 arm64 build (Game.Config.Cfg_Shop_JsonReader, the members outside the generated config pattern). All members ported.
// tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Shop_JsonReader
	{
		// Ported (2.1 arm64).
		public static Cfg_Shop_JsonData GetConfig(int id)
		{
			Cfg_Shop_JsonData value = null;
			Cfg_Shop_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Shop_Json.json") as Cfg_Shop_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(id, out value);
			return value;
		}
	}
}

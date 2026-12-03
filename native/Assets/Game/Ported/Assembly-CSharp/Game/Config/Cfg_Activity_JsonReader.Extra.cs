// Ported from the 2.1 arm64 build (Game.Config.Cfg_Activity_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Activity_JsonReader
	{
		// Ported (2.1 arm64).
		public static Cfg_Activity_JsonData GetConfig(int id)
		{
			Cfg_Activity_JsonData value = null;
			Cfg_Activity_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Activity_Json.json") as Cfg_Activity_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(id, out value);
			return value;
		}
	}
}

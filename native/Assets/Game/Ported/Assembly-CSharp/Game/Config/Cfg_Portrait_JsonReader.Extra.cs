// Not ported yet: the members of Cfg_Portrait_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Portrait_JsonReader
	{
		// Ported (2.1 arm64).
		public static Cfg_Portrait_JsonData GetConfig(int id)
		{
			Cfg_Portrait_JsonData value = null;
			Cfg_Portrait_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Portrait_Json.json") as Cfg_Portrait_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(id, out value);
			return value;
		}
	}
}

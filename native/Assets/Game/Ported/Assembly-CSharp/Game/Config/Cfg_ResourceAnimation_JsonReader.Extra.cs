// Not ported yet: the members of Cfg_ResourceAnimation_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_ResourceAnimation_JsonReader
	{
		public Dictionary<int, Cfg_ResourceAnimation_JsonData> ResourceAnimationList;

		private void OnLoadCompleted()
		{
		}

		public static Cfg_ResourceAnimation_JsonData GetResourceAnimConfig(int eventId)
		{
			return null;
		}
	}
}

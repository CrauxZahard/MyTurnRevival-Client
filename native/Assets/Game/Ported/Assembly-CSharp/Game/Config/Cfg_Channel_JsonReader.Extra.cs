// Not ported yet: the members of Cfg_Channel_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Channel_JsonReader
	{
		public Dictionary<string, Cfg_Channel_JsonData> ChannelList;

		private void OnLoadCompleted()
		{
		}

		public static Cfg_Channel_JsonData GetChannelConfig(string channelID)
		{
			return null;
		}
	}
}

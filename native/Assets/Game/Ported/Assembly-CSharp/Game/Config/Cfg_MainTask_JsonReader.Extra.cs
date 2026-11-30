// Not ported yet: the members of Cfg_MainTask_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_MainTask_JsonReader
	{
		private List<Cfg_MainTask_JsonData> _mainConfigs;

		private List<Cfg_MainTask_JsonData> _weeklyConfigs;

		private int _maxWeeklyPosition;

		public void BuildLists()
		{
		}

		public List<Cfg_MainTask_JsonData> GetConfig(bool isWeekly)
		{
			return null;
		}

		public int GetCount(bool isWeekly)
		{
			return 0;
		}
	}
}

// Not ported yet: the members of Cfg_Task_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Task_JsonReader
	{
		public Dictionary<int, List<Cfg_Task_JsonData>> DicData;

		public Dictionary<int, List<Cfg_Task_JsonData>> AchieveShowPosDicData;

		public Dictionary<int, List<Cfg_Task_JsonData>> WarOrderShowPosDicData;
	}
}

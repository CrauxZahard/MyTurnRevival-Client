// Not ported yet: the members of Cfg_Task_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Task_JsonReader
	{
		// Field initializers ported from the 2.1 .ctor (who fills these is not ported yet).
		public Dictionary<int, List<Cfg_Task_JsonData>> DicData = new Dictionary<int, List<Cfg_Task_JsonData>>();

		public Dictionary<int, List<Cfg_Task_JsonData>> AchieveShowPosDicData = new Dictionary<int, List<Cfg_Task_JsonData>>();

		public Dictionary<int, List<Cfg_Task_JsonData>> WarOrderShowPosDicData = new Dictionary<int, List<Cfg_Task_JsonData>>();
	}
}

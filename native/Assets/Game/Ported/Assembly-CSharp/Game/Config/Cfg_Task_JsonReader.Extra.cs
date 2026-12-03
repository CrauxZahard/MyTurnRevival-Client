// Ported from the 2.1 arm64 build (Game.Config.Cfg_Task_JsonReader, the members outside the generated config pattern). All members ported.
// tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Task_JsonReader
	{
		// Ported (RVA 0x121453c): the .ctor only creates these (no finish callback); they are filled outside this class.
		public Dictionary<int, List<Cfg_Task_JsonData>> DicData = new Dictionary<int, List<Cfg_Task_JsonData>>();

		public Dictionary<int, List<Cfg_Task_JsonData>> AchieveShowPosDicData = new Dictionary<int, List<Cfg_Task_JsonData>>();

		public Dictionary<int, List<Cfg_Task_JsonData>> WarOrderShowPosDicData = new Dictionary<int, List<Cfg_Task_JsonData>>();
	}
}

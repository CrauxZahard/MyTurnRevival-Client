// Not ported yet: the members of Cfg_NameFilter_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_NameFilter_JsonReader
	{
		private void OnFinishReadDataFromFile()
		{
		}

		public bool CheckName(string Name)
		{
			return false;
		}

		public static bool Replace(string src, out string dest, char newChar = '*')
		{
			dest = null;
			return false;
		}
	}
}

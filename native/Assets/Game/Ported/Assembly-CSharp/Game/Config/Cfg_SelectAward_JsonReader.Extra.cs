// Ported from the 2.1 arm64 build (Game.Config.Cfg_SelectAward_JsonReader, the members outside the generated config pattern). All members ported.
// tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_SelectAward_JsonReader
	{
		// Ported (2.1 arm64).
		public List<Cfg_SelectAward_JsonData> GetSelectAwards(int selectId)
		{
			List<Cfg_SelectAward_JsonData> list = new List<Cfg_SelectAward_JsonData>();
			foreach (Cfg_SelectAward_JsonData value in mDataInFile.Values)
			{
				if (value.selectId == selectId)
				{
					list.Add(value);
				}
			}
			return list;
		}
	}
}

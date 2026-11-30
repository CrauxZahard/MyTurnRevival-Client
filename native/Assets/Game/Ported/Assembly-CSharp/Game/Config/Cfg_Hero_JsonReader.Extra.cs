// Not ported yet: the members of Cfg_Hero_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Hero_JsonReader
	{
		private Dictionary<int, List<int>> RankUnlockHeroCfgId;

		private void OnFinishReadDataFromFile()
		{
		}

		public List<int> GetRankUnlockHeroIdList(int rankGrade)
		{
			return null;
		}

		public static List<int> GetOwerSkillIDList(int heroID, bool derivativeSkill = false)
		{
			return null;
		}

		public static Cfg_Hero_JsonData GetConfig(int id)
		{
			return null;
		}
	}
}

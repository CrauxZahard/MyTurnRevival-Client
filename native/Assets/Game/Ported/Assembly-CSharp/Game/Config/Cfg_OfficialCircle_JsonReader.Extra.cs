// Not ported yet: the members of Cfg_OfficialCircle_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using Game.Model;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_OfficialCircle_JsonReader
	{
		public static int GetOfficialId(int id)
		{
			return 0;
		}

		public static int GetConfigId(int officialId)
		{
			return 0;
		}

		// Ported (2.1 arm64).
		public static bool IsOfficial(int id)
		{
			return id > 100000000;
		}

		public static Cfg_OfficialCircle_JsonData GetConfig(int id)
		{
			return null;
		}

		public static List<MomentModel.Reply> GetOfficialCommentList(int groupId, int atId)
		{
			return null;
		}
	}
}

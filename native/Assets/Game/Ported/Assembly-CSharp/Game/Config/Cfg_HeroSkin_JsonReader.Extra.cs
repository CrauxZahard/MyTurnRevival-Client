// Not ported yet: the members of Cfg_HeroSkin_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_HeroSkin_JsonReader
	{
		private Dictionary<int, List<Cfg_HeroSkin_JsonData>> _heroIDToSkinData;

		private void OnFinishReadDataFromFile()
		{
		}

		private void RefreshHeroData()
		{
		}

		public List<Cfg_HeroSkin_JsonData> GetHeroSkins(int roleID)
		{
			return null;
		}

		public static Cfg_HeroSkin_JsonData GetConfig(int id)
		{
			return null;
		}
	}
}

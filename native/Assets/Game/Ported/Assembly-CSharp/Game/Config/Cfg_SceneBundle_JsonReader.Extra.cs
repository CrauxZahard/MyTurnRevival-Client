// Not ported yet: the members of Cfg_SceneBundle_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_SceneBundle_JsonReader
	{
		private Dictionary<string, List<Cfg_SceneBundle_JsonData>> SceneNameToBundleDataList;

		public void BuildSceneNameToBundleList()
		{
		}

		public List<Cfg_SceneBundle_JsonData> GetSceneBundleData(string SceneName)
		{
			return null;
		}
	}
}

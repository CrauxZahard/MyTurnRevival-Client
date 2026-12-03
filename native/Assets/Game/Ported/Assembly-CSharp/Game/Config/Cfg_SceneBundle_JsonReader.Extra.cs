// Ported from the 2.1 arm64 build (Game.Config.Cfg_SceneBundle_JsonReader, the members outside the generated config pattern). All members ported.
// tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_SceneBundle_JsonReader
	{
		private Dictionary<string, List<Cfg_SceneBundle_JsonData>> SceneNameToBundleDataList = new Dictionary<string, List<Cfg_SceneBundle_JsonData>>();

		// Ported (RVA 0x120e8e4).
		public Cfg_SceneBundle_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(BuildSceneNameToBundleList));
		}

		// Ported (RVA 0x120ea08).
		public void BuildSceneNameToBundleList()
		{
			foreach (KeyValuePair<int, Cfg_SceneBundle_JsonData> item in mDataInFile)
			{
				List<Cfg_SceneBundle_JsonData> value = null;
				if (!SceneNameToBundleDataList.TryGetValue(item.Value.scene_name, out value))
				{
					value = new List<Cfg_SceneBundle_JsonData>();
					SceneNameToBundleDataList.Add(item.Value.scene_name, value);
				}
				if (!value.Contains(item.Value))
				{
					value.Add(item.Value);
				}
			}
		}

		// Ported (RVA 0x120ecc8).
		public List<Cfg_SceneBundle_JsonData> GetSceneBundleData(string SceneName)
		{
			List<Cfg_SceneBundle_JsonData> value = null;
			SceneNameToBundleDataList.TryGetValue(SceneName, out value);
			return value;
		}
	}
}

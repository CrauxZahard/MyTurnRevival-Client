// Ported: the members of Cfg_ResourceAnimation_JsonReader outside the generated config pattern (constructor, OnLoadCompleted,
// GetResourceAnimConfig). tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using Game.Manager;
using MojoUnity;
using Tools;

namespace Game.Config
{
	public partial class Cfg_ResourceAnimation_JsonReader
	{
		public Dictionary<int, Cfg_ResourceAnimation_JsonData> ResourceAnimationList = new Dictionary<int, Cfg_ResourceAnimation_JsonData>();

		public Cfg_ResourceAnimation_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(OnLoadCompleted));
		}

		private void OnLoadCompleted()
		{
			foreach (Cfg_ResourceAnimation_JsonData value in mDataInFile.Values)
			{
				if (!ResourceAnimationList.ContainsKey(value.eventId))
				{
					ResourceAnimationList.Add(value.eventId, value);
				}
			}
		}

		public static Cfg_ResourceAnimation_JsonData GetResourceAnimConfig(int eventId)
		{
			Cfg_ResourceAnimation_JsonData value = null;
			((Cfg_ResourceAnimation_JsonReader)Singleton<CfgMgr>.Ref().GetFile("Cfg_ResourceAnimation_Json.json")).ResourceAnimationList.TryGetValue(eventId, out value);
			return value;
		}
	}
}

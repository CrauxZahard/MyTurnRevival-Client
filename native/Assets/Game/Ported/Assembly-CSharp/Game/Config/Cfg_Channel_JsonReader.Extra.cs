// Members of Cfg_Channel_JsonReader outside the generated config pattern (stubs from the rip), hand-ported here;
// tools/native_gen_cfg.py creates this file once and never overwrites it.
// Ported (2.1 arm64): field initializer, .ctor, OnLoadCompleted, GetChannelConfig.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Channel_JsonReader
	{
		public Dictionary<string, Cfg_Channel_JsonData> ChannelList = new Dictionary<string, Cfg_Channel_JsonData>();

		public Cfg_Channel_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(OnLoadCompleted));
		}

		private void OnLoadCompleted()
		{
			foreach (Cfg_Channel_JsonData value in mDataInFile.Values)
			{
				if (!ChannelList.ContainsKey("ch_" + value.channel))
				{
					ChannelList.Add("ch_" + value.channel, value);
				}
			}
		}

		public static Cfg_Channel_JsonData GetChannelConfig(string channelID)
		{
			Cfg_Channel_JsonData value = null;
			Cfg_Channel_JsonReader cfg_Channel_JsonReader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Channel_Json.json") as Cfg_Channel_JsonReader;
			if (cfg_Channel_JsonReader == null)
			{
				return null;
			}
			cfg_Channel_JsonReader.ChannelList.TryGetValue(channelID, out value);
			if (value == null)
			{
				cfg_Channel_JsonReader.ChannelList.TryGetValue("ch_9999", out value);
			}
			return value;
		}
	}
}

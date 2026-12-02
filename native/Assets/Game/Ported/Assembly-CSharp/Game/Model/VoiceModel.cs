// Ported from the 2.1 arm64 build (Game.Model.VoiceModel). All methods ported (incl. ctor field initializer).
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Tools;

namespace Game.Model
{
	public class VoiceModel : BaseModel
	{
		public enum LayerType
		{
			Shop = -1,
			None = 0
		}

		public enum ConditionType
		{
			None = 0,
			Condtn_1001 = 1001,
			Condtn_1002 = 1002,
			Condtn_1003 = 1003,
			Condtn_1004 = 1004,
			Condtn_1005 = 1005,
			Condtn_2001 = 2001,
			Condtn_3001 = 3001,
			Condtn_4001 = 4001,
			Condtn_4002 = 4002,
			Condtn_4003 = 4003,
			Condtn_4004 = 4004,
			Condtn_4005 = 4005,
			Condtn_5001 = 5001,
			Condtn_5002 = 5002,
			Condtn_5003 = 5003,
			Condtn_5004 = 5004,
			Condtn_5005 = 5005,
			Condtn_6001 = 6001,
			Condtn_7001 = 7001
		}

		private Dictionary<int, List<string>> voicePathDic = new Dictionary<int, List<string>>();

		private int voiceIndex;

		public Cfg_TriggerVoice_JsonData GetRandomVoice(int layerType, int condition)
		{
			List<Cfg_TriggerVoice_JsonData> list = (Singleton<CfgMgr>.Ref().GetFile("Cfg_TriggerVoice_Json.json") as Cfg_TriggerVoice_JsonReader).GetLayerVoiceNoteList(layerType, condition);
			if (list != null)
			{
				if (list.Count < 1)
				{
					return null;
				}
				int index = voiceIndex++;
				return list[index % list.Count];
			}
			return null;
		}
	}
}

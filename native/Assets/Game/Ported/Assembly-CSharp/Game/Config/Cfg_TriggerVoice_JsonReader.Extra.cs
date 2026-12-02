// Ported from the 2.1 arm64 build: the members of Cfg_TriggerVoice_JsonReader outside the generated config pattern
// (ctor incl. field initializer, BuildLayerVoiceToDicTable, GetLayerVoiceNoteList incl. its lambda).
// tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_TriggerVoice_JsonReader
	{
		private Dictionary<int, List<Cfg_TriggerVoice_JsonData>> layerTypeDicVoiceData = new Dictionary<int, List<Cfg_TriggerVoice_JsonData>>();

		public Cfg_TriggerVoice_JsonReader()
		{
			finishInitCallback = BuildLayerVoiceToDicTable;
		}

		private void BuildLayerVoiceToDicTable()
		{
			List<Cfg_TriggerVoice_JsonData> value = null;
			foreach (Cfg_TriggerVoice_JsonData item in mDataInFile.Values)
			{
				if (layerTypeDicVoiceData.TryGetValue(item.layerType, out value))
				{
					value.Add(item);
					layerTypeDicVoiceData[item.layerType] = value;
				}
				else
				{
					List<Cfg_TriggerVoice_JsonData> list = new List<Cfg_TriggerVoice_JsonData>();
					list.Add(item);
					layerTypeDicVoiceData.Add(item.layerType, list);
				}
			}
		}

		public List<Cfg_TriggerVoice_JsonData> GetLayerVoiceNoteList(int layerType, int condition)
		{
			List<Cfg_TriggerVoice_JsonData> value = null;
			if (layerTypeDicVoiceData.TryGetValue(layerType, out value))
			{
				return value.FindAll((Cfg_TriggerVoice_JsonData x) => x.triggerNode == condition);
			}
			return null;
		}
	}
}

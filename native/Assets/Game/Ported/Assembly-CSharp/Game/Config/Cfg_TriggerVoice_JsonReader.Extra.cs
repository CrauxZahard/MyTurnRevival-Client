// Not ported yet: the members of Cfg_TriggerVoice_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_TriggerVoice_JsonReader
	{
		private Dictionary<int, List<Cfg_TriggerVoice_JsonData>> layerTypeDicVoiceData;

		private void BuildLayerVoiceToDicTable()
		{
		}

		public List<Cfg_TriggerVoice_JsonData> GetLayerVoiceNoteList(int layerType, int condition)
		{
			return null;
		}
	}
}

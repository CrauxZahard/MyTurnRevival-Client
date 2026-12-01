// Not ported yet: the members of Cfg_SkillDefine_JsonData outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using Game.Model.PVP;

namespace Game.Config
{
	public partial class Cfg_SkillDefine_JsonData
	{
		public void Refresh()
		{
		}

		// Ported (2.1 arm64).
		public List<int> GetKeyWords()
		{
			return keyWords;
		}

		public CardType GetSkillTarget()
		{
			return CardType.Null;
		}

		public string GetSkillFx(int skinID, int specialStateFlag = -1)
		{
			return null;
		}

		public string GetSkillAudio(int skinID, int specialStateFlag = -1)
		{
			return null;
		}

		public string GetLeftFx(int skinID, int specialStateFlag = -1)
		{
			return null;
		}

		public string GetLeftAudio(int skinID, int specialStateFlag = -1)
		{
			return null;
		}

		public string GetRightFx(int skinID, int specialStateFlag = -1)
		{
			return null;
		}

		public string GetRightAudio(int skinID, int specialStateFlag = -1)
		{
			return null;
		}
	}
}

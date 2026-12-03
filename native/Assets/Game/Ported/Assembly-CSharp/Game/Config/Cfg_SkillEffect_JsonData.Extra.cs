// Ported from the 2.1 arm64 build (Game.Config.Cfg_SkillEffect_JsonData, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;

namespace Game.Config
{
	public partial class Cfg_SkillEffect_JsonData
	{
		// Ported (2.1 arm64): empty in the original; only the Lua wrap calls it.
		public void Refresh()
		{
		}

		// Ported (2.1 arm64).
		public string GetHitFx(int skinID, int specialStateFlag = -1)
		{
			return Game.Model.SkinModel.FindSkinForCfg(skinID, hitFx, specialStateFlag);
		}

		// Ported (2.1 arm64).
		public string GetHitAudio(int skinID, int specialStateFlag = -1)
		{
			return Game.Model.SkinModel.FindSkinForCfg(skinID, hitAudio, specialStateFlag);
		}
	}
}

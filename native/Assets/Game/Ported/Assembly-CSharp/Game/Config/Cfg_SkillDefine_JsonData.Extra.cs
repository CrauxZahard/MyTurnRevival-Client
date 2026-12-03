// Ported from the 2.1 arm64 build (Game.Config.Cfg_SkillDefine_JsonData, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using Game.Model.PVP;

namespace Game.Config
{
	public partial class Cfg_SkillDefine_JsonData
	{
		// Ported (2.1 arm64): empty in the original; only the Lua wrap calls it.
		public void Refresh()
		{
		}

		// Ported (2.1 arm64).
		public List<int> GetKeyWords()
		{
			return keyWords;
		}

		// Ported (2.1 arm64).
		public CardType GetSkillTarget()
		{
			if (skillTarget != 0)
			{
				return (CardType)skillTarget;
			}
			return CardType.SkillAll;
		}

		// Ported (2.1 arm64): the getters below.
		public string GetSkillFx(int skinID, int specialStateFlag = -1)
		{
			return Game.Model.SkinModel.FindSkinForCfg(skinID, skillFx, specialStateFlag);
		}

		public string GetSkillAudio(int skinID, int specialStateFlag = -1)
		{
			return Game.Model.SkinModel.FindSkinForCfg(skinID, skillAudio, specialStateFlag);
		}

		public string GetLeftFx(int skinID, int specialStateFlag = -1)
		{
			return Game.Model.SkinModel.FindSkinForCfg(skinID, leftFx, specialStateFlag);
		}

		public string GetLeftAudio(int skinID, int specialStateFlag = -1)
		{
			return Game.Model.SkinModel.FindSkinForCfg(skinID, leftAudio, specialStateFlag);
		}

		public string GetRightFx(int skinID, int specialStateFlag = -1)
		{
			return Game.Model.SkinModel.FindSkinForCfg(skinID, rightFx, specialStateFlag);
		}

		public string GetRightAudio(int skinID, int specialStateFlag = -1)
		{
			return Game.Model.SkinModel.FindSkinForCfg(skinID, rightAudio, specialStateFlag);
		}
	}
}

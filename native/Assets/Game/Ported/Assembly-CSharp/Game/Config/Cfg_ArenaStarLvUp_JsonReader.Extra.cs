// Ported from the 2.1 arm64 build (Game.Config.Cfg_ArenaStarLvUp_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_ArenaStarLvUp_JsonReader
	{
		// Ported (2.1 arm64).
		public float GetStarLvUpProgress(int star, int starLv)
		{
			Cfg_ArenaStarLvUp_JsonData value = null;
			Cfg_ArenaStarLvUp_JsonData value2 = null;
			mDataInFile.TryGetValue(starLv, out value);
			int curStar = value.star;
			float progress;
			if (mDataInFile.TryGetValue(starLv + 1, out value2))
			{
				progress = (float)(star - curStar) / (float)(value2.star - curStar);
			}
			else
			{
				progress = 1f;
			}
			return UnityEngine.Mathf.Clamp(progress, 0f, 1f);
		}
	}
}

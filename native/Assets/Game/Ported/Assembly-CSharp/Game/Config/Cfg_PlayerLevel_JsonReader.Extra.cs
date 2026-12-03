// Ported from the 2.1 arm64 build (Game.Config.Cfg_PlayerLevel_JsonReader, the members outside the generated config pattern). All members ported.
// tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;
using UnityEngine;

namespace Game.Config
{
	public partial class Cfg_PlayerLevel_JsonReader
	{
		public Dictionary<int, int> unlockItemIdToLv = new Dictionary<int, int>();

		// Ported (RVA 0x1209ac0): the callback is assigned, not combined.
		public Cfg_PlayerLevel_JsonReader()
		{
			finishInitCallback = new OnFinishInitCallback(BuildUnlockItemIdToLvTable);
		}

		// Ported (RVA 0x1209b64).
		private void BuildUnlockItemIdToLvTable()
		{
			foreach (Cfg_PlayerLevel_JsonData value in mDataInFile.Values)
			{
				if (value.unlockBattleItem == 0)
				{
					continue;
				}
				int lv = 0;
				if (unlockItemIdToLv.TryGetValue(value.unlockBattleItem, out lv))
				{
					Debug.LogWarningFormat("BuildUnlockItemIdToLvTable Warning!, itemId: {0}, has been unlock more than one lv! Lv:{1},{2}.", value.unlockBattleItem, lv, value.playerLv);
					if (lv > value.playerLv)
					{
						unlockItemIdToLv[value.unlockBattleItem] = value.playerLv;
					}
				}
				else
				{
					unlockItemIdToLv[value.unlockBattleItem] = value.playerLv;
				}
			}
		}

		// Ported (RVA 0x1209f2c).
		public int GetItemUnlockLv(int itemId)
		{
			int value = 0;
			if (unlockItemIdToLv.TryGetValue(itemId, out value))
			{
				return value;
			}
			return 0;
		}
	}
}

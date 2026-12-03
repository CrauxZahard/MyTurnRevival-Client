// Ported from the 2.1 arm64 build (Game.Config.Cfg_EquipLvUp_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_EquipLvUp_JsonReader
	{
		// Ported (2.1 arm64): field initializer, .ctor, BuildMaxLvTable, GetData, GetEquipMaxLv.
		private Dictionary<int, int> EquipMaxLvTable = new Dictionary<int, int>();

		public Cfg_EquipLvUp_JsonReader()
		{
			// The original assigns the callback (no Delegate.Combine), unlike the other readers.
			finishInitCallback = new OnFinishInitCallback(BuildMaxLvTable);
		}

		private void BuildMaxLvTable()
		{
			foreach (Cfg_EquipLvUp_JsonData value2 in mDataInFile.Values)
			{
				int num = value2.id / 100;
				int num2 = value2.id % 100;
				int value = 0;
				if (EquipMaxLvTable.TryGetValue(num, out value))
				{
					if (value < num2)
					{
						EquipMaxLvTable[num] = num2;
					}
				}
				else
				{
					EquipMaxLvTable.Add(num, num2);
				}
			}
		}

		public Cfg_EquipLvUp_JsonData GetData(int equipId, int lv)
		{
			Cfg_EquipLvUp_JsonData value = null;
			int num = equipId * 100 + lv;
			if (!mDataInFile.TryGetValue(num, out value))
			{
				UnityEngine.Debug.LogWarningFormat("EquipLvUp GetData Error: equipId:{0}, lv:{1}, id:{2} not found!", equipId, lv, num);
			}
			return value;
		}

		public int GetEquipMaxLv(int equipId)
		{
			int value = 0;
			if (EquipMaxLvTable.TryGetValue(equipId, out value))
			{
				return value;
			}
			return 0;
		}

		// Ported (2.1 arm64).
		public int GetEquipLvUpId(int id, int lv)
		{
			return id * 100 + lv;
		}

		// Ported (2.1 arm64; GetEquipLvUpId inlined).
		public Cfg_EquipLvUp_JsonData GetEquipLvUpCfg(int id, int lv)
		{
			Cfg_EquipLvUp_JsonData value = null;
			mDataInFile.TryGetValue(GetEquipLvUpId(id, lv), out value);
			return value;
		}
	}
}

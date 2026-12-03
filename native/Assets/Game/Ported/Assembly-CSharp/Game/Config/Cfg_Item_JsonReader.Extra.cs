// Ported from the 2.1 arm64 build (Game.Config.Cfg_Item_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Item_JsonReader
	{
		// Ported (2.1 arm64): field initializers, .ctor, BuildIdToItemList, GetItemDataFromEquipCfgId, GetAllBattleItems.
		public Dictionary<int, Cfg_Item_JsonData> EquipItemTable = new Dictionary<int, Cfg_Item_JsonData>();

		public Dictionary<int, Cfg_Item_JsonData> HeroItemTable = new Dictionary<int, Cfg_Item_JsonData>();

		public Dictionary<int, Cfg_Item_JsonData> BattleItemTable = new Dictionary<int, Cfg_Item_JsonData>();

		public Cfg_Item_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(BuildIdToItemList));
		}

		private void BuildIdToItemList()
		{
			foreach (Cfg_Item_JsonData value in mDataInFile.Values)
			{
				switch (value.itemType)
				{
				case 6:
					if (BattleItemTable.ContainsKey(value.para1))
					{
						UnityEngine.Debug.LogWarningFormat("Item Config Error! hero item{0} and item{1} has the same para1:{2}", BattleItemTable[value.para1].itemId, value.itemId, value.para1);
					}
					else
					{
						BattleItemTable.Add(value.para1, value);
					}
					break;
				case 3:
					if (HeroItemTable.ContainsKey(value.para1))
					{
						UnityEngine.Debug.LogWarningFormat("Item Config Error! hero item{0} and item{1} has the same para1:{2}", HeroItemTable[value.para1].itemId, value.itemId, value.para1);
					}
					else
					{
						HeroItemTable.Add(value.para1, value);
					}
					break;
				case 5:
					if (EquipItemTable.ContainsKey(value.para1))
					{
						UnityEngine.Debug.LogWarningFormat("Item Config Error! equip item{0} and item{1} has the same para1:{2}", EquipItemTable[value.para1].itemId, value.itemId, value.para1);
					}
					else
					{
						EquipItemTable.Add(value.para1, value);
					}
					break;
				}
			}
		}

		public Cfg_Item_JsonData GetItemDataFromEquipCfgId(int cfgId)
		{
			Cfg_Item_JsonData value = null;
			EquipItemTable.TryGetValue(cfgId, out value);
			return value;
		}

		// Ported (2.1 arm64).
		public Cfg_Item_JsonData GetItemDataFromHeroCfgId(int cfgId)
		{
			Cfg_Item_JsonData value = null;
			HeroItemTable.TryGetValue(cfgId, out value);
			return value;
		}

		// Ported (2.1 arm64).
		public Cfg_Item_JsonData GetItemDataFromBattleItemCfgId(int cfgId)
		{
			Cfg_Item_JsonData value = null;
			BattleItemTable.TryGetValue(cfgId, out value);
			return value;
		}

		public Dictionary<int, Cfg_Item_JsonData> GetAllBattleItems()
		{
			return BattleItemTable;
		}

		// Ported (2.1 arm64).
		public static List<Cfg_Item_JsonData> GetItemsByType(ItemType itemType)
		{
			List<Cfg_Item_JsonData> list = null;
			Cfg_Item_JsonReader cfg_Item_JsonReader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			if (cfg_Item_JsonReader != null)
			{
				list = new List<Cfg_Item_JsonData>();
				foreach (Cfg_Item_JsonData value in cfg_Item_JsonReader.mDataInFile.Values)
				{
					if (value.itemType == (int)itemType)
					{
						list.Add(value);
					}
				}
			}
			return list;
		}

		// Ported (2.1 arm64).
		public static int GetItemCountByType(ItemType itemType, bool checkBeginDate = true)
		{
			int num = 0;
			Cfg_Item_JsonReader cfg_Item_JsonReader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			if (cfg_Item_JsonReader == null)
			{
				return 0;
			}
			foreach (Cfg_Item_JsonData value in cfg_Item_JsonReader.mDataInFile.Values)
			{
				if (value.itemType == (int)itemType && (!checkBeginDate || Tools.Singleton<Tools.TimeTools>.Ref().IsEqualOrGreaterThan(value.beginDate)))
				{
					num++;
				}
			}
			return num;
		}

		// Ported (2.1 arm64).
		public static Cfg_Item_JsonData GetConfig(int id)
		{
			Cfg_Item_JsonData value = null;
			Cfg_Item_JsonReader cfg_Item_JsonReader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			if (cfg_Item_JsonReader == null)
			{
				return null;
			}
			cfg_Item_JsonReader.mDataInFile.TryGetValue(id, out value);
			return value;
		}

		// Ported (2.1 arm64).
		public static Cfg_Item_JsonData GetConfigByParam(int param)
		{
			Cfg_Item_JsonReader cfg_Item_JsonReader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			if (cfg_Item_JsonReader == null)
			{
				return null;
			}
			foreach (Cfg_Item_JsonData value in cfg_Item_JsonReader.mDataInFile.Values)
			{
				if (value.para1 == param)
				{
					return value;
				}
			}
			return null;
		}

		// Ported (2.1 arm64).
		public static Cfg_Item_JsonData GetConfigByItemType(ItemType itemType)
		{
			Cfg_Item_JsonReader cfg_Item_JsonReader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			if (cfg_Item_JsonReader == null)
			{
				return null;
			}
			foreach (Cfg_Item_JsonData value in cfg_Item_JsonReader.mDataInFile.Values)
			{
				if (value.itemType == (int)itemType)
				{
					return value;
				}
			}
			return null;
		}

		// Ported (2.1 arm64).
		public bool IsBeginData(int id, long severTime)
		{
			Cfg_Item_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			if (reader == null)
			{
				return true;
			}
			Cfg_Item_JsonData value = null;
			reader.mDataInFile.TryGetValue(id, out value);
			return value.beginDate <= severTime;
		}
	}
}

// Not ported yet: the members of Cfg_Item_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Item_JsonReader
	{
		public Dictionary<int, Cfg_Item_JsonData> EquipItemTable;

		public Dictionary<int, Cfg_Item_JsonData> HeroItemTable;

		public Dictionary<int, Cfg_Item_JsonData> BattleItemTable;

		private void BuildIdToItemList()
		{
		}

		public Cfg_Item_JsonData GetItemDataFromEquipCfgId(int cfgId)
		{
			return null;
		}

		public Cfg_Item_JsonData GetItemDataFromHeroCfgId(int cfgId)
		{
			return null;
		}

		public Cfg_Item_JsonData GetItemDataFromBattleItemCfgId(int cfgId)
		{
			return null;
		}

		public Dictionary<int, Cfg_Item_JsonData> GetAllBattleItems()
		{
			return null;
		}

		public static List<Cfg_Item_JsonData> GetItemsByType(ItemType itemType)
		{
			return null;
		}

		public static int GetItemCountByType(ItemType itemType, bool checkBeginDate = true)
		{
			return 0;
		}

		public static Cfg_Item_JsonData GetConfig(int id)
		{
			return null;
		}

		public static Cfg_Item_JsonData GetConfigByParam(int param)
		{
			return null;
		}

		public static Cfg_Item_JsonData GetConfigByItemType(ItemType itemType)
		{
			return null;
		}

		public bool IsBeginData(int id, long severTime)
		{
			return false;
		}
	}
}

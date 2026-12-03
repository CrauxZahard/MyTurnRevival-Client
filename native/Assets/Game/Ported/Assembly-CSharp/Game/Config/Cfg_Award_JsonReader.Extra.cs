// Ported from the 2.1 arm64 build (Game.Config.Cfg_Award_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using Game.Model;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Award_JsonReader
	{
		// Ported (2.1 arm64).
		public List<ItemModel.Item> BuildAwardItemList(int rankAwardId)
		{
			List<ItemModel.Item> itemList = new List<ItemModel.Item>();
			AddAwardItemToList(rankAwardId, ref itemList);
			return itemList;
		}

		// Ported (2.1 arm64).
		public void AddAwardItemToList(int rankAwardId, ref List<ItemModel.Item> itemList)
		{
			if (itemList == null)
			{
				return;
			}
			Cfg_Award_JsonData value = null;
			if (mDataInFile.TryGetValue(rankAwardId, out value))
			{
				if (value.itemId1 != 0)
				{
					itemList.Add(new ItemModel.Item(value.itemId1, value.itemNum1));
				}
				if (value.itemId2 != 0)
				{
					itemList.Add(new ItemModel.Item(value.itemId2, value.itemNum2));
				}
				if (value.itemId3 != 0)
				{
					itemList.Add(new ItemModel.Item(value.itemId3, value.itemNum3));
				}
			}
			else
			{
				UnityEngine.Debug.LogWarningFormat("{0} is not exsit in award table.", rankAwardId);
			}
		}

		// Ported (2.1 arm64).
		public static Cfg_Award_JsonData GetConfig(int id)
		{
			Cfg_Award_JsonData value = null;
			Cfg_Award_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(id, out value);
			return value;
		}
	}
}

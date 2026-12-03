// Ported from the 2.1 arm64 build (Game.UI.Logic.NewUnlockLayer). All methods ported, incl. <>c.<OnEnter>b__4_0/1.
// Revival: none needed.
using Tools;
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.UI.UIMgr;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class NewUnlockLayer : BaseDialogLayer
	{
		public const string NewUnlockHeroListKey = "NewUnlockHeroList";

		public const string NewUnlockEquipListKey = "NewUnlockEquipList";

		public ScrollRect CardScrollRect;

		public UnityAction OnExitFunc;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras == null || CardScrollRect == null)
			{
				return;
			}
			Cfg_Item_JsonReader cfg_Item_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			int count = 0;
			List<int> heroList = extras.GetObject<List<int>>("NewUnlockHeroList");
			if (heroList != null && heroList.Count > 0)
			{
				for (int i = 0; i < heroList.Count; i++)
				{
					Cfg_Item_JsonData itemData = cfg_Item_JsonReader.GetItemDataFromHeroCfgId(heroList[i]);
					if (itemData != null)
					{
						UxShareManager.CreateShareUI<CommonAward>("CommonAward", CardScrollRect.content).Init(itemData.itemId, 1, delegate(CommonAward award)
						{
							award.ShowItemDesc();
						});
						count++;
					}
				}
			}
			List<int> equipList = extras.GetObject<List<int>>("NewUnlockEquipList");
			if (equipList != null && equipList.Count > 0)
			{
				for (int j = 0; j < equipList.Count; j++)
				{
					Cfg_Item_JsonData itemData2 = cfg_Item_JsonReader.GetItemDataFromEquipCfgId(equipList[j]);
					if (itemData2 != null)
					{
						UxShareManager.CreateShareUI<CommonAward>("CommonAward", CardScrollRect.content).Init(itemData2.itemId, 1, delegate(CommonAward award)
						{
							award.ShowItemDesc();
						});
						count++;
					}
				}
			}
			CardScrollRect.enabled = count > 6;
		}

		public override void OnExit()
		{
			base.OnExit();
			if (OnExitFunc != null)
			{
				OnExitFunc();
			}
		}
	}
}

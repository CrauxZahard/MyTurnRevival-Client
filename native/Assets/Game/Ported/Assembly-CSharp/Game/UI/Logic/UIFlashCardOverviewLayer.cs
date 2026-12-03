// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFlashCardOverviewLayer). All methods ported, incl. the
// OnCollectionItemActivetedEvent lambda (<>c__DisplayClass8_0, a FindIndex predicate on the item ID).
using System;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;

namespace Game.UI.Logic
{
	public class UIFlashCardOverviewLayer : UICollectionOverviewLayer
	{
		private const int MAX_FLASH_CARD_COUNT = 4;

		private const string ICON_PATH_FORMAT = "UI_Lobby_CardInfo_CardBorder";

		private const int UNLOCK_CONSUME_ITEM_NUM = 1;

		public static string IconPath(int flashCardType)
		{
			if (flashCardType < 0)
			{
				return string.Empty;
			}
			return string.Format(LoadConfigMgr.GetResourceCode("UI_Lobby_CardInfo_CardBorder"), flashCardType + 1);
		}

		public override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_FlashCard_Layer), true);
		}

		public override void GenerateDataSet()
		{
			Cfg_FlashCard_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_FlashCard_Json.json") as Cfg_FlashCard_JsonReader;
			int cardId = -1;
			int inUseFlashCard = 0;
			if (_baseCard != null)
			{
				cardId = _baseCard.id;
				inUseFlashCard = _baseCard.flashCard;
			}
			int count = 0;
			foreach (Cfg_FlashCard_JsonData cfg in reader.DataInFile.Values)
			{
				if (count > MAX_FLASH_CARD_COUNT)
				{
					break;
				}
				if (cfg.cardId != cardId || !Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(cfg.beginDate))
				{
					continue;
				}
				CollectingStatus status;
				if (cfg.defaultPossess == 1 || Singleton<FlashCardModel>.Ref().Own(cfg.activeItem))
				{
					status = inUseFlashCard == cfg.activeItem ? CollectingStatus.InUse : CollectingStatus.Activated;
				}
				else
				{
					status = CollectingStatus.Locked;
				}
				Cfg_Item_JsonData itemCfg = Cfg_Item_JsonReader.GetConfig(cfg.activeItem);
				string name;
				string description;
				if (itemCfg != null)
				{
					name = itemCfg.itemUnlock;
					description = itemCfg.itemDesc;
				}
				else
				{
					name = LanguageMgr.LanguageUI("UI_Lobby_CardDetailInfo_Prefab_19");
					description = LanguageMgr.LanguageUI("UI_Lobby_CardDetailInfo_Prefab_21");
				}
				CardDetailModel.FlashCardItem item = new CardDetailModel.FlashCardItem(cfg.id, cfg.activeItem, IconPath(cfg.order), name, description, cfg.resourceType, status, cfg.order, cfg.cardType);
				count++;
				_collectingItemList.Add(item);
			}
			_collectingItemList.Sort(Sort);
		}

		protected override void OnSelectedItemEvent(params object[] param)
		{
			base.OnSelectedItemEvent(param);
			if (_selectedItem != null && _selectedItem.Item != null && _selectedItem.Item.Status == CollectingStatus.Locked)
			{
				int consumeID = _selectedItem.Item.ConsumeID;
				Cfg_Item_JsonData itemCfg = Cfg_Item_JsonReader.GetConfig(consumeID);
				SetUnlockItemIcon(itemCfg != null ? itemCfg.icon : null);
				SetUnlockButtonState(Singleton<ItemModel>.Ref().IsEnough(consumeID, UNLOCK_CONSUME_ITEM_NUM));
			}
		}

		public override void OnUsingItemEvent(params object[] param)
		{
			if (param == null || param.Length < 2)
			{
				return;
			}
			object type = param[0];
			int activateItemID = (int)param[1];
			if ((CollectingType)type != CollectingType.FlashCard)
			{
				return;
			}
			if (UICollectingGroupItem != null)
			{
				UICollectingGroupItem.SetInUsingItemByActivateItemID(activateItemID);
			}
			if (_selectedItem != null && _selectedItem.Item != null && _selectedItem.Item.ActivateItemID == activateItemID)
			{
				SetCollectionButtonState(CollectingStatus.InUse);
			}
		}

		[EventMethod("CollectingController.CollectionItemActivetedEvent")]
		private void OnCollectionItemActivetedEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (CollectingType)param[0] != CollectingType.FlashCard)
			{
				return;
			}
			int flashID = (int)param[1];
			int index = _collectingItemList.FindIndex((CardDetailModel.CollectingItem c) => c.ID == flashID);
			if (index != -1)
			{
				_collectingItemList[index].Status = CollectingStatus.Activated;
			}
			if (UICollectingGroupItem != null)
			{
				UICollectingGroupItem.SetItemCollectingStatus(flashID, CollectingStatus.Activated);
			}
			if (_selectedItem != null && _selectedItem.Item != null && _selectedItem.Item.ID == flashID)
			{
				SetCollectionButtonState(CollectingStatus.Activated);
			}
		}

		public override void OnUnlockClicked()
		{
			if (_selectedItem == null || _selectedItem.Item == null)
			{
				return;
			}
			bool enough = Singleton<ItemModel>.Ref().IsEnough(_selectedItem.Item.ConsumeID, UNLOCK_CONSUME_ITEM_NUM);
			CardDetailModel.CollectingItem item = _selectedItem.Item;
			if (enough)
			{
				Cfg_Item_JsonData itemCfg = Cfg_Item_JsonReader.GetConfig(item.ActivateItemID);
				string msg = string.Format(LanguageMgr.LanguageUI("UI_Lobby_FlashCard_Prefab_2"), itemCfg != null ? itemCfg.itemName : string.Empty);
				UIAlertDialogLayer.Show(msg, "", new Action(base.OnUnlockClicked));
			}
			else
			{
				Cfg_Item_JsonData itemCfg = Cfg_Item_JsonReader.GetConfig(item.ConsumeID);
				ToastManage.MakeUIText(string.Format(LanguageMgr.LanguageUI("common_item_not_enough"), itemCfg != null ? itemCfg.itemName : string.Empty));
			}
		}
	}
}

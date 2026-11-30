// Ported from the 2.1 arm64 build (Game.Model.FlashCardModel incl. FlashCard, FlashCardItem). All methods ported.
// Revival: none.
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Model
{
	public class FlashCardModel : BaseModel
	{
		public class FlashCard
		{
			public int ItemID;

			public int FlashCardID;

			public int Order;

			public int CardType;

			public int CardID;

			public FlashCard(int itemID, int flashCardID, int order, int cardType, int cardID)
			{
				ItemID = itemID;
				FlashCardID = flashCardID;
				Order = order;
				CardType = cardType;
				CardID = cardID;
			}
		}

		public class FlashCardItem : CollectingModel.CollectingItem
		{
			public int CardID;

			public int CardType;

			public string PreviewPath;

			// The original inlines the CollectingItem field stores; the base constructor does the same.
			public FlashCardItem(int id, string name, string iconPath, string previewPath, string tips, int cardID, int cardType, int consumeID1, int consumeNum1, int consumeID2, int consumeNum2, string consumeIconPath, int activeItemID, int order, long unlockTime, CollectingStatus status)
				: base(id, name, iconPath, tips, consumeID1, consumeNum1, consumeID2, consumeNum2, consumeIconPath, activeItemID, order, unlockTime, status)
			{
				PreviewPath = previewPath;
				CardID = cardID;
				CardType = cardType;
			}
		}

		private const int MAX_FLASH_CARD_COUNT = 4;

		private const string FLASH_CARD_COLORED_TINY = "SglPic_FlashCard_Colored_Tiny";

		private const string FLASH_CARD_COLORED_SMALL = "SglPic_FlashCard_Colored_Small";

		private const string FLASH_CARD_COLORED_BIG = "SglPic_FlashCard_Colored_Big";

		private const string FLASH_CARD_COLORED_EQUIP_BIG = "SglPic_FlashCard_Colored_Equip_Big";

		private const string FLASH_CARD_COLORED_HERO_BIG = "SglPic_FlashCard_Colored_Hero_Big";

		private const string FLASH_CARD_GENERAL = "SglPic_FlashCard_General";

		private const string FlashCardDispearPath = "UI_Battle_CardLysisEffect_{0}";

		private Dictionary<int, FlashCard> _flashCardDic = new Dictionary<int, FlashCard>();

		public void Init(RepeatedField<BagItem> bagItems)
		{
			_flashCardDic.Clear();
			if (bagItems == null || bagItems.Count < 1)
			{
				return;
			}
			Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			Cfg_FlashCard_JsonReader flashCardReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_FlashCard_Json.json") as Cfg_FlashCard_JsonReader;
			foreach (BagItem bagItem in bagItems)
			{
				Cfg_Item_JsonData itemCfg = null;
				if (!itemReader.DataInFile.TryGetValue(bagItem.Itemid, out itemCfg) || itemCfg.itemType != (int)ItemType.FlashCard)
				{
					continue;
				}
				Cfg_FlashCard_JsonData flashCardCfg = null;
				if (flashCardReader.DataInFile.TryGetValue(itemCfg.para1, out flashCardCfg))
				{
					FlashCard value = new FlashCard(bagItem.Itemid, flashCardCfg.id, flashCardCfg.order, flashCardCfg.cardType, flashCardCfg.cardId);
					_flashCardDic.Add(bagItem.Itemid, value);
				}
			}
		}

		public void Add(BagItem bagItem)
		{
			if (bagItem == null || _flashCardDic.ContainsKey(bagItem.Itemid))
			{
				return;
			}
			Cfg_FlashCard_JsonData config = GetConfig(bagItem.Itemid);
			if (config != null)
			{
				FlashCard value = new FlashCard(bagItem.Itemid, config.id, config.order, config.cardType, config.cardId);
				_flashCardDic.Add(bagItem.Itemid, value);
			}
		}

		public void Clear()
		{
			_flashCardDic.Clear();
		}

		public bool Own(int flashCardID)
		{
			return _flashCardDic.ContainsKey(flashCardID);
		}

		public FlashCard Get(int flashCardID)
		{
			FlashCard value = null;
			if (_flashCardDic.TryGetValue(flashCardID, out value))
			{
				return value;
			}
			return null;
		}

		public int GetType(int flashCardID)
		{
			FlashCard value = null;
			_flashCardDic.TryGetValue(flashCardID, out value);
			if (value == null)
			{
				return 0;
			}
			return value.Order;
		}

		public int GetUnlockableFlashCardNum(int cardID)
		{
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(cardID);
			if (baseCard == null || !baseCard.active)
			{
				return 0;
			}
			Cfg_FlashCard_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_FlashCard_Json.json") as Cfg_FlashCard_JsonReader;
			if (reader == null)
			{
				return 0;
			}
			int num = 0;
			int count = 0;
			foreach (Cfg_FlashCard_JsonData value in reader.DataInFile.Values)
			{
				if (count > MAX_FLASH_CARD_COUNT)
				{
					break;
				}
				if (value.cardId != cardID || !Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(value.beginDate))
				{
					continue;
				}
				if (value.defaultPossess == 0 && !Singleton<FlashCardModel>.Ref().Own(value.activeItem))
				{
					ItemModel itemModel = Singleton<ItemModel>.Ref();
					int resourceType = value.resourceType;
					int consume = value.consume;
					if (consume < 1)
					{
						num++;
					}
					else
					{
						ItemModel.Item item = itemModel.GetItem(resourceType);
						if (item != null && item.num >= consume)
						{
							num++;
						}
					}
				}
				count++;
			}
			return num;
		}

		public static int GetTypeByItemID(int itemID)
		{
			if (itemID < 1)
			{
				return 0;
			}
			Cfg_FlashCard_JsonData config = GetConfig(itemID);
			if (config == null)
			{
				return 0;
			}
			return config.order;
		}

		public static string GetPlayEffectByItemID(int itemID)
		{
			if (itemID > 0)
			{
				Cfg_FlashCard_JsonData config = GetConfig(itemID);
				if (config != null)
				{
					return config.playEffects;
				}
			}
			return string.Empty;
		}

		public static string TinyCardFront(int colorType, int flashCardTypeIndex)
		{
			return string.Format(LoadConfigMgr.GetResourceCode(FLASH_CARD_COLORED_TINY), flashCardTypeIndex, flashCardTypeIndex, ((ColorType)colorType).ToString());
		}

		public static string SmallCardFront(int colorType, int flashCardTypeIndex)
		{
			return string.Format(LoadConfigMgr.GetResourceCode(FLASH_CARD_COLORED_SMALL), flashCardTypeIndex, flashCardTypeIndex, ((ColorType)colorType).ToString());
		}

		public static string CardFront(int colorType, int flashCardTypeIndex, bool equip = false)
		{
			return string.Format(LoadConfigMgr.GetResourceCode(equip ? FLASH_CARD_COLORED_EQUIP_BIG : FLASH_CARD_COLORED_BIG), flashCardTypeIndex, flashCardTypeIndex, ((ColorType)colorType).ToString());
		}

		public static string HeroCardFront(int colorType, int flashCardTypeIndex)
		{
			return string.Format(LoadConfigMgr.GetResourceCode(FLASH_CARD_COLORED_HERO_BIG), flashCardTypeIndex, flashCardTypeIndex, ((ColorType)colorType).ToString());
		}

		public static string CardFront(string type, int flashCardTypeIndex, string tag = "Big")
		{
			return string.Format(LoadConfigMgr.GetResourceCode(FLASH_CARD_GENERAL), flashCardTypeIndex, flashCardTypeIndex, type, tag);
		}

		public static string CardDispearPath(int flashCardTypeIndex)
		{
			return LoadConfigMgr.GetResourceCode(string.Format(FlashCardDispearPath, flashCardTypeIndex));
		}

		private static Cfg_FlashCard_JsonData GetConfig(int itemID)
		{
			if (itemID < 1)
			{
				return null;
			}
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemID);
			if (config == null)
			{
				return null;
			}
			return Cfg_FlashCard_JsonReader.GetConfig(config.para1);
		}
	}
}

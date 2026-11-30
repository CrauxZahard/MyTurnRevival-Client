// Ported from the 2.1 arm64 build (Game.Model.ShopModel incl. all nested classes, <>c and the <>c__DisplayClass closures).
// All methods ported. Revival: ParseCollectingItem price item = 120600 + buyType (docs/CLIENT_PATCHES.md).
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Manager.RedMgr;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Model
{
	public class ShopModel : BaseModel
	{
		public enum Type
		{
			Discount = 1,
			DrawCard = 2,
			TimeLimitedAppearance = 3,
			Collection = 4
		}

		public enum ShopType
		{
			Discount = 0,
			TimeLimitedAppearance = 1,
			Card = 2,
			Exchange = 3,
			Collection = 4,
			Currency = 5
		}

		public abstract class ShopItem
		{
			public Type Type;

			public int ID;

			public int BuyCount;

			public int Priority;

			public int BuyLimit;

			public long EndTime;

			public abstract string ImagePath { get; }

			public bool SellOut
			{
				get
				{
					return BuyCount >= BuyLimit;
				}
			}

			public bool Invalid
			{
				get
				{
					if (EndTime < 1)
					{
						return false;
					}
					int days;
					int hours;
					int minutes;
					return !TimeTools.Convert(EndTime, out days, out hours, out minutes);
				}
			}
		}

		public class DiscountItem : ShopItem
		{
			public class AwardItem
			{
				public int ItemId;

				public int ItemNum;

				public ItemType ItemType;

				public string IconPath;

				public string Name
				{
					get
					{
						Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(ItemId);
						if (config == null)
						{
							return null;
						}
						return config.itemName;
					}
				}

				public AwardItem(ItemType itemType, int itemId, int itemNum, string iconPath)
				{
					ItemId = itemId;
					ItemNum = itemNum;
					ItemType = itemType;
					IconPath = iconPath;
				}
			}

			public class CardAwardItem : AwardItem
			{
				public int ID;

				public int Param;

				public string TypeIconPath;

				public string RarityIconPath;

				public string ExtensionField;

				public CardAwardItem(int id, int param, ItemType itemType, int itemId, string iconPath, string typeIconPath, string rarityIconPath, string extensionField = "")
					: base(itemType, itemId, 1, iconPath)
				{
					ID = id;
					Param = param;
					TypeIconPath = typeIconPath;
					RarityIconPath = rarityIconPath;
					ExtensionField = extensionField;
				}
			}

			public int DiscountType;

			public int BuyType;

			public int BuyParam;

			public int Rate;

			public List<AwardItem> Awards = new List<AwardItem>();

			public override string ImagePath
			{
				get
				{
					Cfg_Discount_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Discount_Json.json") as Cfg_Discount_JsonReader;
					Cfg_Discount_JsonData cfg;
					if (reader != null && reader.DataInFile.TryGetValue(ID, out cfg) && cfg != null)
					{
						return cfg.icon;
					}
					return string.Empty;
				}
			}
		}

		public class CollectingItem
		{
			public int Id;

			public int ItemId;

			public int ItemNum;

			public ItemType ItemType;

			public int Param;

			public string IconPath;

			public int ConsumeId;

			public string ConsumeIconPath;

			public int Price;

			public string ExtensionField;

			public bool Sellout;

			public int BuyTimesLimit;

			public int BuyTimes;

			public ItemType CheckItemType;

			public bool Locked;

			public bool IsLocked
			{
				get
				{
					if (!Locked)
					{
						return false;
					}
					return !Singleton<ActiveTaskModel>.Ref().curActive.pState;
				}
			}

			public bool Available
			{
				get
				{
					if (BuyTimesLimit < 1)
					{
						return true;
					}
					return BuyTimes < BuyTimesLimit;
				}
			}

			public bool OwnItem
			{
				get
				{
					return Singleton<ItemModel>.Ref().Contains(ItemId, true);
				}
			}

			public string Name
			{
				get
				{
					Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(ItemId);
					if (config == null)
					{
						return null;
					}
					return config.itemName;
				}
			}

			public string SubTitle
			{
				get
				{
					if (Param < 1)
					{
						return string.Empty;
					}
					int cardId;
					if (ItemType == ItemType.FlashCard)
					{
						Cfg_FlashCard_JsonData flashCard = Cfg_FlashCard_JsonReader.GetConfig(Param);
						cardId = ((flashCard != null) ? flashCard.cardId : 0);
					}
					else
					{
						if (ItemType != ItemType.Skin)
						{
							return string.Empty;
						}
						Cfg_HeroSkin_JsonData skin = Cfg_HeroSkin_JsonReader.GetConfig(Param);
						cardId = ((skin != null) ? skin.heroId : 0);
					}
					return Singleton<CardModel>.Ref().GetCardName(cardId);
				}
			}
		}

		public class DrawUpItem
		{
			public int ID;

			public int ItemId;

			public string IconPath;

			public string TypeIconPath;

			public string RarityIconPath;

			public DrawUpItem(int id, int itemId, string iconPath, string typeIconPath, string rarityIconPath)
			{
				ID = id;
				ItemId = itemId;
				IconPath = iconPath;
				TypeIconPath = typeIconPath;
				RarityIconPath = rarityIconPath;
			}
		}

		public class DrawItem : ShopItem
		{
			public int CardPoolType;

			public int ConsumeItemID;

			public int ConsumeItemNum;

			public string ConsumeItemIconPath;

			public int MultiConsumeItemID;

			public int MultiConsumeItemNum;

			public string MultiConsumeItemIconPath;

			public int BuyItemId;

			public int BuyItemPrice;

			public List<DrawUpItem> UpItems;

			public int Order;

			public bool IsTutorial
			{
				get
				{
					return CardPoolType == 1;
				}
			}

			public override string ImagePath
			{
				get
				{
					Cfg_DrawShop_JsonData config = Cfg_DrawShop_JsonReader.GetConfig(ID);
					if (config == null)
					{
						return null;
					}
					return config.back_icon;
				}
			}

			public string TitleImagePath
			{
				get
				{
					Cfg_DrawShop_JsonData config = Cfg_DrawShop_JsonReader.GetConfig(ID);
					if (config == null)
					{
						return null;
					}
					return config.icon;
				}
			}

			public string FeaturedImagePath
			{
				get
				{
					if (CardPoolType == 5)
					{
						Cfg_DrawShop_JsonData config = Cfg_DrawShop_JsonReader.GetConfig(ID);
						if (config == null)
						{
							return null;
						}
						return config.upCardIcon;
					}
					return string.Empty;
				}
			}

			public string ThemeImagePath
			{
				get
				{
					Cfg_DrawShop_JsonData config = Cfg_DrawShop_JsonReader.GetConfig(ID);
					if (config == null)
					{
						return null;
					}
					return config.icon1;
				}
			}

			public string TipsImagePath
			{
				get
				{
					Cfg_DrawShop_JsonData config = Cfg_DrawShop_JsonReader.GetConfig(ID);
					if (config == null)
					{
						return null;
					}
					return config.icon2;
				}
			}

			public string Tips
			{
				get
				{
					Cfg_DrawShop_JsonData config = Cfg_DrawShop_JsonReader.GetConfig(ID);
					if (config == null)
					{
						return null;
					}
					return config.tips;
				}
			}

			public bool Available(DrawType drawType)
			{
				int num = ((drawType == DrawType.Single) ? 1 : 10);
				return num <= BuyLimit - BuyCount;
			}

			public static int[] GetConvertedAwardNum()
			{
				int result = 0;
				string[] array = LoadConfigMgr.GetGlobalConfig("drawOwnedEquipAward").value.Split(';');
				if (array == null || array.Length == 0)
				{
					return null;
				}
				int[] array2 = new int[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					int.TryParse(array[i], out result);
					Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(result);
					array2[i] = ((config != null) ? config.itemNum1 : 0);
				}
				return array2;
			}
		}

		public class GeneralShop
		{
			public long NextFreshTime;

			public List<int> FirstRechargeIds = new List<int>();

			public List<CollectingItem> CardItems = new List<CollectingItem>();

			public List<DiscountItem> DiscountItems = new List<DiscountItem>();

			public List<CollectingItem> TimeLimitedAppearanceItems = new List<CollectingItem>();

			public long TimeLimitedNextFreshTime;

			public List<CollectingItem> CollectingItems = new List<CollectingItem>();

			public long CollectionNextFreshTime;

			public List<CollectingItem> ExchangeItems = new List<CollectingItem>();

			public long ExchangeNextFreshTime;

			public bool DiscountExpired
			{
				get
				{
					if (DiscountItems.Count < 1)
					{
						return false;
					}
					return DiscountItems.Exists((DiscountItem d) => d != null && d.Invalid);
				}
			}

			public bool CardExpired
			{
				get
				{
					return IsExpired(NextFreshTime);
				}
			}

			public bool CollectionExpired
			{
				get
				{
					return IsExpired(CollectionNextFreshTime);
				}
			}

			public bool TimeLimitedAppearanceExpired
			{
				get
				{
					return IsExpired(TimeLimitedNextFreshTime);
				}
			}

			public bool ExchangeExpired
			{
				get
				{
					return IsExpired(ExchangeNextFreshTime);
				}
			}

			public DiscountItem FreeItem
			{
				get
				{
					if (DiscountItems.Count < 1)
					{
						return null;
					}
					return DiscountItems.Find((DiscountItem d) => d != null && d.DiscountType == 1);
				}
			}

			// Helper: the five *Expired getters share this body in the original (inlined there).
			private static bool IsExpired(long freshTime)
			{
				if (freshTime < 1)
				{
					return true;
				}
				int days;
				int hours;
				int minutes;
				return !TimeTools.Convert(freshTime, out days, out hours, out minutes);
			}

			public void Clear()
			{
				NextFreshTime = 0L;
				FirstRechargeIds.Clear();
				CardItems.Clear();
				DiscountItems.Clear();
				TimeLimitedAppearanceItems.Clear();
				TimeLimitedNextFreshTime = 0L;
				CollectingItems.Clear();
				CollectionNextFreshTime = 0L;
				ExchangeItems.Clear();
				ExchangeNextFreshTime = 0L;
			}

			public CollectingItem FindCardItem(int id)
			{
				return CardItems.Find((CollectingItem c) => c.Id == id);
			}

			public CollectingItem FindExchangeItem(int id)
			{
				return ExchangeItems.Find((CollectingItem e) => e.Id == id);
			}

			public bool Exists(ShopType type)
			{
				switch (type)
				{
				case ShopType.Discount:
					if (DiscountItems == null)
					{
						return false;
					}
					return DiscountItems.Exists((DiscountItem d) => d != null && d.BuyCount < d.BuyLimit);
				case ShopType.TimeLimitedAppearance:
					if (TimeLimitedAppearanceItems == null)
					{
						return false;
					}
					return TimeLimitedAppearanceItems.Exists((CollectingItem c) => c != null && !c.Sellout && !c.OwnItem);
				case ShopType.Card:
					if (CardItems != null)
					{
						return CardItems.Count > 0;
					}
					return false;
				case ShopType.Exchange:
					if (ExchangeItems != null)
					{
						return ExchangeItems.Count > 0;
					}
					return false;
				case ShopType.Collection:
					if (CollectingItems == null)
					{
						return false;
					}
					return CollectingItems.Exists((CollectingItem c) => c != null && !c.Sellout);
				case ShopType.Currency:
					return true;
				default:
					return false;
				}
			}

			public bool ExistsFreeCard()
			{
				return CardItems.Exists((CollectingItem c) => c != null && c.Price == 0 && c.Available);
			}

			public bool ContainsFirstRecharge(int rechargeItemId)
			{
				return FirstRechargeIds.Contains(rechargeItemId);
			}

			public bool IsUnActive(int cousumeid)
			{
				if (cousumeid == 120607)
				{
					return Singleton<ItemModel>.Ref().GetItem(120607) == null;
				}
				return false;
			}
		}

		public const int DAILY_FIRST_WIN_DRAW_ID = 16;

		private List<DrawItem> _items = new List<DrawItem>();

		private GeneralShop _generalShop = new GeneralShop();

		public int DrawCardTimes;

		public GeneralShop generalShop
		{
			get
			{
				return _generalShop;
			}
		}

		public int Count
		{
			get
			{
				return _items.Count;
			}
		}

		public void Clear()
		{
			_items.Clear();
			if (_generalShop != null)
			{
				_generalShop.Clear();
			}
		}

		public DrawItem GetDrawItemAtIndex(int index)
		{
			if (index >= 0 && index < _items.Count)
			{
				return _items[index];
			}
			return null;
		}

		public DrawItem GetDrawItemById(int id)
		{
			return _items.Find((DrawItem i) => i != null && i.ID == id);
		}

		public int GetShopItemIndex(int drawShopId)
		{
			if (drawShopId < 1)
			{
				return 0;
			}
			return _items.FindIndex((DrawItem s) => s.ID == drawShopId);
		}

		public static int RechargeID(int id)
		{
			return id;
		}

		public static int RechargeItemID(int rechargeId)
		{
			return rechargeId % 1000;
		}

		public void Init(RepeatedField<ShopData> drawCards)
		{
			_items.Clear();
			if (drawCards != null && drawCards.Count >= 1)
			{
				Cfg_DrawShop_JsonReader drawShopReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_DrawShop_Json.json") as Cfg_DrawShop_JsonReader;
				if (drawShopReader != null)
				{
					Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
					Cfg_DrawShop_JsonData cfg = null;
					foreach (ShopData drawCard in drawCards)
					{
						if (drawShopReader.DataInFile.TryGetValue(drawCard.ShopId, out cfg) && cfg != null)
						{
							_items.Add(Parse(drawCard, cfg, itemReader));
						}
					}
				}
			}
			RemoveAllInvalid();
			_items.Sort(Sort);
		}

		public void SortDrawItems()
		{
			for (int i = 0; i < _items.Count; i++)
			{
				ItemModel itemModel = Singleton<ItemModel>.Ref();
				_items[i].Order = (itemModel.IsEnough(_items[i].ConsumeItemID, _items[i].ConsumeItemNum) ? 1 : 0);
			}
			_items.Sort(SortOrder);
		}

		public void ParseDrawCardTimes(int num)
		{
			DrawCardTimes = num;
		}

		public bool Exists(int id)
		{
			return _items.Exists((DrawItem s) => s != null && s.ID == id);
		}

		public bool Update(ShopData shopData, Type type, out DrawItem drawItem)
		{
			drawItem = null;
			if (shopData == null)
			{
				return false;
			}
			int num = _items.FindIndex((DrawItem s) => s.ID == shopData.ShopId && s.Type == type);
			if (num == -1)
			{
				return false;
			}
			_items[num].BuyCount = shopData.BuyCount;
			if (_items[num].BuyCount < _items[num].BuyLimit)
			{
				drawItem = _items[num];
			}
			else
			{
				_items.RemoveAt(num);
			}
			return true;
		}

		public bool Update(ShopData shopData, Type type)
		{
			if (shopData == null || _generalShop == null)
			{
				return false;
			}
			switch (type)
			{
			case Type.Discount:
			{
				int num3 = _generalShop.DiscountItems.FindIndex((DiscountItem s) => s.ID == shopData.ShopId);
				if (num3 == -1)
				{
					return false;
				}
				DiscountItem discountItem = _generalShop.DiscountItems[num3];
				discountItem.BuyCount = shopData.BuyCount;
				if (discountItem.BuyCount >= discountItem.BuyLimit)
				{
					_generalShop.DiscountItems.RemoveAt(num3);
				}
				return true;
			}
			case Type.TimeLimitedAppearance:
			{
				int num2 = _generalShop.TimeLimitedAppearanceItems.FindIndex((CollectingItem s) => s.Id == shopData.ShopId);
				if (num2 == -1)
				{
					return false;
				}
				CollectingItem collectingItem = _generalShop.TimeLimitedAppearanceItems[num2];
				collectingItem.BuyTimes = shopData.BuyCount;
				// PORT?: faithful to the arm64 (Sellout = BuyTimesLimit < 1 || BuyTimes < BuyTimesLimit, i.e. the
				// Available condition); looks inverted compared with SetSellCompleted, kept as in the original.
				collectingItem.Sellout = collectingItem.BuyTimesLimit < 1 || collectingItem.BuyTimes < collectingItem.BuyTimesLimit;
				return true;
			}
			case Type.Collection:
			{
				int num = _generalShop.CollectingItems.FindIndex((CollectingItem s) => s.Id == shopData.ShopId);
				if (num == -1)
				{
					return false;
				}
				_generalShop.CollectingItems.RemoveAt(num);
				return true;
			}
			default:
				return false;
			}
		}

		public CollectingItem SetSellCompleted(int shopId, int buyTimes)
		{
			if (_generalShop == null || _generalShop.CardItems == null || _generalShop.CardItems.Count < 1)
			{
				return null;
			}
			if (_generalShop.CardItems != null)
			{
				int num = _generalShop.CardItems.FindIndex((CollectingItem c) => c.Id == shopId);
				if (num != -1)
				{
					_generalShop.CardItems[num].BuyTimes = buyTimes;
					_generalShop.CardItems[num].Sellout = true;
					return _generalShop.CardItems[num];
				}
			}
			if (_generalShop.CollectingItems != null)
			{
				int num2 = _generalShop.CollectingItems.FindIndex((CollectingItem c) => c.Id == shopId);
				if (num2 != -1)
				{
					CollectingItem collectingItem = _generalShop.CollectingItems[num2];
					_generalShop.CollectingItems[num2].BuyTimes = buyTimes;
					_generalShop.CollectingItems[num2].Sellout = ((collectingItem.BuyTimesLimit >= 1) ? (collectingItem.BuyTimes >= collectingItem.BuyTimesLimit) : (!CheckItem(collectingItem.Id)));
					return collectingItem;
				}
			}
			if (_generalShop.ExchangeItems != null)
			{
				int num3 = _generalShop.ExchangeItems.FindIndex((CollectingItem c) => c.Id == shopId);
				if (num3 != -1)
				{
					CollectingItem collectingItem2 = _generalShop.ExchangeItems[num3];
					_generalShop.ExchangeItems[num3].BuyTimes = buyTimes;
					_generalShop.ExchangeItems[num3].Sellout = collectingItem2.BuyTimesLimit >= 1 && collectingItem2.BuyTimes >= collectingItem2.BuyTimesLimit;
					return collectingItem2;
				}
			}
			return null;
		}

		public void AddRecharge(int id)
		{
			if (_generalShop == null || _generalShop.FirstRechargeIds == null || !_generalShop.FirstRechargeIds.Contains(id))
			{
				_generalShop.FirstRechargeIds.Add(id);
			}
		}

		public void RemoveAllInvalid()
		{
			_items.RemoveAll((DrawItem s) => s.SellOut || s.Invalid);
		}

		public GeneralShop Parse(response1741 data)
		{
			if (data == null)
			{
				return _generalShop;
			}
			_generalShop.Clear();
			_generalShop.NextFreshTime = data.NextFreshTime;
			_generalShop.TimeLimitedNextFreshTime = data.LimitTimeNextFreshTime;
			_generalShop.CollectionNextFreshTime = data.CollectionNextFreshTime;
			_generalShop.ExchangeNextFreshTime = data.RainbowNextFreshTime;
			_generalShop.FirstRechargeIds.AddRange(data.FirstChargeIds);
			foreach (Protocol.GeneralShop cardShop in data.CardShops)
			{
				_generalShop.CardItems.Add(Parse(cardShop, true));
			}
			Cfg_Discount_JsonReader discountReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Discount_Json.json") as Cfg_Discount_JsonReader;
			Cfg_Discount_JsonData cfg = null;
			if (data.Discounts != null && data.Discounts.Count >= 1)
			{
				foreach (ShopData discount in data.Discounts)
				{
					if (discount.ShopId >= 1 && discountReader.DataInFile.TryGetValue(discount.ShopId, out cfg) && cfg != null && discount.BuyCount < cfg.buyLimit && cfg.discountType != 1)
					{
						_generalShop.DiscountItems.Add(Parse(discount, cfg) as DiscountItem);
					}
				}
				_generalShop.DiscountItems.Sort(Sort);
			}
			foreach (ShopData item in data.LimitTimeShop)
			{
				if (item.ShopId >= 1 && discountReader.DataInFile.TryGetValue(item.ShopId, out cfg) && cfg != null && item.BuyCount < cfg.buyLimit)
				{
					_generalShop.TimeLimitedAppearanceItems.Add(ParseCollectingItem(item, cfg));
				}
			}
			foreach (Protocol.GeneralShop collectionShop in data.CollectionShops)
			{
				if (CheckItem(collectionShop.ShopId))
				{
					_generalShop.CollectingItems.Add(Parse(collectionShop));
				}
			}
			foreach (Protocol.GeneralShop rainbowShop in data.RainbowShops)
			{
				_generalShop.ExchangeItems.Add(Parse(rainbowShop));
			}
			return _generalShop;
		}

		private ShopItem Parse(ShopData shopData, Cfg_Discount_JsonData cfg)
		{
			DiscountItem discountItem = new DiscountItem();
			discountItem.Type = Type.Discount;
			discountItem.ID = shopData.ShopId;
			discountItem.BuyCount = shopData.BuyCount;
			discountItem.EndTime = shopData.EndTime;
			discountItem.BuyLimit = cfg.buyLimit;
			discountItem.Priority = cfg.showPriority;
			discountItem.DiscountType = cfg.discountType;
			discountItem.BuyType = cfg.buyType;
			discountItem.BuyParam = cfg.buyParam;
			discountItem.Rate = cfg.showMultiple;
			if (!string.IsNullOrEmpty(cfg.award))
			{
				string[] array = cfg.award.Split(';');
				int result = 0;
				if (array != null && array.Length != 0)
				{
					int.TryParse(array[0], out result);
				}
				Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(result);
				if (config != null)
				{
					DiscountItem.AwardItem awardItem = FormatDiscountAwardItem(config.itemId1, config.itemNum1);
					if (awardItem != null)
					{
						discountItem.Awards.Add(awardItem);
					}
					awardItem = FormatDiscountAwardItem(config.itemId2, config.itemNum2);
					if (awardItem != null)
					{
						discountItem.Awards.Add(awardItem);
					}
					awardItem = FormatDiscountAwardItem(config.itemId3, config.itemNum3);
					if (awardItem != null)
					{
						discountItem.Awards.Add(awardItem);
					}
				}
			}
			return discountItem;
		}

		private static DiscountItem.AwardItem FormatDiscountAwardItem(int itemId, int itemNum)
		{
			if (itemId < 1)
			{
				return null;
			}
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemId);
			if (config == null)
			{
				return null;
			}
			ItemType itemType = config.GetItemType();
			switch (itemType)
			{
			case ItemType.Coin:
			case ItemType.TargetedCard:
			case ItemType.BlindBox:
			case ItemType.MiniDrawBox:
			case ItemType.ItemPack:
				return new DiscountItem.AwardItem(itemType, itemId, itemNum, config.icon);
			case ItemType.Hero:
			case ItemType.Equip:
			case ItemType.Battle:
			case ItemType.Skin:
			{
				int param = config.para1;
				string extensionField = string.Empty;
				int cardId = param;
				if (itemType == ItemType.Skin)
				{
					Cfg_HeroSkin_JsonData skin = Cfg_HeroSkin_JsonReader.GetConfig(param);
					if (skin != null)
					{
						cardId = skin.heroId;
						extensionField = skin.uiem;
					}
				}
				CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(cardId);
				if (baseCard == null)
				{
					return null;
				}
				string typeIconPath;
				switch (itemType)
				{
				case ItemType.Hero:
					param = cardId * 10;
					typeIconPath = (baseCard as CardModel.HeroCard).cfg.career_icon;
					break;
				case ItemType.Skin:
					typeIconPath = (baseCard as CardModel.HeroCard).cfg.career_icon;
					break;
				case ItemType.Equip:
					typeIconPath = LoadConfigMgr.GetResourceCode("UI_Common_IconGear");
					break;
				case ItemType.Battle:
					typeIconPath = LoadConfigMgr.GetResourceCode("UI_Common_IconTool");
					break;
				default:
					typeIconPath = string.Empty;
					break;
				}
				string rarityIconPath = string.Format(LoadConfigMgr.GetResourceCode("UI_Lobby_DrawCard_frame"), baseCard.rare);
				return new DiscountItem.CardAwardItem(cardId, param, itemType, config.itemId, config.avatarIcon, typeIconPath, rarityIconPath, extensionField);
			}
			default:
				return null;
			}
		}

		private DrawItem Parse(ShopData shopData, Cfg_DrawShop_JsonData cfg, Cfg_Item_JsonReader itemReader)
		{
			Cfg_Item_JsonData value = null;
			DrawItem drawItem = new DrawItem();
			drawItem.Type = Type.DrawCard;
			drawItem.ID = shopData.ShopId;
			drawItem.BuyCount = shopData.BuyCount;
			drawItem.BuyLimit = cfg.buyLimit;
			drawItem.Priority = cfg.showPriority;
			drawItem.EndTime = shopData.EndTime;
			drawItem.CardPoolType = cfg.cardPoolType;
			drawItem.ConsumeItemID = cfg.singDrawConsumeId;
			drawItem.ConsumeItemNum = cfg.singDrawConsumeNum;
			drawItem.MultiConsumeItemID = cfg.drawConsumeId;
			drawItem.MultiConsumeItemNum = cfg.drawConsumeNum;
			drawItem.BuyItemId = cfg.drawItemPriceType;
			drawItem.BuyItemPrice = cfg.drawItemPrice;
			List<int> upItems = cfg.upItems;
			if (upItems != null && upItems.Count >= 1)
			{
				drawItem.UpItems = new List<DrawUpItem>(upItems.Count);
				Cfg_Item_JsonData value2 = null;
				for (int i = 0; i < upItems.Count; i++)
				{
					int num = upItems[i];
					if (!itemReader.DataInFile.TryGetValue(num, out value2) || value2 == null)
					{
						continue;
					}
					int para = value2.para1;
					CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(para);
					if (baseCard != null)
					{
						int rare = baseCard.rare;
						string typeIconPath = LoadConfigMgr.GetResourceCode("UI_Common_IconGear");
						if (baseCard.ty == CardModel.CardItemType.HeroCard)
						{
							typeIconPath = (baseCard as CardModel.HeroCard).cfg.career_icon;
						}
						string rarityIconPath = string.Format(LoadConfigMgr.GetResourceCode("UI_Lobby_DrawCard_frame"), rare);
						drawItem.UpItems.Add(new DrawUpItem(para, num, value2.avatarIcon, typeIconPath, rarityIconPath));
					}
				}
			}
			if (itemReader != null)
			{
				if (itemReader.DataInFile.TryGetValue(drawItem.ConsumeItemID, out value))
				{
					drawItem.ConsumeItemIconPath = value.icon2;
				}
				if (itemReader.DataInFile.TryGetValue(drawItem.MultiConsumeItemID, out value))
				{
					drawItem.MultiConsumeItemIconPath = value.icon2;
				}
			}
			return drawItem;
		}

		private CollectingItem ParseCollectingItem(ShopData shopData, Cfg_Discount_JsonData cfg)
		{
			int result = 0;
			CollectingItem collectingItem = new CollectingItem();
			collectingItem.Id = shopData.ShopId;
			collectingItem.BuyTimes = shopData.BuyCount;
			collectingItem.Price = cfg.buyParam;
			// REVIVAL: price item = 120600 + buyType (0 Gold, 1 Crystals, 7 Fantasy Plumes); the original was
			// buyType == 2 ? 120601 : 120600 (docs/CLIENT_PATCHES.md, ShopModel.ParseCollectingItem).
			collectingItem.ConsumeId = 120600 + cfg.buyType;
			Cfg_Item_JsonData consumeConfig = Cfg_Item_JsonReader.GetConfig(collectingItem.ConsumeId);
			collectingItem.ConsumeIconPath = ((consumeConfig != null) ? consumeConfig.icon2 : null);
			if (!string.IsNullOrEmpty(cfg.award) && int.TryParse(cfg.award, out result))
			{
				Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(result);
				if (config != null && config.itemId1 >= 1)
				{
					collectingItem.ItemId = config.itemId1;
					collectingItem.ItemNum = config.itemNum1;
					Cfg_Item_JsonData config2 = Cfg_Item_JsonReader.GetConfig(config.itemId1);
					if (config2 != null)
					{
						collectingItem.ItemType = config2.GetItemType();
						collectingItem.Param = config2.para1;
						switch (collectingItem.ItemType)
						{
						case ItemType.Skin:
						{
							Cfg_HeroSkin_JsonData skin = Cfg_HeroSkin_JsonReader.GetConfig(config2.para1);
							collectingItem.IconPath = ((skin != null) ? skin.uiem : config2.icon);
							collectingItem.ExtensionField = "UI_Lobby_General_Shop_Prefab_28";
							break;
						}
						case ItemType.FlashCard:
						{
							string iconPath;
							string relatedIconPath;
							GetFlashCardIconPath(Cfg_FlashCard_JsonReader.GetConfig(config2.para1), out iconPath, out relatedIconPath);
							collectingItem.IconPath = (string.IsNullOrEmpty(iconPath) ? config2.icon : iconPath);
							collectingItem.ExtensionField = relatedIconPath;
							break;
						}
						case ItemType.CardBack:
						{
							Cfg_CardBack_JsonData cardBack = CollectingModel.GetCardBackConfig(config2.para1);
							collectingItem.IconPath = ((cardBack != null) ? cardBack.cardBack : config2.icon);
							break;
						}
						default:
							collectingItem.IconPath = config2.icon;
							break;
						}
					}
				}
			}
			return collectingItem;
		}

		private CollectingItem Parse(Protocol.GeneralShop collectData, bool specialPrice = false)
		{
			CollectingItem collectingItem = new CollectingItem();
			collectingItem.Id = collectData.ShopId;
			collectingItem.ItemId = collectData.BagItem.Itemid;
			collectingItem.ItemNum = collectData.BagItem.Itemnum;
			collectingItem.Sellout = collectData.IsBuy;
			collectingItem.BuyTimes = collectData.BuyTimes;
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(collectingItem.ItemId);
			if (config != null)
			{
				collectingItem.ItemType = config.GetItemType();
				collectingItem.Param = config.para1;
				switch (collectingItem.ItemType)
				{
				case ItemType.Skin:
				{
					Cfg_HeroSkin_JsonData skin = Cfg_HeroSkin_JsonReader.GetConfig(config.para1);
					collectingItem.IconPath = ((skin != null) ? skin.uiem : config.icon);
					collectingItem.ExtensionField = "UI_Lobby_General_Shop_Prefab_28";
					break;
				}
				case ItemType.FlashCard:
				{
					string iconPath;
					string relatedIconPath;
					GetFlashCardIconPath(Cfg_FlashCard_JsonReader.GetConfig(config.para1), out iconPath, out relatedIconPath);
					collectingItem.IconPath = (string.IsNullOrEmpty(iconPath) ? config.icon : iconPath);
					collectingItem.ExtensionField = relatedIconPath;
					break;
				}
				case ItemType.CardBack:
				{
					Cfg_CardBack_JsonData cardBack = CollectingModel.GetCardBackConfig(config.para1);
					collectingItem.IconPath = ((cardBack != null) ? cardBack.cardBack : config.icon);
					break;
				}
				default:
					collectingItem.IconPath = config.icon;
					break;
				}
			}
			Cfg_Shop_JsonData config2 = Cfg_Shop_JsonReader.GetConfig(collectData.ShopId);
			if (config2 != null)
			{
				collectingItem.ConsumeId = config2.buyNeedItemId;
				collectingItem.BuyTimesLimit = config2.buyTimesLimit;
				collectingItem.CheckItemType = (ItemType)config2.hideIfItemTypeFull;
				int price;
				if (collectingItem.ItemType == ItemType.TargetedCard)
				{
					if (specialPrice)
					{
						int result = 0;
						int.TryParse(LoadConfigMgr.GetGlobalConfig("cardShopDustPrice").value, out result);
						price = collectingItem.ItemNum * result;
					}
					else
					{
						price = ((config2.commonBuyNums.Count >= 1) ? config2.commonBuyNums[0] : 0);
					}
				}
				else if (collectingItem.ItemType == ItemType.Battle)
				{
					int result2 = 0;
					int.TryParse(LoadConfigMgr.GetGlobalConfig("battleItemPrice").value, out result2);
					price = result2;
				}
				else if (collectData.Special)
				{
					price = ((config2.specialBuyNums.Count > collectData.Index) ? config2.specialBuyNums[collectData.Index] : 0);
				}
				else
				{
					price = ((config2.commonBuyNums.Count > collectData.Index) ? config2.commonBuyNums[collectData.Index] : 0);
				}
				collectingItem.Price = price;
				collectingItem.Locked = config2.goldPassExclusive == 1;
			}
			Cfg_Item_JsonData config3 = Cfg_Item_JsonReader.GetConfig(collectingItem.ConsumeId);
			collectingItem.ConsumeIconPath = ((config3 != null) ? config3.icon2 : null);
			return collectingItem;
		}

		private static bool CheckItem(int shopId)
		{
			Cfg_Shop_JsonData config = Cfg_Shop_JsonReader.GetConfig(shopId);
			if (config != null && config.hideIfItemTypeFull >= 1)
			{
				int hideIfItemTypeFull = config.hideIfItemTypeFull;
				return Singleton<ItemModel>.Ref().GetOwnedItemCount((ItemType)hideIfItemTypeFull) < Cfg_Item_JsonReader.GetItemCountByType((ItemType)hideIfItemTypeFull);
			}
			return true;
		}

		private static void GetFlashCardIconPath(Cfg_FlashCard_JsonData cfg, out string iconPath, out string relatedIconPath)
		{
			iconPath = string.Empty;
			relatedIconPath = string.Empty;
			if (cfg == null)
			{
				return;
			}
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(cfg.cardId);
			if (baseCard == null)
			{
				return;
			}
			int order = cfg.order;
			switch (baseCard.ty)
			{
			case CardModel.CardItemType.HeroCard:
			{
				CardModel.HeroCard heroCard = baseCard as CardModel.HeroCard;
				if (heroCard != null)
				{
					iconPath = FlashCardModel.SmallCardFront(heroCard.colorTy, order);
					Cfg_HeroSkin_JsonData skin = Cfg_HeroSkin_JsonReader.GetConfig(heroCard.id * 10);
					relatedIconPath = ((skin != null) ? skin.battleSettlementIcon : null);
				}
				break;
			}
			case CardModel.CardItemType.ItemCard:
			{
				CardModel.ItemCard itemCard = baseCard as CardModel.ItemCard;
				if (itemCard != null)
				{
					iconPath = FlashCardModel.CardFront("Item", order, "Small");
					relatedIconPath = ((itemCard.cfg != null) ? itemCard.cfg.icon : null);
				}
				break;
			}
			case CardModel.CardItemType.EquipCard:
			{
				CardModel.EquipCard equipCard = baseCard as CardModel.EquipCard;
				if (equipCard != null)
				{
					iconPath = FlashCardModel.CardFront("Equip", order, "Small");
					relatedIconPath = ((equipCard.cfgItem != null) ? equipCard.cfgItem.icon : null);
				}
				break;
			}
			}
		}

		private int Sort(ShopItem s1, ShopItem s2)
		{
			return -s1.Priority.CompareTo(s2.Priority);
		}

		private int SortOrder(DrawItem d1, DrawItem d2)
		{
			// PORT?: the arm64 compares Priority (0x1C), not Order, although SortDrawItems fills Order just before.
			return -d1.Priority.CompareTo(d2.Priority);
		}

		public int GetRedPointNum()
		{
			if (_generalShop != null && _generalShop.DiscountItems != null)
			{
				if (!_generalShop.DiscountItems.Exists((DiscountItem item) => item.BuyParam <= 0 && item.BuyCount < item.BuyLimit))
				{
					return 0;
				}
				return 1;
			}
			return 0;
		}

		public int GetTimeLimitedAppearanceRedPointNum()
		{
			int count = Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.LimitTime);
			if (count < 1)
			{
				return 0;
			}
			_generalShop.TimeLimitedAppearanceItems.ForEach(delegate(CollectingItem item)
			{
				if ((item.BuyTimesLimit < 1 || item.BuyTimes < item.BuyTimesLimit) && item.OwnItem)
				{
					count--;
				}
			});
			return Math.Max(0, count);
		}

		public int GetCollectShopRedPointNum()
		{
			List<int> redPosListFromType = Singleton<RedPointModel>.Ref().GetRedPosListFromType(1);
			if (redPosListFromType == null)
			{
				return 0;
			}
			if (Singleton<ItemModel>.Ref().GetItem(120607) != null)
			{
				return redPosListFromType.Count;
			}
			Cfg_Shop_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Shop_Json.json") as Cfg_Shop_JsonReader;
			List<int> list = redPosListFromType.FindAll(delegate(int shopId)
			{
				Cfg_Shop_JsonData value = null;
				if (reader.DataInFile.TryGetValue(shopId, out value) && value != null)
				{
					return value.buyNeedItemId == 120607;
				}
				return false;
			});
			return redPosListFromType.Count - list.Count;
		}

		public bool IsDayFreeDiscount()
		{
			return false;
		}

		public bool ExistsFree()
		{
			if (Singleton<ShopModel>.Ref().generalShop != null)
			{
				return Singleton<ShopModel>.Ref().generalShop.ExistsFreeCard();
			}
			return false;
		}
	}
}

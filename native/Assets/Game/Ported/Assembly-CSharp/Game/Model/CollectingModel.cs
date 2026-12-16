// Ported from the 2.1 arm64 build (Game.Model.CollectingModel incl. the item classes, EmojiIcon and all
// compiler-generated closures). All methods ported.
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
	public class CollectingModel : BaseModel
	{
		public class CollectingItem
		{
			public int ID;

			public string Name;

			public string IconPath;

			public string Tips;

			public int ConsumeID1;

			public int ConsumeNum1;

			public int ConsumeID2;

			public int ConsumeNum2;

			public string ConsumeIconPath;

			public int ActivateItemID;

			public int Order;

			public long UnlockTime;

			public CollectingStatus Status;

			public CollectingItem(int id, string iconPath, int activeItemID, int order, CollectingStatus status)
			{
				ID = id;
				IconPath = iconPath;
				ActivateItemID = activeItemID;
				Order = order;
				Status = status;
			}

			public CollectingItem(int id, string name, string iconPath, string tips, int consumeID1, int consumeNum1, int consumeID2, int consumeNum2, string consumeIconPath, int activeItemID, int order, long unlockTime, CollectingStatus status)
			{
				ID = id;
				Name = name;
				IconPath = iconPath;
				Tips = tips;
				ConsumeID1 = consumeID1;
				ConsumeNum1 = consumeNum1;
				ConsumeID2 = consumeID2;
				ConsumeNum2 = consumeNum2;
				ConsumeIconPath = consumeIconPath;
				ActivateItemID = activeItemID;
				Order = order;
				UnlockTime = unlockTime;
				Status = status;
			}

			public void SetStatus(CollectingStatus status)
			{
				Status = status;
			}
		}

		public class CardBackItem : CollectingItem
		{
			public CardBackItem(int id, string name, string iconPath, string tips, int consumeID1, int consumeNum1, int consumeID2, int consumeNum2, string consumeIconPath, int activeItemID, int order, long unlockTime, CollectingStatus status)
				: base(id, name, iconPath, tips, consumeID1, consumeNum1, consumeID2, consumeNum2, consumeIconPath, activeItemID, order, unlockTime, status)
			{
			}
		}

		public class EmojiItem : CollectingItem
		{
			public EmojiItem(int id, string iconPath, int activeItemID, int order, CollectingStatus status)
				: base(id, iconPath, activeItemID, order, status)
			{
			}

			public EmojiItem(int id, string name, string iconPath, string tips, int consumeID1, int consumeNum1, int consumeID2, int consumeNum2, string consumeIconPath, int activeItemID, int order, long unlockTime, CollectingStatus status)
				: base(id, name, iconPath, tips, consumeID1, consumeNum1, consumeID2, consumeNum2, consumeIconPath, activeItemID, order, unlockTime, status)
			{
			}
		}

		public class TombstoneItem : CollectingItem
		{
			public TombstoneItem(int id, string name, string iconPath, string tips, int consumeID1, int consumeNum1, int consumeID2, int consumeNum2, string consumeIconPath, int activeItemID, int order, long unlockTime, CollectingStatus status)
				: base(id, name, iconPath, tips, consumeID1, consumeNum1, consumeID2, consumeNum2, consumeIconPath, activeItemID, order, unlockTime, status)
			{
			}
		}

		public class AvatarItem : CollectingItem
		{
			public AvatarItem(int id, string name, string iconPath, string tips, int consumeID1, int consumeNum1, int consumeID2, int consumeNum2, string consumeIconPath, int activeItemID, int order, long unlockTime, CollectingStatus status)
				: base(id, name, iconPath, tips, consumeID1, consumeNum1, consumeID2, consumeNum2, consumeIconPath, activeItemID, order, unlockTime, status)
			{
			}
		}

		public class AvatarFrameItem : CollectingItem
		{
			public string AvatarPath;

			public AvatarFrameItem(int id, string name, string iconPath, string avatarPath, string tips, int consumeID1, int consumeNum1, int consumeID2, int consumeNum2, string consumeIconPath, int activeItemID, int order, long unlockTime, CollectingStatus status)
				: base(id, name, iconPath, tips, consumeID1, consumeNum1, consumeID2, consumeNum2, consumeIconPath, activeItemID, order, unlockTime, status)
			{
				AvatarPath = avatarPath;
			}
		}

		public class EmojiIcon
		{
			public int ID;

			public int ActivateItemID;

			public string IconPath;

			public int Order;

			public EmojiIcon(int id, int activateItemID, string iconPath, int order = -1)
			{
				ID = id;
				ActivateItemID = activateItemID;
				IconPath = iconPath;
				Order = order;
			}
		}

		public const int EMOJIS_IN_USING_LIMIT = 16;

		private Dictionary<string, List<CollectingItem>> _collectingDic = new Dictionary<string, List<CollectingItem>>();

		private List<EmojiIcon> _inUsingEmojis = new List<EmojiIcon>(16);

		private List<EmojiIcon> _battleEmojis = new List<EmojiIcon>();

		private int[] _inUsingIDArr = new int[11]; // REVIVAL: 7 in 2.1; CollectingType.Map = 10

		public bool ForbidEmoji;

		public List<EmojiIcon> BattleEmojis
		{
			get
			{
				return _battleEmojis;
			}
		}

		public void Init()
		{
			Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			List<CollectingItem> cardBacks = InitCardBack(itemReader);
			if (cardBacks != null && cardBacks.Count >= 1)
			{
				_collectingDic[CollectingType.CardBack.ToString()] = cardBacks;
			}
			List<CollectingItem> emojis = InitEmoji(itemReader);
			if (emojis != null && emojis.Count >= 1)
			{
				_collectingDic[CollectingType.Emoji.ToString()] = emojis;
			}
			List<CollectingItem> tombstones = InitTombstone(itemReader);
			if (tombstones != null && tombstones.Count >= 1)
			{
				_collectingDic[CollectingType.Tombstone.ToString()] = tombstones;
			}
			_collectingDic[CollectingType.Map.ToString()] = Revival.Game.BattleMaps.List(); // REVIVAL
		}

		public void InitAvatar()
		{
			Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			List<CollectingItem> avatars = InitPortrait(itemReader);
			if (avatars != null && avatars.Count >= 1)
			{
				_collectingDic[CollectingType.Avatar.ToString()] = avatars;
			}
			List<CollectingItem> avatarFrames = InitPortraitFrame(itemReader);
			if (avatarFrames != null && avatarFrames.Count >= 1)
			{
				_collectingDic[CollectingType.AvatarFrame.ToString()] = avatarFrames;
			}
			_inUsingIDArr[5] = Singleton<PlayerModel>.Ref().BaseInfo.avatarID;
			_inUsingIDArr[6] = Singleton<PlayerModel>.Ref().BaseInfo.avatarFrameID;
		}

		public int Count(CollectingType collectingType)
		{
			List<CollectingItem> list = Get(collectingType);
			if (list == null)
			{
				return 0;
			}
			return list.Count;
		}

		public List<CollectingItem> Get(CollectingType collectingType)
		{
			List<CollectingItem> value = null;
			_collectingDic.TryGetValue(collectingType.ToString(), out value);
			if (value == null)
			{
				value = new List<CollectingItem>();
				_collectingDic.Add(collectingType.ToString(), value);
			}
			return value;
		}

		public void Sort(CollectingType collectingType)
		{
			List<CollectingItem> list = Get(collectingType);
			if (list != null)
			{
				list.Sort(new Comparison<CollectingItem>(Sort));
			}
		}

		public void SetStatus(CollectingType collectingType, int id, CollectingStatus status)
		{
			List<CollectingItem> list = Get(collectingType);
			if (list != null)
			{
				int index = list.FindIndex((CollectingItem item) => item.ID == id);
				if (index != -1)
				{
					list[index].Status = status;
				}
			}
		}

		public int GetTotalLines(CollectingType collectingType, int maxItemsPerLine)
		{
			List<CollectingItem> list = Get(collectingType);
			if (list == null)
			{
				return 0;
			}
			return (maxItemsPerLine + list.Count - 1) / maxItemsPerLine;
		}

		public int GetInUsingID(CollectingType collectingType)
		{
			return _inUsingIDArr[(int)collectingType];
		}

		public void SetInUsingID(CollectingType collectingType, int itemID)
		{
			_inUsingIDArr[(int)collectingType] = itemID;
		}

		public int IndexOfInUsing(CollectingType collectingType)
		{
			List<CollectingItem> list = Get(collectingType);
			if (list == null)
			{
				return -1;
			}
			int inUsingID = GetInUsingID(collectingType);
			return list.FindIndex((CollectingItem item) => item.ActivateItemID == inUsingID);
		}

		public void Clear()
		{
			_collectingDic.Clear();
			_inUsingEmojis.Clear();
			for (int i = 0; i < _inUsingIDArr.Length; i++)
			{
				_inUsingIDArr[i] = 0;
			}
		}

		public void ClearCache()
		{
			_collectingDic.Clear();
		}

		public static int Sort(CollectingItem a, CollectingItem b)
		{
			int statusCompare = a.Status.CompareTo(b.Status);
			return a.Order.CompareTo(b.Order) + statusCompare * 2;
		}

		public static CollectingStatus CheckStatus(CollectingStatus status, int beginDate, int beginPurchaseDate)
		{
			if (status == CollectingStatus.InUse || status == CollectingStatus.Activated)
			{
				return status;
			}
			if (!Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(beginDate))
			{
				return CollectingStatus.Hide;
			}
			if (Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(beginPurchaseDate))
			{
				return CollectingStatus.Unlocked;
			}
			return CollectingStatus.Locked;
		}

		public void Parse(RepeatedField<int> myCollects)
		{
			for (int i = 0; i < _inUsingIDArr.Length; i++)
			{
				_inUsingIDArr[i] = 0;
			}
			_inUsingIDArr[(int)CollectingType.Map] = Revival.Game.BattleMaps.DefaultItem; // REVIVAL
			if (myCollects == null || myCollects.Count < 1)
			{
				return;
			}
			Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			RepeatedField<int> emojiIDs = new RepeatedField<int>();
			foreach (int myCollect in myCollects)
			{
				Cfg_Item_JsonData itemConfig = GetItemConfig(itemReader, myCollect);
				if (itemConfig == null)
				{
					continue;
				}
				switch (itemConfig.itemType)
				{
				case 14:
					_inUsingIDArr[0] = myCollect;
					break;
				case 10:
					emojiIDs.Add(itemConfig.para1);
					break;
				case 15:
					_inUsingIDArr[2] = myCollect;
					break;
				case (int)ItemType.Map: // REVIVAL
					_inUsingIDArr[(int)CollectingType.Map] = myCollect;
					break;
				}
			}
			ParseEmojis(emojiIDs, ref _inUsingEmojis);
			if (_inUsingEmojis.Count <= 15)
			{
				for (int num = 16 - _inUsingEmojis.Count; num != 0; num--)
				{
					_inUsingEmojis.Add(null);
				}
			}
		}

		public void Parse(RepeatedField<int> collects, out int cardBackID, out int monumentID, bool includeEmojis)
		{
			cardBackID = 0;
			monumentID = 0;
			if (collects == null || collects.Count < 1)
			{
				return;
			}
			Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			RepeatedField<int> emojiIDs = includeEmojis ? new RepeatedField<int>() : null;
			foreach (int collect in collects)
			{
				Cfg_Item_JsonData itemConfig = GetItemConfig(itemReader, collect);
				if (itemConfig == null)
				{
					continue;
				}
				switch (itemConfig.itemType)
				{
				case 14:
					cardBackID = itemConfig.para1;
					break;
				case 10:
					if (emojiIDs != null)
					{
						emojiIDs.Add(itemConfig.para1);
					}
					break;
				case 15:
					monumentID = itemConfig.para1;
					break;
				}
			}
			if (emojiIDs != null)
			{
				ParseEmojis(emojiIDs, ref _battleEmojis);
			}
		}

		private void ParseEmojis(RepeatedField<int> emojiIDs, ref List<EmojiIcon> emojis)
		{
			Cfg_Emotion_JsonData value = null;
			emojis.Clear();
			if (emojiIDs == null || emojiIDs.Count < 1)
			{
				return;
			}
			Cfg_Emotion_JsonReader emotionReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Emotion_Json.json") as Cfg_Emotion_JsonReader;
			if (emotionReader == null || emojiIDs.Count < 1)
			{
				return;
			}
			for (int i = 0; i < emojiIDs.Count; i++)
			{
				int id = emojiIDs[i];
				if (emotionReader.DataInFile.TryGetValue(id, out value))
				{
					emojis.Add(new EmojiIcon(id, value.activeItem, value.image, value.order));
				}
			}
		}

		public static Cfg_Item_JsonData GetItemConfig(Cfg_Item_JsonReader itemReader, int itemID)
		{
			Cfg_Item_JsonData value = null;
			if (itemReader == null)
			{
				return null;
			}
			itemReader.DataInFile.TryGetValue(itemID, out value);
			return value;
		}

		private List<CollectingItem> InitEmoji(Cfg_Item_JsonReader itemReader)
		{
			List<CollectingItem> list = null;
			Cfg_Emotion_JsonReader emotionReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Emotion_Json.json") as Cfg_Emotion_JsonReader;
			if (emotionReader == null)
			{
				return list;
			}
			list = new List<CollectingItem>();
			List<int> ownedItemList = Singleton<ItemModel>.Ref().GetOwnedItemList(ItemType.Emotion);
			foreach (Cfg_Emotion_JsonData value in emotionReader.DataInFile.Values)
			{
				Cfg_Emotion_JsonData cfg = value;
				if (cfg.show == 0)
				{
					continue;
				}
				if (!Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(cfg.beginDate) && !ownedItemList.Contains(cfg.id))
				{
					continue;
				}
				if (_inUsingEmojis.Exists((EmojiIcon e) => e != null && e.ID == cfg.id))
				{
					continue;
				}
				if (cfg.defaultPossess == 1 || ownedItemList.Contains(cfg.id))
				{
					Cfg_Item_JsonData activeItemConfig = GetItemConfig(itemReader, cfg.activeItem);
					Cfg_Item_JsonData consumeItemConfig = GetItemConfig(itemReader, cfg.resourceType2);
					string name = (activeItemConfig != null) ? activeItemConfig.itemName : string.Empty;
					string consumeIconPath = (consumeItemConfig != null) ? consumeItemConfig.icon2 : null;
					list.Add(new EmojiItem(cfg.id, name, cfg.image, cfg.tips, cfg.resourceType, cfg.consume, cfg.resourceType2, cfg.consume2, consumeIconPath, cfg.activeItem, cfg.order, cfg.beginPurchase, CollectingStatus.Activated));
				}
			}
			list.Sort(new Comparison<CollectingItem>(Sort));
			return list;
		}

		public int RemoveInUsingEmoji(EmojiIcon emoji)
		{
			int index = _inUsingEmojis.FindIndex((EmojiIcon e) => e != null && e.ID == emoji.ID);
			if (index != -1)
			{
				_inUsingEmojis[index] = null;
			}
			List<CollectingItem> list = Get(CollectingType.Emoji);
			if (list != null)
			{
				list.Add(new EmojiItem(emoji.ID, emoji.IconPath, emoji.ActivateItemID, emoji.Order, CollectingStatus.Activated));
			}
			return index;
		}

		public bool ExsitsEmptyInUsingEmoji()
		{
			return _inUsingEmojis.Exists((EmojiIcon e) => e == null);
		}

		public int AddInUsingEmoji(EmojiIcon emoji)
		{
			if (emoji == null || _inUsingEmojis.Exists((EmojiIcon e) => e != null && e.ID == emoji.ID))
			{
				return -1;
			}
			int index = _inUsingEmojis.FindIndex((EmojiIcon e) => e == null);
			if (index == -1)
			{
				return index;
			}
			_inUsingEmojis[index] = emoji;
			List<CollectingItem> list = Get(CollectingType.Emoji);
			if (list == null)
			{
				return index;
			}
			int itemIndex = list.FindIndex((CollectingItem item) => item.ID == emoji.ID);
			if (itemIndex != -1)
			{
				list.RemoveAt(itemIndex);
			}
			return index;
		}

		public EmojiIcon GetInUsingEmojiAtIndex(int index)
		{
			if (index < 0 || _inUsingEmojis.Count <= index)
			{
				return null;
			}
			return _inUsingEmojis[index];
		}

		public EmojiIcon GetInUsingEmoji(int emojiID)
		{
			return _inUsingEmojis.Find((EmojiIcon e) => e != null && e.ID == emojiID);
		}

		public List<int> EmojisInUsing()
		{
			List<int> emojis = new List<int>();
			_inUsingEmojis.ForEach(delegate(EmojiIcon e)
			{
				if (e != null)
				{
					emojis.Add(e.ActivateItemID);
				}
			});
			return emojis;
		}

		public void ClearBattleEmojis()
		{
			_battleEmojis.Clear();
			ForbidEmoji = false;
		}

		public static Cfg_CardBack_JsonData GetCardBackConfig(int cardBackID)
		{
			Cfg_CardBack_JsonData value = null;
			Cfg_CardBack_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_CardBack_Json.json") as Cfg_CardBack_JsonReader;
			if (reader == null)
			{
				return null;
			}
			if (!reader.DataInFile.TryGetValue(cardBackID, out value))
			{
				return null;
			}
			return value;
		}

		private static List<CollectingItem> InitCardBack(Cfg_Item_JsonReader itemReader)
		{
			List<CollectingItem> list = null;
			Cfg_CardBack_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_CardBack_Json.json") as Cfg_CardBack_JsonReader;
			if (reader == null)
			{
				return list;
			}
			list = new List<CollectingItem>();
			List<int> ownedItemList = Singleton<ItemModel>.Ref().GetOwnedItemList(ItemType.CardBack);
			foreach (Cfg_CardBack_JsonData cfg in reader.DataInFile.Values)
			{
				if (!Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(cfg.beginDate) && !ownedItemList.Contains(cfg.id))
				{
					continue;
				}
				CollectingStatus status;
				if (cfg.defaultPossess == 1 || ownedItemList.Contains(cfg.id))
				{
					status = CollectingStatus.Activated;
				}
				else
				{
					// REVIVAL: shown locked; the original left out what is not for sale yet
					status = Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(cfg.beginPurchase) ? CollectingStatus.Unlocked : CollectingStatus.Locked;
				}
				Cfg_Item_JsonData activeItemConfig = GetItemConfig(itemReader, cfg.activeItem);
				Cfg_Item_JsonData consumeItemConfig = GetItemConfig(itemReader, cfg.resourceType2);
				string name = (activeItemConfig != null) ? activeItemConfig.itemName : string.Empty;
				string consumeIconPath = (consumeItemConfig != null) ? consumeItemConfig.icon2 : null;
				list.Add(new CardBackItem(cfg.id, name, cfg.cardBack, cfg.tips, cfg.resourceType, cfg.consume, cfg.resourceType2, cfg.consume2, consumeIconPath, cfg.activeItem, cfg.order, cfg.beginPurchase, status));
			}
			list.Sort(new Comparison<CollectingItem>(Sort));
			return list;
		}

		public static Cfg_Monument_JsonData GetTombstoneConfig(int monumentID)
		{
			Cfg_Monument_JsonData value = null;
			Cfg_Monument_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Monument_Json.json") as Cfg_Monument_JsonReader;
			if (reader == null)
			{
				return null;
			}
			if (!reader.DataInFile.TryGetValue(monumentID, out value))
			{
				return null;
			}
			return value;
		}

		private static List<CollectingItem> InitTombstone(Cfg_Item_JsonReader itemReader)
		{
			List<CollectingItem> list = null;
			Cfg_Monument_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Monument_Json.json") as Cfg_Monument_JsonReader;
			if (reader == null)
			{
				return list;
			}
			list = new List<CollectingItem>();
			List<int> ownedItemList = Singleton<ItemModel>.Ref().GetOwnedItemList(ItemType.Monument);
			foreach (Cfg_Monument_JsonData cfg in reader.DataInFile.Values)
			{
				if (!Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(cfg.beginDate) && !ownedItemList.Contains(cfg.id))
				{
					continue;
				}
				CollectingStatus status;
				if (cfg.defaultPossess == 1 || ownedItemList.Contains(cfg.id))
				{
					status = CollectingStatus.Activated;
				}
				else
				{
					// REVIVAL: shown locked; the original left out what is not for sale yet
					status = Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(cfg.beginPurchase) ? CollectingStatus.Unlocked : CollectingStatus.Locked;
				}
				Cfg_Item_JsonData activeItemConfig = GetItemConfig(itemReader, cfg.activeItem);
				Cfg_Item_JsonData consumeItemConfig = GetItemConfig(itemReader, cfg.resourceType2);
				string name = (activeItemConfig != null) ? activeItemConfig.itemName : string.Empty;
				string consumeIconPath = (consumeItemConfig != null) ? consumeItemConfig.icon2 : null;
				list.Add(new TombstoneItem(cfg.id, name, cfg.icon, cfg.tips, cfg.resourceType, cfg.consume, cfg.resourceType2, cfg.consume2, consumeIconPath, cfg.activeItem, cfg.order, cfg.beginPurchase, status));
			}
			list.Sort(new Comparison<CollectingItem>(Sort));
			return list;
		}

		public static bool ParseAvatar(string avatar, ref int avatarID, ref int avatarFrameID)
		{
			if (string.IsNullOrEmpty(avatar))
			{
				return false;
			}
			string[] array = avatar.Split(new char[1] { '_' });
			if (array == null || array.Length == 0)
			{
				return false;
			}
			int.TryParse(array[0], out avatarID);
			if (array.Length >= 2)
			{
				int.TryParse(array[1], out avatarFrameID);
			}
			return true;
		}

		public static string AvatarPath(int avatarItemID)
		{
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(avatarItemID);
			if (config == null)
			{
				return string.Empty;
			}
			if (config.GetItemType() == ItemType.Avatar)
			{
				Cfg_Portrait_JsonData portraitConfig = Cfg_Portrait_JsonReader.GetConfig(config.para1);
				if (portraitConfig == null)
				{
					return null;
				}
				return portraitConfig.Portrait;
			}
			return config.avatarIcon;
		}

		private static List<CollectingItem> InitPortrait(Cfg_Item_JsonReader itemReader)
		{
			List<CollectingItem> list = null;
			Cfg_Portrait_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Portrait_Json.json") as Cfg_Portrait_JsonReader;
			if (reader == null)
			{
				return list;
			}
			list = new List<CollectingItem>();
			List<int> ownedItemList = Singleton<ItemModel>.Ref().GetOwnedItemList(ItemType.Avatar);
			foreach (Cfg_Portrait_JsonData cfg in reader.DataInFile.Values)
			{
				if (!Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(cfg.beginDate) && !ownedItemList.Contains(cfg.id))
				{
					continue;
				}
				if (cfg.defaultPossess == 1 || ownedItemList.Contains(cfg.id))
				{
					Cfg_Item_JsonData activeItemConfig = GetItemConfig(itemReader, cfg.activeItem);
					// the original looks up resourceType here (not resourceType2 as the other tables do)
					Cfg_Item_JsonData consumeItemConfig = GetItemConfig(itemReader, cfg.resourceType);
					string name = (activeItemConfig != null) ? activeItemConfig.itemName : string.Empty;
					string consumeIconPath = (consumeItemConfig != null) ? consumeItemConfig.icon2 : null;
					list.Add(new AvatarItem(cfg.id, name, cfg.Portrait, cfg.tips, cfg.resourceType, cfg.consume, cfg.resourceType2, cfg.consume2, consumeIconPath, cfg.activeItem, cfg.order, cfg.beginPurchase, CollectingStatus.Activated));
				}
			}
			list.Sort(new Comparison<CollectingItem>(Sort));
			return list;
		}

		public static string AvatarFramePath(int avatarFrameItemID)
		{
			int id = 0;
			if (avatarFrameItemID >= 1)
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(avatarFrameItemID);
				id = (config != null) ? config.para1 : 0;
			}
			Cfg_PortraitFrame_JsonData portraitFrameConfig = Cfg_PortraitFrame_JsonReader.GetConfig(id);
			if (portraitFrameConfig == null)
			{
				return null;
			}
			return portraitFrameConfig.PortraitFrame;
		}

		private static List<CollectingItem> InitPortraitFrame(Cfg_Item_JsonReader itemReader)
		{
			List<CollectingItem> list = null;
			Cfg_PortraitFrame_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_PortraitFrame_Json.json") as Cfg_PortraitFrame_JsonReader;
			if (reader == null)
			{
				return list;
			}
			string avatarPath = AvatarPath(Singleton<PlayerModel>.Ref().BaseInfo.avatarID);
			list = new List<CollectingItem>();
			List<int> ownedItemList = Singleton<ItemModel>.Ref().GetOwnedItemList(ItemType.AvatarFrame);
			foreach (Cfg_PortraitFrame_JsonData cfg in reader.DataInFile.Values)
			{
				if (!Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(cfg.beginDate) && !ownedItemList.Contains(cfg.id))
				{
					continue;
				}
				CollectingStatus status;
				if (cfg.defaultPossess == 1 || ownedItemList.Contains(cfg.id))
				{
					status = CollectingStatus.Activated;
				}
				else
				{
					// REVIVAL: shown locked; the original left out what is not for sale yet
					status = Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(cfg.beginPurchase) ? CollectingStatus.Unlocked : CollectingStatus.Locked;
				}
				Cfg_Item_JsonData activeItemConfig = GetItemConfig(itemReader, cfg.activeItem);
				Cfg_Item_JsonData consumeItemConfig = GetItemConfig(itemReader, cfg.resourceType2);
				string name = (activeItemConfig != null) ? activeItemConfig.itemName : string.Empty;
				string consumeIconPath = (consumeItemConfig != null) ? consumeItemConfig.icon2 : null;
				list.Add(new AvatarFrameItem(cfg.id, name, cfg.PortraitFrame, avatarPath, cfg.tips, cfg.resourceType, cfg.consume, cfg.resourceType2, cfg.consume2, consumeIconPath, cfg.activeItem, cfg.order, cfg.beginPurchase, status));
			}
			list.Sort(new Comparison<CollectingItem>(Sort));
			return list;
		}

		public int GetCardBackRedPointNum()
		{
			int newAddItemNum = Singleton<ItemModel>.Ref().GetNewAddItemNum(ItemType.CardBack);
			return Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.CardBg) + newAddItemNum;
		}

		public int GetEmojiRedPointNum()
		{
			int newAddItemNum = Singleton<ItemModel>.Ref().GetNewAddItemNum(ItemType.Emotion);
			return Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.Face) + newAddItemNum;
		}

		public int GetMonumentRedPointNum()
		{
			int newAddItemNum = Singleton<ItemModel>.Ref().GetNewAddItemNum(ItemType.Monument);
			return Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.Monument) + newAddItemNum;
		}

		public int GetAvatarRedPointCount()
		{
			int newAddItemNum = Singleton<ItemModel>.Ref().GetNewAddItemNum(ItemType.Avatar);
			return Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.Avatar) + newAddItemNum;
		}

		public int GetAvatarFrameRedPoint()
		{
			int newAddItemNum = Singleton<ItemModel>.Ref().GetNewAddItemNum(ItemType.AvatarFrame);
			return Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.AvatarFrame) + newAddItemNum;
		}

		public int GetItemType(RedPosType redPointType)
		{
			switch (redPointType)
			{
			case RedPosType.Avatar:
				return 17;
			case RedPosType.AvatarFrame:
				return 18;
			case RedPosType.Face:
				return 10;
			case RedPosType.CardBg:
				return 14;
			case RedPosType.Monument:
				return 15;
			default:
				return 1;
			}
		}
	}
}

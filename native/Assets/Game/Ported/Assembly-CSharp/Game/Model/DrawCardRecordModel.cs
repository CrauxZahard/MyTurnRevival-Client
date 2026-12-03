// Ported from the 2.1 arm64 build (Game.Model.DrawCardRecordModel, incl. DrawCardRecordItem / DrawCardRecordTypeList).
// All methods ported. Revival: none needed.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Model
{
	public class DrawCardRecordModel : BaseModel
	{
		public class DrawCardRecordItem
		{
			public int ItemId;

			public ItemType ItemType;

			public int ItemNum;

			public string TypeIcon;

			public string RarityIcon;

			public long Time;

			public bool IsUp;

			public bool IsNew;

			private string _nameKey = string.Empty;

			public string Name
			{
				get
				{
					return LanguageMgr.Language(_nameKey);
				}
			}

			public DrawCardRecordItem(DrawCardRecord record)
			{
				if (record == null)
				{
					return;
				}
				if (record.CardItem != null)
				{
					ItemId = record.CardItem.Itemid;
					ItemNum = record.CardItem.Itemnum;
				}
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(ItemId);
				if (config != null)
				{
					ItemType = config.GetItemType();
					if (ItemType == ItemType.Equip || ItemType == ItemType.Hero)
					{
						CardModel.BaseCard card = Singleton<CardModel>.Ref().GetBaseCardByItemID(ItemId);
						if (card != null)
						{
							if (card.ty == CardModel.CardItemType.EquipCard)
							{
								TypeIcon = LoadConfigMgr.GetResourceCode("UI_Common_IconGear");
								_nameKey = ((CardModel.EquipCard)card).cfgItem.itemName_language;
							}
							else if (card.ty == CardModel.CardItemType.HeroCard)
							{
								TypeIcon = ((CardModel.HeroCard)card).cfg.career_icon;
								_nameKey = ((CardModel.HeroCard)card).cfg.hero_name_language;
							}
							RarityIcon = LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[Math.Max(1, card.rare) - 1]);
						}
					}
					else
					{
						// Talent stones: para1 is the hero card id.
						CardModel.BaseCard card = Singleton<CardModel>.Ref().GetBaseCard(config.para1);
						if (card != null && card.ty == CardModel.CardItemType.HeroCard && card is CardModel.HeroCard heroCard)
						{
							_nameKey = heroCard.cfg.hero_name_language;
							TypeIcon = heroCard.cfg.career_icon;
							RarityIcon = LoadConfigMgr.GetResourceCode(Constant.TalentStoneRarityIcon[Math.Max(1, card.rare) - 1]);
						}
					}
				}
				Time = record.DrawTime;
				IsUp = record.IsUp;
				IsNew = record.IsNew;
			}
		}

		public class DrawCardRecordTypeList
		{
			public int CardPoolType;

			public int PageIndex = -1;

			public int Count;

			public List<DrawCardRecordItem> DrawCardRecordList = new List<DrawCardRecordItem>();
		}

		private DrawCardRecordTypeList _drawCardRecordTypeList;

		public int PageIndex;

		public int Count
		{
			get
			{
				if (_drawCardRecordTypeList == null)
				{
					return 0;
				}
				return _drawCardRecordTypeList.DrawCardRecordList.Count;
			}
		}

		public int Total
		{
			get
			{
				if (_drawCardRecordTypeList == null)
				{
					return 0;
				}
				return _drawCardRecordTypeList.Count;
			}
		}

		public bool HasMoreData
		{
			get
			{
				if (_drawCardRecordTypeList == null || _drawCardRecordTypeList.DrawCardRecordList == null)
				{
					return false;
				}
				return _drawCardRecordTypeList.DrawCardRecordList.Count < _drawCardRecordTypeList.Count;
			}
		}

		public DrawCardRecordModel()
		{
			_drawCardRecordTypeList = new DrawCardRecordTypeList();
		}

		public DrawCardRecordItem Get(int index)
		{
			if (_drawCardRecordTypeList != null && _drawCardRecordTypeList.DrawCardRecordList != null && index < _drawCardRecordTypeList.DrawCardRecordList.Count)
			{
				return _drawCardRecordTypeList.DrawCardRecordList[index];
			}
			return null;
		}

		public void Clear()
		{
			_drawCardRecordTypeList.PageIndex = -1;
			_drawCardRecordTypeList.DrawCardRecordList.Clear();
			PageIndex = -1;
		}

		public void Parse(int cardPoolType, int pageIndex, int count, RepeatedField<DrawCardRecord> records)
		{
			if (_drawCardRecordTypeList.CardPoolType != cardPoolType)
			{
				_drawCardRecordTypeList.DrawCardRecordList.Clear();
				_drawCardRecordTypeList.CardPoolType = cardPoolType;
				_drawCardRecordTypeList.PageIndex = -1;
				PageIndex = -1;
			}
			PageIndex = pageIndex;
			_drawCardRecordTypeList.Count = count;
			if (records != null && _drawCardRecordTypeList.PageIndex < pageIndex)
			{
				_drawCardRecordTypeList.PageIndex = pageIndex;
				records.ForEach(delegate(DrawCardRecord record)
				{
					_drawCardRecordTypeList.DrawCardRecordList.Add(Parse(record));
				});
			}
		}

		private static DrawCardRecordItem Parse(DrawCardRecord record)
		{
			return new DrawCardRecordItem(record);
		}
	}
}

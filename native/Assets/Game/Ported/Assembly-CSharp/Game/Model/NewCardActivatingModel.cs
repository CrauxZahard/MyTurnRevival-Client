// Ported from the 2.1 arm64 build (Game.Model.NewCardActivatingModel incl. NewCardItem, HeroItem, SkinItem). All methods ported.
using Game.Config;
using Game.Manager;
using Tools;

namespace Game.Model
{
	public class NewCardActivatingModel
	{
		public class NewCardItem
		{
			public int ID;

			public int ItemID;

			public ItemType ItemType;

			public Constant.CardRarity Rarity;

			public string Name;

			public string Description;

			public NewCardItem()
			{
			}

			public NewCardItem(Cfg_Item_JsonData cfg)
			{
				ID = cfg.itemId;
				ItemID = cfg.itemId;
				ItemType = cfg.GetItemType();
				Name = cfg.itemName;
				Description = cfg.itemDesc;
			}

			public NewCardItem(int id, int itemId, string name)
			{
				ID = id;
				ItemID = itemId;
				Name = name;
				ItemType = ItemType.Equip;
				Cfg_Equip_JsonData value = null;
				Cfg_Equip_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Equip_Json.json") as Cfg_Equip_JsonReader;
				reader.DataInFile.TryGetValue(id, out value);
				if (value != null)
				{
					Description = value.story;
					Rarity = (Constant.CardRarity)value.rare;
				}
			}
		}

		public class HeroItem : NewCardItem
		{
			public int HeroType;

			public string CampIconPath;

			public string ImagePath;

			public string VoicePath;

			public HeroItem(int id, int itemId)
			{
				Cfg_Hero_JsonData heroCfg = Cfg_Hero_JsonReader.GetConfig(id);
				string heroName = null;
				int rare = 1;
				int heroType = 1;
				if (heroCfg != null)
				{
					heroName = heroCfg.hero_name;
					rare = heroCfg.rare;
					heroType = heroCfg.heroType;
				}
				Cfg_HeroSkin_JsonData skinCfg = Cfg_HeroSkin_JsonReader.GetConfig(id * 10);
				string unlockWords = null;
				string imagePath = null;
				string campIconPath = null;
				string unlockVoice = null;
				if (skinCfg != null)
				{
					unlockWords = skinCfg.unlockWords;
					imagePath = skinCfg.newProtrait;
					campIconPath = skinCfg.newCampBg;
					unlockVoice = skinCfg.unlockVoice;
				}
				ID = id;
				ItemID = itemId;
				Name = heroName;
				Description = unlockWords;
				HeroType = heroType;
				CampIconPath = campIconPath;
				ImagePath = imagePath;
				ItemType = ItemType.Hero;
				Rarity = (Constant.CardRarity)rare;
				VoicePath = unlockVoice;
			}
		}

		public class SkinItem : HeroItem
		{
			public int HeroID;

			public string HeroName;

			public string AvatarIconPath;

			public string AvatarFramePath;

			public SkinItem(int id, int itemId)
				: base(id, itemId)
			{
				Cfg_HeroSkin_JsonData skinCfg = Cfg_HeroSkin_JsonReader.GetConfig(id);
				int heroId = (skinCfg != null) ? skinCfg.heroId : (id / 10);
				Cfg_Hero_JsonData heroCfg = Cfg_Hero_JsonReader.GetConfig(heroId);
				string heroName = null;
				int heroType = 1;
				if (heroCfg != null)
				{
					heroType = heroCfg.heroType;
					heroName = heroCfg.hero_name;
				}
				ID = id;
				ItemID = itemId;
				ItemType = ItemType.Skin;
				if (skinCfg != null)
				{
					Name = skinCfg.skinName;
					Rarity = (Constant.CardRarity)skinCfg.profile;
					Description = skinCfg.newWords;
				}
				else
				{
					Rarity = Constant.CardRarity.Copper;
					Name = null;
					Description = null;
				}
				HeroID = heroId;
				HeroType = heroType;
				HeroName = heroName;
				if (skinCfg != null)
				{
					CampIconPath = skinCfg.newCampBg;
					ImagePath = skinCfg.newProtrait;
					VoicePath = skinCfg.newVoice;
				}
				else
				{
					CampIconPath = null;
					ImagePath = null;
					VoicePath = null;
				}
			}

			public SkinItem(int id, int itemId, string avatarIconPath)
				: this(id, itemId)
			{
				Cfg_PortraitFrame_JsonData frameCfg = Cfg_PortraitFrame_JsonReader.GetConfig(0);
				AvatarIconPath = avatarIconPath;
				AvatarFramePath = (frameCfg != null) ? frameCfg.PortraitFrame : null;
			}
		}

		public static NewCardItem CreateCardItem(CardModel.ItemCard itemCard)
		{
			if (itemCard == null)
			{
				return null;
			}
			int id = itemCard.id;
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(id);
			if (config == null)
			{
				return null;
			}
			switch (config.GetItemType())
			{
			case ItemType.Hero:
				return new HeroItem(config.para1, id);
			case ItemType.Equip:
				return new NewCardItem(config.para1, id, config.itemName);
			case ItemType.Battle:
				return new NewCardItem(config);
			case ItemType.Skin:
				return new SkinItem(config.para1, id, config.avatarIcon);
			default:
				return null;
			}
		}
	}
}

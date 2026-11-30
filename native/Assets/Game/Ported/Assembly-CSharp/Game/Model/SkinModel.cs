// Ported from the 2.1 arm64 build (Game.Model.SkinModel incl. SkinItem, Skin, <>c__DisplayClass10_0). All methods ported.
// Revival: Skin.ctor starts unowned skins Locked instead of Hide (docs/CLIENT_PATCHES.md).
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Game.Config;
using Game.Manager;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Model
{
	public class SkinModel : BaseModel
	{
		public class SkinItem : CollectingModel.CollectingItem
		{
			public int HeroID;

			public int Rarity;

			public SkinItem(int id, string name, string iconPath, int heroID, int rarity, string tips, int consumeID1, int consumeNum1, int consumeID2, int consumeNum2, string consumeIconPath, int activeItemID, int order, long unlockTime, CollectingStatus status)
				: base(id, name, iconPath, tips, consumeID1, consumeNum1, consumeID2, consumeNum2, consumeIconPath, activeItemID, order, unlockTime, status)
			{
				HeroID = heroID;
				Rarity = rarity;
			}
		}

		public class Skin
		{
			public int id;

			public CollectingStatus status;

			public Cfg_HeroSkin_JsonData cfg;

			public Skin(int pID, Cfg_HeroSkin_JsonData pCfg)
			{
				id = pID;
				// REVIVAL: unowned skins start Locked (4, shown but not equippable) instead of Hide (5); see
				// docs/CLIENT_PATCHES.md "Game.Model.SkinModel.Skin.ctor".
				status = CollectingStatus.Locked;
				cfg = pCfg;
			}
		}

		public static int GetCfgSkinID(int skinID, int heroID)
		{
			if (skinID == 0)
			{
				return heroID * 10;
			}
			return skinID;
		}

		public static string MatchXBySkinIndex(string input, int skinID)
		{
			Cfg_HeroSkin_JsonData cfg = FindSkinCfgData(skinID, 0);
			if (cfg == null)
			{
				return input;
			}
			int skillIndex2 = cfg.skillIndex2;
			Regex regex = new Regex("(_X\\d+)");
			if (!regex.Match(input).Success)
			{
				return input;
			}
			string result = regex.Replace(input, string.Format("_X{0}", skillIndex2));
			Debug.Log("MatchXBySkinIndex " + input + "=>" + result);
			return result;
		}

		public static string MatchFxBySkinIndex(string input, int skinID)
		{
			Cfg_HeroSkin_JsonData cfg = FindSkinCfgData(skinID, 0);
			if (cfg == null)
			{
				return input;
			}
			int skillIndex1 = cfg.skillIndex1;
			Regex regex = new Regex("(Char_H\\d+_S)\\d+");
			Match match = regex.Match(input);
			if (!match.Success)
			{
				return input;
			}
			string result = regex.Replace(input, string.Format("{0}{1}", match.Groups[1].Value, skillIndex1));
			Debug.Log("MatchFxBySkinIndex " + input + "=>" + result);
			return result;
		}

		public static string MatchFxBySpecialStateFlag(string input, int specialStateFlag = -1)
		{
			if (specialStateFlag < 0)
			{
				return input;
			}
			Regex regex = new Regex("(Char_H\\d+_S\\d+_X\\d+_)");
			Match match = regex.Match(input);
			if (!match.Success)
			{
				return input;
			}
			string result = regex.Replace(input, string.Format("{0}T{1}_", match.Groups[1].Value, specialStateFlag + 1));
			Debug.Log("MatchFxBySpecialStateFlag " + input + "=>" + result);
			return result;
		}

		public static string FindSkinForCfg(int skinID, List<string> resList, int specialStateFlag = -1)
		{
			if (resList == null || resList.Count == 0)
			{
				return string.Empty;
			}
			string text = MatchFxBySpecialStateFlag(resList[0], specialStateFlag);
			if (skinID == 0 || resList.Count == 1)
			{
				return text;
			}
			Cfg_HeroSkin_JsonData cfg = FindSkinCfgData(skinID, 0);
			if (resList.Count > cfg.skillIndex && !string.IsNullOrEmpty(resList[cfg.skillIndex]))
			{
				return MatchFxBySpecialStateFlag(resList[cfg.skillIndex], specialStateFlag);
			}
			return MatchXBySkinIndex(MatchFxBySkinIndex(text, skinID), skinID);
		}

		public static Cfg_HeroSkin_JsonData FindSkinCfgData(int skinID, int heroID)
		{
			Cfg_HeroSkin_JsonData value = null;
			Cfg_HeroSkin_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroSkin_Json.json") as Cfg_HeroSkin_JsonReader;
			int key = GetCfgSkinID(skinID, heroID);
			reader.DataInFile.TryGetValue(key, out value);
			return value;
		}

		public static bool OwnSkin(int skinID)
		{
			Cfg_HeroSkin_JsonData cfg = FindSkinCfgData(skinID, 0);
			if (cfg == null)
			{
				return false;
			}
			CardModel.HeroCard heroCard = Singleton<CardModel>.Ref().GetBaseCard(cfg.heroId) as CardModel.HeroCard;
			if (heroCard == null)
			{
				return false;
			}
			return heroCard.OwnSkin(skinID);
		}

		public static SkinItem Format(Skin skin)
		{
			if (skin == null)
			{
				return null;
			}
			Cfg_HeroSkin_JsonData cfg = skin.cfg;
			if (cfg == null)
			{
				return null;
			}
			Cfg_Item_JsonData consumeItem = Cfg_Item_JsonReader.GetConfig(cfg.resourceType2);
			CollectingStatus status = CollectingModel.CheckStatus(skin.status, cfg.beginDate, cfg.beginPurchase);
			return new SkinItem(cfg.id, cfg.skinName, cfg.skinProtrait, cfg.heroId, cfg.profile, cfg.tips, cfg.resourceType, cfg.consume, cfg.resourceType2, cfg.consume2, (consumeItem != null) ? consumeItem.icon2 : null, cfg.itemId, cfg.order, cfg.beginPurchase, status);
		}

		public static bool IsAllSkinItem(List<ItemRecord> items)
		{
			Cfg_Item_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			return items.FindAll(delegate(ItemRecord c)
			{
				Cfg_Item_JsonData value = null;
				if (reader.DataInFile.TryGetValue(c.ItemId, out value) && value != null)
				{
					return value.itemType == (int)ItemType.Skin;
				}
				return false;
			}).Count == items.Count;
		}
	}
}

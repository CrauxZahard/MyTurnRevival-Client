// Ported from the 2.1 arm64 build (Game.UI.Logic.UICommonTalentStoneItem). All methods ported.
using System;
using Game.Config;
using Game.Manager;
using Game.Model;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICommonTalentStoneItem : RecycleAsset
	{
		public Image HeroType;

		public TextMeshProUGUI NameTxt;

		public Image HeroIcon;

		public Image RarityIcon;

		public TextMeshProUGUI Num;

		private const string TALENT_STONE_FRAME_ICON_FORMAT = "UI_Lobby_Basic_TalentStone_Frame";

		private const string TALENT_STONE_FRAME_ICON_FORMAT_BIG = "UI_Lobby_Basic_TalentStone_FrameBig";

		private Cfg_Item_JsonData _itemCfg;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public override void OnReset()
		{
			base.OnReset();
			_itemCfg = null;
			if (NameTxt != null)
			{
				NameTxt.text = string.Empty;
			}
			if (Num != null)
			{
				Num.text = string.Empty;
			}
		}

		public void Init(int itemID, int num, bool big = false)
		{
			_itemCfg = Cfg_Item_JsonReader.GetConfig(itemID);
			if (_itemCfg == null)
			{
				return;
			}
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(_itemCfg.para1);
			if (baseCard == null)
			{
				return;
			}
			CardModel.HeroCard heroCard = baseCard as CardModel.HeroCard;
			string name = string.Empty;
			if (heroCard != null && heroCard.cfg != null)
			{
				name = heroCard.cfg.hero_name;
			}
			Cfg_HeroSkin_JsonData skinCfg = Cfg_HeroSkin_JsonReader.GetConfig(SkinModel.GetCfgSkinID(0, baseCard.id));
			string heroIconPath = big ? (skinCfg != null ? skinCfg.uiem : null) : (skinCfg != null ? skinCfg.battleSettlementIcon : null);
			InitUI(baseCard.colorTy, name, heroCard.rare, heroIconPath, num, big);
		}

		private void InitUI(int heroType, string name, int rarity, string heroIconPath, int num, bool big = false)
		{
			if (HeroType != null)
			{
				HeroType.sprite = UITools.LoadObject<Sprite>(string.Format(LoadConfigMgr.GetResourceCode(big ? "UI_Lobby_Basic_TalentStone_FrameBig" : "UI_Lobby_Basic_TalentStone_Frame"), heroType));
			}
			if (NameTxt != null)
			{
				NameTxt.text = name;
			}
			if (HeroIcon != null)
			{
				HeroIcon.sprite = UITools.LoadObject<Sprite>(heroIconPath);
			}
			RarityIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.TalentStoneRarityIcon[Math.Max(1, rarity) - 1]));
			Num.text = num.ToString();
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UxShareManager incl. .cctor and <>c__DisplayClass32_0<T>). All methods ported.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UxShareManager
	{
		public const string ItemIcon = "ItemIcon";

		public const string ItemIconBig = "ItemIconBig";

		public const string Avatar = "Avatar";

		public const string PlayerName = "PlayerName";

		public const string SkillIcon = "SkillIcon";

		public const string RedPointStatic = "RedPointStatic";

		public const string RedPointUI = "RedPointUI";

		public const string HeroVoice = "HeroVoice";

		public const string CommonAward = "CommonAward";

		public const string CommonCardItem = "CommonCardItem";

		public const string CommonCardDetail = "CommonCardDetail";

		public const string CommonAwardItem = "CommonAwardItem";

		public const string PeakCardItem = "PeakCardItem";

		public const string CommonTouchEffect = "CommonTouchEffect";

		public const string MomentReplyItem = "MomentReplyItem";

		public const string CommonCardSimple = "CommonCardSimple";

		public const string CommonEquipItem = "CommonEquipItem";

		public const string EmotionItem = "UILobbyEmotionItem";

		public const string CardSkillItem = "UICardSkillItem";

		public const string CardTipItem = "UICardTipItem";

		public const string CommonHeroSkinAwardItem = "UICommonHeroSkinAwardItem";

		public const string CommonCardAwardItem = "UICommonCardAwardItem";

		public const string DrawCardUpItem = "UIDrawCardUpItem";

		public const string CommonTalentStoneItem = "UICommonTalentStoneItem";

		public const string CommonTalentStoneItemBig = "UICommonTalentStoneItemBig";

		public const string CommonTalentStoneAwardItem = "UICommonTalentStoneAwardItem";

		public const string CommonTalentStoneIconItem = "UICommonTalentStoneIconItem";

		private static Dictionary<string, string> ShareUITable = new Dictionary<string, string>
		{
			{ "ItemIcon", "UI_Share_ItemIcon_Prefab" },
			{ "ItemIconBig", "Ux_Share_ItemIconBig_Prefab" },
			{ "Avatar", "UI_Common_Avatar_Prefab" },
			{ "SkillIcon", "UI_Common_SkillIcon_Prefab" },
			{ "RedPointStatic", "UI_Lobby_Base_RedPointStatic_Prefab" },
			{ "CommonAward", "Ux_Share_CommonAward_Prefab" },
			{ "CommonCardItem", "UI_Common_CommonCardItem_Prefab" },
			{ "CommonCardDetail", "UI_Common_CardDetail_Prefab" },
			{ "CommonCardSimple", "UI_Common_CommonCardSimple_Prefab" },
			{ "CommonAwardItem", "UI_Lobby_CommonAwardItem_Prefab" },
			{ "CommonEquipItem", "UI_Common_EquipItem_Prefab" },
			{ "PeakCardItem", "UI_Lobby_Peak_CardItem_Prefab" },
			{ "CommonTouchEffect", "UI_Common_Fx_Click_Prefab" },
			{ "MomentReplyItem", "UI_Lobby_FriendGroup_Moment_ReplyItem" },
			{ "UILobbyEmotionItem", "UI_Common_EmotionItem_Prefab" },
			{ "UICardSkillItem", "UI_Lobby_CardInfo_Item" },
			{ "UICardTipItem", "UI_Common_Card_Tip_Item" },
			{ "UICommonHeroSkinAwardItem", "UI_Lobby_Basc_HeroSkinAwardItem_Prefab" },
			{ "UICommonCardAwardItem", "UI_Lobby_CardDetailAward_Prefab" },
			{ "UIDrawCardUpItem", "UI_Lobby_Draw_UpItem" },
			{ "UICommonTalentStoneItem", "UI_Lobby_Basic_TalentStone_Prefab" },
			{ "UICommonTalentStoneItemBig", "UI_Lobby_Basic_TalentStoneBig_Prefab" },
			{ "UICommonTalentStoneAwardItem", "UI_Lobby_Basic_TalentStone_Award_Prefab" },
			{ "UICommonTalentStoneIconItem", "UI_Lobby_Basic_TalentItemIcon_Prefab" },
			{ "PlayerName", "UI_Common_PlayerName_Prefab" },
			{ "HeroVoice", "UI_Lobby_Basic_HeroVoice" },
			{ "RedPointUI", "UI_Lobby_Base_RedPoint_Prefab" }
		};

		private static Dictionary<string, int> DontDestoryShare = new Dictionary<string, int>
		{
			{
				"Assets/HotRes/UI/UI_Common/UI_Common_TouchEffect/UI_Common_Fx_Click_Prefab.prefab".ToLower(),
				2
			}
		};

		public static int IsJudgeDestoryShareUI(string Name)
		{
			int value = 0;
			DontDestoryShare.TryGetValue(Name, out value);
			return value;
		}

		public static T CreateShareUI<T>(string Name, Transform parent = null) where T : MonoBehaviour
		{
			return CreateShareUI<T>(Name, false, parent);
		}

		public static T CreateShareUI<T>(string Name, bool isPreLoad, Transform parent = null) where T : MonoBehaviour
		{
			string value = null;
			if (ShareUITable.TryGetValue(Name, out value))
			{
				string resourceCode = LoadConfigMgr.GetResourceCode(value);
				RecycleAsset recycleAsset = AssetBundleManager.Instance.LoadPrefab<RecycleAsset>(resourceCode, isPreLoad);
				if (recycleAsset == null)
				{
					Debug.LogWarningFormat("CreateShareUI Failed! {0} is not exist.", resourceCode);
					return null;
				}
				T component = recycleAsset.GetComponent<T>();
				if (component == null)
				{
					UnityEngine.Object.Destroy(recycleAsset);
				}
				else if (parent != null)
				{
					component.transform.SetParent(parent, false);
					component.transform.localPosition = Vector3.zero;
					component.transform.localScale = Vector3.one;
				}
				return component;
			}
			Debug.LogWarningFormat("CreateShareUI Failed! {0} is not a share UI.", Name);
			return null;
		}

		public static void CreateShareUIAsync<T>(string Name, Transform parent, Action<T> callback) where T : MonoBehaviour
		{
			string value = null;
			if (ShareUITable.TryGetValue(Name, out value))
			{
				string resourceCode = LoadConfigMgr.GetResourceCode(value);
				// The binary calls the 3-argument LoadPrefabAsync<RecycleAsset>(name, false, callback); the public 2-argument
				// overload does exactly that.
				AssetBundleManager.Instance.LoadPrefabAsync(resourceCode, delegate(RecycleAsset asset)
				{
					T component = asset.GetComponent<T>();
					if (component == null)
					{
						UnityEngine.Object.Destroy(asset);
					}
					if (parent != null)
					{
						component.transform.SetParent(parent, false);
						component.transform.localPosition = Vector3.zero;
					}
					if (callback != null)
					{
						callback(component);
					}
				});
			}
			else
			{
				Debug.LogWarningFormat("CreateShareUI Failed! {0} is not a share UI.", Name);
			}
		}

		public static GameObject CreateAward(int itemID, int num, Transform parent = null, bool isCanSelect = false, bool isSmall = false, bool defaulSkin = false)
		{
			Cfg_Item_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader).DataInFile.TryGetValue(itemID, out value);
			ItemType itemType = value.GetItemType();
			switch (itemType)
			{
			case ItemType.Coin:
			case ItemType.ActiveTask:
			case ItemType.Avatar:
			case ItemType.AvatarFrame:
			case ItemType.TargetedCard:
			case ItemType.BlindBox:
			case ItemType.MiniDrawBox:
			case ItemType.ItemPack:
			case ItemType.Map: // REVIVAL
			{
				CommonAwardItem commonAwardItem4 = CreateShareUI<CommonAwardItem>("CommonAwardItem", parent);
				commonAwardItem4.Init(itemID, num);
				return commonAwardItem4.gameObject;
			}
			case ItemType.Battle:
			{
				CardModel.CardDetail cardDetail2 = Singleton<CardModel>.Ref().CreateSingleCardDetail(itemID, 0, 0, 0, 1);
				CommonHeroAndEquipAward commonHeroAndEquipAward2 = CreateShareUI<CommonHeroAndEquipAward>("UICommonCardAwardItem", parent);
				commonHeroAndEquipAward2.Init(cardDetail2, false, false);
				commonHeroAndEquipAward2.ShowHearAndEquipData(itemID, num);
				commonHeroAndEquipAward2.SetItemNumBgTransPos(new Vector3(0f, -310f, 0f));
				return commonHeroAndEquipAward2.gameObject;
			}
			case ItemType.Skin:
			{
				CommonSkinAward commonSkinAward = CreateShareUI<CommonSkinAward>("UICommonHeroSkinAwardItem", parent);
				commonSkinAward.InitSkin(itemID, num);
				commonSkinAward.ShowSkinData(itemID, isCanSelect);
				return commonSkinAward.gameObject;
			}
			case ItemType.Emotion:
			{
				CommonAwardItem commonAwardItem3 = CreateShareUI<CommonAwardItem>("CommonAwardItem", parent);
				commonAwardItem3.InitEmotion(value.para1, ItemType.Emotion, value.itemName);
				return commonAwardItem3.gameObject;
			}
			case ItemType.TalentStone:
			{
				UICommonTalentStoneAward uICommonTalentStoneAward = CreateShareUI<UICommonTalentStoneAward>("UICommonTalentStoneAwardItem", parent);
				uICommonTalentStoneAward.Init(itemID, num);
				return uICommonTalentStoneAward.gameObject;
			}
			case ItemType.CardBack:
			{
				CommonAwardItem commonAwardItem2 = CreateShareUI<CommonAwardItem>("CommonAwardItem", parent);
				commonAwardItem2.InitCardBack(value.para1, ItemType.CardBack, value.itemName);
				return commonAwardItem2.gameObject;
			}
			case ItemType.Monument:
			{
				CommonAwardItem commonAwardItem = CreateShareUI<CommonAwardItem>("CommonAwardItem", parent);
				commonAwardItem.InitMonument(value.para1, ItemType.Monument, value.itemName);
				return commonAwardItem.gameObject;
			}
			case ItemType.FlashCard:
			{
				Cfg_FlashCard_JsonData config = Cfg_FlashCard_JsonReader.GetConfig(value.para1);
				int id = ((config != null) ? config.cardId : 0);
				CommonCardItem commonCardItem2 = CreateShareUI<CommonCardItem>("CommonCardItem", parent);
				commonCardItem2.Init(id, -1, -1, itemID, -1);
				commonCardItem2.HideRarity();
				commonCardItem2.SetTypeName(ItemType.FlashCard);
				commonCardItem2.SetItemName(value.itemName);
				commonCardItem2.SetBackground();
				commonCardItem2.SetTalentActive(false);
				commonCardItem2.HideStar();
				return commonCardItem2.gameObject;
			}
			default:
			{
				if (isSmall)
				{
					CommonCardItem commonCardItem = CreateShareUI<CommonCardItem>("CommonCardItem", parent);
					commonCardItem.Init(itemID, -1, -1, -1, -1);
					commonCardItem.ShowProgress(false);
					commonCardItem.HideProgressLevelUpIcon(true);
					commonCardItem.ShowHearAndEquipData(itemID, num);
					commonCardItem.SetTalentActive(false);
					return commonCardItem.gameObject;
				}
				int para = value.para1;
				int skinID = 0;
				if (itemType == ItemType.Hero && defaulSkin)
				{
					skinID = SkinModel.GetCfgSkinID(0, value.para1);
				}
				CardModel.CardDetail cardDetail = Singleton<CardModel>.Ref().CreateSingleCardDetail(para, skinID, 0, 0, 1);
				CommonHeroAndEquipAward commonHeroAndEquipAward = CreateShareUI<CommonHeroAndEquipAward>("UICommonCardAwardItem", parent);
				commonHeroAndEquipAward.Init(cardDetail, false, false);
				commonHeroAndEquipAward.ShowHearAndEquipData(itemID, num);
				commonHeroAndEquipAward.ShowProgress(value.para1);
				return commonHeroAndEquipAward.gameObject;
			}
			}
		}
	}
}

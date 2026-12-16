// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonAwardItem). All methods ported.
using System;
using Game.Config;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonAwardItem : RecycleAsset
	{
		public RectTransform ImgIconRect;

		public Image ImgIcon;

		public Text TextNum;

		public Text TextName;

		public Button Button;

		public GameObject AvatarObj;

		public Image ImgAvatar;

		public Image ImgFrame;

		[HideInInspector]
		public int SelectId;

		private const string DEFAULT_AVATAR_FRAMEPATH = "UI_Lobby_Basic_Avatar_Frame";

		private Cfg_Item_JsonData itemJsonData;

		private Action<CommonAwardItem> _clickAction;

		private Action<CommonAwardItem> _longClickAction;

		private Action<CommonAwardItem> _longClickCancelAction;

		private bool _isLongClick;

		public int ExtraData { get; set; }

		public int AwardSelectId { get; set; }

		public bool NotCanSelected { get; set; }

		public override void OnReset()
		{
			base.OnReset();
			AwardSelectId = 0;
			_longClickAction = null;
			_longClickCancelAction = null;
			_isLongClick = false;
			_clickAction = null;
			SetGameObjectActive(AvatarObj, false);
		}

		public void InitSkin(int id, int num)
		{
			SelectId = id;
			TextNum.text = string.Format("x{0}", num);
			Cfg_HeroSkin_JsonData itemCfg = GetItemCfg(id);
			if (itemCfg != null)
			{
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(itemCfg.uiem);
				if (sprite != null)
				{
					ImgIcon.sprite = sprite;
					ImgIcon.SetNativeSize();
				}
			}
		}

		public void InitEmotion(int id, ItemType type, string itemName)
		{
			Cfg_Emotion_JsonData value = null;
			SelectId = id;
			TextNum.text = GetItemTypeName(type);
			TextName.text = itemName;
			Cfg_Emotion_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Emotion_Json.json") as Cfg_Emotion_JsonReader;
			if (reader.DataInFile.TryGetValue(id, out value))
			{
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(value.image);
				if (sprite != null)
				{
					ImgIcon.sprite = sprite;
					ImgIcon.SetNativeSize();
				}
			}
		}

		public void InitCardBack(int id, ItemType type, string itemName)
		{
			Cfg_CardBack_JsonData value = null;
			SelectId = id;
			TextNum.text = GetItemTypeName(type);
			TextName.text = itemName;
			Cfg_CardBack_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_CardBack_Json.json") as Cfg_CardBack_JsonReader;
			if (reader.DataInFile.TryGetValue(id, out value))
			{
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(value.cardBack);
				if (sprite != null)
				{
					ImgIcon.sprite = sprite;
					ImgIcon.SetNativeSize();
					ImgIcon.transform.localScale = Vector3.one * 0.4f;
				}
			}
		}

		public void InitMonument(int id, ItemType type, string itemName)
		{
			Cfg_Monument_JsonData value = null;
			SelectId = id;
			TextNum.text = GetItemTypeName(type);
			TextName.text = itemName;
			Cfg_Monument_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Monument_Json.json") as Cfg_Monument_JsonReader;
			if (reader.DataInFile.TryGetValue(id, out value))
			{
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(value.icon);
				if (sprite != null)
				{
					ImgIcon.sprite = sprite;
					ImgIcon.SetNativeSize();
				}
			}
		}

		public void Init(int id, int num)
		{
			SelectId = id;
			TextNum.text = string.Format("x{0}", num);
			TextName.text = string.Empty;
			Cfg_Item_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			if (!reader.DataInFile.TryGetValue(id, out itemJsonData))
			{
				Debug.LogWarningFormat("ItemIcon.Init Failed! {0} is not exist in item table.", id);
				return;
			}
			string itemTypeName = GetItemTypeName(itemJsonData.GetItemType());
			if (!string.IsNullOrEmpty(itemTypeName))
			{
				TextNum.text = itemTypeName;
				TextName.text = itemJsonData.itemName;
			}
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(itemJsonData.icon);
			if (!(sprite != null))
			{
				return;
			}
			ItemType itemType = itemJsonData.GetItemType();
			if (itemType == ItemType.Coin || itemType == ItemType.ActiveTask)
			{
				ImgIcon.sprite = sprite;
				ImgIcon.SetNativeSize();
				TextName.text = itemJsonData.itemName;
			}
			else if (itemType == ItemType.Avatar || itemType == ItemType.AvatarFrame)
			{
				SetAvatarData(itemJsonData.GetItemType(), sprite);
			}
			else if (itemType == ItemType.Map)
			{
				ImgIcon.sprite = sprite; // REVIVAL: the square icon
				ImgIcon.rectTransform.sizeDelta = new Vector2(150f, 150f);
			}
			else
			{
				ImgIcon.sprite = sprite;
				ImgIcon.SetNativeSize();
			}
		}

		public void SetAvatarData(ItemType itemType, Sprite iconPath)
		{
			Sprite frameSprite;
			bool showAvatar;
			if (itemType == ItemType.AvatarFrame)
			{
				frameSprite = iconPath;
				ImgIconRect.sizeDelta = new Vector2(110f, 110f);
				ImgFrame.transform.localScale = Vector3.one * 0.5f;
				showAvatar = false;
			}
			else
			{
				frameSprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("UI_Lobby_Basic_Avatar_Frame"));
				if (itemType == ItemType.Avatar)
				{
					ImgAvatar.sprite = iconPath;
					ImgIconRect.sizeDelta = new Vector2(122f, 122f);
					ImgFrame.transform.localScale = Vector3.one;
					showAvatar = true;
				}
				else
				{
					ImgIconRect.sizeDelta = new Vector2(110f, 110f);
					ImgFrame.transform.localScale = Vector3.one * 0.5f;
					showAvatar = false;
				}
			}
			ImgFrame.sprite = frameSprite;
			ImgFrame.SetNativeSize();
			SetGameObjectActive(AvatarObj, true);
			SetGameObjectActive(ImgAvatar.gameObject, showAvatar);
		}

		public void ShowItemTips()
		{
			if (itemJsonData != null && (!string.IsNullOrEmpty(itemJsonData.itemName) || !string.IsNullOrEmpty(itemJsonData.itemDesc)))
			{
				UITools.ShowItemTips(itemJsonData.itemName, itemJsonData.itemDesc, 1);
			}
		}

		private void SetGameObjectActive(GameObject go, bool isActive)
		{
			if (go == null)
			{
				return;
			}
			if (isActive)
			{
				if (!go.activeSelf)
				{
					go.SetActive(true);
				}
			}
			else if (go.activeSelf)
			{
				go.SetActive(false);
			}
		}

		private string GetItemTypeName(ItemType itemType)
		{
			switch (itemType)
			{
			case ItemType.Avatar:
				return LanguageMgr.LanguageUI("UI_Common_Award_Tip01");
			case ItemType.AvatarFrame:
				return LanguageMgr.LanguageUI("UI_Common_Award_Tip02");
			case ItemType.Emotion:
				return LanguageMgr.LanguageUI("UI_Common_Award_Tip03");
			case ItemType.CardBack:
				return LanguageMgr.LanguageUI("UI_Common_Award_Tip04");
			case ItemType.Monument:
				return LanguageMgr.LanguageUI("UI_Common_Award_Tip05");
			case ItemType.Map: // REVIVAL
				return LanguageMgr.LanguageUI("UI_Common_Award_Map");
			default:
				return "";
			}
		}

		public void SetClickAction(Action<CommonAwardItem> action)
		{
			_clickAction = action;
		}

		public void SetLongClickAction(Action<CommonAwardItem> action)
		{
			_longClickAction = action;
		}

		public void SetLongClickCancelAction(Action<CommonAwardItem> action)
		{
			_longClickCancelAction = action;
		}

		public void OnClick(CommonAwardItem awardItem)
		{
			if (_isLongClick)
			{
				_isLongClick = false;
			}
			else if (_clickAction != null)
			{
				_clickAction(awardItem);
			}
		}

		public void OnLongClick(CommonAwardItem awardItem)
		{
			_isLongClick = true;
			if (_longClickAction != null)
			{
				_longClickAction(awardItem);
			}
		}

		public void OnLongClickCancel(CommonAwardItem awardItem)
		{
			_isLongClick = false;
			if (_longClickCancelAction != null)
			{
				_longClickCancelAction(awardItem);
			}
		}

		private static Cfg_HeroSkin_JsonData GetItemCfg(int itemID)
		{
			Cfg_Item_JsonData value = null;
			Cfg_HeroSkin_JsonData value2 = null;
			Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			Cfg_HeroSkin_JsonReader skinReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroSkin_Json.json") as Cfg_HeroSkin_JsonReader;
			if (itemReader == null)
			{
				return null;
			}
			bool found = itemReader.DataInFile.TryGetValue(itemID, out value);
			if (skinReader == null || !found)
			{
				return null;
			}
			skinReader.DataInFile.TryGetValue(value.para1, out value2);
			return value2;
		}
	}
}

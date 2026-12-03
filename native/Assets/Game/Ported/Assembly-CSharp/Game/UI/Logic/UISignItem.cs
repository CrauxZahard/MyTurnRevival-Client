// Ported from the 2.1 arm64 build (Game.UI.Logic.UISignItem). All methods ported, incl. the lambdas
// <OnClickMagiceItem>b__28_0/1, <OnClickOptionalItem>b__29_0/1 and <OnClickAward>b__31_0. Field initializers from .ctor.
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UISignItem : MonoBehaviour
	{
		public Text TxtTitle;

		public Image ImgAwardIcon;

		public Text TxtAwardNum;

		public Image ImgSignBg;

		public GameObject AwardEffect;

		public bool IsSign2;

		private int _optionalItemId;

		private int _magicItemId;

		private int _magicItemNum;

		private int _awardItemId;

		private string _awardDes = "";

		private string _awardName = "";

		private int _activityID;

		private string NORMAL_BACKGROUND_PATH = "Activity_SIGN_ICONBG";

		private string AVAVIBLE_BACKGROUND_PATH = "Activity_SIGN_Available";

		private string FINISH_BACKGOUND_PATH = "Activity_SIGN_Stamp";

		private string SPECIAL_NORMAL_BACKGROUND_PATH = "Activity_SIGN_ICONBG1";

		private ActiveTaskModel.SignStats _signData;

		public ActiveTaskModel.SignStats signStats
		{
			get
			{
				return _signData;
			}
			set
			{
				Reset();
				_signData = value;
				RefreshUI();
			}
		}

		private void Awake()
		{
			if (IsSign2)
			{
				FINISH_BACKGOUND_PATH = "UI_Lobby_Activity_RefreshIconBgDone";
				NORMAL_BACKGROUND_PATH = "UI_Lobby_Activity_RefreshIconBgDone";
				AVAVIBLE_BACKGROUND_PATH = "UI_Lobby_Activity_RefreshIconBgNormal";
				SPECIAL_NORMAL_BACKGROUND_PATH = "UI_Lobby_Activity_RefreshIconBgNormalBig";
			}
		}

		private void Reset()
		{
			_magicItemNum = 0;
			_awardItemId = 0;
			_optionalItemId = 0;
			_magicItemId = 0;
			_awardDes = "";
			_awardName = "";
		}

		private void RefreshUI()
		{
			Cfg_SignInReward_JsonData value = null;
			if (_signData == null)
			{
				return;
			}
			Dictionary<int, Cfg_SignInReward_JsonData> dataInFile = (Singleton<CfgMgr>.Ref().GetFile("Cfg_SignInReward_Json.json") as Cfg_SignInReward_JsonReader).DataInFile;
			if (dataInFile.TryGetValue(_signData.signId, out value))
			{
				TxtTitle.text = value.signInDays.ToString();
				TxtAwardNum.text = (_signData.signStats == 2) ? LanguageMgr.LanguageUI("UI_Sign_Tips03") : "";
				SetImgBackground(_signData.signStats, value.signInDays);
				SetAwardState();
				SetAwardIcon(value.award);
			}
		}

		private void SetImgBackground(int state, int days)
		{
			string assetName = "";
			switch (state)
			{
			case 0:
				assetName = LoadConfigMgr.GetResourceCode((days == 7) ? SPECIAL_NORMAL_BACKGROUND_PATH : NORMAL_BACKGROUND_PATH);
				break;
			case 1:
				assetName = LoadConfigMgr.GetResourceCode(AVAVIBLE_BACKGROUND_PATH);
				break;
			case 2:
				assetName = LoadConfigMgr.GetResourceCode(FINISH_BACKGOUND_PATH);
				break;
			}
			ImgSignBg.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(assetName);
			ImgSignBg.SetNativeSize();
			ImgSignBg.transform.localScale = (days == 7) ? Vector3.one : (Vector3.one * 0.84f);
			AwardEffect.transform.localScale = (days == 7) ? (Vector3.one * 1.25f) : Vector3.one;
		}

		private void SetAwardIconAndTxtNum(string iconPath, int num)
		{
			Color color = default(Color);
			Color color2 = default(Color);
			ImgAwardIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(iconPath);
			TxtAwardNum.text = (num > 1) ? num.ToString() : "";
			if (IsSign2)
			{
				ColorUtility.TryParseHtmlString("#E5F6FF", out color);
				ColorUtility.TryParseHtmlString("#132176", out color2);
				TxtAwardNum.gameObject.GetComponent<OutlineEx>().effectColor = color2;
				TxtAwardNum.color = color;
			}
		}

		private void SetAwardState()
		{
			ImgAwardIcon.gameObject.SetActive(_signData.signStats != 2);
			AwardEffect.gameObject.SetActive(_signData.signStats == 1);
		}

		private void SetAwardIcon(int awardId)
		{
			if (!ImgAwardIcon.gameObject.activeSelf)
			{
				return;
			}
			Cfg_Item_JsonReader cfg_Item_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			List<ItemModel.Item> list = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader).BuildAwardItemList(awardId);
			for (int i = 0; i < list.Count; i++)
			{
				ItemModel.Item item = list[i];
				Cfg_Item_JsonData value = null;
				if (cfg_Item_JsonReader.DataInFile.TryGetValue(item.id, out value))
				{
					_awardDes = value.itemDesc;
					_awardName = value.itemName;
					_awardItemId = item.id;
					if (value.GetItemType() == ItemType.TargetedCard)
					{
						_magicItemId = item.id;
						_magicItemNum = item.num;
					}
					else if (value.GetItemType() == ItemType.Optional)
					{
						_optionalItemId = item.id;
					}
					SetAwardIconAndTxtNum(value.icon, item.num);
				}
			}
		}

		private void OnClickMagiceItem()
		{
			UISelectAwardLayer.ResItemNum = _magicItemNum;
			RepeatedField<ItemRecord> targetedItems = Singleton<ItemModel>.Ref().GetTargetedItems(_magicItemId, _magicItemNum);
			if (targetedItems != null && targetedItems.Count >= 1)
			{
				AwardController.ShowSelectAwardLayer(_magicItemId, targetedItems, null, delegate(int selectItemID)
				{
					if (selectItemID >= 1)
					{
						Singleton<ActiveTaskController>.Ref().OnReq2507(_activityID, 0, selectItemID, delegate
						{
							RemoveResourceAnimTag();
						});
					}
				}, "", true, true);
			}
		}

		private void OnClickOptionalItem()
		{
			RepeatedField<ItemRecord> targetedItems = Singleton<ItemModel>.Ref().GetTargetedItems(_optionalItemId, -1);
			if (targetedItems != null && targetedItems.Count >= 1)
			{
				// PORT?: the original passes _magicItemId (not _optionalItemId) as itemId here.
				AwardController.ShowSelectAwardLayer(_magicItemId, targetedItems, null, delegate(int selectItemID)
				{
					if (selectItemID >= 1)
					{
						Singleton<ActiveTaskModel>.Ref().IsOptionalItemReward = true;
						Singleton<ActiveTaskController>.Ref().OnReq2507(_activityID, 0, selectItemID, delegate
						{
							RemoveResourceAnimTag();
						});
					}
				}, "", true, false);
			}
		}

		public void OnClickAwardTips()
		{
			if (ImgAwardIcon.gameObject.activeSelf)
			{
				UITools.ShowItemTips(_awardName, _awardDes, 1);
			}
		}

		public void OnClickAward()
		{
			if (_signData == null)
			{
				return;
			}
			Singleton<ActiveTaskModel>.Ref().IsOptionalItemReward = false;
			_activityID = _signData.activityId;
			AddResourceAnimTag();
			if (_signData.signStats == 1)
			{
				if (_magicItemId >= 1)
				{
					OnClickMagiceItem();
				}
				else if (_optionalItemId >= 1)
				{
					OnClickOptionalItem();
				}
				else
				{
					Singleton<ActiveTaskController>.Ref().OnReq2507(_activityID, 0, 0, delegate
					{
						RemoveResourceAnimTag();
					});
				}
			}
			else if (_signData.signStats == 0)
			{
				OnClickAwardTips();
			}
			Singleton<PlayerController>.Ref().OnReq1618(1001, null);
		}

		private void AddResourceAnimTag()
		{
			if (_awardItemId == 120601)
			{
				if (!ImgAwardIcon.transform.tag.Contains("resStartDiamond"))
				{
					ImgAwardIcon.transform.tag = "resStartDiamond";
					Singleton<ResourceAnimController>.Ref().AddEventID(25, true);
				}
				return;
			}
			if (_awardItemId == 120600)
			{
				if (!ImgAwardIcon.transform.tag.Contains("resStartGold"))
				{
					ImgAwardIcon.transform.tag = "resStartGold";
					Singleton<ResourceAnimController>.Ref().AddEventID(24, true);
				}
				return;
			}
			Transform transform = ImgAwardIcon.transform;
			if (_awardItemId == 120607)
			{
				if (!transform.tag.Contains("resStartAppearance"))
				{
					ImgAwardIcon.transform.tag = "resStartAppearance";
					Singleton<ResourceAnimController>.Ref().AddEventID(26, true);
				}
			}
			else
			{
				transform.tag = "Untagged";
			}
		}

		private void RemoveResourceAnimTag()
		{
			ImgAwardIcon.transform.tag = "Untagged";
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyStarRewardItem). All methods ported, incl. the lambdas
// <OnClickItem>b__25_0/1 (RemoveResourceAnimTag), <SelectTargetedCards>b__26_1 and <>c.<SelectTargetedCards>b__26_0.
// .ctor field initializers ported (colors; _iconGrayColors alpha 0.6f read from the .so).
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
	public class UILobbyStarRewardItem : MonoBehaviour
	{
		public Image ImgStatusReceived;

		public Image ImgStatusAvailable;

		public Image ImgStatusNone;

		public Image ImgIcon;

		public Image ImgStarIcon;

		public Text TextAwardDes;

		public Text TextStarLv;

		public Text TextStarNum;

		private NewArenaModel.StarReward _starReward;

		private NewArenaModel _newArenaModel;

		private string[] _starColors = new string[3] { "#b8703a", "#FFF497", "#F1AB6E" };

		private string[] _titleColors = new string[3] { "#CBA691", "#FFFFFF", "#CBA691" };

		private Color _iconGrayColors = new Color(1f, 1f, 1f, 0.6f);

		private Color _iconNormalColors = new Color(1f, 1f, 1f, 1f);

		private Vector3 _defauleRewardScale = new Vector3(0.75f, 0.75f, 0.75f);

		private void Awake()
		{
			_newArenaModel = Singleton<NewArenaModel>.Ref();
		}

		public void Init(NewArenaModel.StarReward starReward)
		{
			_starReward = starReward;
			RefreshStatus();
		}

		private void ShowUIText()
		{
			TextAwardDes.text = _starReward.cfg.awardName;
			TextStarNum.text = _starReward.cfg.totalStar.ToString();
			TextStarLv.text = string.Format(LanguageMgr.LanguageUI("UI_StarRoad_Tips02"), _starReward.cfg.lv - 1);
		}

		private void ShowAwardIcon()
		{
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_starReward.cfg.awardIcon);
			if (!ImgIcon.gameObject.activeSelf)
			{
				ImgIcon.gameObject.SetActive(true);
			}
			ImgIcon.sprite = sprite;
			ImgIcon.SetNativeSize();
			ImgIcon.transform.localScale = _defauleRewardScale;
		}

		private void ShowReceivedIcon()
		{
			ImgIcon.gameObject.SetActive(false);
		}

		private void SetTextColorByStatus(int index)
		{
			Color color;
			ColorUtility.TryParseHtmlString(_titleColors[index], out color);
			TextAwardDes.color = color;
			Color color2;
			ColorUtility.TryParseHtmlString(_starColors[index], out color2);
			TextStarNum.color = color2;
			TextStarLv.color = color2;
			ImgStarIcon.color = (index == 0) ? _iconGrayColors : _iconNormalColors;
		}

		private void ReceivedStatus()
		{
			ImgStatusReceived.gameObject.SetActive(true);
			ImgStatusAvailable.gameObject.SetActive(false);
			ImgStatusNone.gameObject.SetActive(false);
			SetTextColorByStatus(0);
			ShowUIText();
			ShowAwardIcon();
		}

		private void AvailableStatus()
		{
			ImgStatusReceived.gameObject.SetActive(false);
			ImgStatusAvailable.gameObject.SetActive(true);
			ImgStatusNone.gameObject.SetActive(false);
			SetTextColorByStatus(1);
			ShowUIText();
			ShowAwardIcon();
		}

		private void NoneStatus()
		{
			ImgStatusReceived.gameObject.SetActive(false);
			ImgStatusAvailable.gameObject.SetActive(false);
			ImgStatusNone.gameObject.SetActive(true);
			SetTextColorByStatus(2);
			ShowUIText();
			ShowAwardIcon();
		}

		private void RefreshStatus()
		{
			switch (_starReward.status)
			{
			case NewArenaModel.StarRewardStatus.None:
				NoneStatus();
				break;
			case NewArenaModel.StarRewardStatus.Available:
				AvailableStatus();
				break;
			case NewArenaModel.StarRewardStatus.Received:
				ReceivedStatus();
				break;
			}
		}

		public void OnClickItem()
		{
			if (_starReward.status != NewArenaModel.StarRewardStatus.Available)
			{
				RectTransform component = ImgIcon.transform.GetComponent<RectTransform>();
				UITools.ShowAwardTips(_starReward.cfg.awardDesc, component.position, FixedTipsPos(component));
				return;
			}
			AddResourceAnimEvent();
			if (_starReward.cfg.choiceAward1 > 0 || _starReward.cfg.unlock != 0)
			{
				Singleton<NewArenaController>.Ref().OnReq1446(NewArenaModel.AreanRewardType.StarReward, _starReward.cfg.awardCode, delegate
				{
					RemoveResourceAnimTag();
				});
			}
			else
			{
				Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(_starReward.cfg.commonAward);
				if (config != null)
				{
					Cfg_Item_JsonData config2 = Cfg_Item_JsonReader.GetConfig(config.itemId1);
					ItemType itemType = (config2 != null) ? config2.GetItemType() : ItemType.None;
					if (config2 != null && itemType >= ItemType.BlindBox && itemType <= ItemType.ItemPack)
					{
						Singleton<NewArenaController>.Ref().OnReq1447(NewArenaModel.AreanRewardType.StarReward, _starReward.cfg.awardCode);
					}
					else if (config2 != null && itemType == ItemType.TargetedCard)
					{
						UISelectAwardLayer.ResItemNum = config.itemNum1;
						SelectTargetedCards(config.itemId1, config.itemNum1);
					}
					else
					{
						Singleton<NewArenaController>.Ref().OnReq1446(NewArenaModel.AreanRewardType.StarReward, _starReward.cfg.awardCode, delegate
						{
							RemoveResourceAnimTag();
						});
					}
				}
			}
			Singleton<PlayerController>.Ref().OnReq1618(1101);
		}

		private void SelectTargetedCards(int itemId, int itemNum)
		{
			RepeatedField<ItemRecord> targetedItems = Singleton<ItemModel>.Ref().GetTargetedItems(itemId, itemNum);
			if (targetedItems != null && targetedItems.Count >= 1)
			{
				AwardController.ShowSelectAwardLayer(itemId, targetedItems, delegate
				{
					UITools.DispatchMessage("Rsp1446", null);
				}, delegate(int selectedItemID)
				{
					Singleton<NewArenaController>.Ref().OnReq1447(NewArenaModel.AreanRewardType.StarReward, _starReward.cfg.awardCode, selectedItemID, Constant.EnumAnimType.Merge);
				}, "", true, true);
			}
		}

		private Vector2 FixedTipsPos(RectTransform rectTrans)
		{
			if (rectTrans == null)
			{
				return Vector2.zero;
			}
			float y;
			if (rectTrans.pivot.y >= 1f)
			{
				y = 0.5f * rectTrans.sizeDelta.y;
			}
			else if (rectTrans.pivot.y > 0f)
			{
				y = 0f;
			}
			else
			{
				y = -0.5f * rectTrans.sizeDelta.y;
			}
			return new Vector2(rectTrans.sizeDelta.x * 0.5f, y);
		}

		private void RemoveResourceAnimTag()
		{
			ImgIcon.transform.tag = "Untagged";
		}

		private void AddResourceAnimEvent()
		{
			Cfg_Award_JsonData value = null;
			int commonAward = _starReward.cfg.commonAward;
			Transform transform = ImgIcon.transform;
			if (commonAward != 0 && _starReward.status == NewArenaModel.StarRewardStatus.Available)
			{
				Cfg_Award_JsonReader cfg_Award_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader;
				cfg_Award_JsonReader.DataInFile.TryGetValue(commonAward, out value);
				if (value != null)
				{
					switch (value.itemId1)
					{
					case 120607:
						transform.tag = "resStartAppearance";
						Singleton<ResourceAnimController>.Ref().AddEventID(21);
						return;
					case 120601:
						transform.tag = "resStartDiamond";
						Singleton<ResourceAnimController>.Ref().AddEventID(20);
						return;
					case 120600:
						transform.tag = "resStartGold";
						Singleton<ResourceAnimController>.Ref().AddEventID(19);
						return;
					}
				}
				transform.tag = "Untagged";
			}
			else if (transform != null)
			{
				transform.tag = "Untagged";
			}
		}
	}
}

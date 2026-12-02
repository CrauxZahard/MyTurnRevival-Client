// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIFriendCallupTaskItem). All ported.
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendCallupTaskItem : MonoBehaviour
	{
		public Button RewardButton;

		public Transform RewardsTrans;

		public Text Description;

		public GameObject CompletedObj;

		public GameObject CollectedObj;

		private Game.Model.CallUpAward _callupAward;

		public Game.Model.CallUpAward callupAward
		{
			get
			{
				return _callupAward;
			}
			set
			{
				_callupAward = value;
				Reset();
				InitUI();
			}
		}

		private void Awake()
		{
			UITools.ReceiveMessage("FriendController.CollectCallupAwardEvent", OnCollectCallupAwardEvent);
			UITools.ReceiveMessage("FriendController.AddCallupEvent", OnAddCallupEvent);
			UITools.ReceiveMessage("FriendController.BindingStateChangedEvent", OnBindingStateChangedEvent);
			UITools.ReceiveMessage("FriendController.RefreshCallupEvent", OnRefreshCallupEvent);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("FriendController.CollectCallupAwardEvent", OnCollectCallupAwardEvent);
			UITools.RemoveMessage("FriendController.AddCallupEvent", OnAddCallupEvent);
			UITools.RemoveMessage("FriendController.BindingStateChangedEvent", OnBindingStateChangedEvent);
			UITools.RemoveMessage("FriendController.RefreshCallupEvent", OnRefreshCallupEvent);
		}

		private void InitUI()
		{
			if (_callupAward != null)
			{
				CreateAwards();
				UpdateUI();
			}
		}

		private void Reset()
		{
			CompletedObj.SetActive(false);
			CollectedObj.SetActive(false);
			SetRewardButtonState(Protocol.CallUpAward.Types.AwardState.Unfinshed);
		}

		private void CreateAwards()
		{
			if (_callupAward == null)
			{
				return;
			}
			Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(_callupAward.AwardId);
			if (config != null)
			{
				if (config.itemId1 >= 1)
				{
					CreateAwardItem(config.itemId1, config.itemNum1);
				}
				if (config.itemId2 >= 1)
				{
					CreateAwardItem(config.itemId2, config.itemNum2);
				}
				if (config.itemId3 >= 1)
				{
					CreateAwardItem(config.itemId3, config.itemNum3);
				}
				if (config.itemId4 >= 1)
				{
					CreateAwardItem(config.itemId4, config.itemNum4);
				}
			}
		}

		private void UpdateUI()
		{
			if (_callupAward != null)
			{
				SetRewardButtonState(_callupAward.AwardState);
				SetDescription();
				SetStatus();
			}
		}

		private void CreateAwardItem(int itemId, int num)
		{
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemId);
			if (config == null)
			{
				return;
			}
			string text = string.Empty;
			switch (config.GetItemType())
			{
			case ItemType.Coin:
				text = LoadConfigMgr.GetResourceCode("UI_Lobby_Friend_Call-up_Reward_Currency_Item");
				break;
			case ItemType.Skin:
				text = LoadConfigMgr.GetResourceCode("UI_Lobby_Friend_Call-up_Reward_Skin_Item");
				break;
			case ItemType.Emotion:
			case ItemType.Monument:
			case ItemType.AvatarFrame:
				text = LoadConfigMgr.GetResourceCode("UI_Lobby_Friend_Call-up_Reward_Item");
				break;
			case ItemType.Avatar:
				text = LoadConfigMgr.GetResourceCode("UI_Lobby_Friend_Call-up_Reward_Avatar_Item");
				break;
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			GameObject gameObject = UITools.LoadPrefab(text, RewardsTrans, false);
			if (gameObject != null)
			{
				UIFriendCallupRewardItem component = gameObject.GetComponent<UIFriendCallupRewardItem>();
				if (component is UIFriendCallupCurrencyRewardItem uIFriendCallupCurrencyRewardItem)
				{
					uIFriendCallupCurrencyRewardItem.Init(itemId, num, config.icon);
				}
				else
				{
					component.Init(itemId, config.icon);
				}
			}
		}

		private void SetDescription()
		{
			if (_callupAward == null)
			{
				return;
			}
			string key = string.Empty;
			int num;
			switch (_callupAward.AwardState)
			{
			case Protocol.CallUpAward.Types.AwardState.Unfinshed:
				key = "UI_Lobby_Friend_Call-up_Prefab_1";
				num = Singleton<CallupModel>.Ref().GetCompletedAwardTaskNum(_callupAward.WinNum);
				break;
			case Protocol.CallUpAward.Types.AwardState.Finshed:
				key = "UI_Lobby_Friend_Call-up_Prefab_2";
				num = _callupAward.Num;
				break;
			case Protocol.CallUpAward.Types.AwardState.Collected:
				key = "UI_Lobby_Friend_Call-up_Prefab_3";
				num = _callupAward.Num;
				break;
			default:
				num = 0;
				break;
			}
			Description.text = string.Format(LanguageMgr.LanguageUI(key), _callupAward.Num, _callupAward.WinNum, num, _callupAward.Num);
		}

		private void SetStatus()
		{
			if (_callupAward != null)
			{
				Protocol.CallUpAward.Types.AwardState awardState = _callupAward.AwardState;
				CompletedObj.SetActive(awardState == Protocol.CallUpAward.Types.AwardState.Finshed);
				CollectedObj.SetActive(awardState == Protocol.CallUpAward.Types.AwardState.Collected);
			}
		}

		private void SetRewardButtonState(Protocol.CallUpAward.Types.AwardState state)
		{
			Image image = RewardButton.targetGraphic as Image;
			if (!(image != null))
			{
				return;
			}
			// The original reads the 2018 SpriteState fields in order: [0] highlighted, [1] pressed, [2] disabled.
			Sprite sprite;
			switch (state)
			{
			case Protocol.CallUpAward.Types.AwardState.Unfinshed:
				sprite = RewardButton.spriteState.highlightedSprite;
				break;
			case Protocol.CallUpAward.Types.AwardState.Finshed:
				sprite = RewardButton.spriteState.pressedSprite;
				break;
			case Protocol.CallUpAward.Types.AwardState.Collected:
				sprite = RewardButton.spriteState.disabledSprite;
				break;
			default:
				return;
			}
			image.sprite = sprite;
		}

		public void OnItemClicked()
		{
			if (_callupAward != null && _callupAward.AwardState == Protocol.CallUpAward.Types.AwardState.Finshed)
			{
				Singleton<FriendController>.Ref().OnReq1958(_callupAward.AwardIndexId);
			}
		}

		private void OnCollectCallupAwardEvent(params object[] param)
		{
			if (_callupAward != null)
			{
				int num = ((param != null && param.Length != 0) ? ((int)param[0]) : 0);
				if (_callupAward.AwardIndexId == num)
				{
					_callupAward.AwardState = Protocol.CallUpAward.Types.AwardState.Collected;
					UpdateUI();
				}
			}
		}

		private void OnAddCallupEvent(params object[] param)
		{
			if (!(bool)param[0])
			{
				UpdateUI();
			}
		}

		private void OnBindingStateChangedEvent(params object[] param)
		{
			UpdateUI();
		}

		private void OnRefreshCallupEvent(params object[] param)
		{
			UpdateUI();
		}
	}
}

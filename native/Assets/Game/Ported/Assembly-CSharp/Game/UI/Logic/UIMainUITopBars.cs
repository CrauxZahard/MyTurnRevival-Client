// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMainUITopBars incl. <>c, <>c__DisplayClass51_0, <>c__DisplayClass90_0).
// All methods ported. _resourceItemIDs initializer read from global-metadata (<PrivateImplementationDetails>.2AED7458...).
// Revival: none (FmodComponent calls stay; FMOD itself is a no-op in the revival).
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIMainUITopBars : RecycleAsset
	{
		public enum StateMask
		{
			Disable = 0,
			PlayerInfo = 1,
			CommonResourceInfo = 2,
			BtnRootInfo = 4,
			BtnBack = 8,
			CardExchangeInfo = 0x10,
			DrawCardInfo = 0x20,
			AllResources = 0x40,
			TalentStone = 0x80
		}

		public enum TipType
		{
			Cheese = 0,
			Appearance = 1,
			Coin = 2,
			Diamond = 3,
			GoldCard = 4,
			SilverCard = 5,
			CopperCard = 6,
			DrawCardKey1 = 7,
			DrawCardKey2 = 8,
			TalentStone = 9
		}

		public GameObject PlayerInfoRoot;

		public RectTransform AvatarTrans;

		public Text FriendOnlineText;

		public RectTransform AvatarRedPoint;

		public GameObject ResourceInfoRoot;

		public Text AppearanceNum;

		public UINumberAnim AppearanceNumAnim;

		public GameObject CoinObj;

		public Text CoinNum;

		public UINumberAnim CoinNumAnim;

		public Text DiamondNum;

		public UINumberAnim DiamondNumAnim;

		public Image[] ResourceIcons;

		public Button[] ResourceButtons;

		public GameObject CardExchangeInfoObj;

		public Text[] ExchangeCounts;

		public GameObject DrawCardInfoObj;

		public Text[] KeyNums;

		public GameObject TalentStoneObj;

		public Image TalentStoneIcon;

		public Image TalentStoneRarityIcon;

		public Text TalentStoneNum;

		public GameObject BtnRoot;

		public RectTransform FriendRedPointTran;

		public RectTransform CircleRedPointTran;

		public RectTransform MailRedPointTran;

		public RectTransform NoticeRedPointTran;

		public RectTransform SettingsRedPointTran;

		public RectTransform CustomerRedPointTran;

		public Button BtnBack;

		public Text TextTitle;

		public GameObject DownObj;

		public GameObject BtnOtherObj;

		public GameObject ImgChangeName;

		public Transform PlayerNameRoot;

		public GameObject DevelopInfo;

		private string[] rankTxtColor = new string[2] { "#7a4935", "#D49366" };

		private Func<bool> _onPreBack;

		private Action _clickBackCallBack;

		private Action _chickChanName;

		private PlayerAvatar _playerAvatar;

		private int[] _resourceItemIDs = new int[5] { 120607, 120600, 120601, 120608, 120637 };

		private PlayerNameBase _playerNameBase;

		private BaseLayer _parentBaseLayer;

		private StateMask m_StateMask = (StateMask)15;

		private bool _cheeseEventRun;

		private float _lastCheckTime;

		private float _checkTimeInterval = 5f;

		public override void OnReset()
		{
			base.OnReset();
			RegisterMessage();
			SetTitle(string.Empty);
			DevelopItemUI();
		}

		public override void OnRecycle()
		{
			base.OnRecycle();
			UnRegisterMessage();
			if (_playerAvatar != null)
			{
				_playerAvatar.DoRecycle();
				_playerAvatar = null;
			}
			if (BtnOtherObj != null)
			{
				BtnOtherObj.SetActive(false);
			}
			_parentBaseLayer = null;
			_clickBackCallBack = null;
			_chickChanName = null;
			_onPreBack = null;
		}

		private void RegisterMessage()
		{
			UITools.ReceiveMessage("NoticeModel.NoticeRedPoint", RefreshNoticeRedPoint);
			UITools.ReceiveMessage(MailController.MailRedPoint, RefreshMailRedPoint);
			UITools.ReceiveMessage("PlayerController.RefreshPlayerInfo", RefreshPlayerInfo);
			UITools.ReceiveMessage("PlayerController.RefreshPlayerCoin", RefreshPlayerCoin);
			UITools.ReceiveMessage("PlayerController.RefreshPlayerDiamond", RefreshPlayerDiamond);
			UITools.ReceiveMessage("PlayerController.RefreshPlayerAppearance", RefreshPlayerAppearance);
			UITools.ReceiveMessage("PlayerController.ShowPlayerAppearance", ShowPlayerAppearance);
			UITools.ReceiveMessage("PlayerController.ChangeNameEvent", OnChangeNameEvent);
			UITools.ReceiveMessage("PlayerController.ChangeAvatarEvent", OnChangeAvatarEvent);
			UITools.ReceiveMessage("FriendController.CardExchangeCountChangedEvent", OnCardExchangeCountChangedEvent);
			UITools.ReceiveMessage("FriendController.RefreshFriendOnlineEvent", OnRefreshFriendOnlineEvent);
			UITools.ReceiveMessage("FriendController.RedPointRefreshEvent", OnFriendRedPointRefreshEvent);
			UITools.ReceiveMessage("FriendController.CircleRedPointRefreshEvent", OnCircleRedPointRefreshEvent);
			UITools.ReceiveMessage("PlayerController.RefreshUnlockFunc", OnRefreshUnlockFuncEvent);
			UITools.ReceiveMessage("Rsp2066", OnPaymentCallbackEvent);
			UITools.ReceiveMessage("CollectingController.RefreshAvatarRedPointEvent", OnAvatarRedPointRefreshEvent);
			UITools.ReceiveMessage("CardController.OnRefreshCard", OnAvatarRedPointRefreshEvent);
			UITools.ReceiveMessage("MainUIController.OnRefrshMainUIRedPointEvent", OnRefrshMainUIRedPointEvent);
			UITools.ReceiveMessage("UIHeroDetailInfoLayer.SwitchHeroEvent", OnSwitchHeroEvent);
			UITools.ReceiveMessage("PlayerController.PlayerTalentStoneNumChangedEvent", OnPlayerTalentStoneNumChangedEvent);
		}

		private void UnRegisterMessage()
		{
			UITools.RemoveMessage("NoticeModel.NoticeRedPoint", RefreshNoticeRedPoint);
			UITools.RemoveMessage(MailController.MailRedPoint, RefreshMailRedPoint);
			UITools.RemoveMessage("PlayerController.RefreshPlayerInfo", RefreshPlayerInfo);
			UITools.RemoveMessage("PlayerController.RefreshPlayerCoin", RefreshPlayerCoin);
			UITools.RemoveMessage("PlayerController.RefreshPlayerDiamond", RefreshPlayerDiamond);
			UITools.RemoveMessage("PlayerController.RefreshPlayerAppearance", RefreshPlayerAppearance);
			UITools.RemoveMessage("PlayerController.ShowPlayerAppearance", ShowPlayerAppearance);
			UITools.RemoveMessage("PlayerController.ChangeNameEvent", OnChangeNameEvent);
			UITools.RemoveMessage("PlayerController.ChangeAvatarEvent", OnChangeAvatarEvent);
			UITools.RemoveMessage("FriendController.CardExchangeCountChangedEvent", OnCardExchangeCountChangedEvent);
			UITools.RemoveMessage("FriendController.RefreshFriendOnlineEvent", OnRefreshFriendOnlineEvent);
			UITools.RemoveMessage("FriendController.RedPointRefreshEvent", OnFriendRedPointRefreshEvent);
			UITools.RemoveMessage("FriendController.CircleRedPointRefreshEvent", OnCircleRedPointRefreshEvent);
			UITools.RemoveMessage("PlayerController.RefreshUnlockFunc", OnRefreshUnlockFuncEvent);
			UITools.RemoveMessage("Rsp2066", OnPaymentCallbackEvent);
			UITools.RemoveMessage("CollectingController.RefreshAvatarRedPointEvent", OnAvatarRedPointRefreshEvent);
			UITools.RemoveMessage("CardController.OnRefreshCard", OnAvatarRedPointRefreshEvent);
			UITools.RemoveMessage("MainUIController.OnRefrshMainUIRedPointEvent", OnRefrshMainUIRedPointEvent);
			UITools.RemoveMessage("UIHeroDetailInfoLayer.SwitchHeroEvent", OnSwitchHeroEvent);
			UITools.RemoveMessage("PlayerController.PlayerTalentStoneNumChangedEvent", OnPlayerTalentStoneNumChangedEvent);
		}

		private void Start()
		{
			for (int i = 0; i < ResourceIcons.Length; i++)
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_resourceItemIDs[i]);
				ResourceIcons[i].sprite = UITools.LoadObject<Sprite>((config != null) ? config.icon2 : null);
			}
			for (int j = 0; j < ResourceButtons.Length; j++)
			{
				TipType type = (TipType)Enum.Parse(typeof(TipType), ResourceButtons[j].name);
				ResourceButtons[j].onClick.AddListener(delegate
				{
					OnClickResIcon(type);
				});
			}
		}

		private void OnDestroy()
		{
			UnRegisterMessage();
			if (_playerAvatar != null)
			{
				_playerAvatar.DoRecycle();
				_playerAvatar = null;
			}
		}

		public void Init(BaseLayer parentBaseLayer, string title, StateMask stateMask, Func<bool> _preBack = null, Action callback = null, Action chanName = null)
		{
			_parentBaseLayer = parentBaseLayer;
			_onPreBack = _preBack;
			_clickBackCallBack = callback;
			_chickChanName = chanName;
			SetState(stateMask);
			SetTitle(title);
			Init();
		}

		public void SetState(StateMask newState)
		{
			if (m_StateMask == newState)
			{
				return;
			}
			if (PlayerInfoRoot != null)
			{
				PlayerInfoRoot.SetActive((newState & StateMask.PlayerInfo) != 0);
			}
			if (ResourceInfoRoot != null)
			{
				ResourceInfoRoot.SetActive((newState & (StateMask.CommonResourceInfo | StateMask.AllResources)) != 0);
			}
			if (BtnRoot != null)
			{
				BtnRoot.SetActive((newState & StateMask.BtnRootInfo) != 0);
				RefreshBtnRootRedPoint();
				if (BtnRoot.activeSelf)
				{
					OnRefreshFriendOnlineEvent();
				}
			}
			if (BtnBack != null)
			{
				BtnBack.gameObject.SetActive((newState & StateMask.BtnBack) != 0);
			}
			if (CardExchangeInfoObj != null)
			{
				CardExchangeInfoObj.SetActive((newState & StateMask.CardExchangeInfo) != 0);
			}
			if (DrawCardInfoObj != null)
			{
				DrawCardInfoObj.SetActive((newState & (StateMask.DrawCardInfo | StateMask.AllResources)) != 0);
			}
			SetTalentStoneActive((newState & StateMask.TalentStone) != 0);
			base.gameObject.SetActive(newState != StateMask.Disable);
			m_StateMask = newState;
		}

		public void PopView()
		{
			if (_clickBackCallBack != null)
			{
				_clickBackCallBack();
			}
			else
			{
				LayerManager.CloseLayer();
			}
		}

		private void Init()
		{
			RefreshHead();
			CreatePlayerName();
			if (AppearanceNum != null)
			{
				ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(120607);
				AppearanceNum.text = (item != null) ? item.num.ToString() : "0";
			}
			if (CoinNum != null)
			{
				ItemModel.Item item2 = Singleton<ItemModel>.Ref().GetItem(120600);
				CoinNum.text = (item2 != null) ? item2.num.ToString() : "0";
			}
			if (DiamondNum != null)
			{
				ItemModel.Item item3 = Singleton<ItemModel>.Ref().GetItem(120601);
				DiamondNum.text = (item3 != null) ? item3.num.ToString() : "0";
			}
			RefreshCardExchangeInfo();
			RefreshDrawCardInfo();
		}

		public void SetTitle(string title)
		{
			if (!(TextTitle != null))
			{
				return;
			}
			if (string.IsNullOrEmpty(title))
			{
				TextTitle.gameObject.SetActive(false);
				ImgChangeName.gameObject.SetActive(false);
			}
			else
			{
				TextTitle.text = title;
				TextTitle.gameObject.SetActive(true);
				ImgChangeName.gameObject.SetActive(_chickChanName != null);
			}
		}

		private void SetAppearanceIconActive(bool active = true)
		{
			if (AppearanceNum != null && AppearanceNum.transform.parent.gameObject.activeSelf != active)
			{
				AppearanceNum.transform.parent.gameObject.SetActive(active);
			}
		}

		private void RefreshHead()
		{
			PlayerModel.Base baseInfo = Singleton<PlayerModel>.Ref().BaseInfo;
			if (_playerAvatar == null)
			{
				_playerAvatar = UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", AvatarTrans);
				_playerAvatar.SetClickAction(delegate
				{
					OnClickProfile();
				});
			}
			_playerAvatar.Init(Singleton<PlayerModel>.Ref().BaseInfo.avatarID, Singleton<PlayerModel>.Ref().BaseInfo.avatarFrameID);
		}

		private void RefreshCardExchangeInfo()
		{
			if (ExchangeCounts != null)
			{
				for (int i = 1; i - 1 < ExchangeCounts.Length; i++)
				{
					RefreshCardExchangeInfo(i);
				}
			}
		}

		private void RefreshCardExchangeInfo(int rarity)
		{
			int num = 0;
			if (rarity - 1 >= 0 && ExchangeCounts != null && ExchangeCounts.Length >= rarity)
			{
				int cardExchangeLeftCount = Singleton<MomentModel>.Ref().CardExchangeModel.GetCardExchangeLeftCount(rarity);
				num = Singleton<MomentModel>.Ref().CardExchangeModel.GetCardExchangeLimitCount(rarity);
				ExchangeCounts[rarity - 1].text = cardExchangeLeftCount + "/" + num.ToString();
			}
		}

		private void TryGetCardExchangeCount(Constant.CardRarity cardRarity, out int limitCount, out int exchangeNum)
		{
			limitCount = Singleton<MomentModel>.Ref().CardExchangeModel.GetCardExchangeLimitCount((int)cardRarity);
			exchangeNum = 0;
			Cfg_GlobalConfig_JsonData globalConfig = LoadConfigMgr.GetGlobalConfig("friendCardChangeNum");
			if (globalConfig != null && !string.IsNullOrEmpty(globalConfig.value))
			{
				string[] array = globalConfig.value.Split(';');
				if (array.Length >= (int)cardRarity)
				{
					int.TryParse(array[(int)(cardRarity - 1)], out exchangeNum);
				}
			}
		}

		public void SetCoin(int num)
		{
			CoinNum.text = num.ToString();
		}

		private void SetTalentStoneActive(bool active = true)
		{
			if (TalentStoneObj != null && TalentStoneObj.activeSelf != active)
			{
				TalentStoneObj.SetActive(active);
			}
		}

		private void SetTalentStoneNum(int num)
		{
			if (TalentStoneNum != null)
			{
				TalentStoneNum.text = num.ToString();
			}
		}

		private void RefreshDrawCardInfo()
		{
			ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(120608);
			KeyNums[0].text = (item != null) ? item.num.ToString() : "0";
			ItemModel.Item item2 = Singleton<ItemModel>.Ref().GetItem(120637);
			KeyNums[1].text = (item2 != null) ? item2.num.ToString() : "0";
		}

		private void OnClickResIcon(TipType type)
		{
			int limitCount = 0;
			int exchangeNum = 0;
			int limitCount2 = 0;
			int exchangeNum2 = 0;
			int limitCount3 = 0;
			int exchangeNum3 = 0;
			string itemName = string.Empty;
			string text = string.Empty;
			int id;
			switch (type)
			{
			case TipType.Cheese:
				text = Singleton<PlayerController>.Ref().GetCheeseTipsInfo();
				id = 120604;
				break;
			case TipType.Appearance:
				id = 120607;
				break;
			case TipType.Coin:
				id = 120600;
				break;
			case TipType.Diamond:
				id = 120601;
				break;
			case TipType.GoldCard:
				itemName = LanguageMgr.LanguageUI("UI_Lobby_MainLayer_TopBars_Prefab_6");
				TryGetCardExchangeCount(Constant.CardRarity.Gold, out limitCount, out exchangeNum);
				text = GetCardExchangeTips(itemName, limitCount, exchangeNum);
				UITools.ShowItemTips(itemName, text, 1);
				return;
			case TipType.SilverCard:
				itemName = LanguageMgr.LanguageUI("UI_Lobby_MainLayer_TopBars_Prefab_7");
				TryGetCardExchangeCount(Constant.CardRarity.Silver, out limitCount2, out exchangeNum2);
				text = GetCardExchangeTips(itemName, limitCount2, exchangeNum2);
				UITools.ShowItemTips(itemName, text, 1);
				return;
			case TipType.CopperCard:
				itemName = LanguageMgr.LanguageUI("UI_Lobby_MainLayer_TopBars_Prefab_8");
				TryGetCardExchangeCount(Constant.CardRarity.Copper, out limitCount3, out exchangeNum3);
				text = GetCardExchangeTips(itemName, limitCount3, exchangeNum3);
				UITools.ShowItemTips(itemName, text, 1);
				return;
			case TipType.DrawCardKey1:
				id = 120608;
				break;
			case TipType.DrawCardKey2:
				id = 120637;
				break;
			case TipType.TalentStone:
				itemName = LanguageMgr.LanguageUI("HeroTalent_currency_name");
				text = LanguageMgr.LanguageUI("HeroTalent_currency_desc");
				UITools.ShowItemTips(itemName, text, 1);
				return;
			default:
				UITools.ShowItemTips(itemName, text, 1);
				return;
			}
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(id);
			if (config != null)
			{
				itemName = config.itemName;
				if (string.IsNullOrEmpty(text))
				{
					text = config.itemDesc;
				}
			}
			UITools.ShowItemTips(itemName, text, 1);
		}

		public string GetCardExchangeTips(string itemName, int limitCount, int exchangeNum)
		{
			return string.Format(LanguageMgr.LanguageUI("UI_Lobby_MainLayer_TopBars_Prefab_9"), limitCount.ToString(), itemName, exchangeNum.ToString());
		}

		public void OnClickScoreInMarket()
		{
			ScoreInMarket.Instance.GotoScoreInMarket(true);
		}

		public void OnClickBack()
		{
			if (_onPreBack == null || !_onPreBack())
			{
				PopView();
			}
		}

		public void OnClickChangeName()
		{
			// PORT?: the original tests _clickBackCallBack (0x150) but invokes _chickChanName (0x158); kept as compiled
			if (_clickBackCallBack != null)
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString());
				_chickChanName();
			}
		}

		public void OnClickMail()
		{
			Singleton<MailController>.Ref().ShowMailLayer();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Idle);
		}

		public void OnClickGuild()
		{
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_NewMainUI_Tips_Guild_Unopened"));
		}

		public void OnClickCircle()
		{
			Intent intent = new Intent(LayerType.CircleLayer);
			intent.SetAction(1034);
			Bundle bundle = new Bundle();
			bundle.PutInt("TabType", 3);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void OnClickSocial()
		{
			FriendController.ShowSocialLayer();
		}

		public void OnClickProfile()
		{
			Singleton<PlayerController>.Ref().ShowProfile(Singleton<PlayerModel>.Ref().AccountInfo.userId);
			Singleton<PlayerController>.Ref().OnReq1618(1);
		}

		public void OnClickNotice()
		{
			Singleton<NoticeController>.Ref().ShowNoticeLayer();
		}

		public void OnClickSign()
		{
		}

		public void OnClickSetting()
		{
			Singleton<PlayerController>.Ref().ShowSettingsLayer();
		}

		public void OnClickOtherBtn()
		{
			BtnOtherObj.gameObject.SetActive(!BtnOtherObj.activeSelf);
		}

		public void OnClickVideo()
		{
			string value = string.Empty;
			string text = UniClipboard.GetText();
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
				value = ((array != null) ? Array.Find(array, (string s) => !s.StartsWith("#")) : string.Empty);
			}
			PopupMoreOptions(false);
			Intent intent = new Intent(LayerType.UI_WatchVideo_Layer);
			intent.SetAction(148);
			Bundle extras = new Bundle().PutString("Code", value);
			intent.PutExtras(extras);
			LayerManager.ShowLayer(intent);
		}

		public void OnClickEnterRankA()
		{
			Singleton<RankController>.Ref().ShowRankLayer(0);
		}

		public void OnClickCustomer()
		{
			Singleton<PlayerController>.Ref().ShowCustomer(true);
			if (Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.ClientDealNotify) >= 1)
			{
				Singleton<RedPointController>.Ref().OnSyncStateRedPosProto(RedPosType.ClientDealNotify, 0, 1, null);
			}
		}

		public void OnClickEnterRule()
		{
			Intent intent = new Intent(LayerType.UI_Rule_Dialog_Prefab);
			intent.SetAction(148);
			LayerManager.ShowLayer(intent);
		}

		public void OnClickEnterCdKey()
		{
			Intent intent = new Intent(LayerType.UI_MainLobby_CdKey_Prefab);
			intent.SetAction(148);
			LayerManager.ShowLayer(intent);
		}

		public void OnClickEnterDevelop()
		{
			UITools.ShowScrollDialog(LanguageMgr.LanguageUI("UI_Common_Setting_Prefab_25"), LanguageMgr.LanguageUI("UI_Common_Setting_Prefab_26"), null, "", TextAnchor.UpperCenter);
		}

		private void DevelopItemUI()
		{
			Cfg_GlobalConfig_JsonData globalConfig = LoadConfigMgr.GetGlobalConfig("settingDevelopInfo");
			string text = (globalConfig != null) ? globalConfig.value : null;
			if (DevelopInfo != null)
			{
				DevelopInfo.SetActive(!string.IsNullOrEmpty(text) && text.Equals("1"));
			}
		}

		public void OnClickCloseOther()
		{
			PopupMoreOptions(false);
		}

		private void PopupMoreOptions(bool popup = true)
		{
			if (BtnOtherObj != null && BtnOtherObj.activeSelf != popup)
			{
				BtnOtherObj.SetActive(popup);
			}
		}

		private void RefreshPlayerInfo(params object[] param)
		{
			if (param == null || param.Length != 3)
			{
				Init();
				return;
			}
			string audioEndName = string.Empty;
			int num = (int)param[0];
			int num2 = (int)param[1];
			int num3 = (int)param[2];
			string text = string.Empty;
			string text2;
			switch (num)
			{
			case 120607:
				text2 = "PlayerController.RefreshPlayerAppearance";
				audioEndName = "RainbowFragmentsRaiseEnd";
				text = "RainbowFragmentsRaise";
				break;
			case 120601:
				text2 = "PlayerController.RefreshPlayerDiamond";
				audioEndName = "DiamondsRaiseEnd";
				text = "DiamondsRaise";
				break;
			case 120600:
				text2 = "PlayerController.RefreshPlayerCoin";
				audioEndName = "GoldCoinRaiseEnd";
				text = "GoldCoinRaise";
				break;
			default:
				text2 = text;
				break;
			}
			if (string.IsNullOrEmpty(text2))
			{
				Init();
				return;
			}
			if (num3 >= 1 && _parentBaseLayer != null && _parentBaseLayer.GetUIRootCanvas().enabled)
			{
				FmodComponent.Instance.PlayLoopAudioByKey(text, 1.188f, delegate
				{
					FmodComponent.Instance.PlayAudioByKey(audioEndName);
				});
			}
			UITools.DispatchMessage(text2, 1.25f, num2);
		}

		private void RefreshPlayerCoin(params object[] param)
		{
			float num = (float)param[0];
			int num2 = (int)param[1];
			Debug.Log(string.Format("RefreshPlayerCoin playTime:{0}, toNum:{1} ", num, num2));
			CoinNumAnim.Do(CoinNum, num, num2);
		}

		private void RefreshPlayerDiamond(params object[] param)
		{
			float num = (float)param[0];
			int num2 = (int)param[1];
			Debug.Log(string.Format("RefreshPlayerDiamond playTime:{0}, toNum:{1} ", num, num2));
			DiamondNumAnim.Do(DiamondNum, num, num2);
		}

		private void RefreshPlayerAppearance(params object[] param)
		{
			float num = (float)param[0];
			int num2 = (int)param[1];
			Debug.Log(string.Format("RefreshPlayerAppearance playTime:{0}, toNum:{1} ", num, num2));
			SetAppearanceIconActive();
			AppearanceNumAnim.Do(AppearanceNum, num, num2);
		}

		private void ShowPlayerAppearance(params object[] param)
		{
			SetAppearanceIconActive();
		}

		private void OnRefreshUnlockFuncEvent(params object[] param)
		{
		}

		private void OnChangeNameEvent(params object[] param)
		{
			CreatePlayerName();
		}

		private void OnChangeAvatarEvent(params object[] param)
		{
			RefreshHead();
		}

		private void OnAvatarRedPointRefreshEvent(params object[] param)
		{
			if (!(BtnRoot == null) && BtnRoot.activeSelf)
			{
				Singleton<RedPointController>.Ref().CreateRedPoint(AvatarRedPoint, "Lobby.PlayerInfo");
				Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.PlayerInfo");
			}
		}

		private void OnFriendRedPointRefreshEvent(params object[] param)
		{
			if (!(BtnRoot == null) && BtnRoot.activeSelf)
			{
				Singleton<RedPointController>.Ref().CreateRedPoint(FriendRedPointTran, "Lobby.Friend");
				Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Friend");
			}
		}

		private void OnCircleRedPointRefreshEvent(params object[] param)
		{
			if (!(BtnRoot == null) && BtnRoot.activeSelf)
			{
				Singleton<RedPointController>.Ref().CreateRedPoint(CircleRedPointTran, "Lobby.Cicle");
				Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Cicle");
			}
		}

		private void RefreshMailRedPoint(params object[] param)
		{
			if (!(BtnRoot == null) && BtnRoot.activeSelf)
			{
				Singleton<RedPointController>.Ref().CreateRedPoint(MailRedPointTran, "Lobby.Setting.Mail");
				Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Setting.Mail");
			}
		}

		private void RefreshNoticeRedPoint(params object[] param)
		{
			if (!(BtnRoot == null) && BtnRoot.activeSelf)
			{
				Singleton<RedPointController>.Ref().CreateRedPoint(NoticeRedPointTran, "Lobby.Setting.Notice");
				Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Setting.Notice");
			}
		}

		private void OnRefrshMainUIRedPointEvent(params object[] param)
		{
			OnCircleRedPointRefreshEvent();
		}

		private void OnCardExchangeCountChangedEvent(params object[] param)
		{
			if (param == null || param.Length == 0)
			{
				RefreshCardExchangeInfo();
				return;
			}
			PlayerModel.CoolDown coolDown = param[0] as PlayerModel.CoolDown;
			RefreshCardExchangeInfo(Singleton<PlayerModel>.Ref().GetRarityByCardExchangeKey(coolDown.what));
		}

		private void OnRefreshFriendOnlineEvent(params object[] param)
		{
			if (!(FriendOnlineText == null))
			{
				int onlineFriendNum = Singleton<FriendModel>.Ref().GetOnlineFriendNum();
				FriendOnlineText.text = string.Format("{0}", onlineFriendNum);
			}
		}

		private void OnSwitchHeroEvent(params object[] param)
		{
			int num = (int)param[0];
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(num);
			if (config != null)
			{
				TalentStoneIcon.sprite = UITools.LoadObject<Sprite>(config.avatarIcon);
				CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(config.para1);
				int num2 = Mathf.Max(0, (baseCard != null) ? (baseCard.rare - 1) : 0);
				TalentStoneRarityIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.TalentStoneRarityIcon[num2]));
			}
			ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(num);
			SetTalentStoneActive(item != null);
			SetTalentStoneNum((item != null) ? item.num : 0);
		}

		private void OnPlayerTalentStoneNumChangedEvent(params object[] param)
		{
			if (param != null && param.Length == 3)
			{
				SetTalentStoneNum((int)param[1]);
			}
		}

		private void OnPaymentCallbackEvent(params object[] param)
		{
			CreatePlayerName();
		}

		private void RefreshBtnRootRedPoint()
		{
			OnCircleRedPointRefreshEvent();
			OnFriendRedPointRefreshEvent();
			RefreshMailRedPoint();
			RefreshNoticeRedPoint();
			OnAvatarRedPointRefreshEvent();
			OnRefreshCustomerServiceFeedbackRedPoint();
			RefreshSettingsRedPoint();
		}

		private void OnRefreshCustomerServiceFeedbackRedPoint(params object[] param)
		{
			if (!(BtnRoot == null) && BtnRoot.activeSelf)
			{
				Singleton<RedPointController>.Ref().CreateRedPoint(CustomerRedPointTran, "Lobby.Setting.CustomerServiceFeedback");
				Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Setting.CustomerServiceFeedback");
			}
		}

		private void RefreshSettingsRedPoint(params object[] param)
		{
			if (!(BtnRoot == null) && BtnRoot.activeSelf)
			{
				Singleton<RedPointController>.Ref().CreateRedPoint(SettingsRedPointTran, "Lobby.Setting");
				Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Setting");
			}
		}

		public void StartCheeseEvent()
		{
			_cheeseEventRun = true;
		}

		public void StopCheeseEvent()
		{
		}

		private void Update()
		{
			if (_cheeseEventRun && Time.realtimeSinceStartup - _lastCheckTime > _checkTimeInterval)
			{
				_lastCheckTime = Time.realtimeSinceStartup;
				Singleton<PlayerController>.Ref().SendRefreshCheese();
			}
		}

		private void CreatePlayerName()
		{
			if (Singleton<PlayerModel>.Ref().AccountInfo != null)
			{
				PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, Singleton<PlayerModel>.Ref().AccountInfo.nickname, Singleton<PlayerModel>.Ref().AccountInfo.userId, 18, "#CC8F52");
			}
		}

		private void OnReleasePlayerNameBase()
		{
			PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
			_playerNameBase = null;
		}
	}
}

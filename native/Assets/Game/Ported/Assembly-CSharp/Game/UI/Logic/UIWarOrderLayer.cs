// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIWarOrderLayer incl. <>c, <>c__DisplayClass96_0/102_0/103_0,
// <InitRewardsListViewCo>d__72, <JumpToLatestItemViewGo>d__75 and the lambdas). All ported.
using System;
using System.Collections;
using DG.Tweening;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.SDK;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using SuperScrollView;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIWarOrderLayer : BaseLayer
	{
		public Transform TopBarsTrans;

		public Image TopBgImg;

		public Text LevelTipsTxt;

		public Text LevelTxt;

		public Image LevelProgressBar;

		public Text LevelProgressTxt;

		public Text YearTxt;

		public TextMeshProUGUI MonthTxt;

		public GameObject TimeObj;

		public GameObject ExtraCheeseAwardObj;

		public Text CountDownTxt;

		public GameObject ForPayPassIcon_Unactivated;

		public Image ForPayPassIcon_Activated;

		public Text ForPayPassTxt;

		public GameObject LeftJumpButton;

		public GameObject RightJumpButton;

		public LoopListView LoopListView;

		public RectTransform ContentTrans;

		public GameObject LeftBound;

		public GameObject RightBound;

		public ScrollRect ScrollRect;

		public UIWarOrderItem SpecWarOrderItem;

		public Image DiamondIcon;

		public Image CheeseIcon;

		public Image BtnIcon;

		public RectTransform NextSeasonTimeRect;

		public Text TxtMaxLv;

		private const string COMMON_CHEESE_PATH = "UI_Common_Icon_Cheese_Little";

		private const string COMMON_DIAMOND_PATH = "UI_Common_Icon_Diamond1";

		private const string COMMON_BTN_PATH = "UI_Common_NewBTN1";

		private const string UI_BATTLEPASS_REWARD_ITEM_SMALL = "UI_BattlePass_RewardItem_Small";

		private const string UI_BATTLEPASS_REWARD_ITEM_BIG = "UI_BattlePass_RewardItem_Big";

		private const int PASS_RECHARGE_ID = -1000;

		private const int COUNTING_REPEAT_RATE = 600;

		private const float SCROLL_VELOCITY_THRESHOLD = 0.01f;

		private ActiveTaskModel _activeTaskModel;

		private Game.Model.Active _curActive;

		private bool _isLevelTipsToggleOn;

		private float _lastAnchoredPosX;

		private float _lastTime;

		private Product _product;

		private UIMainUITopBars _topBars;

		private int _recordIndex;

		private int _direction;

		private int _weeklyExpLimit;

		private int _buyBattlePassLv;

		private float _scrollBarValue;

		private int _globalExtraCheeseAwardNum;

		private Vector2 maxLvTimePos = new Vector2(0f, 40f);

		private void Awake()
		{
			_activeTaskModel = Singleton<ActiveTaskModel>.Ref();
			_curActive = _activeTaskModel.curActive;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("cheeseWeeklyLimit").value, out _weeklyExpLimit);
			int.TryParse(LoadConfigMgr.GetGlobalConfig("buyBattlePassLv").value, out _buyBattlePassLv);
			int.TryParse(LoadConfigMgr.GetGlobalConfig("cheeseNumForExtraReward").value, out _globalExtraCheeseAwardNum);
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopBarsTrans, LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_9"), UIMainUITopBars.StateMask.BtnBack | UIMainUITopBars.StateMask.AllResources, OnViewWillDismiss);
			}
		}

		private bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(508);
			return false;
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			bool flag = false;
			if (intent != null && intent.GetExtras() != null)
			{
				flag = intent.GetExtras().GetBool("CallBuyBattlePass");
			}
			Reset();
			InitUI();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.BattlePass);
			if (flag)
			{
				OnBuyBattlePassClicked();
			}
		}

		public override void OnResume()
		{
			base.OnResume();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.BattlePass);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_product = null;
			_activeTaskModel = null;
			_curActive = null;
			CancelInvoke("RefreshCountDownText");
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("SDK_Event_PayCallback", OnPaymentCallbackEvent);
			UITools.ReceiveMessage("ActiveTaskController.OnRefreshTotalExp", OnRefreshActiveTotalExp);
			UITools.ReceiveMessage("Rsp2061", OnRsp2061);
			UITools.ReceiveMessage("BattleReconnectController.ReconnectEvent", OnRsp2061);
			UITools.ReceiveMessage("Rsp2070", OnRsp2070);
			UITools.ReceiveMessage("Rsp2064", OnRsp2064);
			UITools.ReceiveMessage("Rsp2065", OnRsp2065);
			UITools.ReceiveMessage("Rsp2066", OnRsp2066);
			UITools.ReceiveMessage("Rsp2072", OnRsp2072);
		}

		private void InitUI()
		{
			if (_activeTaskModel != null && _activeTaskModel.curActive != null && base.transform.gameObject.activeSelf)
			{
				SetLevel(_activeTaskModel.curActive.level, _activeTaskModel.curActive.lvExp);
				CancelInvoke("RefreshCountDownText");
				InvokeRepeating("RefreshCountDownText", 0f, 600f);
				SetForPayPassState(_activeTaskModel.curActive.pState);
				if (LoopListView.IsListViewInited)
				{
					RefreshRewardsListView();
				}
				else
				{
					InitRewardsListViewAsync();
				}
				ShowResetPromptIfNeed();
				SetSeasonBg();
				SetCommonIcon();
			}
		}

		private void Reset()
		{
			_lastAnchoredPosX = 0f;
			SetLeftJumpButtonActive(false);
			SetRightJumpButtonActive(false);
			SetSpecWarOrderData(null);
		}

		private Cfg_ActiveSeason_JsonData GetActiveSeasonCfg(int month)
		{
			// The original looks up _curActive.month; the parameter is unused there too.
			Cfg_ActiveSeason_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveSeason_Json.json") as Cfg_ActiveSeason_JsonReader).DataInFile.TryGetValue(_curActive.month, out value);
			return value;
		}

		private void SetSeasonBg()
		{
			int result = 0;
			string assetName = string.Empty;
			Cfg_ActiveSeason_JsonData activeSeasonCfg = GetActiveSeasonCfg(_curActive.month);
			if (activeSeasonCfg != null)
			{
				int.TryParse(activeSeasonCfg.markVisible, out result);
				assetName = activeSeasonCfg.bgImg;
				YearTxt.text = activeSeasonCfg.year.ToString();
				MonthTxt.text = string.Format(LanguageMgr.LanguageUI("UI_BattlePass_Tips02"), activeSeasonCfg.month);
				SetTimeObjShow(result == 1);
			}
			TopBgImg.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(assetName);
		}

		private void SetTimeObjShow(bool show)
		{
			if (TimeObj != null && TimeObj.activeSelf != show)
			{
				TimeObj.SetActive(show);
			}
		}

		private void SetLevel(int level, int exp)
		{
			LevelTxt.text = level.ToString();
			int num;
			float fillAmount;
			if (_activeTaskModel == null)
			{
				num = 0;
				fillAmount = 0f;
			}
			else
			{
				num = _activeTaskModel.GetLevelUpExp(level + 1);
				if (num == 0)
				{
					LevelTxt.text = (level - 1).ToString();
				}
				if (num > 0)
				{
					fillAmount = (float)exp / (float)num;
				}
				else
				{
					fillAmount = (float)(_activeTaskModel.curActive.allExp % _globalExtraCheeseAwardNum) / (float)_globalExtraCheeseAwardNum;
				}
			}
			LevelProgressBar.fillAmount = fillAmount;
			if (num > 0)
			{
				LevelProgressTxt.text = string.Format("{0}/{1}", exp, num);
			}
			else
			{
				LevelProgressTxt.text = string.Format("{0}/{1}", _activeTaskModel.curActive.allExp % _globalExtraCheeseAwardNum, _globalExtraCheeseAwardNum);
			}
			LevelTipsTxt.text = "";
			TxtMaxLv.text = "";
			NextSeasonTimeRect.anchoredPosition = (num > 0) ? Vector2.zero : maxLvTimePos;
			ExtraCheeseAwardObj.SetActive(num < 1);
			LevelTxt.transform.parent.gameObject.SetActive(num > 0);
		}

		private void SetCommonIcon()
		{
			CheeseIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("UI_Common_Icon_Cheese_Little"));
			if (_curActive.level < Cfg_ActiveSeason_JsonReader.GetActiveLevelLimit(_curActive.month))
			{
				DiamondIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("UI_Common_Icon_Diamond1"));
				BtnIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("UI_Common_NewBTN1"));
				Cfg_ActiveSeason_JsonData activeSeasonCfg = GetActiveSeasonCfg(_curActive.month);
				BtnIcon.gameObject.SetActive(activeSeasonCfg.canBuyCheese == 1);
			}
			else
			{
				BtnIcon.gameObject.SetActive(false);
			}
		}

		private void SetLevelTipsToggleOn(bool on)
		{
		}

		private string GetLevelTips()
		{
			TimeTools.ConvertToDateTime(Singleton<TimeTools>.Ref().GetServerTime());
			int num = 0;
			Cfg_ActiveLevel_JsonReader cfg_ActiveLevel_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveLevel_Json.json") as Cfg_ActiveLevel_JsonReader;
			if (cfg_ActiveLevel_JsonReader != null)
			{
				foreach (Cfg_ActiveLevel_JsonData value in cfg_ActiveLevel_JsonReader.DataInFile.Values)
				{
					if (num < value.activeLv)
					{
						num = value.activeLv;
					}
				}
			}
			return string.Format(LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_2"), num);
		}

		private void SetLevelUpRewards(int rewardsCount)
		{
		}

		private void RefreshCountDownText()
		{
			int days = 0;
			int hours = 0;
			int minutes = 0;
			if (_curActive != null && TimeTools.Convert(_activeTaskModel.GetActiveSeasonEndData(_curActive.month), out days, out hours, out minutes) && CountDownTxt != null)
			{
				CountDownTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_6"), days, hours);
			}
		}

		private void ShowResetPromptIfNeed()
		{
			if (_curActive != null && _curActive.resetPrompt)
			{
				UITools.ShowConfirm(LanguageMgr.LanguageUI("system_1"), LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_13"), LanguageMgr.LanguageUI("system_11"), delegate
				{
					Singleton<ActiveTaskController>.Ref().OnReq2067();
				}, null, null, "");
			}
		}

		private void SetForPayPassState(bool activated)
		{
			ForPayPassIcon_Activated.enabled = activated;
			ForPayPassIcon_Unactivated.SetActive(!activated);
			string text = string.Empty;
			if (_curActive.payState == 1)
			{
				text = "UI_Lobby_BattlePass_Prefab_10";
			}
			else
			{
				text = (_curActive.payState == 2) ? "UI_BattlePass_CollectGold" : string.Empty;
			}
			ForPayPassTxt.text = LanguageMgr.LanguageUI(activated ? text : "UI_Lobby_BattlePass_Prefab_11");
		}

		private void SetJumpButtonActive(bool active)
		{
			SetLeftJumpButtonActive(active);
			SetRightJumpButtonActive(active);
		}

		private void SetLeftJumpButtonActive(bool active)
		{
			if (LeftJumpButton != null && LeftJumpButton.activeSelf != active)
			{
				LeftJumpButton.SetActive(active);
			}
		}

		private void SetRightJumpButtonActive(bool active)
		{
			if (RightJumpButton != null && RightJumpButton.activeSelf != active)
			{
				RightJumpButton.SetActive(active);
			}
		}

		private void InitRewardsListViewAsync()
		{
			StopCoroutine("DelaySettingItemPosition");
			StopCoroutine("InitRewardsListViewCo");
			StartCoroutine("InitRewardsListViewCo");
		}

		private IEnumerator InitRewardsListViewCo()
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			InitRewardsListView();
		}

		private void InitRewardsListView()
		{
			LoopListView.ClearSnapData();
			LoopListView.InitListView(GetTotalItemDataCount() + 1, OnGetItemByIndex);
			JumpToLatestItem();
			SetLeftJumpButtonActive(false);
			SetRightJumpButtonActive(false);
			SetSpecViewData();
		}

		private void RefreshRewardsListView()
		{
			LoopListView.SetListItemCount(GetTotalItemDataCount() + 1);
			LoopListView.RefreshAllShownItem();
			StopCoroutine("JumpToLatestItemViewGo");
			StartCoroutine("JumpToLatestItemViewGo");
		}

		private IEnumerator JumpToLatestItemViewGo()
		{
			yield return new WaitForEndOfFrame();
			JumpToLatestItem();
			SetLeftJumpButtonActive(false);
			SetRightJumpButtonActive(false);
			SetSpecViewData();
		}

		private void JumpToLatestItem(bool onClickBtn = false)
		{
			int latestItemIndex = GetLatestItemIndex();
			if (LoopListView != null && !onClickBtn)
			{
				LoopListView.MovePanelToItemIndex(latestItemIndex, 0f);
			}
			else
			{
				ScrollToArea(latestItemIndex);
			}
		}

		private void ScrollToArea(int index, bool animated = true, Action callback = null)
		{
			if (!(ScrollRect == null) && !(LoopListView == null) && LoopListView.ShownItemCount != 0)
			{
				ScrollRect.StopMovement();
				RectTransform content = ScrollRect.content;
				RectTransform component = LoopListView.ShowItemList[0].transform.GetComponent<RectTransform>();
				float num = content.rect.width - LoopListView.ViewPortWidth;
				float num2 = component.anchoredPosition.x + (float)(index - LoopListView.ShowItemList[0].ItemIndex) * 142f;
				if (num2 > num)
				{
					num2 = num;
				}
				content.DOAnchorPosX(0f - num2, animated ? 0.4f : 0f, false).SetEase(Ease.OutQuad).OnComplete(delegate
				{
					SetLeftJumpButtonActive(false);
					SetRightJumpButtonActive(false);
				});
			}
		}

		private bool IsReachMaxRewardLevel()
		{
			if (_activeTaskModel == null)
			{
				return false;
			}
			return _activeTaskModel.IsReachMaxRewardLevel();
		}

		private int GetLatestItemIndex()
		{
			if (_activeTaskModel == null)
			{
				return 0;
			}
			return Mathf.Max(_activeTaskModel.GetLatestRewardItemIndex(), 0);
		}

		private int GetTotalItemDataCount()
		{
			if (_activeTaskModel == null || _activeTaskModel.levelRewardList == null)
			{
				return 0;
			}
			return _activeTaskModel.levelRewardList.Count;
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			int totalItemDataCount = GetTotalItemDataCount();
			if (index < 0 || totalItemDataCount < index)
			{
				return null;
			}
			return SetLoopListItemData(listView, index);
		}

		private LoopListViewItem SetLoopListItemData(LoopListView listView, int index)
		{
			if (GetTotalItemDataCount() == index)
			{
				LoopListViewItem loopListViewItem = listView.NewListViewItem("UI_WarOrder_ExtraItem");
				UIWarOrderExtraItem component = loopListViewItem.GetComponent<UIWarOrderExtraItem>();
				if (component == null)
				{
					return null;
				}
				component.InitExtraAward();
				return loopListViewItem;
			}
			LoopListViewItem loopListViewItem2 = listView.NewListViewItem("UI_WarOrder_Item");
			UIWarOrderItem component2 = loopListViewItem2.GetComponent<UIWarOrderItem>();
			if (component2 == null)
			{
				return null;
			}
			ActiveTaskModel.ActiveLevelReward activeLevelReward = _activeTaskModel.levelRewardList[index];
			if (activeLevelReward == null)
			{
				return null;
			}
			component2.Init(activeLevelReward, 0);
			return loopListViewItem2;
		}

		private void SetSpecViewData()
		{
			float num = 1000f;
			foreach (LoopListViewItem showItem in LoopListView.ShowItemList)
			{
				if (showItem.gameObject.activeSelf)
				{
					showItem.GetComponent<RectTransform>();
					float num2 = Mathf.Abs(RightBound.transform.position.x - showItem.transform.position.x);
					if (num > num2)
					{
						num = num2;
						SetSpecImgAndTxt(GetSpecImgIndex(showItem.ItemIndex));
					}
				}
			}
		}

		private int GetSpecImgIndex(int itemIndex)
		{
			int num = (itemIndex + 10) / 10 * 10;
			if (num <= 10)
			{
				return 10;
			}
			return num;
		}

		private void SetSpecImgAndTxt(int index)
		{
			try
			{
				if (_recordIndex != index)
				{
					_recordIndex = index;
					SetSpecWarOrderData((GetTotalItemDataCount() < index) ? null : _activeTaskModel.levelRewardList[_recordIndex - 1]);
				}
			}
			catch (Exception)
			{
			}
		}

		private void SetSpecWarOrderData(ActiveTaskModel.ActiveLevelReward activeLevelReward)
		{
			if ((bool)SpecWarOrderItem)
			{
				SpecWarOrderItem.Init(activeLevelReward, 1);
			}
		}

		private void SetJumpButtonPosition()
		{
			switch (CheckTargetItemPosition())
			{
			case -1:
				SetLeftJumpButtonActive(true);
				break;
			case 1:
				SetRightJumpButtonActive(true);
				break;
			default:
				SetLeftJumpButtonActive(false);
				SetRightJumpButtonActive(false);
				break;
			}
		}

		private int CheckTargetItemPosition()
		{
			int latestItemIndex = GetLatestItemIndex();
			LoopListViewItem shownItemByItemIndex = LoopListView.GetShownItemByItemIndex(latestItemIndex);
			if (shownItemByItemIndex != null)
			{
				RectTransform component = shownItemByItemIndex.GetComponent<RectTransform>();
				if (component.position.x >= RightBound.transform.position.x)
				{
					return 1;
				}
				if (!(component.position.x <= LeftBound.transform.position.x))
				{
					return 0;
				}
				return -1;
			}
			LoopListViewItem shownItemByIndex = LoopListView.GetShownItemByIndex(0);
			int num = (shownItemByIndex != null) ? shownItemByIndex.ItemIndex : 0;
			if (latestItemIndex < num)
			{
				return -1;
			}
			return 1;
		}

		private void OnItemRewardStateChanged(int level, int awardType)
		{
			if (_activeTaskModel == null)
			{
				return;
			}
			int levelRewardIndex = _activeTaskModel.GetLevelRewardIndex(level);
			if (levelRewardIndex == -1 || LoopListView == null)
			{
				return;
			}
			LoopListViewItem shownItemByItemIndex = LoopListView.GetShownItemByItemIndex(levelRewardIndex);
			if (shownItemByItemIndex != null)
			{
				UIWarOrderItem uIWarOrderItem = shownItemByItemIndex as UIWarOrderItem;
				switch (awardType)
				{
				case 2:
					uIWarOrderItem.GoldAwardObj.IsRewardReceived = true;
					break;
				case 1:
					uIWarOrderItem.NormalAwardObj.IsRewardReceived = true;
					break;
				}
				uIWarOrderItem.RemoveGameObjectTag();
			}
		}

		private void OnRefreshWarOrderItem(int level)
		{
			if (_activeTaskModel == null)
			{
				return;
			}
			int levelRewardIndex = _activeTaskModel.GetLevelRewardIndex(level);
			if (levelRewardIndex == -1 || LoopListView == null)
			{
				return;
			}
			LoopListViewItem shownItemByItemIndex = LoopListView.GetShownItemByItemIndex(levelRewardIndex);
			if (shownItemByItemIndex != null)
			{
				UIWarOrderItem uIWarOrderItem = shownItemByItemIndex as UIWarOrderItem;
				uIWarOrderItem.NormalAwardObj.IsRewardReceived = true;
				if (_curActive.pState)
				{
					uIWarOrderItem.GoldAwardObj.IsRewardReceived = true;
				}
			}
		}

		public void OnLevelExpTipsClicked()
		{
			UITools.ShowScrollDialog(LanguageMgr.LanguageUI("UI_BattlePass_TipsTile"), GetLevelTips(), null, "", TextAnchor.UpperLeft);
		}

		public void OnLevelRewardClicked()
		{
		}

		public void OnBuyBattlePassClicked()
		{
			if (!_curActive.pState)
			{
				Intent intent = new Intent(LayerType.UI_BuyWarOrder_Prefab);
				intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
				Bundle bundle = new Bundle();
				bundle.PutInt("WarOrderSeasonID", _curActive.month);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
		}

		private void OnPaymentCallbackEvent(params object[] param)
		{
			_product = _activeTaskModel.GetProductPayData();
			if (param == null || _product == null || param.Length < 2)
			{
				return;
			}
			string text = param[0] as string;
			string text2 = param[1] as string;
			if (!string.IsNullOrEmpty(text2) && text2.Equals(_product.orderId) && "0".Equals(text))
			{
				SetForPayPassState(true);
				Cfg_Recharge_JsonData rechargeConfig = Cfg_Recharge_JsonReader.GetRechargeConfig(-1000);
				string item = (rechargeConfig != null) ? rechargeConfig.name : null;
				TianTiSDKManager.OnBuy(item, (float)_product.currencyNum / 100f, 1, "@last");
				SDKManager.AddSDKEvents("reportPay", (float)_product.currencyNum / 100f, "");
			}
		}

		public void OnJumpButtonClicked()
		{
			JumpToLatestItem(true);
			SetLeftJumpButtonActive(false);
			SetRightJumpButtonActive(false);
		}

		public void OnClickBuyLevel()
		{
			int level = _activeTaskModel.curActive.level;
			int num = _activeTaskModel.GetLevelUpExp(level + 1) - _activeTaskModel.curActive.lvExp;
			if (num < 1)
			{
				return;
			}
			UITools.ShowConfirm(string.Format(LanguageMgr.LanguageUI("UI_BattlePass_Tips04"), _buyBattlePassLv, num, level), delegate
			{
				if (Singleton<ItemModel>.Ref().GetMyDiamond() < _buyBattlePassLv)
				{
					CurrencyType currencyType = CurrencyType.Diamond;
					UITools.ShowConfirm(LanguageMgr.LanguageUI("common_go_to_recharge"), delegate
					{
						UITools.ShowBuyCurrencyDialog(currencyType);
					}, null, null, "");
				}
				else
				{
					Singleton<ActiveTaskController>.Ref().OnReq2070();
				}
				Singleton<PlayerController>.Ref().OnReq1618(507);
			}, null, null, "");
		}

		public void OnScrollValueChanged(Vector2 vector2)
		{
			if (Mathf.Abs(vector2.x - _scrollBarValue) > 0.01f)
			{
				_scrollBarValue = vector2.x;
				SetJumpButtonPosition();
				SetSpecViewData();
			}
		}

		private void OnRefreshActiveTotalExp(params object[] param)
		{
			if (param != null && _curActive != null)
			{
				SetLevel(_activeTaskModel.curActive.level, _activeTaskModel.curActive.lvExp);
				for (int i = 1; i <= _curActive.level; i++)
				{
					OnRefreshWarOrderItem(i);
				}
			}
		}

		private void OnRsp2061(params object[] param)
		{
			if (_curActive != null)
			{
				_activeTaskModel.CreateLevelRewardList(_curActive.month);
			}
			InitUI();
		}

		private void OnRsp2070(params object[] param)
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.ItemGet.ToString(), null, false, true);
			OnRsp2061(param);
		}

		private void OnRsp2064(params object[] param)
		{
			if (param != null && param.Length >= 2)
			{
				int level = (int)param[0];
				OnItemRewardStateChanged(level, (int)param[1]);
			}
		}

		private void ShowActiveAward(RepeatedField<CAwardMsg> awards, int awardLevel, int awardType)
		{
			CAwardMsg cAwardMsg = awards[0];
			if (cAwardMsg.RealAward.Bagitem != null && (cAwardMsg.RealAward.Bagitem.Itemid == 120600 || cAwardMsg.RealAward.Bagitem.Itemid == 120601 || cAwardMsg.RealAward.Bagitem.Itemid == 120607))
			{
				AwardController.RefreshAwardNotDispatchMessage(awards);
				Singleton<ResourceAnimController>.Ref().Play(cAwardMsg);
				OnItemRewardStateChanged(awardLevel, awardType);
				return;
			}
			Singleton<AwardController>.Ref().ShowCommonAward(awards, true, "", true, delegate
			{
				OnItemRewardStateChanged(awardLevel, awardType);
			});
		}

		private void OnRsp2065(params object[] param)
		{
			if (param != null && param.Length >= 6)
			{
				int awardLevel = (int)param[0];
				int awardType = (int)param[1];
				RepeatedField<AwardResult> part = param[2] as RepeatedField<AwardResult>;
				RepeatedField<AwardResult> part2 = param[3] as RepeatedField<AwardResult>;
				RepeatedField<CAwardMsg> awards = param[4] as RepeatedField<CAwardMsg>;
				int multiAwardId = (int)param[5];
				Cfg_ActiveReward_JsonData cfg_ActiveReward_JsonData = Singleton<ActiveTaskModel>.Ref().FindLevelReward(awardLevel, (ActiveTaskModel.AwardType)awardType);
				Singleton<AwardController>.Ref().ShowSegmentedAwards((cfg_ActiveReward_JsonData != null) ? cfg_ActiveReward_JsonData.commonAward : 0, multiAwardId, part, part2, awards, delegate
				{
					OnItemRewardStateChanged(awardLevel, awardType);
					UITools.DispatchMessage("PlayerController.RefreshPlayerInfo", Array.Empty<object>());
				});
			}
		}

		private void OnRsp2066(params object[] param)
		{
			if (_curActive != null)
			{
				SetForPayPassState(_curActive.pState);
			}
			SetLevel(_curActive.level, _curActive.lvExp);
			RefreshRewardsListView();
		}

		private void OnRsp2072(params object[] param)
		{
			LoopListViewItem shownItemByItemIndex = LoopListView.GetShownItemByItemIndex(GetTotalItemDataCount());
			if (shownItemByItemIndex != null)
			{
				(shownItemByItemIndex as UIWarOrderExtraItem).InitExtraAward();
			}
		}
	}
}

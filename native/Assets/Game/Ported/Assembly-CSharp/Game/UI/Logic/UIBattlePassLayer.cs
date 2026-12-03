// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattlePassLayer). All methods ported, incl. <>c (<ShowResetPromptIfNeed>b__36_0),
// the iterators <InitRewardsListViewCo>d__42 / <DelaySettingJumpButtonPosition>d__51, <>c__DisplayClass57_0 (OnBuyBattlePassClicked)
// and <>c__DisplayClass64_0 (OnRsp2065). [Header] strings read from the .so attribute generators.
// The inlined setters UIBattlePassRewardItemBase.activeLevelReward / IsNormalRewardReceived / IsForPayRewardReceived are written as
// property sets; the inlined SetJumpButtonActive(false) (SetLeftJumpButtonActive(false) + SetRightJumpButtonActive(false)) as the call.
// TimeSpan getters in RefreshCountDownText identified from their arm64 code (Days, Hours).
// Payment goes through SDKManager.GetInstance().DoPay (behind it the revival's RevivalSdk); TianTiSDKManager / AddSDKEvents stay calls.
using Tools;
using System;
using System.Collections;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.SDK;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_BattlePass_Prefab")]
	public class UIBattlePassLayer : UIView<UIBattlePassLayer>
	{
		[Header("战令等级")]
		public GameObject LevelObj;

		public GameObject LevelTipsObj;

		public Text LevelTipsTxt;

		public Text LevelTxt;

		public Image LevelProgressBar;

		[Header("战令等级奖励")]
		public GameObject LevelRewardsObj;

		public GameObject LevelRewardsTipsObj;

		public Text LevelRewardsCountTxt;

		[Header("赛季结束倒计时")]
		public Text CountDownTxt;

		[Header("战令特定等级奖励")]
		public GameObject ForPayPassIcon_Unactivated;

		public Image ForPayPassIcon_Activated;

		public Text ForPayPassTxt;

		public GameObject LeftJumpButton;

		public GameObject RightJumpButton;

		public LoopListView LoopListView;

		public RectTransform ContentTrans;

		private const string UI_BATTLEPASS_REWARD_ITEM_SMALL = "UI_BattlePass_RewardItem_Small";

		private const string UI_BATTLEPASS_REWARD_ITEM_BIG = "UI_BattlePass_RewardItem_Big";

		private const int PASS_RECHARGE_ID = -1000;

		private const int COUNTING_REPEAT_RATE = 600;

		private ActiveTaskModel _activeTaskModel;

		private Active _curActive;

		private bool _isLevelTipsToggleOn;

		private float _lastAnchoredPosX;

		private float _lastTime;

		private Product _product;

		protected override void Awake()
		{
			base.Awake();
			_activeTaskModel = Singleton<ActiveTaskModel>.Ref();
			_curActive = _activeTaskModel.curActive;
			if (_curActive != null)
			{
				_activeTaskModel.CreateLevelRewardList(1);
			}
			InitUI();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			Reset();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Idle);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (_activeTaskModel != null)
			{
				_activeTaskModel.Clear();
			}
			_product = null;
			_activeTaskModel = null;
			_curActive = null;
			CancelInvoke("RefreshCountDownText");
		}

		private void InitUI()
		{
			if (_activeTaskModel != null && _activeTaskModel.curActive != null)
			{
				SetLevelTipsToggleOn(false);
				SetLevel(_activeTaskModel.curActive.level, _activeTaskModel.curActive.lvExp);
				CancelInvoke("RefreshCountDownText");
				InvokeRepeating("RefreshCountDownText", 0f, COUNTING_REPEAT_RATE);
				SetForPayPassState(_activeTaskModel.curActive.pState);
				InitRewardsListViewAsync();
				ShowResetPromptIfNeed();
			}
		}

		private void Reset()
		{
			StopCoroutine("DelaySettingJumpButtonPosition");
			_isLevelTipsToggleOn = false;
			_lastAnchoredPosX = 0f;
			SetLevelTipsToggleOn(false);
			SetJumpButtonActive(false);
		}

		private void SetLevel(int level, int exp)
		{
			LevelTxt.text = level.ToString();
			LevelProgressBar.fillAmount = (_activeTaskModel != null) ? ((float)exp / (float)_activeTaskModel.GetLevelUpExp(level)) : 0f;
		}

		private void SetLevelTipsToggleOn(bool on)
		{
			LevelObj.SetActive(!on);
			LevelTipsObj.SetActive(on);
		}

		private void SetLevelTips()
		{
		}

		private void SetLevelUpRewards(int rewardsCount)
		{
			LevelRewardsObj.SetActive(rewardsCount > 0);
			LevelRewardsTipsObj.SetActive(rewardsCount < 1);
			LevelRewardsCountTxt.text = rewardsCount.ToString();
		}

		private void RefreshCountDownText()
		{
			if (_curActive != null)
			{
				DateTime dateTime = TimeTools.ConvertToDateTime(Singleton<TimeTools>.Ref().GetServerTime());
				TimeSpan timeSpan = TimeTools.ConvertToDateTime(_curActive.resetTime) - dateTime;
				int days = timeSpan.Days;
				int hours = timeSpan.Hours;
				if (CountDownTxt != null)
				{
					CountDownTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_6"), days, hours);
				}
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
			ForPayPassTxt.text = LanguageMgr.LanguageUI(activated ? "UI_Lobby_BattlePass_Prefab_10" : "UI_Lobby_BattlePass_Prefab_11");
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
			LoopListView.InitListView(GetTotalItemDataCount(), OnGetItemByIndex);
			LoopListView.mOnBeginDragAction = OnBeginDrag;
			LoopListView.mOnEndDragAction = OnEndDrag;
			JumpToLatestItem();
			SetJumpButtonActive(false);
		}

		private void RefreshRewardsListView()
		{
			LoopListView.SetListItemCount(GetTotalItemDataCount(), true);
			LoopListView.RefreshAllShownItem();
			JumpToLatestItem();
			SetJumpButtonActive(false);
		}

		private void JumpToLatestItem()
		{
			int latestItemIndex = GetLatestItemIndex();
			if (LoopListView != null)
			{
				LoopListView.MovePanelToItemIndex(latestItemIndex, 0f);
			}
		}

		private int GetLatestItemIndex()
		{
			if (_activeTaskModel != null)
			{
				return Mathf.Max(_activeTaskModel.GetLatestRewardItemIndex(), 0);
			}
			return 0;
		}

		private int GetTotalItemDataCount()
		{
			if (_activeTaskModel != null && _activeTaskModel.levelRewardList != null)
			{
				return _activeTaskModel.levelRewardList.Count;
			}
			return 0;
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			int totalItemDataCount = GetTotalItemDataCount();
			if (index < 0 || index >= totalItemDataCount)
			{
				return null;
			}
			ActiveTaskModel.ActiveLevelReward activeLevelReward = _activeTaskModel.levelRewardList[index];
			if (activeLevelReward == null)
			{
				return null;
			}
			LoopListViewItem loopListViewItem;
			UIBattlePassRewardItemBase rewardItem;
			switch (activeLevelReward.normallevelRewardType)
			{
			case ActiveTaskModel.LevelRewardType.Small:
				loopListViewItem = listView.NewListViewItem(UI_BATTLEPASS_REWARD_ITEM_SMALL);
				rewardItem = loopListViewItem.GetComponent<UIBattlePassSmallRewardItem>();
				break;
			case ActiveTaskModel.LevelRewardType.Big:
				loopListViewItem = listView.NewListViewItem(UI_BATTLEPASS_REWARD_ITEM_BIG);
				rewardItem = loopListViewItem.GetComponent<UIBattlePassBigRewardItem>();
				break;
			default:
				return null;
			}
			rewardItem.activeLevelReward = activeLevelReward;
			return loopListViewItem;
		}

		private void OnBeginDrag(PointerEventData eventData)
		{
			StopCoroutine("DelaySettingJumpButtonPosition");
			SetJumpButtonActive(false);
		}

		private void OnEndDrag()
		{
			_lastAnchoredPosX = ContentTrans.anchoredPosition.x;
			StartCoroutine("DelaySettingJumpButtonPosition");
		}

		private IEnumerator DelaySettingJumpButtonPosition()
		{
			yield return new WaitForSeconds(0.05f);
			while (Mathf.Abs(ContentTrans.anchoredPosition.x - _lastAnchoredPosX) > 0.01)
			{
				_lastAnchoredPosX = ContentTrans.anchoredPosition.x;
				yield return new WaitForSeconds(0.05f);
			}
			_lastAnchoredPosX = 0f;
			SetJumpButtonPosition();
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
			}
		}

		// -1: the latest item is left of the viewport, 1: right of it, 0: visible.
		private int CheckTargetItemPosition()
		{
			int latestItemIndex = GetLatestItemIndex();
			LoopListViewItem shownItemByItemIndex = LoopListView.GetShownItemByItemIndex(latestItemIndex);
			if (shownItemByItemIndex != null)
			{
				RectTransform component = shownItemByItemIndex.GetComponent<RectTransform>();
				float num = component.anchoredPosition.x + ContentTrans.anchoredPosition.x;
				if (num < 0f)
				{
					return -1;
				}
				float width = component.rect.width;
				return (num + width > LoopListView.ViewPortSize) ? 1 : 0;
			}
			LoopListViewItem shownItemByIndex = LoopListView.GetShownItemByIndex(0);
			int num2 = (shownItemByIndex != null) ? shownItemByIndex.ItemIndex : 0;
			return (latestItemIndex < num2) ? (-1) : 1;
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
				UIBattlePassRewardItemBase rewardItem = shownItemByItemIndex as UIBattlePassRewardItemBase;
				switch (awardType)
				{
				case 1:
					rewardItem.IsNormalRewardReceived = true;
					break;
				case 2:
					rewardItem.IsForPayRewardReceived = true;
					break;
				}
			}
		}

		public void OnLevelExpTipsClicked()
		{
			_isLevelTipsToggleOn = !_isLevelTipsToggleOn;
			SetLevelTipsToggleOn(_isLevelTipsToggleOn);
		}

		public void OnLevelRewardClicked()
		{
		}

		public void OnBuyBattlePassClicked()
		{
			if (_curActive == null || _curActive.pState)
			{
				return;
			}
			Cfg_Recharge_JsonData cfg = Cfg_Recharge_JsonReader.GetRechargeConfig(PASS_RECHARGE_ID);
			if (cfg != null && cfg.status == 0)
			{
				string msg = string.Format(LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_14"), Cfg_Recharge_JsonReader.GetRechargeAmountText(PASS_RECHARGE_ID));
				UITools.ShowConfirm(LanguageMgr.LanguageUI("system_1"), msg, LanguageMgr.LanguageUI("system_12"), delegate
				{
					DoPayment(cfg);
					SDKManager.AddSDKEvents("reportPassGolden", 0f, "");
				}, null, null, "");
			}
		}

		private void DoPayment(Cfg_Recharge_JsonData cfg)
		{
			if (cfg != null && Time.time - _lastTime > 3f)
			{
				_lastTime = Time.time;
				_product = SDKManager.GetInstance().DoPay(cfg.id, cfg.productIdentity, cfg.name, cfg.amountExchange, cfg.theCurrency, cfg.currencyNum, 0);
				UITools.ShowCommonLoadingIcon(60, PBNetMgr.EnumLoadingStyle.CommonLoading, OnPaymentTimeout);
			}
		}

		private void OnPaymentTimeout()
		{
			UITools.ShowConfirm(LanguageMgr.LanguageUI("system_14"), null, null, null, "");
		}

		[EventMethod("SDK_Event_PayCallback")]
		private void OnPaymentCallbackEvent(params object[] param)
		{
			if (param == null || _product == null || param.Length < 2)
			{
				return;
			}
			string value = param[0] as string;
			string text = param[1] as string;
			if (!string.IsNullOrEmpty(text) && text.Equals(_product.orderId) && "0".Equals(value))
			{
				SetForPayPassState(true);
				Cfg_Recharge_JsonData rechargeConfig = Cfg_Recharge_JsonReader.GetRechargeConfig(PASS_RECHARGE_ID);
				TianTiSDKManager.OnBuy((rechargeConfig != null) ? rechargeConfig.name : null, (float)_product.currencyNum / 100f, 1, "@last");
				SDKManager.AddSDKEvents("reportPay", (float)_product.currencyNum / 100f, "");
			}
		}

		public void OnJumpButtonClicked()
		{
			JumpToLatestItem();
			SetJumpButtonActive(false);
		}

		[EventMethod("Rsp2061", "BattleReconnectController.ReconnectEvent")]
		private void OnRsp2061(params object[] param)
		{
			if (_curActive != null)
			{
				_activeTaskModel.CreateLevelRewardList(1);
			}
			InitUI();
		}

		[EventMethod("Rsp2064")]
		private void OnRsp2064(params object[] param)
		{
			if (param != null && param.Length >= 2)
			{
				OnItemRewardStateChanged((int)param[0], (int)param[1]);
			}
		}

		[EventMethod("Rsp2065")]
		private void OnRsp2065(params object[] param)
		{
			if (param == null || param.Length < 3)
			{
				return;
			}
			int awardLevel = (int)param[0];
			int awardType = (int)param[1];
			RepeatedField<Protocol.CAwardMsg> repeatedField = param[2] as RepeatedField<Protocol.CAwardMsg>;
			if (repeatedField != null && repeatedField.Count > 0)
			{
				Singleton<AwardController>.Ref().ShowCommonAward(repeatedField, true, "", true, delegate
				{
					OnItemRewardStateChanged(awardLevel, awardType);
				});
			}
			else
			{
				OnItemRewardStateChanged(awardLevel, awardType);
			}
		}

		[EventMethod("Rsp2066")]
		private void OnRsp2066(params object[] param)
		{
			UITools.HideCommonLoadingIcon();
			if (_curActive != null)
			{
				SetForPayPassState(_curActive.pState);
			}
			RefreshRewardsListView();
		}
	}
}

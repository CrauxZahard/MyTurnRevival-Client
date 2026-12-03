// Ported from the 2.1 arm64 build (Game.UI.Logic.UIActivityMagicLimbec). All methods ported, incl. the lambdas
// <SetCurrTaskStatus>b__56_0, <OnClickAward>b__86_0 and <>c__DisplayClass90_0 (RefreshActivityAward's Find on activityId).
// GetColor and get_subRechargeId were inlined by the compiler at their call sites; written here as calls.
// The pay path (SDKManager.GetInstance().DoSubPay) is unchanged.
using Tools;
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.SDK;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UIActive_MagicLimbec_Prefab")]
	public class UIActivityMagicLimbec : UIView<UIActivityMagicLimbec>
	{
		public Text TxtTitle;

		public Image ImgDiscount;

		public Text TxtDiscount;

		public Shadow TxtDiscountS;

		public OutlineEx TxtDiscountOut;

		public GameObject AwardTxtObj;

		public GameObject CoolTimeObj;

		public Text TxtCoolTime;

		public Text TxtGiftAward;

		public Text TxtShopAward;

		public Image ImgLeftAward;

		public Image ImgRightAward;

		public Image ImgLeftIcon;

		public Image ImgRightIcon;

		public Text TxtLeftAwardNum;

		public Text TxtRightAwardNum;

		public Text TxtAwardTips;

		public Text TxtFreeTips;

		public Text TxtBtn;

		public Button BuyButton;

		public Button BtnGotoShop;

		public Text TxtGotoShop;

		public GameObject ImgLeftTime;

		public Text TxtLeftTime;

		[Header("动效")]
		public Animator AwardAtor;

		[Header("语音控件")]
		public CommonHeroVoice HeroVoice;

		private const string AWARD_ANIMATION_NAME = "MagicLimbecAwardAnim";

		private const string NONEAWARD_ANIMATION_NAME = "NoneAward";

		private const string RECEIVEAWARD_ANIMATION_NAME = "ReceiveAward";

		private const int RECHARGEID = 12;

		private const string AWARDFRAME_NONE_PATH = "UI_Lobby_Activity_DistillerIconBg2";

		private const string MAGIC_AWARDICON_NONE_PATH = "UI_Lobby_Activity_DistillerMagicDustBlue";

		private const string AWARDFRAME_RECEIVED_PATH = "UI_Lobby_Activity_DistillerIconBg1";

		private const string MAGIC_AWARDICON_RECEIVED_PATH = "UI_Lobby_Activity_DistillerMagicDust";

		private const string DIAMONT_AWARDICON_NONE_PATH = "UI_Lobby_Activity_DistillerDiamondBlue";

		private const string DISCOUNT_NORMARL_PATH = "UI_Lobby_Basic_DistillerDiscountLabel";

		private const string DISCOUNT_NONE_PATH = "UI_Lobby_Basic_DistillerDiscountLabelGray";

		private const string HEROICON_PATH = "UI_Lobby_Activity_DistillerChar";

		private const string COLOR_GRAY = "#A9A8A8";

		private const string COLOR_SHADOW_GRAY = "#222222";

		private const string COLOR_OUTLINE_GRAY = "#4B4B4B";

		private const string COLOR_NORMAL = "#FFE26A";

		private const string COLOR_SHADOW_NORMAL = "#2A1003";

		private const string COLOR_OUTLINE_NORMAL = "#9C4D11";

		private float _lastTime;

		private Product _product;

		private ActivityModel.ActivityItem _magicItem;

		private int _discountValue;

		private string _awardItemIconPath;

		private int subRechargeId
		{
			get
			{
				return ShopModel.RechargeID(RECHARGEID);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_discountValue = int.Parse(LoadConfigMgr.GetGlobalConfig("distillerMagicDustDiscount").value);
			UITools.ReceiveMessage("SDK_Event_PayCallback", OnPaymentCallbackEvent);
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			if (bundle != null)
			{
				_magicItem = bundle.GetObject<ActivityModel.ActivityItem>("activityItem");
			}
			OnInitUI();
		}

		public override void OnLeave()
		{
			base.OnLeave();
			_product = null;
			if (HeroVoice != null)
			{
				HeroVoice.StopVoice();
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			CancelInvoke("ShowRunTime");
			_product = null;
			UITools.RemoveMessage("SDK_Event_PayCallback", OnPaymentCallbackEvent);
		}

		private void OnInitUI()
		{
			if (_magicItem != null && _magicItem.magic != null)
			{
				RefreshLeftTime();
				SetHeroVoice(SetCurrTaskStatus());
			}
		}

		private VoiceModel.ConditionType SetCurrTaskStatus()
		{
			Cfg_Task_JsonData task = _magicItem.taskCfgs.Find((Cfg_Task_JsonData s) => s.id == _magicItem.curTaskId);
			object[] awardData = Singleton<ActivityModel>.Ref().GetAwardData(task.awardID);
			Cfg_Item_JsonData item = awardData[0] as Cfg_Item_JsonData;
			VoiceModel.ConditionType result;
			switch (_magicItem.curStatus)
			{
			case ActivityModel.ActivityStatus.None:
				SetNoneTask((int)awardData[1]);
				result = Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(Singleton<PlayerModel>.Ref().AccountInfo.subExpires / 1000) ? VoiceModel.ConditionType.Condtn_1005 : VoiceModel.ConditionType.Condtn_1001;
				break;
			case ActivityModel.ActivityStatus.Received:
				SetReceived(item.icon);
				result = VoiceModel.ConditionType.Condtn_1002;
				break;
			case ActivityModel.ActivityStatus.Finished:
				SetFinishStatus();
				result = VoiceModel.ConditionType.Condtn_1003;
				break;
			default:
				result = VoiceModel.ConditionType.Condtn_1001;
				break;
			}
			SetTxtStr(TxtLeftAwardNum, LanguageMgr.LanguageUI("UI_MagicDistiller_Reward_3"));
			SetTxtStr(TxtRightAwardNum, "x" + awardData[1].ToString());
			return result;
		}

		private void SetFinishStatus()
		{
			SetDiscountShow(false);
			SetAwardIconStatus(false, "");
			SetTaskTips(false, LanguageMgr.LanguageUI("UI_MagicDistiller_01"));
			SetCoolTime(false, true);
			SetLeftTime(true);
			SetNoneTaskBtnTxt();
			SetBuyButtonState(false);
			AwardAtor.Play(NONEAWARD_ANIMATION_NAME);
		}

		private void SetReceived(string iconPath)
		{
			_awardItemIconPath = iconPath;
			SetDiscountShow(false);
			SetTaskTips(false, LanguageMgr.LanguageUI("UI_MagicDistiller_02"));
			SetCoolTime(false, false);
			SetLeftTime(true);
			SetTxtStr(TxtBtn, LanguageMgr.LanguageUI("UI_MagicDistiller_04"));
			SetBuyButtonState(true);
			SetNoneTaskBtnTxt();
			if (_product != null)
			{
				_awardItemIconPath = iconPath;
				AwardAtor.Play(AWARD_ANIMATION_NAME);
			}
			else
			{
				SetAwardIconStatus(true, iconPath);
				AwardAtor.Play(RECEIVEAWARD_ANIMATION_NAME);
			}
		}

		private void SetNoneTask(int awardNum)
		{
			SetDiscountShow(false);
			SetAwardIconStatus(false, "");
			// awardNum is unused by SetTaskTips (the compiler dropped the argument), so what was passed is not visible.
			SetTaskTips(true, "", awardNum);
			SetCoolTime(false, false);
			SetLeftTime(false);
			SetNoneTaskBtnTxt();
			SetBuyButtonState(false);
			AwardAtor.Play(NONEAWARD_ANIMATION_NAME);
		}

		private void SetNoneTaskBtnTxt()
		{
			bool expired = Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(Singleton<PlayerModel>.Ref().AccountInfo.subExpires / 1000);
			if (expired)
			{
				BtnGotoShop.gameObject.SetActive(true);
				SetTxtStr(TxtGotoShop, LanguageMgr.LanguageUI("UI_Shop_UIActivityMagicLimbec_1"));
			}
			else
			{
				BtnGotoShop.gameObject.SetActive(false);
				SetTxtStr(TxtBtn, LanguageMgr.LanguageUI("UI_MagicDistiller_05"));
			}
		}

		private void SetTaskTips(bool show, string awardTips = "", int awardNum = 0)
		{
			AwardTxtObj.SetActive(show);
			SetTxtStr(TxtAwardTips, awardTips);
			if (show)
			{
				SetTxtStr(TxtGiftAward, LanguageMgr.LanguageUI("UI_MagicDistiller_06"));
				SetTxtStr(TxtShopAward, LanguageMgr.LanguageUI("UI_MagicDistiller_07"));
			}
			else
			{
				SetTxtStr(TxtGiftAward, "");
				SetTxtStr(TxtShopAward, "");
			}
		}

		private void SetLeftTime(bool show)
		{
			if (ImgLeftTime != null)
			{
				ImgLeftTime.SetActive(show);
				if (show)
				{
					RefreshLeftTime();
				}
			}
		}

		private void RefreshLeftTime()
		{
			int endTime = (int)(Singleton<PlayerModel>.Ref().AccountInfo.subExpires / 1000);
			int serverTime = (int)Singleton<TimeTools>.Ref().GetServerTime();
			TimeSpan timeSpan = TimeTools.ConvertToDateTime(endTime) - TimeTools.ConvertToDateTime(serverTime);
			int days = timeSpan.Days;
			TxtLeftTime.text = string.Format(LanguageMgr.LanguageUI("UI_Shop_UIActivityMagicLimbec_3"), days);
		}

		private void SetCoolTime(bool show, bool showRunTime = false)
		{
			if (CoolTimeObj != null)
			{
				TxtCoolTime.text = "";
				// The original uses only showRunTime here; show is not read.
				CoolTimeObj.SetActive(showRunTime);
				if (showRunTime)
				{
					CancelInvoke("ShowRunTime");
					ShowRunTime();
					InvokeRepeating("ShowRunTime", 0f, 60f);
				}
			}
		}

		private void ShowRunTime()
		{
			long serverTime = Singleton<TimeTools>.Ref().GetServerTime();
			TimeSpan timeSpan = TimeTools.ConvertToDateTime(_magicItem.magic.Tasks[0].Time) - TimeTools.ConvertToDateTime(serverTime);
			Debug.LogWarning(string.Format("curTime:{0}. TasksTime:{1}", serverTime, _magicItem.magic.Tasks[0].Time));
			int hours = timeSpan.Hours;
			int minutes = timeSpan.Minutes;
			if (TxtCoolTime != null)
			{
				TxtCoolTime.text = string.Format(LanguageMgr.LanguageUI("UI_MagicDistiller_11"), Mathf.Max(hours, 0), Mathf.Max(minutes, 0));
			}
			if (Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(Singleton<PlayerModel>.Ref().AccountInfo.subExpires / 1000))
			{
				Singleton<ActiveTaskController>.Ref().OnReq2506();
			}
		}

		private void SetAwardIconStatus(bool receive, string rightIcon = "")
		{
			string frame = LoadConfigMgr.GetResourceCode(AWARDFRAME_NONE_PATH);
			string leftIcon = LoadConfigMgr.GetResourceCode(MAGIC_AWARDICON_NONE_PATH);
			string diamondIcon = LoadConfigMgr.GetResourceCode(DIAMONT_AWARDICON_NONE_PATH);
			if (receive)
			{
				frame = LoadConfigMgr.GetResourceCode(AWARDFRAME_RECEIVED_PATH);
				leftIcon = LoadConfigMgr.GetResourceCode(MAGIC_AWARDICON_RECEIVED_PATH);
			}
			else
			{
				rightIcon = diamondIcon;
			}
			LoadSprite(ImgLeftAward, frame);
			LoadSprite(ImgRightAward, frame);
			LoadSprite(ImgLeftIcon, leftIcon);
			LoadSprite(ImgRightIcon, rightIcon);
		}

		private void SetDiscountShow(bool show)
		{
			LoadSprite(ImgDiscount, LoadConfigMgr.GetResourceCode(show ? DISCOUNT_NORMARL_PATH : DISCOUNT_NONE_PATH));
			SetTxtStr(TxtDiscount, string.Format("{0}%", 100 - _discountValue));
			SetTxtColor(TxtDiscount, show ? COLOR_NORMAL : COLOR_GRAY);
			TxtDiscountS.effectColor = GetColor(show ? COLOR_SHADOW_NORMAL : COLOR_SHADOW_GRAY);
			TxtDiscountOut.effectColor = GetColor(show ? COLOR_OUTLINE_NORMAL : COLOR_OUTLINE_GRAY);
		}

		private void SetTxtColor(Text txt, string color)
		{
			Color color2;
			ColorUtility.TryParseHtmlString(color, out color2);
			if (txt != null)
			{
				txt.color = color2;
			}
		}

		private Color GetColor(string color)
		{
			Color result;
			ColorUtility.TryParseHtmlString(color, out result);
			return result;
		}

		private void SetTxtStr(Text txt, string str)
		{
			if (txt != null)
			{
				txt.text = str;
			}
		}

		private void SetBuyButtonState(bool show)
		{
			if (BuyButton != null && BuyButton.gameObject.activeSelf != show)
			{
				BuyButton.gameObject.SetActive(show);
			}
		}

		private void SetRechargeData(int chargeID)
		{
			Cfg_Recharge_JsonData rechargeConfig = Cfg_Recharge_JsonReader.GetRechargeConfig(chargeID);
			if (rechargeConfig != null && rechargeConfig.status == 0)
			{
				SetTxtStr(TxtBtn, string.Format(LanguageMgr.LanguageUI("UI_MagicDistiller_12"), Cfg_Recharge_JsonReader.GetRechargeAmountText(rechargeConfig.id)));
			}
		}

		private void SetHeroVoice(VoiceModel.ConditionType voiceCondition)
		{
			if (HeroVoice != null)
			{
				HeroVoice.HeroIcon = LoadConfigMgr.GetResourceCode(HEROICON_PATH);
				HeroVoice.LayerType = _magicItem.eventCfg.triggerVoice;
				HeroVoice.PlayHeroVoice(voiceCondition);
			}
		}

		private void PlayerHeroVoice(VoiceModel.ConditionType voiceCondition)
		{
			if (HeroVoice != null)
			{
				HeroVoice.PlayHeroVoice(voiceCondition);
			}
		}

		private void LoadSprite(Image imgIcon, string path)
		{
			if (imgIcon != null)
			{
				imgIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(path);
			}
		}

		private void DoPayment(Cfg_Recharge_JsonData cfg)
		{
			if (cfg != null && Time.time - _lastTime > 3f)
			{
				_lastTime = Time.time;
				_product = SDKManager.GetInstance().DoSubPay(cfg.id, cfg.productIdentity, cfg.name, cfg.amountExchange, cfg.theCurrency, cfg.currencyNum);
				UITools.ShowCommonLoadingIcon(60, PBNetMgr.EnumLoadingStyle.CommonLoading, OnPaymentTimeout);
			}
		}

		private void OnPaymentTimeout()
		{
			UITools.ShowConfirm(LanguageMgr.LanguageUI("system_14"), null, null, null, "");
		}

		private void SetBuyMagicData(int chargeId)
		{
			Cfg_Recharge_JsonData rechargeConfig = Cfg_Recharge_JsonReader.GetRechargeConfig(chargeId);
			if (rechargeConfig != null && rechargeConfig.status == 0)
			{
				DoPayment(rechargeConfig);
			}
		}

		public void AwardAnimationCallBack()
		{
			SetAwardIconStatus(true, _awardItemIconPath);
		}

		public void OnClickDiscountTips()
		{
			UITools.ShowItemTips(LanguageMgr.LanguageUI("UI_MagicDistiller_23"), LanguageMgr.LanguageUI("UI_MagicDistiller_24"), 1);
		}

		public void OnClickAwardTips(int index)
		{
			string itemName = LanguageMgr.LanguageUI("UI_MagicDistiller_RewardTitle_" + index.ToString());
			string itemDesc = LanguageMgr.LanguageUI("UI_MagicDistiller_Reward_" + index.ToString());
			UITools.ShowItemTips(itemName, itemDesc, 1);
		}

		private void ShowSDK_JaTipsWindow(Action callbackClick = null)
		{
			// The original looks up UI_MagicDistiller_17 and does not use it.
			LanguageMgr.LanguageUI("UI_MagicDistiller_17");
			string body = LanguageMgr.LanguageUI("UI_MagicDistiller_25");
			string title = LanguageMgr.LanguageUI("UI_MagicDistiller_16");
			string buttonText = LanguageMgr.LanguageUI("UI_MagicDistiller_18");
			UITools.ShowActiviyScrollDialog(title, body, callbackClick, buttonText, true);
		}

		public void OnClickTisps()
		{
			string title = LanguageMgr.LanguageUI("UI_MagicDistiller_19");
			string body = LanguageMgr.LanguageUI("UI_MagicDistiller_20");
			string buttonText = LanguageMgr.LanguageUI("UI_MagicDistiller_21");
			UITools.ShowActiviyScrollDialog(title, body, null, buttonText, false);
		}

		public void OnClickGotoShop()
		{
			UITools.ShowBuyCurrencyDialog(CurrencyType.Diamond, null);
		}

		public void OnClickSubPay()
		{
			if (_magicItem != null)
			{
				OnClickAward();
			}
		}

		private void OnClickAward()
		{
			if (!Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(Singleton<PlayerModel>.Ref().AccountInfo.subExpires / 1000))
			{
				Protocol.ActivityTask activityTask = Utility.Find(_magicItem.magic.Tasks, (Protocol.ActivityTask s) => s.TaskId == _magicItem.curTaskId);
				if (activityTask != null)
				{
					Singleton<ActiveTaskController>.Ref().OnReq2507(_magicItem.id, activityTask.TaskId, 0, null);
					Singleton<PlayerController>.Ref().OnReq1618(1005, null);
				}
			}
		}

		private void OnCallBackOnReCharge()
		{
			if (_magicItem.magic.IsTrial)
			{
				SetBuyMagicData(subRechargeId);
			}
			else
			{
				UITools.ShowConfirm(LanguageMgr.LanguageUI("UI_MagicDistiller_13"), OnRecharge, null, null, "");
			}
		}

		private void OnRecharge()
		{
			SetBuyMagicData(subRechargeId);
		}

		private void OnPaymentCallbackEvent(params object[] param)
		{
			if (param != null && _product != null && param.Length >= 2)
			{
				string value = param[0] as string;
				string text = param[1] as string;
				if (!string.IsNullOrEmpty(text) && text.Equals(_product.orderId) && "0".Equals(value))
				{
					PlayerHeroVoice(VoiceModel.ConditionType.Condtn_2001);
				}
			}
		}

		[EventMethod("AtiveTaskController.RefreshActivityAward")]
		private void RefreshActivityAward(params object[] param)
		{
			int activityId;
			if (param != null && param.Length >= 1)
			{
				activityId = (int)param[0];
				if (_magicItem != null && _magicItem.id == activityId)
				{
					_magicItem = Singleton<ActivityModel>.Ref().ActivityList.Find((ActivityModel.ActivityItem s) => s.id == activityId);
					if (_magicItem != null)
					{
						SetCurrTaskStatus();
						PlayerHeroVoice(VoiceModel.ConditionType.Condtn_3001);
					}
				}
			}
		}
	}
}

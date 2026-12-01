// Ported from the 2.1 arm64 build (Game.UI.Logic.UIShopMagicLimbecItem). All methods ported.
// Revival: Init puts the UI_Shop_UIActivityMagicLimbec_5 text into the price label instead of the recharge price
// (docs/CLIENT_PATCHES.md, RVA 0xfc66b0). The pay path (SDKManager.GetInstance().DoSubPay) is unchanged.
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.SDK;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIShopMagicLimbecItem : MonoBehaviour
	{
		public Image Icon;

		public Text Name;

		public Text ExtraBonusTxt;

		public GameObject ExtraBonusIcon;

		public GameObject DisabledMask;

		public Text Price;

		private const string DefaultIconPath = "";

		private float _lastTime;

		private Product _product;

		private BuyInfoModel _buyInfoModel;

		private bool _isEnable;

		private int subRechargeId
		{
			get
			{
				return ShopModel.RechargeID(12);
			}
		}

		private void Awake()
		{
			UITools.ReceiveMessage("SDK_Event_PayCallback", OnPaymentCallbackEvent);
			UITools.ReceiveMessage("ShopController.RechargeSuccessEvent", OnBuyFinishCallbackEvent);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("SDK_Event_PayCallback", OnPaymentCallbackEvent);
			UITools.RemoveMessage("ShopController.RechargeSuccessEvent", OnBuyFinishCallbackEvent);
		}

		private void Start()
		{
			Init();
			InitUI();
		}

		private void Init()
		{
			string name = LanguageMgr.LanguageUI("UI_Shop_UIActivityMagicLimbec_4");
			string subTitle = LanguageMgr.LanguageUI("UI_Shop_UIActivityMagicLimbec_5");
			string description = "";
			// REVIVAL: the original passes Cfg_Recharge_JsonReader.GetRechargeAmountText(ShopModel.RechargeID(12)) (the old
			// "2.99 US dollar" price) as the price label; Glowspar is earned through the Limited Set, so the tile shows the
			// _5 text ("Reward") instead.
			string extensionField = subTitle;
			_buyInfoModel = new BuyInfoModel(ItemType.None, 0, 0, name, subTitle, description, "", 0, 0, "", extensionField);
			ResetSubExpires();
		}

		private void ResetSubExpires()
		{
			int subExpires = (int)(Singleton<PlayerModel>.Ref().AccountInfo.subExpires / 1000);
			if (!Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(subExpires))
			{
				int serverTime = (int)Singleton<TimeTools>.Ref().GetServerTime();
				int days = TimeTools.ConvertToDateTime(subExpires).Subtract(TimeTools.ConvertToDateTime(serverTime)).Days;
				long remain = subExpires - Singleton<TimeTools>.Ref().GetServerTime();
				string text = string.Format("<color={0}>{1}</color>", (remain > 604800) ? "#FFFFFF" : "#FF4d30", days);
				_buyInfoModel.Description = string.Format(LanguageMgr.LanguageUI("UI_Shop_UIActivityMagicLimbec_3"), text);
			}
		}

		private void InitUI()
		{
			SetTitle();
			SetRechargeData();
			SetBuyInfo();
		}

		private void RefreshUI()
		{
			ResetSubExpires();
			SetBuyInfo();
		}

		private void SetTitle()
		{
			SetTxtStr(Name, _buyInfoModel.Name);
		}

		private void SetRechargeData()
		{
			SetTxtStr(Price, _buyInfoModel.ExtensionField);
		}

		private void SetBuyInfo()
		{
			// PORT?: the original passes the raw subExpires (milliseconds) here, unlike ResetSubExpires/CheckEnable (seconds).
			if (Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(Singleton<PlayerModel>.Ref().AccountInfo.subExpires))
			{
				ExtraBonusTxt.text = LanguageMgr.LanguageUI("UI_Shop_UIActivityMagicLimbec_6");
				ExtraBonusIcon.SetActive(true);
			}
			else
			{
				ExtraBonusIcon.SetActive(false);
				SetTxtStr(ExtraBonusTxt, _buyInfoModel.Description);
			}
			DisabledMask.SetActive(!CheckEnable());
		}

		private bool CheckEnable()
		{
			int maxDuration = 0;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("crystalExtractMaximumDuration").value, out maxDuration);
			long subExpires = Singleton<PlayerModel>.Ref().AccountInfo.subExpires;
			int serverTime = (int)Singleton<TimeTools>.Ref().GetServerTime();
			int days = TimeTools.ConvertToDateTime((int)(subExpires / 1000)).Subtract(TimeTools.ConvertToDateTime(serverTime)).Days;
			_isEnable = days < maxDuration - 1 && Singleton<PlayerModel>.Ref().GetFunctionState(FunctionType.Func_crystalExtractPurchaseSwitch) != 0;
			return _isEnable;
		}

		private void SetTxtStr(Text txt, string str)
		{
			if (txt != null)
			{
				txt.text = str;
			}
		}

		private void OnPaymentCallbackEvent(params object[] param)
		{
			if (param == null || _product == null || param.Length < 2)
			{
				return;
			}
			string code = param[0] as string;
			string orderId = param[1] as string;
			if (!string.IsNullOrEmpty(orderId) && orderId.Equals(_product.orderId) && "0".Equals(code))
			{
				ResetSubExpires();
				SetBuyInfo();
			}
		}

		private void OnBuyFinishCallbackEvent(params object[] param)
		{
			if (_product != null)
			{
				ResetSubExpires();
				SetBuyInfo();
			}
		}

		public void OnBuyClicked()
		{
			if (_isEnable)
			{
				CollectingController.ShowBuySomethingConfirmLayer(_buyInfoModel, delegate
				{
					SetBuyMagicData(subRechargeId);
				});
			}
			else
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Shop_UIActivityMagicLimbec_7"));
			}
		}

		private void SetBuyMagicData(int chargeId)
		{
			Cfg_Recharge_JsonData rechargeConfig = Cfg_Recharge_JsonReader.GetRechargeConfig(chargeId);
			if (rechargeConfig != null && rechargeConfig.status == 0)
			{
				DoPayment(rechargeConfig);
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
	}
}

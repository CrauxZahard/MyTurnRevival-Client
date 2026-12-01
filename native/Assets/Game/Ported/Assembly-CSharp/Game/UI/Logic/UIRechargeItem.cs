// Ported from the 2.1 arm64 build (Game.UI.Logic.UIRechargeItem). All methods ported; ID = 1 from the .ctor.
// Revival: none in this class. The real-money crystal packs are hidden by the bundle patch (tools/ui_hide_recharge.py);
// the pay path goes through SDKManager.GetInstance().DoPay (the revival: Revival.Game.RevivalSdk, crystal payments on the server).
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
	public class UIRechargeItem : MonoBehaviour
	{
		public Text Num;

		public Image Image;

		public Text MoneyTxt;

		public GameObject FirstRechargeBonusObj;

		public GameObject ExtraBonusObj;

		public Text ExtrabBonusTxt;

		public int ID = 1;

		public int AnimEventID;

		private const string DIAMOND_ICON_PATH = "UI_Lobby_Basic_Recharge_Diamond_{0}";

		private const float DELAY_TIME = 0.1f;

		private Cfg_Recharge_JsonData _cfg;

		private Product _product;

		private bool _firstRecharge;

		private float _lastTime;

		public bool firstRecharge
		{
			get
			{
				return _firstRecharge;
			}
			set
			{
				_firstRecharge = value;
				if (_cfg != null)
				{
					SetExtraBonus(value ? _cfg.firstBuyBonus : _cfg.commonBonus, value);
				}
			}
		}

		private int RechargeId
		{
			get
			{
				return ShopModel.RechargeID(ID);
			}
		}

		private void Awake()
		{
			InitUI();
			UITools.ReceiveMessage("SDK_Event_PayCallback", OnPaymentCallbackEvent);
		}

		private void OnDestroy()
		{
			_product = null;
			UITools.RemoveMessage("SDK_Event_PayCallback", OnPaymentCallbackEvent);
		}

		private void InitUI()
		{
			_cfg = Cfg_Recharge_JsonReader.GetRechargeConfig(ShopModel.RechargeID(ID));
			if (_cfg != null)
			{
				_cfg.ParseCountryCode(Singleton<PlayerModel>.Ref().CountryCode);
				Num.text = _cfg.diamondNum.ToString();
				SetExtraBonus(_firstRecharge ? _cfg.firstBuyBonus : _cfg.commonBonus, _firstRecharge);
				MoneyTxt.text = Cfg_Recharge_JsonReader.GetRechargeAmountText(ShopModel.RechargeID(ID));
				if (_cfg.status == 1)
				{
					base.gameObject.SetActive(false);
				}
			}
			InitIcon(ID);
		}

		private void InitIcon(int id)
		{
			if (Image != null)
			{
				Image.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(string.Format(DIAMOND_ICON_PATH, id)));
			}
		}

		private void SetExtraBonus(int num, bool firstRecharge = true)
		{
			if (FirstRechargeBonusObj != null && FirstRechargeBonusObj.activeSelf != firstRecharge)
			{
				FirstRechargeBonusObj.SetActive(firstRecharge);
			}
			if (ExtraBonusObj != null)
			{
				ExtraBonusObj.SetActive(num > 0);
			}
			if (ExtrabBonusTxt != null)
			{
				ExtrabBonusTxt.text = num > 0 ? string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_21"), num.ToString()) : string.Empty;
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
				string name = _cfg != null ? _cfg.name : null;
				TianTiSDKManager.OnBuy(name, (float)_product.currencyNum / 100f, 1, "@last");
				SDKManager.AddSDKEvents("reportPay", (float)_product.currencyNum / 100f, "");
			}
		}

		private void OnPaymentTimeout()
		{
			UITools.ShowConfirm(LanguageMgr.LanguageUI("system_14"), null, null, null, "");
		}

		public void OnClickItem()
		{
			if (_cfg != null && Time.time - _lastTime > 3f)
			{
				_lastTime = Time.time;
				Singleton<ResourceAnimController>.Ref().AddEventID(AnimEventID, true);
				_product = SDKManager.GetInstance().DoPay(_cfg.id, _cfg.productIdentity, _cfg.name, _cfg.amountExchange, _cfg.theCurrency, _cfg.currencyNum, 0);
				UITools.ShowCommonLoadingIcon(60, PBNetMgr.EnumLoadingStyle.CommonLoading, OnPaymentTimeout);
			}
		}
	}
}

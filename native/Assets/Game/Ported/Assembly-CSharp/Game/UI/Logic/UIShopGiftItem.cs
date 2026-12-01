// Ported from the 2.1 arm64 build (Game.UI.Logic.UIShopGiftItem incl. <>c, <>c__DisplayClass23_0). All methods ported.
// Revival: none in this class (recharge-priced gifts pay through SDKManager.GetInstance().DoPay: Revival.Game.RevivalSdk, crystal payments on the server).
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
	public class UIShopGiftItem : MonoBehaviour
	{
		public Text Name;

		public Image Img;

		public Image CurrencyIcon;

		public Text CurrencyNum;

		public Button BuyButton;

		protected ShopModel.DiscountItem _discount;

		private float _lastTime;

		private Product _product;

		public Action<int> CurrencyNotEnoughEvent;

		public ShopModel.DiscountItem discount
		{
			get
			{
				return _discount;
			}
			set
			{
				_discount = value;
				Reset();
				RefreshUI();
			}
		}

		protected virtual void Awake()
		{
			UITools.ReceiveMessage("SDK_Event_PayCallback", OnPaymentCallbackEvent);
		}

		private void OnDestroy()
		{
			_product = null;
			UITools.RemoveMessage("SDK_Event_PayCallback", OnPaymentCallbackEvent);
		}

		protected virtual void Reset()
		{
			Name.text = string.Empty;
			CurrencyNum.text = string.Empty;
			SetBuyButtonState(true);
			Img.gameObject.SetActive(false);
		}

		protected virtual void RefreshUI()
		{
			if (_discount == null)
			{
				return;
			}
			Cfg_Discount_JsonData discountCfg = GetDiscountCfg(_discount.ID);
			if (discountCfg != null)
			{
				Name.text = discountCfg.name;
				if (!string.IsNullOrEmpty(discountCfg.icon))
				{
					Img.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(discountCfg.icon);
					Img.gameObject.SetActive(true);
				}
				SetCurrency();
			}
		}

		protected virtual void SetCurrency()
		{
			if (_discount == null)
			{
				return;
			}
			string text;
			if (_discount.BuyType == 1)
			{
				text = Cfg_Recharge_JsonReader.GetRechargeAmountText(_discount.BuyParam);
			}
			else if (_discount.BuyParam > 0)
			{
				text = _discount.BuyParam.ToString();
			}
			else
			{
				text = LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_1");
			}
			CurrencyNum.text = text;
			bool showIcon = _discount.BuyType != 1 && _discount.BuyParam > 0;
			CurrencyIcon.gameObject.SetActive(_discount.BuyType != 1 && _discount.BuyParam > 0);
			if (showIcon)
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig((_discount.BuyType == 2) ? 120601 : 120600);
				CurrencyIcon.sprite = UITools.LoadObject<Sprite>((config != null) ? config.icon2 : null);
			}
		}

		private void ShowConfirmIfNeedAndExcute(int needNum, Action action)
		{
			if (needNum >= 1)
			{
				ShopController.ShowMultiItemsBuyConfirmLayer(CreateBuyInfoModel(), _discount.Awards, action);
			}
			else if (action != null)
			{
				action();
			}
		}

		private BuyInfoModel CreateBuyInfoModel()
		{
			if (_discount == null)
			{
				return null;
			}
			Cfg_Discount_JsonData discountCfg = GetDiscountCfg(_discount.ID);
			string extensionField = string.Empty;
			if (_discount.BuyType == 1)
			{
				extensionField = Cfg_Recharge_JsonReader.GetRechargeAmountText(_discount.BuyParam);
			}
			int consumeID = 120600;
			if (_discount.BuyType == 2)
			{
				consumeID = 120601;
			}
			else if (_discount.BuyType == 1)
			{
				consumeID = 0;
			}
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(consumeID);
			ShopModel.DiscountItem.AwardItem awardItem = _discount.Awards.Find((ShopModel.DiscountItem.AwardItem a) => a.ItemType == ItemType.Hero || a.ItemType == ItemType.Skin);
			int param = 0;
			if (awardItem != null)
			{
				param = ((ShopModel.DiscountItem.CardAwardItem)awardItem).Param;
			}
			string name;
			string subTitle;
			string description;
			string iconPath;
			if (discountCfg != null)
			{
				name = discountCfg.name;
				subTitle = string.Empty;
				description = discountCfg.desc;
				iconPath = string.Empty;
			}
			else
			{
				name = null;
				subTitle = string.Empty;
				description = null;
				iconPath = subTitle;
			}
			int buyParam = _discount.BuyParam;
			string consumeIconPath = (config != null) ? config.icon2 : null;
			return new BuyInfoModel(ItemType.ItemPack, 0, param, name, subTitle, description, iconPath, consumeID, buyParam, consumeIconPath, extensionField);
		}

		protected static Cfg_Discount_JsonData GetDiscountCfg(int id)
		{
			Cfg_Discount_JsonData value = null;
			if (id < 1)
			{
				return null;
			}
			Cfg_Discount_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Discount_Json.json") as Cfg_Discount_JsonReader;
			if (reader == null)
			{
				return null;
			}
			return reader.DataInFile.TryGetValue(id, out value) ? value : null;
		}

		private void SetBuyButtonState(bool enabled)
		{
			if (BuyButton != null)
			{
				BuyButton.enabled = enabled;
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
				SetBuyButtonState(false);
				SDKManager.AddSDKEvents("reportPay", (float)_product.currencyNum / 100f, "");
			}
		}

		private void OnPaymentTimeout()
		{
			UITools.ShowConfirm(LanguageMgr.LanguageUI("system_14"), null, null, null, "");
		}

		public void OnBuyClicked()
		{
			if (_discount == null)
			{
				return;
			}
			int needNum = _discount.BuyParam;
			ShowConfirmIfNeedAndExcute(needNum, delegate
			{
				if (_discount.BuyType == 1)
				{
					Cfg_Recharge_JsonData rechargeConfig = Cfg_Recharge_JsonReader.GetRechargeConfig(_discount.BuyParam);
					if (rechargeConfig != null && rechargeConfig.status == 0 && Time.time - _lastTime > 3f)
					{
						_lastTime = Time.time;
						_product = SDKManager.GetInstance().DoPay(rechargeConfig.id, rechargeConfig.productIdentity, rechargeConfig.name, rechargeConfig.amountExchange, rechargeConfig.theCurrency, rechargeConfig.currencyNum, _discount.ID);
						UITools.ShowCommonLoadingIcon(60, PBNetMgr.EnumLoadingStyle.CommonLoading, OnPaymentTimeout);
						Singleton<PlayerController>.Ref().OnReq1618(203, null);
					}
					return;
				}
				int itemId = (_discount.BuyType == 2) ? 120601 : 120600;
				if (Singleton<ItemModel>.Ref().IsEnough(itemId, needNum))
				{
					Singleton<ShopController>.Ref().OnReq1712(_discount.ID, null);
					if (needNum == 0)
					{
						SDKManager.AddSDKEvents("reportFWBounus", 0f, "");
					}
				}
				else if (CurrencyNotEnoughEvent != null)
				{
					CurrencyNotEnoughEvent(itemId);
				}
			});
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIShopCheeseItem incl. <>c). All methods ported.
// Revival: none.
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIShopCheeseItem : MonoBehaviour
	{
		public Text Title;

		public Text Price;

		public Action<int> CurrencyNotEnoughEvent;

		private const string BUY_NUM_CONFIG_FIELD = "cheeseBuyNum";

		private const string PRICE_CONFIG_FIELD = "cheesePrice";

		private int _buyNum;

		private int _price;

		private void Awake()
		{
			int.TryParse(LoadConfigMgr.GetGlobalConfig(BUY_NUM_CONFIG_FIELD).value, out _buyNum);
			int.TryParse(LoadConfigMgr.GetGlobalConfig(PRICE_CONFIG_FIELD).value, out _price);
			InitUI();
		}

		private void InitUI()
		{
			Title.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_8"), _buyNum);
			Price.text = _price.ToString();
		}

		private bool IsEnough(bool withTips = true)
		{
			bool enough = Singleton<ItemModel>.Ref().IsEnough(120601, _price);
			if (!enough && withTips && CurrencyNotEnoughEvent != null)
			{
				CurrencyNotEnoughEvent(120601);
			}
			return enough;
		}

		public void OnBuyClicked()
		{
			if (IsEnough(true))
			{
				UITools.ShowConfirm(string.Format(LanguageMgr.LanguageUI("UI_Lobby_ShopLayer_Prefab_6"), _price), delegate
				{
					Singleton<PlayerController>.Ref().SendRefreshCheese();
					Singleton<ShopController>.Ref().OnReq1743(null);
				}, null, null, "");
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UICoinsItem). All methods ported.
// Revival: none (SDKManager.AddSDKEvents is analytics, a no-op with the SDK off).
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
	public class UICoinsItem : MonoBehaviour
	{
		public Text Num;

		public GameObject ExtraBonusObj;

		public Text ExtraBonusTxt;

		public Image Image;

		public Text Price;

		public int ID;

		public int AnimEventID;

		public Action<int> CurrencyNotEnoughEvent;

		private const string COINS_ICON_PATH = "UI_Lobby_Shop_CoinIcon{0}";

		private const string DIAMOND_ICON_PATH = "UI_Common_Icon_Diamond1";

		private int _num;

		private int _extraBonus;

		private int _price;

		public void Init(int num, int extraBonus, int price)
		{
			_num = num;
			_extraBonus = extraBonus;
			_price = price;
			if (Num != null)
			{
				Num.text = _num.ToString();
			}
			if (ExtraBonusObj != null)
			{
				ExtraBonusObj.SetActive(_extraBonus > 0);
			}
			if (ExtraBonusTxt != null)
			{
				ExtraBonusTxt.text = _extraBonus > 0 ? string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_21"), _extraBonus) : string.Empty;
			}
			if (Price != null)
			{
				Price.text = _price.ToString();
			}
			InitIcon(ID);
		}

		private void InitIcon(int id)
		{
			if (Image != null)
			{
				Image.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(string.Format(COINS_ICON_PATH, id)));
			}
		}

		private BuyInfoModel CreateBuyInfoModel()
		{
			string name = _num + LanguageMgr.LanguageUI("UI_Lobby_Basic_Buy_Coins_Prefab_2");
			string subTitle;
			string description;
			if (_extraBonus > 0)
			{
				description = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_21"), _extraBonus);
				subTitle = string.Empty;
			}
			else
			{
				subTitle = string.Empty;
				description = subTitle;
			}
			string iconPath = LoadConfigMgr.GetResourceCode(string.Format(COINS_ICON_PATH, ID));
			int price = _price;
			string consumeIconPath = LoadConfigMgr.GetResourceCode(DIAMOND_ICON_PATH);
			return new BuyInfoModel(ItemType.Coin, 120600, 0, name, subTitle, description, iconPath, 120601, price, consumeIconPath, "");
		}

		public void OnItemClicked()
		{
			CollectingController.ShowBuyConfirmLayer(CreateBuyInfoModel(), delegate
			{
				if (Singleton<ItemModel>.Ref().IsEnough(120601, _price))
				{
					Singleton<ResourceAnimController>.Ref().AddEventID(AnimEventID, true);
					Singleton<ShopController>.Ref().OnReq1740(ID - 1, null);
					SDKManager.AddSDKEvents("reportBuyGoldCoin", _price, "mt_buycoin");
				}
				else if (CurrencyNotEnoughEvent != null)
				{
					CurrencyNotEnoughEvent(120601);
				}
				Singleton<PlayerController>.Ref().OnReq1618(206, null);
			});
		}
	}
}

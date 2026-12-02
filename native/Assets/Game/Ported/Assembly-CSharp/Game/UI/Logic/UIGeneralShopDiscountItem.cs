// Ported from the 2.1 arm64 build (Game.UI.Logic.UIGeneralShopDiscountItem). All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIGeneralShopDiscountItem : UIShopGiftItem
	{
		public GameObject ExpireDateObj;

		public Text CountDownTimeTxt;

		public VerticalLayoutGroup AwardLayoutGroup;

		public RectTransform AwardLayout;

		public Vector2 AwardLayoutTopPadding = Vector2.zero;

		public RectTransform AwardItemTrans;

		public float CardAwardScale = 1.32f;

		public GameObject RateObj;

		public Text RateTxt;

		public GameObject NewObj;

		private const string DISCOUNT_AWARD_ITEM = "UI_Lobby_Shop_Discount_AwardItem";

		private const string DISCOUNT_COMMONCARD_ITEM = "UI_Lobby_Basic_CommonItem";

		private const string DISCOUNT_SKIN_ITEM = "UI_Lobby_Shop_Discount_SkinItem";

		private const int COUNTING_REPEAT_RATE = 600;

		private List<GameObject> _awardObjs = new List<GameObject>();

		public bool IsNew
		{
			get
			{
				if (discount == null)
				{
					return false;
				}
				return Singleton<RedPointModel>.Ref().GetRedPosDataTypeFromID(3, discount.ID) != -1;
			}
		}

		protected override void Reset()
		{
			base.Reset();
			ExpireDateObj.SetActive(false);
			CountDownTimeTxt.text = string.Empty;
			RateObj.SetActive(false);
			RateTxt.text = string.Empty;
			_awardObjs.ForEach(delegate(GameObject obj)
			{
				obj.DestroyImmediate();
			});
			_awardObjs.Clear();
		}

		protected override void RefreshUI()
		{
			base.RefreshUI();
			if (discount == null)
			{
				return;
			}
			DoCountDown();
			RateObj.SetActive(discount.Rate > 0);
			RateTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_9"), discount.Rate.ToString());
			bool hasSkin = false;
			bool hasCard = false;
			bool hasAward = false;
			for (int i = 0; i < discount.Awards.Count; i++)
			{
				ShopModel.DiscountItem.AwardItem award = discount.Awards[i];
				ItemType itemType = award.ItemType;
				if ((uint)(itemType - 20) < 4u || itemType == ItemType.Coin)
				{
					GameObject go = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(DISCOUNT_AWARD_ITEM), AwardItemTrans, true);
					if (go != null)
					{
						go.transform.localPosition = Vector3.zero;
						go.transform.localScale = Vector3.one;
						go.GetComponent<UIShopDiscountAwardItem>().award = award;
						_awardObjs.Add(go);
					}
					hasAward = true;
				}
				else if (itemType == ItemType.Skin)
				{
					GameObject go2 = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(DISCOUNT_SKIN_ITEM), AwardLayout, true);
					if (go2 != null)
					{
						go2.transform.localPosition = Vector3.zero;
						go2.transform.localScale = Vector3.one;
						go2.GetComponent<UIShopDiscountSkinItem>().award = award as ShopModel.DiscountItem.CardAwardItem;
						_awardObjs.Add(go2);
					}
					hasSkin = true;
				}
				else
				{
					GameObject go3 = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(DISCOUNT_COMMONCARD_ITEM), AwardLayout, true);
					if (go3 != null)
					{
						go3.transform.localPosition = Vector3.zero;
						go3.transform.localScale = CardAwardScale * Vector3.one;
						ShopModel.DiscountItem.CardAwardItem cardAward = award as ShopModel.DiscountItem.CardAwardItem;
						UICommonItem commonItem = go3.GetComponent<UICommonItem>();
						commonItem.Init(cardAward.ID, cardAward.IconPath, cardAward.TypeIconPath, cardAward.RarityIconPath);
						commonItem.SetClickAction(OnCardItemLongClicked);
						_awardObjs.Add(go3);
					}
					hasCard = true;
				}
			}
			int top = 0;
			if (hasAward && (hasSkin || hasCard))
			{
				top = (int)(hasCard ? AwardLayoutTopPadding.x : AwardLayoutTopPadding.y);
			}
			AwardLayoutGroup.padding.top = top;
			UITools.ForceRebuildLayoutImmediate(AwardItemTrans);
			UITools.ForceRebuildLayoutImmediate(AwardLayout);
			SetNewTag();
		}

		public void DoCountDown()
		{
			if (discount == null)
			{
				return;
			}
			if (discount.Invalid)
			{
				UITools.DispatchMessage("ShopController.UpdateShopItemEvent", ShopModel.Type.Discount, discount.ID);
			}
			else
			{
				SetCountDownTxt(discount.EndTime);
			}
		}

		private void SetCountDownTxt(long endTime)
		{
			int days = 0;
			int hours = 0;
			int minutes = 0;
			if (CountDownTimeTxt == null)
			{
				return;
			}
			if (endTime >= 1)
			{
				TimeTools.Convert(endTime, out days, out hours, out minutes);
			}
			CountDownTimeTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_7"), days, hours);
			if (ExpireDateObj != null)
			{
				ExpireDateObj.SetActive(days < 365);
			}
		}

		private void SetNewTag()
		{
			if (NewObj != null)
			{
				NewObj.SetActive(IsNew);
			}
		}

		private void OnCardItemLongClicked(UICommonItem commonItem)
		{
			if (!(commonItem == null))
			{
				CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(commonItem.ID);
				Singleton<CardController>.Ref().ShowCardDetailInfoLayer(baseCard);
			}
		}
	}
}

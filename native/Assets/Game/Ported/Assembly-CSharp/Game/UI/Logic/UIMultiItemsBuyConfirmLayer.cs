// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMultiItemsBuyConfirmLayer). All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIMultiItemsBuyConfirmLayer : UIBuyConfirmBaseLayer
	{
		public const string AwardListKey = "AwardList";

		public Text DiscountTips;

		public TextMeshProUGUI RealPrice;

		public VerticalLayoutGroup AwardLayoutGroup;

		public RectTransform AwardLayout;

		public RectTransform AwardItemTrans;

		public float CardAwardScale = 1.32f;

		public GameObject TrialButton;

		public GameObject PreviewButton;

		private const string DISCOUNT_AWARD_ITEM = "UI_Lobby_Shop_Discount_AwardItem";

		private const string DISCOUNT_COMMONCARD_ITEM = "UI_Lobby_Basic_CommonItem";

		private List<ShopModel.DiscountItem.AwardItem> _awards;

		private int _layoutTopPadding;

		private float _clickTime;

		protected override void Awake()
		{
			base.Awake();
			_layoutTopPadding = AwardLayoutGroup.padding.top;
		}

		public override void OnEnter(Intent intent)
		{
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_awards = extras.GetObject(AwardListKey) as List<ShopModel.DiscountItem.AwardItem>;
			}
			base.OnEnter(intent);
		}

		public override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_MultiItems_BuyConfirm_Layer), true);
		}

		protected override void InitUI()
		{
			base.InitUI();
			if (_buyInfoModel == null)
			{
				return;
			}
			if (_awards != null)
			{
				bool hasAward = false;
				bool hasCard = false;
				for (int i = 0; i < _awards.Count; i++)
				{
					ShopModel.DiscountItem.AwardItem award = _awards[i];
					ItemType itemType = award.ItemType;
					bool isAwardItem;
					switch (itemType)
					{
					case ItemType.Coin:
					case ItemType.TargetedCard:
					case ItemType.BlindBox:
					case ItemType.MiniDrawBox:
					case ItemType.ItemPack:
					case ItemType.Optional:
						isAwardItem = true;
						break;
					default:
						// Item ids 120637 / 120608 are hard-coded in the original as award-style items.
						isAwardItem = award.ItemId == 120637 || award.ItemId == 120608;
						break;
					}
					if (isAwardItem)
					{
						GameObject go = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(DISCOUNT_AWARD_ITEM), AwardItemTrans, false);
						if (go != null)
						{
							go.transform.localPosition = Vector3.zero;
							go.transform.localScale = Vector3.one;
							go.GetComponent<UIShopDiscountAwardItem>().award = award;
						}
						hasAward = true;
					}
					else
					{
						GameObject go2 = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(DISCOUNT_COMMONCARD_ITEM), AwardLayout, false);
						if (go2 != null)
						{
							go2.transform.localPosition = Vector3.zero;
							go2.transform.localScale = CardAwardScale * Vector3.one;
							ShopModel.DiscountItem.CardAwardItem cardAward = award as ShopModel.DiscountItem.CardAwardItem;
							UICommonItem commonItem = go2.GetComponent<UICommonItem>();
							commonItem.Init(cardAward.ID, cardAward.IconPath, cardAward.TypeIconPath, cardAward.RarityIconPath);
							commonItem.SetClickAction(null);
						}
						hasCard = true;
					}
				}
				AwardLayoutGroup.padding.top = (hasCard && hasAward) ? _layoutTopPadding : 0;
				UITools.ForceRebuildLayoutImmediate(AwardItemTrans);
				UITools.ForceRebuildLayoutImmediate(AwardLayout);
			}
			ConsumeIcon.gameObject.SetActive(!string.IsNullOrEmpty(_buyInfoModel.ConsumeIconPath));
			if (!string.IsNullOrEmpty(_buyInfoModel.ExtensionField))
			{
				ConsumeNum.text = _buyInfoModel.ExtensionField;
			}
			TrialButton.SetActive(_awards != null && _awards.Exists((ShopModel.DiscountItem.AwardItem a) => a.ItemType == ItemType.Hero || a.ItemType == ItemType.Skin));
			PreviewButton.SetActive(_awards != null && _awards.Exists((ShopModel.DiscountItem.AwardItem a) => a.ItemType == ItemType.Equip || a.ItemType == ItemType.Battle));
		}

		public void OnPreviewClicked()
		{
			if (_awards == null)
			{
				return;
			}
			ShopModel.DiscountItem.AwardItem award = _awards.Find((ShopModel.DiscountItem.AwardItem a) => a.ItemType == ItemType.Equip || a.ItemType == ItemType.Battle);
			if (award != null)
			{
				CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard((award as ShopModel.DiscountItem.CardAwardItem).ID);
				Singleton<CardController>.Ref().ShowCardDetailInfoLayer(baseCard);
			}
		}

		public void OnTrialClicked()
		{
			if (_buyInfoModel == null)
			{
				return;
			}
			int skinId = _buyInfoModel.Param;
			if (skinId >= 1)
			{
				Cfg_HeroSkin_JsonData config = Cfg_HeroSkin_JsonReader.GetConfig(skinId);
				int heroId = (config != null) ? config.heroId : 0;
				if (Time.time - _clickTime > 1f)
				{
					_clickTime = Time.time;
					Singleton<PvpSceneController>.Ref().Req1501(heroId, skinId);
					Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Trial);
				}
			}
		}
	}
}

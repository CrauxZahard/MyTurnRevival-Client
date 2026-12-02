// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardUpgradeAwardLayer). All methods ported (incl. ctor field initializer).
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.SDK;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardUpgradeAwardLayer : BaseDialogLayer
	{
		public const string IDKey = "UICardUpgradeAwardLayer.ID";

		public const string PreviewKey = "UICardUpgradeAwardLayer.Preview";

		public Transform AwardTrans;

		public float AwardScale = 0.765f;

		public Button UpgradeButton;

		public Button PreviewButton;

		public Text UpgradeConsumeNum;

		public Text PreviewConsumeNum;

		public Text CurLevel;

		public Text NextLevel;

		private int _id;

		private bool _preview;

		private bool _enoughCard;

		private bool _needLevel;

		private int _needShowTotalLevelInfo;

		private CardModel.BaseCard _baseCard;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_id = extras.GetInt("UICardUpgradeAwardLayer.ID");
				_preview = extras.GetBool("UICardUpgradeAwardLayer.Preview");
				_baseCard = Singleton<CardModel>.Ref().GetBaseCard(_id);
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			UICommonAwardIcon.Dispose(AwardTrans);
		}

		private void InitUI()
		{
			UpgradeButton.gameObject.SetActive(!_preview);
			PreviewButton.gameObject.SetActive(_preview);
			if (_baseCard == null)
			{
				return;
			}
			CurLevel.text = _baseCard.lv.ToString();
			NextLevel.text = (_baseCard.lv + 1).ToString();
			if (_baseCard.ty == CardModel.CardItemType.HeroCard && _baseCard is CardModel.HeroCard heroCard && heroCard.cfgLvUp != null)
			{
				Cfg_HeroLvUp_JsonData cfgLvUp = heroCard.cfgLvUp;
				SetConsumeNum(cfgLvUp.consumeId1, cfgLvUp.consumeNum1, cfgLvUp.consumeId2, cfgLvUp.consumeNum2, cfgLvUp.needCardTotalLevel);
				CreateAwardItemList(heroCard.cfgLvUp.levelUpAward);
			}
		}

		private void CreateAwardItemList(int awardID)
		{
			Cfg_Award_JsonData cfg = Cfg_Award_JsonReader.GetConfig(awardID);
			if (cfg == null)
			{
				return;
			}
			UICommonAwardIcon.Create(new Item(cfg.itemId1, cfg.itemNum1), AwardTrans, AwardScale);
			if (cfg.itemId2 >= 1)
			{
				UICommonAwardIcon.Create(new Item(cfg.itemId2, cfg.itemNum2), AwardTrans, AwardScale);
			}
			if (cfg.itemId3 >= 1)
			{
				UICommonAwardIcon.Create(new Item(cfg.itemId3, cfg.itemNum3), AwardTrans, AwardScale);
			}
			if (cfg.itemId4 >= 1)
			{
				UICommonAwardIcon.Create(new Item(cfg.itemId4, cfg.itemNum4), AwardTrans, AwardScale);
			}
		}

		private void SetConsumeNum(int consumeID1, int num1, int consumeID2, int num2, int needCardTotalLevel)
		{
			UpgradeConsumeNum.text = num2.ToString();
			PreviewConsumeNum.text = num2.ToString();
			_enoughCard = Singleton<ItemModel>.Ref().IsEnough(consumeID1, num1);
			_needLevel = Singleton<CardModel>.Ref().CheckNeedCardTotalLevel(needCardTotalLevel);
			_needShowTotalLevelInfo = needCardTotalLevel;
		}

		private bool IsEnough()
		{
			if (_baseCard == null)
			{
				return false;
			}
			if (_baseCard.ty == CardModel.CardItemType.EquipCard)
			{
				if (!(_baseCard is CardModel.EquipCard equipCard) || equipCard.cfgLvUp == null)
				{
					return false;
				}
				return Singleton<ItemModel>.Ref().IsEnough(equipCard.cfgLvUp.consumeId2, equipCard.cfgLvUp.consumeNum2);
			}
			if (_baseCard.ty != CardModel.CardItemType.HeroCard || !(_baseCard is CardModel.HeroCard heroCard) || heroCard.cfgLvUp == null)
			{
				return false;
			}
			return Singleton<ItemModel>.Ref().IsEnough(heroCard.cfgLvUp.consumeId2, heroCard.cfgLvUp.consumeNum2);
		}

		private void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_CardUpgrade_Award_Layer), true);
		}

		public void OnClickUpgrade()
		{
			if (!_needLevel)
			{
				ToastManage.MakeUIText(string.Format(LanguageMgr.LanguageUI("ui_lobby_teamlineup_31"), _needShowTotalLevelInfo));
				return;
			}
			if (!IsEnough())
			{
				UITools.ShowConfirm(LanguageMgr.LanguageUI("common_go_to_buy_coins"), delegate
				{
					UITools.ShowBuyCurrencyDialog(CurrencyType.Coin, OnClose);
				}, null, null, "");
				return;
			}
			if (!_enoughCard)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("ui_lobby_teamlineup_18"));
			}
			else if (_baseCard.ty == CardModel.CardItemType.HeroCard)
			{
				Singleton<CardController>.Ref().OnReq1301(_baseCard.uid, delegate
				{
					SDKManager.AddSDKEvents("reportCardUpGrad", _baseCard.rare, "");
					OnClose();
				});
			}
		}
	}
}

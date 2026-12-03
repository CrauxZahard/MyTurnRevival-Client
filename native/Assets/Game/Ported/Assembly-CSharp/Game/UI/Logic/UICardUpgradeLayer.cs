// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardUpgradeLayer, incl. <>c). All methods ported.
using System;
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
	public class UICardUpgradeLayer : BaseDialogLayer
	{
		public const string RefreshEvent = "UICardUpgradeLayer.RefreshEvent";

		private readonly string PrefabTipsItemPath = "UI_Lobby_CardUpgradeTipsItem_Prefab";

		public RectTransform Background;

		public Transform GridTrans;

		public Button UpgradeButton;

		public Button PreviewButton;

		public Text UpgradeConsumeNum;

		public Text PreviewConsumeNum;

		public Text CurLevel;

		public Text NextLevel;

		private int _id;

		private bool _isPreview;

		private bool _enoughCard;

		private bool _needLevel;

		private int _needShowTotalLevelInfo;

		private CardModel _cardModel;

		private CardModel.BaseCard _baseCard;

		private void Awake()
		{
			_cardModel = Singleton<CardModel>.Ref();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_id = intent.GetExtras().GetInt("id");
			_isPreview = intent.GetExtras().GetBool("isPreview");
		}

		private void Start()
		{
			InitUI();
		}

		private void InitUI()
		{
			_baseCard = _cardModel.Get(_id);
			UpgradeButton.gameObject.SetActive(!_isPreview);
			PreviewButton.gameObject.SetActive(_isPreview);
			CurLevel.text = _baseCard.lv.ToString();
			NextLevel.text = (_baseCard.lv + 1).ToString();
			if (_baseCard.ty == CardModel.CardItemType.EquipCard)
			{
				CardModel.EquipCard equipCard = _baseCard as CardModel.EquipCard;
				SetConsumeNum(equipCard.cfgLvUp.consumeId1, equipCard.cfgLvUp.consumeNum1, equipCard.cfgLvUp.consumeId2, equipCard.cfgLvUp.consumeNum2, equipCard.cfgLvUp.needCardTotalLevel);
			}
			else
			{
				CardModel.HeroCard heroCard = _baseCard as CardModel.HeroCard;
				SetConsumeNum(heroCard.cfgLvUp.consumeId1, heroCard.cfgLvUp.consumeNum1, heroCard.cfgLvUp.consumeId2, heroCard.cfgLvUp.consumeNum2, heroCard.cfgLvUp.needCardTotalLevel);
			}
			ClearAllTips();
			CreateTipsList();
		}

		private void CreateTipsList()
		{
			if (GridTrans == null)
			{
				return;
			}
			foreach (CardModel.CardUpdateTipsCell cell in _cardModel.CreateCardUpgradeTipsCells(_id))
			{
				UICardUpgradeTipsItem item = AssetBundleManager.Instance.LoadPrefabNotPool<GameObject>(LoadConfigMgr.GetResourceCode(PrefabTipsItemPath)).GetComponent<UICardUpgradeTipsItem>();
				item.Init(_isPreview, cell);
				item.gameObject.transform.SetParent(GridTrans, false);
			}
		}

		private void ClearAllTips()
		{
			if (GridTrans == null)
			{
				return;
			}
			UICardUpgradeTipsItem[] items = GridTrans.GetComponentsInChildren<UICardUpgradeTipsItem>();
			if (items != null && items.Length != 0)
			{
				Array.ForEach(items, delegate(UICardUpgradeTipsItem t)
				{
					UnityEngine.Object.DestroyImmediate(t.gameObject);
				});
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
				CardModel.EquipCard equipCard = _baseCard as CardModel.EquipCard;
				if (equipCard == null || equipCard.cfgLvUp == null)
				{
					return false;
				}
				return Singleton<ItemModel>.Ref().IsEnough(equipCard.cfgLvUp.consumeId2, equipCard.cfgLvUp.consumeNum2);
			}
			CardModel.HeroCard heroCard = _baseCard as CardModel.HeroCard;
			if (heroCard == null || heroCard.cfgLvUp == null)
			{
				return false;
			}
			return Singleton<ItemModel>.Ref().IsEnough(heroCard.cfgLvUp.consumeId2, heroCard.cfgLvUp.consumeNum2);
		}

		private void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_CardUpgrade_Prefab), true);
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
				return;
			}
			if (_baseCard.ty == CardModel.CardItemType.HeroCard)
			{
				Singleton<CardController>.Ref().OnReq1301(_baseCard.uid, delegate
				{
					// REVIVAL: AddSDKEvents only reaches the analytics SDKs when SysPlatform.IsUsingSDK() (false in the revival).
					SDKManager.AddSDKEvents("reportCardUpGrad", _baseCard.rare, "");
					OnClose();
				});
			}
			else if (_baseCard.ty == CardModel.CardItemType.EquipCard)
			{
				Singleton<CardController>.Ref().OnReq1303(_baseCard.id, delegate
				{
					// REVIVAL: AddSDKEvents only reaches the analytics SDKs when SysPlatform.IsUsingSDK() (false in the revival).
					SDKManager.AddSDKEvents("reportCardUpGrad", _baseCard.rare, "");
					OnClose();
				});
			}
		}

		[EventMethod("UICardUpgradeLayer.RefreshEvent")]
		private void OnRefreshEvent(params object[] param)
		{
			if (param != null && param.Length >= 2 && (int)param[0] == _id)
			{
				_isPreview = (bool)param[1];
				InitUI();
			}
		}
	}
}

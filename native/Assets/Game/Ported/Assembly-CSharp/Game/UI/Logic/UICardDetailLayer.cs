// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardDetailLayer incl. <>c__DisplayClass40_0). All methods ported
// (incl. ctor field initializers).
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardDetailLayer : BaseDialogLayer
	{
		private readonly string[] ImgCardRarePaths = new string[3] { "UI_Common_Card_CopperIcon", "UI_Common_Card_SilverIcon", "UI_Common_Card_GoldIcon" };

		private readonly string PrefabCardPath = "UI_Common_CardCell_Prefab";

		private readonly string UpgradeBarAnimPath = "UI_Lobby_Card_ProgressBarFlowEffect_NoMask";

		public UICardDetailScrollView scrollView;

		public Transform TranOneCard;

		private RecycleAsset AnimProcressFull;

		public Transform TranProgress;

		public Image ImgProgress;

		public Image ImgProgressFull;

		public Image ImgProgressTy;

		public Image ImgProgressLv;

		public Text TextNum;

		public RectTransform PanelButton;

		public Button BtnOk;

		public Button BtnUpgrade;

		public Button BtnPreview;

		public Button BtnMax;

		public Button BtnUnUpgrade;

		public Text TextUnActive;

		public Text TextConsumeNum;

		public Text TextPreviewConsumeNum;

		private readonly float _maxProgressWidth = 148f;

		private int _id;

		private bool _isJustLookOver;

		private CardModel _cardModel;

		private ItemModel _itemModel;

		private CardModel.BaseCard _baseCard;

		private void Awake()
		{
			_cardModel = Singleton<CardModel>.Ref();
			_itemModel = Singleton<ItemModel>.Ref();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			OnUnRegisterEvent();
			if (AnimProcressFull != null)
			{
				AnimProcressFull.DoRecycle();
				AnimProcressFull = null;
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_id = extras.GetInt("id");
				_isJustLookOver = extras.GetBool("isJustLookOver");
			}
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("CardController.OnRefreshCard", OnRefreshCard);
			UITools.ReceiveMessage("CardController.OnCardUpgrade", OnRefreshCard);
			UITools.ReceiveMessage("CardController.OnRefreshSkin", OnRefreshSkin);
		}

		private void OnUnRegisterEvent()
		{
			UITools.RemoveMessage("CardController.OnRefreshCard", OnRefreshCard);
			UITools.RemoveMessage("CardController.OnCardUpgrade", OnRefreshCard);
			UITools.RemoveMessage("CardController.OnRefreshSkin", OnRefreshSkin);
		}

		private void OnRefreshCard(object[] param)
		{
			FullUI();
		}

		private void OnRefreshSkin(object[] param)
		{
			List<CardModel.CardDetail> list = _cardModel.CreateCardDetail(_id);
			if (list != null && list.Count >= 1)
			{
				scrollView.UpdateData(list);
			}
		}

		private void Start()
		{
			FullUI();
			CheckJustLookOver();
		}

		private void CheckJustLookOver()
		{
			PanelButton.gameObject.SetActive(!_isJustLookOver);
			BtnOk.gameObject.SetActive(_isJustLookOver);
		}

		private void FullUI()
		{
			CardModel.BaseCard baseCard = _cardModel.Get(_id);
			if (baseCard == null)
			{
				baseCard = _cardModel.GetUnActive(_id);
			}
			if (baseCard != null)
			{
				_baseCard = baseCard;
			}
			else
			{
				_baseCard = _cardModel.GetUnActive2(_id);
				if (_baseCard == null)
				{
					return;
				}
			}
			ResetBtnTextNum();
			switch (_baseCard.ty)
			{
			case CardModel.CardItemType.EquipCard:
				FullUIEquip(_baseCard);
				break;
			case CardModel.CardItemType.ItemCard:
				FullUIItem(_baseCard);
				break;
			default:
				FullUIHero(_baseCard);
				break;
			}
		}

		private void FullUIHero(CardModel.BaseCard baseCard)
		{
			TranProgress.gameObject.SetActive(true);
			if (baseCard.active)
			{
				FullUIProgressHero(baseCard);
				ShowUpgradeButtonForHero();
			}
			else
			{
				if (!(baseCard is CardModel.HeroCard heroCard))
				{
					return;
				}
				ShowUnActiveImgProgressTy(heroCard.cfg.rare);
			}
			scrollView.gameObject.SetActive(true);
			List<CardModel.CardDetail> list = _cardModel.CreateCardDetail(_id);
			if (list != null && list.Count >= 1)
			{
				scrollView.UpdateData(list);
			}
		}

		private void FullUIEquip(CardModel.BaseCard baseCard)
		{
			TranProgress.gameObject.SetActive(true);
			if (baseCard.active)
			{
				FullUIProgressEquip(baseCard);
				ShowUpgradeButtonForEquip();
			}
			else
			{
				if (!(baseCard is CardModel.EquipCard equipCard))
				{
					return;
				}
				ShowUnActiveImgProgressTy(equipCard.cfg.rare);
			}
			TranOneCard.gameObject.SetActive(true);
			CreateOneCard();
		}

		private void FullUIItem(CardModel.BaseCard baseCard)
		{
			TranProgress.gameObject.SetActive(false);
			if (baseCard.active)
			{
				BtnUnUpgrade.gameObject.SetActive(true);
			}
			else
			{
				TextUnActive.gameObject.SetActive(true);
			}
			TranOneCard.gameObject.SetActive(true);
			CreateOneCard();
		}

		private void CreateOneCard()
		{
			List<CardModel.CardDetail> list = _cardModel.CreateCardDetail(_id);
			if (list == null || list.Count == 0)
			{
				return;
			}
			UICardDetailCell cell = TranOneCard.GetComponentInChildren<UICardDetailCell>();
			if (cell != null)
			{
				cell.RefreshFullUI(list[0]);
				return;
			}
			AssetBundleManager.Instance.LoadPrefabAsync(LoadConfigMgr.GetResourceCode(PrefabCardPath), delegate(RecycleAsset asset)
			{
				UICardDetailCell component = asset.GetComponent<UICardDetailCell>();
				component.Init(list[0], true, true);
				component.SetShowUpgradeAnim();
				component.gameObject.transform.SetParent(TranOneCard, false);
			});
		}

		private bool CheckConsume(int consumeId, int consumeNum)
		{
			ItemModel.Item item = _itemModel.GetItem(consumeId);
			if (item == null)
			{
				return false;
			}
			return item.num >= consumeNum;
		}

		private void ShowBtnTextNum()
		{
			TextPreviewConsumeNum.color = Color.red;
		}

		private void ResetBtnTextNum()
		{
			TextPreviewConsumeNum.color = Color.white;
		}

		private void FullUIProgressHero(CardModel.BaseCard baseCard)
		{
			ImgProgressTy.gameObject.SetActive(true);
			CardModel.HeroCard heroCard = baseCard as CardModel.HeroCard;
			ItemModel.Item item = _itemModel.GetItem(heroCard.cfgLvUp.consumeId1);
			int num = (item != null) ? item.num : 0;
			DoProcress(num, heroCard.cfgLvUp.consumeNum1);
			Cfg_HeroLvUp_JsonData cfgLvUp = heroCard.cfgLvUp;
			AddUpgradeBarAnim(cfgLvUp.consumeId1, cfgLvUp.consumeNum1, cfgLvUp.consumeId2, cfgLvUp.consumeNum2, cfgLvUp.needCardTotalLevel);
			bool consume1 = CheckConsume(heroCard.cfgLvUp.consumeId1, heroCard.cfgLvUp.consumeNum1);
			bool consume2 = CheckConsume(heroCard.cfgLvUp.consumeId2, heroCard.cfgLvUp.consumeNum2);
			bool totalLevel = Singleton<CardModel>.Ref().CheckNeedCardTotalLevel(heroCard.cfgLvUp.needCardTotalLevel);
			BtnUpgrade.gameObject.SetActive(consume1 && consume2 && totalLevel);
			BtnPreview.gameObject.SetActive(!consume1 || !consume2 || !totalLevel);
			if (!consume2)
			{
				ShowBtnTextNum();
			}
			ShowImgProgressTy(heroCard.cfg.rare);
		}

		private void FullUIProgressEquip(CardModel.BaseCard baseCard)
		{
			ImgProgressTy.gameObject.SetActive(true);
			CardModel.EquipCard equipCard = baseCard as CardModel.EquipCard;
			ItemModel.Item item = _itemModel.GetItem(equipCard.cfgLvUp.consumeId1);
			int num = (item != null) ? item.num : 0;
			DoProcress(num, equipCard.cfgLvUp.consumeNum1);
			Cfg_EquipLvUp_JsonData cfgLvUp = equipCard.cfgLvUp;
			AddUpgradeBarAnim(cfgLvUp.consumeId1, cfgLvUp.consumeNum1, cfgLvUp.consumeId2, cfgLvUp.consumeNum2, cfgLvUp.needCardTotalLevel);
			bool consume1 = CheckConsume(equipCard.cfgLvUp.consumeId1, equipCard.cfgLvUp.consumeNum1);
			bool consume2 = CheckConsume(equipCard.cfgLvUp.consumeId2, equipCard.cfgLvUp.consumeNum2);
			bool totalLevel = Singleton<CardModel>.Ref().CheckNeedCardTotalLevel(equipCard.cfgLvUp.needCardTotalLevel);
			BtnUpgrade.gameObject.SetActive(consume1 && consume2 && totalLevel);
			BtnPreview.gameObject.SetActive(!consume1 || !consume2 || !totalLevel);
			if (!consume2)
			{
				ShowBtnTextNum();
			}
			ShowImgProgressTy(equipCard.cfg.rare);
		}

		private void DoProcress(int num, int needNum)
		{
			if (needNum != -1)
			{
				TextNum.text = string.Format("{0}/{1}", num, needNum);
			}
			else
			{
				TextNum.text = string.Format("{0}", num);
				BtnMax.gameObject.SetActive(true);
			}
			int clamped = Mathf.Clamp(num, 0, needNum);
			float width = _maxProgressWidth * (float)clamped / (float)needNum;
			Vector2 sizeDelta = new Vector2(width, ImgProgressFull.rectTransform.sizeDelta.y);
			ImgProgressFull.gameObject.SetActive(num >= needNum);
			ImgProgress.gameObject.SetActive(num < needNum);
			ImgProgressLv.gameObject.SetActive(num >= needNum);
			((num >= needNum) ? ImgProgressFull : ImgProgress).rectTransform.sizeDelta = sizeDelta;
			if (needNum == -1)
			{
				ImgProgressLv.gameObject.SetActive(false);
			}
		}

		private void ShowUnActiveImgProgressTy(int rare)
		{
			ShowImgProgressTy(rare);
			TextUnActive.gameObject.SetActive(true);
			ImgProgressFull.gameObject.SetActive(false);
			ImgProgressLv.gameObject.SetActive(false);
			TextNum.gameObject.SetActive(false);
		}

		private void ShowImgProgressTy(int rare)
		{
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(ImgCardRarePaths[rare - 1]));
			if (sprite != null)
			{
				ImgProgressTy.sprite = sprite;
			}
		}

		private void AddUpgradeBarAnim(int consumeId1, int consumeNum1, int consumeId2, int consumeNum2, int needTotalLv)
		{
			bool consume1 = CheckConsume(consumeId1, consumeNum1);
			bool consume2 = CheckConsume(consumeId2, consumeNum2);
			bool upgradable = consume1 & consume2 & Singleton<CardModel>.Ref().CheckNeedCardTotalLevel(needTotalLv);
			ImgProgressLv.gameObject.SetActive(upgradable);
			if (upgradable)
			{
				if (AnimProcressFull != null)
				{
					AnimProcressFull.gameObject.SetActive(true);
					return;
				}
				AssetBundleManager.Instance.LoadPrefabAsync(LoadConfigMgr.GetResourceCode(UpgradeBarAnimPath), delegate(RecycleAsset asset)
				{
					AnimProcressFull = asset;
					UITools.AddChildToParent(ImgProgressFull.transform, AnimProcressFull.transform);
					(AnimProcressFull.transform as RectTransform).anchoredPosition3D = Vector3.zero;
				});
			}
			else if (AnimProcressFull != null)
			{
				AnimProcressFull.gameObject.SetActive(false);
			}
		}

		private void ShowUpgradeButtonForHero()
		{
			if (_baseCard is CardModel.HeroCard heroCard)
			{
				TextConsumeNum.text = heroCard.cfgLvUp.consumeNum2.ToString();
				TextPreviewConsumeNum.text = heroCard.cfgLvUp.consumeNum2.ToString();
			}
		}

		private void ShowUpgradeButtonForEquip()
		{
			if (_baseCard is CardModel.EquipCard equipCard)
			{
				TextConsumeNum.text = equipCard.cfgLvUp.consumeNum2.ToString();
				TextPreviewConsumeNum.text = equipCard.cfgLvUp.consumeNum2.ToString();
			}
		}

		public void OnClickUpgrade()
		{
			Singleton<CardController>.Ref().ShowCardUpgradeDialog(_id, false);
		}

		public void OnClickPreview()
		{
			Singleton<CardController>.Ref().ShowCardUpgradeDialog(_id, true);
		}

		public void OnClickMax()
		{
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("ui_lobby_card_4"));
		}

		public void OnClickSkin()
		{
			Singleton<CardController>.Ref().ShowHeroSkinDialog(_id);
		}

		public void OnClickOk()
		{
			LayerManager.CloseLayer();
		}
	}
}

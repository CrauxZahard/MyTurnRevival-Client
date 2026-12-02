// Ported from the 2.1 arm64 build (Game.UI.Logic.UIEquipDetailInfoView incl. <PlayUpgradeAnimCo>d__58,
// <PlayAttrTextAnim>d__59, <>c__DisplayClass59_0, <>c__DisplayClass70_0). All methods ported (incl. ctor field initializers).
using System.Collections;
using DG.Tweening;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_Equip_Info_View")]
	public class UIEquipDetailInfoView : UIView<UIEquipDetailInfoView>
	{
		public TextMeshProUGUI TextStar;

		public TextMeshProUGUI Name;

		public Text Description;

		public Text LevelName;

		public Text Level;

		public OutlineEx OutlineTextlv;

		public Text HP;

		public Text Attack;

		public RectTransform ProgressBar;

		public RectTransform ProgressBarFull;

		public Image CardRarityIcon;

		public GameObject LevelUpTip;

		public Text ProgressValue;

		public GameObject UnActiveObj;

		private RecycleAsset AnimProcressFull;

		public GameObject UpgradeObj;

		public GameObject UpgradeVfx;

		public GameObject UpgradeButton;

		public GameObject PreviewButton;

		public Button OverFlowConvertButton;

		public Text OverFlowConvertButtonTxt;

		public Color NormalCorlor_Covert;

		public Color DisabledColor_Covert;

		public Text ConsumeNum;

		public Text PreviewConsumeNum;

		public Color NormalColor = Color.white;

		public Color DisabledColor = Color.red;

		public UINumberAnim HPAnim;

		public UINumberAnim AttackAnim;

		public TextMeshProUGUI HPAddValue;

		public GameObject HPAddValueAnimObj;

		public TextMeshProUGUI AttackAddValue;

		public GameObject AttackAddValueAnimObj;

		public GameObject UpgradeEffect;

		public GameObject AttributeEffect;

		public Image FlashCardIcon;

		public RectTransform FlashCardRedPointTrans;

		private const string UpgradeBarAnimPath = "UI_Lobby_Card_ProgressBarFlowEffect_NoMask";

		private const string HP_UPGRADE_ANIM_ID = "UICardDetailInfoView.HPUpgradeAnimID";

		private const string ATTACK_UPGRADE_ANIM_ID = "UICardDetailInfoView.AttackUpgradeAnimID";

		private const float _maxProgressWidth = 184f;

		protected CardModel.BaseCard _baseCard;

		private const float _numberAnimTime = 0.65f;

		private const float _numberScaleAnimTime = 0.065f;

		private bool _isPlayUpgradeAnim;

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_baseCard = (bundle != null) ? bundle.GetObject<CardModel.BaseCard>("BaseCardKey") : null;
			InitUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			DoRecycle();
			_baseCard = null;
		}

		private void Reset()
		{
			Name.text = string.Empty;
			Description.text = string.Empty;
			SetConsumeState(true);
			_isPlayUpgradeAnim = false;
			StopAllCoroutines();
			DOTween.Kill(HP_UPGRADE_ANIM_ID);
			DOTween.Kill(ATTACK_UPGRADE_ANIM_ID);
			AttackAddValue.text = string.Empty;
			HPAddValue.text = string.Empty;
			SetHPAddValueAnimEnabled(false);
			SetAttackAnimEnabled(false);
			UpgradeEffect.SetActive(false);
			AttributeEffect.SetActive(false);
			ProgressValue.text = string.Empty;
			ProgressBarFull.gameObject.SetActive(false);
			UnActiveObj.SetActive(false);
			ProgressBar.sizeDelta = new Vector2(0f, ProgressBar.sizeDelta.y);
			UpgradeObj.SetActive(false);
		}

		private void InitUI()
		{
			Reset();
			if (_baseCard == null)
			{
				return;
			}
			CardModel.EquipCard equipCard = _baseCard as CardModel.EquipCard;
			if (equipCard != null)
			{
				Name.text = equipCard.cfgItem.itemName;
				Description.text = equipCard.cfg.story;
			}
			TextStar.text = _baseCard.star.ToString();
			InitCardRarity(_baseCard.rare);
			UpgradeObj.SetActive(_baseCard.active);
			UnActiveObj.SetActive(!_baseCard.active);
			SetFlashCardIcon(_baseCard.flashCardType);
			RefreshUI();
			RefreshRedPoint();
		}

		private void RefreshUI(bool isUpgrade = false)
		{
			if (_baseCard == null)
			{
				return;
			}
			CardModel.EquipCard equipCard = _baseCard as CardModel.EquipCard;
			Level.text = _baseCard.lv.ToString();
			OutlineTextlv.effectColor = Constant.ImgCardRareColor[equipCard.cfg.rare - 1];
			LevelName.color = Constant.ImgCardRareColor[equipCard.cfg.rare - 1];
			HP.text = equipCard.cfgLvUp.hpMaxAdd.ToString();
			Attack.text = equipCard.cfgLvUp.atkAdd.ToString();
			if (equipCard.active)
			{
				RefreshProgress(equipCard.cfgLvUp);
			}
			if (isUpgrade)
			{
				PlayUpgradeAnim();
			}
		}

		private void DoRecycle()
		{
			if (AnimProcressFull != null)
			{
				AnimProcressFull.DoRecycle();
				AnimProcressFull = null;
			}
		}

		private void InitCardRarity(int rare)
		{
			Sprite sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[rare - 1]));
			if (sprite != null)
			{
				CardRarityIcon.sprite = sprite;
			}
		}

		private void RefreshProgress(Cfg_EquipLvUp_JsonData lvUpJsonData)
		{
			if (lvUpJsonData == null)
			{
				return;
			}
			ConsumeNum.text = lvUpJsonData.consumeNum2.ToString();
			PreviewConsumeNum.text = lvUpJsonData.consumeNum2.ToString();
			ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(lvUpJsonData.consumeId1);
			DoProcress((item != null) ? item.num : 0, lvUpJsonData.consumeNum1);
			AddUpgradeBarAnim(lvUpJsonData.consumeId1, lvUpJsonData.consumeNum1, lvUpJsonData.consumeId2, lvUpJsonData.consumeNum2, lvUpJsonData.needCardTotalLevel);
			bool enough1 = Singleton<ItemModel>.Ref().IsEnough(lvUpJsonData.consumeId1, lvUpJsonData.consumeNum1);
			bool enough2 = Singleton<ItemModel>.Ref().IsEnough(lvUpJsonData.consumeId2, lvUpJsonData.consumeNum2);
			bool totalLevel = Singleton<CardModel>.Ref().CheckNeedCardTotalLevel(lvUpJsonData.needCardTotalLevel);
			bool upgradable = enough1 & enough2 & totalLevel;
			UpgradeButton.SetActive(upgradable);
			UpgradeVfx.SetActive(upgradable);
			PreviewButton.SetActive(!upgradable);
		}

		private void SetConsumeState(bool enabled)
		{
			PreviewConsumeNum.color = enabled ? NormalColor : DisabledColor;
		}

		private void AddUpgradeBarAnim(int consumeId1, int consumeNum1, int consumeId2, int consumeNum2, int needTotalLv)
		{
			if (consumeNum1 == -1)
			{
				if (AnimProcressFull != null)
				{
					AnimProcressFull.gameObject.SetActive(false);
				}
				return;
			}
			bool enough1 = Singleton<ItemModel>.Ref().IsEnough(consumeId1, consumeNum1);
			bool enough2 = Singleton<ItemModel>.Ref().IsEnough(consumeId2, consumeNum2);
			bool upgradable = enough1 & enough2 & Singleton<CardModel>.Ref().CheckNeedCardTotalLevel(needTotalLv);
			LevelUpTip.SetActive(upgradable);
			if (AnimProcressFull != null)
			{
				AnimProcressFull.gameObject.SetActive(upgradable);
			}
			else if (upgradable)
			{
				AssetBundleManager.Instance.LoadPrefabAsync(LoadConfigMgr.GetResourceCode(UpgradeBarAnimPath), delegate(RecycleAsset asset)
				{
					AnimProcressFull = asset;
					UITools.AddChildToParent(ProgressBarFull.transform, AnimProcressFull.transform);
					(AnimProcressFull.transform as RectTransform).anchoredPosition = Vector2.zero;
				});
			}
		}

		private void DoProcress(int num, int needNum)
		{
			if (needNum != -1)
			{
				ProgressValue.text = string.Format("{0}/{1}", num, needNum);
				OverFlowConvertButton.gameObject.SetActive(false);
			}
			else
			{
				ProgressValue.text = string.Format("{0}", num);
				OverFlowConvertButton.gameObject.SetActive(true);
				SetOverFlowConvertButton(num > 0);
			}
			int clamped = Mathf.Clamp(num, 0, needNum);
			Vector2 sizeDelta = new Vector2((float)clamped * _maxProgressWidth / (float)needNum, ProgressBarFull.sizeDelta.y);
			ProgressBarFull.gameObject.SetActive(num >= needNum);
			ProgressBar.gameObject.SetActive(num < needNum);
			LevelUpTip.SetActive(num >= needNum && needNum != -1);
			((num >= needNum) ? ProgressBarFull : ProgressBar).sizeDelta = sizeDelta;
		}

		private void SetOverFlowConvertButton(bool enable)
		{
			if (OverFlowConvertButton != null)
			{
				OverFlowConvertButton.image.sprite = enable ? OverFlowConvertButton.spriteState.pressedSprite : OverFlowConvertButton.spriteState.disabledSprite;
			}
			if (OverFlowConvertButtonTxt != null)
			{
				OverFlowConvertButtonTxt.color = enable ? NormalCorlor_Covert : DisabledColor_Covert;
			}
		}

		private void PlayUpgradeAnim()
		{
			StopCoroutine("PlayUpgradeAnimCo");
			StartCoroutine("PlayUpgradeAnimCo");
		}

		private IEnumerator PlayUpgradeAnimCo()
		{
			_isPlayUpgradeAnim = true;
			ResetAttrValue();
			UpgradeEffect.gameObject.SetActive(true);
			AttributeEffect.gameObject.SetActive(true);
			yield return PlayAttrTextAnim();
			_isPlayUpgradeAnim = false;
		}

		private IEnumerator PlayAttrTextAnim()
		{
			Cfg_EquipLvUp_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_EquipLvUp_Json.json") as Cfg_EquipLvUp_JsonReader;
			Cfg_EquipLvUp_JsonData lvUpCfg = reader.GetEquipLvUpCfg(_baseCard.id, _baseCard.lv);
			HPAnim.Do(HP, _numberAnimTime, lvUpCfg.hpMaxAdd);
			AttackAnim.Do(Attack, _numberAnimTime, lvUpCfg.atkAdd);
			int hpAdded = int.Parse(HPAddValue.text);
			HPAddValue.text = string.Format("+{0}", hpAdded);
			DOTween.Kill(HP_UPGRADE_ANIM_ID);
			Sequence hpSequence = DOTween.Sequence();
			hpSequence.Append(HP.transform.DOScale(1.4f, _numberScaleAnimTime));
			hpSequence.Append(HP.transform.DOScale(1f, _numberScaleAnimTime));
			hpSequence.OnStart(delegate
			{
				SetHPAddValueAnimEnabled(false);
			}).OnComplete(delegate
			{
				SetHPAddValueAnimEnabled(hpAdded > 0);
			}).SetLoops(hpAdded)
				.SetId(HP_UPGRADE_ANIM_ID);
			int attackAdded = int.Parse(AttackAddValue.text);
			AttackAddValue.text = string.Format("+{0}", attackAdded);
			if (attackAdded >= 1)
			{
				DOTween.Kill(ATTACK_UPGRADE_ANIM_ID);
				Sequence attackSequence = DOTween.Sequence();
				attackSequence.Append(Attack.transform.DOScale(1.4f, _numberScaleAnimTime));
				attackSequence.Append(Attack.transform.DOScale(1f, _numberScaleAnimTime));
				attackSequence.OnStart(delegate
				{
					SetAttackAnimEnabled(false);
				}).OnComplete(delegate
				{
					SetAttackAnimEnabled(attackAdded > 0);
				}).SetLoops(attackAdded)
					.SetId(ATTACK_UPGRADE_ANIM_ID);
			}
			yield return null;
		}

		private void ResetAttrValue()
		{
			Cfg_EquipLvUp_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_EquipLvUp_Json.json") as Cfg_EquipLvUp_JsonReader;
			Cfg_EquipLvUp_JsonData curCfg = reader.GetEquipLvUpCfg(_baseCard.id, _baseCard.lv);
			Cfg_EquipLvUp_JsonData lastCfg = reader.GetEquipLvUpCfg(_baseCard.id, _baseCard.lv - 1);
			HP.text = lastCfg.hpMaxAdd.ToString();
			Attack.text = lastCfg.atkAdd.ToString();
			int hpAdded = curCfg.hpMaxAdd - lastCfg.hpMaxAdd;
			HPAddValue.text = hpAdded.ToString();
			int attackAdded = curCfg.atkAdd - lastCfg.atkAdd;
			AttackAddValue.text = attackAdded.ToString();
			AttackAddValue.gameObject.SetActive(attackAdded > 0);
		}

		private void SetHPAddValueAnimEnabled(bool enabled = true)
		{
			if (HPAddValueAnimObj != null && HPAddValueAnimObj.activeSelf != enabled)
			{
				HPAddValueAnimObj.SetActive(enabled);
			}
		}

		private void SetAttackAnimEnabled(bool enabled = true)
		{
			if (AttackAddValueAnimObj != null && AttackAddValueAnimObj.activeSelf != enabled)
			{
				AttackAddValueAnimObj.SetActive(enabled);
			}
		}

		protected void SetFlashCardIcon(int flashCardType)
		{
			FlashCardIcon.sprite = UITools.LoadObject<Sprite>(UIFlashCardOverviewLayer.IconPath(flashCardType));
		}

		protected void OnUnlockFlashCard(CardDetailModel.CollectingItem collectingItem)
		{
			if (collectingItem != null)
			{
				Singleton<CollectingController>.Ref().OnReq1611(collectingItem.ActivateItemID, 1, 4);
			}
		}

		protected void OnUseFlashCard(CardDetailModel.CollectingItem collectingItem)
		{
			if (collectingItem != null)
			{
				CardDetailModel.FlashCardItem flashCardItem = collectingItem as CardDetailModel.FlashCardItem;
				int target = (_baseCard != null) ? _baseCard.id : 0;
				Singleton<CollectingController>.Ref().OnReq1612(target, collectingItem.ActivateItemID, flashCardItem.CardType);
			}
		}

		protected bool IsNew()
		{
			if (_baseCard == null)
			{
				return false;
			}
			System.Collections.Generic.List<int> redPosListFromType = Singleton<RedPointModel>.Ref().GetRedPosListFromType(16);
			if (redPosListFromType != null && redPosListFromType.Count >= 1)
			{
				for (int i = 0; i < redPosListFromType.Count; i++)
				{
					Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(redPosListFromType[i]);
					if (config != null)
					{
						Cfg_FlashCard_JsonData config2 = Cfg_FlashCard_JsonReader.GetConfig(config.para1);
						if (config2 != null && config2.cardId == _baseCard.id)
						{
							return true;
						}
					}
				}
			}
			return Singleton<ItemModel>.Ref().GetNewAddItemNum(ItemType.FlashCard, _baseCard.id) > 0;
		}

		protected void RefreshRedPoint()
		{
			FlashCardModel flashCardModel = Singleton<FlashCardModel>.Ref();
			int unlockableFlashCardNum = flashCardModel.GetUnlockableFlashCardNum((_baseCard != null) ? _baseCard.id : 0);
			Singleton<RedPointController>.Ref().CreateRedPoint(FlashCardRedPointTrans, RedPointType.GreenImgAndNum, unlockableFlashCardNum);
		}

		public void OnUpgradeClicked()
		{
			if (!_isPlayUpgradeAnim)
			{
				Singleton<CardController>.Ref().ShowCardUpgradeDialog(_baseCard.id, false);
			}
		}

		public void OnPreviewClicked()
		{
			Singleton<CardController>.Ref().ShowCardUpgradeDialog(_baseCard.id, true);
		}

		public void OnOverFlowConvertClicked()
		{
			CardModel.EquipCard equipCard = _baseCard as CardModel.EquipCard;
			if (equipCard == null || equipCard.cfgLvUp == null)
			{
				return;
			}
			ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(equipCard.cfgLvUp.consumeId1);
			if (item == null || item.num <= 0)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("ui_lobby_card_11"));
				return;
			}
			int itemID = equipCard.cfgLvUp.consumeId1;
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemID);
			if (config != null)
			{
				Cfg_Item_JsonData changeConfig = Cfg_Item_JsonReader.GetConfig(config.overflowChangeItem);
				UITools.ShowConfirm(string.Format(LanguageMgr.LanguageUI("ui_lobby_card_12"), item.num, config.itemName, Mathf.FloorToInt(config.overflowChangeItemNum * (float)item.num), (changeConfig != null) ? changeConfig.itemName : string.Empty), delegate
				{
					Singleton<CardController>.Ref().OnReq1305(itemID);
				}, null, null, "");
			}
		}

		public void OnFlashCardClicked()
		{
			if (_baseCard != null && _baseCard.active)
			{
				Intent intent = new Intent(LayerType.UI_Lobby_FlashCard_Layer);
				intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
				Bundle bundle = new Bundle();
				bundle.PutObject("UICollectionOverviewLayer.BaseCard", _baseCard);
				bundle.PutObject<System.Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.UseItemCallback", OnUseFlashCard);
				bundle.PutObject<System.Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.UnlockItemCallback", OnUnlockFlashCard);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
			else
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_CardDetailInfo_Prefab_30"));
			}
		}

		[EventMethod("PlayerController.RefreshPlayerCoin")]
		private void OnRefreshPlayerCoinEvent(params object[] param)
		{
			if (_baseCard == null || !_baseCard.active)
			{
				return;
			}
			CardModel.EquipCard equipCard = _baseCard as CardModel.EquipCard;
			if (equipCard == null)
			{
				return;
			}
			Cfg_EquipLvUp_JsonData cfgLvUp = equipCard.cfgLvUp;
			if (cfgLvUp != null && cfgLvUp.consumeNum1 != -1)
			{
				bool enough1 = Singleton<ItemModel>.Ref().IsEnough(cfgLvUp.consumeId1, cfgLvUp.consumeNum1);
				bool enough2 = Singleton<ItemModel>.Ref().IsEnough(cfgLvUp.consumeId2, cfgLvUp.consumeNum2);
				bool upgradable = enough1 & enough2 & Singleton<CardModel>.Ref().CheckNeedCardTotalLevel(cfgLvUp.needCardTotalLevel);
				UpgradeButton.SetActive(upgradable);
				UpgradeVfx.SetActive(upgradable);
				PreviewButton.SetActive(!upgradable);
				UITools.DispatchMessage("UICardUpgradeLayer.RefreshEvent", _baseCard.id, enough2);
			}
		}

		[EventMethod("CardController.OnCardUpgrade")]
		private void OnCardUpgradeEvent(params object[] param)
		{
			RefreshUI(true);
		}

		[EventMethod("CardController.OnRefreshCard")]
		private void OnCardRefreshEvent(params object[] param)
		{
			RefreshUI();
		}

		[EventMethod("CardController.CardOverFlowConvertSuccessEvent")]
		private void OnCardOverFlowConvertSuccessEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || _baseCard == null)
			{
				return;
			}
			CardModel.EquipCard equipCard = _baseCard as CardModel.EquipCard;
			if (equipCard != null && equipCard.cfgLvUp != null && (int)param[0] == equipCard.cfgLvUp.consumeId1)
			{
				DoProcress(0, -1);
			}
		}

		[EventMethod("CollectingController.UseItemEvent")]
		private void OnUseItemEvent(params object[] param)
		{
			if ((CollectingType)param[0] == CollectingType.FlashCard)
			{
				int id = (int)param[1];
				_baseCard = Singleton<CardModel>.Ref().Get(id);
				SetFlashCardIcon(_baseCard.flashCardType);
				UITools.DispatchMessage("UICollectionOverviewLayer.UseItemEvent", CollectingType.FlashCard, _baseCard.flashCard);
			}
		}

		[EventMethod("CollectingController.CollectionItemActivetedEvent")]
		private void OnCollectionItemActivetedEvent(params object[] param)
		{
			if (param != null && param.Length != 0 && (CollectingType)param[0] == CollectingType.FlashCard)
			{
				RefreshRedPoint();
			}
		}
	}
}

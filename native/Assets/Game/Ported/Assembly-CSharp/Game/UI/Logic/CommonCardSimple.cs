// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonCardSimple). All methods ported.
// REVIVAL: SetGray tolerates a missing TalentIcon (docs/CLIENT_PATCHES.md).
using System;
using DG.Tweening;
using Game.Config;
using Game.Manager;
using Game.Model;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonCardSimple : CommonCardBase
	{
		public RectTransform TranRoot;

		public Image ImgFrameBg;

		public Image ImgIcon;

		public Image ImgBack;

		public Button BtnIcon;

		public Image ImgButton;

		public RectTransform TranStar;

		public Text TextStar;

		public Image ImgCardRare;

		public TextMeshProUGUI TextLv;

		public Image ImgTask;

		public GameObject TalentObj;

		public Image TalentIcon;

		private string _heroUID;

		private int _id;

		private CardModel.CardItemType _ty;

		private Action<CommonCardSimple> _clickAction;

		private Action<CommonCardSimple> _longClickAction;

		private Action<CommonCardSimple> _longClickCancelAction;

		private CardModel _cardModel;

		private CardModel.BaseCard _baseCard;

		private int _fullLv = -1;

		private int _skinID = -1;

		private int _flashCard = -1;

		private int _talentID = -1;

		public bool _autoRefreshTalent = true;

		private Vector2 _defaultTalentPos = Vector2.zero;

		private bool _isLongClick;

		private Vector2 _halfVector2 = new Vector2(0.5f, 0.5f);

		private Color _defaultColor = new Color(1f, 1f, 1f, 1f);

		private Color _garyColor = new Color(0.4314f, 0.4314f, 0.4314f, 0.7059f);

		private string _imgCardRareSpritePath = string.Empty;

		private string _imgFrameBgSpritePath = string.Empty;

		private string _imgIconSpritePath = string.Empty;

		private const string IMG_TASK_PATH = "UI_Common_Icon_Coupon_Task1";

		private int FlashCardType
		{
			get
			{
				if (_flashCard != -1)
				{
					return FlashCardModel.GetTypeByItemID(_flashCard);
				}
				if (_baseCard != null)
				{
					return _baseCard.flashCardType;
				}
				return 0;
			}
		}

		private void Awake()
		{
			_cardModel = Singleton<CardModel>.Ref();
			if (TalentObj != null)
			{
				_defaultTalentPos = (TalentObj.transform as RectTransform).anchoredPosition;
			}
			UITools.ReceiveMessage("CollectingController.UseItemEvent", OnUseItemEvent);
			UITools.ReceiveMessage("CollectingController.CollectionItemRelockedEvent", OnCollectionItemRelockedEvent);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("CollectingController.UseItemEvent", OnUseItemEvent);
			UITools.RemoveMessage("CollectingController.CollectionItemRelockedEvent", OnCollectionItemRelockedEvent);
		}

		public override void OnReset()
		{
			base.OnReset();
			SetInteractable(true);
			TranRoot.pivot = _halfVector2;
			TranRoot.anchorMax = _halfVector2;
			TranRoot.anchorMin = _halfVector2;
			ImgBack.gameObject.SetActive(false);
			ImgCardRare.gameObject.SetActive(false);
			TranStar.gameObject.SetActive(false);
			_fullLv = -1;
			_skinID = -1;
			_flashCard = -1;
			_talentID = -1;
			_clickAction = null;
			_longClickAction = null;
			_longClickCancelAction = null;
			_isLongClick = false;
			_autoRefreshTalent = true;
			ImgButton.raycastTarget = true;
			base.transform.localScale = Vector3.one;
			TextLv.color = _defaultColor;
			HideLv(false);
			SetGameObjectActive(TalentObj, false);
			if (TalentObj != null)
			{
				RectTransform rectTransform = TalentObj.transform as RectTransform;
				rectTransform.anchoredPosition = _defaultTalentPos;
				rectTransform.localScale = Vector3.one;
			}
			HideTaskImg();
		}

		public override void OnRecycle()
		{
			base.OnRecycle();
			SetGray(false);
		}

		public override CardModel.BaseCard GetBaseCard()
		{
			return _baseCard;
		}

		public override void EnableTouch(bool enable)
		{
			ImgButton.raycastTarget = enable;
		}

		public int GetID()
		{
			return _id;
		}

		public int GetLv()
		{
			return _fullLv;
		}

		public string GetHeroUID()
		{
			return _heroUID;
		}

		public int GetHeroTalentID()
		{
			return _talentID;
		}

		public int GetHeroTalentSiblingIndex()
		{
			if (TalentObj != null)
			{
				return TalentObj.transform.GetSiblingIndex();
			}
			return 0;
		}

		public void Init(int id, int lv = -1, int skinID = -1, int flashCard = -1, int talentID = -1)
		{
			_id = id;
			if (lv != -1)
			{
				_fullLv = lv;
			}
			if (skinID != -1)
			{
				_skinID = skinID;
			}
			if (flashCard != -1)
			{
				_flashCard = flashCard;
			}
			if (talentID != -1)
			{
				_talentID = talentID;
			}
			_baseCard = _cardModel.GetBaseCard(id);
			if (_baseCard == null)
			{
				InitByItemID(id);
				if (_baseCard == null)
				{
					return;
				}
			}
			FullUI();
		}

		public void Init(string uid, int lv = -1, int skinID = -1, int flashCard = -1, int talentID = -1)
		{
			_heroUID = uid;
			if (lv != -1)
			{
				_fullLv = lv;
			}
			if (skinID != -1)
			{
				_skinID = skinID;
			}
			if (flashCard != -1)
			{
				_flashCard = flashCard;
			}
			if (talentID != -1)
			{
				_talentID = talentID;
			}
			_baseCard = _cardModel.Get(uid);
			if (_baseCard != null)
			{
				FullUI();
			}
		}

		private void InitByItemID(int itemID)
		{
			Cfg_Item_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader).DataInFile.TryGetValue(itemID, out value);
			if (value != null)
			{
				Init(value.para1, -1, -1, -1, -1);
			}
		}

		public void HideRarity(bool hide = true)
		{
			SetGameObjectActive(ImgCardRare.gameObject, !hide);
		}

		public void HideLv(bool hide = true)
		{
			SetGameObjectActive(TextLv.gameObject, !hide);
		}

		public void HideStar()
		{
			TranStar.gameObject.SetActive(false);
		}

		public void ShowStar()
		{
			TranStar.gameObject.SetActive(true);
		}

		public void SetStar(int star)
		{
			TextStar.text = star.ToString();
		}

		public void SetInteractable(bool b)
		{
			SetGray(!b);
			BtnIcon.interactable = b;
		}

		public void ChangeLvColor(Color color)
		{
			if (TextLv != null)
			{
				TextLv.color = color;
			}
		}

		public void SetAutoRefreshTalent(bool autoRefreshTalent)
		{
			_autoRefreshTalent = autoRefreshTalent;
		}

		private void SetGray(bool isGray)
		{
			Color color = isGray ? _garyColor : _defaultColor;
			ImgFrameBg.color = color;
			ImgIcon.color = color;
			ImgCardRare.color = color;
			// REVIVAL: prefabs without the talent widget have no TalentIcon; the original tints it unconditionally (NRE).
			if (TalentIcon != null)
			{
				TalentIcon.color = color;
			}
			else
			{
				ImgCardRare.color = color;
			}
		}

		public void SetFlipAnim()
		{
			DOTween.Sequence().Insert(0f, base.transform.DOLocalRotate(new Vector3(0f, 90f, 0f), 0.2f)).InsertCallback(0f, SetFlip).Insert(0f, base.transform.DOLocalRotate(new Vector3(0f, 180f, 0f), 0.3f))
				.SetEase(Ease.OutQuad);
		}

		public void SetFlip()
		{
			ImgBack.gameObject.SetActive(true);
			SetGameObjectActive(TalentObj, false);
		}

		public void ShowTaskImg()
		{
			bool flag = GetBaseCard() != null && Singleton<ActiveTaskModel>.Ref().IsHeroDoTask(GetBaseCard().id);
			SetGameObjectActive(ImgTask.gameObject, flag);
			if (flag)
			{
				ImgTask.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("UI_Common_Icon_Coupon_Task1"));
			}
		}

		public void HideTaskImg()
		{
			SetGameObjectActive(ImgTask.gameObject, false);
		}

		public void SetTalentActive(bool active = true)
		{
			SetGameObjectActive(TalentObj, active);
		}

		public void SetTalentPositionOffset(Vector2 offset, float scaleFactor = 1f)
		{
			if (!(TalentObj == null))
			{
				RectTransform rectTransform = TalentObj.transform as RectTransform;
				rectTransform.anchoredPosition = _defaultTalentPos + offset;
				rectTransform.localScale = scaleFactor * Vector3.one;
			}
		}

		private void SetGameObjectActive(GameObject go, bool isActive)
		{
			if (go == null)
			{
				return;
			}
			if (isActive)
			{
				if (!go.activeSelf)
				{
					go.SetActive(true);
				}
			}
			else if (go.activeSelf)
			{
				go.SetActive(false);
			}
		}

		private void FullUI()
		{
			_ty = _baseCard.ty;
			switch (_baseCard.ty)
			{
			case CardModel.CardItemType.HeroCard:
				FullUIHero();
				break;
			case CardModel.CardItemType.EquipCard:
				FullUIEquip();
				break;
			case CardModel.CardItemType.ItemCard:
				FullUIItem();
				break;
			}
		}

		public void RefreshImgFrameBg(int colorTy = 0)
		{
			int flashCardType = FlashCardType;
			string text = (colorTy >= 1) ? FlashCardModel.TinyCardFront(colorTy, flashCardType) : FlashCardModel.CardFront("Equip", flashCardType, "Tiny");
			if (_imgFrameBgSpritePath != text)
			{
				_imgFrameBgSpritePath = text;
				ImgFrameBg.sprite = UITools.LoadObject<Sprite>(text);
			}
		}

		private void FullUIHero()
		{
			HideRarity(false);
			HideLv(false);
			CardModel.HeroCard heroCard = _baseCard as CardModel.HeroCard;
			RefreshImgFrameBg(heroCard.colorTy);
			TextLv.text = ((_fullLv != -1) ? _fullLv : heroCard.lv).ToString();
			TextStar.text = heroCard.star.ToString();
			TextLv.outlineColor = Constant.ImgCardRareColor[heroCard.cfg.rare - 1];
			int skinID = (_skinID != -1) ? _skinID : heroCard.activeSkinID;
			string battleSettlementIcon = heroCard.cfg.GetBattleSettlementIcon(skinID);
			if (_imgIconSpritePath != battleSettlementIcon)
			{
				_imgIconSpritePath = battleSettlementIcon;
				Sprite sprite = UITools.LoadObject<Sprite>(battleSettlementIcon);
				if ((bool)sprite)
				{
					ImgIcon.sprite = sprite;
				}
			}
			if (_imgCardRareSpritePath != LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[heroCard.cfg.rare - 1]))
			{
				_imgCardRareSpritePath = LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[heroCard.cfg.rare - 1]);
				Sprite sprite2 = UITools.LoadObject<Sprite>(_imgCardRareSpritePath);
				if (sprite2 != null)
				{
					ImgCardRare.sprite = sprite2;
				}
			}
			SetTalent((_talentID != -1) ? _talentID : heroCard.inUseTalentID);
		}

		private void FullUIEquip()
		{
			HideRarity(false);
			HideLv(true);
			CardModel.EquipCard equipCard = _baseCard as CardModel.EquipCard;
			TextStar.text = equipCard.star.ToString();
			string text = FlashCardModel.CardFront("Equip", FlashCardType, "Tiny");
			if (_imgFrameBgSpritePath != text)
			{
				_imgFrameBgSpritePath = text;
				ImgFrameBg.sprite = UITools.LoadObject<Sprite>(text);
			}
			if (_imgIconSpritePath != equipCard.cfgItem.icon)
			{
				_imgIconSpritePath = equipCard.cfgItem.icon;
				Sprite sprite = UITools.LoadObject<Sprite>(_imgIconSpritePath);
				if ((bool)sprite)
				{
					ImgIcon.sprite = sprite;
				}
			}
			if (_imgCardRareSpritePath != LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[equipCard.cfg.rare - 1]))
			{
				_imgCardRareSpritePath = LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[equipCard.cfg.rare - 1]);
				Sprite sprite2 = UITools.LoadObject<Sprite>(_imgCardRareSpritePath);
				if (sprite2 != null)
				{
					ImgCardRare.sprite = sprite2;
				}
			}
		}

		private void FullUIItem()
		{
			HideRarity(true);
			HideLv(true);
			TextStar.text = _baseCard.star.ToString();
			string text = FlashCardModel.CardFront("Item", FlashCardType, "Tiny");
			if (_imgFrameBgSpritePath != text)
			{
				_imgFrameBgSpritePath = text;
				ImgFrameBg.sprite = UITools.LoadObject<Sprite>(text);
			}
			CardModel.ItemCard itemCard = _baseCard as CardModel.ItemCard;
			if (itemCard != null && _imgIconSpritePath != itemCard.cfg.icon)
			{
				_imgIconSpritePath = itemCard.cfg.icon;
				Sprite sprite = UITools.LoadObject<Sprite>(_imgIconSpritePath);
				if ((bool)sprite)
				{
					ImgIcon.sprite = sprite;
				}
			}
		}

		private void SetTalent(int talentID)
		{
			if (_baseCard != null)
			{
				bool flag = _baseCard.ty == CardModel.CardItemType.HeroCard;
				SetGameObjectActive(TalentObj, flag);
				if (flag)
				{
					SetTalentIcon(talentID);
				}
			}
			else
			{
				SetGameObjectActive(TalentObj, false);
			}
		}

		public void SetTalentIcon(int talentID)
		{
			TalentIcon.gameObject.SetActive(true);
			string fullName;
			if (talentID >= 1)
			{
				Cfg_HeroTalent_JsonData config = Cfg_HeroTalent_JsonReader.GetConfig(talentID);
				fullName = (config != null) ? config.icon_small : null;
			}
			else
			{
				fullName = LoadConfigMgr.GetResourceCode("UI_Common_Talent_SmallIconDefault");
			}
			if (TalentIcon != null)
			{
				TalentIcon.sprite = UITools.LoadObject<Sprite>(fullName);
			}
		}

		public void HideTalentIcon()
		{
			TalentIcon.gameObject.SetActive(false);
		}

		public void SetClickAction(Action<CommonCardSimple> action)
		{
			_clickAction = action;
		}

		public void SetLongClickAction(Action<CommonCardSimple> action)
		{
			_longClickAction = action;
		}

		public void SetLongClickCancelAction(Action<CommonCardSimple> action)
		{
			_longClickCancelAction = action;
		}

		public void OnClick(CommonCardSimple commonCardSimple)
		{
			if (_isLongClick)
			{
				_isLongClick = false;
			}
			else if (_clickAction != null)
			{
				_clickAction(commonCardSimple);
			}
		}

		public void OnLongClick(CommonCardSimple commonCardSimple)
		{
			_isLongClick = true;
			if (_longClickAction != null)
			{
				_longClickAction(commonCardSimple);
			}
		}

		public void OnLongClickCancel(CommonCardSimple commonCardSimple)
		{
			_isLongClick = false;
			if (_longClickCancelAction != null)
			{
				_longClickCancelAction(commonCardSimple);
			}
		}

		private void OnUseItemEvent(params object[] param)
		{
			if (param == null || param.Length < 2 || _baseCard == null)
			{
				return;
			}
			CollectingType collectingType = (CollectingType)param[0];
			int num = (int)param[1];
			if (_baseCard.id != num)
			{
				return;
			}
			if (collectingType == CollectingType.Talent)
			{
				if (_autoRefreshTalent)
				{
					SetTalentIcon((int)param[2]);
				}
			}
			else if (collectingType == CollectingType.FlashCard)
			{
				RefreshImgFrameBg(_baseCard.colorTy);
			}
		}

		private void OnCollectionItemRelockedEvent(params object[] param)
		{
			if (param != null && param.Length != 0 && _baseCard != null && (CollectingType)param[0] == CollectingType.Talent)
			{
				int num = (int)param[1];
				int num2 = (int)param[2];
				bool flag = (bool)param[3];
				if (_baseCard.id == num)
				{
					SetTalent((!flag) ? num2 : 0);
				}
			}
		}
	}
}

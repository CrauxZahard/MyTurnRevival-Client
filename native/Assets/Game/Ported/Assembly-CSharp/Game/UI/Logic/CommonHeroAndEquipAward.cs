// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonHeroAndEquipAward incl. <>c__DisplayClass63_0 and
// <AddUpgradeBarAnim>b__62_0 as lambdas). All methods ported.
using System;
using DG.Tweening;
using Game.Manager;
using Game.Model;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonHeroAndEquipAward : CommonCardDetail
	{
		public Text Name;

		public Image ImgCardRare;

		public Text CardLv;

		public Text CardLvName;

		public RectTransform TranProcress;

		public RectTransform TranShowProcress;

		public RectTransform TranHideProcress;

		public Image ImgProcressFull;

		private RecycleAsset AnimProcressFull;

		public Image ImgProcress;

		public Image ImgProcressLevelUp;

		public TextMeshProUGUI TextProcress;

		public TextMeshProUGUI TextNotLvUp;

		public GameObject NewObj;

		private string _imgCardRareSpritePath = "";

		private CardModel _cardModel;

		private ItemModel _itemModel;

		private CardModel.BaseCard _baseCard;

		private readonly float _maxProgressWidth = 148f;

		private readonly string UpgradeBarAnimPath = "UI_Lobby_Card_ProgressBarFlowEffect";

		private Action<CommonHeroAndEquipAward> _clickAction;

		private Action<CommonHeroAndEquipAward> _longClickAction;

		private Action<CommonHeroAndEquipAward> _longClickCancelAction;

		private bool _isLongClick;

		public int ExtraData { get; set; }

		public int ItemID { get; set; }

		public int AwardSelectId { get; set; }

		public CardModel.CardItemType ItemType
		{
			get
			{
				if (_baseCard != null)
				{
					return _baseCard.ty;
				}
				return CardModel.CardItemType.ItemCard;
			}
		}

		public bool IsNew
		{
			get
			{
				return Singleton<ItemModel>.Ref().GetItem(ItemID) == null;
			}
		}

		public CardModel.BaseCard GetBaseCard()
		{
			return _baseCard;
		}

		public void Awake()
		{
			_cardModel = Singleton<CardModel>.Ref();
			_itemModel = Singleton<ItemModel>.Ref();
		}

		public override void OnReset()
		{
			base.OnReset();
			SetGameObjectActive(TranProcress.gameObject, false);
			SetGameObjectActive(NewObj, false);
			HideLv(false);
			AwardSelectId = 0;
		}

		public void ShowHearAndEquipData(int itemId, int num)
		{
			Name.text = string.Format("x{0}", num);
			ItemID = itemId;
			SetItemNumBgTransPos(new Vector3(0f, -372f, 0f));
		}

		public void SetItemNumBgTransPos(Vector3 pos)
		{
			if (Name != null)
			{
				Name.transform.parent.transform.localPosition = pos;
			}
		}

		public void ShowProgress(int id)
		{
			CardModel.BaseCard baseCard = _cardModel.GetUnActive(id);
			if (baseCard == null)
			{
				baseCard = _cardModel.GetUnActive2(id);
			}
			if (baseCard != null)
			{
				_baseCard = baseCard;
				SetGameObjectActive(TranProcress.gameObject, true);
				FullUIProgress();
				FullUI();
				SetRedPoint();
			}
			else
			{
				_baseCard = _cardModel.GetBaseCard(id);
			}
		}

		public void HideLv(bool hide = true)
		{
			SetGameObjectActive(CardLv.gameObject, !hide);
			SetGameObjectActive(CardLvName.gameObject, !hide);
		}

		private void FullUI()
		{
			if (_baseCard.ty == CardModel.CardItemType.EquipCard)
			{
				FullUIEquip();
			}
			else
			{
				FullUIHero();
			}
		}

		private void FullUIProgress()
		{
			if (_baseCard != null)
			{
				if (_baseCard.ty == CardModel.CardItemType.EquipCard)
				{
					FullUIProgressEquip();
				}
				else
				{
					FullUIProgressHero();
				}
			}
		}

		private void SetRedPoint()
		{
			bool isActive;
			if (IsNew)
			{
				isActive = true;
			}
			else if (_baseCard != null)
			{
				isActive = Singleton<CardModel>.Ref().GetAddNewCard(_baseCard.id) != null;
			}
			else
			{
				isActive = false;
			}
			SetGameObjectActive(NewObj, isActive);
		}

		private void FullUIHero()
		{
			CardModel.HeroCard heroCard = _baseCard as CardModel.HeroCard;
			HideLv(false);
			SetTextVal(CardLv, ((heroCard.lv > 1) ? heroCard.lv : 1).ToString());
			FullCardRare(heroCard.cfg.rare);
		}

		private void FullUIEquip()
		{
			CardModel.EquipCard equipCard = _baseCard as CardModel.EquipCard;
			if (equipCard != null)
			{
				HideLv(true);
				FullCardRare(equipCard.cfg.rare);
			}
			else
			{
				HideLv(true);
			}
		}

		private void SetCardVal(TextMeshProUGUI text, string val)
		{
			if (text.text.CompareTo(val) != 0)
			{
				text.text = val;
			}
		}

		private void FullCardRare(int rare)
		{
			if (_imgCardRareSpritePath != LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[rare - 1]))
			{
				_imgCardRareSpritePath = LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[rare - 1]);
				SetSprite(ImgCardRare, _imgCardRareSpritePath);
			}
		}

		private void SetSprite(Image img, string imgPath)
		{
			Sprite value = null;
			if (!_cardModel.SpriteCaches.TryGetValue(imgPath, out value))
			{
				value = AssetBundleManager.Instance.LoadAsset<Sprite>(imgPath);
				_cardModel.SpriteCaches.Add(imgPath, value);
			}
			if (value != null)
			{
				img.sprite = value;
			}
		}

		private void SetGameObjectActive(GameObject go, bool isActive)
		{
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

		private void SetTextVal(TextMeshProUGUI text, string val)
		{
			if (text.text.CompareTo(val) != 0)
			{
				text.text = val;
			}
		}

		private void SetTextVal(Text text, string val)
		{
			if (text.text.CompareTo(val) != 0)
			{
				text.text = val;
			}
			CardLvName.text = LanguageMgr.LanguageUI("ui_lobby_card_6");
		}

		private bool CheckConsume(int consumeId, int consumeNum)
		{
			ItemModel.Item item = _itemModel.GetItem(consumeId);
			if (item != null)
			{
				return item.num >= consumeNum;
			}
			return false;
		}

		private void FullUIProgressHero()
		{
			CardModel.HeroCard heroCard = _baseCard as CardModel.HeroCard;
			SetGameObjectActive(TranHideProcress.gameObject, false);
			SetGameObjectActive(TranShowProcress.gameObject, true);
			ItemModel.Item item = _itemModel.GetItem(heroCard.cfgLvUp.consumeId1);
			int num = (item != null) ? item.num : 0;
			DoProcress(num, heroCard.cfgLvUp.consumeNum1);
			AddUpgradeBarAnim(heroCard.cfgLvUp.consumeId1, heroCard.cfgLvUp.consumeNum1, heroCard.cfgLvUp.consumeId2, heroCard.cfgLvUp.consumeNum2, heroCard.cfgLvUp.needCardTotalLevel);
		}

		private void FullUIProgressEquip()
		{
			SetGameObjectActive(TranHideProcress.gameObject, true);
			SetGameObjectActive(TranShowProcress.gameObject, false);
		}

		private void DoProcress(int num, int needNum, float fillAmount = -1f)
		{
			if (needNum != -1)
			{
				SetTextVal(TextProcress, string.Format("{0}/{1}", num, needNum));
				ImgProcressFull.color = Color.white;
			}
			else
			{
				SetTextVal(TextProcress, num.ToString());
				ImgProcressFull.color = Color.clear;
			}
			int clamped = Mathf.Clamp(num, 0, needNum);
			float width = _maxProgressWidth * (float)clamped / (float)needNum;
			// PORT?: the original builds this size but never assigns it back (no set_sizeDelta call in the arm64).
			_ = new Vector2(width, ImgProcressFull.rectTransform.sizeDelta.y);
			SetGameObjectActive(ImgProcressFull.gameObject, num >= needNum);
			SetGameObjectActive(ImgProcress.gameObject, num < needNum);
			SetGameObjectActive(ImgProcressLevelUp.gameObject, num >= needNum && needNum != -1);
			if (num < needNum)
			{
				ImgProcress.fillAmount = (fillAmount < 0f) ? ((float)clamped / (float)needNum) : fillAmount;
			}
		}

		private void AddUpgradeBarAnim(int consumeId1, int consumeNum1, int consumeId2, int consumeNum2, int needTotalLv)
		{
			if (consumeNum1 != -1)
			{
				bool flag = CheckConsume(consumeId1, consumeNum1);
				bool flag2 = CheckConsume(consumeId2, consumeNum2);
				bool canLevelUp = flag & flag2 & Singleton<CardModel>.Ref().CheckNeedCardTotalLevel(needTotalLv);
				SetGameObjectActive(ImgProcressLevelUp.gameObject, canLevelUp);
				if (AnimProcressFull != null)
				{
					SetGameObjectActive(AnimProcressFull.gameObject, canLevelUp);
				}
				else if (canLevelUp)
				{
					AssetBundleManager.Instance.LoadPrefabAsync(LoadConfigMgr.GetResourceCode(UpgradeBarAnimPath), delegate(RecycleAsset asset)
					{
						AnimProcressFull = asset;
						UITools.AddChildToParent(ImgProcressFull.transform, AnimProcressFull.transform);
						(AnimProcressFull.transform as RectTransform).anchoredPosition3D = Vector3.zero;
					});
				}
			}
			else if (AnimProcressFull != null)
			{
				SetGameObjectActive(AnimProcressFull.gameObject, false);
			}
		}

		public void DoProcressWithAnimation(int num, int needNum, int incrementVal)
		{
			// The original discards both Mathf.Clamp results (the tween runs from num to num + incrementVal unclamped).
			Mathf.Clamp(num, 0, needNum);
			int endValue = incrementVal + num;
			Mathf.Clamp(endValue, 0, needNum);
			float curVal = num;
			DOTween.To(() => curVal, delegate(float x)
			{
				curVal = x;
			}, endValue, 1f).onComplete = delegate
			{
				DoProcress((int)curVal, needNum, curVal / (float)needNum);
			};
		}

		public void SetClickAction(Action<CommonHeroAndEquipAward> action)
		{
			_clickAction = action;
		}

		public void SetLongClickAction(Action<CommonHeroAndEquipAward> action)
		{
			_longClickAction = action;
		}

		public void SetLongClickCancelAction(Action<CommonHeroAndEquipAward> action)
		{
			_longClickCancelAction = action;
		}

		public void OnClick(CommonHeroAndEquipAward awardItem)
		{
			if (_isLongClick)
			{
				_isLongClick = false;
			}
			else if (_clickAction != null)
			{
				_clickAction(awardItem);
			}
		}

		public void OnLongClick(CommonHeroAndEquipAward awardItem)
		{
			_isLongClick = true;
			if (_longClickAction != null)
			{
				_longClickAction(awardItem);
			}
		}

		public void OnLongClickCancel(CommonHeroAndEquipAward awardItem)
		{
			_isLongClick = false;
			if (_longClickCancelAction != null)
			{
				_longClickCancelAction(awardItem);
			}
		}
	}
}

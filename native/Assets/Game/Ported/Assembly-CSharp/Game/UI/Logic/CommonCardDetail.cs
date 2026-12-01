// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonCardDetail). All methods ported.
using System;
using System.Collections;
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Model;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonCardDetail : RecycleAsset
	{
		public Transform TranRoot;

		public Text TextName;

		public Text TextMp;

		public Text TextDest;

		public Image ImgBg;

		public Image ImgIcon;

		public Image ImgIconBig;

		public Transform TranHp;

		public Text TextHp;

		public Transform TranAtk;

		public Text TextAtk;

		public RectTransform TranLv;

		public Text TextLv;

		public RectTransform PanelTipLeft;

		public RectTransform PanelTipRight;

		public GameObject StarObj;

		public TextMeshProUGUI TxtStar;

		public GameObject TalentObj;

		public Text TextTalentName;

		public Image TalentIcon;

		private GameObject _keyWordTip;

		private bool _isNeedKeyword = true;

		private CardModel.CardDetail _cardDetail;

		private Action<UICardDetailCell> _clickAction;

		private int _extAtk;

		private int _extHp;

		private float _levelDefaultY = 59f;

		private float _equipLevelY = 211f;

		private Vector4 _defaultPos = new Vector4(0f, 111.55f, 280.22f, 154.21f);

		private Vector4 _equipPos = new Vector4(0f, 125f, 280.22f, 134f);

		private List<BattleCardTipItem> _tipItems = new List<BattleCardTipItem>();

		private Coroutine _CoroutineDelayShowKeyWordTip;

		private void Awake()
		{
		}

		public override void OnReset()
		{
			base.OnReset();
			ResetFlip();
		}

		public override void OnRecycle()
		{
			base.OnRecycle();
			_clickAction = null;
			_keyWordTip.Destroy();
			_keyWordTip = null;
			TranLv.gameObject.SetActive(true);
			TranAtk.gameObject.SetActive(true);
			TranHp.gameObject.SetActive(true);
			HideStarInfo();
		}

		public CardModel.CardDetail GetCardDetail()
		{
			return _cardDetail;
		}

		public void Init(CardModel.CardDetail cardDetail, bool isShowKeywordNow = false, bool needKeyword = true)
		{
			_cardDetail = cardDetail;
			_isNeedKeyword = needKeyword;
			FullUI(isShowKeywordNow);
		}

		public void SetIcon(string iconPath, bool bigIcon = true)
		{
			if (bigIcon)
			{
				ImgIconBig.sprite = UITools.LoadObject<Sprite>(iconPath);
			}
			else
			{
				ImgIcon.sprite = UITools.LoadObject<Sprite>(iconPath);
			}
		}

		public void HideAttrInfo()
		{
			TranLv.gameObject.SetActive(false);
			TranAtk.gameObject.SetActive(false);
			TranHp.gameObject.SetActive(false);
		}

		public void HideAttrInfoLv()
		{
			TranLv.gameObject.SetActive(false);
		}

		public void HideStarInfo()
		{
			if (StarObj != null)
			{
				StarObj.gameObject.SetActive(false);
			}
		}

		public void Flip()
		{
			if (ImgIconBig.gameObject.activeSelf)
			{
				ImgIconBig.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
		}

		public void ResetFlip()
		{
			ImgIconBig.transform.localScale = Vector3.one;
		}

		public void SetExtValue(int extAtk, int extHp)
		{
			_extAtk = extAtk;
			_extHp = extHp;
		}

		public void SetStarValue(int star)
		{
			if (StarObj != null && TxtStar != null)
			{
				TxtStar.text = star.ToString();
				StarObj.gameObject.SetActive(true);
			}
		}

		public void ShowTextMap(bool show)
		{
			if (TextMp != null && TextMp.gameObject.activeSelf != show)
			{
				TextMp.gameObject.SetActive(show);
			}
		}

		private void FullUI(bool isShowKeywordNow = false)
		{
			switch (_cardDetail.ty)
			{
			case CardModel.CardDetailType.SuperCard:
			case CardModel.CardDetailType.AtkCard:
			case CardModel.CardDetailType.SkillCard:
			case CardModel.CardDetailType.ExtCard:
				FullUISkill();
				break;
			case CardModel.CardDetailType.HeroCard:
				FullUIHero();
				break;
			case CardModel.CardDetailType.EquipCard:
				FullUIEquip();
				break;
			case CardModel.CardDetailType.ItemCard:
				FullUIItem();
				break;
			}
			if (_isNeedKeyword && _cardDetail.ty != CardModel.CardDetailType.HeroCard)
			{
				CreateKeyWordTip();
				if (isShowKeywordNow)
				{
					DelayShowKeyWordTip(0.3f);
				}
			}
		}

		private void FullUIHero()
		{
			ImgIcon.gameObject.SetActive(false);
			TextDest.gameObject.SetActive(false);
			SetTalentActive(false);
			ImgIconBig.gameObject.SetActive(true);
			TranHp.gameObject.SetActive(true);
			TranAtk.gameObject.SetActive(true);
			TranLv.anchoredPosition = new Vector2(TranLv.anchoredPosition.x, _levelDefaultY);
			TranLv.gameObject.SetActive(true);
			TextMp.gameObject.SetActive(true);
			Cfg_HeroLvUp_JsonData heroLvUpCfg = (Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroLvUp_Json.json") as Cfg_HeroLvUp_JsonReader).GetHeroLvUpCfg(_cardDetail.id, _cardDetail.lv);
			TextName.text = _cardDetail.name;
			TextMp.text = _cardDetail.mp.ToString();
			TextHp.text = (heroLvUpCfg.hpMax + _extHp).ToString();
			TextAtk.text = (heroLvUpCfg.attack + _extAtk).ToString();
			TextLv.text = _cardDetail.lv.ToString();
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_cardDetail.icon);
			if (sprite != null)
			{
				ImgIconBig.sprite = sprite;
			}
			// PORT?: the original passes a constant 0 as flashCardTypeIndex here (not _cardDetail.flashCardType).
			ImgBg.sprite = UITools.LoadObject<Sprite>(FlashCardModel.HeroCardFront(_cardDetail.colorTy, 0));
		}

		private void FullUISkill()
		{
			ImgIconBig.gameObject.SetActive(false);
			TranHp.gameObject.SetActive(false);
			TranAtk.gameObject.SetActive(false);
			TranLv.gameObject.SetActive(false);
			ImgIcon.gameObject.SetActive(true);
			TextDest.gameObject.SetActive(true);
			TextDest.rectTransform.anchoredPosition3D = new Vector3(_defaultPos.x, _defaultPos.y);
			TextDest.rectTransform.sizeDelta = new Vector2(_defaultPos.z / TextDest.transform.localScale.x, _defaultPos.w / TextDest.transform.localScale.y);
			TextName.text = _cardDetail.name;
			TextDest.text = _cardDetail.desc;
			if (_cardDetail.ty == CardModel.CardDetailType.AtkCard)
			{
				TextMp.gameObject.SetActive(false);
			}
			else
			{
				TextMp.gameObject.SetActive(true);
				TextMp.text = (_cardDetail.ty != CardModel.CardDetailType.SuperCard) ? _cardDetail.mp.ToString() : LanguageMgr.LanguageUI("UICardDetailCell_1");
			}
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_cardDetail.icon);
			if (sprite != null)
			{
				ImgIcon.sprite = sprite;
			}
			ImgBg.sprite = UITools.LoadObject<Sprite>(FlashCardModel.CardFront(_cardDetail.colorTy, _cardDetail.flashCardType, false));
			SetTalent(_cardDetail);
		}

		private void FullUIItem()
		{
			ImgIconBig.gameObject.SetActive(false);
			TranHp.gameObject.SetActive(false);
			TranAtk.gameObject.SetActive(false);
			TranLv.gameObject.SetActive(false);
			TextMp.gameObject.SetActive(false);
			SetTalentActive(false);
			ImgIcon.gameObject.SetActive(true);
			TextDest.gameObject.SetActive(true);
			TextName.text = _cardDetail.name;
			TextDest.text = _cardDetail.desc;
			TextDest.rectTransform.anchoredPosition3D = new Vector3(_defaultPos.x, _defaultPos.y);
			TextDest.rectTransform.sizeDelta = new Vector2(_defaultPos.z / TextDest.transform.localScale.x, _defaultPos.w / TextDest.transform.localScale.y);
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_cardDetail.icon);
			if (sprite != null)
			{
				ImgIcon.sprite = sprite;
			}
			ImgBg.sprite = UITools.LoadObject<Sprite>(FlashCardModel.CardFront("Item", _cardDetail.flashCardType, "Big"));
		}

		private void FullUIEquip()
		{
			ImgIconBig.gameObject.SetActive(false);
			TranLv.gameObject.SetActive(true);
			ImgIcon.gameObject.SetActive(true);
			TranHp.gameObject.SetActive(true);
			TranAtk.gameObject.SetActive(false);
			TextDest.gameObject.SetActive(true);
			TextMp.gameObject.SetActive(true);
			SetTalentActive(false);
			TextDest.rectTransform.anchoredPosition3D = new Vector3(_equipPos.x, _equipPos.y);
			TextDest.rectTransform.sizeDelta = new Vector2(_equipPos.z / TextDest.transform.localScale.x, _equipPos.w / TextDest.transform.localScale.y);
			TranLv.anchoredPosition = new Vector2(TranLv.anchoredPosition.x, _equipLevelY);
			TextLv.text = _cardDetail.lv.ToString();
			TextName.text = _cardDetail.name;
			TextMp.text = _cardDetail.mp.ToString();
			TextHp.text = _cardDetail.cfgEquipLvUp.hpMaxAdd.ToString();
			TextAtk.text = _cardDetail.cfgEquipLvUp.atkAdd.ToString();
			TextDest.text = _cardDetail.desc;
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_cardDetail.icon);
			if (sprite != null)
			{
				ImgIcon.sprite = sprite;
			}
			ImgBg.sprite = UITools.LoadObject<Sprite>(FlashCardModel.CardFront("Equip", _cardDetail.flashCardType, "Big"));
		}

		public void RefreshFullUI(CardModel.CardDetail cardDetail)
		{
			_cardDetail = cardDetail;
			FullUI(false);
		}

		public void SetTalentActive(bool active = true)
		{
			if (TalentObj != null && TalentObj.activeSelf != active)
			{
				TalentObj.SetActive(active);
			}
		}

		private void SetTalent(CardModel.CardDetail cardDetail)
		{
			Cfg_HeroTalent_JsonData talentCfg = null;
			bool talentActive = false;
			if (cardDetail != null && cardDetail.talentID >= 1)
			{
				CardModel.CardDetailType ty = cardDetail.ty;
				if (ty == CardModel.CardDetailType.SuperCard || ty == CardModel.CardDetailType.AtkCard || ty == CardModel.CardDetailType.SkillCard || ty == CardModel.CardDetailType.ExtCard)
				{
					Cfg_HeroTalent_JsonReader.TryGetHeroTalentBySkill(cardDetail.id, (cardDetail.cfgHero != null) ? cardDetail.cfgHero.hero_id : 0, cardDetail.talentID, out talentCfg);
					if (talentCfg != null)
					{
						TextTalentName.text = talentCfg.name;
						SetTalentIcon(talentCfg.icon_small);
					}
					talentActive = talentCfg != null;
				}
			}
			SetTalentActive(talentActive);
		}

		private void SetTalentIcon(string iconPath)
		{
			if (TalentIcon != null)
			{
				TalentIcon.sprite = UITools.LoadObject<Sprite>(iconPath);
			}
		}

		private void DelayShowKeyWordTip(float delay = 0.3f)
		{
			if (_cardDetail.ty != CardModel.CardDetailType.HeroCard)
			{
				if (_CoroutineDelayShowKeyWordTip != null)
				{
					StopCoroutine(_CoroutineDelayShowKeyWordTip);
				}
				_CoroutineDelayShowKeyWordTip = StartCoroutine(IShowKeyWordTip(delay));
			}
		}

		private void HideShowKeyWordTip()
		{
			if (_cardDetail.ty != CardModel.CardDetailType.HeroCard && _CoroutineDelayShowKeyWordTip != null)
			{
				StopCoroutine(_CoroutineDelayShowKeyWordTip);
				_CoroutineDelayShowKeyWordTip = null;
				_keyWordTip.SetActive(false);
			}
		}

		private IEnumerator IShowKeyWordTip(float delay)
		{
			yield return new WaitForSeconds(delay);
			RefreshKeyWordTip();
			yield return null;
		}

		private void CreateKeyWordTip()
		{
			_keyWordTip = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("UI_Common_Card_Tips"), null, true);
			_keyWordTip.SetActive(false);
			ChangeTipDirection();
			CreateKeyWordItem();
		}

		private void CreateKeyWordItem()
		{
			Cfg_KeyWord_JsonData value = null;
			ClearKeyWordItem();
			if (_cardDetail.cfgSkillDefine == null)
			{
				return;
			}
			List<int> keyWords = _cardDetail.cfgSkillDefine.GetKeyWords();
			if (keyWords == null)
			{
				return;
			}
			Cfg_KeyWord_JsonReader cfg_KeyWord_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_KeyWord_Json.json") as Cfg_KeyWord_JsonReader;
			foreach (int item in keyWords)
			{
				cfg_KeyWord_JsonReader.DataInFile.TryGetValue(item, out value);
				if (value != null)
				{
					BattleCardTipItem battleCardTipItem = UxShareManager.CreateShareUI<BattleCardTipItem>("UICardTipItem", _keyWordTip.transform);
					battleCardTipItem.FillUI(value.name, value.image, value.desc);
					battleCardTipItem.Refresh();
					_tipItems.Add(battleCardTipItem);
				}
			}
		}

		private void ClearKeyWordItem()
		{
			_tipItems.ForEach((BattleCardTipItem item) =>
			{
				item.DoRecycle();
			});
			_tipItems.Clear();
		}

		private void RefreshKeyWordTip()
		{
			ChangeTipDirection();
			_keyWordTip.SetActive(true);
			foreach (BattleCardTipItem tipItem in _tipItems)
			{
				tipItem.Refresh();
			}
		}

		private void ChangeTipDirection()
		{
			if (!(_keyWordTip == null))
			{
				float x = base.transform.localPosition.x;
				_keyWordTip.transform.SetParent((x > 0f) ? PanelTipLeft : PanelTipRight);
				_keyWordTip.transform.localScale = Vector3.one;
				_keyWordTip.transform.localPosition = Vector3.zero;
				_keyWordTip.transform.localEulerAngles = Vector3.zero;
			}
		}

		public void SetClickAction(Action<UICardDetailCell> action)
		{
			_clickAction = action;
		}

		public void OnClick(UICardDetailCell CardDetailCell)
		{
			if (_clickAction != null)
			{
				_clickAction(CardDetailCell);
			}
		}
	}
}

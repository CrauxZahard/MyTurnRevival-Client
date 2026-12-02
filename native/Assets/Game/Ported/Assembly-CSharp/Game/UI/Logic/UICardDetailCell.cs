// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardDetailCell incl. <>c, <IShowKeyWordTip>d__63). All methods ported
// (incl. .cctor and ctor field initializers).
using System;
using System.Collections;
using System.Collections.Generic;
using FancyScrollView;
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardDetailCell : FancyScrollViewCell<CardModel.CardDetail>
	{
		private static readonly int scrollTriggerHash = Animator.StringToHash("scroll");

		private static readonly string HeroCardUpgradeAnimPrefab = "UI_Lobby_Card_CardLvUpEffect";

		private static readonly string EquipCardUpgradeAnimPrefab = "UI_Lobby_Card_CardLvUpWeakEffect";

		public Animator animator;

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

		public GameObject TalentObj;

		public Text TextTalentName;

		public Image TalentIcon;

		public RectTransform PanelTipLeft;

		public RectTransform PanelTipRight;

		private GameObject _keyWordTip;

		private bool _isDraging;

		private bool _isNeedKeyword = true;

		private float currentPosition;

		private CardModel.CardDetail _cardDetail;

		private Action<UICardDetailCell> _clickAction;

		private int _extAtk;

		private int _extHp;

		private bool _showUpgradeAnim;

		private float _levelDefaultY = 59f;

		private float _equipLevelY = 211f;

		private Vector4 _defaultPos = new Vector4(0f, 101.3f, 280.22f, 154.21f);

		private Vector4 _equipPos = new Vector4(0f, 125f, 280.22f, 134f);

		private List<BattleCardTipItem> _tipItems = new List<BattleCardTipItem>();

		private Coroutine _CoroutineDelayShowKeyWordTip;

		private void Awake()
		{
			OnRegisterEvent();
		}

		private void OnDestroy()
		{
			OnUnRegisterEvent();
			_showUpgradeAnim = false;
			_clickAction = null;
		}

		private void OnRegisterEvent()
		{
			UITools.ReceiveMessage(ScrollPositionController.EventScrollViewStartDrag, OnScrollViewStartDrag);
			UITools.ReceiveMessage(ScrollPositionController.EventScrollViewEndDrag, OnScrollViewEndDrag);
			UITools.ReceiveMessage("CardController.OnRefreshCard", OnRefreshCard);
			UITools.ReceiveMessage("CardController.OnCardUpgrade", OnRefreshCard);
		}

		private void OnUnRegisterEvent()
		{
			UITools.RemoveMessage(ScrollPositionController.EventScrollViewStartDrag, OnScrollViewStartDrag);
			UITools.RemoveMessage(ScrollPositionController.EventScrollViewEndDrag, OnScrollViewEndDrag);
			UITools.RemoveMessage("CardController.OnRefreshCard", OnRefreshCard);
			UITools.RemoveMessage("CardController.OnCardUpgrade", OnRefreshCard);
		}

		private void OnEnable()
		{
		}

		public CardModel.CardDetail GetCardDetail()
		{
			return _cardDetail;
		}

		public void SetShowUpgradeAnim()
		{
			_showUpgradeAnim = true;
		}

		public void Init(CardModel.CardDetail cardDetail, bool isShowKeywordNow = false, bool needKeyword = true)
		{
			animator.enabled = false;
			_isNeedKeyword = needKeyword;
			_cardDetail = cardDetail;
			ResetFlip();
			FullUI(isShowKeywordNow);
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

		public override void UpdatePosition(float position)
		{
			currentPosition = position;
			animator.Play(scrollTriggerHash, -1, position);
			animator.speed = 0f;
			if (position == 0.5f && !_isDraging)
			{
				DelayShowKeyWordTip(0.3f);
			}
			if (_isDraging)
			{
				HideShowKeyWordTip();
			}
		}

		public override void UpdateContent(CardModel.CardDetail cardDetail)
		{
			_cardDetail = cardDetail;
			FullUI();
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
			TextMp.gameObject.SetActive(false);
			Cfg_HeroLvUp_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroLvUp_Json.json") as Cfg_HeroLvUp_JsonReader;
			Cfg_HeroLvUp_JsonData lvUpCfg = reader.GetHeroLvUpCfg(_cardDetail.id, _cardDetail.lv);
			TextName.text = _cardDetail.name;
			TextMp.text = _cardDetail.mp.ToString();
			TextHp.text = (lvUpCfg.hpMax + _extHp).ToString();
			TextAtk.text = (lvUpCfg.attack + _extAtk).ToString();
			TextLv.text = _cardDetail.lv.ToString();
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_cardDetail.icon);
			if (sprite != null)
			{
				ImgIconBig.sprite = sprite;
			}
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
			FullUI();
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
			bool active = false;
			if (cardDetail != null && cardDetail.talentID >= 1)
			{
				switch (cardDetail.ty)
				{
				case CardModel.CardDetailType.SuperCard:
				case CardModel.CardDetailType.AtkCard:
				case CardModel.CardDetailType.SkillCard:
				case CardModel.CardDetailType.ExtCard:
					Cfg_HeroTalent_JsonReader.TryGetHeroTalentBySkill(cardDetail.id, (cardDetail.cfgHero != null) ? cardDetail.cfgHero.hero_id : 0, cardDetail.talentID, out talentCfg);
					if (talentCfg != null)
					{
						TextTalentName.text = talentCfg.name;
						SetTalentIcon(talentCfg.icon_small);
					}
					active = talentCfg != null;
					break;
				}
			}
			SetTalentActive(active);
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
			if (_keyWordTip == null)
			{
				_keyWordTip = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("UI_Common_Card_Tips"), null, true);
			}
			_keyWordTip.SetActive(false);
			ChangeTipDirection();
			CreateKeyWordItem();
		}

		private void CreateKeyWordItem()
		{
			ClearKeyWordItem();
			CreteKeyWorldRoleInfo();
			if (_cardDetail.cfgSkillDefine == null)
			{
				return;
			}
			List<int> keyWords = _cardDetail.cfgSkillDefine.GetKeyWords();
			if (keyWords == null)
			{
				return;
			}
			Cfg_KeyWord_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_KeyWord_Json.json") as Cfg_KeyWord_JsonReader;
			Cfg_KeyWord_JsonData value = null;
			foreach (int keyWord in keyWords)
			{
				reader.DataInFile.TryGetValue(keyWord, out value);
				if (value != null)
				{
					BattleCardTipItem tipItem = UxShareManager.CreateShareUI<BattleCardTipItem>("UICardTipItem", _keyWordTip.transform);
					tipItem.FillUI(value.name, value.image, value.desc);
					tipItem.Refresh();
					_tipItems.Add(tipItem);
				}
			}
		}

		private void CreteKeyWorldRoleInfo()
		{
			string icon = string.Empty;
			string titleBg = LoadConfigMgr.GetResourceCode("UI_Common_CardTypeBg");
			string color = "#ffffff";
			string name = icon;
			int skillType = _cardDetail.cfgSkillDefine.skill_type;
			switch (skillType)
			{
			case 1:
				if (_cardDetail.cfgHero != null)
				{
					icon = _cardDetail.cfgHero.career_icon;
					name = _cardDetail.cfgHero.hero_name + ":" + LanguageMgr.LanguageUI("ui_battle_35");
					color = Constant.ColorList16[_cardDetail.cfgHero.heroType - 1];
				}
				break;
			case 2:
			case 3:
			case 4:
				if (_cardDetail.cfgHero != null)
				{
					icon = _cardDetail.cfgHero.career_icon;
					name = _cardDetail.cfgHero.hero_name + ":" + LanguageMgr.LanguageUI((skillType == 3) ? "ui_battle_44" : "ui_battle_34");
					color = Constant.ColorList16[_cardDetail.cfgHero.heroType - 1];
				}
				break;
			case 5:
			case 9:
				icon = LoadConfigMgr.GetResourceCode("UI_Common_IconTool");
				name = "<color=#c7c4c3>" + LanguageMgr.LanguageUI("ui_battle_37") + "</color>";
				color = "#6b625f";
				break;
			case 8:
				icon = LoadConfigMgr.GetResourceCode("UI_Common_IconGear");
				name = "<color=#ebe7e6>" + LanguageMgr.LanguageUI("ui_battle_36") + "</color>";
				color = "#aba19d";
				break;
			}
			BattleCardTipItem tipItem = UxShareManager.CreateShareUI<BattleCardTipItem>("UICardTipItem", _keyWordTip.transform);
			tipItem.FillUI(name, icon, "");
			tipItem.RefreshTitleBg(titleBg, color);
			tipItem.Refresh();
			_tipItems.Add(tipItem);
		}

		private void ClearKeyWordItem()
		{
			_tipItems.ForEach(delegate(BattleCardTipItem item)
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
				_keyWordTip.transform.SetParent(PanelTipLeft);
				_keyWordTip.transform.localScale = Vector3.one;
				_keyWordTip.transform.localPosition = Vector3.zero;
				_keyWordTip.transform.localEulerAngles = Vector3.zero;
			}
		}

		private void OnScrollViewEndDrag(object[] param)
		{
			_isDraging = false;
		}

		private void OnScrollViewStartDrag(object[] param)
		{
			_isDraging = true;
		}

		private void OnRefreshCard(object[] param)
		{
			if (_showUpgradeAnim && base.gameObject.activeSelf)
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.LevelUp.ToString(), null, false, true);
				string prefab = (_cardDetail.ty == CardModel.CardDetailType.HeroCard) ? HeroCardUpgradeAnimPrefab : EquipCardUpgradeAnimPrefab;
				AssetBundleManager.Instance.LoadPrefabAsync(LoadConfigMgr.GetResourceCode(prefab), delegate(SelfRecycle asset)
				{
					if (!(asset == null))
					{
						asset.transform.SetParent(TranRoot, false);
						asset.transform.localScale = Vector3.one;
						asset.transform.localPosition = Vector3.zero;
					}
				});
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

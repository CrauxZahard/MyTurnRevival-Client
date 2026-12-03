// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardUpgradeTipsItem). All methods ported.
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardUpgradeTipsItem : MonoBehaviour
	{
		public Image SkillIcon;

		public GameObject AttackIcon;

		public GameObject HPSkillIcon;

		public Text SkillName;

		public Text SkillValue;

		public Text AddValue;

		public Text Attribute;

		public GameObject UpgradeAnim;

		private CardModel.CardUpdateTipsCell _cardUpdateTipsCell;

		private bool _isPreview;

		private void Start()
		{
			DoPreview();
			FullUI();
		}

		public void Init(bool isPreview, CardModel.CardUpdateTipsCell cardUpdateTipsCell)
		{
			_cardUpdateTipsCell = cardUpdateTipsCell;
			_isPreview = isPreview;
		}

		private void FullUI()
		{
			switch (_cardUpdateTipsCell.ty)
			{
			case CardModel.CardUpgradeTipsItemTy.EquipAtk:
				FullUIEquipAtk();
				break;
			case CardModel.CardUpgradeTipsItemTy.EquipHp:
				FullUIEquipHp();
				break;
			case CardModel.CardUpgradeTipsItemTy.HeroAtk:
				FullUIHeroAtk();
				break;
			case CardModel.CardUpgradeTipsItemTy.HeroHp:
				FullUIHeroHp();
				break;
			case CardModel.CardUpgradeTipsItemTy.Skill:
				FullUISkill();
				break;
			}
		}

		private void DoPreview()
		{
			UpgradeAnim.SetActive(!_isPreview);
		}

		private void FullUIHeroAtk()
		{
			SetAtkImage();
			SkillName.text = LanguageMgr.LanguageUI("ui_lobby_teamlineup_20");
			SkillValue.text = _cardUpdateTipsCell.curCfgHeroLvUp.attack.ToString();
			AddValue.text = string.Format("+{0}", _cardUpdateTipsCell.nextCfgHeroLvUp.attack - _cardUpdateTipsCell.curCfgHeroLvUp.attack);
			Attribute.text = "";
		}

		private void FullUIHeroHp()
		{
			SetHpImage();
			SkillName.text = LanguageMgr.LanguageUI("ui_lobby_teamlineup_21");
			SkillValue.text = _cardUpdateTipsCell.curCfgHeroLvUp.hpMax.ToString();
			AddValue.text = string.Format("+{0}", _cardUpdateTipsCell.nextCfgHeroLvUp.hpMax - _cardUpdateTipsCell.curCfgHeroLvUp.hpMax);
			Attribute.text = "";
		}

		private void FullUIEquipAtk()
		{
			SetAtkImage();
			SkillName.text = LanguageMgr.LanguageUI("ui_lobby_teamlineup_20");
			SkillValue.text = _cardUpdateTipsCell.curCfgEquipLvUp.atkAdd.ToString();
			AddValue.text = string.Format("+{0}", _cardUpdateTipsCell.nextCfgEquipLvUp.atkAdd - _cardUpdateTipsCell.curCfgEquipLvUp.atkAdd);
			Attribute.text = "";
		}

		private void FullUIEquipHp()
		{
			SetHpImage();
			SkillName.text = LanguageMgr.LanguageUI("ui_lobby_teamlineup_21");
			SkillValue.text = _cardUpdateTipsCell.curCfgEquipLvUp.hpMaxAdd.ToString();
			AddValue.text = string.Format("+{0}", _cardUpdateTipsCell.nextCfgEquipLvUp.hpMaxAdd - _cardUpdateTipsCell.curCfgEquipLvUp.hpMaxAdd);
			Attribute.text = "";
		}

		private void FullUISkill()
		{
			int index;
			string attr;
			SetSkillImage();
			ParseAtkTips(_cardUpdateTipsCell.atkTips, out index, out attr);
			SkillName.text = _cardUpdateTipsCell.cfgSkillDefine.name;
			SkillValue.text = GetAtk(index).ToString();
			int add = GetNextAtk(index) - GetAtk(index);
			AddValue.text = string.Format("+{0}", add.ToString());
			Attribute.text = attr;
			gameObject.SetActive(add > 0);
		}

		private void SetAtkImage()
		{
			AttackIcon.SetActive(true);
			HPSkillIcon.SetActive(false);
			SkillIcon.gameObject.SetActive(false);
		}

		private void SetHpImage()
		{
			AttackIcon.SetActive(false);
			HPSkillIcon.SetActive(true);
			SkillIcon.gameObject.SetActive(false);
		}

		private void SetSkillImage()
		{
			AttackIcon.SetActive(false);
			HPSkillIcon.SetActive(false);
			SkillIcon.gameObject.SetActive(true);
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_cardUpdateTipsCell.cfgSkillDefine.image);
			if (sprite != null)
			{
				SkillIcon.sprite = sprite;
			}
		}

		private void ParseAtkTips(string tips, out int index, out string attr)
		{
			int result = 0;
			string[] array = tips.Split(new char[1] { '}' });
			attr = array[1].Trim();
			int.TryParse(array[0].Substring(1), out result);
			index = result;
		}

		private int GetAtk(int index)
		{
			int showVal = 0;
			int expVal = 0;
			string[] array = new string[4]
			{
				_cardUpdateTipsCell.cfgSkillDefine.descPara1,
				_cardUpdateTipsCell.cfgSkillDefine.descPara2,
				_cardUpdateTipsCell.cfgSkillDefine.descPara3,
				_cardUpdateTipsCell.cfgSkillDefine.descPara4
			};
			ExpressionParam expressionParam = new ExpressionParam();
			expressionParam.SkillLv = 1;
			expressionParam.CfgSkillDefine = _cardUpdateTipsCell.cfgSkillDefine;
			expressionParam.PlayerLv = Singleton<PlayerModel>.Ref().BaseInfo.playerLv;
			expressionParam.CurAtk = (_cardUpdateTipsCell.curCfgHeroLvUp != null) ? _cardUpdateTipsCell.curCfgHeroLvUp.attack : _cardUpdateTipsCell.curCfgEquipLvUp.equipStdAtk;
			expressionParam.CurHp = (_cardUpdateTipsCell.curCfgHeroLvUp != null) ? _cardUpdateTipsCell.curCfgHeroLvUp.hpMax : 1;
			expressionParam.MaxHp = (_cardUpdateTipsCell.curCfgHeroLvUp != null) ? _cardUpdateTipsCell.curCfgHeroLvUp.hpMax : 1;
			if (_cardUpdateTipsCell.curCfgEquipLvUp != null)
			{
				expressionParam.EquipLv = _cardUpdateTipsCell.curCfgEquipLvUp.id % 100;
			}
			SkillDescExpression.RunParameterExpNum(array[index], expressionParam, ref showVal, ref expVal);
			return showVal;
		}

		private int GetNextAtk(int index)
		{
			int showVal = 0;
			int expVal = 0;
			string[] array = new string[4]
			{
				_cardUpdateTipsCell.cfgSkillDefine.descPara1,
				_cardUpdateTipsCell.cfgSkillDefine.descPara2,
				_cardUpdateTipsCell.cfgSkillDefine.descPara3,
				_cardUpdateTipsCell.cfgSkillDefine.descPara4
			};
			ExpressionParam expressionParam = new ExpressionParam();
			expressionParam.SkillLv = 1;
			expressionParam.CfgSkillDefine = _cardUpdateTipsCell.cfgSkillDefine;
			expressionParam.PlayerLv = Singleton<PlayerModel>.Ref().BaseInfo.playerLv;
			expressionParam.CurAtk = (_cardUpdateTipsCell.nextCfgHeroLvUp != null) ? _cardUpdateTipsCell.nextCfgHeroLvUp.attack : _cardUpdateTipsCell.nextCfgEquipLvUp.equipStdAtk;
			expressionParam.CurHp = (_cardUpdateTipsCell.nextCfgHeroLvUp != null) ? _cardUpdateTipsCell.nextCfgHeroLvUp.hpMax : 1;
			expressionParam.MaxHp = (_cardUpdateTipsCell.nextCfgHeroLvUp != null) ? _cardUpdateTipsCell.nextCfgHeroLvUp.hpMax : 1;
			if (_cardUpdateTipsCell.nextCfgEquipLvUp != null)
			{
				expressionParam.EquipLv = _cardUpdateTipsCell.nextCfgEquipLvUp.id % 100;
			}
			SkillDescExpression.RunParameterExpNum(array[index], expressionParam, ref showVal, ref expVal);
			return showVal;
		}
	}
}

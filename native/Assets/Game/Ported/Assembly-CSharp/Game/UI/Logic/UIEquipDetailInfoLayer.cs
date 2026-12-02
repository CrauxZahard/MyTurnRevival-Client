// Ported from the 2.1 arm64 build (Game.UI.Logic.UIEquipDetailInfoLayer). All methods ported.
using Tools;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIEquipDetailInfoLayer : UIItemDetailInfoLayer
	{
		public Text MP;

		public GameObject SkillUpgradeAnimObj;

		public TextMeshProUGUI SkillUpgradeAddedValue;

		protected override string TopBarTitle
		{
			get
			{
				return LanguageMgr.LanguageUI("UI_Lobby_CardDetailInfo_Prefab_10");
			}
		}

		protected override Cfg_SkillDefine_JsonData SkillDefineJsonData
		{
			get
			{
				if (_baseCard is CardModel.EquipCard equipCard)
				{
					return equipCard.cfgSkill;
				}
				return null;
			}
		}

		public override IUIView InitTabView(int tabIndex)
		{
			switch (tabIndex)
			{
			case 0:
				return UIView<UIEquipDetailInfoView>.Load(ContentTrans);
			case 1:
				return UIView<UIRankView>.Load(ContentTrans);
			case 2:
				return UIView<UICardCommentView>.Load(ContentTrans);
			default:
				return null;
			}
		}

		protected override void RefreshDetailInfo(CardModel.CardDetail cardDetail)
		{
			base.RefreshDetailInfo(cardDetail);
			if (cardDetail != null && MP != null)
			{
				MP.text = cardDetail.mp.ToString();
			}
		}

		protected override bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(2203);
			return false;
		}

		protected override void Reset()
		{
			base.Reset();
			SkillUpgradeAnimObj.SetActive(false);
		}

		private void PlaySkillUpgradeAnim(int level)
		{
			if (_baseCard == null)
			{
				return;
			}
			SkillUpgradeAnimObj.SetActive(false);
			int id = _baseCard.id;
			Cfg_SkillDefine_JsonData skillCfg = SkillDefineJsonData;
			CardModel.CardUpdateTipsCell cell = CardModel.CreateEquipCardUpgradeTipsCell(id, level, in skillCfg);
			if (cell != null)
			{
				int addedAttack = CardModel.GetSkillAddedAttack(cell);
				SkillUpgradeAnimObj.SetActive(addedAttack > 0);
				SkillUpgradeAddedValue.text = string.Format("+{0}", addedAttack);
			}
		}

		[EventMethod("CardController.OnCardUpgrade")]
		private void OnCardUpgradeEvent(params object[] param)
		{
			if (param != null && param.Length != 0 && param[0] is CardModel.BaseCard baseCard)
			{
				_baseCard = baseCard;
				Refresh();
				PlaySkillUpgradeAnim(_baseCard.lv - 1);
			}
		}
	}
}

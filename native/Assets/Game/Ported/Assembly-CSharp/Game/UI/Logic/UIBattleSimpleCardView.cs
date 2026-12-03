// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleSimpleCardView). All methods ported.
// Note: as in the original, only onClicked is ever set (onPressed/onPressReleased stay null).
using System;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattleSimpleCardView : RecycleAsset
	{
		public Image Background;

		public Image Icon;

		public Text Title;

		public Image TalentIcon;

		private const string BATTLE_SIMPLE_CARD = "UI_Battle_SimpleCard_Prefab";

		private Action<Card> onPressed;

		private Action onPressReleased;

		private Action<Card> onClicked;

		private Card _card;

		public Card card
		{
			get
			{
				return _card;
			}
			set
			{
				InitUI(value);
				_card = value;
			}
		}

		public void Init(Action<Card> onClicked)
		{
			this.onClicked = onClicked;
		}

		private void InitUI(Card card)
		{
			if (card == null)
			{
				return;
			}
			if (_card == null)
			{
				SetBackground(GetBackgroundPath(card));
				SetTitle(card.Name);
				SetIcon(card.Cfg?.image);
				SetTalent(card);
				return;
			}
			if (card.Owner != _card.Owner)
			{
				SetBackground(GetBackgroundPath(card));
			}
			if (card.Owner != _card.Owner || card.SkillId != _card.SkillId)
			{
				SetTalent(card);
			}
			if (card.Name != _card.Name)
			{
				SetTitle(card.Name);
			}
			if (card.Cfg?.image != _card.Cfg?.image)
			{
				SetIcon(card.Cfg?.image);
			}
		}

		private void SetTitle(string text)
		{
			if (Title != null)
			{
				Title.text = text;
			}
		}

		private void SetIcon(string iconPath)
		{
			if (Icon != null)
			{
				Icon.sprite = UITools.LoadObject<Sprite>(iconPath);
			}
		}

		private void SetBackground(string backgroundPath)
		{
			if (Background != null)
			{
				Background.sprite = UITools.LoadObject<Sprite>(backgroundPath);
			}
		}

		public void SetTalentActive(bool active = true)
		{
			if (TalentIcon != null && TalentIcon.gameObject.activeSelf != active)
			{
				TalentIcon.gameObject.SetActive(active);
			}
		}

		private void SetTalent(Card card)
		{
			Cfg_HeroTalent_JsonData talentCfg = null;
			bool active = false;
			if (card != null && card.Owner != 0 && (card.CfgSkillType & -2) != 8)
			{
				int heroID = card.Owner;
				if (card.Cfg != null)
				{
					heroID = card.Cfg.owner;
				}
				active = Cfg_HeroTalent_JsonReader.TryGetHeroTalentBySkill(card.SkillId, heroID, out talentCfg);
				if (talentCfg != null)
				{
					SetTalentIcon(talentCfg.icon_small);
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

		private string GetBackgroundPath(Card card)
		{
			if (card == null)
			{
				return string.Empty;
			}
			if (card.Owner == 0)
			{
				return FlashCardModel.CardFront("Item", 0, "Small");
			}
			Role role = Singleton<PvpSceneModel>.Ref().GetRole(card.OwnerCellId);
			int colorType = 0;
			if (role != null && role.HeroData != null)
			{
				colorType = role.HeroData.heroType;
			}
			return FlashCardModel.SmallCardFront(colorType, 0);
		}

		public void OnClicked()
		{
			if (onClicked != null)
			{
				onClicked(_card);
			}
		}

		public static UIBattleSimpleCardView CreateSimpleCardView(Transform parent)
		{
			UIBattleSimpleCardView uIBattleSimpleCardView = AssetBundleManager.Instance.LoadPrefab<UIBattleSimpleCardView>(LoadConfigMgr.GetResourceCode(BATTLE_SIMPLE_CARD), false);
			if (uIBattleSimpleCardView != null)
			{
				UITools.AddChildToParent(parent, uIBattleSimpleCardView.transform);
			}
			return uIBattleSimpleCardView;
		}
	}
}

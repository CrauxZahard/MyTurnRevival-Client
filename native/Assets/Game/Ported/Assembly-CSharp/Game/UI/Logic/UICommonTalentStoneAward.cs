// Ported from the 2.1 arm64 build (Game.UI.Logic.UICommonTalentStoneAward). All methods ported.
using System;
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICommonTalentStoneAward : RecycleAsset
	{
		public Image Icon;

		public Image RarityIcon;

		public Text Name;

		public Text Num;

		private Action<UICommonTalentStoneAward> _clickAction;

		private Action<UICommonTalentStoneAward> _longClickAction;

		private Action<UICommonTalentStoneAward> _longClickCancelAction;

		private bool _isLongClick;

		public int ExtraData { get; set; }

		public int AwardSelectId { get; set; }

		public void Init(int itemId, int num)
		{
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemId);
			if (config != null)
			{
				Icon.sprite = UITools.LoadObject<Sprite>(config.avatarIcon);
				Cfg_Hero_JsonData heroConfig = Cfg_Hero_JsonReader.GetConfig(config.para1);
				Name.text = (heroConfig != null) ? heroConfig.hero_name : null;
				CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(config.para1);
				int index = Mathf.Max(0, (baseCard != null) ? (baseCard.rare - 1) : 0);
				RarityIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.TalentStoneRarityIcon[index]));
			}
			Num.text = "x" + num.ToString();
		}

		public override void OnReset()
		{
			base.OnReset();
			AwardSelectId = 0;
			_longClickAction = null;
			_longClickCancelAction = null;
			_isLongClick = false;
			_clickAction = null;
		}

		public void ShowItemTips()
		{
			UITools.ShowItemTips(LanguageMgr.LanguageUI("HeroTalent_currency_name"), LanguageMgr.LanguageUI("HeroTalent_currency_desc"), 1);
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
		}

		public void SetClickAction(Action<UICommonTalentStoneAward> action)
		{
			_clickAction = action;
		}

		public void SetLongClickAction(Action<UICommonTalentStoneAward> action)
		{
			_longClickAction = action;
		}

		public void SetLongClickCancelAction(Action<UICommonTalentStoneAward> action)
		{
			_longClickCancelAction = action;
		}

		public void OnClick(UICommonTalentStoneAward awardItem)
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

		public void OnLongClick(UICommonTalentStoneAward talentStoneAwardItem)
		{
			_isLongClick = true;
			if (_longClickAction != null)
			{
				_longClickAction(talentStoneAwardItem);
			}
		}

		public void OnLongClickCancel(UICommonTalentStoneAward talentStoneAwardItem)
		{
			_isLongClick = false;
			if (_longClickCancelAction != null)
			{
				_longClickCancelAction(talentStoneAwardItem);
			}
		}
	}
}

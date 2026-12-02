// Ported from the 2.1 arm64 build (Game.UI.Logic.UICommonTalentItemIcon). All methods ported.
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICommonTalentItemIcon : UICommonItemIconBase
	{
		public Image Background;

		public Image Frame;

		public Image Icon;

		public Image RarityIcon;

		public Text Num;

		public override void Init(int itemId, int num)
		{
			ItemId = itemId;
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemId);
			if (config != null)
			{
				Icon.sprite = UITools.LoadObject<Sprite>(config.avatarIcon);
				CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(config.para1);
				int index = Mathf.Max(0, (baseCard != null) ? (baseCard.rare - 1) : 0);
				RarityIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.TalentStoneRarityIcon[index]));
			}
			Num.text = num.ToString();
			Num.gameObject.SetActive(num > 1);
		}

		public override void SetGray(bool gray = true)
		{
			if (gray)
			{
				Background.color = Constant.GrayImageColor;
				Frame.color = Constant.GrayImageColor;
				Icon.color = Constant.GrayImageColor;
				RarityIcon.color = Constant.GrayImageColor;
			}
			else
			{
				Background.color = Constant.DefaultImageColor;
				Frame.color = Constant.DefaultImageColor;
				Icon.color = Constant.DefaultImageColor;
				RarityIcon.color = Constant.DefaultImageColor;
			}
		}

		public override void OnClick()
		{
			UITools.ShowItemTips(LanguageMgr.LanguageUI("HeroTalent_currency_name"), LanguageMgr.LanguageUI("HeroTalent_currency_desc"), 1);
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIHeroCardActivating). All methods ported.
// InitUI: vtable slot 20 = GetRarityIconPath, 21 = GetRarityDescription.
using Game.Manager;
using Game.Model;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UIHeroCardActivating : UINewCardActivating
	{
		public Image CampIcon;

		public Image Img;

		public Text RarityTxt;

		public Image RarityIcon;

		public Image ImgJa;

		protected override float DELAY_TIME
		{
			get
			{
				return 2f;
			}
		}

		protected override void InitUI()
		{
			base.InitUI();
			if (_cardItem == null)
			{
				return;
			}
			NewCardActivatingModel.HeroItem heroItem = _cardItem as NewCardActivatingModel.HeroItem;
			LoadImage(CampIcon, heroItem.CampIconPath);
			Img.gameObject.SetActive(true);
			if (ImgJa != null)
			{
				ImgJa.gameObject.SetActive(false);
			}
			LoadImage(Img, heroItem.ImagePath);
			Constant.CardRarity rarity = _cardItem.Rarity;
			RarityTxt.text = GetRarityDescription(rarity);
			LoadImage(RarityIcon, GetRarityIconPath(rarity));
			if (!string.IsNullOrEmpty(heroItem.VoicePath))
			{
				AudioMgr.PlayVocal(heroItem.VoicePath);
			}
		}

		protected abstract string GetRarityIconPath(Constant.CardRarity rarity);

		protected abstract string GetRarityDescription(Constant.CardRarity rarity);

		protected string GetHeroTypeIconPath(int colorType)
		{
			int index = colorType - 1;
			if (index < 0 || Constant.ImgHeroCardTypePath.Length < colorType)
			{
				return string.Empty;
			}
			return LoadConfigMgr.GetResourceCode(Constant.ImgHeroCardTypePath[index]);
		}
	}
}

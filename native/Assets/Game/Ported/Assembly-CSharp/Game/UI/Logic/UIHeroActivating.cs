// Ported from the 2.1 arm64 build (Game.UI.Logic.UIHeroActivating). All methods ported.
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIHeroActivating : UIHeroCardActivating
	{
		public Image HeroTypeIcon;

		protected override void InitUI()
		{
			base.InitUI();
			NewCardActivatingModel.HeroItem heroItem = _cardItem as NewCardActivatingModel.HeroItem;
			if (heroItem != null)
			{
				LoadImage(HeroTypeIcon, GetHeroTypeIconPath(heroItem.HeroType));
			}
		}

		protected override string GetRarityIconPath(Constant.CardRarity cardRarity)
		{
			int index = (int)cardRarity - 1;
			if (index < 0 || Constant.ImgCardRarePaths.Length < (int)cardRarity)
			{
				return string.Empty;
			}
			return LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[index]);
		}

		protected override string GetRarityDescription(Constant.CardRarity cardRarity)
		{
			if (cardRarity > (Constant.CardRarity)0)
			{
				return LanguageMgr.LanguageUI("UI_Hero_Activating_Prefab_" + (int)cardRarity);
			}
			return string.Empty;
		}

		public override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Hero_Activating_Prefab), true);
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIEquipActivating). All methods ported.
using Game.Manager;
using Game.UI.UIMgr;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIEquipActivating : UIItemActivating
	{
		public Text RarityTxt;

		public Image RarityIcon;

		protected override void InitUI()
		{
			base.InitUI();
			if (_cardItem == null)
			{
				return;
			}
			Constant.CardRarity rarity = _cardItem.Rarity;
			RarityTxt.text = GetRarityDescription(rarity);
			LoadImage(RarityIcon, GetRarityIconPath(rarity));
		}

		protected string GetRarityIconPath(Constant.CardRarity cardRarity)
		{
			int index = (int)cardRarity - 1;
			if (index < 0 || Constant.ImgCardRarePaths.Length < (int)cardRarity)
			{
				return string.Empty;
			}
			return LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[index]);
		}

		protected string GetRarityDescription(Constant.CardRarity cardRarity)
		{
			if (cardRarity > (Constant.CardRarity)0)
			{
				return LanguageMgr.LanguageUI("UI_Hero_Activating_Prefab_" + (int)cardRarity);
			}
			return string.Empty;
		}

		public override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Equip_Activating_Prefab), true);
		}
	}
}

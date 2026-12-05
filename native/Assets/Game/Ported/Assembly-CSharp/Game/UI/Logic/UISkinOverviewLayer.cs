// Ported from the 2.1 arm64 build (Game.UI.Logic.UISkinOverviewLayer). All methods ported. Revival: GenerateDataSet lists unowned (Locked) skins too (docs/CLIENT_PATCHES.md).
using Game.Config;
using Game.Model;
using Game.UI.UIMgr;

namespace Game.UI.Logic
{
	public class UISkinOverviewLayer : UICollectionOverviewLayer
	{
		public static string IconPath(int skinId, bool defaultSkin = false)
		{
			if (!defaultSkin)
			{
				Cfg_HeroSkin_JsonData skinCfg = Cfg_HeroSkin_JsonReader.GetConfig(skinId);
				skinId = skinCfg != null ? skinCfg.itemId : 0;
			}
			Cfg_Item_JsonData itemCfg = Cfg_Item_JsonReader.GetConfig(skinId);
			return itemCfg != null ? itemCfg.avatarIcon : null;
		}

		public override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_Skin_Layer), true);
		}

		public override void GenerateDataSet()
		{
			if (_baseCard == null)
			{
				return;
			}
			CardModel.HeroCard heroCard = (CardModel.HeroCard)_baseCard;
			if (heroCard.skins == null || heroCard.skins.Count < 1)
			{
				return;
			}
			for (int i = 0; i < heroCard.skins.Count; i++)
			{
				SkinModel.Skin skin = heroCard.skins[i];
				// REVIVAL: every skin but Hide (5) is listed, unowned ones as Locked (4, view only); the original took only
				// InUse/Activated (1-2) (docs/CLIENT_PATCHES.md, UISkinOverviewLayer.GenerateDataSet: status 1-4).
				if (skin.status < CollectingStatus.InUse || skin.status >= CollectingStatus.Hide)
				{
					continue;
				}
				// The default skin (id a multiple of the hero id) shows the hero's level-up item icon.
				bool defaultSkin = skin.id % skin.cfg.heroId == 0;
				int iconId = defaultSkin ? heroCard.cfgLvUp.consumeId1 : skin.id;
				CardDetailModel.CollectingItem item = new CardDetailModel.CollectingItem(SkinModel.GetCfgSkinID(skin.id, heroCard.id), skin.cfg.itemId, IconPath(iconId, defaultSkin), skin.cfg.skinName, skin.cfg.tips, 0, skin.status, skin.cfg.order);
				_collectingItemList.Add(item);
			}
			_collectingItemList.Sort(Sort);
		}

		public override void OnUsingItemEvent(params object[] param)
		{
			if (param == null || param.Length < 2)
			{
				return;
			}
			object type = param[0];
			int id = (int)param[1];
			if ((CollectingType)type != CollectingType.Skin)
			{
				return;
			}
			if (UICollectingGroupItem != null)
			{
				UICollectingGroupItem.SetInUsingItemByID(id);
			}
			if (_selectedItem != null && _selectedItem.Item != null && _selectedItem.Item.ID == id)
			{
				SetCollectionButtonState(CollectingStatus.InUse);
			}
		}
	}
}

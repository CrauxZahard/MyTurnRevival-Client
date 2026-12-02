// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardBuyConfirmLayer). All methods ported.
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardBuyConfirmLayer : UIBuyConfirmBaseLayer
	{
		public const string ItemNumKey = "ItemNum";

		public Transform CardTrans;

		public GameObject CardNumObj;

		public Text CardNum;

		public GameObject PreviewButton;

		private int _itemNum;

		private CommonCardItem _commonCardItem;

		public override void OnEnter(Intent intent)
		{
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_itemNum = extras.GetInt(ItemNumKey);
			}
			base.OnEnter(intent);
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_commonCardItem != null)
			{
				_commonCardItem.DoRecycle();
				_commonCardItem = null;
			}
		}

		public override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Card_BuyConfirm_Layer), true);
		}

		protected override void InitUI()
		{
			base.InitUI();
			if (_buyInfoModel == null)
			{
				return;
			}
			_commonCardItem = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", CardTrans);
			if (_commonCardItem != null)
			{
				_commonCardItem.Init(_buyInfoModel.ItemID, -1, -1, -1, -1);
				_commonCardItem.ShowProgress(false);
				_commonCardItem.SetShowAwardNum(false, 0);
				_commonCardItem.HideStar();
				_commonCardItem.HideProgressLevelUpIcon(true);
				_commonCardItem.SetTalentActive(false);
				if (_buyInfoModel.Type == ItemType.Battle)
				{
					_commonCardItem.HideRarity();
				}
			}
			CardNumObj.SetActive(_buyInfoModel.Type == ItemType.Hero || _buyInfoModel.Type == ItemType.Equip);
			CardNum.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_2"), _itemNum);
			PreviewButton.SetActive(_buyInfoModel.Type == ItemType.Hero || _buyInfoModel.Type == ItemType.Equip || _buyInfoModel.Type == ItemType.Battle);
		}

		public void OnPreviewClicked()
		{
			if (_commonCardItem != null)
			{
				Singleton<CardController>.Ref().ShowCardDetailInfoLayer(_commonCardItem.GetBaseCard());
			}
		}
	}
}

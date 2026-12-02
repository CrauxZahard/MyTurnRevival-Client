// Ported from the 2.1 arm64 build (Game.UI.Logic.UIItemDetailInfoView). All methods ported.
using System;
using System.Collections.Generic;
using Tools;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_Item_Info_View")]
	public class UIItemDetailInfoView : UIView<UIItemDetailInfoView>
	{
		public TextMeshProUGUI Name;

		public Text Description;

		public TextMeshProUGUI TextStar;

		public Image FlashCardIcon;

		public RectTransform FlashCardRedPointTrans;

		protected CardModel.BaseCard _baseCard;

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_baseCard = (bundle != null) ? bundle.GetObject<CardModel.BaseCard>("BaseCardKey") : null;
			InitUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_baseCard = null;
		}

		protected virtual void Reset()
		{
			Name.text = string.Empty;
			Description.text = string.Empty;
			TextStar.text = string.Empty;
		}

		protected virtual void InitUI()
		{
			Reset();
			if (_baseCard == null)
			{
				return;
			}
			CardModel.ItemCard itemCard = _baseCard as CardModel.ItemCard;
			if (itemCard != null)
			{
				Name.text = itemCard.cfg.itemName;
				Description.text = itemCard.cfg.itemDesc;
				TextStar.text = _baseCard.star.ToString();
			}
			SetFlashCardIcon(_baseCard.flashCardType);
			RefreshRedPoint();
		}

		protected void SetFlashCardIcon(int flashCardType)
		{
			FlashCardIcon.sprite = UITools.LoadObject<Sprite>(UIFlashCardOverviewLayer.IconPath(flashCardType));
		}

		protected void OnUnlockFlashCard(CardDetailModel.CollectingItem collectingItem)
		{
			if (collectingItem != null)
			{
				Singleton<CollectingController>.Ref().OnReq1611(collectingItem.ActivateItemID, 1, 4);
			}
		}

		protected void OnUseFlashCard(CardDetailModel.CollectingItem collectingItem)
		{
			if (collectingItem != null)
			{
				CardDetailModel.FlashCardItem flashCardItem = collectingItem as CardDetailModel.FlashCardItem;
				int target = (_baseCard != null) ? _baseCard.id : 0;
				Singleton<CollectingController>.Ref().OnReq1612(target, collectingItem.ActivateItemID, flashCardItem.CardType);
			}
		}

		protected bool IsNew()
		{
			if (_baseCard == null)
			{
				return false;
			}
			List<int> redPosListFromType = Singleton<RedPointModel>.Ref().GetRedPosListFromType(16);
			if (redPosListFromType != null && redPosListFromType.Count >= 1)
			{
				for (int i = 0; i < redPosListFromType.Count; i++)
				{
					Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(redPosListFromType[i]);
					if (config != null)
					{
						Cfg_FlashCard_JsonData config2 = Cfg_FlashCard_JsonReader.GetConfig(config.para1);
						if (config2 != null && config2.cardId == _baseCard.id)
						{
							return true;
						}
					}
				}
			}
			return Singleton<ItemModel>.Ref().GetNewAddItemNum(ItemType.FlashCard, _baseCard.id) > 0;
		}

		protected void RefreshRedPoint()
		{
			FlashCardModel flashCardModel = Singleton<FlashCardModel>.Ref();
			int unlockableFlashCardNum = flashCardModel.GetUnlockableFlashCardNum((_baseCard != null) ? _baseCard.id : 0);
			Singleton<RedPointController>.Ref().CreateRedPoint(FlashCardRedPointTrans, RedPointType.GreenImgAndNum, unlockableFlashCardNum);
		}

		public void OnFlashCardClicked()
		{
			if (_baseCard != null && _baseCard.active)
			{
				Intent intent = new Intent(LayerType.UI_Lobby_FlashCard_Layer);
				intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
				Bundle bundle = new Bundle();
				bundle.PutObject("UICollectionOverviewLayer.BaseCard", _baseCard);
				bundle.PutObject<Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.UseItemCallback", OnUseFlashCard);
				bundle.PutObject<Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.UnlockItemCallback", OnUnlockFlashCard);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
			else
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_CardDetailInfo_Prefab_30"));
			}
		}

		[EventMethod("CollectingController.UseItemEvent")]
		private void OnUseItemEvent(params object[] param)
		{
			if ((CollectingType)param[0] == CollectingType.FlashCard)
			{
				int id = (int)param[1];
				_baseCard = Singleton<CardModel>.Ref().Get(id);
				SetFlashCardIcon(_baseCard.flashCardType);
				UITools.DispatchMessage("UICollectionOverviewLayer.UseItemEvent", CollectingType.FlashCard, _baseCard.flashCard);
			}
		}

		[EventMethod("CollectingController.CollectionItemActivetedEvent")]
		private void OnCollectionItemActivetedEvent(params object[] param)
		{
			if (param != null && param.Length != 0 && (CollectingType)param[0] == CollectingType.FlashCard)
			{
				RefreshRedPoint();
			}
		}
	}
}

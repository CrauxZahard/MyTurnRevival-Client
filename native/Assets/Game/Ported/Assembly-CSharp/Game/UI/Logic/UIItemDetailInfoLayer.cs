// Ported from the 2.1 arm64 build (Game.UI.Logic.UIItemDetailInfoLayer incl. <>c). All methods ported.
using System;
using System.Collections.Generic;
using Tools;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIItemDetailInfoLayer : UICardDetailInfoLayer
	{
		public enum TabType
		{
			Info = 0,
			RankList = 1,
			Comment = 2,
			Count = 3
		}

		public Text Description;

		public Image FlashCardIcon;

		public Canvas TipsCanvas;

		public GameObject TipsButtonObj;

		public RectTransform CardTipsTrans;

		public GameObject CloseCardTipsButton;

		public GameObject HighlightCardTipsIcon;

		public RectTransform InfoRedPointTrans;

		protected override string TopBarTitle
		{
			get
			{
				return LanguageMgr.LanguageUI("UI_Lobby_CardDetailInfo_Prefab_9");
			}
		}

		protected virtual Cfg_SkillDefine_JsonData SkillDefineJsonData
		{
			get
			{
				if (_baseCard == null)
				{
					return null;
				}
				return Cfg_SkillDefine_JsonReader.GetConfig((_baseCard as CardModel.ItemCard).cfg.para1);
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			TipsCanvas.sortingOrder = _uiRootCanvas.sortingOrder + 2;
		}

		public override void OnExit()
		{
			base.OnExit();
			DoRecycleCardTips();
		}

		protected override void Refresh()
		{
			base.Refresh();
			SetCardTipsButton();
		}

		protected override bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(2302);
			return false;
		}

		public override IUIView InitTabView(int tabIndex)
		{
			switch (tabIndex)
			{
			case 0:
				return UIView<UIItemDetailInfoView>.Load(ContentTrans);
			case 1:
				return UIView<UIRankView>.Load(ContentTrans);
			case 2:
				return UIView<UICardCommentView>.Load(ContentTrans);
			default:
				return null;
			}
		}

		public override bool OnTabBarPreSelected(UITabEntry entry)
		{
			return false;
		}

		protected override CardModel.CardDetail CreateCardDetail(CardModel.BaseCard baseCard)
		{
			if (baseCard == null)
			{
				return null;
			}
			return Singleton<CardModel>.Ref().CreateSingleCardDetail(baseCard.id, 0, -1, 0, 1);
		}

		protected override void RefreshDetailInfo(CardModel.CardDetail cardDetail)
		{
			if (cardDetail != null)
			{
				SetName(cardDetail.name);
				LoadIcon(cardDetail.icon);
				if (Description != null)
				{
					Description.text = cardDetail.desc;
				}
				LoadFlashCard(cardDetail.ty == CardModel.CardDetailType.ItemCard, cardDetail.flashCardType);
			}
		}

		protected void LoadFlashCard(bool item, int flashCardType)
		{
			string path = FlashCardModel.CardFront(item ? "Item" : "Equip", flashCardType, "Big");
			if (FlashCardIcon != null)
			{
				FlashCardIcon.sprite = UITools.LoadObject<Sprite>(path);
			}
		}

		protected bool IsNew()
		{
			if (_baseCard == null)
			{
				return false;
			}
			List<int> list = Singleton<RedPointModel>.Ref().GetRedPosListFromType(16);
			if (list != null && list.Count >= 1)
			{
				for (int i = 0; i < list.Count; i++)
				{
					Cfg_Item_JsonData itemCfg = Cfg_Item_JsonReader.GetConfig(list[i]);
					if (itemCfg != null)
					{
						Cfg_FlashCard_JsonData flashCardCfg = Cfg_FlashCard_JsonReader.GetConfig(itemCfg.para1);
						if (flashCardCfg != null && flashCardCfg.cardId == _baseCard.id)
						{
							return true;
						}
					}
				}
			}
			return Singleton<ItemModel>.Ref().GetNewAddItemNum(ItemType.FlashCard, _baseCard.id) > 0;
		}

		protected void RefreshRedPoint(bool available)
		{
			Singleton<RedPointController>.Ref().CreateRedPoint(InfoRedPointTrans, RedPointType.Img, available ? 1 : 0);
		}

		protected void CreateCardTips(Cfg_SkillDefine_JsonData skillDefineJsonData)
		{
			Cfg_KeyWord_JsonData value = null;
			if (skillDefineJsonData == null)
			{
				return;
			}
			List<int> keyWords = skillDefineJsonData.GetKeyWords();
			if (keyWords == null || keyWords.Count < 1)
			{
				return;
			}
			Cfg_KeyWord_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_KeyWord_Json.json") as Cfg_KeyWord_JsonReader;
			foreach (int keyWord in keyWords)
			{
				if (reader.DataInFile.TryGetValue(keyWord, out value))
				{
					BattleCardTipItem tipItem = UxShareManager.CreateShareUI<BattleCardTipItem>("UICardTipItem", CardTipsTrans);
					tipItem.transform.SetAsFirstSibling();
					tipItem.FillUI(value.name, value.image, value.desc);
					tipItem.Refresh();
				}
			}
		}

		protected void SetCardTipsButton()
		{
			if (TipsButtonObj == null)
			{
				return;
			}
			Cfg_SkillDefine_JsonData skillDefineJsonData = SkillDefineJsonData;
			if (skillDefineJsonData != null)
			{
				List<int> keyWords = skillDefineJsonData.GetKeyWords();
				TipsButtonObj.SetActive(keyWords != null && keyWords.Count > 0);
			}
		}

		protected void SetCardTipsActive(bool active = true)
		{
			if (CloseCardTipsButton != null && CloseCardTipsButton.activeSelf != active)
			{
				CloseCardTipsButton.SetActive(active);
				if (!active)
				{
					DoRecycleCardTips();
				}
			}
		}

		protected void DoRecycleCardTips()
		{
			BattleCardTipItem[] items = CardTipsTrans.GetComponentsInChildren<BattleCardTipItem>(true);
			if (items != null)
			{
				Array.ForEach(items, delegate(BattleCardTipItem item)
				{
					item.DoRecycle();
				});
			}
		}

		protected void SetTipsIconHighlight(bool highlight = true)
		{
			if (HighlightCardTipsIcon.activeSelf != highlight)
			{
				HighlightCardTipsIcon.SetActive(highlight);
			}
		}

		public virtual void OnCardTipsClicked()
		{
			SetTipsIconHighlight(true);
			SetCardTipsActive(true);
			CreateCardTips(SkillDefineJsonData);
		}

		public virtual void OnCloseCardTips()
		{
			SetTipsIconHighlight(false);
			SetCardTipsActive(false);
		}

		[EventMethod("CollectingController.UseItemEvent")]
		protected void OnUseItemEvent(params object[] param)
		{
			if (param == null || param.Length < 2 || _baseCard == null || (CollectingType)param[0] != CollectingType.FlashCard)
			{
				return;
			}
			int id = (int)param[1];
			if (_baseCard.id == id)
			{
				LoadFlashCard(_baseCard != null && _baseCard.ty == CardModel.CardItemType.ItemCard, _baseCard.flashCardType);
				UITools.DispatchMessage("UICollectionOverviewLayer.UseItemEvent", CollectingType.FlashCard, _baseCard.flashCard);
			}
		}
	}
}

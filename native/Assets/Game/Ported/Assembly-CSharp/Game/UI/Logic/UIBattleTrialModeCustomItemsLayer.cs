// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleTrialModeCustomItemsLayer). All methods ported. Revival: none needed.
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using System.Collections.Generic;
using Game.Model;
using Game.UI.UIMgr;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattleTrialModeCustomItemsLayer : BaseDialogLayer
	{
		public const string FilterTypeKey = "FilterType";

		public LoopListView LoopListView;

		public ToggleButton[] CardTypeToggles;

		public Text Title;

		public Text OKButtonTxt;

		private const string UI_CARD_GROUP_ITEM = "CardGroupItem";

		private const string CARD_QUERY_KEY = "BattleTrialModeCustomItems";

		private const int MAX_ITEMS_PER_LINE = 5;

		private CardModel.CardItemType _cardItemType = CardModel.CardItemType.EquipCard;

		private List<CardModel.BaseCard> _cardList;

		private CommonCardItem _selectedCardItem;

		private CardModel.BaseCard _selectedCard;

		private int TotalLines
		{
			get
			{
				if (_cardList == null)
				{
					return 0;
				}
				return (_cardList.Count + MAX_ITEMS_PER_LINE - 1) / MAX_ITEMS_PER_LINE;
			}
		}

		private void Awake()
		{
			UITools.InitListView(LoopListView, 0, OnGetItemByIndex);
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_cardItemType = (CardModel.CardItemType)extras.GetInt(FilterTypeKey);
				CardTypeToggles[(int)(_cardItemType - 1)].isOn = true;
				_cardList = Singleton<CardModel>.Ref().Query(CARD_QUERY_KEY, true, new CardModel.CardItemType[1] { _cardItemType });
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			Singleton<CardModel>.Ref().ClearQueryResult(CARD_QUERY_KEY);
			_cardList = null;
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("BattleReconnectController.ReconnectEvent", OnReconnectEvent);
			UITools.ReceiveMessage("RoleEvent.BattleEndEvent", OnBattleEndEvent);
		}

		private void InitUI()
		{
			Title.text = LanguageMgr.LanguageUI((_cardItemType == CardModel.CardItemType.EquipCard) ? "UI_Battle_Trial_Mode_Custom_Items_Prefab_1" : "UI_Battle_Trial_Mode_Custom_Items_Prefab_2");
			OKButtonTxt.text = LanguageMgr.LanguageUI((_cardItemType == CardModel.CardItemType.EquipCard) ? "UI_Battle_Trial_Mode_Custom_Items_Prefab_3" : "UI_Battle_Trial_Mode_Custom_Items_Prefab_4");
			// As the original: the item count (not TotalLines) is the list count; OnGetItemByIndex returns null past TotalLines.
			UITools.RefreshListView(LoopListView, TotalItemCount(), true);
		}

		private void CloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UIBattleTrialModeCustomItems));
		}

		private int TotalItemCount()
		{
			if (_cardList == null)
			{
				return 0;
			}
			return _cardList.Count;
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			if (index < 0 || index >= TotalLines)
			{
				return null;
			}
			int startIndex = index * MAX_ITEMS_PER_LINE;
			int length = Mathf.Min(TotalItemCount() - startIndex, MAX_ITEMS_PER_LINE);
			LoopListViewItem loopListViewItem = listView.NewListViewItem(UI_CARD_GROUP_ITEM);
			if (loopListViewItem != null)
			{
				UIBattleTrialModeCustomCardGroupItem groupItem = loopListViewItem as UIBattleTrialModeCustomCardGroupItem;
				int selectedId = (_selectedCard != null) ? _selectedCard.id : 0;
				groupItem.Init(startIndex, length, in _cardList, selectedId, OnCardItemSelected);
			}
			return loopListViewItem;
		}

		private void OnCardItemSelected(CommonCardItem cardItem)
		{
			if (!(cardItem == null))
			{
				cardItem.SetSelectState(true);
				if (_selectedCardItem != null)
				{
					_selectedCardItem.SetSelectState(false);
				}
				_selectedCardItem = cardItem;
				_selectedCard = cardItem.GetBaseCard();
			}
		}

		public void OnToggleValueChanged(ToggleButton toggleButton)
		{
			CardModel.CardItemType cardItemType = (CardModel.CardItemType)Enum.Parse(typeof(CardModel.CardItemType), toggleButton.name);
			if (_cardItemType == cardItemType)
			{
				if (!toggleButton.isOn)
				{
					toggleButton.isOn = true;
				}
				return;
			}
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			// Toggles are ordered EquipCard (1), ItemCard (2): type % length is the other toggle.
			CardTypeToggles[(int)cardItemType % CardTypeToggles.Length].isOn = false;
			_cardItemType = cardItemType;
			_cardList = Singleton<CardModel>.Ref().Query(CARD_QUERY_KEY, true, new CardModel.CardItemType[1] { _cardItemType });
			InitUI();
		}

		public void OnCloseClicked()
		{
			CloseLayer();
		}

		public void OnOKClicked()
		{
			if (_selectedCard == null || _selectedCard.ty != _cardItemType)
			{
				return;
			}
			Cfg_Item_JsonData cfgItem = (_selectedCard.ty == CardModel.CardItemType.EquipCard) ? ((CardModel.EquipCard)_selectedCard).cfgItem : ((CardModel.ItemCard)_selectedCard).cfg;
			if (cfgItem != null)
			{
				Singleton<PvpSceneController>.Ref().Req1505(cfgItem.itemId);
				CloseLayer();
			}
		}

		private void OnReconnectEvent(params object[] param)
		{
			CloseLayer();
		}

		private void OnBattleEndEvent(params object[] param)
		{
			CloseLayer();
		}
	}
}

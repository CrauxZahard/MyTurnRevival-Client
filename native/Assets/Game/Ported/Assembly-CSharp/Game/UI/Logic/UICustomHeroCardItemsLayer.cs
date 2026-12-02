// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UICustomHeroCardItemsLayer). All ported.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICustomHeroCardItemsLayer : BaseDialogLayer
	{
		public const string TitleKey = "Title";

		public const string OKButtonTxtKey = "OKButtonTxt";

		public const string CallbackKey = "Callback";

		public const string ActiveOnlyKey = "ActiveOnly";

		public const string GrayIfUnactiveKey = "GrayIfUnactive";

		public const string DefaultTypeKey = "DefaultType";

		public const string MaxItemsPerLineKey = "MaxItemsPerLine";

		public LoopListView LoopListView;

		public ToggleButton[] CardTypeToggles;

		public Text Title;

		public Text OKButtonTxt;

		private const string UI_CARD_GROUP_ITEM = "CardGroupItem";

		private const string CARD_QUERY_KEY = "CustomCardItems";

		private HeroType _heroType = (HeroType)1;

		private List<CardModel.BaseCard> _cardList;

		private CommonCardItem _selectedCardItem;

		private CardModel.BaseCard _selectedCard;

		private int _maxItemsPerLine = 5;

		private string _title = string.Empty;

		private string _okButtonTxt = string.Empty;

		private bool _activeOnly = true;

		private bool _grayIfUnactive = true;

		private Action<int> _callback;

		private readonly HeroType[] allTypes = Enum.GetValues(default(HeroType).GetType()) as HeroType[];

		private int TotalLines
		{
			get
			{
				if (_cardList == null)
				{
					return 0;
				}
				return (_cardList.Count + _maxItemsPerLine - 1) / _maxItemsPerLine;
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
				_title = extras.GetString("Title");
				_okButtonTxt = extras.GetString("OKButtonTxt");
				_callback = extras.GetObject<Action<int>>("Callback");
				_activeOnly = extras.GetBool("ActiveOnly");
				_grayIfUnactive = extras.GetBool("GrayIfUnactive");
				_heroType = (HeroType)extras.GetInt("DefaultType");
				_maxItemsPerLine = extras.GetInt("MaxItemsPerLine");
				if (_heroType != 0)
				{
					CardTypeToggles[(int)(_heroType - 1)].isOn = true;
				}
				_cardList = Singleton<CardModel>.Ref().Query("CustomCardItems", !_activeOnly, (_heroType != 0) ? new HeroType[1] { _heroType } : allTypes);
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			Singleton<CardModel>.Ref().ClearQueryResult("CustomCardItems");
			_cardList = null;
		}

		private void InitUI()
		{
			Title.text = _title;
			OKButtonTxt.text = _okButtonTxt;
			UITools.RefreshListView(LoopListView, TotalItemCount(), true);
		}

		private void CloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UICustomHeroCardItems), true);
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
			if (index < 0 || TotalLines <= index)
			{
				return null;
			}
			int num = _maxItemsPerLine * index;
			int length = Mathf.Min(TotalItemCount() - num, _maxItemsPerLine);
			LoopListViewItem loopListViewItem = listView.NewListViewItem("CardGroupItem");
			if (loopListViewItem != null)
			{
				UICustomCardGroupItem uICustomCardGroupItem = loopListViewItem as UICustomCardGroupItem;
				uICustomCardGroupItem.GrayIfUnactive = _grayIfUnactive;
				uICustomCardGroupItem.Init(num, length, in _cardList, (_selectedCard != null) ? _selectedCard.id : 0, OnCardItemSelected);
			}
			return loopListViewItem;
		}

		private void OnCardItemSelected(CommonCardItem cardItem)
		{
			if (cardItem == null)
			{
				return;
			}
			CardModel.BaseCard baseCard = cardItem.GetBaseCard();
			if (baseCard == null || !baseCard.active)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_Basic_Custom_HeroCard_Items_Prefab_1"));
				return;
			}
			cardItem.SetSelectState(true);
			if (_selectedCardItem != null)
			{
				_selectedCardItem.SetSelectState(false);
			}
			_selectedCardItem = cardItem;
			_selectedCard = baseCard;
		}

		public void OnToggleValueChanged(ToggleButton toggleButton)
		{
			HeroType heroType = (HeroType)Enum.Parse(typeof(HeroType), toggleButton.name);
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			if (_heroType == heroType)
			{
				_heroType = (HeroType)0;
			}
			else
			{
				if (_heroType - 1 >= 0)
				{
					CardTypeToggles[(int)(_heroType - 1)].isOn = false;
				}
				_heroType = heroType;
			}
			_cardList = Singleton<CardModel>.Ref().Query("CustomCardItems", !_activeOnly, (_heroType != 0) ? new HeroType[1] { _heroType } : allTypes);
			InitUI();
		}

		public void OnCloseClicked()
		{
			CloseLayer();
		}

		public void OnOKClicked()
		{
			if (_selectedCard != null)
			{
				if (_callback != null)
				{
					_callback(_selectedCard.id);
				}
				CloseLayer();
			}
		}
	}
}

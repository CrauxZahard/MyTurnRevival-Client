// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardMainLayer). All methods ported.
using System.Collections;
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardMainLayer : BaseLayer
	{
		public Transform TopBarsTrans;

		public ToggleButton[] ToggleHeros;

		public ToggleButton ToggleEquip;

		public ToggleButton ToggleItem;

		public Text TextCollect;

		public LoopListView ScrollView;

		public RectTransform RedPointTran;

		private readonly int Column = 5;

		private List<CardModel.BaseCard> _cardItems;

		private CardModel _cardModel;

		private List<HeroType> _heroTypes = new List<HeroType>();

		private List<CardModel.CardItemType> _cardItemTys = new List<CardModel.CardItemType>();

		public const string QUERY_KEY = "UICardMainLayerQuery";

		private bool _isLoopListViewInit;

		private bool _showNotActive = true;

		private UIMainUITopBars _topBars;

		public void Awake()
		{
			_cardModel = Singleton<CardModel>.Ref();
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopBarsTrans, LanguageMgr.LanguageUI("UI_Lobby_MainLayer_Prefab_3"), (UIMainUITopBars.StateMask)72);
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_cardModel.ClearQueryResult("UICardMainLayerQuery");
			_cardModel.ClearSpriteCaches();
			_cardModel = null;
			ToggleHeros = null;
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
		}

		public override void OnEnter(Intent bundle)
		{
			base.OnEnter(bundle);
			OnCreateMySkinRedPoint();
			CreateCardItemList();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Collecting);
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
		}

		public override void OnResume()
		{
			base.OnResume();
			Query(_showNotActive);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Collecting);
		}

		[EventMethod("CardController.OnRefreshCard", "CardController.OnCardUpgrade", "CardController.OnRefreshSkin", "BattleReconnectController.ReconnectEvent")]
		private void OnRefreshCard(object[] param)
		{
			CreateCardItemList();
		}

		[EventMethod("MainUIController.OnRefrshMainUIRedPointEvent")]
		private void RefreshSignRedPoint(params object[] param)
		{
		}

		private void OnCreateMySkinRedPoint()
		{
			Singleton<RedPointController>.Ref().CreateRedPoint(RedPointTran, "Lobby.Collect.CardCollet");
			Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.Collect.CardCollet");
		}

		private void Query(bool needShowActive)
		{
			if (_cardItemTys.Count >= 1)
			{
				_cardItems = _cardModel.Query("UICardMainLayerQuery", false, needShowActive, _cardItemTys.ToArray());
			}
			else if (_heroTypes.Count >= 1)
			{
				_cardItems = _cardModel.Query("UICardMainLayerQuery", false, needShowActive, _heroTypes.ToArray());
			}
			else
			{
				_cardItems = _cardModel.Query("UICardMainLayerQuery", false, needShowActive);
			}
		}

		private void CreateCardItemListAsync()
		{
			CreateCardItemList();
		}

		private IEnumerator CreateCardItemListCo()
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			CreateCardItemList();
		}

		private void CreateCardItemList()
		{
			Query(_showNotActive);
			if (_cardItems == null)
			{
				return;
			}
			int itemTotalCount = (_cardItems.Count + Column - 1) / Column;
			ScrollView.ClearSnapData();
			if (_isLoopListViewInit)
			{
				ScrollView.SetListItemCount(itemTotalCount, true);
				return;
			}
			_isLoopListViewInit = true;
			ScrollView.InitListView(itemTotalCount, OnGetItemByIndex);
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int i)
		{
			LoopListViewItem loopListViewItem = listView.NewListViewItem("Item");
			loopListViewItem.GetComponent<UICardItem>().OnUpdateItem(i);
			return loopListViewItem;
		}

		public void OnClickToggleUp(ToggleButton toggleButton)
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			_cardItemTys.Clear();
			_heroTypes.Clear();
			ToggleEquip.isOn = false;
			ToggleItem.isOn = false;
			for (int i = 1; i - 1 < ToggleHeros.Length; i++)
			{
				if (ToggleHeros[i - 1] != null)
				{
					if (ToggleHeros[i - 1] == toggleButton)
					{
						if (toggleButton.isOn)
						{
							_heroTypes.Add((HeroType)i);
						}
					}
					else
					{
						ToggleHeros[i - 1].isOn = false;
					}
				}
			}
			CreateCardItemList();
		}

		public void OnClickToggleDown(ToggleButton toggleButton)
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			_cardItemTys.Clear();
			_heroTypes.Clear();
			for (int i = 0; i < ToggleHeros.Length; i++)
			{
				if (ToggleHeros[i] != null)
				{
					ToggleHeros[i].isOn = false;
				}
			}
			if (toggleButton == ToggleEquip)
			{
				if (toggleButton.isOn)
				{
					_cardItemTys.Add(CardModel.CardItemType.EquipCard);
				}
				ToggleItem.isOn = false;
			}
			else if (toggleButton == ToggleItem)
			{
				if (toggleButton.isOn)
				{
					_cardItemTys.Add(CardModel.CardItemType.ItemCard);
				}
				ToggleEquip.isOn = false;
			}
			CreateCardItemList();
		}

		public void OnClickEnterTeamLineup()
		{
			Singleton<TeamLineupController>.Ref().ShowTeamLineupChooseDialog(TeamLineupModel.TeamLineupChooseType.Collect, null, null, "");
		}

		public void OnClickEnterEmoji()
		{
			CollectingController.ShowMyCollectingLayer();
		}
	}
}

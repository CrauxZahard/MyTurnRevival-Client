// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupCardExchangeRecords). All methods ported.
using System.Collections.Generic;
using Game.Model;
using Game.UI.UIMgr;
using SuperScrollView;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIFriendGroupCardExchangeRecords : BaseDialogLayer
	{
		public LoopListView LoopListView;

		private MomentModel.CardExchangeData _cardExchangeModel;

		private void Awake()
		{
			_cardExchangeModel = Singleton<MomentModel>.Ref().CardExchangeModel;
			InitUI();
		}

		private void InitUI()
		{
			if (_cardExchangeModel == null)
			{
				return;
			}
			int itemTotalCount = (_cardExchangeModel.ExchangeHistoryList != null) ? _cardExchangeModel.ExchangeHistoryList.Count : 0;
			LoopListView.ClearSnapData();
			LoopListView.InitListView(itemTotalCount, OnGetItemByIndex);
			ReqPlayerNameProto();
		}

		private void ReqPlayerNameProto()
		{
			if (_cardExchangeModel == null || _cardExchangeModel.ExchangeHistoryList == null)
			{
				return;
			}
			List<int> list = new List<int>();
			foreach (MomentModel.CardExchangeData.ExchangeRecord exchangeHistory in _cardExchangeModel.ExchangeHistoryList)
			{
				if (!list.Contains(exchangeHistory.FriendId))
				{
					// As in the original: ids above 9999 are always added; the others only without cached name data.
					if (exchangeHistory.FriendId > 9999 || Singleton<PlayerNameModel>.Ref().GetPlayerNameData(exchangeHistory.FriendId) == null)
					{
						list.Add(exchangeHistory.FriendId);
					}
				}
			}
			PlayerNameFactory.OnReqProtePlayerName(list);
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			List<MomentModel.CardExchangeData.ExchangeRecord> exchangeHistoryList = _cardExchangeModel.ExchangeHistoryList;
			if (index < 0 || index > exchangeHistoryList.Count)
			{
				return null;
			}
			LoopListViewItem loopListViewItem = listView.NewListViewItem("UI_Lobby_FriendGroup_CardExchangeRecordItem");
			if (loopListViewItem != null)
			{
				UIFriendGroupCardExchangeRecordItem component = loopListViewItem.GetComponent<UIFriendGroupCardExchangeRecordItem>();
				if (component != null)
				{
					component.ExchangeRecord = exchangeHistoryList[index];
				}
			}
			return loopListViewItem;
		}

		public void OnCloseClicked()
		{
			LayerManager.CloseLayer();
		}
	}
}

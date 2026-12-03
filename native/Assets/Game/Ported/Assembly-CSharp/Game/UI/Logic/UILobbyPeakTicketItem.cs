// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyPeakTicketItem). All methods ported, incl. the .ctor's
// Index = 1. CanBuyTicket checks item 120601 (0x1d719, the peak ticket).
using System;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyPeakTicketItem : MonoBehaviour
	{
		public int Index = 1;

		public Text PriceTxt;

		public Text TicketName;

		private int _price;

		private Action<UILobbyPeakTicketItem> _onSelectedEvent;

		public void Init(int price, Action<UILobbyPeakTicketItem> onSelectedEvent)
		{
			_price = price;
			_onSelectedEvent = onSelectedEvent;
			PriceTxt.text = price.ToString();
			TicketName.text = ((Index == 1) ? LanguageMgr.LanguageUI("ui_lobby_peak_single_ticket_title") : string.Format(LanguageMgr.LanguageUI("ui_lobby_peak_multiple_ticket_title"), Index));
		}

		public void OnTicketSelected()
		{
			if (_onSelectedEvent != null)
			{
				_onSelectedEvent(this);
			}
		}

		public bool CanBuyTicket()
		{
			ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(120601);
			if (item != null)
			{
				return item.num >= _price;
			}
			return false;
		}
	}
}

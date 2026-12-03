// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleTrialModeCustomCardGroupItem). All methods ported. Revival: none needed.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Model;
using SuperScrollView;

namespace Game.UI.Logic
{
	public class UIBattleTrialModeCustomCardGroupItem : LoopListViewItem
	{
		public CommonCardItem[] Items;

		public void Init(int startIndex, int length, in List<CardModel.BaseCard> cardList, int selectedId, Action<CommonCardItem> onClick)
		{
			for (int i = 0; i < Items.Length; i++)
			{
				CommonCardItem item = Items[i];
				item.gameObject.SetActive(i < length);
				if (i < length)
				{
					int id = cardList[startIndex + i].id;
					item.OnReset();
					item.Init(id, -1, -1, -1, -1);
					item.HideRarity();
					item.SetClickAction(onClick);
					item.SetSelectState(id == selectedId);
				}
			}
		}
	}
}

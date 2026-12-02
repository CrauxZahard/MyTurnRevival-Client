// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UICustomCardGroupItem). All ported.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Model;
using SuperScrollView;

namespace Game.UI.Logic
{
	public class UICustomCardGroupItem : LoopListViewItem
	{
		public CommonCardItem[] Items;

		public bool GrayIfUnactive = true;

		public void Init(int startIndex, int length, in List<CardModel.BaseCard> cardList, int selectedId, Action<CommonCardItem> onClick)
		{
			for (int i = 0; i < Items.Length; i++)
			{
				CommonCardItem commonCardItem = Items[i];
				commonCardItem.gameObject.SetActive(i < length);
				if (i < length)
				{
					CardModel.BaseCard baseCard = cardList[startIndex + i];
					int id = baseCard.id;
					commonCardItem.OnReset();
					commonCardItem.SetUnActive(!baseCard.active);
					commonCardItem.SetGrayIfUnActive(GrayIfUnactive);
					commonCardItem.Init(id, -1, -1, -1, -1);
					commonCardItem.SetClickAction(onClick);
					commonCardItem.ShowProgress(false);
					commonCardItem.SetSelectState(id == selectedId);
				}
			}
		}
	}
}

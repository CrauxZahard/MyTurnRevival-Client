// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleCardLibraryGroupItem). All methods ported.
using System;
using System.Collections.Generic;
using Game.Model.PVP;
using SuperScrollView;

namespace Game.UI.Logic
{
	public class UIBattleCardLibraryGroupItem : LoopListViewItem
	{
		public UIBattleCardLibraryColumnItem[] Columns;

		public void Init(Action<Card> onClicked)
		{
			for (int i = 0; i < Columns.Length; i++)
			{
				Columns[i].Init(onClicked);
			}
		}

		public void Init(List<List<CardLibraryItemHandlerParam>> handlerParamsGroups)
		{
			for (int i = 0; i < 5; i++)
			{
				List<CardLibraryItemHandlerParam> handlerParams = (handlerParamsGroups != null && i < handlerParamsGroups.Count) ? handlerParamsGroups[i] : null;
				Columns[i].Init(handlerParams);
			}
		}
	}
}

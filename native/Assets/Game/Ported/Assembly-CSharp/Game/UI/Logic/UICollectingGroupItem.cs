// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UICollectingGroupItem). All ported.
using System.Collections.Generic;
using Game.Model;
using SuperScrollView;
using Tools;

namespace Game.UI.Logic
{
	public class UICollectingGroupItem : LoopListViewItem
	{
		public CollectingType CollectingType;

		public UICollectingItem[] Items;

		public virtual void Init(int startIndex, int length, bool highlight = true)
		{
			List<CollectingModel.CollectingItem> list = Singleton<CollectingModel>.Ref().Get(CollectingType);
			if (list == null || list.Count < 1)
			{
				return;
			}
			for (int i = 0; i < Items.Length; i++)
			{
				Items[i].gameObject.SetActive(i < length);
				Items[i].Item = ((i < length) ? list[startIndex + i] : null);
			}
			if (highlight)
			{
				SetInUsingItemHighlight(startIndex, length);
			}
		}

		protected virtual void SetInUsingItemHighlight(int startIndex, int length)
		{
			int num = Singleton<CollectingModel>.Ref().IndexOfInUsing(CollectingType);
			if (num - startIndex >= 0 && num < length + startIndex)
			{
				UICollectingItem uICollectingItem = Items[num - startIndex];
				UITools.DispatchMessage("UICollectingItem.OnSelectedEvent", CollectingType, uICollectingItem);
			}
		}
	}
}

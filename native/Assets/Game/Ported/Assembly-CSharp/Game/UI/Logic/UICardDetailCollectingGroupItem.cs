// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardDetailCollectingGroupItem). All methods ported, incl. the lambdas
// (<>c, <>c__DisplayClass8_0/10_0/11_0) as C# lambdas.
using System;
using System.Collections.Generic;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardDetailCollectingGroupItem : MonoBehaviour
	{
		public CollectingType CollectingType;

		public UICardDetailCollectingItem[] Items;

		public HorizontalLayoutGroup Layout;

		public List<CardDetailModel.CollectingItem> collectingList { get; set; }

		public virtual void Init(int startIndex, int length, bool layoutImmediate = false)
		{
			int count = collectingList != null ? collectingList.Count : 0;
			int activeCount = Mathf.Min(length, count);
			for (int i = 0; i < Items.Length; i++)
			{
				UICardDetailCollectingItem item = Items[i];
				item.gameObject.SetActive(i < activeCount);
				item.Item = i < activeCount ? collectingList[startIndex + i] : null;
				if (i == 0)
				{
					UITools.DispatchMessage("UICardDetailCollectingItem.OnSelectedEvent", CollectingType, item);
				}
			}
			Layout.enabled = layoutImmediate;
			if (layoutImmediate)
			{
				UITools.ForceRebuildLayoutImmediate(Layout.GetComponent<RectTransform>());
			}
		}

		public void SetItemCollectingStatus(int id, CollectingStatus collectingStatus)
		{
			UICardDetailCollectingItem item = Array.Find(Items, (UICardDetailCollectingItem x) => x.Item != null && x.Item.ID == id);
			if (item != null)
			{
				item.status = collectingStatus;
			}
		}

		public UICardDetailCollectingItem GetInUsingItem()
		{
			return Array.Find(Items, (UICardDetailCollectingItem x) => x.Item != null && x.Item.Status == CollectingStatus.InUse);
		}

		public void SetInUsingItemByID(int id)
		{
			UICardDetailCollectingItem[] inUseItems = Array.FindAll(Items, (UICardDetailCollectingItem x) => x.Item != null && x.Item.Status == CollectingStatus.InUse);
			if (inUseItems != null && inUseItems.Length != 0)
			{
				Array.ForEach(inUseItems, delegate(UICardDetailCollectingItem x)
				{
					x.status = CollectingStatus.Activated;
				});
			}
			UICardDetailCollectingItem item = Array.Find(Items, (UICardDetailCollectingItem x) => x.Item != null && x.Item.ID == id);
			if (item != null)
			{
				item.status = CollectingStatus.InUse;
			}
		}

		public void SetInUsingItemByActivateItemID(int id)
		{
			UICardDetailCollectingItem[] inUseItems = Array.FindAll(Items, (UICardDetailCollectingItem x) => x.Item != null && x.Item.Status == CollectingStatus.InUse);
			if (inUseItems != null && inUseItems.Length != 0)
			{
				Array.ForEach(inUseItems, delegate(UICardDetailCollectingItem x)
				{
					x.status = CollectingStatus.Activated;
				});
			}
			UICardDetailCollectingItem item = Array.Find(Items, (UICardDetailCollectingItem x) => x.Item != null && x.Item.ActivateItemID == id);
			if (item != null)
			{
				item.status = CollectingStatus.InUse;
			}
		}
	}
}

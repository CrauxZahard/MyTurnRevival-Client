// Ported from the 2.1 arm64 IL2CPP code (SuperScrollView.ItemPool incl. .ctor field initializers). All ported.
// 2.1 fork: CreateItem calls AssetBundleManager.Instance.AddSpecialComponent and does not AddComponent a missing
// LoopListViewItem.
using System.Collections.Generic;
using Game.Manager;
using UnityEngine;

namespace SuperScrollView
{
	public class ItemPool
	{
		private GameObject mPrefabObj;

		private string mPrefabName;

		private int mInitCreateCount = 1;

		private float mPadding;

		private float mStartPosOffset;

		private List<LoopListViewItem> mTmpPooledItemList = new List<LoopListViewItem>();

		private List<LoopListViewItem> mPooledItemList = new List<LoopListViewItem>();

		private static int mCurItemIdCount;

		private RectTransform mItemParent;

		public void Init(GameObject prefabObj, float padding, float startPosOffset, int createCount, RectTransform parent)
		{
			mPrefabObj = prefabObj;
			mPrefabName = mPrefabObj.name;
			mInitCreateCount = createCount;
			mPadding = padding;
			mStartPosOffset = startPosOffset;
			mItemParent = parent;
			mPrefabObj.SetActive(false);
			for (int i = 0; i < mInitCreateCount; i++)
			{
				LoopListViewItem item = CreateItem();
				RecycleItemReal(item);
			}
		}

		public LoopListViewItem GetItem()
		{
			mCurItemIdCount++;
			LoopListViewItem item = null;
			if (mTmpPooledItemList.Count > 0)
			{
				int count = mTmpPooledItemList.Count;
				item = mTmpPooledItemList[count - 1];
				mTmpPooledItemList.RemoveAt(count - 1);
				item.gameObject.SetActive(true);
			}
			else
			{
				int count = mPooledItemList.Count;
				if (count == 0)
				{
					item = CreateItem();
				}
				else
				{
					item = mPooledItemList[count - 1];
					mPooledItemList.RemoveAt(count - 1);
					item.gameObject.SetActive(true);
				}
			}
			item.Padding = mPadding;
			item.ItemId = mCurItemIdCount;
			return item;
		}

		public void DestroyAllItem()
		{
			ClearTmpRecycledItem();
			int count = mPooledItemList.Count;
			for (int i = 0; i < count; i++)
			{
				Object.DestroyImmediate(mPooledItemList[i].gameObject);
			}
			mPooledItemList.Clear();
		}

		public LoopListViewItem CreateItem()
		{
			GameObject go = Object.Instantiate<GameObject>(mPrefabObj, Vector3.zero, Quaternion.identity, mItemParent);
			go.SetActive(true);
			AssetBundleManager.Instance.AddSpecialComponent(go);
			RectTransform rf = go.GetComponent<RectTransform>();
			rf.localScale = Vector3.one;
			rf.anchoredPosition3D = Vector3.zero;
			rf.localEulerAngles = Vector3.zero;
			LoopListViewItem tViewItem = go.GetComponent<LoopListViewItem>();
			tViewItem.ItemPrefabName = mPrefabName;
			tViewItem.StartPosOffset = mStartPosOffset;
			return tViewItem;
		}

		private void RecycleItemReal(LoopListViewItem item)
		{
			item.gameObject.SetActive(false);
			mPooledItemList.Add(item);
		}

		public void RecycleItem(LoopListViewItem item)
		{
			mTmpPooledItemList.Add(item);
		}

		public void ClearTmpRecycledItem()
		{
			int count = mTmpPooledItemList.Count;
			if (count == 0)
			{
				return;
			}
			for (int i = 0; i < count; i++)
			{
				RecycleItemReal(mTmpPooledItemList[i]);
			}
			mTmpPooledItemList.Clear();
		}
	}
}

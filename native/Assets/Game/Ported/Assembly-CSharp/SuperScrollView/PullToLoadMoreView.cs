// Ported from the 2.1 arm64 build (SuperScrollView.PullToLoadMoreView). All methods ported (incl. ctor field initializers).
using System;
using Game.Manager;
using UnityEngine;

namespace SuperScrollView
{
	public class PullToLoadMoreView : MonoBehaviour
	{
		public LoopListView LoopListView;

		public float LoadingTipItemHeight = 100f;

		public float RequestTimeOut = 10f;

		public string CustomLoadingKey = "common_loading";

		private const float mDataLoadedTipShowTime = 0.7f;

		private LoadingTipStatus mLoadingTipStatus;

		private float mRequestTimeOutLeftTime;

		private float mDataLoadedTipShowLeftTime;

		private Func<int> totalItemDataCount;

		private Func<bool> hasMoreData;

		private Action<Action> onRequestLoadMoreData;

		private int MaxViewItemCount
		{
			get
			{
				return totalItemDataCount() + (hasMoreData() ? 1 : 0);
			}
		}

		public void Init(Func<int> totalItemDataCount, Func<bool> hasMoreData, Action<Action> requestLoadMoreData)
		{
			LoopListView.mOnDragingAction = OnDraging;
			LoopListView.mOnEndDragAction = OnEndDrag;
			this.totalItemDataCount = totalItemDataCount;
			this.hasMoreData = hasMoreData;
			onRequestLoadMoreData = requestLoadMoreData;
		}

		public LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			int maxViewItemCount = MaxViewItemCount;
			if (index < 0 || index >= maxViewItemCount)
			{
				return null;
			}
			bool more = hasMoreData();
			if (index == maxViewItemCount - 1 && more)
			{
				LoopListViewItem tipItem = listView.NewListViewItem("PullToLoadMoreViewItem");
				UpdateLoadingTip(tipItem);
				return tipItem;
			}
			// PORT?: the arm64 keeps only a dead remnant here (an item that is always null, whose Padding would be
			// zeroed when it is the last one); the data items are made by the screen's own callback.
			LoopListViewItem item = null;
			if (index == maxViewItemCount - 1 && item != null)
			{
				item.Padding = 0f;
			}
			return item;
		}

		private void UpdateLoadingTip(LoopListViewItem item)
		{
			if (item == null)
			{
				return;
			}
			PullToLoadMoreViewItem itemScript = item.GetComponent<PullToLoadMoreViewItem>();
			if (itemScript == null)
			{
				return;
			}
			if (mLoadingTipStatus == LoadingTipStatus.None)
			{
				itemScript.Root.SetActive(false);
				item.CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
				return;
			}
			if (mLoadingTipStatus == LoadingTipStatus.WaitRelease)
			{
				itemScript.Root.SetActive(true);
				itemScript.Text.text = LanguageMgr.LanguageUI("common_release-to-load-more");
				itemScript.Arrow.SetActive(true);
				itemScript.WaitingIcon.SetActive(false);
			}
			else if (mLoadingTipStatus == LoadingTipStatus.WaitLoad)
			{
				itemScript.Root.SetActive(true);
				itemScript.Arrow.SetActive(false);
				itemScript.WaitingIcon.SetActive(true);
				itemScript.Text.text = LanguageMgr.LanguageUI(string.IsNullOrEmpty(CustomLoadingKey) ? "common_loading" : CustomLoadingKey);
			}
			else
			{
				return;
			}
			item.CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, LoadingTipItemHeight);
		}

		private void OnDraging()
		{
			if (LoopListView.ShownItemCount == 0)
			{
				return;
			}
			if (mLoadingTipStatus != LoadingTipStatus.None && mLoadingTipStatus != LoadingTipStatus.WaitRelease)
			{
				return;
			}
			LoopListViewItem item = LoopListView.GetShownItemByItemIndex(totalItemDataCount());
			if (item == null)
			{
				return;
			}
			LoopListViewItem lastItem = LoopListView.GetShownItemByItemIndex(totalItemDataCount() - 1);
			if (lastItem == null)
			{
				return;
			}
			float y = LoopListView.GetItemCornerPosInViewPort(lastItem, ItemCornerEnum.LeftBottom).y;
			if (y + LoopListView.ViewPortSize >= LoadingTipItemHeight)
			{
				if (mLoadingTipStatus != LoadingTipStatus.None)
				{
					return;
				}
				mLoadingTipStatus = LoadingTipStatus.WaitRelease;
			}
			else
			{
				if (mLoadingTipStatus != LoadingTipStatus.WaitRelease)
				{
					return;
				}
				mLoadingTipStatus = LoadingTipStatus.None;
			}
			UpdateLoadingTip(item);
		}

		private void OnEndDrag()
		{
			if (LoopListView.ShownItemCount == 0)
			{
				return;
			}
			if (mLoadingTipStatus != LoadingTipStatus.None && mLoadingTipStatus != LoadingTipStatus.WaitRelease)
			{
				return;
			}
			LoopListViewItem item = LoopListView.GetShownItemByItemIndex(totalItemDataCount());
			if (item == null)
			{
				return;
			}
			LoopListView.OnItemSizeChanged(item.ItemIndex);
			if (mLoadingTipStatus != LoadingTipStatus.WaitRelease)
			{
				return;
			}
			mLoadingTipStatus = LoadingTipStatus.WaitLoad;
			UpdateLoadingTip(item);
			mRequestTimeOutLeftTime = RequestTimeOut;
			onRequestLoadMoreData(OnDataSourceLoadMoreFinished);
		}

		private void OnDataSourceLoadMoreFinished()
		{
			if (LoopListView.ShownItemCount == 0)
			{
				return;
			}
			if (mLoadingTipStatus == LoadingTipStatus.WaitLoad)
			{
				mLoadingTipStatus = LoadingTipStatus.None;
				LoopListView.SetListItemCount(totalItemDataCount() + 1, false);
				LoopListView.RefreshAllShownItem();
			}
		}

		private void Update()
		{
			if (LoopListView.ShownItemCount == 0)
			{
				return;
			}
			if (mLoadingTipStatus == LoadingTipStatus.Loaded)
			{
				mDataLoadedTipShowLeftTime -= Time.deltaTime;
				if (mDataLoadedTipShowLeftTime > 0f)
				{
					return;
				}
			}
			else if (mLoadingTipStatus == LoadingTipStatus.WaitLoad)
			{
				mRequestTimeOutLeftTime -= Time.deltaTime;
				if (mRequestTimeOutLeftTime > 0f)
				{
					return;
				}
			}
			else
			{
				return;
			}
			mLoadingTipStatus = LoadingTipStatus.None;
			LoopListViewItem item = LoopListView.GetShownItemByIndex(LoopListView.ShownItemCount - 1);
			if (item == null)
			{
				return;
			}
			UpdateLoadingTip(item);
			LoopListView.OnItemSizeChanged(LoopListView.ShownItemCount - 1);
		}
	}
}

// Ported from the 2.1 arm64 IL2CPP code (SuperScrollView.PullToRefreshAndClickToLoadMoreView). All methods ported,
// incl. the .ctor field initializers (LoadingTipItemHeight = 100, RequestTimeOut = 10).
using System;
using Game.Manager;
using UnityEngine;

namespace SuperScrollView
{
	public class PullToRefreshAndClickToLoadMoreView : MonoBehaviour
	{
		public LoopListView LoopListView;

		public float LoadingTipItemHeight = 100f;

		public float RequestTimeOut = 10f;

		private const float mDataLoadedTipShowTime = 0.7f;

		private LoadingTipStatus mLoadingTipStatus;

		private float mRequestTimeOutLeftTime;

		private float mDataLoadedTipShowLeftTime;

		private Func<int> totalItemDataCount;

		private Func<bool> hasMoreData;

		private Action<Action> onRequestRefreshDataList;

		private Action<Action> onRequestLoadMoreData;

		private int MaxViewItemCount
		{
			get
			{
				// one pull-to-refresh tip item first, plus a click-to-load-more item last when there is more data
				return totalItemDataCount() + (hasMoreData() ? 2 : 1);
			}
		}

		public void Init(Func<int> totalItemDataCount, Func<bool> hasMoreData, Action<Action> requestRefreshDataList, Action<Action> requestLoadMoreData)
		{
			LoopListView.mOnDragingAction = OnDraging;
			LoopListView.mOnEndDragAction = OnEndDrag;
			this.totalItemDataCount = totalItemDataCount;
			this.hasMoreData = hasMoreData;
			onRequestRefreshDataList = requestRefreshDataList;
			onRequestLoadMoreData = requestLoadMoreData;
		}

		public LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			int maxViewItemCount = MaxViewItemCount;
			if (index < 0 || index >= maxViewItemCount)
			{
				return null;
			}
			LoopListViewItem item;
			if (index == 0)
			{
				item = listView.NewListViewItem("PullToRefreshViewItem");
			}
			else
			{
				if (!hasMoreData() || index != maxViewItemCount - 1)
				{
					// data items are made by the owner of this view
					return null;
				}
				// PORT?: the prefab name literal is not resolved by the disassembler (GOT slot 0x3576000); the string
				// table has "ClickToLoadMoreViewItem" next to "PullToRefreshViewItem", which is what this item is.
				item = listView.NewListViewItem("ClickToLoadMoreViewItem");
				if (!item.IsInitHandlerCalled)
				{
					item.IsInitHandlerCalled = true;
					item.GetComponent<ClickToLoadMoreViewItem>().RootButton.onClick.AddListener(OnLoadMoreBtnClicked);
				}
			}
			UpdateLoadingTip(item);
			return item;
		}

		private void UpdateLoadingTip(LoopListViewItem item)
		{
			if (item == null)
			{
				return;
			}
			PullToRefreshViewItem refreshItem = item.GetComponent<PullToRefreshViewItem>();
			if (refreshItem != null)
			{
				switch (mLoadingTipStatus)
				{
				case LoadingTipStatus.None:
					refreshItem.Root.SetActive(false);
					item.CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
					break;
				case LoadingTipStatus.WaitRelease:
					refreshItem.Root.SetActive(true);
					refreshItem.Text.text = LanguageMgr.LanguageUI("common_release-to-refresh");
					refreshItem.Arrow.SetActive(true);
					refreshItem.WaitingIcon.SetActive(false);
					item.CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, LoadingTipItemHeight);
					break;
				case LoadingTipStatus.WaitLoad:
					refreshItem.Root.SetActive(true);
					refreshItem.Arrow.SetActive(false);
					refreshItem.WaitingIcon.SetActive(true);
					refreshItem.Text.text = LanguageMgr.LanguageUI("common_loading");
					item.CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, LoadingTipItemHeight);
					break;
				case LoadingTipStatus.Loaded:
					refreshItem.Root.SetActive(true);
					refreshItem.Arrow.SetActive(false);
					refreshItem.WaitingIcon.SetActive(false);
					refreshItem.Text.text = LanguageMgr.LanguageUI("common_refreshed-success");
					item.CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, LoadingTipItemHeight);
					break;
				}
			}
			ClickToLoadMoreViewItem loadMoreItem = item.GetComponent<ClickToLoadMoreViewItem>();
			if (loadMoreItem != null)
			{
				if (mLoadingTipStatus == LoadingTipStatus.WaitLoad)
				{
					loadMoreItem.WaitingIcon.SetActive(true);
					loadMoreItem.Text.text = LanguageMgr.LanguageUI("common_loading");
				}
				else if (mLoadingTipStatus == LoadingTipStatus.None)
				{
					loadMoreItem.Text.text = LanguageMgr.LanguageUI("common_click-to-load-more");
					loadMoreItem.WaitingIcon.SetActive(false);
				}
			}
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
			LoopListViewItem item = LoopListView.GetShownItemByItemIndex(0);
			if (item == null)
			{
				return;
			}
			Vector3 contentPos = LoopListView.ScrollRect.content.localPosition;
			Vector3 itemPos = item.CachedRectTransform.localPosition;
			if (contentPos.y < -LoadingTipItemHeight)
			{
				if (mLoadingTipStatus == LoadingTipStatus.None)
				{
					mLoadingTipStatus = LoadingTipStatus.WaitRelease;
					UpdateLoadingTip(item);
					item.CachedRectTransform.localPosition = new Vector3(itemPos.x, LoadingTipItemHeight, itemPos.z);
				}
			}
			else if (mLoadingTipStatus == LoadingTipStatus.WaitRelease)
			{
				mLoadingTipStatus = LoadingTipStatus.None;
				UpdateLoadingTip(item);
				item.CachedRectTransform.localPosition = new Vector3(itemPos.x, 0f, itemPos.z);
			}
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
			LoopListViewItem item = LoopListView.GetShownItemByItemIndex(0);
			if (item == null)
			{
				return;
			}
			LoopListView.OnItemSizeChanged(item.ItemIndex);
			if (mLoadingTipStatus == LoadingTipStatus.WaitRelease)
			{
				mLoadingTipStatus = LoadingTipStatus.WaitLoad;
				UpdateLoadingTip(item);
				mRequestTimeOutLeftTime = RequestTimeOut;
				onRequestRefreshDataList(OnDataSourceRefreshFinished);
			}
		}

		private void OnDataSourceRefreshFinished()
		{
			if (LoopListView.ShownItemCount == 0)
			{
				return;
			}
			if (mLoadingTipStatus != LoadingTipStatus.WaitLoad)
			{
				return;
			}
			mLoadingTipStatus = LoadingTipStatus.Loaded;
			mDataLoadedTipShowLeftTime = 0.7f;
			LoopListViewItem item = LoopListView.GetShownItemByItemIndex(0);
			if (item == null)
			{
				return;
			}
			UpdateLoadingTip(item);
			LoopListView.SetListItemCount(MaxViewItemCount, false);
			LoopListView.RefreshAllShownItem();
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
				LoopListView.SetListItemCount(MaxViewItemCount, false);
				LoopListView.RefreshAllShownItem();
			}
		}

		private void OnLoadMoreBtnClicked()
		{
			if (LoopListView.ShownItemCount == 0)
			{
				return;
			}
			if (mLoadingTipStatus != LoadingTipStatus.None)
			{
				return;
			}
			LoopListViewItem item = LoopListView.GetShownItemByItemIndex(MaxViewItemCount - 1);
			if (item == null)
			{
				return;
			}
			mLoadingTipStatus = LoadingTipStatus.WaitLoad;
			UpdateLoadingTip(item);
			mRequestTimeOutLeftTime = RequestTimeOut;
			onRequestLoadMoreData(OnDataSourceLoadMoreFinished);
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
				mLoadingTipStatus = LoadingTipStatus.None;
				LoopListViewItem item = LoopListView.GetShownItemByItemIndex(0);
				if (item == null)
				{
					return;
				}
				UpdateLoadingTip(item);
				item.CachedRectTransform.localPosition = new Vector3(0f, -LoadingTipItemHeight, 0f);
				LoopListView.OnItemSizeChanged(0);
			}
			else if (mLoadingTipStatus == LoadingTipStatus.WaitLoad)
			{
				// request time-out: drop back to the idle tips
				mRequestTimeOutLeftTime -= Time.deltaTime;
				if (mRequestTimeOutLeftTime > 0f)
				{
					return;
				}
				mLoadingTipStatus = LoadingTipStatus.None;
				LoopListViewItem item = LoopListView.GetShownItemByItemIndex(0);
				if (item != null)
				{
					UpdateLoadingTip(item);
					item.CachedRectTransform.localPosition = new Vector3(0f, -LoadingTipItemHeight, 0f);
					LoopListView.OnItemSizeChanged(0);
				}
				LoopListViewItem lastItem = LoopListView.GetShownItemByIndex(LoopListView.ShownItemCount - 1);
				if (lastItem != null)
				{
					UpdateLoadingTip(lastItem);
				}
			}
		}
	}
}

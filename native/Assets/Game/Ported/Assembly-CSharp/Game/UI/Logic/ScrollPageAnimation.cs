// Ported from the 2.1 arm64 build (Game.UI.Logic.ScrollPageAnimation). All methods ported. Revival: none.
using System;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI.Logic
{
	public class ScrollPageAnimation : MonoBehaviour
	{
		public LoopListView LoopListView;

		public UIPageView UIPageView;

		private int _pageCount;

		private Action<PointerEventData> _onBeginDrag;

		private Action<int> _onEndDrag;

		private Action<int> _onSnapNearestChanged;

		private bool _enableSnap = true;

		public bool EnableSnap
		{
			get
			{
				return _enableSnap;
			}
			set
			{
				_enableSnap = value;
				LoopListView.ItemSnapEnable = value;
			}
		}

		public int CurSnapNearestItemIndex
		{
			get
			{
				return LoopListView.CurSnapNearestItemIndex;
			}
		}

		public void Init(Func<LoopListView, int, LoopListViewItem> onGetItemByIndexItem, int pageCount = 0, bool enableSnap = true, Action<PointerEventData> onBeginDrag = null, Action<int> onEndDrag = null, Action<int> onSnapNearestChanged = null)
		{
			_pageCount = pageCount;
			LoopListViewInitParam loopListViewInitParam = LoopListViewInitParam.CopyDefaultInitParam();
			loopListViewInitParam.mSnapVecThreshold = 99999f;
			UITools.InitListView(LoopListView, pageCount, onGetItemByIndexItem, loopListViewInitParam);
			UIPageView.Init(pageCount);
			LoopListView.mOnBeginDragAction = OnBeginDrag;
			LoopListView.mOnEndDragAction = OnEndDrag;
			LoopListView.mOnSnapNearestChanged = OnSnapNearestChanged;
			EnableSnap = enableSnap;
			_onBeginDrag = onBeginDrag;
			_onEndDrag = onEndDrag;
			_onSnapNearestChanged = onSnapNearestChanged;
		}

		public void Refresh(int pageCount, int snapNearestItemIndex, bool resetPos = false)
		{
			_pageCount = pageCount;
			UITools.RefreshListView(LoopListView, pageCount, resetPos);
			UIPageView.Init(pageCount, snapNearestItemIndex);
		}

		public void SnapToItem(int itemIndex)
		{
			if ((bool)UIPageView)
			{
				UIPageView.OnSnapPageItem(itemIndex);
			}
		}

		private void OnBeginDrag(PointerEventData eventData)
		{
			if (_onBeginDrag != null)
			{
				_onBeginDrag(eventData);
			}
		}

		private void OnEndDrag()
		{
			float x = LoopListView.ScrollRect.velocity.x;
			int num = Mathf.Max(0, LoopListView.CurSnapNearestItemIndex);
			LoopListViewItem shownItemByItemIndex = LoopListView.GetShownItemByItemIndex(num);
			if (shownItemByItemIndex == null)
			{
				LoopListView.ClearSnapData();
			}
			else
			{
				if (Mathf.Abs(x) >= 50f)
				{
					float x2 = LoopListView.GetItemCornerPosInViewPort(shownItemByItemIndex, ItemCornerEnum.LeftTop).x;
					if (x2 > 0f)
					{
						num -= ((x > 0f) ? 1 : 0);
					}
					else if (x2 < 0f)
					{
						num += ((x <= 0f) ? 1 : 0);
					}
					else
					{
						num += ((x > 0f) ? (-1) : 1);
					}
				}
				LoopListView.SetSnapTargetItemIndex(num);
			}
			if (_onEndDrag != null)
			{
				_onEndDrag(num);
			}
		}

		private void OnSnapNearestChanged(LoopListView listView, LoopListViewItem item)
		{
			if (_enableSnap)
			{
				UIPageView.OnSnapNearestChanged(listView, item);
				if (_onSnapNearestChanged != null)
				{
					_onSnapNearestChanged(listView.CurSnapNearestItemIndex);
				}
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIDrawCardsListView). All methods ported.
using System;
using Game.Model;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI.Logic
{
	public class UIDrawCardsListView : MonoBehaviour
	{
		public LoopListView LoopListView;

		public UIPageView UIPageView;

		private const string DRAW_ITEM_NAME = "UI_Lobby_Draw_Item";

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

		public void Init(bool enableSnap = true, Action<PointerEventData> onBeginDrag = null, Action<int> onEndDrag = null, Action<int> onSnapNearestChanged = null)
		{
			int totalItemDataCount = GetTotalItemDataCount();
			LoopListViewInitParam loopListViewInitParam = LoopListViewInitParam.CopyDefaultInitParam();
			loopListViewInitParam.mSnapVecThreshold = 99999f;
			UITools.InitListView(LoopListView, totalItemDataCount, OnGetItemByIndex, loopListViewInitParam);
			UIPageView.Init(totalItemDataCount, 0);
			LoopListView.mOnBeginDragAction = OnBeginDrag;
			LoopListView.mOnEndDragAction = OnEndDrag;
			LoopListView.mOnSnapNearestChanged = OnSnapNearestChanged;
			EnableSnap = enableSnap;
			_onBeginDrag = onBeginDrag;
			_onEndDrag = onEndDrag;
			_onSnapNearestChanged = onSnapNearestChanged;
		}

		public void Refresh(int snapNearestItemIndex, bool resetPos = false)
		{
			int totalItemDataCount = GetTotalItemDataCount();
			UITools.RefreshListView(LoopListView, totalItemDataCount, resetPos);
			UIPageView.Init(totalItemDataCount, snapNearestItemIndex);
		}

		public void SnapToItem(int itemIndex)
		{
			if ((bool)UIPageView)
			{
				UIPageView.OnSnapPageItem(itemIndex);
			}
		}

		private int GetPageCount()
		{
			return GetTotalItemDataCount();
		}

		private int GetTotalItemDataCount()
		{
			return Singleton<ShopModel>.Ref().Count;
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			if (index < 0 || index >= GetTotalItemDataCount())
			{
				return null;
			}
			ShopModel.DrawItem drawItemAtIndex = Singleton<ShopModel>.Ref().GetDrawItemAtIndex(index);
			if (drawItemAtIndex == null)
			{
				return null;
			}
			LoopListViewItem loopListViewItem = listView.NewListViewItem("UI_Lobby_Draw_Item");
			loopListViewItem.GetComponent<UILobbyDrawItem>().Item = drawItemAtIndex;
			loopListViewItem.CachedRectTransform.sizeDelta = new Vector2(LoopListView.ViewPortWidth, LoopListView.ViewPortHeight);
			return loopListViewItem;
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
					Vector3 itemCornerPosInViewPort = LoopListView.GetItemCornerPosInViewPort(shownItemByItemIndex, ItemCornerEnum.LeftTop);
					if (itemCornerPosInViewPort.x > 0f)
					{
						if (x > 0f)
						{
							num--;
						}
					}
					else if (itemCornerPosInViewPort.x < 0f)
					{
						if (x <= 0f)
						{
							num++;
						}
					}
					else if (x > 0f)
					{
						num--;
					}
					else
					{
						num++;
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

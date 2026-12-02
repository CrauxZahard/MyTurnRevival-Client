// Ported from the 2.1 arm64 build (Game.UI.Logic.UIActivityTaskShow incl. <InitUI>d__22, <>c__DisplayClass29_0).
// All methods ported. Revival: RefreshUI waits for InitUI (see there).
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Game.Manager;
using Game.Model;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI.Logic
{
	public class UIActivityTaskShow : MonoBehaviour
	{
		public ScrollPageAnimation ScrollListView;

		public RectTransform ContentTrans;

		public AnimationCurve EaseCurve;

		public float FLIP_ANIM_DURATION = 0.8f;

		public float INSERT_ANIM_POS = 0.3f;

		private const string DRAW_ITEM_NAME = "UI_Lobby_Draw_ActivityItem";

		private const string AUTO_NEXT = "AutoNext";

		private const float DRAG_DURING_TIME = 7f;

		private bool _dragFlag;

		private float _pageWidth = 320f;

		private int _pageIndex;

		private List<string> _iconPaths;

		private int _autoActivityRotationTime;

		private bool _allowFlip = true;

		private bool allowFlip
		{
			get
			{
				return _allowFlip;
			}
			set
			{
				_allowFlip = value;
				if (ScrollListView != null)
				{
					ScrollListView.LoopListView.ScrollRect.horizontal = value;
					ScrollListView.EnableSnap = value;
				}
			}
		}

		private void Awake()
		{
			UITools.ReceiveMessage("ActiveTaskController.RefreshActivity", RefreshUI);
			_autoActivityRotationTime = int.Parse(LoadConfigMgr.GetGlobalConfig("autoActivityRotationTime").value);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("ActiveTaskController.RefreshActivity", RefreshUI);
			CancelInvoke("AutoNext");
		}

		public void OnInitUI()
		{
			_iconPaths = Singleton<ActivityModel>.Ref().ActivityLobbyIcons;
			StartCoroutine(InitUI());
		}

		public void OnResume()
		{
			CancelInvoke("AutoNext");
			InvokeRepeating("AutoNext", _autoActivityRotationTime, _autoActivityRotationTime);
		}

		public void OnPause()
		{
			CancelInvoke("AutoNext");
		}

		private IEnumerator InitUI()
		{
			yield return new WaitForEndOfFrame();
			_iconPaths = Singleton<ActivityModel>.Ref().ActivityLobbyIcons;   // REVIVAL: pick up a refresh that came before Init
			ScrollListView.Init(OnGetItemByIndex, _iconPaths.Count, true, OnBeginDrag, OnEndDrag, OnSnapNearestChanged);
			if (ScrollListView != null)
			{
				_pageWidth = ScrollListView.LoopListView.ViewPortSize;
			}
			CancelInvoke("AutoNext");
			InvokeRepeating("AutoNext", _autoActivityRotationTime, _autoActivityRotationTime);
		}

		public void RefreshUI(object[] param)
		{
			_iconPaths = Singleton<ActivityModel>.Ref().ActivityLobbyIcons;
			// REVIVAL: the activity list (2506) can arrive before InitUI has set up the list (a local server answers
			// within the same frames); InitUI then builds the list from the current icons, so there is nothing to refresh.
			if (ScrollListView == null || ScrollListView.LoopListView == null || !ScrollListView.LoopListView.IsListViewInited)
			{
				return;
			}
			bool resetPos = false;
			if (_pageIndex >= _iconPaths.Count)
			{
				resetPos = true;
				_pageIndex = 0;
			}
			ScrollListView.Refresh(GetTotalItemDataCount(), _pageIndex, resetPos);
		}

		private int GetTotalItemDataCount()
		{
			return Singleton<ActivityModel>.Ref().ActivityLobbyIcons.Count;
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			if (index < 0 || index >= GetTotalItemDataCount())
			{
				return null;
			}
			LoopListViewItem loopListViewItem = listView.NewListViewItem("UI_Lobby_Draw_ActivityItem");
			loopListViewItem.GetComponent<UIActivityDrawItem>().OnInitUI(_iconPaths[index], index);
			loopListViewItem.CachedRectTransform.sizeDelta = new Vector2(listView.ViewPortWidth, listView.ViewPortHeight);
			return loopListViewItem;
		}

		private void AutoNext()
		{
			allowFlip = false;
			_pageIndex++;
			if (_pageIndex >= GetTotalItemDataCount())
			{
				_pageIndex = 0;
			}
			Flip();
		}

		private void GotoPageIndex(int pageIndex)
		{
			allowFlip = false;
			_pageIndex = pageIndex;
			if (GetTotalItemDataCount() <= pageIndex)
			{
				_pageIndex = 0;
			}
			Flip();
		}

		private void StopFlip()
		{
		}

		private void Flip()
		{
			float duration = (_pageIndex != 0) ? FLIP_ANIM_DURATION : 0.1f;
			Vector2 toPosition = new Vector2(_pageWidth * (float)(-_pageIndex), 0f);
			DOTween.Sequence().Append(DOTween.To(() => ContentTrans.anchoredPosition, delegate(Vector2 x)
			{
				ContentTrans.anchoredPosition = x;
			}, toPosition, duration).OnComplete(delegate
			{
				ContentTrans.anchoredPosition = toPosition;
				ScrollListView.SnapToItem(_pageIndex);
				allowFlip = true;
			}));
		}

		private void OnBeginDrag(PointerEventData eventData)
		{
			if (eventData != null && _allowFlip)
			{
				CancelInvoke("AutoNext");
				_dragFlag = true;
			}
		}

		private void OnEndDrag(int nearestItemIndex)
		{
			GotoPageIndex(Mathf.Clamp(nearestItemIndex, 0, GetTotalItemDataCount() - 1));
			CancelInvoke("AutoNext");
			InvokeRepeating("AutoNext", 7f, 7f);
			_dragFlag = false;
		}

		private void OnSnapNearestChanged(int index)
		{
			if (!_dragFlag)
			{
				_pageIndex = index;
				allowFlip = true;
			}
		}
	}
}

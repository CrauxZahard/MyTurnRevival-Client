// Ported from the 2.1 arm64 build (Game.UI.Logic.UITabBarsLayer incl. <InitHighlightBar>d__29). All methods ported.
// Revival: none.
using System.Collections;
using DG.Tweening;
using Game.Manager;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UITabBarsLayer : BaseLayer, IUITabBars
	{
		public Transform TopBarsTrans;

		public Transform ContentTrans;

		public RectTransform HighlightTrans;

		public RectTransform TabGroupLayout;

		public UITabGroup UITabGroup;

		public int TabTypeCount;

		private IUIView[] _views;

		protected int _curTabIndex;

		protected UIMainUITopBars _topBars;

		protected Bundle _bundle;

		protected bool _initialized;

		protected virtual string TopBarTitle
		{
			get
			{
				return string.Empty;
			}
		}

		protected virtual UIMainUITopBars.StateMask TopBarStateMask
		{
			get
			{
				return UIMainUITopBars.StateMask.BtnBack | UIMainUITopBars.StateMask.AllResources;
			}
		}

		protected virtual void Awake()
		{
			_views = new IUIView[TabTypeCount];
			InitTopBar();
			InitUITabGroup();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_bundle = intent.GetExtras();
			int tabType = (_bundle != null) ? _bundle.GetInt("TabType") : 0;
			OnSelectTabEvent(tabType);
			StartCoroutine("InitHighlightBar");
		}

		public override void OnResume()
		{
			base.OnResume();
			IUIView view = _views[_curTabIndex];
			if (view != null)
			{
				view.OnResume();
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
			IUIView view = _views[_curTabIndex];
			if (view != null)
			{
				view.OnLeave();
			}
			for (int i = 0; i < _views.Length; i++)
			{
				_views[i] = null;
			}
			_views = null;
			_bundle = null;
		}

		private void InitUI()
		{
			InitTopBar();
			InitUITabGroup();
		}

		private void InitUITabGroup()
		{
			if (UITabGroup != null)
			{
				System.Array.ForEach(UITabGroup.GetComponentsInChildren<UITabEntry>(), delegate(UITabEntry entry)
				{
					entry.OnPreSelected = OnTabPreSelected;
					entry.OnSelected = OnTabSelected;
					UITabGroup.AddEntry(entry);
				});
			}
		}

		private void InitTopBar()
		{
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopBarsTrans, TopBarTitle, TopBarStateMask, OnViewWillDismiss, null, null);
			}
		}

		protected virtual bool OnViewWillDismiss()
		{
			return false;
		}

		public abstract IUIView InitTabView(int tabIndex);

		public abstract bool OnTabBarPreSelected(UITabEntry entry);

		private void OnTabPreSelected(UITabEntry entry)
		{
			if (!OnTabBarPreSelected(entry) && entry.Callback != null)
			{
				entry.Callback(entry);
			}
		}

		protected virtual void OnTabSelected(UITabEntry entry)
		{
			int tabIndex = entry.TabIndex;
			IUIView cachedView = _views[tabIndex];
			IUIView view = cachedView;
			if (cachedView == null)
			{
				view = InitTabView(tabIndex);
			}
			if (_curTabIndex != tabIndex)
			{
				IUIView curView = _views[_curTabIndex];
				if (curView != null)
				{
					curView.OnLeave();
					curView.gameObject.SetActive(false);
				}
			}
			if (view != null)
			{
				if (!view.gameObject.activeSelf)
				{
					view.gameObject.SetActive(true);
				}
				view.OnEnter(_bundle);
				if (cachedView == null)
				{
					_views[tabIndex] = view;
				}
			}
			_curTabIndex = tabIndex;
			OnTabEntryHighlight(_initialized);
		}

		protected virtual void OnTabEntryHighlight(bool animated = true)
		{
			if (UITabGroup == null)
			{
				return;
			}
			UITabEntry entry = UITabGroup.GetEntry(_curTabIndex);
			if (entry == null)
			{
				return;
			}
			RectTransform component = entry.GetComponent<RectTransform>();
			if (HighlightTrans == null)
			{
				return;
			}
			if (animated)
			{
				HighlightTrans.DOAnchorPosY(component.anchoredPosition.y, 0.4f, false).SetEase(Ease.OutQuad);
				return;
			}
			if (TabGroupLayout != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(TabGroupLayout);
			}
			HighlightTrans.anchoredPosition = component.anchoredPosition;
		}

		protected void OnSelectTabEvent(params object[] param)
		{
			int index = (int)param[0];
			if (UITabGroup != null)
			{
				UITabGroup.SelectTabIndex(index);
			}
		}

		protected IEnumerator InitHighlightBar()
		{
			yield return new WaitForEndOfFrame();
			OnTabEntryHighlight(false);
			_initialized = true;
		}
	}
}

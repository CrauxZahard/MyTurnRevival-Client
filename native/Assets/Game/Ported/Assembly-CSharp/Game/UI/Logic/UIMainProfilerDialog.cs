// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMainProfilerDialog). All methods ported (incl. ctor field initializer, lambda).
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIMainProfilerDialog : BaseLayer
	{
		public enum TabType
		{
			Information = 0,
			BattleCardRecord = 1,
			CareerData = 2,
			RecentData = 3,
			BattleRecord = 4,
			Count = 5
		}

		public RectTransform TopBarsTrans;

		public UITabGroup UITabGroup;

		public Transform ContentTrans;

		public Image Background;

		private const string BACKGROUND_ASSET_PATH = "SglPic_ProfileBG";

		private IUIView[] _views = new IUIView[5];

		private TabType _curTabType;

		private UIMainUITopBars _topBars;

		private Bundle _bundle;

		private PlayerModel.Profile _profile;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_bundle = intent.GetExtras();
			_profile = Singleton<PlayerModel>.Ref().ProfileData;
			InitUI();
			OnSelectTabEvent(TabType.Information);
		}

		public override void OnPause()
		{
			base.OnPause();
		}

		public override void OnResume()
		{
			base.OnResume();
		}

		public override void OnExit()
		{
			base.OnExit();
			_profile.ClearCaches();
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
			_bundle = null;
			_profile = null;
		}

		private void InitUI()
		{
			InitTopBar();
			InitUITabGroup();
			InitBackground();
		}

		private void InitTopBar()
		{
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopBarsTrans.transform, LanguageMgr.LanguageUI("profile_1"), (UIMainUITopBars.StateMask)72, OnViewWillDismiss, null, null);
			}
		}

		private bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(110, null);
			return false;
		}

		private void InitUITabGroup()
		{
			if (UITabGroup != null)
			{
				Array.ForEach(UITabGroup.GetComponentsInChildren<UIProfileTabEntry>(), delegate(UIProfileTabEntry entry)
				{
					entry.OnPreSelected = OnTabPreSelected;
					entry.OnSelected = OnTabSelected;
					UITabGroup.AddEntry(entry);
				});
			}
		}

		private void InitBackground()
		{
			if (Background != null)
			{
				Background.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("SglPic_ProfileBG"));
			}
		}

		private void OnTabPreSelected(UITabEntry entry)
		{
			if (entry.Callback != null)
			{
				entry.Callback(entry);
			}
		}

		private void OnTabSelected(UITabEntry entry)
		{
			int tabIndex = entry.TabIndex;
			IUIView cachedView = _views[tabIndex];
			IUIView view = cachedView;
			if (cachedView == null)
			{
				switch ((TabType)tabIndex)
				{
				case TabType.Information:
					view = UIView<UIProfileInfoView>.Load(ContentTrans);
					break;
				case TabType.BattleCardRecord:
					view = UIView<UIProfileCardRecordView>.Load(ContentTrans);
					break;
				case TabType.CareerData:
					view = UIView<UIProfileCareerDataView>.Load(ContentTrans);
					break;
				case TabType.RecentData:
					view = UIView<UIProfileRecentBattleRecord>.Load(ContentTrans);
					break;
				case TabType.BattleRecord:
					view = UIView<UIProfileBattleRecordView>.Load(ContentTrans);
					break;
				}
			}
			if ((int)_curTabType != tabIndex)
			{
				IUIView curView = _views[(int)_curTabType];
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
			_curTabType = (TabType)tabIndex;
		}

		private void OnSelectTabEvent(params object[] param)
		{
			TabType tabType = (TabType)param[0];
			if (UITabGroup != null)
			{
				UITabGroup.SelectTabIndex((int)tabType);
			}
		}

		private void OnChangeTabTypeEvent(params object[] param)
		{
			if (param != null && param.Length != 0)
			{
				TabType tabType = (TabType)param[0];
				OnSelectTabEvent(tabType);
			}
		}
	}
}

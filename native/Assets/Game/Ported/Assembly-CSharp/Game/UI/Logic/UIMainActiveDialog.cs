// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMainActiveDialog). All methods ported, incl. the lambdas
// <>c.<OnRefreshRedPoint>b__37_0/1; _views initializer (IUIView[6]) from .ctor.
// OnTabSelected's switch on ActivityType: jump table read from the .so (Custom/GoldActivity/ReturnActivity -> UIActivityCommon,
// Daily -> UILobbySign, Magic -> UIActivityMagicLimbec, Daily2 -> UILobbySign2). IUIView calls by interface slot
// (0 gameObject, 2 OnEnter, 4 OnLeave); UITabGroup virtuals by vtable slot (5 SelectTabIndex, 7 GetEntry, 8 AddEntry).
using Tools;
using System;
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIMainActiveDialog : BaseLayer
	{
		public Image ImgBackground;

		public RectTransform TopBarsTrans;

		public UITabGroup UITabGroup;

		public Transform ContentTrans;

		private const string ACTIVETASK_ITEM_PATH = "UIActive_Tab_TaskItem";

		private const string ACTIVETASK_TAB_02_PATH = "Activity_SIGN_Rope2";

		private const string ACTIVETASK_TAB_03_PATH = "Activity_SIGN_Rope3";

		private const string BACKGROUND_PATH = "SglPic_Bg_Universal";

		private const string CurTabTypeKey = "CurTabType";

		private IUIView[] _views = new IUIView[6];

		private int _curTabType;

		private UIMainUITopBars _topBars;

		private Bundle _bundle;

		private Action _cancelAction;

		private bool _initialized;

		private List<ActivityModel.ActivityItem> _activityItems;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_bundle = intent.GetExtras();
			if (_bundle != null)
			{
				_cancelAction = _bundle.GetObject("cancel") as Action;
				_curTabType = _bundle.GetInt("tabSelect");
			}
			if (intent.GetOutState() != null)
			{
				_curTabType = intent.GetOutState().GetInt("CurTabType");
			}
			InitTopBar();
			SetDefauleBg();
			Singleton<ActiveTaskController>.Ref().OnReq2506(null);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.ActivityIdle, null);
		}

		public override void OnExit()
		{
			base.OnExit();
			Singleton<ActiveTaskController>.Ref().OnReq2506(null);
			if (_cancelAction != null)
			{
				_cancelAction();
			}
		}

		public override void OnPause()
		{
			base.OnPause();
		}

		public override void OnResume()
		{
			base.OnResume();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.ActivityIdle, null);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
			_activityItems = null;
			_bundle = null;
			_cancelAction = null;
		}

		public override void OnSaveInstanceState(Bundle outState)
		{
			base.OnSaveInstanceState(outState);
			outState.PutInt("CurTabType", _curTabType);
		}

		private void InitUI()
		{
			_activityItems = Singleton<ActivityModel>.Ref().ActivityList;
			InitActiveTaskItem();
			OnSelectTabEvent(_curTabType);
		}

		private void InitTopBar()
		{
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopBarsTrans.transform, LanguageMgr.LanguageUI("UI_Sign_Tips07"), (UIMainUITopBars.StateMask)72, OnViewWillDismiss, null, null);
			}
		}

		private void SetDefauleBg()
		{
			if (ImgBackground != null)
			{
				string resourceCode = LoadConfigMgr.GetResourceCode("SglPic_Bg_Universal");
				ImgBackground.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(resourceCode);
			}
		}

		private bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(1006, null);
			return false;
		}

		private void InitActiveTaskItem()
		{
			UITabGroup.ClearEntry();
			for (int i = 0; i < _activityItems.Count; i++)
			{
				GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("UIActive_Tab_TaskItem"), UITabGroup.transform, false);
				if (gameObject != null)
				{
					UIActiveTaskTabEntry component = gameObject.GetComponent<UIActiveTaskTabEntry>();
					component.OnPreSelected = OnTabPreSelected;
					component.OnSelected = OnTabSelected;
					string tabName = _activityItems[i].name;
					component.InitUI(tabName, i, (i == _activityItems.Count - 1) ? "Activity_SIGN_Rope3" : "Activity_SIGN_Rope2");
					UITabGroup.AddEntry(component);
				}
			}
		}

		private string GetBackgroundAssetPath(int tabType)
		{
			return LoadConfigMgr.GetResourceCode("SglPic_Bg_Universal");
		}

		// As in the original: two lookups of the same path are compared (GetBackgroundAssetPath ignores the tab type).
		private void SetBackgroundImg(int tabType)
		{
			string backgroundAssetPath = GetBackgroundAssetPath(tabType);
			string backgroundAssetPath2 = GetBackgroundAssetPath(tabType);
			if (!_initialized || !backgroundAssetPath2.Equals(backgroundAssetPath))
			{
				LoadBackgroundAsset(backgroundAssetPath);
			}
		}

		private void LoadBackgroundAsset(string path)
		{
			if (!string.IsNullOrEmpty(path) && ImgBackground != null)
			{
				ImgBackground.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(path);
				_initialized = true;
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
			if (_activityItems == null)
			{
				return;
			}
			int tabIndex = entry.TabIndex;
			if (_activityItems.Count <= tabIndex || _activityItems[tabIndex] == null)
			{
				return;
			}
			int activityType = (int)_activityItems[tabIndex].activityType;
			IUIView iUIView = _views[activityType];
			IUIView iUIView2 = iUIView;
			switch ((ActivityModel.ActivityType)activityType)
			{
			case ActivityModel.ActivityType.Custom:
			case ActivityModel.ActivityType.GoldActivity:
			case ActivityModel.ActivityType.ReturnActivity:
				if (iUIView2 == null)
				{
					iUIView2 = UIView<UIActivityCommon>.Load(ContentTrans);
				}
				_bundle.PutObject("activityItem", _activityItems[tabIndex]);
				break;
			case ActivityModel.ActivityType.Daily:
				if (iUIView2 == null)
				{
					iUIView2 = UIView<UILobbySign>.Load(ContentTrans);
				}
				_bundle.PutObject("activityItem", _activityItems[tabIndex]);
				Singleton<PlayerController>.Ref().OnReq1618(1002, null);
				break;
			case ActivityModel.ActivityType.Magic:
				if (iUIView2 == null)
				{
					iUIView2 = UIView<UIActivityMagicLimbec>.Load(ContentTrans);
				}
				_bundle.PutObject("activityItem", _activityItems[tabIndex]);
				Singleton<PlayerController>.Ref().OnReq1618(1002, null);
				break;
			case ActivityModel.ActivityType.Daily2:
				if (iUIView2 == null)
				{
					iUIView2 = UIView<UILobbySign2>.Load(ContentTrans);
				}
				_bundle.PutObject("activityItem", _activityItems[tabIndex]);
				Singleton<PlayerController>.Ref().OnReq1618(1002, null);
				break;
			}
			if (_curTabType != tabIndex)
			{
				IUIView iUIView3 = _views[(int)_activityItems[_curTabType].activityType];
				if (iUIView3 != null)
				{
					iUIView3.OnLeave();
					iUIView3.gameObject.SetActive(false);
				}
			}
			if (iUIView2 != null)
			{
				if (!iUIView2.gameObject.activeSelf)
				{
					iUIView2.gameObject.SetActive(true);
				}
				iUIView2.OnEnter(_bundle);
				if (iUIView == null)
				{
					_views[activityType] = iUIView2;
				}
			}
			SetBackgroundImg(tabIndex);
			_curTabType = tabIndex;
		}

		private void OnSelectTabEvent(params object[] param)
		{
			int index = (int)param[0];
			if (UITabGroup != null)
			{
				UITabGroup.SelectTabIndex(index);
			}
		}

		private void OnChangeTabTypeEvent(params object[] param)
		{
			if (param != null && param.Length != 0)
			{
				int num = (int)param[0];
				OnSelectTabEvent(num);
			}
		}

		[EventMethod("ActiveTaskController.RefreshActivity")]
		private void RefreshMainActiveDialog(params object[] param)
		{
			InitUI();
			OnRefreshRedPoint();
		}

		[EventMethod("AtiveTaskController.RefreshActivityAward", "ActiveTaskController.OnRedPointSign", "ActiveTaskController.OnRedPointNewTask")]
		private void RefreshTabEntryRedPoint(params object[] param)
		{
			OnRefreshRedPoint();
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void OnReconnetEventOnReq2506(params object[] param)
		{
			Singleton<ActiveTaskController>.Ref().OnReq2506(null);
		}

		private void OnRefreshRedPoint()
		{
			for (int i = 0; i < _activityItems.Count; i++)
			{
				ActivityModel.ActivityItem activityItem = _activityItems[i];
				if (activityItem == null)
				{
					continue;
				}
				if (activityItem.activityTask != null)
				{
					if (activityItem.curStatus == ActivityModel.ActivityStatus.Received)
					{
						SetTabRedPoint(i, 1, false);
						continue;
					}
					int count = activityItem.activityTask.FindAll((ActivityModel.ActivityTask s) => s.taskStats == ActivityModel.ActivityStatus.Received).Count;
					bool isNew = false;
					if (count == 0)
					{
						isNew = activityItem.activityTask.Exists((ActivityModel.ActivityTask s) => s.isNewTask && s.IsAvailable);
						count = (isNew ? 1 : 0);
					}
					SetTabRedPoint(i, count, isNew);
				}
				else if (activityItem.activityType == ActivityModel.ActivityType.Daily2 || activityItem.activityType == ActivityModel.ActivityType.Daily)
				{
					SetTabRedPoint(i, (activityItem.signStats.signStats == 1) ? 1 : 0, false);
				}
			}
		}

		private void SetTabRedPoint(int index, int count, bool isNew = false)
		{
			UITabEntry entry = UITabGroup.GetEntry(index);
			if (!(entry == null))
			{
				UIActiveTaskTabEntry component = entry.transform.GetComponent<UIActiveTaskTabEntry>();
				if (component != null)
				{
					component.RefreshRedPoint(Mathf.Max(count, 0), isNew);
				}
			}
		}
	}
}

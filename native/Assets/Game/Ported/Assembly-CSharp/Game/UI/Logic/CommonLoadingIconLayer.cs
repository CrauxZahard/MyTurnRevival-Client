// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonLoadingIconLayer). All methods ported, incl. the ctor
// initializer (_delayShowIconTime = 1).
using System;
using Game.Manager;
using Game.UI.UIMgr;
using Tool;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class CommonLoadingIconLayer : BaseDialogLayer
	{
		public const string CloseCallbackKey = "CloseCallback";

		public GameObject PanelCommon;

		public GameObject PanelWeakNet;

		public GameObject CommonIcon;

		public GameObject WeakNetIcon;

		private int _autoCloseSce;

		private PBNetMgr.EnumLoadingStyle _loadingStyle;

		private float _delayShowIconTime = 1f;

		private Action _onClose;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			_autoCloseSce = extras.GetInt("autoCloseSce");
			_loadingStyle = (PBNetMgr.EnumLoadingStyle)extras.GetInt("loadingStyle");
			_onClose = extras.GetObject<Action>(CloseCallbackKey);
			float.TryParse(LoadConfigMgr.GetGlobalConfig("showCommonLoadingTime").value, out _delayShowIconTime);
			if (_autoCloseSce == 0)
			{
				_autoCloseSce = 5;
			}
			ShowPanel();
			AutoShowIcon();
			AutoClose();
		}

		public override void OnExit()
		{
			base.OnExit();
			DoOnMainThread.ClearNetWorkInfo();
		}

		private void ShowPanel()
		{
			switch (_loadingStyle)
			{
			case PBNetMgr.EnumLoadingStyle.CommonLoading:
				PanelCommon.gameObject.SetActive(true);
				break;
			case PBNetMgr.EnumLoadingStyle.WeakNetWorkLoading:
				PanelWeakNet.gameObject.SetActive(true);
				break;
			}
		}

		private void AutoShowIcon()
		{
			CancelInvoke("ShowIcon");
			Invoke("ShowIcon", _delayShowIconTime);
		}

		private void AutoClose()
		{
			CancelInvoke("Close");
			Invoke("Close", _autoCloseSce);
		}

		private void Close()
		{
			DoOnMainThread.ClearNetWorkInfo();
			UITools.HideCommonLoadingIcon();
			if (_onClose != null)
			{
				_onClose();
			}
		}

		private void ShowIcon()
		{
			switch (_loadingStyle)
			{
			case PBNetMgr.EnumLoadingStyle.CommonLoading:
				CommonIcon.SetActive(true);
				break;
			case PBNetMgr.EnumLoadingStyle.WeakNetWorkLoading:
				WeakNetIcon.gameObject.SetActive(true);
				break;
			}
		}
	}
}

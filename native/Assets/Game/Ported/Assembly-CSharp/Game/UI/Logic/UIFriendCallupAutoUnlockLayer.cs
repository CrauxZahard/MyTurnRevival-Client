// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIFriendCallupAutoUnlockLayer). All ported.
using System.Collections.Generic;
using Game.Manager;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIFriendCallupAutoUnlockLayer : BaseDialogLayer
	{
		public const string CallupInfoListKey = "CallupList";

		public Transform ListTrans;

		private const string CALLUP_COUNTDOWN_ITEM = "UI_Lobby_Friend_Call-up_CountDownInfo_Item";

		private List<CallUpRole> _callupList;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			if (intent.GetExtras() != null)
			{
				_callupList = intent.GetExtras().GetObject<List<CallUpRole>>("CallupList");
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			_callupList = null;
		}

		private void InitUI()
		{
			if (_callupList == null)
			{
				return;
			}
			for (int i = 0; i < _callupList.Count; i++)
			{
				GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("UI_Lobby_Friend_Call-up_CountDownInfo_Item"), ListTrans, false);
				if (gameObject != null)
				{
					UIFriendCallupCountDownItem component = gameObject.GetComponent<UIFriendCallupCountDownItem>();
					component.callupPlayer = _callupList[i];
				}
			}
		}
	}
}

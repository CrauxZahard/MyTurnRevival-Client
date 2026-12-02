// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIFriendCallup incl. <>c__DisplayClass13_0 and the InitUI lambda). All ported.
using System;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_Friend_Call-up_Prefab")]
	public class UIFriendCallup : UIView<UIFriendCallup>
	{
		public UIFriendCallupTaskItem[] TaskItems;

		public UIFriendCallupFollowItem CallupFollowItem;

		public Transform FollowersTrans;

		private const string CALLUP_ITEM = "UI_Lobby_Friend_Call-up_Item";

		private CallupModel _callupModel;

		protected override void Awake()
		{
			base.Awake();
			_callupModel = Singleton<CallupModel>.Ref();
			InitUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_callupModel = null;
		}

		private void InitUI()
		{
			for (int i = 0; i < TaskItems.Length && i < _callupModel.Awards.Count; i++)
			{
				TaskItems[i].callupAward = _callupModel.Awards[i];
			}
			CallupFollowItem.callupPlayer = _callupModel.Follow;
			_callupModel.Followers.ForEach(delegate(CallUpRole callup)
			{
				CreateFollowerItem(callup);
			});
		}

		private void CreateFollowerItem(CallUpRole callup)
		{
			GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("UI_Lobby_Friend_Call-up_Item"), FollowersTrans, false);
			if (gameObject != null)
			{
				gameObject.GetComponent<UIFriendCallupItem>().callupPlayer = callup;
			}
		}

		public void OnTipsClicked()
		{
			UITools.ShowScrollDialog(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_22"), LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_23"), null, "", TextAnchor.UpperLeft);
		}

		public void OnCloseClicked()
		{
			base.gameObject.SetActive(false);
		}

		public void OnAutoUnlockInfoClicked()
		{
			if (_callupModel.Followers.Count >= 1)
			{
				Intent intent = new Intent(LayerType.CallupAutoUnlockLayer);
				intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_NONE | Intent.ACTION_ANIM_NONE);
				Bundle bundle = new Bundle();
				bundle.PutObject("CallupList", _callupModel.Followers);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
		}

		[EventMethod("FriendController.AddCallupEvent")]
		private void OnAddCallupEvent(params object[] param)
		{
			object obj = param[0];
			CallUpRole callUpRole = param[1] as CallUpRole;
			if ((bool)obj)
			{
				CallupFollowItem.callupPlayer = callUpRole;
			}
			else
			{
				CreateFollowerItem(callUpRole);
			}
		}

		[EventMethod("FriendController.UnbindCallupEvent")]
		private void OnUnbindCallupEvent(params object[] param)
		{
			RepeatedField<UnBindUpRole> repeatedField = param[0] as RepeatedField<UnBindUpRole>;
			if (repeatedField == null || repeatedField.Count < 1)
			{
				return;
			}
			UIFriendCallupItem[] componentsInChildren = FollowersTrans.GetComponentsInChildren<UIFriendCallupItem>(true);
			foreach (UnBindUpRole unbind in repeatedField)
			{
				if (unbind.IsUp)
				{
					CallupFollowItem.callupPlayer = null;
				}
				else if (componentsInChildren != null && componentsInChildren.Length != 0)
				{
					UIFriendCallupItem uIFriendCallupItem = Array.Find(componentsInChildren, (UIFriendCallupItem item) => item != null && item.callupPlayer.UserId == unbind.UserId);
					if (uIFriendCallupItem != null)
					{
						UnityEngine.Object.Destroy(uIFriendCallupItem.gameObject);
					}
				}
			}
		}
	}
}

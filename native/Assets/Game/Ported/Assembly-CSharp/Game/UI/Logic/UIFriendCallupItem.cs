// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIFriendCallupItem). All ported.
using Game.Controller;
using Game.Manager;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendCallupItem : MonoBehaviour
	{
		public GameObject ApplyObj;

		public GameObject ActivatedObj;

		public Text NameTxt;

		public Text WinNumTxt;

		private CallUpRole _callupPlayer;

		public CallUpRole callupPlayer
		{
			get
			{
				return _callupPlayer;
			}
			set
			{
				_callupPlayer = value;
				Reset();
				UpdateUI();
			}
		}

		private void Awake()
		{
			UITools.ReceiveMessage("FriendController.BindingStateChangedEvent", OnBindingStateChangedEvent);
			UITools.ReceiveMessage("FriendController.RefreshCallupEvent", OnRefreshCallupEvent);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("FriendController.BindingStateChangedEvent", OnBindingStateChangedEvent);
			UITools.RemoveMessage("FriendController.RefreshCallupEvent", OnRefreshCallupEvent);
		}

		private void InitUI()
		{
			UpdateUI();
		}

		private void Reset()
		{
			ApplyObj.SetActive(false);
			ActivatedObj.SetActive(false);
			NameTxt.text = string.Empty;
			WinNumTxt.text = string.Empty;
		}

		private void UpdateUI()
		{
			if (_callupPlayer == null)
			{
				return;
			}
			BindState bindState = (BindState)_callupPlayer.BindState;
			if (bindState == BindState.Agree || bindState == BindState.Isbinding)
			{
				ActivatedObj.SetActive(true);
				WinNumTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_6"), _callupPlayer.WinNum);
			}
			else if (bindState == BindState.Apply)
			{
				ApplyObj.SetActive(true);
			}
			NameTxt.text = _callupPlayer.UserName;
		}

		public void OnOperationClicked(int operation)
		{
			if (_callupPlayer != null && (BindState)_callupPlayer.BindState != BindState.Isbinding)
			{
				Singleton<FriendController>.Ref().OnReq1959(_callupPlayer.UserId, operation);
			}
		}

		private void OnBindingStateChangedEvent(params object[] param)
		{
			int num = (int)param[0];
			if (_callupPlayer == null || _callupPlayer.UserId != num)
			{
				return;
			}
			bool flag = (bool)param[1];
			BindState bindState = (BindState)param[2];
			CallUpRole callUpRole = param[3] as CallUpRole;
			switch (bindState)
			{
			case BindState.Agree:
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_18"));
				callupPlayer = callUpRole;
				break;
			case BindState.Refuse:
				if (!flag)
				{
					ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_17"));
				}
				base.gameObject.SetActive(false);
				break;
			}
		}

		private void OnRefreshCallupEvent(params object[] param)
		{
			int num = (int)param[0];
			if (_callupPlayer == null || _callupPlayer.UserId == num)
			{
				int num2 = (int)param[1];
				string text = param[2] as string;
				NameTxt.text = text;
				WinNumTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_6"), num2);
			}
		}
	}
}

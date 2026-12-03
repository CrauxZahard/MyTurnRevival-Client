// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendCallupInfoItem). All methods ported.
// Note: as in the original, ActivatedObj is only ever hidden (Reset), never shown.
using Game.Controller;
using Game.Manager;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendCallupInfoItem : MonoBehaviour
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
				InitUI();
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
			if (_callupPlayer != null)
			{
				UpdateUI();
			}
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
			int bindState = _callupPlayer.BindState;
			if (bindState == (int)BindState.Agree || bindState == (int)BindState.Isbinding)
			{
				WinNumTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_6"), _callupPlayer.WinNum);
			}
			else if (bindState == (int)BindState.Apply)
			{
				ApplyObj.SetActive(true);
			}
			NameTxt.text = _callupPlayer.UserName;
		}

		public void OnOperationClicked(int operation)
		{
			if (_callupPlayer != null && _callupPlayer.BindState != (int)BindState.Apply)
			{
				Singleton<FriendController>.Ref().OnReq1959(_callupPlayer.UserId, operation);
			}
		}

		private void OnBindingStateChangedEvent(params object[] param)
		{
			int userId = (int)param[0];
			if (_callupPlayer == null || _callupPlayer.UserId != userId)
			{
				return;
			}
			bool isUp = (bool)param[1];
			BindState bindState = (BindState)param[2];
			CallUpRole role = param[3] as CallUpRole;
			if (bindState == BindState.Agree)
			{
				callupPlayer = role;
			}
			else if (bindState == BindState.Refuse)
			{
				if (!isUp)
				{
					ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_13"));
				}
				gameObject.SetActive(false);
			}
		}

		private void OnRefreshCallupEvent(params object[] param)
		{
			int userId = (int)param[0];
			if (_callupPlayer != null && _callupPlayer.UserId != userId)
			{
				return;
			}
			int winNum = (int)param[1];
			string name = param[2] as string;
			_callupPlayer.WinNum = winNum;
			_callupPlayer.UserName = name;
			NameTxt.text = name;
			WinNumTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_6"), winNum);
		}
	}
}

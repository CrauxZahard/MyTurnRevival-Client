// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIFriendCallupFollowItem). All ported.
using Game.Manager;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendCallupFollowItem : MonoBehaviour
	{
		public GameObject AddObj;

		public GameObject AddButton;

		public GameObject WaitingObj;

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
			AddObj.SetActive(false);
			AddButton.SetActive(false);
			WaitingObj.SetActive(false);
			ActivatedObj.SetActive(false);
			NameTxt.text = string.Empty;
			WinNumTxt.text = string.Empty;
		}

		private void UpdateUI()
		{
			if (_callupPlayer != null && _callupPlayer.UserId != 0)
			{
				BindState bindState = (BindState)_callupPlayer.BindState;
				switch (bindState)
				{
				case BindState.Agree:
				case BindState.Isbinding:
					ActivatedObj.SetActive(true);
					NameTxt.text = _callupPlayer.UserName;
					WinNumTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_6"), _callupPlayer.WinNum);
					return;
				case BindState.Apply:
					AddObj.SetActive(true);
					NameTxt.text = _callupPlayer.UserName;
					WaitingObj.SetActive(true);
					return;
				default:
					return;
				case BindState.Refuse:
					break;
				}
			}
			AddObj.SetActive(true);
			AddButton.SetActive(true);
		}

		public void OnAddClicked()
		{
			if (_callupPlayer != null && (_callupPlayer.UserId == 0 || (BindState)_callupPlayer.BindState == BindState.Refuse))
			{
				Intent intent = new Intent(LayerType.AddCallupLayer);
				intent.SetAction(146);
				LayerManager.ShowLayer(intent);
			}
		}

		private void OnBindingStateChangedEvent(params object[] param)
		{
			CallUpRole callUpRole = param[3] as CallUpRole;
			if (callUpRole != null && _callupPlayer != null && callUpRole.UserId == _callupPlayer.UserId)
			{
				callupPlayer = callUpRole;
			}
		}

		private void OnRefreshCallupEvent(params object[] param)
		{
			int num = (int)param[0];
			if (_callupPlayer == null || _callupPlayer.UserId == num)
			{
				int num2 = (int)param[1];
				string text = param[2] as string;
				_callupPlayer.WinNum = num2;
				_callupPlayer.UserName = text;
				NameTxt.text = text;
				WinNumTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_6"), num2);
			}
		}
	}
}

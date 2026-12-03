// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupMatchingDialogLayer incl.
// <>c__DisplayClass17_0.<OnClickBattle>b__0 as a lambda). All methods ported.
using Game.Controller;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIFriendGroupMatchingDialogLayer : BaseDialogLayer
	{
		public UIFriendItem UIFriendItem;

		private const int REFRESH_FRIEND_STATUS_TIME = 5;

		private float _refreshTime;

		private int _pwd;

		private FriendController friendController;

		private FriendModel.Friend _friend;

		private FriendModel.Friend friend
		{
			get
			{
				return _friend;
			}
			set
			{
				_friend = value;
				InitUI();
			}
		}

		private void Reset()
		{
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_pwd = extras.GetInt("pwd");
				friend = extras.GetObject("friend") as FriendModel.Friend;
			}
			_refreshTime = Time.realtimeSinceStartup;
			friendController = Singleton<FriendController>.Ref();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.SearchMatching);
		}

		public override void OnResume()
		{
			base.OnResume();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.SearchMatching);
			Singleton<FriendController>.Ref().OnReq3103(_friend.friendID);
		}

		public override void OnExit()
		{
			base.OnExit();
			friendController = null;
			_friend = null;
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Idle);
		}

		private void InitUI()
		{
			UIFriendItem.friend = _friend;
			PlayerNameFactory.OnReqProtePlayerName(_friend.friendID);
		}

		public void Update()
		{
			if (_refreshTime - Time.realtimeSinceStartup < 0f)
			{
				_refreshTime = Time.realtimeSinceStartup + REFRESH_FRIEND_STATUS_TIME;
				Singleton<FriendController>.Ref().OnReq3103(_friend.friendID);
			}
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("FriendController.RefreshPwdFriendEvent", OnRefreshFriendStatusEvent);
		}

		private void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.FriendGroupMatching), true);
		}

		public void OnClickBattle()
		{
			int pwd = _pwd;
			int friendID = _friend.friendID;
			string name = _friend.name;
			OnClose();
			Singleton<TeamLineupController>.Ref().ShowSelectBattleTypeDialog(delegate(int type, int id, string str)
			{
				Singleton<FriendController>.Ref().ShowFriendSendFightDialog(id, str);
				Singleton<FriendController>.Ref().OnReq3102(id, pwd);
			}, false, friendID, name, true, false);
		}

		public void OnClickCancel()
		{
			Singleton<FriendController>.Ref().OnReq3101(2, _pwd);
			OnClose();
		}

		private void OnRefreshFriendStatusEvent(params object[] param)
		{
			if (param == null)
			{
				return;
			}
			FriendModel.Friend newFriend = param[0] as FriendModel.Friend;
			if (_friend != null && newFriend.friendID == _friend.friendID)
			{
				friend = newFriend;
			}
		}
	}
}

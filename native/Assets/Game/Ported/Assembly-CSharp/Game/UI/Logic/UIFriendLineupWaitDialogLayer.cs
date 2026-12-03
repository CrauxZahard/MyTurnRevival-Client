// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendLineupWaitDialogLayer). All methods ported, incl. the lambda
// <OnEnter>b__12_0 (Find predicate) and the <ShowTimer>d__17 coroutine.
using System;
using System.Collections;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendLineupWaitDialogLayer : BaseDialogLayer
	{
		public Text ContentTxt;

		public Text LeftTimeTxt;

		public Button RefuseButton;

		public const string FriendIDKey = "friend";

		public const string FriendName = "friendName";

		public const string OnRefusedFightingActionKey = "OnRefusedFightingAction";

		public const string OnCanceledFightingActionKey = "OnCanceledFightingAction";

		private FriendController _friendController;

		private int _friendID;

		public int _leftTime = 30;

		private Action<int> _onRefusedFightingAction;

		private Action<int> _onCanceledFightingAction;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			_friendID = extras.GetInt("friend");
			string name = extras.GetString("friendName");
			_onRefusedFightingAction = (Action<int>)extras.GetObject("OnRefusedFightingAction");
			_onCanceledFightingAction = (Action<int>)extras.GetObject("OnCanceledFightingAction");
			_friendController = Singleton<FriendController>.Ref();
			StopCoroutine("ShowTimer");
			StartCoroutine(ShowTimer());
			if (string.IsNullOrEmpty(name))
			{
				FriendModel.Friend friend = Singleton<FriendModel>.Ref()._friends.Find(f => f.friendID == _friendController.enemyId);
				if (friend != null)
				{
					name = friend.name;
				}
			}
			ContentTxt.text = string.Format(LanguageMgr.LanguageUI("friend_89"), name);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.WaitBattle);
		}

		public override void OnExit()
		{
			base.OnExit();
			_onRefusedFightingAction = null;
			_onCanceledFightingAction = null;
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("FriendController.FriendFightEvent", OnFriendFightEvent);
		}

		private void OnFriendFightEvent(object[] param)
		{
			if (param == null || param.Length < 1)
			{
				return;
			}
			switch ((FriendModel.EnumFriendFight)param[1])
			{
			case FriendModel.EnumFriendFight.MatchEnd:
				SetRefuseButtonActive(false);
				break;
			case FriendModel.EnumFriendFight.Cancel:
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_49"));
				break;
			default:
				return;
			}
			LayerManager.CloseLayer();
		}

		public void OnClickRefuse()
		{
			_onRefusedFightingAction?.Invoke(_friendID);
			LayerManager.CloseLayer();
		}

		private IEnumerator ShowTimer()
		{
			while (true)
			{
				SetTime(_leftTime);
				_leftTime--;
				if (_leftTime < 0)
				{
					break;
				}
				yield return Constant.WaitSec1;
			}
			CancelSendFight("");
		}

		private void SetTime(int time)
		{
			LeftTimeTxt.text = time.ToString();
		}

		private void CancelSendFight(string msg = "")
		{
			ToastManage.MakeUIText(msg);
			_onCanceledFightingAction?.Invoke(_friendID);
			LayerManager.CloseLayer();
		}

		private void SetRefuseButtonActive(bool active)
		{
			if (RefuseButton != null && RefuseButton.gameObject.activeSelf != active)
			{
				RefuseButton.gameObject.SetActive(active);
			}
		}
	}
}

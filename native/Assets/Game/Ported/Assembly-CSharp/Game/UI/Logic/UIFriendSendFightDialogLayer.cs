// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendSendFightDialogLayer incl. <ShowTimer>d__17 as an iterator).
// All methods ported (incl. ctor field initializers). OnFriendFightEvent's switch follows the jump table at 0x26effa0.
// Note: as in the original, StopCoroutine("ShowTimer") (by name) does not stop the coroutine started with
// StartCoroutine(ShowTimer()); it keeps running until the layer object is disabled/destroyed.
using System.Collections;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendSendFightDialogLayer : BaseDialogLayer
	{
		public Button BtnCancel;

		public Text TextMsg;

		public Text TextTime;

		public const string FriendIDKey = "friendID";

		public const string FriendNameKey = "friendName";

		private int _leftTime = 30;

		private int _friendID;

		private string _friendName = string.Empty;

		private FriendController _friendController;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			_friendID = extras.GetInt("friendID");
			_friendName = extras.GetString("friendName");
			_friendController = Singleton<FriendController>.Ref();
			FullUI();
			StopCoroutine("ShowTimer");
			StartCoroutine(ShowTimer());
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.WaitBattle);
			Singleton<FriendModel>.Ref().LastFightTime = (int)TimeTools.CreateCurTime();
		}

		public override void OnExit()
		{
			base.OnExit();
			StopCoroutine("ShowTimer");
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("FriendController.FriendFightEvent", OnFriendFightEvent);
		}

		private void OnFriendFightEvent(object[] param)
		{
			if (param == null || param.Length < 2)
			{
				return;
			}
			FriendModel.EnumFriendFight enumFriendFight = (FriendModel.EnumFriendFight)param[1];
			FriendModel.Friend friend = param[2] as FriendModel.Friend;
			switch (enumFriendFight)
			{
			case FriendModel.EnumFriendFight.Refuse:
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_49"));
				if (_friendController.chooseBattleType == 14 || _friendController.chooseBattleType == 17 || _friendController.chooseBattleType == 12 || _friendController.chooseBattleType == 13)
				{
					_friendController.GoBackFriendMatching();
				}
				LayerManager.CloseLayerJustName(new Intent(LayerType.FriendSendFightDialogLayer), true);
				break;
			case FriendModel.EnumFriendFight.Fight:
				ToastManage.MakeUIText(string.Format(LanguageMgr.LanguageUI("friend_54"), friend.name));
				LayerManager.CloseLayer();
				break;
			case FriendModel.EnumFriendFight.NoFriend:
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_55"));
				break;
			case FriendModel.EnumFriendFight.MatchEnd:
				LayerManager.CloseLayer();
				break;
			}
		}

		private void FullUI()
		{
			TextMsg.text = string.Format(LanguageMgr.LanguageUI("friend_17"), _friendName);
		}

		public void OnClickCancel()
		{
			CancelSendFight(LanguageMgr.LanguageUI("friend_50"));
		}

		private void CancelSendFight(string msg = "")
		{
			ToastManage.MakeUIText(msg);
			_friendController.OnReq1911(_friendID, 2);
			LayerManager.CloseLayer();
		}

		private void SetTime(int time)
		{
			TextTime.text = string.Format(LanguageMgr.LanguageUI("friend_18"), time);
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
	}
}

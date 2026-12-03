// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendSendPwdWaitDialogLayer incl. <ShowTimer>d__18 as an iterator).
// All methods ported (incl. ctor field initializers).
// Note: as in the original, StopCoroutine("ShowTimer") (by name) does not stop the coroutine started with
// StartCoroutine(ShowTimer()); it keeps running until the layer object is disabled/destroyed.
using System.Collections;
using Game.Controller;
using Game.Manager;
using Game.UI.UIMgr;
using Tools;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendSendPwdWaitDialogLayer : BaseDialogLayer
	{
		public Button BtnCancel;

		public Text TextMsg;

		public Text TextTime;

		public const string FriendPwdKey = "friendPwd";

		public const string StopTime = "stopTime";

		private int _leftTime = 180;

		private int _pwd;

		private string _friendName = string.Empty;

		private FriendController _friendController;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			_pwd = extras.GetInt("friendPwd");
			_friendController = Singleton<FriendController>.Ref();
			_leftTime = extras.GetInt("stopTime") - (int)Singleton<TimeTools>.Ref().GetServerTime();
			FullUI();
			StopCoroutine("ShowTimer");
			StartCoroutine(ShowTimer());
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.SearchMatching);
		}

		public override void OnResume()
		{
			base.OnResume();
			NeedCloseLayer();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.SearchMatching);
		}

		public override void OnExit()
		{
			base.OnExit();
			StopCoroutine("ShowTimer");
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Idle);
		}

		private void FullUI()
		{
			TextMsg.text = string.Format(LanguageMgr.LanguageUI("UI_Friend_Pwd_Waiting"), _pwd);
		}

		public void OnClickCopy()
		{
			UniClipboard.SetText(_pwd.ToString());
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_104"));
		}

		public void OnClickCancel()
		{
			CancelSendFight(false, "");
		}

		private void CancelSendFight(bool isTimer = false, string msg = "")
		{
			if (isTimer && LayerManager.ExistsLayerByName(new Intent(LayerType.FriendReceiveFightDialogLayer)))
			{
				return;
			}
			ToastManage.MakeUIText(msg);
			Singleton<FriendController>.Ref().OnReq3101(2, _pwd);
			LayerManager.CloseLayer();
		}

		private void NeedCloseLayer()
		{
			if (_leftTime <= 0)
			{
				LayerManager.CloseLayerJustName(new Intent(LayerType.FriendGroupPasswordWaiting), true);
				Singleton<FriendController>.Ref().ShowFriendPassWordMatch();
			}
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
			CancelSendFight(true, LanguageMgr.LanguageUI("friend_107"));
		}
	}
}

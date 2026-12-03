// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendReceiveFightDialogLayer). All methods ported (incl. ctor
// field initializers). GetBattleName's switch follows the jump table at 0x26eff64 (chooseBattleType 3..17).
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendReceiveFightDialogLayer : BaseDialogLayer
	{
		public Button BtnAccept;

		public Button BtnRefuse;

		public Text TextMsg;

		public RectTransform AvatarTrans;

		public Text NickNameTxt;

		public const string FriendIDKey = "friendID";

		public const string FriendNameKey = "friendName";

		public const string FriendAvatorKey = "avatarId";

		private int _friendID;

		private string _friendName = string.Empty;

		private string _avatarID = string.Empty;

		private FriendController _friendController;

		private PlayerAvatar _playerAvatar;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			_friendID = extras.GetInt("friendID");
			_friendName = extras.GetString("friendName");
			_avatarID = extras.GetString("avatarId");
			_friendController = Singleton<FriendController>.Ref();
			FullUI();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.BeingInvited);
		}

		public override void OnExit()
		{
			base.OnExit();
			DoRecycle();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Idle);
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("FriendController.FriendFightEvent", OnFriendFightEvent);
		}

		private void CreateAvatar(int avatarID, int avatarFrameID)
		{
			_playerAvatar = AvatarTrans.GetComponentInChildren<PlayerAvatar>();
			if (_playerAvatar == null)
			{
				_playerAvatar = UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", AvatarTrans);
			}
			_playerAvatar.Init(avatarID, avatarFrameID);
		}

		private void DoRecycle()
		{
			if (_playerAvatar != null)
			{
				_playerAvatar.DoRecycle();
				_playerAvatar = null;
			}
		}

		private void OnFriendFightEvent(object[] param)
		{
			if (param != null && param.Length >= 1 && (FriendModel.EnumFriendFight)param[1] == FriendModel.EnumFriendFight.Cancel)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_42"));
				LayerManager.CloseLayer();
			}
		}

		private void FullUI()
		{
			int avatarID = 0;
			int avatarFrameID = 0;
			TextMsg.text = string.Format(LanguageMgr.LanguageUI("friend_109"), GetBattleName());
			CollectingModel.ParseAvatar(_avatarID, ref avatarID, ref avatarFrameID);
			if (avatarID != 0)
			{
				CreateAvatar(avatarID, avatarFrameID);
				NickNameTxt.text = _friendName;
			}
		}

		private string GetBattleName()
		{
			string result = string.Empty;
			switch (Singleton<FriendController>.Ref().chooseBattleType)
			{
			case 3:
				return LanguageMgr.LanguageUI("common_battleType_vs_standard");
			case 10:
				return LanguageMgr.LanguageUI("common_battleType_vs_standard_unlimited");
			case 11:
				return LanguageMgr.LanguageUI("common_battleType_vs_arena");
			case 12:
				return LanguageMgr.LanguageUI("common_battleType_psw_vs_fair");
			case 13:
				return LanguageMgr.LanguageUI("common_battleType_psw_vs_unlimited");
			case 14:
				return LanguageMgr.LanguageUI("common_battleType_psw_vs_arena");
			case 15:
				return LanguageMgr.LanguageUI("UI_CommonActivity_Tip11");
			case 16:
				return LanguageMgr.LanguageUI("common_battleType_vs_arena2");
			case 17:
				return LanguageMgr.LanguageUI("common_battleType_psw_vs_arena2");
			default:
				return result;
			}
		}

		public void OnClickAccept()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.FriendGroupPasswordWaiting), true);
			_friendController.OnReq1912(_friendID, 1);
		}

		public void OnClickRefuse()
		{
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_44"));
			_friendController.OnReq1912(_friendID, 2);
			LayerManager.CloseLayer();
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupReplyMoment incl. <OnSubmit>b__32_0 as a lambda). All
// methods ported (incl. ctor field initializers).
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendGroupReplyMoment : UIFriendGroupMomentBase
	{
		public Text Title;

		public Transform AvatarTrans;

		public Text NickNameTxt;

		public Text ContentTxt;

		[Header("PlayerName")]
		public Transform PlayerNameRoot;

		public const string TweetIdKey = "TweetId";

		public const string AtIdKey = "AtId";

		public const string PublisherIdKey = "PublisherId";

		public const string AvatarKey = "Avatar";

		public const string NickNameKey = "NickName";

		public const string ContentKey = "Content";

		public const string TweetTypeKey = "TweetType";

		public const string CircleTypeKey = "CircleType";

		private string _tweetId = string.Empty;

		private int _publisherId;

		private int _atId;

		private string _avatar = string.Empty;

		private int _avatarID;

		private int _avatarFrameID;

		private string _nickName = string.Empty;

		private string _content = string.Empty;

		private TweetType _tweetType;

		private MomentModel.CircleType _circleType;

		private PlayerAvatar _playerAvatar;

		private PlayerNameBase _playerNameBase;

		public override void OnEnter(Intent intent)
		{
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_tweetId = extras.GetString("TweetId");
				_publisherId = extras.GetInt("PublisherId");
				_atId = extras.GetInt("AtId");
				_avatar = extras.GetString("Avatar");
				CollectingModel.ParseAvatar(_avatar, ref _avatarID, ref _avatarFrameID);
				_nickName = extras.GetString("NickName");
				_content = extras.GetString("Content");
				_tweetType = (TweetType)extras.GetInt("TweetType");
				_circleType = (MomentModel.CircleType)extras.GetInt("CircleType");
			}
			base.OnEnter(intent);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.ReplyAMoment);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			OnReleasePlayerName();
		}

		public override void OnExit()
		{
			base.OnExit();
			DoRecycle();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Moments);
		}

		protected override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.FriendGroupReplyMomentLayer));
		}

		protected override void InitUI()
		{
			Title.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_FriendGroup_Reply_Moment_Prefab_5"), _nickName);
			CreateAvatar(_avatarID, _avatarFrameID);
			CreatePlayerName();
			ContentTxt.text = _content;
			SetSubmitButtonEnabled(false);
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

		public override void OnSubmit()
		{
			Singleton<FriendController>.Ref().OnReq1932(_tweetId, _publisherId, _atId, _atId > 0 ? _nickName : string.Empty, Content, _tweetType, _nickName, _circleType, delegate
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn002.ToString(), null, false, true);
				OnClose();
			});
		}

		private void CreatePlayerName()
		{
			PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, _nickName, _atId, 24, "#4F250F");
		}

		private void OnReleasePlayerName()
		{
			PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
			_playerNameBase = null;
		}
	}
}

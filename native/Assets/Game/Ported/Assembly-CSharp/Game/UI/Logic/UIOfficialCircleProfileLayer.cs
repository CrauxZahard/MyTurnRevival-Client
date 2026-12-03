// Ported from the 2.1 arm64 build (Game.UI.Logic.UIOfficialCircleProfileLayer). All methods ported.
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIOfficialCircleProfileLayer : BaseDialogLayer
	{
		public const string OfficialIDProfileKey = "OfficialIDProfile";

		public Text Name;

		public Transform AvatarTrans;

		public Text Description;

		protected PlayerAvatar _playerAvatar;

		private MomentModel.OfficicalTweetModel.OfficialIDProfile _officialIDProfile;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_officialIDProfile = extras.GetObject<MomentModel.OfficicalTweetModel.OfficialIDProfile>(OfficialIDProfileKey);
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_playerAvatar != null)
			{
				_playerAvatar.DoRecycle();
				_playerAvatar = null;
			}
		}

		private void InitUI()
		{
			if (_officialIDProfile != null)
			{
				Name.text = _officialIDProfile.Name;
				Description.text = _officialIDProfile.Description;
				CreateAvatar(_officialIDProfile.Avatar, AvatarTrans);
			}
		}

		private void CreateAvatar(string avatar, Transform parent)
		{
			int avatarID = 0;
			int avatarFrameID = 0;
			_playerAvatar = parent.GetComponentInChildren<PlayerAvatar>();
			if (_playerAvatar == null)
			{
				_playerAvatar = UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", parent);
			}
			CollectingModel.ParseAvatar(avatar, ref avatarID, ref avatarFrameID);
			_playerAvatar.Init(avatarID, avatarFrameID);
		}

		public void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_OfficialCircle_Profile));
		}
	}
}

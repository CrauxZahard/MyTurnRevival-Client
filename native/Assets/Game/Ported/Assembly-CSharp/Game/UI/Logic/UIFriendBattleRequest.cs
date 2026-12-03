// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendBattleRequest). All methods ported.
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendBattleRequest : BaseDialogLayer
	{
		public UIFriendItem friendItem;

		public Toggle ToggleCheckBox;

		private FriendModel.Friend _friend;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			int friendID = intent.GetExtras().GetInt("friendID");
			Singleton<FriendController>.Ref().OnReq1901(friendID);
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("FriendController.SearchFriendEvent", OnSearchFriendEvent);
		}

		private void OnSearchFriendEvent(object[] param)
		{
			int friendMaxNumber = 0;
			_friend = param[0] as FriendModel.Friend;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("friendMaxNumber").value, out friendMaxNumber);
			if (_friend.friendCount < friendMaxNumber)
			{
				friendItem.InteractionType = UIFriendItem.InteractionTypes.Profile;
				friendItem.friend = _friend;
				PlayerNameFactory.OnReqProtePlayerName(_friend.friendID);
			}
			else
			{
				OnCloseLayer();
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
			friendItem.InteractionType = UIFriendItem.InteractionTypes.Profile;
		}

		public void OnClickSend()
		{
			Singleton<FriendController>.Ref().OnReq1902(_friend.friendID, 2);
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_40"));
			OnCloseLayer();
		}

		public void OnCloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.FriendBattleRequest));
		}

		public void OnClickCheckBox()
		{
			bool isOn = ToggleCheckBox.isOn;
			PlayerPrefs.SetInt(string.Format("{0}_{1}", "BattleResultRequestFriendKey", Singleton<PlayerModel>.Ref().AccountInfo.userId), isOn ? 1 : 0);
		}
	}
}

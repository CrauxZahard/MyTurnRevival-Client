// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendSearch). All methods ported.
using System.Globalization;
using Game.Controller;
using Game.Manager;
using Tools;
using Game.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_Friend_Search_Prefab")]
	public class UIFriendSearch : UIView<UIFriendSearch>
	{
		public InputField IDInputField;

		public Transform FriendItemTrans;

		public GameObject AddObj;

		private const string FRIEND_ITEM = "UI_Lobby_Friend_Item";

		private UIFriendItem _friendItem;

		private FriendModel.Friend _friend;

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_friendItem = null;
			_friend = null;
		}

		public override void OnLeave()
		{
			base.OnLeave();
			Reset();
		}

		private void Reset()
		{
			_friend = null;
			IDInputField.text = "";
			SetFriendItemActive(false);
		}

		private int CheckID(string id)
		{
			int result = -1;
			if (string.IsNullOrEmpty(id))
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_65"));
				return -1;
			}
			int.TryParse(id, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
			if (result == Singleton<PlayerModel>.Ref().AccountInfo.userId)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_66"));
				return -1;
			}
			return result;
		}

		private void SetFriendItemActive(bool active)
		{
			if (FriendItemTrans != null && FriendItemTrans.gameObject.activeSelf != active)
			{
				FriendItemTrans.gameObject.SetActive(active);
			}
			if (AddObj != null && AddObj.activeSelf != active)
			{
				AddObj.SetActive(active);
			}
		}

		public void OnSearchClicked()
		{
			int id = CheckID(IDInputField.text);
			if (id >= 1)
			{
				Singleton<FriendController>.Ref().OnReq1901(id);
			}
		}

		public void OnAddClicked()
		{
			if (_friend != null)
			{
				Singleton<FriendController>.Ref().OnReq1902(_friend.friendID, 2);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_40"));
				Reset();
			}
		}

		public void OnCloseClicked()
		{
			Reset();
			gameObject.SetActive(false);
		}

		[EventMethod("FriendController.SearchFriendEvent")]
		private void OnSearch(object[] param)
		{
			if (param == null)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_63"));
				return;
			}
			SetFriendItemActive(true);
			_friend = param[0] as FriendModel.Friend;
			if (_friendItem == null)
			{
				_friendItem = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(FRIEND_ITEM), FriendItemTrans, false).GetComponent<UIFriendItem>();
				_friendItem.InteractionType = UIFriendItem.InteractionTypes.Profile;
			}
			_friendItem.friend = new FriendModel.Friend(_friend);
			PlayerNameFactory.OnReqProtePlayerName(_friend.friendID);
		}
	}
}

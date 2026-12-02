// Ported from the 2.1 arm64 build (Game.UI.Logic.UISocialSearch). All methods ported.
using Tools;
using System.Globalization;
using Game.Controller;
using Game.Manager;
using Game.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_Social_Search_Prefab")]
	public class UISocialSearch : UIView<UISocialSearch>
	{
		public InputField IDInputField;

		public Transform SocialItemTrans;

		public GameObject FollowObj;

		private const string SOCIAL_ITEM = "UI_Lobby_Social_Item";

		private UISocialItem _socialItem;

		private SocialModel.Social _social;

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_socialItem = null;
			_social = null;
		}

		public override void OnLeave()
		{
			base.OnLeave();
			Reset();
		}

		private void Reset()
		{
			_social = null;
			IDInputField.text = "";
			SetSocialItemActive(false);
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

		private void SetSocialItemActive(bool active)
		{
			if (SocialItemTrans != null && SocialItemTrans.gameObject.activeSelf != active)
			{
				SocialItemTrans.gameObject.SetActive(active);
			}
			if (FollowObj != null && FollowObj.activeSelf != active)
			{
				FollowObj.SetActive(active);
			}
		}

		public void OnSearchClicked()
		{
			int num = CheckID(IDInputField.text);
			if (num >= 1)
			{
				Singleton<FriendController>.Ref().OnReq1901(num, null);
			}
		}

		public void OnFollowClicked()
		{
			if (_social != null)
			{
				Singleton<FriendController>.Ref().OnReq1902(_social.UserID, 2, null);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_116"));
				Reset();
			}
		}

		public void OnCloseClicked()
		{
			Reset();
			gameObject.SetActive(false);
		}

		[EventMethod("FriendController.SearchSocialEvent")]
		private void OnSearchSocialEvent(object[] param)
		{
			if (param == null)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_63"));
				return;
			}
			SetSocialItemActive(true);
			_social = param[0] as SocialModel.Social;
			if (_socialItem == null)
			{
				_socialItem = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("UI_Lobby_Social_Item"), SocialItemTrans, false).GetComponent<UISocialItem>();
				_socialItem.InteractionType = UISocialItem.InteractionTypes.Profile;
			}
			_socialItem.social = new SocialModel.Social(_social);
			PlayerNameFactory.OnReqProtePlayerName(_social.UserID);
		}
	}
}

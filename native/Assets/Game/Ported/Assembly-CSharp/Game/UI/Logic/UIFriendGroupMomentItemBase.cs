// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupMomentItemBase incl. <>c__DisplayClass27_0). All methods ported.
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UIFriendGroupMomentItemBase : LoopListViewItem, IUIFriendGroupMomentItem
	{
		public Transform AvatarTrans;

		public Text NickNameTxt;

		public Text TimeTxt;

		public GameObject DeleteObj;

		public Transform PlayerNameRoot;

		protected PlayerAvatar _playerAvatar;

		protected PlayerNameBase _playerNameBase;

		protected bool _partialUpdates;

		public MomentModel.CircleType CircleType;

		private MomentModel.MomentBaseModel _moment;

		public virtual MomentModel.MomentBaseModel Moment
		{
			get
			{
				return _moment;
			}
			set
			{
				_moment = value;
				Reset();
				InitUI();
			}
		}

		protected virtual void Awake()
		{
			UITools.ReceiveMessage("FriendController.UpdateMomentEvent", OnUpdateMomentEvent);
		}

		protected virtual void OnDestroy()
		{
			UITools.RemoveMessage("FriendController.UpdateMomentEvent", OnUpdateMomentEvent);
			OnReleasePlayerName();
			DoRecycle();
		}

		public virtual void InitUI()
		{
			if (Moment != null && !_partialUpdates)
			{
				CreateAvatar(Moment.Avatar, Moment.PublisherId, AvatarTrans, ref _playerAvatar);
				CreatePlayerName();
				SetPostTimeTxt(Moment.Time);
				SetDelete(true);
				UIUpdateOnce();
			}
		}

		public virtual void UIUpdateOnce()
		{
		}

		public abstract string GetDeleteTips();

		public abstract void OnRequestDeleteMoment(Action callback);

		public virtual void Reset()
		{
			if (!_partialUpdates)
			{
				ResetOnce();
			}
		}

		public virtual void ResetOnce()
		{
			NickNameTxt.text = string.Empty;
			TimeTxt.text = string.Empty;
			DoRecycle();
		}

		public virtual void DoRecycle()
		{
			DoRecycleAvatar(ref _playerAvatar);
		}

		protected virtual bool IsInteractionForbbidden()
		{
			return false;
		}

		protected void ForceRebuildLayoutImmediate()
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(base.transform.GetComponent<RectTransform>());
		}

		public virtual void SetDelete(bool enabled = true)
		{
			DeleteObj.SetActive(enabled && Moment.PublisherId == Singleton<PlayerModel>.Ref().AccountInfo.userId);
		}

		protected virtual void OnDeleteSuccess()
		{
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_FriendGroup_Moments_Prefab_28"));
		}

		protected void SetPostTimeTxt(long time)
		{
			if (TimeTxt != null)
			{
				TimeTools.SetTimeText(TimeTxt, time);
			}
		}

		protected void CreateAvatar(string avatar, int userId, Transform parent, ref PlayerAvatar playerAvatar)
		{
			playerAvatar = parent.GetComponentInChildren<PlayerAvatar>();
			if (playerAvatar == null)
			{
				playerAvatar = UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", parent);
				playerAvatar.SetClickAction(delegate
				{
					OnAvatarClicked(userId);
				});
			}
			int avatarID = 0;
			int avatarFrameID = 0;
			CollectingModel.ParseAvatar(avatar, ref avatarID, ref avatarFrameID);
			playerAvatar.Init(avatarID, avatarFrameID);
		}

		protected virtual void OnAvatarClicked(int userId)
		{
			if (!IsInteractionForbbidden() && Singleton<PlayerModel>.Ref().AccountInfo.userId != userId)
			{
				Singleton<FriendController>.Ref().OnReq1901(userId);
			}
		}

		protected void DoRecycleAvatar(ref PlayerAvatar playerAvatar)
		{
			if (playerAvatar != null)
			{
				playerAvatar.DoRecycle();
				playerAvatar = null;
			}
		}

		protected void DoRecyclePlayerName(ref PlayerName playerName)
		{
			if (playerName != null)
			{
				playerName.DoRecycle();
				playerName = null;
			}
		}

		protected void SetNickName(int id, string defaultNickName)
		{
			NickNameTxt.text = GetNickNameById(id, defaultNickName);
		}

		public static string GetNickNameById(int id, string defaultNickName)
		{
			FriendModel.Friend friend = Singleton<FriendModel>.Ref().FindById(id);
			if (friend != null)
			{
				return friend.name;
			}
			return defaultNickName;
		}

		public static bool GetAttentionById(int id)
		{
			FriendModel.Friend friend = Singleton<FriendModel>.Ref().FindById(id);
			if (friend != null)
			{
				return friend.attention;
			}
			return false;
		}

		public static void ShowMomentReplyLayer(string tweetId, int publisherId, string avatar, string nickName, string content, TweetType tweetType, MomentModel.CircleType circleType, int atId = 0)
		{
			Intent intent = new Intent(LayerType.FriendGroupReplyMomentLayer);
			intent.SetAction(162);
			Bundle bundle = new Bundle();
			bundle.PutString("TweetId", tweetId);
			bundle.PutInt("PublisherId", publisherId);
			bundle.PutInt("AtId", atId);
			bundle.PutString("Avatar", avatar);
			bundle.PutString("NickName", nickName);
			bundle.PutString("Content", content);
			bundle.PutInt("TweetType", (int)tweetType);
			bundle.PutInt("CircleType", (int)circleType);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void OnDeleteClicked()
		{
			if (!IsInteractionForbbidden())
			{
				UITools.ShowConfirm(LanguageMgr.LanguageUI("system_1"), GetDeleteTips(), LanguageMgr.LanguageUI("system_11"), delegate
				{
					OnRequestDeleteMoment(OnDeleteSuccess);
				}, null, null, "");
			}
		}

		protected virtual void OnUpdateMomentEvent(params object[] param)
		{
			if (param != null && param.Length >= 1 && param[0] is MomentModel.MomentBaseModel momentBaseModel && Moment != null && Moment.TweetId.Equals(momentBaseModel.TweetId))
			{
				_partialUpdates = true;
				Moment = momentBaseModel;
				_partialUpdates = false;
			}
		}

		protected virtual void CreatePlayerName()
		{
			if (Moment != null)
			{
				PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, Moment.NickName, Moment.PublisherId, 22, "#421B0A");
			}
		}

		public void OnReleasePlayerName()
		{
			PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
			_playerNameBase = null;
		}
	}
}

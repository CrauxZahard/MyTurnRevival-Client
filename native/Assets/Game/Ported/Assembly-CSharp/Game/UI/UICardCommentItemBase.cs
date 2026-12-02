// Ported from the 2.1 arm64 build (Game.UI.UICardCommentItemBase incl. <>c__DisplayClass18_0). All methods ported.
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.Logic;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
	public abstract class UICardCommentItemBase : MonoBehaviour
	{
		public Transform AvatarTrans;

		public Text NickNameTxt;

		public Text TimeTxt;

		public Text ContentTxt;

		public Button LikeButton;

		public Image LikeIcon;

		public Text LikeNumTxt;

		public GameObject LikeEffectObj;

		public Transform PlayerNameRoot;

		private PlayerNameBase _playerNameBase;

		protected PlayerAvatar _playerAvatar;

		protected int _cardId;

		protected CardCommentModel.CardCommentItem _comment;

		public void Init(int cardId, CardCommentModel.CardCommentItem comment)
		{
			_cardId = cardId;
			_comment = comment;
			Reset();
			InitUI();
		}

		protected virtual void Awake()
		{
			UITools.ReceiveMessage("CardController.CardCommentLikesChanged", OnCardCommentLikesChanged);
		}

		protected virtual void OnDestroy()
		{
			UITools.RemoveMessage("CardController.CardCommentLikesChanged", OnCardCommentLikesChanged);
			DoRecycle();
			OnReleasePlayerName();
		}

		protected abstract void SetContentTxt(string content);

		protected virtual void InitUI()
		{
			if (_comment != null)
			{
				CreateAvatar(_comment.AvatarID, _comment.AvatarFrameID, _comment.CommentId, AvatarTrans);
				CreatePlayerName();
				SetTimeText(TimeTxt, _comment.PublishTime, LanguageMgr.LanguageUI("UI_Lobby_InfoContent_Prefab_14"));
				SetContentTxt(_comment.Comment);
				SetLikeButtonState(!_comment.IsLike);
				SetLikeNumTxt(_comment.Likes);
			}
		}

		private void CreateAvatar(int avatarID, int avatarFrameID, int userId, Transform parent)
		{
			_playerAvatar = parent.GetComponentInChildren<PlayerAvatar>();
			if (_playerAvatar == null)
			{
				_playerAvatar = UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", parent);
				_playerAvatar.SetClickAction(delegate
				{
					OnAvatarClicked(userId);
				});
			}
			_playerAvatar.Init(avatarID, avatarFrameID);
		}

		private void OnAvatarClicked(int userId)
		{
			if (Singleton<PlayerModel>.Ref().AccountInfo.userId != userId)
			{
				Singleton<FriendController>.Ref().OnReq1901(userId);
			}
		}

		private void SetLikeButtonState(bool enabled = true)
		{
			if (LikeButton == null || !(LikeIcon != null))
			{
				return;
			}
			// the 2018 SpriteState: offset 0 = m_HighlightedSprite, 0x10 = m_DisabledSprite
			LikeIcon.sprite = enabled ? LikeButton.spriteState.highlightedSprite : LikeButton.spriteState.disabledSprite;
		}

		private void SetLikeNumTxt(int num)
		{
			if (LikeNumTxt != null)
			{
				LikeNumTxt.text = num.ToString();
			}
		}

		private void SetLikeEffect(bool active)
		{
			if (LikeEffectObj != null)
			{
				LikeEffectObj.SetActive(active);
			}
			if (active)
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.ItemGet.ToString(), null, false, true);
			}
		}

		protected virtual void Reset()
		{
			NickNameTxt.text = string.Empty;
			TimeTxt.text = string.Empty;
			ContentTxt.text = string.Empty;
			LikeNumTxt.text = "0";
			SetLikeEffect(false);
			DoRecycle();
		}

		protected virtual void DoRecycle()
		{
			if (_playerAvatar != null)
			{
				_playerAvatar.DoRecycle();
				_playerAvatar = null;
			}
		}

		protected static void SetTimeText(Text txt, long time, string format)
		{
			long serverTime = Singleton<TimeTools>.Ref().GetServerTime();
			DateTime postTime = TimeTools.ConvertToDateTime(time);
			TimeSpan span = TimeTools.ConvertToDateTime((int)serverTime) - postTime;
			int days = span.Days;
			int hours = span.Hours;
			int minutes = span.Minutes;
			string text;
			if (days >= 365)
			{
				text = string.Format(LanguageMgr.LanguageUI("common_time_format_a-few-years-ago"), (days + 364) / 365);
			}
			else if (days >= 30)
			{
				text = string.Format(LanguageMgr.LanguageUI("common_time_format_a-few-months-ago"), (days + 29) / 30);
			}
			else if (days >= 1)
			{
				text = string.Format(LanguageMgr.LanguageUI("common_time_format_a-few-days-ago"), days);
			}
			else if (hours >= 1)
			{
				text = string.Format(LanguageMgr.LanguageUI("common_time_format_a-few-hours-ago"), hours);
			}
			else if (minutes >= 1)
			{
				text = string.Format(LanguageMgr.LanguageUI("common_time_format_a-few-minutes-ago"), minutes);
			}
			else
			{
				text = string.Format(LanguageMgr.LanguageUI("common_time_format_just-now"), Array.Empty<object>());
			}
			if (!string.IsNullOrEmpty(format))
			{
				text = string.Format(format, text);
			}
			txt.text = text;
		}

		public void OnLikeButtonClicked()
		{
			if (_comment != null)
			{
				Singleton<CardController>.Ref().OnReq4004(_cardId, _comment.CommentId, !_comment.IsLike);
			}
		}

		private void OnCardCommentLikesChanged(params object[] param)
		{
			if (param == null || param.Length < 4)
			{
				return;
			}
			int cardId = (int)param[0];
			int commentId = (int)param[1];
			bool operation = (bool)param[2];
			int likes = (int)param[3];
			if (_cardId == cardId && _comment != null && _comment.CommentId == commentId)
			{
				_comment.IsLike = operation;
				_comment.Likes = likes;
				SetLikeButtonState(!operation);
				SetLikeNumTxt(likes);
				SetLikeEffect(operation);
			}
		}

		private void CreatePlayerName()
		{
			if (_comment != null)
			{
				PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, _comment.NickName, _comment.CommentId, 18, "#754727");
			}
		}

		private void OnReleasePlayerName()
		{
			PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
			_playerNameBase = null;
		}
	}
}

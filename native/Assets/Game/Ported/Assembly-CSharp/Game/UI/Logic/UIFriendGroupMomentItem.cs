// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupMomentItem incl. <>c, <>c__DisplayClass22_0). All methods ported.
using System;
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendGroupMomentItem : UIFriendGroupMomentItemBase
	{
		public Text ContentTxt;

		public GameObject MoreOrLessObj;

		public Text MoreOrLessTxt;

		public GameObject CommentsObj;

		public GameObject MoreCommentsObj;

		public Button LikeButton;

		public Image LikeIcon;

		public Text LikeNumTxt;

		public GameObject LikeEffectObj;

		protected const int MAX_LINES = 3;

		private const int Min_Comments = 5;

		private int _briefTxtLength;

		private int _totalLines = 1;

		private bool _more = true;

		private bool _moreComments;

		protected virtual int Max_Lines
		{
			get
			{
				return 3;
			}
		}

		private bool HasMoreComments
		{
			get
			{
				int num = ((Moment != null && Moment.Replys != null) ? Moment.Replys.Count : 0);
				int num2 = ((CommentsObj != null) ? (CommentsObj.transform.childCount - 1) : 0);
				return num2 < num;
			}
		}

		protected override void Awake()
		{
			UITools.ReceiveMessage("FriendController.AddMomentReplyEvent", OnAddMomentReplyEvent);
			UITools.ReceiveMessage("FriendController.RemoveMomentReplyEvent", OnRemoveMomentReplyEvent);
			UITools.ReceiveMessage("FriendController.GiveALikeSucceedEvent", OnGiveALikeSucceedEvent);
			base.Awake();
		}

		protected override void OnDestroy()
		{
			UITools.RemoveMessage("FriendController.AddMomentReplyEvent", OnAddMomentReplyEvent);
			UITools.RemoveMessage("FriendController.RemoveMomentReplyEvent", OnRemoveMomentReplyEvent);
			UITools.RemoveMessage("FriendController.GiveALikeSucceedEvent", OnGiveALikeSucceedEvent);
			base.OnDestroy();
		}

		public override void InitUI()
		{
			base.InitUI();
			if (Moment != null)
			{
				SetLikeButtonState(!Moment.IsLike);
				SetLikeNumTxt(Moment.LikeNum);
				if (!_partialUpdates || _moreComments)
				{
					_moreComments = false;
					int startIndex;
					int endIndex;
					bool hasMoreComments = TryGetNextCommentIndex(out startIndex, out endIndex);
					RefreshCommentList(Moment.Replys, hasMoreComments, startIndex, endIndex, Moment.TweetId, Moment.PublisherId, Moment.Type);
					ForceRebuildLayoutImmediate();
				}
			}
		}

		public override void UIUpdateOnce()
		{
			if (Moment != null)
			{
				string content = ((MomentModel.TweetModel)Moment).Content;
				CalculateContentLayout(content);
				SetContentTxt(content);
				SetMoreOrLess(_totalLines > Max_Lines);
				SetMoreOrLessTxt(_more);
			}
		}

		public override void Reset()
		{
			base.Reset();
			if (!_partialUpdates)
			{
				Array.ForEach(CommentsObj.GetComponentsInChildren<UIFriendGroupMomentReplyItem>(), delegate(UIFriendGroupMomentReplyItem item)
				{
					item.DoRecycle();
				});
			}
		}

		public override void ResetOnce()
		{
			base.ResetOnce();
			_briefTxtLength = 0;
			_totalLines = 1;
			_more = true;
			_moreComments = false;
			ContentTxt.text = string.Empty;
			LikeNumTxt.text = "0";
			SetLikeEffect(false);
		}

		public override string GetDeleteTips()
		{
			return LanguageMgr.LanguageUI("UI_Lobby_FriendGroup_Moments_Prefab_24");
		}

		public override void OnRequestDeleteMoment(Action callback)
		{
			Singleton<FriendController>.Ref().OnReq1936(Moment.TweetId, (int)Moment.Type, CircleType, delegate
			{
				if (callback != null)
				{
					callback();
				}
			});
		}

		protected override void OnUpdateMomentEvent(params object[] param)
		{
			base.OnUpdateMomentEvent(param);
			if (base.ParentListView != null)
			{
				base.ParentListView.OnItemSizeChanged(base.ItemIndex);
			}
		}

		private void CalculateContentLayout(string content)
		{
			if (string.IsNullOrEmpty(content))
			{
				return;
			}
			TextGenerationSettings generationSettings = ContentTxt.GetGenerationSettings(ContentTxt.rectTransform.rect.size);
			generationSettings.generationExtents = new Vector2(generationSettings.generationExtents.x, Screen.height);
			TextGenerator textGenerator = new TextGenerator();
			textGenerator.Populate(content, generationSettings);
			_totalLines = textGenerator.lineCount;
			if (_totalLines > Max_Lines)
			{
				int startCharIdx = textGenerator.lines[Max_Lines].startCharIdx;
				_briefTxtLength = ((content[startCharIdx - 1] == '\n') ? (startCharIdx - 1) : startCharIdx);
			}
			else
			{
				_briefTxtLength = content.Length;
			}
		}

		private void SetContentTxt(string content, bool all = false)
		{
			if (!string.IsNullOrEmpty(content))
			{
				ContentTxt.text = (all ? content : content.Substring(0, _briefTxtLength));
			}
		}

		private void SetMoreOrLess(bool show = true)
		{
			MoreOrLessObj.SetActive(show);
		}

		private void SetMoreOrLessTxt(bool more)
		{
			MoreOrLessTxt.text = LanguageMgr.LanguageUI(more ? "UI_Lobby_FriendGroup_Moments_Prefab_1" : "UI_Lobby_FriendGroup_Moments_Prefab_2");
		}

		private void SetLikeButtonState(bool enabled = true)
		{
			if (!(LikeButton == null) && LikeIcon != null)
			{
				// The 2018 SpriteState reads here are highlightedSprite (offset 0) and disabledSprite (offset 0x10).
				LikeIcon.sprite = (enabled ? LikeButton.spriteState.highlightedSprite : LikeButton.spriteState.disabledSprite);
			}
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
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.ItemGet.ToString());
			}
		}

		private void SetMoreComments(bool more)
		{
			if (MoreCommentsObj != null)
			{
				MoreCommentsObj.SetActive(more);
				MoreCommentsObj.transform.SetAsLastSibling();
			}
		}

		private void RefreshCommentList(List<MomentModel.Reply> replys, bool hasMoreComments, int startIndex, int endIndex, string tweetId, int publisherId, TweetType tweetType)
		{
			if (replys != null)
			{
				CommentsObj.SetActive(replys.Count > 0);
				if (replys.Count >= 1)
				{
					int num = Mathf.Min(replys.Count, endIndex);
					for (int i = startIndex; i < num; i++)
					{
						CreateCommentItem(replys[i], tweetId, publisherId, tweetType, CircleType, CommentsObj.transform);
					}
				}
			}
			else
			{
				CommentsObj.SetActive(false);
			}
			SetMoreComments(hasMoreComments);
			UITools.ForceRebuildLayoutImmediate(CommentsObj.GetComponent<RectTransform>());
		}

		private bool TryGetNextCommentIndex(out int startIndex, out int endIndex)
		{
			int num = ((Moment != null && Moment.Replys != null) ? Moment.Replys.Count : 0);
			int num2 = ((CommentsObj != null) ? (CommentsObj.transform.childCount - 1) : 0);
			int num3 = ((num2 >= 30) ? 50 : ((num2 < 5) ? 5 : 25));
			startIndex = num2;
			endIndex = num3 + num2;
			return endIndex < num;
		}

		private UIFriendGroupMomentReplyItem GetReplyItem(int index)
		{
			if (CommentsObj == null)
			{
				return null;
			}
			if (CommentsObj.transform.childCount <= index)
			{
				return null;
			}
			Transform child = CommentsObj.transform.GetChild(index);
			if ((object)child == null)
			{
				return null;
			}
			return child.GetComponent<UIFriendGroupMomentReplyItem>();
		}

		public static UIFriendGroupMomentReplyItem CreateCommentItem(MomentModel.Reply reply, string tweetId, int publisherId, TweetType tweetType, MomentModel.CircleType circleType, Transform parent)
		{
			UIFriendGroupMomentReplyItem uIFriendGroupMomentReplyItem = UxShareManager.CreateShareUI<UIFriendGroupMomentReplyItem>("MomentReplyItem", parent);
			if (uIFriendGroupMomentReplyItem != null)
			{
				uIFriendGroupMomentReplyItem.Reply = reply;
				uIFriendGroupMomentReplyItem.TweetId = tweetId;
				uIFriendGroupMomentReplyItem.PublisherId = publisherId;
				uIFriendGroupMomentReplyItem.TweetType = tweetType;
				uIFriendGroupMomentReplyItem.CircleType = circleType;
			}
			return uIFriendGroupMomentReplyItem;
		}

		public void OnMoreOrLessClicked()
		{
			string content = ((Moment != null) ? ((MomentModel.TweetModel)Moment).Content : string.Empty);
			SetContentTxt(content, _more);
			_more = !_more;
			SetMoreOrLessTxt(_more);
			ForceRebuildLayoutImmediate();
			base.ParentListView.OnItemSizeChanged(base.ItemIndex);
		}

		public void OnMoreReplyClicked()
		{
			if (Moment != null)
			{
				int startIndex;
				int endIndex;
				bool hasMoreComments = TryGetNextCommentIndex(out startIndex, out endIndex);
				RefreshCommentList(Moment.Replys, hasMoreComments, startIndex, endIndex, Moment.TweetId, Moment.PublisherId, Moment.Type);
				ForceRebuildLayoutImmediate();
				base.ParentListView.OnItemSizeChanged(base.ItemIndex);
			}
		}

		public void OnCommentClicked()
		{
			if (!IsInteractionForbbidden())
			{
				UIFriendGroupMomentItemBase.ShowMomentReplyLayer(Moment.TweetId, Moment.PublisherId, Moment.Avatar, UIFriendGroupMomentItemBase.GetNickNameById(Moment.PublisherId, Moment.NickName), ((MomentModel.TweetModel)Moment).Content, Moment.Type, CircleType);
			}
		}

		public void OnLikeButtonClicked()
		{
			if (Moment != null && !Moment.IsLike)
			{
				Singleton<FriendController>.Ref().OnReq1939(Moment.PublisherId, Moment.TweetId, Moment.Type, CircleType);
			}
		}

		private void OnAddMomentReplyEvent(params object[] param)
		{
			if (param != null && param.Length != 0 && Moment != null)
			{
				string text = param[0] as string;
				if (!string.IsNullOrEmpty(text) && text.Equals(Moment.TweetId))
				{
					_moreComments = !HasMoreComments;
				}
			}
		}

		private void OnRemoveMomentReplyEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || Moment == null)
			{
				return;
			}
			string text = param[0] as string;
			if (string.IsNullOrEmpty(text) || !text.Equals(Moment.TweetId))
			{
				return;
			}
			string text2 = param[1] as string;
			int num = (int)param[2];
			UIFriendGroupMomentReplyItem uIFriendGroupMomentReplyItem = ((num != -1) ? GetReplyItem(num) : null);
			if (uIFriendGroupMomentReplyItem != null && uIFriendGroupMomentReplyItem.Reply != null && uIFriendGroupMomentReplyItem.Reply.ReplyId == text2)
			{
				uIFriendGroupMomentReplyItem.DoRecycle();
				if (CommentsObj != null)
				{
					CommentsObj.SetActive(Moment.Replys != null && Moment.Replys.Count > 0);
				}
				ForceRebuildLayoutImmediate();
				base.ParentListView.OnItemSizeChanged(base.ItemIndex);
			}
		}

		private void OnGiveALikeSucceedEvent(params object[] param)
		{
			if (param != null && param.Length != 0 && Moment != null)
			{
				string text = ((param.Length != 0) ? (param[0] as string) : string.Empty);
				if (!string.IsNullOrEmpty(text) && text.Equals(Moment.TweetId))
				{
					SetLikeEffect(true);
				}
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Model.CardCommentModel). All methods ported (incl. ctor field initializers).
using System.Collections.Generic;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Model
{
	public class CardCommentModel : BaseModel
	{
		public class CardCommentItem
		{
			public int CommentId;

			public string NickName;

			public int Star;

			public string Comment;

			public int PublishTime;

			public int EditTime;

			public int Likes;

			public bool IsLike;

			public int AvatarID;

			public int AvatarFrameID;

			private string _avatar;

			private string Avatar
			{
				get
				{
					return _avatar;
				}
				set
				{
					_avatar = value;
					CollectingModel.ParseAvatar(value, ref AvatarID, ref AvatarFrameID);
				}
			}

			public CardCommentItem(CardComment cardComment)
			{
				CommentId = cardComment.CommentId;
				NickName = cardComment.Name;
				Avatar = cardComment.Avatar;
				Star = cardComment.Star;
				Comment = cardComment.Comment;
				PublishTime = cardComment.PublishTime;
				EditTime = cardComment.EditTime;
				Likes = cardComment.Likes;
				IsLike = cardComment.IsLike;
			}

			public CardCommentItem(CardCommentItem other)
			{
				if (other != null)
				{
					CommentId = other.CommentId;
					NickName = other.NickName;
					Avatar = other.Avatar;
					Star = other.Star;
					Comment = other.Comment;
					PublishTime = other.PublishTime;
					EditTime = other.EditTime;
					Likes = other.Likes;
					IsLike = other.IsLike;
				}
			}
		}

		public class CardCommentTypeList
		{
			public int CardId;

			public CardCommentType SearchType;

			public int PageIndex = -1;

			public int Count;

			public List<CardCommentItem> CommentList = new List<CardCommentItem>();
		}

		private CardCommentTypeList _commentTypeList = new CardCommentTypeList();

		private Dictionary<int, CardCommentItem> _myCommentDic = new Dictionary<int, CardCommentItem>();

		public int PageIndex;

		public int Count
		{
			get
			{
				if (_commentTypeList == null)
				{
					return 0;
				}
				return _commentTypeList.CommentList.Count;
			}
		}

		public int Total
		{
			get
			{
				if (_commentTypeList == null)
				{
					return 0;
				}
				return _commentTypeList.Count;
			}
		}

		public bool HasMoreData
		{
			get
			{
				if (_commentTypeList == null || _commentTypeList.CommentList == null)
				{
					return false;
				}
				return _commentTypeList.CommentList.Count < _commentTypeList.Count;
			}
		}

		public CardCommentItem Get(int index)
		{
			if (_commentTypeList == null || _commentTypeList.CommentList == null)
			{
				return null;
			}
			if (_commentTypeList.CommentList.Count <= index)
			{
				return null;
			}
			return _commentTypeList.CommentList[index];
		}

		public int GetCommonListIndex(int userId)
		{
			if (_commentTypeList == null || _commentTypeList.CommentList == null)
			{
				return -1;
			}
			return _commentTypeList.CommentList.FindIndex((CardCommentItem c) => c.CommentId == userId);
		}

		public void Insert(CardCommentItem commentItem, int index = 0)
		{
			if (commentItem == null || index < 0 || _commentTypeList == null || _commentTypeList.CommentList == null)
			{
				return;
			}
			if (_commentTypeList.CommentList.Count >= index)
			{
				_commentTypeList.CommentList.Insert(index, commentItem);
			}
		}

		public int Remove(int cardId, int commentId)
		{
			int index;
			if (_commentTypeList == null || _commentTypeList.CommentList == null)
			{
				index = -1;
			}
			else
			{
				index = _commentTypeList.CommentList.FindIndex((CardCommentItem c) => c.CommentId == commentId);
				if (index != -1)
				{
					_commentTypeList.CommentList.RemoveAt(index);
				}
			}
			if (_myCommentDic.ContainsKey(cardId))
			{
				_myCommentDic.Remove(cardId);
			}
			return index;
		}

		public CardCommentItem MyComment(int cardId)
		{
			CardCommentItem value = null;
			if (_myCommentDic == null)
			{
				return null;
			}
			if (_myCommentDic.TryGetValue(cardId, out value))
			{
				return value;
			}
			return null;
		}

		public void Clear()
		{
			_commentTypeList.PageIndex = -1;
			_commentTypeList.CommentList.Clear();
			_myCommentDic.Clear();
			PageIndex = -1;
		}

		public void Parse(int cardId, CardCommentType searchType, int pageIndex, int count, RepeatedField<CardComment> comments)
		{
			if (_commentTypeList.CardId != cardId || _commentTypeList.SearchType != searchType)
			{
				_commentTypeList.CommentList.Clear();
				_commentTypeList.CardId = cardId;
				_commentTypeList.SearchType = searchType;
				_commentTypeList.PageIndex = -1;
				PageIndex = -1;
			}
			PageIndex = pageIndex;
			_commentTypeList.Count = count;
			if (comments != null && _commentTypeList.PageIndex < pageIndex)
			{
				_commentTypeList.PageIndex = pageIndex;
				comments.ForEach(delegate(CardComment comment)
				{
					_commentTypeList.CommentList.Add(Parse(comment));
				});
			}
			if (_commentTypeList.CommentList.Count > 0)
			{
				return;
			}
			CardCommentItem myComment = MyComment(cardId);
			if (myComment == null)
			{
				return;
			}
			if (searchType == CardCommentType.CurMonth && !Singleton<TimeTools>.Ref().IsCurMonth(myComment.PublishTime))
			{
				return;
			}
			_commentTypeList.CommentList.Add(myComment);
		}

		public CardCommentItem ParseMyComment(int cardId, CardComment comment)
		{
			CardCommentItem item = Parse(comment);
			if (item != null)
			{
				if (_myCommentDic.ContainsKey(cardId))
				{
					_myCommentDic[cardId] = item;
				}
				else
				{
					_myCommentDic.Add(cardId, item);
				}
			}
			return item;
		}

		private static CardCommentItem Parse(CardComment comment)
		{
			if (comment == null || comment.CommentId < 1)
			{
				return null;
			}
			return new CardCommentItem(comment);
		}

		public int GiveALike(int cardId, int commentId, bool operation)
		{
			CardCommentItem value = null;
			int likes = 0;
			if (_commentTypeList.CardId == cardId)
			{
				int index = _commentTypeList.CommentList.FindIndex((CardCommentItem c) => c.CommentId == commentId);
				if (index != -1)
				{
					int old = _commentTypeList.CommentList[index].Likes;
					likes = operation ? (old + 1) : System.Math.Max(0, old - 1);
					_commentTypeList.CommentList[index].Likes = likes;
					_commentTypeList.CommentList[index].IsLike = operation;
				}
			}
			if (_myCommentDic.TryGetValue(cardId, out value) && value != null && value.CommentId == commentId)
			{
				int old2 = value.Likes;
				likes = operation ? (old2 + 1) : System.Math.Max(0, old2 - 1);
				_myCommentDic[cardId].Likes = likes;
				_myCommentDic[cardId].IsLike = operation;
			}
			return likes;
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Model.SocialModel incl. Social, Socials and all closures). All methods ported.
using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Model
{
	public class SocialModel : BaseModel
	{
		public enum SocialType
		{
			Followers = 0,
			Fans = 1,
			Challengers = 2,
			Visitors = 3,
			Count = 4
		}

		public enum RelationshipState
		{
			None = 0,
			Fans = 1,
			Concerned = 2,
			Followed = 3
		}

		public enum RelationshipOp
		{
			Follow = 0,
			Unfollow = 1
		}

		public class Social
		{
			public int UserID;

			public string NickName;

			public string Sign;

			public RelationshipState RelationshipState;

			public Constant.EnumGameModelType Status;

			public int OfflineTime;

			public bool ActiveState;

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

			public Social(Friend f)
			{
				if (f != null)
				{
					UserID = f.FriendID;
					NickName = f.Name;
					Sign = f.Sign;
					RelationshipState = (RelationshipState)f.FollowStat;
					Status = (Constant.EnumGameModelType)f.Status;
					Avatar = f.AvatarID;
					OfflineTime = f.OfflineTime;
					ActiveState = f.ActiveState > 0;
				}
			}

			public Social(Social other)
			{
				if (other != null)
				{
					UserID = other.UserID;
					NickName = other.NickName;
					Sign = other.Sign;
					RelationshipState = other.RelationshipState;
					Status = other.Status;
					Avatar = other._avatar;
					OfflineTime = other.OfflineTime;
					ActiveState = other.ActiveState;
				}
			}

			public void SetNickName(string nickName)
			{
				NickName = nickName;
			}

			public void SetAvatar(string avatar)
			{
				if (!string.IsNullOrEmpty(avatar))
				{
					Avatar = avatar;
				}
			}

			public void SetState(int status)
			{
				Status = (Constant.EnumGameModelType)status;
			}

			public bool ChangeRelationship(RelationshipOp relationshipOp, bool positive)
			{
				switch (relationshipOp)
				{
				case RelationshipOp.Follow:
					if (RelationshipState == RelationshipState.None)
					{
						RelationshipState = positive ? RelationshipState.Fans : RelationshipState.Followed;
						return true;
					}
					if (positive)
					{
						if (RelationshipState == RelationshipState.Followed)
						{
							RelationshipState = RelationshipState.Concerned;
							return true;
						}
					}
					else if (RelationshipState == RelationshipState.Fans)
					{
						RelationshipState = RelationshipState.Concerned;
						return true;
					}
					break;
				case RelationshipOp.Unfollow:
					if (RelationshipState == RelationshipState.Concerned)
					{
						RelationshipState = positive ? RelationshipState.Followed : RelationshipState.Fans;
						return true;
					}
					if (positive)
					{
						if (RelationshipState == RelationshipState.Fans)
						{
							RelationshipState = RelationshipState.None;
							return true;
						}
					}
					else if (RelationshipState == RelationshipState.Followed)
					{
						RelationshipState = RelationshipState.None;
						return true;
					}
					break;
				}
				return false;
			}
		}

		public class Socials
		{
			public int PageIndex;

			public int InsertedMsgNum;

			public int DeletedMsgNum;

			public int NewMsgNum;

			private readonly List<Social> _socialList = new List<Social>();

			private int total;

			public int Total
			{
				get
				{
					return InsertedMsgNum + total - DeletedMsgNum;
				}
				set
				{
					total = value;
				}
			}

			public int Count
			{
				get
				{
					if (_socialList == null)
					{
						return 0;
					}
					return _socialList.Count;
				}
			}

			public Social Get(int index)
			{
				if (index >= 0 && Count > index)
				{
					return _socialList[index];
				}
				return null;
			}

			public Social GetById(int userId)
			{
				return _socialList.Find((Social s) => s != null && s.UserID == userId);
			}

			public int FindIndex(int userId)
			{
				return _socialList.FindIndex((Social s) => s != null && s.UserID == userId);
			}

			public void Set(int pageIndex, int total)
			{
				PageIndex = pageIndex;
				this.total = total;
			}

			public Social Insert(Friend f)
			{
				Social social = Parse(f);
				if (social != null)
				{
					_socialList.Insert(0, social);
					InsertedMsgNum++;
				}
				return social;
			}

			public Social Add(Friend f)
			{
				Social social = Parse(f);
				if (social != null)
				{
					_socialList.Add(social);
				}
				return social;
			}

			public void Add(RepeatedField<Friend> socials)
			{
				if (socials.Count < 1)
				{
					return;
				}
				foreach (Friend f in socials)
				{
					Social social = Parse(f);
					if (social != null)
					{
						_socialList.Add(social);
					}
				}
			}

			public void Remove(int userId)
			{
				if (Count < 1)
				{
					return;
				}
				for (int i = 0; i < Count; i++)
				{
					if (_socialList[i].UserID == userId)
					{
						_socialList.RemoveAt(i);
						DeletedMsgNum++;
						break;
					}
				}
			}

			public Social Update(Friend f)
			{
				Social social = Parse(f);
				if (social != null)
				{
					int num = FindIndex(social.UserID);
					if (num != -1)
					{
						_socialList[num] = social;
					}
				}
				return social;
			}

			public void SetNickName(int userId, string nickName)
			{
				Social byId = GetById(userId);
				if (byId != null)
				{
					byId.SetNickName(nickName);
				}
			}

			public void SetAvatar(int userId, string avatar)
			{
				Social byId = GetById(userId);
				if (byId != null)
				{
					byId.SetAvatar(avatar);
				}
			}

			public void SetState(int userId, int status)
			{
				Social byId = GetById(userId);
				if (byId != null)
				{
					byId.SetState(status);
				}
			}

			public bool ChangeRelationship(Friend f, RelationshipOp relationshipOp, bool positive)
			{
				if (f != null)
				{
					Social byId = GetById(f.FriendID);
					if (byId != null)
					{
						return byId.ChangeRelationship(relationshipOp, positive);
					}
				}
				return false;
			}

			public void Parse(RepeatedField<Friend> socials)
			{
				_socialList.Clear();
				InsertedMsgNum = 0;
				DeletedMsgNum = 0;
				NewMsgNum = 0;
				Add(socials);
			}

			public static Social Parse(Friend f)
			{
				if (f == null)
				{
					return null;
				}
				return new Social(f);
			}

			public void Clear()
			{
				PageIndex = 0;
				InsertedMsgNum = 0;
				DeletedMsgNum = 0;
				total = 0;
				_socialList.Clear();
			}
		}

		private Socials[] _socialsArr;

		public SocialModel()
		{
			_socialsArr = new Socials[4];
			for (int i = 0; i < 4; i++)
			{
				_socialsArr[i] = new Socials();
			}
		}

		public Socials Get(SocialType type)
		{
			return _socialsArr[(int)type];
		}

		public void Set(int pageIndex, int total, SocialType type)
		{
			Socials socials = Get(type);
			if (socials != null)
			{
				socials.Set(pageIndex, total);
			}
		}

		public Social Insert(Friend f, SocialType type)
		{
			Socials socials = Get(type);
			if (socials != null)
			{
				return socials.Insert(f);
			}
			return null;
		}

		public Social Add(Friend f, SocialType type)
		{
			Socials socials = Get(type);
			if (socials != null)
			{
				return socials.Add(f);
			}
			return null;
		}

		public void Add(RepeatedField<Friend> fs, SocialType type)
		{
			Socials socials = Get(type);
			if (socials != null)
			{
				socials.Add(fs);
			}
		}

		public void Remove(Friend f, SocialType type)
		{
			if (f != null)
			{
				Remove(f.FriendID, type);
			}
		}

		public void Remove(int userId, SocialType type)
		{
			Socials socials = Get(type);
			if (socials != null)
			{
				socials.Remove(userId);
			}
		}

		public void Update(RepeatedField<Friend> fs)
		{
			fs.ForEach(delegate(Friend f)
			{
				Array.ForEach(_socialsArr, delegate(Socials s)
				{
					s.Update(f);
				});
			});
		}

		public Social Update(Friend f)
		{
			Array.ForEach(_socialsArr, delegate(Socials s)
			{
				s.Update(f);
			});
			return Socials.Parse(f);
		}

		public Social Update(Friend f, SocialType type)
		{
			Socials socials = Get(type);
			if (socials != null)
			{
				return socials.Update(f);
			}
			return null;
		}

		public void SetContent(int userId, int type, string content)
		{
			switch (type)
			{
			case 1:
				Array.ForEach(_socialsArr, delegate(Socials s)
				{
					s.SetNickName(userId, content);
				});
				break;
			case 2:
				Array.ForEach(_socialsArr, delegate(Socials s)
				{
					s.SetAvatar(userId, content);
				});
				break;
			}
		}

		public void SetState(int userId, int status)
		{
			Array.ForEach(_socialsArr, delegate(Socials s)
			{
				s.SetState(userId, status);
			});
		}

		public bool ChangeRelationship(Friend f, RelationshipOp relationshipOp, bool positive)
		{
			// 2.1 indexes the first list with the bool itself (Followers when false, Fans when true).
			bool flag = Get((SocialType)(positive ? 1 : 0)).ChangeRelationship(f, relationshipOp, positive);
			bool flag2 = Get(SocialType.Challengers).ChangeRelationship(f, relationshipOp, positive);
			bool flag3 = Get(SocialType.Visitors).ChangeRelationship(f, relationshipOp, positive);
			return flag | flag2 | flag3;
		}

		public int AddNewMsg(SocialType type)
		{
			Socials socials = Get(type);
			if (socials != null)
			{
				return ++socials.NewMsgNum;
			}
			return 0;
		}

		public void Parse(RepeatedField<Friend> fs, SocialType type)
		{
			Socials socials = Get(type);
			if (socials != null)
			{
				socials.Parse(fs);
			}
		}

		public int GetRedPointNum()
		{
			return Array.Exists(_socialsArr, (Socials s) => s != null && s.NewMsgNum > 0) ? 1 : 0;
		}

		public void Clear()
		{
			Array.ForEach(_socialsArr, delegate(Socials s)
			{
				s.Clear();
				s.NewMsgNum = 0;
			});
		}
	}
}

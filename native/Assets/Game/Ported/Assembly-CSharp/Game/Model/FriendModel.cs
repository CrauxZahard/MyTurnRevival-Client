// Ported from the 2.1 arm64 build (Game.Model.FriendModel incl. Friend, FriendOptriendOpt and all closures). All methods ported.
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Controller;
using Game.Manager;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Model
{
	public class FriendModel : BaseModel
	{
		[Serializable]
		public enum EnumReceiveAward
		{
			None = -99,
			Receive = 0,
			UnReceive = 1
		}

		[Serializable]
		public enum EnumSendAward
		{
			None = -99,
			Unsent = 0,
			Sent = 1
		}

		[Serializable]
		public enum EnumFriendType
		{
			Friend = 1,
			Recent = 2,
			Apply = 3,
			Search = 4
		}

		[Serializable]
		public enum EnumOpt
		{
			Add = 1,
			Remove = 2,
			Update = 3
		}

		[Serializable]
		public enum EnumFriendMode
		{
			Moment = 0,
			Friend = 1
		}

		[Serializable]
		public enum EnumFriendFight
		{
			Revice = 1,
			Cancel = 2,
			Accept = 3,
			Refuse = 4,
			Fight = 5,
			NoFriend = 6,
			ChooseStart = 7,
			ChooseEnd = 8,
			MatchEnd = 9
		}

		[Serializable]
		public class FriendOptriendOpt
		{
			public EnumFriendType ty;

			public EnumOpt opt;

			public Friend friend;
		}

		[Serializable]
		public class Friend
		{
			public EnumFriendType fty;

			public int friendID;

			public string name = string.Empty;

			public string sign;

			public int lv;

			public int arenaRank;

			public string arenaRankIcon;

			public int score;

			public int playerID;

			public int friendCount;

			public bool attention;

			public bool activeState;

			public Constant.EnumGameModelType status;

			public int offlineTime;

			public int applyFriendTime;

			public int addFriendTime;

			public int fightTime;

			public int stars;

			public int avatarID;

			public int avatarFrameID;

			public int sortValue;

			public string namePinYin;

			private string _avatar;

			public string avatar
			{
				get
				{
					return _avatar;
				}
				set
				{
					_avatar = value;
					CollectingModel.ParseAvatar(value, ref avatarID, ref avatarFrameID);
				}
			}

			public void makeSortValue()
			{
				switch (fty)
				{
				case EnumFriendType.Apply:
					sortValue = 100;
					break;
				case EnumFriendType.Recent:
					sortValue = 400;
					break;
				case EnumFriendType.Friend:
					if (status != Constant.EnumGameModelType.Offline)
					{
						sortValue = 300;
					}
					else
					{
						sortValue = (status == Constant.EnumGameModelType.Offline) ? 600 : 700;
					}
					break;
				default:
					sortValue = 700;
					break;
				}
				if (attention)
				{
					if (status != Constant.EnumGameModelType.Offline)
					{
						sortValue = 200;
					}
					else if (status == Constant.EnumGameModelType.Offline)
					{
						sortValue = 500;
					}
				}
			}

			public Friend()
			{
			}

			public Friend(Friend friend)
			{
				if (friend != null)
				{
					fty = friend.fty;
					friendID = friend.friendID;
					name = friend.name;
					sign = friend.sign;
					lv = friend.lv;
					arenaRank = friend.arenaRank;
					arenaRankIcon = friend.arenaRankIcon;
					score = friend.score;
					playerID = friend.playerID;
					friendCount = friend.friendCount;
					attention = friend.attention;
					status = friend.status;
					offlineTime = friend.offlineTime;
					applyFriendTime = friend.applyFriendTime;
					addFriendTime = friend.addFriendTime;
					fightTime = friend.fightTime;
					stars = friend.stars;
					sortValue = friend.sortValue;
					namePinYin = friend.namePinYin;
					avatar = friend._avatar;
					activeState = friend.activeState;
				}
			}
		}

		public int MaxFriendNum;

		public int MaxFriendReceiveGold;

		public int LastFightTime;

		public int FightTimeCD = 30;

		public List<Friend> _friends = new List<Friend>();

		public const string BattleResultRequestFriendKey = "BattleResultRequestFriendKey";

		public int Count
		{
			get
			{
				if (_friends == null)
				{
					return 0;
				}
				return _friends.Count;
			}
		}

		public Friend Get(EnumFriendType fty, int id)
		{
			// fty is not used in 2.1.
			return _friends.Find((Friend f) => f.friendID == id);
		}

		public List<Friend> FindByTy(EnumFriendType fty)
		{
			return _friends.FindAll((Friend f) => f.fty == fty);
		}

		public Friend FindById(int id)
		{
			return _friends.Find((Friend f) => f.friendID == id);
		}

		public Friend Find(EnumFriendType fty, int id)
		{
			return _friends.Find((Friend f) => f.fty == fty && f.friendID == id);
		}

		public int GetOnlineFriendNum()
		{
			List<Friend> list = FindByTy(EnumFriendType.Friend);
			if (list == null)
			{
				return 0;
			}
			List<Friend> list2 = list.FindAll((Friend f) => f.status > Constant.EnumGameModelType.Offline);
			if (list2 == null)
			{
				return 0;
			}
			return list2.Count;
		}

		public int GetAllFriendNum()
		{
			List<Friend> list = FindByTy(EnumFriendType.Friend);
			if (list == null)
			{
				return 0;
			}
			return list.Count;
		}

		public void AppendOne(EnumFriendType fty, Friend friend)
		{
			friend.fty = fty;
			_friends.Add(friend);
			RemoveRepeated();
			Sort();
		}

		public void AppendList(EnumFriendType fty, List<Friend> friends)
		{
			friends.ForEach(delegate(Friend f)
			{
				f.fty = fty;
			});
			_friends.AddRange(friends);
			RemoveRepeated();
		}

		private void RemoveRepeated()
		{
			List<int> appList = _friends.FindAll((Friend f) => f.fty == EnumFriendType.Apply).Select((Friend a) => a.friendID).ToList();
			List<int> list = _friends.FindAll((Friend f) => f.fty == EnumFriendType.Recent).Select((Friend a) => a.friendID).ToList();
			List<int> appHasList = list.FindAll((int a) => appList.Contains(a));
			_friends.RemoveAll((Friend f) => appHasList.Contains(f.friendID) && f.fty == EnumFriendType.Recent);
		}

		public int Remove(EnumFriendType fty, int id)
		{
			return _friends.RemoveAll((Friend f) => f.fty == fty && f.friendID == id);
		}

		public int RemoveById(int id)
		{
			return _friends.RemoveAll((Friend f) => f.friendID == id);
		}

		public Friend UpdateFriend(Friend friend)
		{
			Friend friend2 = Utility.Filter(_friends, (Friend f) => f.friendID == friend.friendID, new Friend());
			friend2.friendID = friend.friendID;
			friend2.lv = friend.lv;
			if (!string.Equals(friend2.name, friend.name))
			{
				friend2.namePinYin = PinyinTools.GetFirstPinyin(friend.name);
			}
			friend2.name = friend.name;
			friend2.sign = friend.sign;
			friend2.status = friend.status;
			friend2.offlineTime = friend.offlineTime;
			friend2.avatar = friend.avatar;
			if (friend.arenaRank != -99)
			{
				friend2.arenaRank = friend.arenaRank;
			}
			friend2.stars = friend.stars;
			friend2.attention = friend.attention;
			friend2.activeState = friend.activeState;
			RemoveRepeated();
			Sort();
			return friend2;
		}

		public void Sort()
		{
			_friends.ForEach(delegate(Friend a)
			{
				a.makeSortValue();
			});
			_friends.Sort(delegate(Friend x, Friend y)
			{
				int num = x.sortValue.CompareTo(y.sortValue) * 2;
				int num2 = (x.fty != EnumFriendType.Friend || x.status != Constant.EnumGameModelType.Offline) ? x.namePinYin.CompareTo(y.namePinYin) : (-x.offlineTime.CompareTo(y.offlineTime));
				return num2 + num;
			});
		}

		public void InitAddFriend(RepeatedField<Protocol.Friend> friends, RepeatedField<Protocol.Friend> recentOpponents, RepeatedField<Protocol.Friend> applyFriends)
		{
			_friends.Clear();
			MaxFriendNum = int.Parse(LoadConfigMgr.GetGlobalConfig("friendMaxNumber").value);
			MaxFriendReceiveGold = int.Parse(LoadConfigMgr.GetGlobalConfig("friendMaxReceiveGold").value);
			AppendList(EnumFriendType.Friend, ParseFriends(friends));
			AppendList(EnumFriendType.Recent, ParseFriends(recentOpponents));
			AppendList(EnumFriendType.Apply, ParseFriends(applyFriends));
			Sort();
		}

		public Friend ParseFriend(Protocol.Friend friend)
		{
			Friend friend2 = new Friend();
			friend2.friendID = friend.FriendID;
			friend2.avatar = friend.AvatarID;
			friend2.name = friend.Name;
			friend2.namePinYin = PinyinTools.GetFirstPinyin(friend.Name);
			friend2.lv = friend.Lv;
			friend2.sign = friend.Sign;
			friend2.offlineTime = friend.OfflineTime;
			friend2.applyFriendTime = friend.ApplyFriendTime;
			friend2.addFriendTime = friend.AddFriendTime;
			friend2.fightTime = friend.FightTime;
			friend2.status = (Constant.EnumGameModelType)friend.Status;
			friend2.arenaRank = friend.ArenaRank;
			friend2.stars = friend.Stars;
			friend2.score = friend.Score;
			friend2.attention = friend.Attention;
			friend2.friendCount = friend.FriendCount;
			friend2.activeState = friend.ActiveState > 0;
			return friend2;
		}

		public List<Friend> ParseFriends(RepeatedField<Protocol.Friend> friends)
		{
			if (friends == null)
			{
				return null;
			}
			List<Friend> list = new List<Friend>();
			foreach (Protocol.Friend friend in friends)
			{
				list.Add(ParseFriend(friend));
			}
			return list;
		}

		public int GetRedPointNum()
		{
			return _friends.Exists((Friend f) => f.fty == EnumFriendType.Apply) ? 1 : 0;
		}

		public string GetBattleName()
		{
			string result = string.Empty;
			switch (Singleton<FriendController>.Ref().chooseBattleType)
			{
			case 3:
				return string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_vs_standard"));
			case 10:
				return string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_vs_standard_unlimited"));
			case 11:
				return string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_vs_arena"));
			case 12:
				return string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_psw_vs_fair"));
			case 13:
				// The 2.1 literal starts with an invisible U+2063 (kept as is).
				return string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("\u2063common_battleType_psw_vs_unlimited"));
			case 14:
				return string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_psw_vs_arena"));
			case 15:
				return LanguageMgr.LanguageUI("UI_CommonActivity_Tip11");
			case 16:
				return string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_vs_arena2"));
			case 17:
				return string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_psw_vs_arena2"));
			default:
				return result;
			}
		}
	}
}

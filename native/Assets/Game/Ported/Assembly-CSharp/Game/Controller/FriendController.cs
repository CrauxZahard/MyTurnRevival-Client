// Ported from the 2.1 arm64 build (Game.Controller.FriendController incl. <>c, <>c__DisplayClass148_0, 149_0, 190_0).
// All methods ported. Revival: none needed (the SDK calls it makes go to SDKManager/SDKFeiyu, which are already no-ops).
using System;
using System.IO;
using Game.Manager;
using Game.Model;
using Game.SDK;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class FriendController
	{
		public int enemyId;

		public int chooseItemIdx;

		public int chooseBattleType = 1;

		public int choosePwd;

		public FriendModel.Friend choosePwdFrind;

		public FriendModel _friendModel;

		private PBNetMgr _pBNetMgr;

		public const string RefreshFriendOnlineEvent = "FriendController.RefreshFriendOnlineEvent";

		public const string RefreshFriendEvent = "FriendController.RefreshFriendEvent";

		public static readonly string RefreshFriendItemEvent = "FriendController.RefreshFriendItemEvent";

		public const string SearchFriendEvent = "FriendController.SearchFriendEvent";

		public const string AddFriendEvent = "FriendController.AddFriendEvent";

		public const string FriendRedPointRefreshEvent = "FriendController.FriendRedPointRefreshEvent";

		public const string RedPointRefreshEvent = "FriendController.RedPointRefreshEvent";

		public const string RefreshPwdFriendEvent = "FriendController.RefreshPwdFriendEvent";

		public const string FriendFightEvent = "FriendController.FriendFightEvent";

		public const string RefreshMomentListEvent = "FriendController.RefreshMomentListEvent";

		public const string LoadMoreMomentsEvent = "FriendController.LoadMoreMomentsEvent";

		public const string RemoveMomentEvent = "FriendController.RemoveMomentEvent";

		public const string UpdateMomentEvent = "FriendController.UpdateMomentEvent";

		public const string AddMomentEvent = "FriendController.AddMomentEvent";

		public const string AddMomentReplyEvent = "FriendController.AddMomentReplyEvent";

		public const string RemoveMomentReplyEvent = "FriendController.RemoveMomentReplyEvent";

		public const string CircleRedPointRefreshEvent = "FriendController.CircleRedPointRefreshEvent";

		public const string LaunchCardExchangeSuccessEvent = "FriendController.OnLaunchCardExchangeSuccessEvent";

		public const string CardExchangeSuccessEvent = "FriendController.CardExchangeSuccessEvent";

		public const string CancelCardExchangeEvent = "FriendController.CancelCardExchangeEvent";

		public const string CardExchangeCountChangedEvent = "FriendController.CardExchangeCountChangedEvent";

		public const string LaunchFightingEvent = "FriendController.LaunchFightingEvent";

		public const string GiveALikeSucceedEvent = "FriendController.GiveALikeSucceedEvent";

		public const string RefreshSocialListEvent = "FriendController.RefreshSocialListEvent";

		public const string LoadMoreSocialsEvent = "FriendController.LoadMoreSocialsEvent";

		public const string RemoveSocialEvent = "FriendController.RemoveSocialEvent";

		public const string UpdateSocialEvent = "FriendController.UpdateSocialEvent";

		public const string AddSocialEvent = "FriendController.AddSocialEvent";

		public const string AddFansEvent = "FriendController.AddFansEvent";

		public const string SocialRelationshipChangedEvent = "FriendController.SocialRelationshipChangedEvent";

		public const string SocialStateChangedEvent = "FriendController.SocialStateChangedEvent";

		public const string SocialContentChangedEvent = "FriendController.SocialContentChangedEvent";

		public const string SocialRedPointRefreshEvent = "FriendController.SocialRedPointRefreshEvent";

		public const string SearchSocialEvent = "FriendController.SearchSocialEvent";

		public const string BePraisedEvent = "FriendController.BePraisedEvent";

		public const string AccessCallupInfoEvent = "FriendController.AccessCallupInfoEvent";

		public const string CollectCallupAwardEvent = "FriendController.CollectCallupAwardEvent";

		public const string AddCallupEvent = "FriendController.AddCallupEvent";

		public const string UnbindCallupEvent = "FriendController.UnbindCallupEvent";

		public const string BindingStateChangedEvent = "FriendController.BindingStateChangedEvent";

		public const string RefreshCallupEvent = "FriendController.RefreshCallupEvent";

		private const int PID1901 = 1901;

		private const int PID1902 = 1902;

		private const int PID1903 = 1903;

		private const int PID1904 = 1904;

		private const int PID1908 = 1908;

		private const int PID1910 = 1910;

		private const int PID1911 = 1911;

		private const int PID1912 = 1912;

		private const int PID1913 = 1913;

		private const int PID1914 = 1914;

		private const int PID1915 = 1915;

		private const int PID1920 = 1920;

		private const int PID1921 = 1921;

		private const int PID1931 = 1931;

		private const int PID1932 = 1932;

		private const int PID1933 = 1933;

		private const int PID1934 = 1934;

		private const int PID1935 = 1935;

		private const int PID1936 = 1936;

		private const int PID1937 = 1937;

		private const int PID1938 = 1938;

		private const int PID1939 = 1939;

		private const int PID1940 = 1940;

		private const int PID1941 = 1941;

		private const int PID1942 = 1942;

		private const int PID1943 = 1943;

		private const int PID1944 = 1944;

		private const int PID1950 = 1950;

		private const int PID1951 = 1951;

		private const int PID1952 = 1952;

		private const int PID1953 = 1953;

		private const int PID1955 = 1955;

		private const int PID1956 = 1956;

		private const int PID1957 = 1957;

		private const int PID1958 = 1958;

		private const int PID1959 = 1959;

		private const int PID1960 = 1960;

		private const int PID1961 = 1961;

		private const int PID1970 = 1970;

		private const int PID1971 = 1971;

		private const int PID1972 = 1972;

		private const int PID1973 = 1973;

		private const int PID1974 = 1974;

		private const int PID1975 = 1975;

		private const int PID1976 = 1976;

		private const int PID1962 = 1962;

		private const int PID3101 = 3101;

		private const int PID3102 = 3102;

		private const int PID3103 = 3103;

		public FriendController()
		{
			_pBNetMgr = Singleton<PBNetMgr>.Ref();
			_friendModel = Singleton<FriendModel>.Ref();
			_pBNetMgr.RegMessage(PID1901, OnRsp1901);
			_pBNetMgr.RegMessage(PID1902, OnRsp1902);
			_pBNetMgr.RegMessage(PID1910, OnRsp1910);
			_pBNetMgr.RegMessage(PID1911, OnRsp1911);
			_pBNetMgr.RegMessage(PID1912, OnRsp1912);
			_pBNetMgr.RegMessage(PID1913, OnRsp1913);
			_pBNetMgr.RegMessage(PID1920, OnRsp1920);
			_pBNetMgr.RegMessage(PID1931, OnRsp1931);
			_pBNetMgr.RegMessage(PID1932, OnRsp1932);
			_pBNetMgr.RegMessage(PID1933, OnRsp1933);
			_pBNetMgr.RegMessage(PID1934, OnRsp1934);
			_pBNetMgr.RegMessage(PID1935, OnRsp1935);
			_pBNetMgr.RegMessage(PID1936, OnRsp1936);
			_pBNetMgr.RegMessage(PID1937, OnRsp1937);
			_pBNetMgr.RegMessage(PID1938, OnRsp1938);
			_pBNetMgr.RegMessage(PID1939, OnRsp1939);
			_pBNetMgr.RegMessage(PID1940, OnRsp1940);
			_pBNetMgr.RegMessage(PID1941, OnRsp1941);
			_pBNetMgr.RegMessage(PID1942, OnRsp1942);
			_pBNetMgr.RegMessage(PID1943, OnRsp1943);
			_pBNetMgr.RegMessage(PID1944, OnRsp1944);
			_pBNetMgr.RegMessage(PID1950, OnRsp1950);
			_pBNetMgr.RegMessage(PID1951, OnRsp1951);
			_pBNetMgr.RegMessage(PID1952, OnRsp1952);
			_pBNetMgr.RegMessage(PID1953, OnRsp1953);
			_pBNetMgr.RegMessage(PID1955, OnRsp1955);
			_pBNetMgr.RegMessage(PID1956, OnRsp1956);
			_pBNetMgr.RegMessage(PID1957, OnRsp1957);
			_pBNetMgr.RegMessage(PID1958, OnRsp1958);
			_pBNetMgr.RegMessage(PID1959, OnRsp1959);
			_pBNetMgr.RegMessage(PID1960, OnRsp1960);
			_pBNetMgr.RegMessage(PID1961, OnRsp1961);
			_pBNetMgr.RegMessage(PID1962, OnRsp1962);
			_pBNetMgr.RegMessage(PID1970, OnRsp1970);
			_pBNetMgr.RegMessage(PID1971, OnRsp1971);
			_pBNetMgr.RegMessage(PID1972, OnRsp1972);
			_pBNetMgr.RegMessage(PID1973, OnRsp1973);
			_pBNetMgr.RegMessage(PID1974, OnRsp1974);
			_pBNetMgr.RegMessage(PID1975, OnRsp1975);
			_pBNetMgr.RegMessage(PID1976, OnRsp1976);
			_pBNetMgr.RegMessage(PID3101, OnRsp3101);
			_pBNetMgr.RegMessage(PID3102, OnRsp3102);
			_pBNetMgr.RegMessage(PID3103, OnRsp3103);
		}

		public void OnReq1901(int id, Action<AddField> action = null)
		{
			request1901 request = new request1901();
			request.FriendID = id;
			_pBNetMgr.SendMessage(PID1901, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1902(int userId, int status, Action<AddField> action = null)
		{
			request1902 request = new request1902();
			request.FriendIDs.Add(userId);
			request.Status = status;
			_pBNetMgr.SendMessage(PID1902, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1903(int id, Action<AddField> action = null)
		{
			request1903 request = new request1903();
			request.FriendID = id;
			_pBNetMgr.SendMessage(PID1903, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1904(int[] ids, int status, Action<AddField> action = null)
		{
			request1904 request = new request1904();
			request.FriendIDs.AddRange(ids);
			request.Status = status;
			_pBNetMgr.SendMessage(PID1904, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1908(int friendID, Action<AddField> action = null)
		{
			request1908 request = new request1908();
			request.FriendID = friendID;
			_pBNetMgr.SendMessage(PID1908, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1911(int id, int status, Action<AddField> action = null)
		{
			request1911 request = new request1911();
			request.FriendID = id;
			request.Status = status;
			request.BatteType = chooseBattleType;
			_pBNetMgr.SendMessage(PID1911, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1912(int id, int status, Action<AddField> action = null)
		{
			request1912 request = new request1912();
			request.FriendID = id;
			request.Status = status;
			request.BatteType = chooseBattleType;
			_pBNetMgr.SendMessage(PID1912, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1914(int id, Action<AddField> action = null)
		{
			request1914 request = new request1914();
			request.Ty = 1;
			request.FriendId = id;
			request.LupIdx = chooseItemIdx;
			request.IType = chooseBattleType;
			_pBNetMgr.SendMessage(PID1914, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1915(int id, Action<AddField> action = null)
		{
			request1915 request = new request1915();
			request.UserId = id;
			_pBNetMgr.SendMessage(PID1915, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1921(Action<AddField> action = null)
		{
			request1921 request = new request1921();
			_pBNetMgr.SendMessage(PID1921, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1931(string content, TweetType type = TweetType.Text, int userId = 0, string battleId = "", int vsUserId = 0, Action<AddField> action = null)
		{
			int myUserId = Singleton<PlayerModel>.Ref().AccountInfo.userId;
			request1931 request = new request1931();
			request.PublisherId = myUserId;
			request.Tweet = content;
			request.TweetType = (int)type;
			request.UserId = (type == TweetType.Text) ? myUserId : userId;
			request.BattleId = battleId;
			request.RightId = vsUserId;
			_pBNetMgr.SendMessage(PID1931, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
			OnSendChatRoleDataToSDK(content, myUserId, Singleton<PlayerModel>.Ref().AccountInfo.nickname);
		}

		private void OnSendChatRoleDataToSDK(string content, int atId, string atNickName)
		{
			int starLv = Singleton<NewArenaModel>.Ref().newArena.starLv;
			int serverTime = (int)Singleton<TimeTools>.Ref().GetServerTime();
			// SDK: SDKFeiyu.EventRoleChat is a no-op in the revival.
			SDKManager.GetInstance().EventRoleChat(starLv, content, serverTime, atId, atNickName);
		}

		public void OnReq1932(string tweetId, int publisherId, int atId, string atNickName, string content, TweetType tweetType, string nickName, MomentModel.CircleType circleType, Action<AddField> action = null)
		{
			request1932 request = new request1932();
			request.TweetId = tweetId;
			request.PublisherId = publisherId;
			request.Content = content;
			request.AtId = atId;
			request.AtNickName = atNickName;
			request.TwType = (int)tweetType;
			request.CricleType = (int)circleType;
			_pBNetMgr.SendMessage(PID1932, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
			OnSendChatRoleDataToSDK(content, publisherId, nickName);
		}

		public void OnReq1933(int pageIndex, bool onlyMine, MomentModel.CircleType circleType, Action<AddField> action = null)
		{
			request1933 request = new request1933();
			request.Page = pageIndex;
			request.ShowMe = onlyMine;
			request.CricleType = (int)circleType;
			_pBNetMgr.SendMessage(PID1933, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1936(string tweetId, int type, MomentModel.CircleType circleType, Action<AddField> action = null)
		{
			request1936 request = new request1936();
			request.TweetId = tweetId;
			request.TwType = type;
			request.CricleType = (int)circleType;
			_pBNetMgr.SendMessage(PID1936, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1937(string tweetId, string replyId, int publisherId, TweetType tweetType, MomentModel.CircleType circleType, Action<AddField> action = null)
		{
			request1937 request = new request1937();
			request.TweetId = tweetId;
			request.ReplyId = replyId;
			request.PublisherId = publisherId;
			request.TwType = (int)tweetType;
			request.CricleType = (int)circleType;
			_pBNetMgr.SendMessage(PID1937, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1938(int userId, string battleId, int vsUserId, Action<AddField> action = null)
		{
			request1938 request = new request1938();
			request.UserId = userId;
			request.BattleId = battleId;
			request.RightId = vsUserId;
			_pBNetMgr.SendMessage(PID1938, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1939(int userId, string tweetId, TweetType type, MomentModel.CircleType circleType, Action<AddField> action = null)
		{
			request1939 request = new request1939();
			request.UserId = userId;
			request.TweetId = tweetId;
			request.TwType = (int)type;
			request.CricleType = (int)circleType;
			_pBNetMgr.SendMessage(PID1939, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1940(int outCardId, int inCardId, Action<AddField> action = null)
		{
			request1940 request = new request1940();
			request.SwapOutItemId = outCardId;
			request.SwapInItemId = inCardId;
			_pBNetMgr.SendMessage(PID1940, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1941(string tweetId, int publishId, BagItem outItem, int responderId, BagItem inItem, Action<AddField> action = null)
		{
			request1941 request = new request1941();
			request.TweetId = tweetId;
			request.PublisherId = publishId;
			request.PublisherItem = outItem;
			request.ReviewerId = responderId;
			request.ReviewerItem = inItem;
			_pBNetMgr.SendMessage(PID1941, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1942(Action<AddField> action = null)
		{
			request1942 request = new request1942();
			_pBNetMgr.SendMessage(PID1942, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1943(string swapId, Action<AddField> action = null)
		{
			request1943 request = new request1943();
			request.TweetId = swapId;
			_pBNetMgr.SendMessage(PID1943, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1950(int status, string content = "", Action<AddField> action = null)
		{
			request1950 request = new request1950();
			request.Status = status;
			request.TweetId = (status == 1) ? string.Empty : Singleton<MomentModel>.Ref().FightingOneDuel.Id;
			request.BatteType = chooseBattleType;
			request.Content = string.IsNullOrEmpty(content) ? string.Empty : content;
			_pBNetMgr.SendMessage(PID1950, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1951(int friendId, int status, string fightingId = "", int publisherId = 0, Action<AddField> action = null)
		{
			request1951 request = new request1951();
			if (string.IsNullOrEmpty(fightingId))
			{
				fightingId = Singleton<MomentModel>.Ref().FightingOneDuel.Id;
			}
			request.TweetId = fightingId;
			request.FriendID = friendId;
			request.Status = status;
			request.PublisherId = (publisherId > 0) ? publisherId : Singleton<PlayerModel>.Ref().AccountInfo.userId;
			_pBNetMgr.SendMessage(PID1951, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1953(int friendId, Action<AddField> action = null)
		{
			request1953 request = new request1953();
			request.TweetId = Singleton<MomentModel>.Ref().FightingOneDuel.Id;
			request.Ty = 1;
			request.FriendId = friendId;
			request.LupIdx = chooseItemIdx;
			request.IType = chooseBattleType;
			_pBNetMgr.SendMessage(PID1953, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1955(string fightingId, Action<AddField> action = null)
		{
			request1955 request = new request1955();
			request.TweetId = fightingId;
			_pBNetMgr.SendMessage(PID1955, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1956(Action<AddField> action = null)
		{
			request1956 request = new request1956();
			_pBNetMgr.SendMessage(PID1956, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1957(int userId, Action<AddField> action = null)
		{
			request1957 request = new request1957();
			request.UpUserId = userId;
			_pBNetMgr.SendMessage(PID1957, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1958(int awardId, Action<AddField> action = null)
		{
			request1958 request = new request1958();
			request.AwardId = awardId;
			_pBNetMgr.SendMessage(PID1958, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1959(int userId, int operation, Action<AddField> action = null)
		{
			request1959 request = new request1959();
			request.UserId = userId;
			request.Operation = (request1959.Types.Operation)operation;
			_pBNetMgr.SendMessage(PID1959, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1972(int pageIndex, SocialModel.SocialType socialType, Action<AddField> action = null)
		{
			request1972 request = new request1972();
			request.Page = pageIndex;
			request.Type = (int)(socialType + 1);
			_pBNetMgr.SendMessage(PID1972, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1975(int userId, Action<AddField> action = null)
		{
			request1975 request = new request1975();
			request.UserId = userId;
			_pBNetMgr.SendMessage(PID1975, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1901(AddField extMessage, Stream stream)
		{
			response1901 response = response1901.Parser.ParseFrom(stream);
			if (response.Friends != null && response.Friends.Count >= 1)
			{
				SocialModel.Social social = SocialModel.Socials.Parse(response.Friends[0].Friend);
				UITools.DispatchMessage("FriendController.SearchSocialEvent", social);
			}
			else
			{
				UITools.DispatchMessage("FriendController.SearchSocialEvent", (object[])null);
			}
			return true;
		}

		private bool OnRsp1902(AddField extMessage, Stream stream)
		{
			response1902 response = response1902.Parser.ParseFrom(stream);
			UITools.DispatchMessage("FriendController.AddSocialEvent", response.Status, response.NoticeParams);
			return true;
		}

		private bool OnRsp1910(AddField extMessage, Stream stream)
		{
			response1910 response = response1910.Parser.ParseFrom(stream);
			ProcessSocials(response.Friends);
			UITools.DispatchMessage("FriendController.RedPointRefreshEvent", Array.Empty<object>());
			return true;
		}

		private bool OnRsp1911(AddField extMessage, Stream stream)
		{
			return true;
		}

		private bool OnRsp1912(AddField extMessage, Stream stream)
		{
			return true;
		}

		private bool OnRsp1913(AddField extMessage, Stream stream)
		{
			response1913 response = response1913.Parser.ParseFrom(stream);
			chooseBattleType = response.BattleType;
			UITools.DispatchMessage("FriendController.FriendFightEvent", FriendModel.EnumFriendMode.Friend, (FriendModel.EnumFriendFight)response.Status, response.Friend.FriendID, response.Friend.Name, response.Friend.AvatarID);
			return true;
		}

		private bool OnRsp1920(AddField extMessage, Stream stream)
		{
			response1920 response = response1920.Parser.ParseFrom(stream);
			Game.Model.PVP.PvpSceneModel pvpSceneModel = Singleton<Game.Model.PVP.PvpSceneModel>.Ref();
			pvpSceneModel.ParseBattleShowLog(response.Showlogs);
			pvpSceneModel.battleStatus = (response.BattleResult == 1) ? Game.Model.PVP.BattleStatus.GameWin : Game.Model.PVP.BattleStatus.GameLose;
			pvpSceneModel.SetBattleResult(response.BattleResult == 1, response.EndType == 2, (Game.Model.PVP.BattleType)response.BattleType, null);
			if (Singleton<Game.Model.PVP.PvpSceneModel>.Ref().IsWatch || Singleton<Game.Model.PVP.PvpSceneModel>.Ref().IsTv)
			{
				FightController.BattleResult();
			}
			else
			{
				if (response.EndType == 2)
				{
					FightController.BattleResult();
				}
				UITools.DispatchMessage("RoleEvent.BattleEndEvent", Array.Empty<object>());
			}
			return true;
		}

		private bool OnRsp1931(AddField extMessage, Stream stream)
		{
			return true;
		}

		private bool OnRsp1932(AddField extMessage, Stream stream)
		{
			response1932 response = response1932.Parser.ParseFrom(stream);
			UITools.DispatchMessage("FriendController.AddMomentReplyEvent", response.TweetId);
			return true;
		}

		private bool OnRsp1933(AddField extMessage, Stream stream)
		{
			response1933 response = response1933.Parser.ParseFrom(stream);
			int page = response.Page;
			MomentModel.CircleType circleType = (MomentModel.CircleType)response.CricleType;
			Singleton<MomentModel>.Ref().Set(page, response.Count, circleType);
			MomentModel momentModel = Singleton<MomentModel>.Ref();
			RepeatedField<Google.Protobuf.WellKnownTypes.Any> tweets = response.Tweets;
			if (page != 0)
			{
				momentModel.Add(tweets, circleType);
				UITools.DispatchMessage("FriendController.LoadMoreMomentsEvent", circleType);
			}
			else
			{
				momentModel.Parse(tweets, circleType);
				UITools.DispatchMessage("FriendController.RefreshMomentListEvent", circleType);
				UITools.DispatchMessage("FriendController.CircleRedPointRefreshEvent", circleType);
				UITools.DispatchMessage("AchieveTaskController.OnRedPointRefresh", Array.Empty<object>());
			}
			return true;
		}

		private bool OnRsp1934(AddField extMessage, Stream stream)
		{
			response1934 response = response1934.Parser.ParseFrom(stream);
			MomentModel.CircleType circleType = (MomentModel.CircleType)response.CricleType;
			bool isMine = MomentModel.Moments.IsMyMoment(response.Tweet);
			MomentModel momentModel = Singleton<MomentModel>.Ref();
			if (isMine)
			{
				MomentModel.MomentBaseModel moment = momentModel.Insert(response.Tweet, circleType);
				UITools.DispatchMessage("FriendController.AddMomentEvent", circleType, moment);
				moment = Singleton<MomentModel>.Ref().Insert(response.Tweet, MomentModel.CircleType.Mine);
				UITools.DispatchMessage("FriendController.AddMomentEvent", MomentModel.CircleType.Mine, moment);
				moment = Singleton<MomentModel>.Ref().Insert(response.Tweet, MomentModel.CircleType.WorldChannel);
				UITools.DispatchMessage("FriendController.AddMomentEvent", MomentModel.CircleType.WorldChannel, moment);
			}
			else
			{
				momentModel.AddNewMsg(circleType);
				UITools.DispatchMessage("FriendController.CircleRedPointRefreshEvent", circleType);
				UITools.DispatchMessage("AchieveTaskController.OnRedPointRefresh", Array.Empty<object>());
			}
			return true;
		}

		private bool OnRsp1935(AddField extMessage, Stream stream)
		{
			response1935 response = response1935.Parser.ParseFrom(stream);
			MomentModel.CircleType circleType = (MomentModel.CircleType)response.CricleType;
			MomentModel.MomentBaseModel moment = Singleton<MomentModel>.Ref().Update(response.Tweet, circleType);
			if (response.Tweet.Is(SwapInfo.Descriptor) && moment is MomentModel.SwapInfoModel && ((MomentModel.SwapInfoModel)moment).Status != 0)
			{
				Singleton<MomentModel>.Ref().CardExchangeModel.Insert((MomentModel.SwapInfoModel)moment);
				UITools.DispatchMessage("FriendController.CardExchangeSuccessEvent", Array.Empty<object>());
			}
			UITools.DispatchMessage("FriendController.UpdateMomentEvent", moment);
			return true;
		}

		private bool OnRsp1936(AddField extMessage, Stream stream)
		{
			response1936 response = response1936.Parser.ParseFrom(stream);
			MomentModel.CircleType circleType = (MomentModel.CircleType)response.CricleType;
			Singleton<MomentModel>.Ref().Remove(response.TweetId, circleType);
			UITools.DispatchMessage("FriendController.RemoveMomentEvent", circleType);
			return true;
		}

		private bool OnRsp1937(AddField extMessage, Stream stream)
		{
			response1937 response = response1937.Parser.ParseFrom(stream);
			MomentModel.CircleType circleType = (MomentModel.CircleType)response.CricleType;
			int index = Singleton<MomentModel>.Ref().RemoveReply(response.TweetId, circleType, response.ReplyId);
			UITools.DispatchMessage("FriendController.RemoveMomentReplyEvent", response.TweetId, response.ReplyId, index);
			return true;
		}

		private bool OnRsp1938(AddField extMessage, Stream stream)
		{
			response1938 response = response1938.Parser.ParseFrom(stream);
			FriendController friendController = Singleton<FriendController>.Ref();
			MomentModel.FightingADuelModel fightingADuel = new MomentModel.FightingADuelModel(response.FightInfo);
			friendController.ShowWatchTvDialog(fightingADuel, Singleton<PlayerModel>.Ref().AccountInfo.userId);
			return true;
		}

		private bool OnRsp1939(AddField extMessage, Stream stream)
		{
			response1939 response = response1939.Parser.ParseFrom(stream);
			UITools.DispatchMessage("FriendController.GiveALikeSucceedEvent", response.TweetId, response.UserId);
			return true;
		}

		private bool OnRsp1940(AddField extMessage, Stream stream)
		{
			response1940 response = response1940.Parser.ParseFrom(stream);
			AwardController.RefreshAward(response.Items);
			Singleton<MomentModel>.Ref().CardExchangeModel.UpdateOngoingExchange(response.Info);
			UITools.DispatchMessage("FriendController.OnLaunchCardExchangeSuccessEvent", Array.Empty<object>());
			return true;
		}

		private bool OnRsp1941(AddField extMessage, Stream stream)
		{
			response1941 response = response1941.Parser.ParseFrom(stream);
			AwardController.RefreshAward(response.Items1);
			Singleton<AwardController>.Ref().ShowCommonAward(response.Items2, true, "", true, null);
			Singleton<AchieveTaskModel>.Ref().OnRefreshCardSwap(response.CardSwapCount);
			SDKManager.AddSDKEvents("reportTradSuccess", 0f, ""); // SDK (no-op in the revival)
			Singleton<MomentModel>.Ref().Remove(response.TweetId);
			UITools.DispatchMessage("FriendController.CardExchangeSuccessEvent", response.TweetId);
			return true;
		}

		private bool OnRsp1942(AddField extMessage, Stream stream)
		{
			response1942 response = response1942.Parser.ParseFrom(stream);
			if (!string.IsNullOrEmpty(response.TweetId))
			{
				string[] swaps = response.TweetId.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				if (swaps != null)
				{
					for (int i = 0; i < swaps.Length; i++)
					{
						string[] swapIds = swaps[i].Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
						if (swapIds != null && swapIds.Length != 0)
						{
							// <>c.<OnRsp1942>b__148_1
							Array.ForEach(swapIds, delegate(string swapId)
							{
								Singleton<MomentModel>.Ref().CardExchangeModel.UpdateStatus(swapId, 2);
							});
						}
					}
				}
			}
			// <>c__DisplayClass148_0.<OnRsp1942>b__0
			Singleton<AwardController>.Ref().ShowCommonAward(response.Items, true, "", true, delegate
			{
				Singleton<AwardController>.Ref().ShowCommonAward(response.NotChangedItems, true, LanguageMgr.LanguageUI("UI_Lobby_FriendGroup_Moments_Prefab_48"), true, null);
				if (response.Items != null && response.Items.Count >= 1 && (response.NotChangedItems == null || response.NotChangedItems.Count == 0))
				{
					SDKManager.AddSDKEvents("reportTradSuccess", 0f, ""); // SDK (no-op in the revival)
				}
			});
			Singleton<AchieveTaskModel>.Ref().OnRefreshCardSwap(response.CardSwapCount);
			return true;
		}

		private bool OnRsp1943(AddField extMessage, Stream stream)
		{
			response1943 response = response1943.Parser.ParseFrom(stream);
			Singleton<MomentModel>.Ref().CardExchangeModel.Remove(response.TweetId);
			Singleton<MomentModel>.Ref().Remove(response.TweetId);
			// <>c__DisplayClass149_0.<OnRsp1943>b__0
			Singleton<AwardController>.Ref().ShowCommonAward(response.Items, true, LanguageMgr.LanguageUI("UI_Lobby_FriendGroup_Moments_Prefab_48"), true, delegate
			{
				UITools.DispatchMessage("FriendController.CancelCardExchangeEvent", response.TweetId);
			});
			return true;
		}

		private bool OnRsp1944(AddField extMessage, Stream stream)
		{
			response1944 response = response1944.Parser.ParseFrom(stream);
			PlayerModel.CoolDown coolDown = Singleton<PlayerModel>.Ref().UpdateCoolDown(response.SwapCool);
			UITools.DispatchMessage("FriendController.CardExchangeCountChangedEvent", coolDown);
			return true;
		}

		private bool OnRsp1950(AddField extMessage, Stream stream)
		{
			response1950 response = response1950.Parser.ParseFrom(stream);
			Singleton<MomentModel>.Ref().FightingOneDuel.SetLaunchData(response.TweetId, response.Time);
			if (response.Status == 2)
			{
				Singleton<MomentModel>.Ref().FightingOneDuel.Clear();
			}
			UITools.DispatchMessage("FriendController.LaunchFightingEvent", response.Status);
			return true;
		}

		private bool OnRsp1951(AddField extMessage, Stream stream)
		{
			response1951 response = response1951.Parser.ParseFrom(stream);
			Singleton<MomentModel>.Ref().FightingOneDuel.Id = response.TweetId;
			Singleton<MomentModel>.Ref().FightingOneDuel.TimeTicks = 0L;
			return true;
		}

		private bool OnRsp1952(AddField extMessage, Stream stream)
		{
			response1952 response = response1952.Parser.ParseFrom(stream);
			chooseBattleType = response.BattleType;
			Singleton<MomentModel>.Ref().FightingOneDuel.Id = response.TweetId;
			Singleton<MomentModel>.Ref().FightingOneDuel.TimeTicks = 0L;
			UITools.DispatchMessage("FriendController.FriendFightEvent", FriendModel.EnumFriendMode.Moment, (FriendModel.EnumFriendFight)response.Status, (response.Friend != null) ? response.Friend.FriendID : 0, string.Empty, 0);
			return true;
		}

		private bool OnRsp1953(AddField extMessage, Stream stream)
		{
			return true;
		}

		private bool OnRsp1955(AddField extMessage, Stream stream)
		{
			response1955.Parser.ParseFrom(stream);
			Singleton<MomentModel>.Ref().FightingOneDuel.Clear();
			UITools.DispatchMessage("FriendController.LaunchFightingEvent", 2);
			return true;
		}

		private bool OnRsp1956(AddField extMessage, Stream stream)
		{
			response1956 response = response1956.Parser.ParseFrom(stream);
			Singleton<CallupModel>.Ref().Parse(response.Up, response.Downs, response.CallUpAwards);
			UITools.DispatchMessage("FriendController.AccessCallupInfoEvent", Array.Empty<object>());
			return true;
		}

		private bool OnRsp1957(AddField extMessage, Stream stream)
		{
			response1957 response = response1957.Parser.ParseFrom(stream);
			Singleton<CallupModel>.Ref().AddCallup(response.IsUp, response.Up);
			UITools.DispatchMessage("FriendController.AddCallupEvent", response.IsUp, response.Up);
			UITools.DispatchMessage("FriendController.RedPointRefreshEvent", Array.Empty<object>());
			return true;
		}

		private bool OnRsp1958(AddField extMessage, Stream stream)
		{
			response1958 response = response1958.Parser.ParseFrom(stream);
			Singleton<CallupModel>.Ref().UpdateAwardState(response.AwardId);
			Singleton<AwardController>.Ref().ShowCommonAward(response.Items, true, "", true, null);
			UITools.DispatchMessage("FriendController.CollectCallupAwardEvent", response.AwardId);
			UITools.DispatchMessage("FriendController.RedPointRefreshEvent", Array.Empty<object>());
			return true;
		}

		private bool OnRsp1959(AddField extMessage, Stream stream)
		{
			response1959 response = response1959.Parser.ParseFrom(stream);
			int bindState = response.BindState;
			if (bindState == 1)
			{
				Singleton<CallupModel>.Ref().UpdateCallup(response.IsUp, response.UserId, response.Up);
			}
			else if (bindState == 3)
			{
				Singleton<CallupModel>.Ref().RemoveCallup(response.IsUp, response.UserId);
			}
			UITools.DispatchMessage("FriendController.BindingStateChangedEvent", response.UserId, response.IsUp, (BindState)bindState, response.Up);
			UITools.DispatchMessage("FriendController.RedPointRefreshEvent", Array.Empty<object>());
			return true;
		}

		private bool OnRsp1960(AddField extMessage, Stream stream)
		{
			response1960 response = response1960.Parser.ParseFrom(stream);
			int msgKey = response.MsgKey;
			string text;
			if (msgKey == 2)
			{
				text = LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_26");
			}
			else
			{
				if (msgKey != 0)
				{
					return true;
				}
				text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_25"), response.MsgParams);
			}
			ToastManage.MakeUIText(text);
			return true;
		}

		private bool OnRsp1961(AddField extMessage, Stream stream)
		{
			response1961 response = response1961.Parser.ParseFrom(stream);
			Singleton<CallupModel>.Ref().UpdateCallup(response.UserId, response.WinNum, response.Name);
			UITools.DispatchMessage("FriendController.RefreshCallupEvent", response.UserId, response.WinNum, response.Name);
			return true;
		}

		private bool OnRsp1962(AddField extMessage, Stream stream)
		{
			response1962 response = response1962.Parser.ParseFrom(stream);
			Singleton<CallupModel>.Ref().RemoveCallup(response.UnBinds);
			UITools.DispatchMessage("FriendController.UnbindCallupEvent", response.UnBinds);
			return true;
		}

		private bool OnRsp1970(AddField extMessage, Stream stream)
		{
			response1970 response = response1970.Parser.ParseFrom(stream);
			SocialModel socialModel = Singleton<SocialModel>.Ref();
			foreach (Friend socialBeing in response.SocialBeings)
			{
				SocialModel.Social social = socialModel.Update(socialBeing);
				UITools.DispatchMessage("FriendController.UpdateSocialEvent", social);
			}
			return true;
		}

		private bool OnRsp1971(AddField extMessage, Stream stream)
		{
			response1971 response = response1971.Parser.ParseFrom(stream);
			int userId = response.UserId;
			Singleton<SocialModel>.Ref().SetState(userId, response.Status);
			UITools.DispatchMessage("FriendController.SocialStateChangedEvent", userId);
			return true;
		}

		private bool OnRsp1972(AddField extMessage, Stream stream)
		{
			response1972 response = response1972.Parser.ParseFrom(stream);
			int page = response.Page;
			SocialModel.SocialType socialType = (SocialModel.SocialType)(response.Type - 1);
			Singleton<SocialModel>.Ref().Set(page, response.Count, socialType);
			SocialModel socialModel = Singleton<SocialModel>.Ref();
			RepeatedField<Friend> socialBeings = response.SocialBeings;
			if (page != 0)
			{
				socialModel.Add(socialBeings, socialType);
				UITools.DispatchMessage("FriendController.LoadMoreSocialsEvent", socialType);
			}
			else
			{
				socialModel.Parse(socialBeings, socialType);
				UITools.DispatchMessage("FriendController.RefreshSocialListEvent", socialType);
			}
			return true;
		}

		private bool OnRsp1973(AddField extMessage, Stream stream)
		{
			response1973 response = response1973.Parser.ParseFrom(stream);
			SocialModel.SocialType socialType = (SocialModel.SocialType)(response.Type - 1);
			Singleton<SocialModel>.Ref().AddNewMsg(socialType);
			return true;
		}

		private bool OnRsp1974(AddField extMessage, Stream stream)
		{
			response1974 response = response1974.Parser.ParseFrom(stream);
			SocialModel.SocialType socialType = (SocialModel.SocialType)(response.Type - 1);
			Singleton<SocialModel>.Ref().Remove(response.UserId, socialType);
			UITools.DispatchMessage("FriendController.RemoveSocialEvent", socialType);
			return true;
		}

		private bool OnRsp1975(AddField extMessage, Stream stream)
		{
			response1975 response = response1975.Parser.ParseFrom(stream);
			SocialModel.Social social = SocialModel.Socials.Parse(response.Social);
			UITools.DispatchMessage("FriendController.BePraisedEvent", social);
			return true;
		}

		private bool OnRsp1976(AddField extMessage, Stream stream)
		{
			response1976 response = response1976.Parser.ParseFrom(stream);
			int userId = response.UserId;
			Singleton<SocialModel>.Ref().SetContent(userId, response.Type, response.Content);
			UITools.DispatchMessage("FriendController.SocialContentChangedEvent", userId, response.Type);
			return true;
		}

		private void ProcressFriends(RepeatedField<FriendOpt> friends)
		{
			if (friends.Count == 0)
			{
				return;
			}
			foreach (FriendOpt friendOpt in friends)
			{
				FriendModel.Friend friend = _friendModel.ParseFriend(friendOpt.Friend);
				if (friendOpt.Opt == 1)
				{
					_friendModel.AppendOne((FriendModel.EnumFriendType)friendOpt.Ty, friend);
				}
				else if (friendOpt.Opt == 2)
				{
					_friendModel.Remove((FriendModel.EnumFriendType)friendOpt.Ty, friend.friendID);
				}
				else if (friendOpt.Opt == 3)
				{
					friend = _friendModel.UpdateFriend(friend);
				}
				UITools.DispatchMessage("FriendController.RefreshFriendEvent", (FriendModel.EnumOpt)friendOpt.Opt, (FriendModel.EnumFriendType)friendOpt.Ty, friend);
			}
		}

		private void ProcessSocials(RepeatedField<FriendOpt> fs)
		{
			if (fs == null || fs.Count < 1)
			{
				return;
			}
			SocialModel socialModel = Singleton<SocialModel>.Ref();
			foreach (FriendOpt f in fs)
			{
				SocialModel.SocialType socialType = (SocialModel.SocialType)(f.Ty - 1);
				switch (f.Opt)
				{
				case 1:
					if (socialType == SocialModel.SocialType.Fans)
					{
						UITools.DispatchMessage("FriendController.AddFansEvent", f.Friend.FriendID);
					}
					socialModel.Insert(f.Friend, socialType);
					UITools.DispatchMessage("FriendController.AddSocialEvent", socialType);
					if (socialModel.ChangeRelationship(f.Friend, SocialModel.RelationshipOp.Follow, socialType == SocialModel.SocialType.Followers))
					{
						UITools.DispatchMessage("FriendController.SocialRelationshipChangedEvent", f.Friend.FriendID);
					}
					break;
				case 2:
					socialModel.Remove(f.Friend, socialType);
					UITools.DispatchMessage("FriendController.RemoveSocialEvent", socialType);
					if (socialModel.ChangeRelationship(f.Friend, SocialModel.RelationshipOp.Unfollow, socialType == SocialModel.SocialType.Followers))
					{
						UITools.DispatchMessage("FriendController.SocialRelationshipChangedEvent", f.Friend.FriendID);
					}
					break;
				case 3:
				{
					SocialModel.Social social = socialModel.Update(f.Friend, socialType);
					UITools.DispatchMessage("FriendController.UpdateSocialEvent", social);
					break;
				}
				}
			}
		}

		public void ToastAddFriendStatus(int status, string extraInfo)
		{
			string text;
			switch (status)
			{
			case 2:
				text = LanguageMgr.LanguageUI("friend_46");
				break;
			case 3:
				text = LanguageMgr.LanguageUI("friend_47");
				break;
			case 4:
				text = LanguageMgr.LanguageUI("friend_48");
				break;
			case 5:
				text = LanguageMgr.LanguageUI("friend_56");
				break;
			case 6:
				text = LanguageMgr.LanguageUI("friend_62");
				break;
			case 7:
				text = string.Format(LanguageMgr.LanguageUI("friend_41"), extraInfo);
				break;
			default:
				text = string.Empty;
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				ToastManage.MakeUIText(text);
			}
		}

		public static void ToastSocialStatus(int status, string extraInfo)
		{
			string text = (status != 0) ? string.Empty : string.Format(LanguageMgr.LanguageUI("friend_116"), extraInfo);
			if (!string.IsNullOrEmpty(text))
			{
				ToastManage.MakeUIText(text);
			}
		}

		public string MakeOfflineText(int offlineTime)
		{
			int serverTime = (int)Singleton<TimeTools>.Ref().GetServerTime();
			DateTime offline = TimeTools.ConvertToDateTime(offlineTime);
			TimeSpan timeSpan = TimeTools.ConvertToDateTime(serverTime) - offline;
			// PORT?: the three TimeSpan getters are unnamed in the dump; Days/Hours/Minutes inferred from their RVA order.
			int days = (timeSpan.Days >= 0) ? timeSpan.Days : 0;
			int hours = (timeSpan.Hours >= 0) ? timeSpan.Hours : 0;
			int minutes = (timeSpan.Minutes >= 0) ? timeSpan.Minutes : 0;
			if (days >= 8)
			{
				return string.Format(LanguageMgr.LanguageUI("friend_33"), 7);
			}
			if (days >= 1)
			{
				return string.Format(LanguageMgr.LanguageUI("friend_34"), days);
			}
			return string.Format(LanguageMgr.LanguageUI("friend_35"), hours, minutes);
		}

		public static void ShowSocialLayer()
		{
			Intent intent = new Intent(LayerType.UI_Lobby_Social_Layer);
			intent.SetAction(1034);
			LayerManager.ShowLayer(intent);
		}

		public void ShowFriendSendFightDialog(int friendID, string friendName)
		{
			Intent intent = new Intent(LayerType.FriendSendFightDialogLayer);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutInt("friendID", friendID);
			bundle.PutString("friendName", friendName);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowFriendPassWordMatch()
		{
			Intent intent = new Intent(LayerType.FriendGroupPassWord);
			intent.SetAction(146);
			LayerManager.ShowLayer(intent);
		}

		public void ShowFriendMatching(int pwd, FriendModel.Friend friend)
		{
			Intent intent = new Intent(LayerType.FriendGroupMatching);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutObject<FriendModel.Friend>("friend", friend);
			bundle.PutInt("pwd", pwd);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowFriendReceiveFightDialog(int friendID, string friendName, string avatarId = "")
		{
			Intent intent = new Intent(LayerType.FriendReceiveFightDialogLayer);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutInt("friendID", friendID);
			bundle.PutString("friendName", friendName);
			bundle.PutString("avatarId", avatarId);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowFriendSendPasswordWaitDialog(int pwd, int leftTime)
		{
			Intent intent = new Intent(LayerType.FriendGroupPasswordWaiting);
			intent.SetAction(8338);
			Bundle bundle = new Bundle();
			bundle.PutInt("friendPwd", pwd);
			bundle.PutInt("stopTime", leftTime);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowFriendLineupDialog(int friendID, int battleType, Action<int> onSelectedLineupAction, Action<int> onRefusedFightingAction)
		{
			Intent intent = new Intent(LayerType.FriendLineupDialogLayer);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutInt("friendID", friendID);
			bundle.PutInt("battleTypeKey", battleType);
			bundle.PutObject<Action<int>>("OnSelectedLineupAction", onSelectedLineupAction);
			bundle.PutObject<Action<int>>("OnRefusedFightingAction", onRefusedFightingAction);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowFriendLineupWaitDialog(int friendID, string friendName = "", Action<int> onRefusedFightingAction = null, Action<int> onCanceledFightingAction = null)
		{
			Intent intent = new Intent(LayerType.FriendLineupWaitDialogLayer);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutObject<int>("friend", friendID);
			bundle.PutString("friendName", friendName);
			bundle.PutObject<Action<int>>("OnRefusedFightingAction", onRefusedFightingAction);
			bundle.PutObject<Action<int>>("OnCanceledFightingAction", onCanceledFightingAction);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowEmotionDialog()
		{
			Intent intent = new Intent(LayerType.UI_Lobby_Emotion_Prefab);
			intent.SetAction(148);
			LayerManager.ShowLayer(intent);
		}

		public void ShowFriendInfoDialog(FriendModel.Friend friend)
		{
			Intent intent = new Intent(LayerType.FriendInfoLayer);
			intent.SetAction(148);
			Bundle bundle = new Bundle();
			bundle.PutObject<FriendModel.Friend>("Friend", friend);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowSocialInfoDialog(SocialModel.Social social)
		{
			Intent intent = new Intent(LayerType.UI_Lobby_Social_Info_Layer);
			intent.SetAction(148);
			Bundle bundle = new Bundle();
			bundle.PutObject<SocialModel.Social>("Social", social);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowWatchTvDialog(MomentModel.FightingADuelModel fightingADuel, int onlookerUserId = 0)
		{
			if (fightingADuel != null)
			{
				Intent intent = new Intent(LayerType.WatchTvLayer);
				intent.SetAction(18);
				Bundle bundle = new Bundle();
				bundle.PutObject<MomentModel.FightingADuelModel>("FightingInfo", fightingADuel);
				bundle.PutInt("OnlookerUserId", onlookerUserId);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
		}

		public void ShowPostFightingMomentDialog(MomentModel.FightingADuelModel fightingADuel)
		{
			if (fightingADuel != null)
			{
				Intent intent = new Intent(LayerType.FriendGroupPostFightMomentLayer);
				intent.SetAction(162);
				intent.PutExtras(new Bundle().PutObject<MomentModel.FightingADuelModel>("FightingInfo", fightingADuel));
				LayerManager.ShowLayer(intent);
			}
		}

		public void ShowInviteFightDialog(MomentModel.FightingADuelModel fightingADuel)
		{
			if (fightingADuel != null)
			{
				Intent intent = new Intent(LayerType.FriendGroupInviteFight);
				intent.SetAction(162);
				intent.PutExtras(new Bundle().PutObject<MomentModel.FightingADuelModel>("FightingInfo", fightingADuel));
				LayerManager.ShowLayer(intent);
			}
		}

		public void CancelMomentsFighting()
		{
			Singleton<MomentModel>.Ref().FightingOneDuel.TimeTicks = 0L;
			OnReq1950(2, "");
		}

		public void OnSendFriendFightEvent(params object[] param)
		{
			if (param == null || param.Length < 5 || (FriendModel.EnumFriendMode)param[0] == FriendModel.EnumFriendMode.Moment)
			{
				return;
			}
			FriendModel.EnumFriendFight enumFriendFight = (FriendModel.EnumFriendFight)param[1];
			// <>c__DisplayClass190_0.friendId
			int friendId = (int)param[2];
			if (friendId < 1)
			{
				return;
			}
			string friendName = param[3] as string;
			switch (enumFriendFight)
			{
			case FriendModel.EnumFriendFight.ChooseEnd:
				if (friendId == Singleton<PlayerModel>.Ref().AccountInfo.userId)
				{
					Singleton<FriendController>.Ref().ShowFriendLineupWaitDialog(friendId, friendName, OnRefusedFighting, OnCanceledFighting);
				}
				break;
			case FriendModel.EnumFriendFight.ChooseStart:
				LayerManager.CloseLayerJustName(new Intent(LayerType.FriendSendFightDialogLayer), true);
				LayerManager.CloseLayerJustName(new Intent(LayerType.FriendReceiveFightDialogLayer), true);
				switch (chooseBattleType)
				{
				case 11: // ArenaVs
				case 14: // Psw_ArenaVs
				case 16: // Arena2Vs
				case 17: // Psw_Arena2Vs
					Singleton<FriendController>.Ref().chooseItemIdx = Singleton<TeamLineupModel>.Ref().GetCurTeamLineup().id;
					Singleton<FriendController>.Ref().OnReq1914(friendId);
					break;
				default:
					Singleton<TeamLineupModel>.Ref().SwitchTeamLineupByBattleType(1);
					Singleton<FriendController>.Ref().enemyId = friendId;
					Singleton<TeamLineupController>.Ref().ShowTeamLineupChooseDialog(TeamLineupModel.TeamLineupChooseType.Exchange, delegate
					{
						OnSelectedLineup(friendId);
					}, delegate
					{
						OnRefusedFighting(friendId);
					}, "");
					break;
				}
				break;
			case FriendModel.EnumFriendFight.Revice:
			{
				string avatarId = (string)param[4];
				Singleton<FriendController>.Ref().ShowFriendReceiveFightDialog(friendId, friendName, avatarId);
				break;
			}
			}
		}

		private static void OnSelectedLineup(int friendId)
		{
			LayerManager.CloseLayerByName(new Intent(LayerType.TeamLineupChooseDialog));
			Singleton<FriendController>.Ref().chooseItemIdx = Singleton<TeamLineupModel>.Ref().GetCurTeamLineup().id;
			Singleton<FriendController>.Ref().OnReq1914(friendId);
		}

		private static void OnRefusedFighting(int friendId)
		{
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_44"));
			Singleton<FriendController>.Ref().OnReq1912(friendId, 2);
		}

		private static void OnCanceledFighting(int friendId)
		{
			Singleton<FriendController>.Ref().OnReq1911(friendId, 2);
		}

		public void OnReq3101(int status, int pwd, Action<AddField> action = null)
		{
			request3101 request = new request3101();
			request.Op = status;
			request.Pwd = pwd;
			_pBNetMgr.SendMessage(PID3101, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp3101(AddField extMessage, Stream stream)
		{
			response3101 response = response3101.Parser.ParseFrom(stream);
			if (response.Result == 1)
			{
				Singleton<FriendController>.Ref().ShowFriendSendPasswordWaitDialog(response.Pwd, response.TimeOut);
			}
			else if (response.Result == 2)
			{
				choosePwd = response.Pwd;
				choosePwdFrind = _friendModel.ParseFriend(response.Player);
				Singleton<FriendController>.Ref().ShowFriendMatching(response.Pwd, choosePwdFrind);
			}
			else if (response.Result == 3)
			{
				Singleton<FriendController>.Ref().ShowFriendPassWordMatch();
			}
			return true;
		}

		public void OnReq3102(int userid, int pwd, Action<AddField> action = null)
		{
			request3102 request = new request3102();
			request.TargetUserId = userid;
			request.Pwd = pwd;
			request.BattleType = chooseBattleType;
			_pBNetMgr.SendMessage(PID3102, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp3102(AddField extMessage, Stream stream)
		{
			response3102 response = response3102.Parser.ParseFrom(stream);
			if (response.Result != 1)
			{
				if (response.Result == 2)
				{
					GoBackFriendMatching();
				}
				else if (response.Result == 3)
				{
					ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_101"));
					LayerManager.CloseLayerJustName(new Intent(LayerType.FriendSendFightDialogLayer), true);
					Singleton<FriendController>.Ref().ShowFriendPassWordMatch();
				}
			}
			return true;
		}

		public void OnReq3103(int userid, Action<AddField> action = null)
		{
			request3103 request = new request3103();
			request.TargetUserId = userid;
			_pBNetMgr.SendMessage(PID3103, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp3103(AddField extMessage, Stream stream)
		{
			response3103 response = response3103.Parser.ParseFrom(stream);
			if (choosePwdFrind != null && choosePwdFrind.friendID == response.UserId)
			{
				choosePwdFrind.status = (Constant.EnumGameModelType)response.Status;
				UITools.DispatchMessage("FriendController.RefreshPwdFriendEvent", choosePwdFrind);
			}
			return true;
		}

		public void GoBackFriendMatching()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.FriendSendFightDialogLayer), true);
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_110"));
			if (choosePwdFrind != null)
			{
				Singleton<FriendController>.Ref().ShowFriendMatching(choosePwd, choosePwdFrind);
			}
		}

		public void ShowBattleResultRequestFriendDialog(int friendID)
		{
			int friendMaxNumber = 0;
			int friendRecommendation = 0;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("friendMaxNumber").value, out friendMaxNumber);
			int.TryParse(LoadConfigMgr.GetGlobalConfig("friendRecommendation").value, out friendRecommendation);
			if (PlayerPrefs.GetInt(string.Format("{0}_{1}", "BattleResultRequestFriendKey", Singleton<PlayerModel>.Ref().AccountInfo.userId), 0) != 0)
			{
				return;
			}
			if (Singleton<FriendModel>.Ref().GetAllFriendNum() >= friendRecommendation)
			{
				return;
			}
			if (Singleton<FriendModel>.Ref().Find(FriendModel.EnumFriendType.Friend, friendID) != null)
			{
				return;
			}
			FriendModel.Friend friend = Singleton<FriendModel>.Ref().FindById(friendID);
			if (friend != null && friend.friendCount < friendMaxNumber && Singleton<FriendModel>.Ref().GetAllFriendNum() < friendMaxNumber)
			{
				AssetBundleManager.Instance.LoadAssetBundle("assets/hotres/ui/ui_lobby.bundle");
				Intent intent = new Intent(LayerType.FriendBattleRequest);
				intent.SetAction(18);
				intent.PutExtras(new Bundle().PutInt("friendID", friendID));
				LayerManager.ShowLayer(intent);
			}
		}
	}
}

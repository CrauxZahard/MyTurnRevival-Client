// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIOfficialCircleLayer). All methods ported, incl. the .ctor field
// initializer (_type = Official), <CreateLoopListViewCo>d__21 as a yield iterator and the <>c__DisplayClass25_0
// predicate as a lambda.
using Tools;
using System;
using System.Collections;
using System.Collections.Generic;
using Game.Controller;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using SuperScrollView;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_FriendGroup_OfficialCircle_Prefab")]
	public class UIOfficialCircleLayer : UIView<UIOfficialCircleLayer>
	{
		public LoopListView LoopListView;

		public PullToRefreshAndClickToLoadMoreView PullToRefreshAndClickToLoadMoreView;

		public GameObject EmptyListObj;

		private const int MaxItemsPerPage = 30;

		private const string MomentItem = "MomentItem";

		private MomentModel.CircleType _type = MomentModel.CircleType.Official;

		private MomentModel _momentModel;

		private FriendController _friendController;

		private int _pageIndex;

		private Action _onRequestRefreshDataListFinished;

		private Action _onRequestLoadMoreDataListFinished;

		protected bool _initialized;

		private MomentModel.Moments momentModel
		{
			get
			{
				return _momentModel?.Get(_type);
			}
		}

		private int MaxViewItemCount
		{
			get
			{
				return GetTotalItemDataCount() + (HasMoreData() ? 2 : 1);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_friendController = Singleton<FriendController>.Ref();
			_momentModel = Singleton<MomentModel>.Ref();
			CreateLoopListViewAsync();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			StopCoroutine("CreateLoopListViewCo");
			if (momentModel != null)
			{
				momentModel.Clear();
			}
			_friendController = null;
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Moments);
			if (_initialized)
			{
				RequestRefreshDataList(null);
			}
		}

		public override void OnResume()
		{
			base.OnResume();
			if (LayerManager.OnExitLayerName(new Intent(LayerType.FriendGroupInviteFight)))
			{
				return;
			}
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Moments);
		}

		public override void OnLeave()
		{
			base.OnLeave();
			_pageIndex = 0;
		}

		private void InitUI()
		{
			CreateLoopListViewAsync();
		}

		private void CreateLoopListViewAsync()
		{
			StopCoroutine("CreateLoopListViewCo");
			StartCoroutine("CreateLoopListViewCo");
		}

		private IEnumerator CreateLoopListViewCo()
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			CreateLoopListView();
			RequestRefreshDataList(null);
			_initialized = true;
		}

		private void CreateLoopListView()
		{
			PullToRefreshAndClickToLoadMoreView.Init(GetTotalItemDataCount, HasMoreData, RequestRefreshDataList, RequestLoadMoreDataList);
			UITools.InitListView(LoopListView, MaxViewItemCount, OnGetItemByIndex);
			OnReqPlayerNameProto();
		}

		private void OnReqPlayerNameProto()
		{
			// unlike UIMomentsLayer, only the reviewers are asked for (the publishers are the official accounts)
			List<int> userIds = new List<int>();
			for (int i = 0; i < momentModel.Count; i++)
			{
				MomentModel.MomentBaseModel moment = momentModel.Get(i);
				if (moment is MomentModel.FightModel || moment is MomentModel.TweetModel || moment is MomentModel.SwapInfoModel)
				{
					foreach (MomentModel.Reply reply in moment.Replys)
					{
						ExistSameUserId(ref userIds, reply.ReviewerId);
					}
				}
			}
			PlayerNameFactory.OnReqProtePlayerName(userIds);
		}

		private List<string> GetTweetlistByUserId(int userId)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < momentModel.Count; i++)
			{
				MomentModel.MomentBaseModel moment = momentModel.Get(i);
				if ((moment is MomentModel.FightModel || moment is MomentModel.TweetModel || moment is MomentModel.SwapInfoModel) && ExistSameUserId(userId, moment.PublisherId, moment.Replys))
				{
					list.Add(moment.TweetId);
				}
			}
			return list;
		}

		private bool ExistSameUserId(int userId, int pulishId, List<MomentModel.Reply> replays)
		{
			if (userId == pulishId)
			{
				return true;
			}
			return replays.Exists((MomentModel.Reply r) => r.ReviewerId == userId);
		}

		private void ExistSameUserId(ref List<int> userIds, int userId)
		{
			if (!userIds.Contains(userId) && Singleton<PlayerNameModel>.Ref().GetPlayerNameData(userId) == null)
			{
				userIds.Add(userId);
			}
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			if (index < 0 || index >= MaxViewItemCount)
			{
				return null;
			}
			LoopListViewItem item = PullToRefreshAndClickToLoadMoreView.OnGetItemByIndex(listView, index);
			if (item != null)
			{
				return item;
			}
			MomentModel.MomentBaseModel moment = momentModel.Get(index - 1);
			if (moment == null)
			{
				return null;
			}
			if (moment is MomentModel.OfficicalTweetModel)
			{
				item = listView.NewListViewItem("MomentItem");
				UIOfficialCircleMomentItem momentItem = item.GetComponent<UIOfficialCircleMomentItem>();
				momentItem.CircleType = _type;
				momentItem.Moment = moment as MomentModel.OfficicalTweetModel;
			}
			// (any other moment type leaves item null here and throws, as in the original)
			if (!item.IsInitHandlerCalled)
			{
				item.IsInitHandlerCalled = true;
			}
			return item;
		}

		private void SetEmptyList(bool empty)
		{
			if (EmptyListObj.activeSelf != empty)
			{
				EmptyListObj.SetActive(empty);
			}
		}

		private int GetTotalItemDataCount()
		{
			if (momentModel == null)
			{
				return 0;
			}
			return momentModel.Count;
		}

		private bool HasMoreData()
		{
			if (momentModel == null)
			{
				return false;
			}
			return momentModel.Count < momentModel.Total;
		}

		private void RequestRefreshDataList(Action onFinished)
		{
			_pageIndex = 0;
			_onRequestRefreshDataListFinished = onFinished;
			_friendController.OnReq1933(0, false, _type);
		}

		private void RequestLoadMoreDataList(Action onFinished)
		{
			int pageIndex = momentModel.PageIndex + 1;
			_onRequestLoadMoreDataListFinished = onFinished;
			_pageIndex = pageIndex;
			_friendController.OnReq1933(_pageIndex, false, _type);
		}

		[EventMethod("FriendController.AddMomentEvent")]
		private void OnAddMomentEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (MomentModel.CircleType)param[0] != MomentModel.CircleType.Official)
			{
				return;
			}
			SetEmptyList(false);
			UITools.RefreshListView(LoopListView, MaxViewItemCount);
			OnReqPlayerNameProto();
		}

		[EventMethod("FriendController.RefreshMomentListEvent")]
		private void OnRefreshMomentListEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (MomentModel.CircleType)param[0] != MomentModel.CircleType.Official)
			{
				return;
			}
			SetEmptyList(GetTotalItemDataCount() < 1);
			if (_onRequestRefreshDataListFinished != null)
			{
				_onRequestRefreshDataListFinished();
			}
			else
			{
				UITools.RefreshListView(LoopListView, MaxViewItemCount, true);
				OnReqPlayerNameProto();
			}
			// the official circle is read: clear its red point
			if (Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.Officered) >= 1)
			{
				Singleton<RedPointController>.Ref().OnSyncStateRedPosProto(RedPosType.Officered);
			}
		}

		[EventMethod("FriendController.LoadMoreMomentsEvent")]
		private void OnLoadMoreMomentsEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (MomentModel.CircleType)param[0] != MomentModel.CircleType.Official)
			{
				return;
			}
			if (_onRequestLoadMoreDataListFinished != null)
			{
				_onRequestLoadMoreDataListFinished();
			}
		}

		[EventMethod("FriendController.RemoveMomentEvent")]
		private void OnRemoveMomentEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (MomentModel.CircleType)param[0] != MomentModel.CircleType.Official)
			{
				return;
			}
			SetEmptyList(GetTotalItemDataCount() < 1);
			UITools.RefreshListView(LoopListView, MaxViewItemCount);
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UISocialBaseView incl. <InitSocialItemListViewCo>d__19 as a yield
// iterator). All methods ported. Note: OnDestroy stops "CreateLoopListViewCo" (not "InitSocialItemListViewCo") as in
// the original; ReqPlayerNameProto is empty in the original; InitLoopListView ignores resPos as in the original.
using Tools;
using System;
using System.Collections;
using Game.Controller;
using Game.Model;
using Game.UI.UIMgr;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UISocialBaseView : UIView<UISocialBaseView>, IUISocialBaseView
	{
		public LoopListView LoopListView;

		public PullToRefreshAndClickToLoadMoreView PullToRefreshAndClickToLoadMoreView;

		public GameObject EmptyListObj;

		public Text TotalTxt;

		public SocialModel.SocialType Type;

		private const string SOCIAL_GROUP_ITEM = "UI_Social_Group_Item";

		protected SocialModel _socialModel;

		protected FriendController _friendController;

		protected int _pageIndex;

		protected Action _onRequestRefreshDataListFinished;

		protected Action _onRequestLoadMoreDataListFinished;

		private SocialModel.Socials socialModel
		{
			get
			{
				if (_socialModel == null)
				{
					return null;
				}
				return _socialModel.Get(Type);
			}
		}

		public abstract string TotalItemsFormat { get; }

		private int MaxViewItemCount
		{
			get
			{
				return (ItemCount + 1) / 2 + (HasMoreData() ? 2 : 1);
			}
		}

		private int ItemCount
		{
			get
			{
				if (socialModel == null)
				{
					return 0;
				}
				return socialModel.Count;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_socialModel = Singleton<SocialModel>.Ref();
			_friendController = Singleton<FriendController>.Ref();
			InitUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			StopCoroutine("CreateLoopListViewCo");
			_socialModel = null;
			_friendController = null;
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Friend, null);
		}

		private void InitSocialItemListViewAsync()
		{
			StopCoroutine("InitSocialItemListViewCo");
			StartCoroutine("InitSocialItemListViewCo");
		}

		private IEnumerator InitSocialItemListViewCo()
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			InitLoopListView(false);
			RequestRefreshDataList(null);
		}

		private void InitUI()
		{
			int itemCount = ItemCount;
			SetTotalTxt(itemCount);
			SetEmptyList(itemCount < 1);
			InitSocialItemListViewAsync();
		}

		private void InitLoopListView(bool resPos = false)
		{
			PullToRefreshAndClickToLoadMoreView.Init(GetTotalItemDataCount, HasMoreData, RequestRefreshDataList, RequestLoadMoreDataList);
			UITools.InitListView(LoopListView, MaxViewItemCount, OnGetItemByIndex, null);
		}

		private void ReqPlayerNameProto()
		{
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			if (index < 0 || index >= MaxViewItemCount)
			{
				return null;
			}
			LoopListViewItem loopListViewItem = PullToRefreshAndClickToLoadMoreView.OnGetItemByIndex(listView, index);
			if (loopListViewItem != null)
			{
				return loopListViewItem;
			}
			int startIndex = index * 2 - 2;
			int length = Mathf.Min(ItemCount - startIndex, 2);
			loopListViewItem = listView.NewListViewItem("UI_Social_Group_Item");
			if (loopListViewItem != null)
			{
				(loopListViewItem as UISocialGroupItem).Init(startIndex, length);
			}
			return loopListViewItem;
		}

		private void SetEmptyList(bool empty)
		{
			if (EmptyListObj.activeSelf != empty)
			{
				EmptyListObj.SetActive(empty);
			}
		}

		private void SetTotalTxt(int total)
		{
			if (TotalTxt != null)
			{
				TotalTxt.text = string.Format(TotalItemsFormat, total);
			}
		}

		private int GetTotalItemDataCount()
		{
			return (ItemCount + 1) / 2;
		}

		private bool HasMoreData()
		{
			if (socialModel == null)
			{
				return false;
			}
			return socialModel.Count < socialModel.Total;
		}

		private void RequestRefreshDataList(Action onFinished)
		{
			_pageIndex = 0;
			_onRequestRefreshDataListFinished = onFinished;
			_friendController.OnReq1972(0, Type, null);
		}

		private void RequestLoadMoreDataList(Action onFinished)
		{
			SocialModel.Socials socials = socialModel;
			if (socials != null)
			{
				_onRequestLoadMoreDataListFinished = onFinished;
				_pageIndex = socials.PageIndex + 1;
				_friendController.OnReq1972(_pageIndex, Type, null);
			}
		}

		[EventMethod("FriendController.RefreshSocialListEvent")]
		private void OnRefreshSocialListEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (SocialModel.SocialType)param[0] != Type)
			{
				return;
			}
			int itemCount = ItemCount;
			SetTotalTxt(itemCount);
			SetEmptyList(itemCount < 1);
			if (_onRequestRefreshDataListFinished != null)
			{
				_onRequestRefreshDataListFinished();
			}
			else
			{
				UITools.RefreshListView(LoopListView, MaxViewItemCount, true);
			}
		}

		[EventMethod("FriendController.LoadMoreSocialsEvent")]
		private void OnLoadMoreSocialsEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (SocialModel.SocialType)param[0] != Type)
			{
				return;
			}
			if (_onRequestLoadMoreDataListFinished != null)
			{
				_onRequestLoadMoreDataListFinished();
			}
		}

		[EventMethod("FriendController.AddSocialEvent")]
		private void OnAddSocialEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (SocialModel.SocialType)param[0] != Type)
			{
				return;
			}
			SetTotalTxt(ItemCount);
			SetEmptyList(false);
			UITools.RefreshListView(LoopListView, MaxViewItemCount, false);
		}

		[EventMethod("FriendController.RemoveSocialEvent")]
		private void OnRemoveSocialEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (SocialModel.SocialType)param[0] != Type)
			{
				return;
			}
			int itemCount = ItemCount;
			SetTotalTxt(itemCount);
			SetEmptyList(itemCount < 1);
			UITools.RefreshListView(LoopListView, MaxViewItemCount, false);
		}
	}
}

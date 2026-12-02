// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardCommentView). All methods ported (incl. ctor field initializers).
using System;
using System.Collections.Generic;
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
	[UIViewPath("UI_Lobby_Card_Comments_View")]
	public class UICardCommentView : UIView<UICardCommentView>
	{
		public const string MyCommentFoldStateChangedEvent = "UICardCommentView.MyCommentFoldStateChangedEvent";

		public Canvas CommentViewCanvas;

		public LoopListView LoopListView;

		public PullToLoadMoreView PullToLoadMoreView;

		public UICardCommentDetailView UICardCommentDetailView;

		public GameObject DetailView;

		public GameObject EmptyListObj;

		public GameObject CommentListObj;

		public Text SearchTypeTxt;

		public ToggleButton MyCommentToggleButton;

		public Text MyCommentButtonTxt;

		public Color NormalColor = Color.gray;

		public Color HighlightColor = Color.white;

		private const string UI_CARD_COMMENT_ITEM = "UI_Card_Comment_Item";

		private CardModel.BaseCard _baseCard;

		private CardCommentModel _cardCommentModel;

		private int _pageIndex;

		private CardCommentType _searchType = CardCommentType.History;

		private Action _onRequestLoadMoreDataListFinished;

		private int CardId
		{
			get
			{
				if (_baseCard == null)
				{
					return 0;
				}
				return _baseCard.id;
			}
		}

		private int MaxViewItemCount
		{
			get
			{
				return ((_cardCommentModel != null) ? _cardCommentModel.Count : 0) + (HasMoreData() ? 1 : 0);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Init();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_baseCard = (bundle != null) ? bundle.GetObject<CardModel.BaseCard>("BaseCardKey") : null;
			Reset();
			SetEmptyList(true);
			RequestMyComment();
			RequestRefreshDataList();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_baseCard = null;
			_cardCommentModel = null;
			Singleton<CardCommentModel>.Ref().Clear();
		}

		private void Init()
		{
			_cardCommentModel = Singleton<CardCommentModel>.Ref();
			PullToLoadMoreView.Init(GetTotalItemDataCount, HasMoreData, RequestLoadMoreDataList);
			UITools.InitListView(LoopListView, 0, OnGetItemByIndex);
			CommentListObj.SetActive(false);
			BaseLayer layer = LayerManager.GetLayer<BaseLayer>(LayerManager.GetCurLayerIntent().LayerType);
			CommentViewCanvas.sortingOrder = (layer ? (layer.GetComponent<Canvas>().sortingOrder + 4) : 0);
			SetSearchTypeTxt();
			OnReqPlayerNameProto();
		}

		private void Reset()
		{
			DetailView.SetActive(false);
			MyCommentToggleButton.isOn = false;
			MyCommentToggleButton.PlayToggleEffect();
			SetMyCommentTxt(false);
			SetMyCommentTxtHighlighted(false);
		}

		private void OnReqPlayerNameProto()
		{
			List<int> userIds = new List<int>();
			for (int i = 0; i < _cardCommentModel.Count; i++)
			{
				CardCommentModel.CardCommentItem comment = _cardCommentModel.Get(i);
				if (comment != null && comment.CommentId >= 10000 && !userIds.Contains(comment.CommentId) && Singleton<PlayerNameModel>.Ref().GetPlayerNameData(comment.CommentId) == null)
				{
					userIds.Add(comment.CommentId);
				}
			}
			PlayerNameFactory.OnReqProtePlayerName(userIds);
		}

		private void SetSearchTypeTxt()
		{
			string key;
			switch (_searchType)
			{
			case CardCommentType.CurMonth:
				key = "UI_Lobby_InfoContent_Prefab_20";
				break;
			case CardCommentType.Lastest:
				key = "UI_Lobby_InfoContent_Prefab_21";
				break;
			case CardCommentType.Friends:
				key = "UI_Lobby_InfoContent_Prefab_22";
				break;
			case CardCommentType.History:
				key = "UI_Lobby_InfoContent_Prefab_23";
				break;
			default:
				key = string.Empty;
				break;
			}
			SearchTypeTxt.text = LanguageMgr.LanguageUI(key);
		}

		private void SetMyCommentTxt(bool editable)
		{
			MyCommentButtonTxt.text = LanguageMgr.LanguageUI(editable ? "UI_Lobby_InfoContent_Prefab_17" : "UI_Lobby_InfoContent_Prefab_18");
		}

		private void SetMyCommentTxtHighlighted(bool highlighted = true)
		{
			MyCommentButtonTxt.color = (highlighted ? HighlightColor : NormalColor);
		}

		public static void ShowPostCardCommentLayer(int cardId, string comment = "")
		{
			Intent intent = new Intent(LayerType.UI_Lobby_Post_Card_Comment);
			intent.SetAction(162);
			Bundle bundle = new Bundle();
			bundle.PutInt("CardId", cardId);
			bundle.PutString("Comment", comment);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			int count = (_cardCommentModel != null) ? _cardCommentModel.Count : 0;
			bool hasMoreData = HasMoreData();
			// the original rejects only index > count + more (not >=)
			if (index < 0 || count + (hasMoreData ? 1 : 0) < index)
			{
				return null;
			}
			LoopListViewItem item = PullToLoadMoreView.OnGetItemByIndex(listView, index);
			if (item != null)
			{
				return item;
			}
			CardCommentModel.CardCommentItem comment = _cardCommentModel.Get(index);
			if (comment == null)
			{
				return item;
			}
			LoopListViewItem newItem = listView.NewListViewItem("UI_Card_Comment_Item");
			newItem.GetComponent<UICardCommentItem>().Init(CardId, comment);
			return newItem;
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
			if (_cardCommentModel == null)
			{
				return 0;
			}
			return _cardCommentModel.Count;
		}

		private bool HasMoreData()
		{
			return _cardCommentModel.HasMoreData;
		}

		private void RequestLoadMoreDataList(Action onFinished)
		{
			_onRequestLoadMoreDataListFinished = onFinished;
			_pageIndex = _cardCommentModel.PageIndex + 1;
			Singleton<CardController>.Ref().OnReq4005(CardId, _searchType, _pageIndex);
		}

		private void RequestRefreshDataList()
		{
			_pageIndex = 0;
			Singleton<CardController>.Ref().OnReq4005(CardId, _searchType, _pageIndex);
		}

		private void RequestMyComment()
		{
			CardCommentModel.CardCommentItem myComment = _cardCommentModel.MyComment(CardId);
			SetMyCommentTxt(myComment != null);
			if (myComment == null)
			{
				Singleton<CardController>.Ref().OnReq4003(CardId);
			}
		}

		public void OnSearchTypeChanged()
		{
			_searchType = (_searchType == CardCommentType.History) ? CardCommentType.CurMonth : (_searchType + 1);
			SetSearchTypeTxt();
			RequestRefreshDataList();
		}

		public void OnEditMyCommentClicked()
		{
			CardCommentModel.CardCommentItem myComment = _cardCommentModel.MyComment(CardId);
			if (myComment != null)
			{
				DetailView.SetActive(true);
				UICardCommentDetailView.Init(CardId, myComment);
			}
			else
			{
				ShowPostCardCommentLayer(CardId, "");
			}
		}

		public void OnMyCommentFoldStateChanged(ToggleButton toggleButton)
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			CardCommentModel.CardCommentItem myComment = _cardCommentModel.MyComment(CardId);
			if (toggleButton.isOn)
			{
				if (myComment != null)
				{
					DetailView.SetActive(true);
					UICardCommentDetailView.Init(CardId, myComment);
				}
				else
				{
					toggleButton.isOn = false;
					ShowPostCardCommentLayer(CardId, "");
				}
			}
			else
			{
				DetailView.SetActive(false);
			}
			SetMyCommentTxtHighlighted(toggleButton.isOn);
			if (myComment != null)
			{
				UITools.DispatchMessage("UICardCommentView.MyCommentFoldStateChangedEvent", toggleButton.isOn, CardId, myComment);
			}
		}

		[EventMethod("CardController.RefreshCommentListEvent")]
		private void OnRefreshCommentListEvent(params object[] param)
		{
			// param[0] (card id) and param[1] (search type) are only bounds-checked by the original
			_ = param[0];
			_ = param[1];
			bool resetPos = param.Length < 3 || (bool)param[2];
			bool hasComments = _cardCommentModel != null && _cardCommentModel.Count > 0;
			SetEmptyList(!hasComments);
			CommentListObj.SetActive(hasComments);
			UITools.RefreshListView(LoopListView, MaxViewItemCount, resetPos);
			OnReqPlayerNameProto();
		}

		[EventMethod("CardController.LoadMoreCommentsEvent")]
		private void OnLoadMoreCommentsEvent(params object[] param)
		{
			bool hasComments = _cardCommentModel != null && _cardCommentModel.Count > 0;
			SetEmptyList(!hasComments);
			CommentListObj.SetActive(hasComments);
			if (_onRequestLoadMoreDataListFinished != null)
			{
				_onRequestLoadMoreDataListFinished();
			}
		}

		[EventMethod("CardController.PostCommentSucceedEvent")]
		private void OnPostCommentSucceedEvent(params object[] param)
		{
			if (param == null || param.Length < 2)
			{
				return;
			}
			int cardId = (int)param[0];
			_ = param[1];
			if (CardId == cardId)
			{
				SetMyCommentTxt(true);
				OnRefreshCommentListEvent(CardId, _searchType);
				MyCommentToggleButton.isOn = true;
				OnMyCommentFoldStateChanged(MyCommentToggleButton);
			}
		}

		[EventMethod("CardController.QueryMyCommentEvent")]
		private void OnQueryMyCommentEvent(params object[] param)
		{
			if (param == null || param.Length < 2)
			{
				return;
			}
			int cardId = (int)param[0];
			CardCommentModel.CardCommentItem comment = param[1] as CardCommentModel.CardCommentItem;
			if (CardId == cardId)
			{
				SetMyCommentTxt(comment != null);
			}
		}

		[EventMethod("CardController.RemoveCardComment")]
		private void OnRemoveCardComment(params object[] param)
		{
			int index = (param != null && param.Length >= 3) ? ((int)param[2]) : (-1);
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_InfoContent_Prefab_25"));
			DetailView.SetActive(false);
			MyCommentToggleButton.isOn = false;
			MyCommentToggleButton.PlayToggleEffect();
			SetMyCommentTxt(false);
			SetMyCommentTxtHighlighted(false);
			if (index != -1)
			{
				OnRefreshCommentListEvent(CardId, _searchType, false);
			}
		}

		[EventMethod("UICardCommentItem.FoldStateChangedEvent")]
		private void OnFoldStateChangedEvent(params object[] param)
		{
			if (param == null || param.Length < 3)
			{
				return;
			}
			bool isOn = (bool)param[0];
			int cardId = (int)param[1];
			CardCommentModel.CardCommentItem comment = param[2] as CardCommentModel.CardCommentItem;
			DetailView.SetActive(isOn);
			if (isOn)
			{
				UICardCommentDetailView.Init(cardId, comment);
			}
			if (comment != null && CardId == cardId)
			{
				bool mine = isOn && comment.CommentId == Singleton<PlayerModel>.Ref().AccountInfo.userId;
				if (mine != MyCommentToggleButton.isOn)
				{
					MyCommentToggleButton.isOn = mine;
					MyCommentToggleButton.PlayToggleEffect();
					SetMyCommentTxtHighlighted(mine);
				}
			}
		}

		[EventMethod("FriendController.SearchSocialEvent")]
		private void OnSearchSocialEvent(params object[] param)
		{
			if (param != null && param.Length != 0 && param[0] is SocialModel.Social social)
			{
				Singleton<FriendController>.Ref().ShowSocialInfoDialog(social);
			}
		}
	}
}

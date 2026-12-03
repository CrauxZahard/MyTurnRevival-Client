// Ported from the 2.1 arm64 build (Game.UI.Logic.UIDrawCardRecordsLayer). All methods ported. Revival: none needed.
using Game.Controller;
using Game.Manager;
using Tools;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIDrawCardRecordsLayer : BaseLayer
	{
		public enum PagingDirection
		{
			Previous = 0,
			Next = 1
		}

		public const string CardPoolTypeKey = "CardPoolType";

		public Image Background;

		public Transform TopBarsTrans;

		public UITabGroup UITabGroup;

		public RectTransform HighlightTrans;

		public UIDrawCardRecordItem[] RecordItems;

		public GameObject EmptyObj;

		public Text PageTxt;

		public Button PreviousButton;

		public Image PreviousArrowIcon;

		public Button NextButton;

		public Image NextArrowIcon;

		public float DisabledAlpha = 0.3019608f;

		private const int MaxItemsPerPage = 50;

		private const int MaxVisibleItemsPerPage = 10;

		private DrawCardRecordModel _drawCardRecordModel;

		private int _pageIndex;

		private int _cardPoolType;

		private UIMainUITopBars _topBars;

		private const string BACKGROUND_ASSET_PATH = "SglPic_Bg_UniversalDrawCard";

		private void Awake()
		{
			_drawCardRecordModel = Singleton<DrawCardRecordModel>.Ref();
			InitUI();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			int tabIndex = (extras != null) ? extras.GetInt("CardPoolType") : 2;
			RefreshRecordList();
			if (UITabGroup != null)
			{
				UITabGroup.SelectTabEntry(tabIndex);
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			Singleton<CardCommentModel>.Ref().Clear();
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
		}

		private void InitUI()
		{
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopBarsTrans, LanguageMgr.LanguageUI("UI_Lobby_DrawCardLayer_Prefab_16"), (UIMainUITopBars.StateMask)72);
			}
			InitUITabGroup();
			LoadBackground();
		}

		private void RefreshRecordList()
		{
			EmptyObj.SetActive(GetPageCount() < 1);
			for (int i = 0; i < MaxVisibleItemsPerPage; i++)
			{
				UIDrawCardRecordItem item = RecordItems[i];
				DrawCardRecordModel.DrawCardRecordItem record = _drawCardRecordModel.Get(_pageIndex * MaxVisibleItemsPerPage + i);
				item.record = record; // Reset() + Init(record)
			}
		}

		private void InitUITabGroup()
		{
			if (UITabGroup != null)
			{
				System.Array.ForEach(UITabGroup.GetComponentsInChildren<UITabEntry>(), delegate(UITabEntry entry)
				{
					entry.OnSelected = OnTabSelected;
					UITabGroup.AddEntry(entry);
				});
			}
		}

		private void OnTabSelected(UITabEntry entry)
		{
			if (_cardPoolType != entry.TabIndex)
			{
				_cardPoolType = entry.TabIndex;
				RequestRefreshDataList();
				OnTabEntryHighlight();
				SetPage(1);
				SetPageButtonEnabled(PagingDirection.Previous, false);
				SetPageButtonEnabled(PagingDirection.Next, false);
			}
		}

		private void OnTabEntryHighlight()
		{
			UITabEntry entry = UITabGroup.GetEntry(_cardPoolType);
			if (entry != null)
			{
				Transform parent = entry.GetComponent<Transform>();
				if (HighlightTrans != null)
				{
					UITools.AddChildToParent(parent, HighlightTrans);
					HighlightTrans.SetAsFirstSibling();
				}
			}
		}

		private void OnPageStateChanged(int pageCount)
		{
			SetPage(Mathf.Clamp(_pageIndex + 1, 1, Mathf.Max(1, pageCount)));
			SetPageButtonEnabled(PagingDirection.Previous, _pageIndex > 0);
			SetPageButtonEnabled(PagingDirection.Next, _pageIndex < pageCount - 1);
			RefreshRecordList();
		}

		private void SetPage(int pageNum)
		{
			if (PageTxt != null)
			{
				PageTxt.text = pageNum.ToString();
			}
		}

		private void SetPageButtonEnabled(PagingDirection pagingDir, bool enabled = true)
		{
			Image arrowIcon;
			if (pagingDir == PagingDirection.Next)
			{
				if (NextButton != null)
				{
					NextButton.enabled = enabled;
				}
				if (!(NextArrowIcon != null))
				{
					return;
				}
				arrowIcon = NextArrowIcon;
			}
			else
			{
				if (PreviousButton != null)
				{
					PreviousButton.enabled = enabled;
				}
				if (!(PreviousArrowIcon != null))
				{
					return;
				}
				arrowIcon = PreviousArrowIcon;
			}
			arrowIcon.CrossFadeAlpha(enabled ? 1f : DisabledAlpha, 0f, true);
		}

		private void LoadBackground()
		{
			if (Background != null)
			{
				Background.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(BACKGROUND_ASSET_PATH));
			}
		}

		private int GetTotalItemDataCount()
		{
			if (_drawCardRecordModel == null)
			{
				return 0;
			}
			return _drawCardRecordModel.Count;
		}

		private int GetPageCount()
		{
			if (_drawCardRecordModel == null)
			{
				return 0;
			}
			return (_drawCardRecordModel.Total + MaxVisibleItemsPerPage - 1) / MaxVisibleItemsPerPage;
		}

		private bool HasMoreData()
		{
			if (_drawCardRecordModel == null)
			{
				return false;
			}
			return _drawCardRecordModel.HasMoreData;
		}

		private bool NeedLoadMore()
		{
			if (_drawCardRecordModel != null && _drawCardRecordModel.HasMoreData)
			{
				return _pageIndex + 1 == (_drawCardRecordModel.PageIndex * MaxItemsPerPage + MaxItemsPerPage) / MaxVisibleItemsPerPage;
			}
			return false;
		}

		private void RequestRefreshDataList()
		{
			_pageIndex = 0;
			Singleton<ShopController>.Ref().OnReq1716(_cardPoolType, _pageIndex);
		}

		private void RequestLoadMoreDataList()
		{
			_pageIndex++;
			Singleton<ShopController>.Ref().OnReq1716(_cardPoolType, _drawCardRecordModel.PageIndex + 1);
		}

		public void OnPreviousButtonClicked()
		{
			if (_pageIndex - 1 >= 0)
			{
				_pageIndex--;
				OnPageStateChanged(GetPageCount());
				RefreshRecordList();
			}
		}

		public void OnNextButtonClicked()
		{
			if (NeedLoadMore())
			{
				RequestLoadMoreDataList();
				return;
			}
			_pageIndex++;
			OnPageStateChanged(GetPageCount());
			RefreshRecordList();
		}

		[EventMethod("ShopController.RefreshDrawCardRecordListEvent")]
		private void OnRefreshDrawCardRecordListEvent(params object[] param)
		{
			// param[0]: card pool type (unused), param[1]: total record count.
			OnPageStateChanged(((int)param[1] + MaxVisibleItemsPerPage - 1) / MaxVisibleItemsPerPage);
		}

		[EventMethod("ShopController.LoadMoreDrawCardRecordEvent")]
		private void OnLoadMoreDrawCardRecordEvent(params object[] param)
		{
			OnPageStateChanged(((int)param[1] + MaxVisibleItemsPerPage - 1) / MaxVisibleItemsPerPage);
		}
	}
}

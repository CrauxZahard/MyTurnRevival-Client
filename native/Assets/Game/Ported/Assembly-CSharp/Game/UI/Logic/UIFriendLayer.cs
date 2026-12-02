// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendLayer). All methods ported (incl. the
// InitFriendItemListViewCo iterator and the LoadBackgroundAsync closure).
using Tools;
using System.Collections;
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendLayer : BaseLayer
	{
		public Transform TopBarsTrans;

		public LoopListView LoopListView;

		public Image BackgroundImg;

		public GameObject EmptyListObj;

		public Transform Content;

		public Text IDTxt;

		public GameObject CallupButton;

		public GameObject CallupRedPoint;

		private const string BACKGROUND_ASSET_PATH = "SglPic_Friends_BgImg";

		private const string FRIEND_GROUP_ITEM = "UI_Friend_Group_Item";

		protected FriendModel _friendModel;

		private UIFriendSearch _friendSearch;

		private UIFriendCallup _friendCallup;

		private UIMainUITopBars _topBars;

		private int ItemCount
		{
			get
			{
				if (_friendModel._friends == null)
				{
					return 0;
				}
				return _friendModel._friends.Count;
			}
		}

		protected void Awake()
		{
			_friendModel = Singleton<FriendModel>.Ref();
			InitUI();
			Singleton<FriendController>.Ref().OnReq1956();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_friendModel = null;
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Friend);
			ReqPlayerNameProto();
		}

		public override void OnResume()
		{
			base.OnResume();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Friend);
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_friendSearch != null)
			{
				_friendSearch.OnLeave();
				_friendSearch.gameObject.SetActive(false);
			}
			if (_friendCallup != null)
			{
				_friendCallup.OnLeave();
				_friendCallup.gameObject.SetActive(false);
			}
		}

		private void InitFriendItemListViewAsync()
		{
			StopCoroutine("InitFriendItemListViewCo");
			StartCoroutine("InitFriendItemListViewCo");
		}

		private IEnumerator InitFriendItemListViewCo()
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			InitFriendItem(true);
		}

		private void InitUI()
		{
			LoadBackground();
			IDTxt.text = Singleton<PlayerModel>.Ref().AccountInfo.userId.ToString();
			SetCallupButtonState();
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopBarsTrans, LanguageMgr.LanguageUI("UI_Lobby_MainLayer_Prefab_7"), (UIMainUITopBars.StateMask)72, OnViewWillDismiss);
			}
			InitFriendItemListViewAsync();
			SetEmptyList(_friendModel.Count < 1);
		}

		private bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(705);
			return false;
		}

		private void InitFriendItem(bool resPos = false)
		{
			bool inited = LoopListView.IsListViewInited;
			int count = GetTotalItemDataCount();
			if (inited)
			{
				UITools.RefreshListView(LoopListView, count, resPos);
			}
			else
			{
				UITools.InitListView(LoopListView, count, OnGetItemByIndex);
			}
		}

		private void ReqPlayerNameProto()
		{
			if (_friendModel == null)
			{
				return;
			}
			List<int> userIds = new List<int>();
			foreach (FriendModel.Friend friend in _friendModel._friends)
			{
				if (friend.friendID >= 10000 && !userIds.Contains(friend.friendID))
				{
					userIds.Add(friend.friendID);
				}
			}
			PlayerNameFactory.OnReqProtePlayerName(userIds);
		}

		private void SetEmptyList(bool empty)
		{
			if (EmptyListObj.activeSelf != empty)
			{
				EmptyListObj.SetActive(empty);
			}
		}

		private void SetCallupButtonState()
		{
			int callUpSwitch = 0;
			if (CallupButton != null)
			{
				int.TryParse(LoadConfigMgr.GetGlobalConfig("CallUpSwitch").value, out callUpSwitch);
				CallupButton.SetActive(callUpSwitch == 1 && Singleton<CallupModel>.Ref().IsAwardsCollectable());
			}
			if (CallupRedPoint != null)
			{
				CallupRedPoint.SetActive(Singleton<CallupModel>.Ref().GetRedPointNum() > 0);
			}
		}

		private void LoadBackground()
		{
			BackgroundImg.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(BACKGROUND_ASSET_PATH));
		}

		private void LoadBackgroundAsync()
		{
			AssetBundleManager.Instance.LoadAssetAsync(LoadConfigMgr.GetResourceCode(BACKGROUND_ASSET_PATH), delegate(Sprite sprite)
			{
				if (sprite != null)
				{
					BackgroundImg.sprite = sprite;
				}
			});
		}

		private int GetTotalItemDataCount()
		{
			if (_friendModel._friends == null)
			{
				return 0;
			}
			return (_friendModel._friends.Count + 1) / 2;
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			if (index < 0 || index >= GetTotalItemDataCount())
			{
				return null;
			}
			int startIndex = index * 2;
			int length = Mathf.Min(ItemCount - startIndex, 2);
			LoopListViewItem item = listView.NewListViewItem(FRIEND_GROUP_ITEM);
			if (item != null)
			{
				(item as UIFriendGroupItem).Init(startIndex, length);
			}
			return item;
		}

		public void OnCopyClicked()
		{
			UniClipboard.SetText(IDTxt.text);
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_64"));
		}

		public void OnFriendSearchClicked()
		{
			if (_friendSearch == null)
			{
				_friendSearch = UIView<UIFriendSearch>.Load(Content);
			}
			_friendSearch.gameObject.SetActive(true);
			_friendSearch.OnEnter(null);
		}

		public void OnCallupClicked()
		{
			if (_friendCallup == null)
			{
				_friendCallup = UIView<UIFriendCallup>.Load(Content);
			}
			_friendCallup.gameObject.SetActive(true);
			_friendCallup.OnEnter(null);
		}

		public void OnClickMatch()
		{
			Singleton<FriendController>.Ref().ShowFriendPassWordMatch();
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void OnReconnectEvent(params object[] param)
		{
		}

		[EventMethod("FriendController.RefreshFriendEvent")]
		private void OnRefreshFriendEvent(params object[] param)
		{
			if (param == null)
			{
				return;
			}
			FriendModel.EnumOpt opt = (FriendModel.EnumOpt)param[0];
			FriendModel.Friend friend = param[2] as FriendModel.Friend;
			if (opt == FriendModel.EnumOpt.Add || opt == FriendModel.EnumOpt.Remove)
			{
				InitFriendItem();
				ReqPlayerNameProto();
			}
			else if (opt == FriendModel.EnumOpt.Update)
			{
				UITools.DispatchMessage(FriendController.RefreshFriendItemEvent, friend);
			}
			SetEmptyList(_friendModel.Count < 1);
		}

		[EventMethod("FriendController.AddFriendEvent")]
		private void OnAddFriendEvent(params object[] param)
		{
			if (param != null && param.Length != 0)
			{
				int status = (int)param[0];
				string extraInfo = param[1] as string;
				Singleton<FriendController>.Ref().ToastAddFriendStatus(status, extraInfo);
			}
		}

		[EventMethod("FriendController.AccessCallupInfoEvent")]
		private void OnAccessCallupInfoEvent(params object[] param)
		{
			SetCallupButtonState();
		}

		[EventMethod("FriendController.CollectCallupAwardEvent", "FriendController.AddCallupEvent", "FriendController.BindingStateChangedEvent")]
		private void OnCallupStateChangedEvent(params object[] param)
		{
			SetCallupButtonState();
			if (!Singleton<CallupModel>.Ref().IsAwardsCollectable() && _friendCallup != null)
			{
				_friendCallup.OnLeave();
				_friendCallup.gameObject.SetActive(false);
			}
		}
	}
}

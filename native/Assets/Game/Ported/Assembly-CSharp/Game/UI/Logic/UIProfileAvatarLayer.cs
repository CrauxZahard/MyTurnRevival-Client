// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIProfileAvatarLayer incl. <InitCollectListViewCo>d__17). All ported.
using System;
using System.Collections;
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using SuperScrollView;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIProfileAvatarLayer : BaseDialogLayer
	{
		public LoopListView LoopListView;

		public GameObject BottomBounds;

		public RectTransform AvatarRedPoint;

		public RectTransform AvatarFrameRedPoint;

		private const int TYPE_COUNT = 2;

		private const int MAX_ITEMS_PER_LINE = 5;

		private CollectingModel _collectingModel;

		private CollectingType _collectingType = CollectingType.Avatar;

		private UICollectingItem[] _inUsingItems = new UICollectingItem[2];

		private Action _callback;

		private Dictionary<int, List<int>> _addInViewPointDic = new Dictionary<int, List<int>>();

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_collectingModel = Singleton<CollectingModel>.Ref();
			Singleton<CollectingModel>.Ref().InitAvatar();
			InitCollectListViewAsync();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_addInViewPointDic.Clear();
		}

		public override void OnExit()
		{
			base.OnExit();
			RequestCollections();
			Singleton<CollectingModel>.Ref().ClearCache();
			SendServerRedState();
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("UICollectingItem.OnSelectedEvent", OnSelectedItemEvent);
			UITools.ReceiveMessage("CollectingController.CollectionItemActivetedEvent", OnCollectionItemActivetedEvent);
			UITools.ReceiveMessage("CollectingController.RefreshAvatarRedPointEvent", OnRedPointRefreshEvent);
		}

		private void SendServerRedState()
		{
			foreach (KeyValuePair<int, List<int>> item in _addInViewPointDic)
			{
				Singleton<RedPointController>.Ref().OnSyncStateRedPosProto((RedPosType)item.Key, item.Value, Singleton<CollectingModel>.Ref().GetItemType((RedPosType)item.Key), null);
			}
		}

		private void InitCollectListViewAsync()
		{
			StopCoroutine("InitCollectListViewCo");
			StartCoroutine("InitCollectListViewCo");
		}

		private IEnumerator InitCollectListViewCo()
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			InitUI();
		}

		private void InitUI()
		{
			UITools.InitListView(LoopListView, TotalItemCount(_collectingType), OnGetItemByIndex);
			OnCreateRedPoint();
		}

		private void RequestCollections()
		{
			int inUsingID = _collectingModel.GetInUsingID(CollectingType.Avatar);
			int inUsingID2 = _collectingModel.GetInUsingID(CollectingType.AvatarFrame);
			string avatar = inUsingID + "_" + inUsingID2;
			Singleton<PlayerController>.Ref().OnReq1607(avatar);
		}

		public static int TotalItemCount(CollectingType collectingType)
		{
			return Singleton<CollectingModel>.Ref().Count(collectingType);
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			int num = MaxItemsPerLine(_collectingType);
			if (index < 0 || _collectingModel.GetTotalLines(_collectingType, num) <= index)
			{
				return null;
			}
			int num2 = num * index;
			int length = Mathf.Min(TotalItemCount(_collectingType) - num2, num);
			LoopListViewItem loopListViewItem = listView.NewListViewItem(UIGroupItemName(_collectingType));
			if (loopListViewItem != null)
			{
				UICollectingGroupItem uICollectingGroupItem = loopListViewItem as UICollectingGroupItem;
				uICollectingGroupItem.Init(num2, length, true);
				AddItemInScrollRectView(uICollectingGroupItem);
			}
			return loopListViewItem;
		}

		private void AddItemInScrollRectView(UICollectingGroupItem item)
		{
			if (item == null || item.GetComponent<RectTransform>().position.y < BottomBounds.transform.position.y)
			{
				return;
			}
			UICollectingItem[] items = item.Items;
			for (int i = 0; i < items.Length; i++)
			{
				UICollectingItem uICollectingItem = items[i];
				if (uICollectingItem.gameObject.activeSelf && uICollectingItem.IsNew)
				{
					InViewPointDic(uICollectingItem.Item.ActivateItemID, uICollectingItem.GetRedPosType());
				}
			}
		}

		private int MaxItemsPerLine(CollectingType collectingType)
		{
			return (collectingType == CollectingType.AvatarFrame) ? 4 : 5;
		}

		private string UIGroupItemName(CollectingType collectingType)
		{
			return "UI" + collectingType.ToString() + "GroupItem";
		}

		private void InViewPointDic(int shopId, RedPosType type)
		{
			List<int> value = null;
			if (_addInViewPointDic.TryGetValue((int)type, out value))
			{
				if (!value.Contains(shopId))
				{
					value.Add(shopId);
				}
			}
			else
			{
				List<int> list = new List<int>();
				list.Add(shopId);
				_addInViewPointDic.Add((int)type, list);
			}
		}

		public void OnToggleValueChanged(ToggleButton toggleButton)
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			string text = toggleButton.name.Substring(toggleButton.name.IndexOf('_') + 1, 1);
			int result;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out result) && _collectingType != (CollectingType)result)
			{
				_collectingType = (CollectingType)result;
				if (_collectingType == CollectingType.Avatar || _collectingType == CollectingType.AvatarFrame)
				{
					UITools.RefreshListView(LoopListView, TotalItemCount(_collectingType), true);
				}
			}
		}

		public void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Profile_Avatar_Layer), true);
		}

		private void OnSelectedItemEvent(params object[] param)
		{
			CollectingType collectingType = (CollectingType)param[0];
			if (collectingType != CollectingType.Avatar && collectingType != CollectingType.AvatarFrame)
			{
				return;
			}
			UICollectingItem uICollectingItem = param[1] as UICollectingItem;
			int num = (int)(collectingType - 5);
			if (_inUsingItems[num] != null)
			{
				_inUsingItems[num].SetHighlight(false);
				_inUsingItems[num].SetUsing(false);
			}
			_inUsingItems[num] = uICollectingItem;
			if (uICollectingItem != null && uICollectingItem.Item != null)
			{
				_collectingModel.SetInUsingID(_collectingType, uICollectingItem.Item.ActivateItemID);
			}
			uICollectingItem.SetHighlight(true);
			uICollectingItem.SetUsing(true);
		}

		private void OnCollectionItemActivetedEvent(params object[] param)
		{
			CollectingType collectingType = (CollectingType)param[0];
			if (collectingType == CollectingType.Avatar || collectingType == CollectingType.AvatarFrame)
			{
				int id = (int)param[1];
				_collectingModel.SetStatus(collectingType, id, CollectingStatus.Activated);
			}
		}

		private void OnRedPointRefreshEvent(params object[] param)
		{
		}

		private void OnCreateRedPoint()
		{
			Singleton<RedPointController>.Ref().CreateRedPoint(AvatarRedPoint, "Lobby.PlayerInfo.PlayerOverview.PlayerAvatar", null);
			Singleton<RedPointController>.Ref().CreateRedPoint(AvatarFrameRedPoint, "Lobby.PlayerInfo.PlayerOverview.PlayerAvatarFrame", null);
			Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.PlayerInfo.PlayerOverview.PlayerAvatar");
			Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.PlayerInfo.PlayerOverview.PlayerAvatarFrame");
		}
	}
}

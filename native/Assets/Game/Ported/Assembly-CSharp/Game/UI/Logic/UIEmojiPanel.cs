// Ported from the 2.1 arm64 build (Game.UI.Logic.UIEmojiPanel). All methods ported.
using System;
using Game.Model;
using SuperScrollView;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIEmojiPanel : MonoBehaviour
	{
		public UIEmojiIcon[] UIEmojiIcons;

		public LoopListView LoopListView;

		private CollectingModel _collectingModel;

		private int TotalItemDataCount
		{
			get
			{
				return _collectingModel.Count(CollectingType.Emoji);
			}
		}

		private void Awake()
		{
			UITools.ReceiveMessage("UICollectingItem.OnSelectedEvent", OnItemSelectedEvent);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("UICollectingItem.OnSelectedEvent", OnItemSelectedEvent);
		}

		public void Init(int count, Func<LoopListView, int, LoopListViewItem> onGetItemByIndex)
		{
			_collectingModel = Singleton<CollectingModel>.Ref();
			InitInUsingList();
			UITools.InitListView(LoopListView, count, onGetItemByIndex);
		}

		private void InitInUsingList()
		{
			for (int i = 0; i < UIEmojiIcons.Length; i++)
			{
				UIEmojiIcons[i].emoji = _collectingModel.GetInUsingEmojiAtIndex(i);
				UIEmojiIcons[i].OnSelectedEvent = OnSelectedEvent;
			}
		}

		private void UpdateInUsingEmojiAtIndex(int index, CollectingModel.EmojiIcon emoji)
		{
			if (index >= 0 && index < UIEmojiIcons.Length)
			{
				UIEmojiIcons[index].emoji = emoji;
			}
		}

		private void RefreshList()
		{
			UITools.RefreshListView(LoopListView, MyCollectingLayer.TotalItemCount(CollectingType.Emoji));
		}

		private void OnSelectedEvent(CollectingModel.EmojiIcon emoji)
		{
			if (emoji != null)
			{
				UpdateInUsingEmojiAtIndex(_collectingModel.RemoveInUsingEmoji(emoji), null);
				_collectingModel.Sort(CollectingType.Emoji);
				RefreshList();
			}
		}

		private void OnItemSelectedEvent(params object[] param)
		{
			if ((CollectingType)param[0] != CollectingType.Emoji || !_collectingModel.ExsitsEmptyInUsingEmoji())
			{
				return;
			}
			UICollectingItem uICollectingItem = param[1] as UICollectingItem;
			if (uICollectingItem == null || uICollectingItem.Item == null)
			{
				return;
			}
			CollectingModel.EmojiItem emojiItem = uICollectingItem.Item as CollectingModel.EmojiItem;
			if (emojiItem != null)
			{
				CollectingModel.EmojiIcon emojiIcon = new CollectingModel.EmojiIcon(emojiItem.ID, emojiItem.ActivateItemID, emojiItem.IconPath, emojiItem.Order);
				int num = _collectingModel.AddInUsingEmoji(emojiIcon);
				if (num >= 0)
				{
					UpdateInUsingEmojiAtIndex(num, emojiIcon);
					RefreshList();
				}
			}
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetActive(active);
		}
	}
}

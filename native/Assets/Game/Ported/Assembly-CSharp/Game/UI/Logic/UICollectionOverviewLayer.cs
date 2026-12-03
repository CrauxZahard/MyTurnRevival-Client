// Ported from the 2.1 arm64 build (Game.UI.Logic.UICollectionOverviewLayer). All methods ported, incl. the ctor field
// initializer and the ResetState lambda (<>c.<ResetState>b__28_0).
using System;
using System.Collections.Generic;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UICollectionOverviewLayer : BaseDialogLayer, IClose, IUICollectionOverview
	{
		public const string UseItemEvent = "UICollectionOverviewLayer.UseItemEvent";

		public const string BaseCardKey = "UICollectionOverviewLayer.BaseCard";

		public const string UseItemCallbackKey = "UICollectionOverviewLayer.UseItemCallback";

		public const string UnlockItemCallbackKey = "UICollectionOverviewLayer.UnlockItemCallback";

		public UICardDetailCollectingGroupItem UICollectingGroupItem;

		public GameObject PreviousButton;

		public GameObject NextButton;

		public Text ItemNameTxt;

		public Text Description;

		public RectTransform DescriptionViewPortTrans;

		public RectTransform DescriptionLayout;

		public GameObject ReplaceButton;

		public GameObject UnlockButtonObj;

		public Button UnlockButton;

		public Image UnlockItemIcon;

		public GameObject InUsingObj;

		private const int LAYOUT_ITEM_COUNT = 4;

		protected CardModel.BaseCard _baseCard;

		protected Action<CardDetailModel.CollectingItem> _onUseItemCallback;

		protected Action<CardDetailModel.CollectingItem> _onUnlockItemCallback;

		protected List<CardDetailModel.CollectingItem> _collectingItemList = new List<CardDetailModel.CollectingItem>();

		protected UICardDetailCollectingItem _selectedItem;

		protected int _pageIndex;

		protected int TotalItemDataCount
		{
			get
			{
				if (_collectingItemList == null)
				{
					return 0;
				}
				return _collectingItemList.Count;
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_baseCard = extras.GetObject<CardModel.BaseCard>("UICollectionOverviewLayer.BaseCard");
				_onUseItemCallback = extras.GetObject<Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.UseItemCallback");
				_onUnlockItemCallback = extras.GetObject<Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.UnlockItemCallback");
			}
			GenerateDataSet();
			InitUI();
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("UICardDetailCollectingItem.OnSelectedEvent", OnSelectedItemEvent);
			UITools.ReceiveMessage("UICollectionOverviewLayer.UseItemEvent", OnUsingItemEvent);
		}

		protected virtual void InitUI()
		{
			UICollectingGroupItem.collectingList = _collectingItemList;
			OnUpdateGroupItem(_pageIndex);
			UICardDetailCollectingItem inUsingItem = UICollectingGroupItem.GetInUsingItem();
			OnSelectedItemEvent(UICollectingGroupItem.CollectingType, inUsingItem);
			SetFlipButtons();
		}

		protected virtual void SetCollectionButtonState(CollectingStatus status)
		{
			if (ReplaceButton != null)
			{
				ReplaceButton.SetActive(status == CollectingStatus.Activated);
			}
			if (InUsingObj != null)
			{
				InUsingObj.SetActive(status == CollectingStatus.InUse);
			}
			if (UnlockButtonObj != null)
			{
				UnlockButtonObj.SetActive(status == CollectingStatus.Locked);
			}
		}

		protected virtual int Sort(CardDetailModel.CollectingItem a, CardDetailModel.CollectingItem b)
		{
			return a.Status.CompareTo(b.Status) * 2 + a.Order.CompareTo(b.Order);
		}

		protected virtual void ResetState()
		{
			_collectingItemList.ForEach(delegate(CardDetailModel.CollectingItem c)
			{
				c.Status = CollectingStatus.Activated;
			});
		}

		protected virtual void OnUpdateGroupItem(int index)
		{
			if (index < 0 || index >= GetTotalPages())
			{
				return;
			}
			int total = TotalItemDataCount;
			int startIndex = index * LAYOUT_ITEM_COUNT;
			int length = Mathf.Min(total - startIndex, LAYOUT_ITEM_COUNT);
			if (UICollectingGroupItem != null)
			{
				UICollectingGroupItem.Init(startIndex, length, total <= LAYOUT_ITEM_COUNT);
			}
		}

		protected int GetTotalPages()
		{
			return (TotalItemDataCount + LAYOUT_ITEM_COUNT - 1) / LAYOUT_ITEM_COUNT;
		}

		private void SetFlipButtons()
		{
			PreviousButton.SetActive(_pageIndex > 0);
			NextButton.SetActive(_pageIndex < GetTotalPages() - 1);
		}

		public abstract void OnClose();

		public abstract void GenerateDataSet();

		public abstract void OnUsingItemEvent(params object[] param);

		public void OnPreviousClicked()
		{
			if (_pageIndex >= 0)
			{
				OnUpdateGroupItem(--_pageIndex);
				SetFlipButtons();
			}
		}

		public void OnNextClicked()
		{
			if (_pageIndex < GetTotalPages())
			{
				OnUpdateGroupItem(++_pageIndex);
				SetFlipButtons();
			}
		}

		public void OnReplaceClicked()
		{
			if (_onUseItemCallback != null)
			{
				_onUseItemCallback(_selectedItem != null ? _selectedItem.Item : null);
			}
		}

		public virtual void OnUnlockClicked()
		{
			if (_onUnlockItemCallback != null)
			{
				_onUnlockItemCallback(_selectedItem != null ? _selectedItem.Item : null);
			}
		}

		public void OnCloseClicked()
		{
			OnClose();
		}

		protected void SetUnlockButtonState(bool enabled)
		{
			if (UnlockButton == null)
			{
				return;
			}
			Image image = UnlockButton.targetGraphic as Image;
			if (image != null)
			{
				image.sprite = enabled ? UnlockButton.spriteState.pressedSprite : UnlockButton.spriteState.disabledSprite;
			}
		}

		protected void SetUnlockItemIcon(string iconPath)
		{
			if (UnlockItemIcon != null)
			{
				UnlockItemIcon.sprite = UITools.LoadObject<Sprite>(iconPath);
			}
		}

		protected virtual void OnSelectedItemEvent(params object[] param)
		{
			if (param == null || param.Length == 0)
			{
				return;
			}
			if (_selectedItem != null)
			{
				_selectedItem.SetHighlight(false);
			}
			_selectedItem = param[1] as UICardDetailCollectingItem;
			if (_selectedItem == null)
			{
				return;
			}
			_selectedItem.SetHighlight(true);
			if (_selectedItem.Item != null)
			{
				ItemNameTxt.text = _selectedItem.Item.Name;
				Description.text = _selectedItem.Item.Description;
				UITools.ForceRebuildLayoutImmediate(DescriptionLayout);
				float viewPortHeight = DescriptionViewPortTrans.rect.height;
				float layoutHeight = DescriptionLayout.rect.height;
				DescriptionLayout.anchoredPosition = new Vector2(0f, -Mathf.Max(viewPortHeight * 0.5f, layoutHeight * 0.5f));
				SetCollectionButtonState(_selectedItem.Item.Status);
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupCardExchangeLineItem incl. <>c.<OnDestroy>b__7_0 as a
// lambda). All methods ported.
using System;
using System.Collections.Generic;
using Game.Model;
using Mosframe;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIFriendGroupCardExchangeLineItem : IDynamicScrollViewItem
	{
		public const int MAX_COLUMN = 4;

		public RectTransform[] Boxes;

		private int _maxItems;

		private MomentModel.CardExchangeData _cardExchangeModel;

		private Action<CommonCardItem> _onClickAction;

		private Action<CommonCardItem> _onItemHighlightAction;

		private Action<CommonCardItem> onClickAction
		{
			get
			{
				if (_onClickAction == null)
				{
					object parameter = GetParameter(0);
					if (parameter == null)
					{
						return _onClickAction;
					}
					_onClickAction = parameter as Action<CommonCardItem>;
				}
				return _onClickAction;
			}
		}

		private Action<CommonCardItem> onItemHighlightAction
		{
			get
			{
				if (_onItemHighlightAction == null)
				{
					object parameter = GetParameter(1);
					if (parameter == null)
					{
						return _onItemHighlightAction;
					}
					_onItemHighlightAction = parameter as Action<CommonCardItem>;
				}
				return _onItemHighlightAction;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_cardExchangeModel = Singleton<MomentModel>.Ref().CardExchangeModel;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			Array.ForEach(GetComponentsInChildren<CommonCardItem>(), delegate(CommonCardItem c)
			{
				c.DoRecycle();
			});
			_cardExchangeModel = null;
			_onClickAction = null;
			_onItemHighlightAction = null;
		}

		public override void OnUpdateItem(int index)
		{
			if (_cardExchangeModel.CardList == null)
			{
				return;
			}
			base.OnUpdateItem(index);
			_maxItems = _cardExchangeModel.CardList.Count;
			int start = index * 4;
			for (int i = start; i < start + 4; i++)
			{
				int box = i - start;
				CommonCardItem cardItem = Boxes[box].GetComponentInChildren<CommonCardItem>(true);
				if (i < _maxItems)
				{
					if (cardItem != null && !cardItem.gameObject.activeSelf)
					{
						cardItem.gameObject.SetActive(true);
					}
					if (cardItem == null)
					{
						cardItem = CreateCardItem(Boxes[box], onClickAction);
					}
					CardModel.BaseCard baseCard = _cardExchangeModel.CardList[i];
					RefreshCardItem(cardItem, baseCard.id, baseCard.active);
					if (_cardExchangeModel.CheckIfSelected(cardItem.GetID()))
					{
						Action<CommonCardItem> highlightAction = onItemHighlightAction;
						if (highlightAction != null)
						{
							highlightAction(cardItem);
						}
						cardItem.SetSelectState(true);
					}
					cardItem.SetGray(!_cardExchangeModel.CheckIfCanSelect(cardItem.GetBaseCard()));
				}
				else if (cardItem != null && cardItem.gameObject.activeSelf)
				{
					cardItem.gameObject.SetActive(false);
				}
			}
		}

		private object GetParameter(int index)
		{
			if (mDynamicScrollView.Data == null)
			{
				return null;
			}
			object[] array = mDynamicScrollView.Data as object[];
			if (array == null)
			{
				return null;
			}
			if (array.Length <= index)
			{
				return null;
			}
			return array[index];
		}

		public static void RefreshCardItem(CommonCardItem cardItem, int id, bool actived)
		{
			if (!(cardItem == null))
			{
				cardItem.SetUnActive(!actived);
				cardItem.SetGrayIfUnActive(false);
				cardItem.Init(id, -1, -1, -1, -1);
				cardItem.ShowProgress(true);
				cardItem.SetSelectState(false);
			}
		}

		public static CommonCardItem CreateCardItem(Transform parent, Action<CommonCardItem> onClick = null)
		{
			CommonCardItem commonCardItem = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", parent);
			if (commonCardItem != null)
			{
				commonCardItem.SetClickAction(onClick);
			}
			return commonCardItem;
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UICommonRewardOverviewLineItem). All methods ported.
using System.Collections.Generic;
using Game.Manager;
using Game.Model;
using Mosframe;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UICommonRewardOverviewLineItem : IDynamicScrollViewItem
	{
		public GameObject RewardItemPrefab;

		public RectTransform[] Boxes;

		private const int _maxVisibleLines = 3;

		private const float ITEM_ANIM_TIME = 0.25f;

		private int _maxItem;

		protected override void Awake()
		{
			base.Awake();
			_maxItem = Boxes.Length;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
		}

		public override void OnUpdateItem(int index)
		{
			base.OnUpdateItem(index);
			InitLineItems(index);
		}

		private void InitLineItems(int index)
		{
			List<CardModel.ItemCard> list = mDynamicScrollView.Data as List<CardModel.ItemCard>;
			if (list == null)
			{
				return;
			}
			int count = list.Count;
			int maxItem = _maxItem;
			int start = maxItem * index;
			float lineDelay = (float)index * ITEM_ANIM_TIME;
			for (int i = 0; i < maxItem; i++)
			{
				UICommonRewardOverviewItem item = Boxes[i].GetComponentInChildren<UICommonRewardOverviewItem>(true);
				int dataIndex = start + i;
				GameObject box = Boxes[i].gameObject;
				if (dataIndex < count)
				{
					box.SetActive(true);
					if (item != null && !item.gameObject.activeSelf)
					{
						item.gameObject.SetActive(true);
					}
					CardModel.ItemCard itemCard = list[dataIndex];
					if (item == null)
					{
						GameObject gameObject = Object.Instantiate(RewardItemPrefab, Vector3.zero, Quaternion.identity, Boxes[i]);
						if (!(gameObject != null))
						{
							continue;
						}
						AssetBundleManager.Instance.AddSpecialComponent(gameObject);
						item = gameObject.GetComponent<UICommonRewardOverviewItem>();
						if (index < _maxVisibleLines)
						{
							item.Init(itemCard.id, itemCard.num, Vector3.zero, ITEM_ANIM_TIME, lineDelay + (float)i * ITEM_ANIM_TIME / 5f);
						}
						else
						{
							item.Init(itemCard.id, itemCard.num, Vector3.zero, -1f, -1f);
						}
					}
					else
					{
						item.Init(itemCard.id, itemCard.num, Vector3.zero, -1f, -1f);
					}
				}
				else
				{
					box.SetActive(count >= maxItem);
					if (item != null && item.gameObject.activeSelf)
					{
						item.gameObject.SetActive(false);
					}
				}
			}
		}
	}
}

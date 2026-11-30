// Ported from the 2.1 arm64 build (Game.UI.Logic.UIPageView incl. <InitSnapPageItem>d__9). All methods ported. Revival: none.
using System.Collections;
using System.Collections.Generic;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIPageView : MonoBehaviour
	{
		public RectTransform ContentLayout;

		public GameObject PageItem;

		public RectTransform Highlight;

		private List<RectTransform> _pageItems = new List<RectTransform>();

		private int _pageCount;

		public void Init(int pageCount, int highlightIndex = 0)
		{
			if (_pageCount < pageCount)
			{
				int num = pageCount - _pageCount;
				int num2 = 0;
				while (num2 < num)
				{
					GameObject gameObject = Object.Instantiate(PageItem);
					if (gameObject == null)
					{
						num2++;
						continue;
					}
					gameObject.SetActive(true);
					string name = PageItem.name;
					num2++;
					gameObject.name = name + "_" + num2.ToString();
					UITools.AddChildToParent(ContentLayout, gameObject.transform);
					_pageItems.Add(gameObject.GetComponent<RectTransform>());
				}
			}
			else
			{
				for (int i = 0; i < _pageItems.Count; i++)
				{
					_pageItems[i].gameObject.SetActive(i < pageCount);
				}
			}
			_pageCount = pageCount;
			Highlight.gameObject.SetActive(pageCount > 0);
			Highlight.SetAsLastSibling();
			ForceRebuildLayoutImmediate();
			if (base.gameObject.activeInHierarchy)
			{
				StartCoroutine(InitSnapPageItem(highlightIndex));
			}
		}

		public void OnSnapNearestChanged(LoopListView listView, LoopListViewItem item)
		{
			if (!(listView == null))
			{
				OnSnapPageItem(listView.CurSnapNearestItemIndex);
			}
		}

		public void OnSnapPageItem(int itemIndex)
		{
			if (itemIndex >= 0 && itemIndex < _pageCount && itemIndex < _pageItems.Count)
			{
				Highlight.anchoredPosition = _pageItems[itemIndex].anchoredPosition;
			}
		}

		private void ForceRebuildLayoutImmediate()
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(ContentLayout);
		}

		private IEnumerator InitSnapPageItem(int index)
		{
			yield return new WaitForEndOfFrame();
			OnSnapPageItem(index);
		}
	}
}

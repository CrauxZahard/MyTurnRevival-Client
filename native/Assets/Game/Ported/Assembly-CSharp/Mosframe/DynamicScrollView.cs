// Ported from the 2.1 arm64 build (Mosframe.DynamicScrollView, the game's modified copy of Mosframe's dynamic scroll view:
// start/jump/expand index, item reset on recycle). All methods ported.
// Revival: none needed.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Mosframe
{
	public abstract class DynamicScrollView : UIBehaviour
	{
		public enum Direction
		{
			Vertical = 0,
			Horizontal = 1
		}

		public int totalItemCount = 99;

		public RectTransform itemPrototype;

		private ScrollRect m_ScrollRect;

		protected Direction _direction;

		protected LinkedList<IDynamicScrollViewItem> _containers = new LinkedList<IDynamicScrollViewItem>();

		protected float _prevAnchoredPosition;

		protected int _nextInsertItemNo;

		protected float _itemSize = -1f;

		protected int _prevTotalItemCount = 99;

		protected RectTransform _viewportRect;

		protected RectTransform _contentRect;

		private int _jumpIndex;

		private int _startIndex;

		private int _expandIndex;

		private float _expandSize;

		public ScrollRect scrollRect
		{
			get
			{
				return m_ScrollRect;
			}
		}

		public object Data { get; set; }

		protected abstract float contentAnchoredPosition { get; set; }

		protected abstract float contentSize { get; }

		protected abstract float viewportSize { get; }

		public float GetContentAnchoredPosition()
		{
			return contentAnchoredPosition;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			foreach (IDynamicScrollViewItem container in _containers)
			{
				container.Destroy();
			}
			_containers.Clear();
			_containers = null;
			Data = null;
		}

		protected override void Awake()
		{
			if (itemPrototype == null)
			{
				Debug.LogWarningFormat("name:{0}, itemPrototype:{1}", base.name, itemPrototype);
				return;
			}
			base.Awake();
			m_ScrollRect = GetComponent<ScrollRect>();
			_viewportRect = m_ScrollRect.viewport;
			_contentRect = m_ScrollRect.content;
		}

		private void RefreshItemBg()
		{
		}

		protected override void Start()
		{
			itemPrototype.gameObject.SetActive(false);
			_prevTotalItemCount = totalItemCount;
			float num = viewportSize % _itemSize;
			float num2 = _itemSize * 0.25f;
			int num3 = (int)(viewportSize / _itemSize) + ((num > num2) ? 4 : 3);
			for (int i = 0; i < num3; i++)
			{
				RectTransform rectTransform = Object.Instantiate(itemPrototype);
				rectTransform.SetParent(_contentRect, false);
				rectTransform.name = i.ToString();
				rectTransform.anchoredPosition = ((_direction == Direction.Vertical) ? new Vector2(0f, -_itemSize * (float)i - _itemSize * (float)_startIndex) : new Vector2(_itemSize * (float)i + _itemSize * (float)_startIndex, 0f));
				IDynamicScrollViewItem component = rectTransform.GetComponent<IDynamicScrollViewItem>();
				component.mDynamicScrollView = this;
				_containers.AddLast(component);
				component.gameObject.SetActive(true);
				UpdateItem(i, component);
			}
			ResizeContent();
			if (_jumpIndex > 0 && _jumpIndex < totalItemCount)
			{
				contentAnchoredPosition = -(_itemSize * (float)_jumpIndex);
			}
		}

		private void Update()
		{
			if (totalItemCount != _prevTotalItemCount)
			{
				_prevTotalItemCount = totalItemCount;
				// The original reads these (Mosframe's "is at bottom" check) and then drops the result.
				_ = viewportSize;
				_ = contentAnchoredPosition;
				_ = contentSize;
				ResizeContent();
				Refresh();
			}
			while (contentAnchoredPosition - _prevAnchoredPosition < -_itemSize * (float)(_startIndex + 2))
			{
				ResetExpandItem(_containers.First.Value);
				_prevAnchoredPosition -= _itemSize;
				IDynamicScrollViewItem value = _containers.First.Value;
				_containers.RemoveFirst();
				_containers.AddLast(value);
				float num = _itemSize * (float)(_nextInsertItemNo + _containers.Count) + _itemSize * (float)_startIndex;
				RectTransform rectTransform = value.transform as RectTransform;
				rectTransform.anchoredPosition = ((_direction == Direction.Vertical) ? new Vector2(0f, -num) : new Vector2(num, 0f));
				UpdateItem(_nextInsertItemNo + _containers.Count, value);
				_nextInsertItemNo++;
			}
			while (contentAnchoredPosition + _itemSize * (float)_startIndex - _prevAnchoredPosition > 0f)
			{
				ResetExpandItem(_containers.Last.Value);
				_prevAnchoredPosition += _itemSize;
				IDynamicScrollViewItem value2 = _containers.Last.Value;
				_containers.RemoveLast();
				_containers.AddFirst(value2);
				_nextInsertItemNo--;
				float num2 = _itemSize * (float)_nextInsertItemNo + _itemSize * (float)_startIndex;
				RectTransform rectTransform2 = value2.transform as RectTransform;
				rectTransform2.anchoredPosition = ((_direction == Direction.Vertical) ? new Vector2(0f, -num2) : new Vector2(num2, 0f));
				UpdateItem(_nextInsertItemNo, value2);
			}
		}

		private void ResizeContent()
		{
			Vector2 size = _contentRect.getSize();
			float num = _expandSize + (_itemSize * (float)totalItemCount + _itemSize * (float)_startIndex);
			if (_direction == Direction.Vertical)
			{
				size.y = num;
			}
			else
			{
				size.x = num;
			}
			_contentRect.setSize(size);
		}

		private void UpdateItem(int index, IDynamicScrollViewItem itemObj)
		{
			if (itemObj == null)
			{
				return;
			}
			if (index < 0 || index >= totalItemCount)
			{
				itemObj.gameObject.SetActive(false);
				return;
			}
			itemObj.gameObject.SetActive(true);
			itemObj.OnUpdateItem(index);
		}

		private void RefreshExpandItem(float expandSize)
		{
			_ = _containers.Count;
			int num = 0;
			foreach (IDynamicScrollViewItem container in _containers)
			{
				int num2 = num + _nextInsertItemNo;
				float num3 = ((num2 > _expandIndex) ? expandSize : 0f);
				float num4 = num3 + (_itemSize * (float)num2 + _itemSize * (float)_startIndex);
				RectTransform rectTransform = container.transform as RectTransform;
				rectTransform.anchoredPosition = ((_direction == Direction.Vertical) ? new Vector2(0f, -num4) : new Vector2(num4, 0f));
				num++;
			}
			ResizeContent();
		}

		private void ResetExpandItem(IDynamicScrollViewItem itemObj)
		{
			if (_expandIndex != -1 && _expandSize != 0f)
			{
				RefreshExpandItem(0f);
				if (itemObj != null)
				{
					itemObj.OnResetExpandItem();
				}
				_expandIndex = -1;
				_expandSize = 0f;
			}
		}

		public void SetTotalItemCount(int num)
		{
			totalItemCount = num;
		}

		public void JumpIndex(int index)
		{
			_jumpIndex = index;
		}

		public void StartIndex(int index)
		{
			_startIndex = index;
		}

		public void ExpandIndex(int index, float size)
		{
			_expandIndex = index;
			_expandSize = size;
			RefreshExpandItem(size);
		}

		public void RefreshItems()
		{
			_prevTotalItemCount = totalItemCount;
			ResizeContent();
			Refresh();
		}

		public void Refresh(int setIndex = -1)
		{
			// When contentAnchoredPosition is 0 the original keeps setIndex at -1 (first container hidden).
			if (setIndex == -1 && contentAnchoredPosition != 0f)
			{
				setIndex = (int)(-contentAnchoredPosition / _itemSize);
			}
			foreach (IDynamicScrollViewItem container in _containers)
			{
				float num = _itemSize * (float)setIndex;
				RectTransform rectTransform = container.transform as RectTransform;
				rectTransform.anchoredPosition = ((_direction == Direction.Vertical) ? new Vector2(0f, -num) : new Vector2(num, 0f));
				UpdateItem(setIndex, container);
				setIndex++;
			}
			_nextInsertItemNo = setIndex - _containers.Count;
			_prevAnchoredPosition = (float)(int)(contentAnchoredPosition / _itemSize) * _itemSize;
		}

		public void Clear(bool resetPosition = false)
		{
			totalItemCount = 0;
			_prevTotalItemCount = 0;
			if (resetPosition)
			{
				_contentRect.anchoredPosition = new Vector2(_contentRect.anchoredPosition.x, 0f);
			}
		}

		public void ResetScrollView()
		{
			_contentRect.anchoredPosition = new Vector2(_contentRect.anchoredPosition.x, 0f);
		}
	}
}

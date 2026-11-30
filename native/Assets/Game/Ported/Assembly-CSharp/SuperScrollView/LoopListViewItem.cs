// Ported from the 2.1 arm64 IL2CPP code (SuperScrollView.LoopListViewItem incl. .ctor field initializers). All ported.
using UnityEngine;

namespace SuperScrollView
{
	public class LoopListViewItem : MonoBehaviour
	{
		private int mItemIndex = -1;

		private int mItemId = -1;

		private LoopListView mParentListView;

		private bool mIsInitHandlerCalled;

		private string mItemPrefabName;

		private RectTransform mCachedRectTransform;

		private float mPadding;

		private float mDistanceWithViewPortSnapCenter;

		private int mItemCreatedCheckFrameCount;

		private float mStartPosOffset;

		private object mUserObjectData;

		private int mUserIntData1;

		private int mUserIntData2;

		private string mUserStringData1;

		private string mUserStringData2;

		public object UserObjectData
		{
			get
			{
				return mUserObjectData;
			}
			set
			{
				mUserObjectData = value;
			}
		}

		public int UserIntData1
		{
			get
			{
				return mUserIntData1;
			}
			set
			{
				mUserIntData1 = value;
			}
		}

		public int UserIntData2
		{
			get
			{
				return mUserIntData2;
			}
			set
			{
				mUserIntData2 = value;
			}
		}

		public string UserStringData1
		{
			get
			{
				return mUserStringData1;
			}
			set
			{
				mUserStringData1 = value;
			}
		}

		public string UserStringData2
		{
			get
			{
				return mUserStringData2;
			}
			set
			{
				mUserStringData2 = value;
			}
		}

		public float DistanceWithViewPortSnapCenter
		{
			get
			{
				return mDistanceWithViewPortSnapCenter;
			}
			set
			{
				mDistanceWithViewPortSnapCenter = value;
			}
		}

		public float StartPosOffset
		{
			get
			{
				return mStartPosOffset;
			}
			set
			{
				mStartPosOffset = value;
			}
		}

		public int ItemCreatedCheckFrameCount
		{
			get
			{
				return mItemCreatedCheckFrameCount;
			}
			set
			{
				mItemCreatedCheckFrameCount = value;
			}
		}

		public float Padding
		{
			get
			{
				return mPadding;
			}
			set
			{
				mPadding = value;
			}
		}

		public RectTransform CachedRectTransform
		{
			get
			{
				if (mCachedRectTransform == null)
				{
					mCachedRectTransform = gameObject.GetComponent<RectTransform>();
				}
				return mCachedRectTransform;
			}
		}

		public string ItemPrefabName
		{
			get
			{
				return mItemPrefabName;
			}
			set
			{
				mItemPrefabName = value;
			}
		}

		public int ItemIndex
		{
			get
			{
				return mItemIndex;
			}
			set
			{
				mItemIndex = value;
			}
		}

		public int ItemId
		{
			get
			{
				return mItemId;
			}
			set
			{
				mItemId = value;
			}
		}

		public bool IsInitHandlerCalled
		{
			get
			{
				return mIsInitHandlerCalled;
			}
			set
			{
				mIsInitHandlerCalled = value;
			}
		}

		public LoopListView ParentListView
		{
			get
			{
				return mParentListView;
			}
			set
			{
				mParentListView = value;
			}
		}

		public float TopY
		{
			get
			{
				ListItemArrangeType arrageType = ParentListView.ArrangeType;
				if (arrageType == ListItemArrangeType.TopToBottom)
				{
					return CachedRectTransform.anchoredPosition3D.y;
				}
				if (arrageType == ListItemArrangeType.BottomToTop)
				{
					return CachedRectTransform.anchoredPosition3D.y + CachedRectTransform.rect.height;
				}
				return 0f;
			}
		}

		public float BottomY
		{
			get
			{
				ListItemArrangeType arrageType = ParentListView.ArrangeType;
				if (arrageType == ListItemArrangeType.TopToBottom)
				{
					return CachedRectTransform.anchoredPosition3D.y - CachedRectTransform.rect.height;
				}
				if (arrageType == ListItemArrangeType.BottomToTop)
				{
					return CachedRectTransform.anchoredPosition3D.y;
				}
				return 0f;
			}
		}

		public float LeftX
		{
			get
			{
				ListItemArrangeType arrageType = ParentListView.ArrangeType;
				if (arrageType == ListItemArrangeType.LeftToRight)
				{
					return CachedRectTransform.anchoredPosition3D.x;
				}
				if (arrageType == ListItemArrangeType.RightToLeft)
				{
					return CachedRectTransform.anchoredPosition3D.x - CachedRectTransform.rect.width;
				}
				return 0f;
			}
		}

		public float RightX
		{
			get
			{
				ListItemArrangeType arrageType = ParentListView.ArrangeType;
				if (arrageType == ListItemArrangeType.LeftToRight)
				{
					return CachedRectTransform.anchoredPosition3D.x + CachedRectTransform.rect.width;
				}
				if (arrageType == ListItemArrangeType.RightToLeft)
				{
					return CachedRectTransform.anchoredPosition3D.x;
				}
				return 0f;
			}
		}

		public float ItemSize
		{
			get
			{
				if (ParentListView.IsVertList)
				{
					return CachedRectTransform.rect.height;
				}
				return CachedRectTransform.rect.width;
			}
		}

		public float ItemSizeWithPadding
		{
			get
			{
				return ItemSize + mPadding;
			}
		}
	}
}

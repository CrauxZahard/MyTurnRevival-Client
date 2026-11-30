// Ported from the 2.1 arm64 IL2CPP code (SuperScrollView.ItemSizeGroup incl. .ctor field initializer). All ported.
namespace SuperScrollView
{
	public class ItemSizeGroup
	{
		public float[] mItemSizeArray;

		public float[] mItemStartPosArray;

		public int mItemCount;

		private int mDirtyBeginIndex = ItemPosMgr.mItemMaxCountPerGroup;

		public float mGroupSize;

		public float mGroupStartPos;

		public float mGroupEndPos;

		public int mGroupIndex;

		private float mItemDefaultSize;

		public bool IsDirty
		{
			get
			{
				return mDirtyBeginIndex < mItemCount;
			}
		}

		public ItemSizeGroup(int index, float itemDefaultSize)
		{
			mGroupIndex = index;
			mItemDefaultSize = itemDefaultSize;
			Init();
		}

		public void Init()
		{
			mItemSizeArray = new float[ItemPosMgr.mItemMaxCountPerGroup];
			if (mItemDefaultSize != 0f)
			{
				for (int i = 0; i < mItemSizeArray.Length; i++)
				{
					mItemSizeArray[i] = mItemDefaultSize;
				}
			}
			mItemStartPosArray = new float[ItemPosMgr.mItemMaxCountPerGroup];
			mItemStartPosArray[0] = 0f;
			mItemCount = ItemPosMgr.mItemMaxCountPerGroup;
			if (mItemDefaultSize != 0f)
			{
				mDirtyBeginIndex = 0;
			}
			else
			{
				mDirtyBeginIndex = ItemPosMgr.mItemMaxCountPerGroup;
			}
			mGroupSize = mItemDefaultSize * mItemSizeArray.Length;
		}

		public float GetItemStartPos(int index)
		{
			return mGroupStartPos + mItemStartPosArray[index];
		}

		public float SetItemSize(int index, float size)
		{
			float old = mItemSizeArray[index];
			if (old == size)
			{
				return 0f;
			}
			mItemSizeArray[index] = size;
			if (index < mDirtyBeginIndex)
			{
				mDirtyBeginIndex = index;
			}
			float ds = size - old;
			mGroupSize += ds;
			return ds;
		}

		public void SetItemCount(int count)
		{
			if (mItemCount == count)
			{
				return;
			}
			mItemCount = count;
			RecalcGroupSize();
		}

		public void RecalcGroupSize()
		{
			mGroupSize = 0f;
			for (int i = 0; i < mItemCount; i++)
			{
				mGroupSize += mItemSizeArray[i];
			}
		}

		public int GetItemIndexByPos(float pos)
		{
			if (mItemCount == 0)
			{
				return -1;
			}
			int low = 0;
			int high = mItemCount - 1;
			while (low <= high)
			{
				int mid = (low + high) / 2;
				float startPos = mItemStartPosArray[mid];
				float endPos = startPos + mItemSizeArray[mid];
				if (startPos <= pos && endPos >= pos)
				{
					return mid;
				}
				if (pos > endPos)
				{
					low = mid + 1;
				}
				else
				{
					high = mid - 1;
				}
			}
			return -1;
		}

		public void UpdateAllItemStartPos()
		{
			if (mDirtyBeginIndex >= mItemCount)
			{
				return;
			}
			int startIndex = (mDirtyBeginIndex < 1) ? 1 : mDirtyBeginIndex;
			for (int i = startIndex; i < mItemCount; i++)
			{
				mItemStartPosArray[i] = mItemStartPosArray[i - 1] + mItemSizeArray[i - 1];
			}
			mDirtyBeginIndex = mItemCount;
		}
	}
}

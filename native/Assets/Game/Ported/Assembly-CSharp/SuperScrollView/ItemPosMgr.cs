// Ported from the 2.1 arm64 IL2CPP code (SuperScrollView.ItemPosMgr incl. .ctor field initializers). All ported.
using System.Collections.Generic;

namespace SuperScrollView
{
	public class ItemPosMgr
	{
		public const int mItemMaxCountPerGroup = 100;

		private List<ItemSizeGroup> mItemSizeGroupList = new List<ItemSizeGroup>();

		private int mDirtyBeginIndex = int.MaxValue;

		public float mTotalSize;

		public float mItemDefaultSize = 20f;

		public ItemPosMgr(float itemDefaultSize)
		{
			mItemDefaultSize = itemDefaultSize;
		}

		public void SetItemMaxCount(int maxCount)
		{
			mDirtyBeginIndex = 0;
			mTotalSize = 0f;
			int remain = maxCount % mItemMaxCountPerGroup;
			int lastGroupItemCount = remain;
			int needMaxGroupCount = maxCount / mItemMaxCountPerGroup;
			if (remain > 0)
			{
				needMaxGroupCount++;
			}
			else
			{
				lastGroupItemCount = mItemMaxCountPerGroup;
			}
			int count = mItemSizeGroupList.Count;
			if (count > needMaxGroupCount)
			{
				int d = count - needMaxGroupCount;
				mItemSizeGroupList.RemoveRange(needMaxGroupCount, d);
			}
			else if (count < needMaxGroupCount)
			{
				int d = needMaxGroupCount - count;
				for (int i = 0; i < d; i++)
				{
					ItemSizeGroup group = new ItemSizeGroup(count + i, mItemDefaultSize);
					mItemSizeGroupList.Add(group);
				}
			}
			count = mItemSizeGroupList.Count;
			if (count == 0)
			{
				return;
			}
			for (int i = 0; i < count - 1; i++)
			{
				mItemSizeGroupList[i].SetItemCount(mItemMaxCountPerGroup);
			}
			mItemSizeGroupList[count - 1].SetItemCount(lastGroupItemCount);
			for (int i = 0; i < count; i++)
			{
				mTotalSize += mItemSizeGroupList[i].mGroupSize;
			}
		}

		public void SetItemSize(int itemIndex, float size)
		{
			int groupIndex = itemIndex / mItemMaxCountPerGroup;
			int indexInGroup = itemIndex % mItemMaxCountPerGroup;
			ItemSizeGroup group = mItemSizeGroupList[groupIndex];
			float changedSize = group.SetItemSize(indexInGroup, size);
			if (changedSize != 0f && groupIndex < mDirtyBeginIndex)
			{
				mDirtyBeginIndex = groupIndex;
			}
			mTotalSize += changedSize;
		}

		public float GetItemPos(int itemIndex)
		{
			Update(true);
			int groupIndex = itemIndex / mItemMaxCountPerGroup;
			int indexInGroup = itemIndex % mItemMaxCountPerGroup;
			return mItemSizeGroupList[groupIndex].GetItemStartPos(indexInGroup);
		}

		public void GetItemIndexAndPosAtGivenPos(float pos, ref int index, ref float itemPos)
		{
			Update(true);
			index = 0;
			itemPos = 0f;
			int count = mItemSizeGroupList.Count;
			if (count == 0)
			{
				return;
			}
			ItemSizeGroup hitGroup = null;
			int low = 0;
			int high = count - 1;
			while (low <= high)
			{
				int mid = (low + high) / 2;
				ItemSizeGroup group = mItemSizeGroupList[mid];
				if (group.mGroupStartPos <= pos && group.mGroupEndPos >= pos)
				{
					hitGroup = group;
					break;
				}
				if (pos > group.mGroupEndPos)
				{
					low = mid + 1;
				}
				else
				{
					high = mid - 1;
				}
			}
			if (hitGroup == null)
			{
				return;
			}
			int hitIndex = hitGroup.GetItemIndexByPos(pos - hitGroup.mGroupStartPos);
			if (hitIndex < 0)
			{
				return;
			}
			index = hitIndex + hitGroup.mGroupIndex * mItemMaxCountPerGroup;
			itemPos = hitGroup.GetItemStartPos(hitIndex);
		}

		public void Update(bool updateAll)
		{
			int count = mItemSizeGroupList.Count;
			if (count == 0)
			{
				return;
			}
			if (mDirtyBeginIndex >= count)
			{
				return;
			}
			int loopCount = 0;
			for (int i = mDirtyBeginIndex; i < count; i++)
			{
				loopCount++;
				ItemSizeGroup group = mItemSizeGroupList[i];
				mDirtyBeginIndex++;
				group.UpdateAllItemStartPos();
				if (i == 0)
				{
					group.mGroupStartPos = 0f;
					group.mGroupEndPos = group.mGroupSize;
				}
				else
				{
					group.mGroupStartPos = mItemSizeGroupList[i - 1].mGroupEndPos;
					group.mGroupEndPos = group.mGroupStartPos + group.mGroupSize;
				}
				if (!updateAll && loopCount > 1)
				{
					return;
				}
			}
		}
	}
}

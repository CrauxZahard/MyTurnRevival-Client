// Ported from the 2.1 arm64 build (Game.Model.AwardItem). All methods ported.
using Game.Config;

namespace Game.Model
{
	public class AwardItem
	{
		public int AwardId;

		public int ItemId;

		public int Param;

		public int ItemAddedNum;

		public int ItemNum;

		public ItemType ItemType;

		public AwardItem()
		{
		}

		public AwardItem(int awardId, int itemId, int itemAddedNum, int itemNum, int param, ItemType itemType)
		{
			AwardId = awardId;
			ItemId = itemId;
			Param = param;
			ItemAddedNum = itemAddedNum;
			ItemNum = itemNum;
			ItemType = itemType;
		}
	}
}

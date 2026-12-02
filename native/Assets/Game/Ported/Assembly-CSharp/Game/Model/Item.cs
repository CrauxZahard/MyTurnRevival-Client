// Ported from the 2.1 arm64 build (Game.Model.Item). All methods ported.
namespace Game.Model
{
	public class Item
	{
		public int ItemId;

		public int ItemNum;

		public Item()
		{
		}

		public Item(int itemId, int itemNum)
		{
			ItemId = itemId;
			ItemNum = itemNum;
		}
	}
}

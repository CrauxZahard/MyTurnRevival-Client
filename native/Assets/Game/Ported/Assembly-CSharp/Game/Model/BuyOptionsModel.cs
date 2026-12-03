// Ported from the 2.1 arm64 build (Game.Model.BuyOptionsModel). All methods ported.
namespace Game.Model
{
	public class BuyOptionsModel : BaseModel
	{
		public CollectingType Type;

		public int ItemID;

		public string Name;

		public string IconPath;

		public int ConsumeID1;

		public int ConsumeNum1;

		public int ConsumeID2;

		public int ConsumeNum2;

		public string ConsumeIconPath;

		public BuyOptionsModel(CollectingType type, int itemID, string name, string iconPath, int consumeID1, int consumeNum1, int consumeID2, int consumeNum2, string consumeIconPath)
		{
			Type = type;
			ItemID = itemID;
			Name = name;
			IconPath = iconPath;
			ConsumeID1 = consumeID1;
			ConsumeNum1 = consumeNum1;
			ConsumeID2 = consumeID2;
			ConsumeNum2 = consumeNum2;
			ConsumeIconPath = consumeIconPath;
		}
	}
}

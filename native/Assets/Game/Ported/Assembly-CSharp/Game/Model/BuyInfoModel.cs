// Ported from the 2.1 arm64 build (Game.Model.BuyInfoModel). All methods ported.
using Game.Config;

namespace Game.Model
{
	public class BuyInfoModel : BaseModel
	{
		public ItemType Type;

		public int ItemID;

		public int Param;

		public string Name;

		public string SubTitle;

		public string Description;

		public string IconPath;

		public int ConsumeID;

		public int ConsumeNum;

		public string ConsumeIconPath;

		public string ExtensionField;

		public BuyInfoModel(ItemType type, int itemID, int param, string name, string subTitle, string description, string iconPath, int consumeID, int consumeNum, string consumeIconPath, string extensionField = "")
		{
			Type = type;
			ItemID = itemID;
			Param = param;
			Name = name;
			SubTitle = subTitle;
			Description = description;
			IconPath = iconPath;
			ConsumeID = consumeID;
			ConsumeNum = consumeNum;
			ConsumeIconPath = consumeIconPath;
			ExtensionField = extensionField;
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Model.AwardDetail). All methods ported.
using Game.Config;

namespace Game.Model
{
	public class AwardDetail
	{
		public int AwardId;

		public int ItemID;

		public ItemType ItemType;

		public int ItemAddedNum;

		public int ItemNum;

		public CardModel.CardDetail CardDetail;

		public AwardDetail()
		{
		}

		public AwardDetail(CardModel.CardDetail cardDetail)
		{
			CardDetail = cardDetail;
		}

		public AwardDetail(int awardId, int itemID, ItemType itemType, int itemAddedNum, int itemNum, CardModel.CardDetail cardDetail)
		{
			AwardId = awardId;
			ItemID = itemID;
			ItemType = itemType;
			ItemAddedNum = itemAddedNum;
			ItemNum = itemNum;
			CardDetail = cardDetail;
		}
	}
}

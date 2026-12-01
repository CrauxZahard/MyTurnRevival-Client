// Ported from the 2.1 arm64 build (Game.SDK.Product). All methods ported. Revival: none.
using Game.Model;
using Tools;

namespace Game.SDK
{
	public class Product
	{
		public int rechargeID;

		public string productId;

		public string productName;

		public int currencyNum;

		public int roleId;

		public string roleName;

		public int serverId;

		public string serverName;

		public string orderId;

		public string notifyURL;

		public int amountExchange;

		public string currency;

		public string countryCode;

		public static Product CreateProduct(int rechargeID, string productId, string productName, int amountExchange, string currency, int currencyNum)
		{
			Product product = new Product();
			product.rechargeID = rechargeID;
			product.roleId = Singleton<PlayerModel>.Ref().AccountInfo.userId;
			product.roleName = Singleton<PlayerModel>.Ref().AccountInfo.nickname;
			product.serverId = Singleton<LoginModel>.Ref().serverID;
			product.serverName = Singleton<LoginModel>.Ref().serverName;
			product.productId = productId;
			product.productName = productName;
			product.amountExchange = amountExchange;
			product.currency = currency;
			product.currencyNum = currencyNum;
			product.countryCode = Singleton<PlayerModel>.Ref().CountryCode;
			product.orderId = GgenerateOrderID(rechargeID);
			product.notifyURL = Singleton<LoginModel>.Ref().payNotifyUrl;
			return product;
		}

		public static string GgenerateOrderID(int rechargeID)
		{
			return string.Format("{0}_{1}_{2}", Singleton<PlayerModel>.Ref().AccountInfo.userId, rechargeID, TimeTools.GetTimeStampMs());
		}
	}
}

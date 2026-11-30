// Ported from 2.1 arm64: all members.
namespace Game.SDK
{
	public class SDKData
	{
		public string Uuid { get; set; }

		public string Token { get; set; }

		public string Platform { get; set; }

		public string UnionId { get; set; }

		public string NickName { get; set; }

		public string UserName { get; set; }

		public string Extra { get; set; }

		public string IdentityBirthday { get; set; }

		public string IdentityAge { get; set; }

		public void Clear()
		{
			Uuid = "";
			Token = "";
			Platform = "";
			UnionId = "";
			NickName = "";
			UserName = "";
			Extra = "";
		}
	}
}

// Ported: all (incl. .cctor). Nothing left PORT?.
namespace Game.UI.UIMgr
{
	public class SceneType
	{
		public static readonly SceneType MainScene = new SceneType("Scene_Main");

		public static readonly SceneType LoginScene = new SceneType("Scene_Login");

		public static readonly SceneType HomeScene = new SceneType("Scene_Home");

		public static readonly SceneType PVPScene = new SceneType("Scene_Pvp");

		public static readonly SceneType UpgradeScene = new SceneType("Scene_Upgrade");

		public static readonly SceneType ObbScene = new SceneType("Scene_Obb");

		public static readonly SceneType LoadingScene = new SceneType("Scene_Loading");

		public static readonly SceneType ReconnectBattleLoadingScene = new SceneType("Scene_ReconnectBattleLoading");

		public static readonly SceneType VsScene = new SceneType("Scene_VS");

		public static readonly SceneType CommonScene = new SceneType("Scene_Common");

		public string Name { get; private set; }

		public SceneType(string name)
		{
			Name = name;
		}
	}
}

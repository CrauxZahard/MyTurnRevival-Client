// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFollowersView). All methods ported.
using Game.Manager;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_Followers_Prefab")]
	public class UIFollowersView : UISocialBaseView
	{
		public override string TotalItemsFormat
		{
			get
			{
				return LanguageMgr.LanguageUI("UI_Lobby_Followers_Prefab_1");
			}
		}
	}
}

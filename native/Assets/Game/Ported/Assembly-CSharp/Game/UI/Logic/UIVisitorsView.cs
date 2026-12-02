// Ported from the 2.1 arm64 build (Game.UI.Logic.UIVisitorsView). All methods ported.
using Game.Manager;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_Visitors_Prefab")]
	public class UIVisitorsView : UISocialBaseView
	{
		public override string TotalItemsFormat
		{
			get
			{
				return LanguageMgr.LanguageUI("UI_Lobby_Visitors_Prefab_1");
			}
		}
	}
}

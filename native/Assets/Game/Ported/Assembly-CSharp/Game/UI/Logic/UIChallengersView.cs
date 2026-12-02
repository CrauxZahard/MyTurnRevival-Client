// Ported from the 2.1 arm64 build (Game.UI.Logic.UIChallengersView). All methods ported.
using Game.Manager;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_Challengers_Prefab")]
	public class UIChallengersView : UISocialBaseView
	{
		public override string TotalItemsFormat
		{
			get
			{
				return LanguageMgr.LanguageUI("UI_Lobby_Challengers_Prefab_1");
			}
		}
	}
}

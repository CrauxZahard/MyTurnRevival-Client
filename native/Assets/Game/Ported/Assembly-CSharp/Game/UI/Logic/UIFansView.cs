// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFansView). All methods ported.
using Game.Manager;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_Fans_Prefab")]
	public class UIFansView : UISocialBaseView
	{
		public override string TotalItemsFormat
		{
			get
			{
				return LanguageMgr.LanguageUI("UI_Lobby_Fans_Prefab_1");
			}
		}
	}
}

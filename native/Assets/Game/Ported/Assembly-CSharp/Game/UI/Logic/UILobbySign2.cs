// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbySign2). All methods ported.
using Game.Manager;
using Tools;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UIActive_Sign2_Prefab")]
	public class UILobbySign2 : UILobbySign
	{
		public Text TextTips;

		private void Start()
		{
			string arg = string.Format("{0:G}", TimeTools.ConvertToDateTime(_activityItem.eventCfg.startDate));
			string arg2 = string.Format("{0:G}", TimeTools.ConvertToDateTime(_activityItem.eventCfg.endDate));
			TextTips.text = string.Format(LanguageMgr.LanguageUI("UI_Sign_Tips08"), arg, arg2);
		}
	}
}

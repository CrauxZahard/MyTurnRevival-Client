// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendCallupCountDownItem). All methods ported.
using Game.Manager;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendCallupCountDownItem : MonoBehaviour
	{
		public Text NameTxt;

		public Text CountDownTxt;

		private CallUpRole _callupPlayer;

		public CallUpRole callupPlayer
		{
			get
			{
				return _callupPlayer;
			}
			set
			{
				_callupPlayer = value;
				Reset();
				InitUI();
			}
		}

		private void InitUI()
		{
			int days = 0;
			int hours = 0;
			int minutes = 0;
			if (_callupPlayer != null)
			{
				NameTxt.text = _callupPlayer.UserName;
				int callUpTimeLimit = 0;
				int.TryParse(LoadConfigMgr.GetGlobalConfig("CallUpTimeLimit").value, out callUpTimeLimit);
				// end time = bind time + CallUpTimeLimit days (computed in int, as in the original)
				TimeTools.Convert(_callupPlayer.BindTime + callUpTimeLimit * 86400, out days, out hours, out minutes);
				CountDownTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_13"), days, hours);
			}
		}

		private void Reset()
		{
			NameTxt.text = string.Empty;
			CountDownTxt.text = string.Empty;
		}
	}
}

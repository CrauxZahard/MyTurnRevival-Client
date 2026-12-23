// Ported from the 2.1 arm64 build (Game.UI.Logic.UIUserID). All methods ported. Revival: the label follows the account (it was
// set once in Start, so after a logout it kept the old ID on the title screen; Revival.Game.PreLink.Logout).
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIUserID : MonoBehaviour
	{
		public Text textUserID;

		private int _shown = -1;

		private void Start()
		{
			Refresh();
		}

		private void Update()
		{
			Refresh();
		}

		private void Refresh()
		{
			var info = Singleton<PlayerModel>.Ref().AccountInfo;
			int id = (info != null && !string.IsNullOrEmpty(Singleton<LoginModel>.Ref().loginToken)) ? info.userId : 0;
			if (id == _shown || textUserID == null)
			{
				return;
			}
			_shown = id;
			textUserID.text = id > 0 ? "ID " + id : "";
		}
	}
}

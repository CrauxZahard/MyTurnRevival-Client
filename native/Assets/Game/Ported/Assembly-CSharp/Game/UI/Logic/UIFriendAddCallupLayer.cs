// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendAddCallupLayer incl. <OnOKClicked>b__2_0 as a lambda).
// All methods ported.
using System.Globalization;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendAddCallupLayer : BaseDialogLayer
	{
		public InputField IDInputField;

		private int CheckID(string id)
		{
			int result = -1;
			if (string.IsNullOrEmpty(id))
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_19"));
				return -1;
			}
			int.TryParse(id, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
			if (result == Singleton<PlayerModel>.Ref().AccountInfo.userId)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_20"));
				return -1;
			}
			return result;
		}

		public void OnOKClicked()
		{
			int userId = CheckID(IDInputField.text);
			if (userId >= 1)
			{
				Singleton<FriendController>.Ref().OnReq1957(userId, delegate
				{
					AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
					ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_Friend_Call-up_Prefab_21"));
					OnCloseLayer();
				});
			}
		}

		public void OnCloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.AddCallupLayer), true);
		}
	}
}

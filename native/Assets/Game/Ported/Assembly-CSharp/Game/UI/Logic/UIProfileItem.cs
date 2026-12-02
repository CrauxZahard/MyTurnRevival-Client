// Ported from the 2.1 arm64 build (Game.UI.Logic.UIProfileItem). All methods ported (incl. .cctor).
using Game.Manager;
using Game.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIProfileItem : MonoBehaviour
	{
		private const string YELLOW = "UI_Lobby_Profile_2ProgressBarYellow";

		private const string RED = "UI_Lobby_Profile_2ProgressBarRed";

		private const string BLUE = "UI_Lobby_Profile_2ProgressBarBlue";

		private const string GREEN = "UI_Lobby_Profile_2ProgressBarGreen";

		private const string PURPLE = "UI_Lobby_Profile_2ProgressBarPurple";

		private const string GRAY = "UI_Lobby_Profile_2ProgressBarGray";

		private static readonly string[] TYPES = new string[6] { "UI_Lobby_Profile_2ProgressBarYellow", "UI_Lobby_Profile_2ProgressBarRed", "UI_Lobby_Profile_2ProgressBarBlue", "UI_Lobby_Profile_2ProgressBarGreen", "UI_Lobby_Profile_2ProgressBarPurple", "UI_Lobby_Profile_2ProgressBarGray" };

		public Image Icon;

		public Image WinRateImg;

		public Text WinNumTxt;

		public Text WinRataTxt;

		private PlayerModel.Profile.ItemProfile _itemProfile;

		public PlayerModel.Profile.ItemProfile ItemProfile
		{
			get
			{
				return _itemProfile;
			}
			set
			{
				_itemProfile = value;
				Reset();
				UpdateItem();
			}
		}

		private void Reset()
		{
			Icon.sprite = null;
			WinRateImg.fillAmount = 0f;
			WinNumTxt.text = string.Empty;
		}

		private void UpdateItem()
		{
			if (_itemProfile != null)
			{
				Icon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_itemProfile.iconPath);
				WinRateImg.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(TYPES[_itemProfile.type - 1]));
				WinRateImg.fillAmount = _itemProfile.winRate;
				WinNumTxt.text = string.Format(LanguageMgr.LanguageUI("UI_ProfileLayer_Prefab_13"), _itemProfile.winNum.ToString());
				WinRataTxt.text = string.Format(LanguageMgr.LanguageUI("UI_MainProfile_Tips32"), _itemProfile.battleWinRate);
			}
		}
	}
}

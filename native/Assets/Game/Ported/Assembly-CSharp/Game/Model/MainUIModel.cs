// Ported from the 2.1 arm64 build (Game.Model.MainUIModel). All methods ported.
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model.PVP;
using Protocol;
using Tools;

namespace Game.Model
{
	public class MainUIModel : BaseModel
	{
		public enum PVPType
		{
			Normal = 0,
			Arena = 1,
			Rank = 2
		}

		public enum RedPointType
		{
			None = 0,
			Free = 1,
			New = 2,
			Number = 3
		}

		private const string NORMAL_BTN_PATH = "UI_Lobby_Main_StartBTN";

		private const string GREEN_BTN_PATH = "UI_Lobby_Main_StartGreenBTN";

		private const string PREGROUP_BACKGROUDN_PATH = "SglPic_Bg_Lobby_Arena_PVP";

		private const string ROTATION_BACKGROUDN_PATH = "SglPic_PVP_New2_BG";

		private const string PEAK_BACKGROUDN_PATH = "SglPic_PVP_New1_BG";

		private const string MODE_ICON_PATH_FORMAT = "UI_Lobby_Main_ModeIcon";

		private const string EFFECT_PATH_FORMAT = "UI_Lobby_MainUILayer_vfx";

		public PVPType CurrentSelectLobby { get; set; }

		public void Clear()
		{
		}

		public BattleType GetBattleTypeFromLobbyType(PVPType curLobbyType)
		{
			if (curLobbyType == PVPType.Normal)
			{
				return BattleType.Standard;
			}
			return (curLobbyType == PVPType.Rank) ? BattleType.Ranking : BattleType.None;
		}

		public string[] GetTipsFromLobbyType(PVPType lobbyType)
		{
			string[] array = new string[2];
			switch (lobbyType)
			{
			case PVPType.Normal:
				array[0] = LanguageMgr.LanguageUI("UI_Lobby_PVP_Idle_Info");
				array[1] = LanguageMgr.LanguageUI("UI_Lobby_PVP_Idle_InfoContent");
				break;
			case PVPType.Arena:
				array[0] = LanguageMgr.LanguageUI("UI_Lobby_PVP_WheelSel_Info");
				array[1] = LanguageMgr.LanguageUI("UI_Lobby_PVP_WheelSel_InfoContent");
				break;
			case PVPType.Rank:
				array[0] = LanguageMgr.LanguageUI("UI_Lobby_PVP_PeakRank_Info");
				array[1] = LanguageMgr.LanguageUI("UI_Lobby_PVP_PeakRank_InfoContent");
				break;
			}
			return array;
		}

		public bool GetMainUIFuncIsUnlock(FunctionType funcType)
		{
			return Singleton<PlayerModel>.Ref().GetFunctionState(funcType) == response1616.Types.state.Used;
		}

		public bool GetFirstWinAwardIsOpen()
		{
			if (Singleton<NewArenaModel>.Ref().newArena != null)
			{
				return Singleton<NewArenaModel>.Ref().newArena.firstWinSt == NewArenaModel.FirstWinStatus.None;
			}
			return false;
		}

		public bool TryGetStartGameParams(out string buttonAssetPath, out string buttonTxt, out string buttonTxtFontColor, out bool free)
		{
			buttonAssetPath = string.Empty;
			buttonTxt = string.Empty;
			buttonTxtFontColor = string.Empty;
			free = false;
			if (Singleton<PeakModel>.Ref().NewPeak != null && CurrentSelectLobby == PVPType.Arena)
			{
				int currState = Singleton<PeakModel>.Ref().NewPeak.CurrState;
				free = currState == 0;
				buttonAssetPath = LoadConfigMgr.GetResourceCode(free ? GREEN_BTN_PATH : NORMAL_BTN_PATH);
				buttonTxtFontColor = (free ? "#D6F495" : "#FFDF9B") + ";" + (free ? "#F7FFCD" : "#FFFFFF");
				switch (currState)
				{
				case 0:
					buttonTxt = LanguageMgr.LanguageUI("UI_Rotation_Btn03");
					break;
				case 1:
					buttonTxt = LanguageMgr.LanguageUI("UI_Rotation_Btn02");
					break;
				case 2:
					buttonTxt = LanguageMgr.LanguageUI("UI_Rotation_Btn01");
					break;
				case 3:
					buttonTxt = LanguageMgr.LanguageUI("UI_Rotation_Btn04");
					break;
				}
				return true;
			}
			buttonAssetPath = LoadConfigMgr.GetResourceCode(NORMAL_BTN_PATH);
			buttonTxt = LanguageMgr.LanguageUI("UI_Rotation_Btn01");
			buttonTxtFontColor = "#FFDF9B" + ";" + "#FFFFFF";
			return false;
		}

		public bool TryGetModeParams(out string backgroundPath, out string title, out string titleFontColor, out string modeIcon, out string effectPath)
		{
			backgroundPath = string.Empty;
			title = string.Empty;
			titleFontColor = string.Empty;
			modeIcon = string.Empty;
			effectPath = string.Empty;
			switch (CurrentSelectLobby)
			{
			case PVPType.Normal:
				backgroundPath = LoadConfigMgr.GetResourceCode(PREGROUP_BACKGROUDN_PATH);
				title = LanguageMgr.LanguageUI("UI_NewMainUI_Btn_Normal");
				titleFontColor = "#FA9E44" + ";" + "#FFBF5A";
				modeIcon = string.Format(LoadConfigMgr.GetResourceCode(MODE_ICON_PATH_FORMAT), 1);
				effectPath = string.Format(LoadConfigMgr.GetResourceCode(EFFECT_PATH_FORMAT), 3);
				return true;
			case PVPType.Rank:
				backgroundPath = LoadConfigMgr.GetResourceCode(PeakController.IsRandomCardPool() ? ROTATION_BACKGROUDN_PATH : PEAK_BACKGROUDN_PATH);
				title = LanguageMgr.LanguageUI("UI_NewMainUI_Btn_Rank");
				titleFontColor = "#FA644B" + ";" + "#FF9166";
				modeIcon = string.Format(LoadConfigMgr.GetResourceCode(MODE_ICON_PATH_FORMAT), 3);
				{
					bool isRandomCardPool = PeakController.IsRandomCardPool();
					string resourceCode = LoadConfigMgr.GetResourceCode(EFFECT_PATH_FORMAT);
					effectPath = string.Format(resourceCode, isRandomCardPool ? 1 : 2);
				}
				return true;
			case PVPType.Arena:
				backgroundPath = LoadConfigMgr.GetResourceCode(ROTATION_BACKGROUDN_PATH);
				title = LanguageMgr.LanguageUI("UI_NewMainUI_Btn_Arena");
				titleFontColor = "#5F95E6" + ";" + "#73B8E9";
				modeIcon = string.Format(LoadConfigMgr.GetResourceCode(MODE_ICON_PATH_FORMAT), 2);
				effectPath = string.Format(LoadConfigMgr.GetResourceCode(EFFECT_PATH_FORMAT), 1);
				return true;
			default:
				return false;
			}
		}

		public bool IsExistRedInMainUI()
		{
			int[] shopRedPointParams = Singleton<RedPointModel>.Ref().GetShopRedPointParams();
			if (shopRedPointParams != null && shopRedPointParams[1] > 0)
			{
				return true;
			}
			int[] drawCardsRedPointParams = Singleton<RedPointModel>.Ref().GetDrawCardsRedPointParams();
			if (drawCardsRedPointParams != null && drawCardsRedPointParams[1] > 0)
			{
				return true;
			}
			int[] redPointParams = Singleton<CardModel>.Ref().GetRedPointParams();
			if (redPointParams != null && redPointParams[1] > 0)
			{
				return true;
			}
			if (Singleton<NewArenaModel>.Ref().newArena != null && Singleton<NewArenaModel>.Ref().newArena.GetAvailableStarReward() != null)
			{
				return true;
			}
			if (Singleton<ActiveTaskModel>.Ref().GetRedPointNum(-1) > 0)
			{
				return true;
			}
			if (Singleton<FriendModel>.Ref().GetRedPointNum() > 0)
			{
				return true;
			}
			return Singleton<MailModel>.Ref().GetRedPoint() > 0;
		}
	}
}

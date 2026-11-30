// Ported: all (.cctor). Nothing left PORT?. ScreenResolution/ScreenResolutionOriginal are not set by the .cctor.
using UnityEngine;

namespace Game
{
	public class Constant
	{
		public enum EnumGameModelType
		{
			None = -1,
			Offline = 0,
			Online = 20,
			StandardModeBattle = 1,
			PVEBattle = 2,
			FriendBattle = 3,
			WaitBattle = 4,
			StandardModeIdle = 5,
			StandardModeMatch = 6,
			GameLevel = 7,
			Idle = 8,
			Friend = 9,
			ChangeLineup = 10,
			ArenaChoose = 11,
			ArenaBattle = 12,
			ArenaIdle = 13,
			ArenaMatch = 14,
			Shop = 15,
			WatchBattle = 16,
			Moments = 17,
			PostAMoment = 18,
			ReplyAMoment = 19,
			CardExchange = 21,
			TvBattle = 22,
			RankIdle = 23,
			RankMatch = 24,
			RankBattle = 25,
			RankChoose = 40,
			BattleEnd = 26,
			DrawCards = 27,
			Collecting = 28,
			BattlePass = 29,
			BeingInvited = 30,
			MomentFighting = 31,
			Trial = 33,
			SearchMatching = 34,
			PswMatchBattle = 35,
			InvitaFriendMatch = 36,
			PostCardComment = 37,
			ActivityBattle = 38,
			ActivityIdle = 39
		}

		public enum CardRarity
		{
			Copper = 1,
			Silver = 2,
			Gold = 3
		}

		public enum EnumAnimType
		{
			None = 0,
			Merge = 1
		}

		public static readonly int FRAME_RATE_60 = 60;

		public static readonly int FRAME_RATE_30 = 30;

		public static bool TURORIAL = true;

		public static string DefaultCountryCode = "US";

		// REVIVAL: the original is "http://" + AppInfo.loginUrl + ":10819"; the usercenter base URL comes from RevivalConfig.
		private static readonly string LOGIN_URL_PREFIX = Revival.Game.RevivalConfig.Server;

		public static readonly string DEFAULT_SERVERLIST_URL = LOGIN_URL_PREFIX + "/usercenter/getSvrList";

		public static readonly string DEFAULT_LOGINWEB_URL = LOGIN_URL_PREFIX + "/usercenter/loginWeb";

		public static readonly string DEFAULT_GETNOTICE_URL = LOGIN_URL_PREFIX + "/usercenter/getNewNotify";

		public static readonly string DEFAULT_CDKEY_URL = LOGIN_URL_PREFIX + "/usercenter/receiveCdKey";

		public static readonly string DEFAULT_LOG_URL = LOGIN_URL_PREFIX + "/usercenter/log";

		public static readonly int MAX_RECONNECT_COUNT = 8;

		public static readonly int WAIT_AUTO_RECONNECT_COUNT = 8;

		public static readonly bool STORY = true;

		public static readonly Vector2 DesignResolution = new Vector2(1560f, 720f);

		public static Vector2 ScreenResolution;

		public static Vector2Int ScreenResolutionOriginal;

		public static Color NormalTextColor = new Color(0.956862f, 0.917647f, 0.819607f);

		public static Color DeepColorTextColor = new Color(0.956862f, 0.917647f, 0.039215f, 0.784313f);

		public static Color CanDevelopColor = new Color(0f, 0.996078f, 0.164705f);

		public static Color CantDevelopColor = new Color(0.945098f, 0.37647f, 0.368627f);

		public static Color DefaultImageColor = new Color(0f, 1f, 1f);

		public static Color GrayImageColor = new Color(0f, 0f, 1f);

		public static readonly string IMG_WIFI_0 = "UI_Battle_Signal3";

		public static readonly string IMG_WIFI_1 = "UI_Battle_Signal2";

		public static readonly string IMG_WIFI_2 = "UI_Battle_Signal1";

		public static readonly string IMG_Battery_0 = "UI_Battle_Power1";

		public static readonly string IMG_Battery_1 = "UI_Battle_Power2";

		public static readonly string IMG_Battery_2 = "UI_Battle_Power3";

		public static readonly int KEYWORD_150005 = 150005;

		public static readonly int KEYWORD_150018 = 150018;

		public static readonly Color COLOR_YELLOW = new Color(0.945f, 0.703f, 0.285f);

		public static readonly string COLOR_YELLOW_16 = "#f2b449";

		public static readonly Color COLOR_GREEN = new Color(0.387f, 0.699f, 0.211f);

		public static readonly string COLOR_GREEN_16 = "#63b336";

		public static readonly Color COLOR_RED = new Color(0.695f, 0.25f, 0.285f);

		public static readonly string COLOR_RED_16 = "#b24034";

		public static readonly Color COLOR_BLUE = new Color(0.242f, 0.375f, 0.683f);

		public static readonly string COLOR_BLUE_16 = "#3e60af";

		public static readonly Color COLOR_PURPLE = new Color(0.625f, 0.265f, 0.718f);

		public static readonly string COLOR_PURPLE_16 = "#a044b8";

		public static readonly string COLOR_WHITE_16 = "#FFFAE8";

		public static Color[] ColorList = new Color[5] { COLOR_YELLOW, COLOR_RED, COLOR_BLUE, COLOR_GREEN, COLOR_PURPLE };

		public static string[] ColorList16 = new string[5] { COLOR_YELLOW_16, COLOR_RED_16, COLOR_BLUE_16, COLOR_GREEN_16, COLOR_PURPLE_16 };

		public static readonly WaitForSeconds WaitSec0_5 = new WaitForSeconds(0.5f);

		public static readonly WaitForSeconds WaitSec1 = new WaitForSeconds(1f);

		public static readonly WaitForSeconds WaitSec2 = new WaitForSeconds(2f);

		public static readonly WaitForSeconds WaitSec3 = new WaitForSeconds(3f);

		public static readonly WaitForEndOfFrame WaitForEndOfFrame = new WaitForEndOfFrame();

		public const int SurrenderEmojiID = 0;

		public const int CoinItemId = 120600;

		public const int DiamondItemId = 120601;

		public const int ActiveItemId = 120603;

		public const int CheeseItemId = 120604;

		public const int DrawCardTicketItemId = 120605;

		public const int PVPArenaTickItemId = 120606;

		public const int AppearanceItemId = 120607;

		public const int CardPoolTicketItemId = 120608;

		public const int DrawCardAdvancedKeyItemId = 120637;

		public const int AchieveItemID = 120609;

		public const int ExtraCheeseAwardItemId = 66;

		public static string[] ImgHeroCardTypePath = new string[5] { "UI_Common_Card_CharDefense", "UI_Common_Card_CharAttack", "UI_Common_Card_CharMagic", "UI_Common_Card_CharAssistant", "UI_Common_Card_CharExpert" };

		public static string[] ImgVsTypePath = new string[5] { "UI_Common_VS_Defense", "UI_Common_VS_Attack", "UI_Common_VS_Magic", "UI_Common_VS_Assistant", "UI_Common_VS_Expert" };

		public static string[] ImgCardRarePaths = new string[3] { "UI_Common_Card_CopperIcon", "UI_Common_Card_SilverIcon", "UI_Common_Card_GoldIcon" };

		public static Color[] ImgCardRareColor = new Color[3]
		{
			new Color(0.357f, 0.173f, 0.094f),
			new Color(0.098f, 0.188f, 0.31f),
			new Color(0.416f, 0.184f, 0.027f)
		};

		public static string[] TalentStoneRarityIcon = new string[3] { "UI_Common_TalentPrismCopper", "UI_Common_TalentPrismSilver", "UI_Common_TalentPrismGold" };

		public const string UICardTipPrefab = "UI_Common_Card_Tips";

		public const string CommonHeroABNameFlag = "Hero_Com";

		public const string ResStartGold = "resStartGold";

		public const string ResStartDiamond = "resStartDiamond";

		public const string ResStartCheese = "resStartCheese";

		public const string ResStartAppearance = "resStartAppearance";

		public const string UntaggedTag = "Untagged";

		public const string PCDefaultChannel = "2000";

		public const string ChannelPrefix = "ch_";

		public static bool AutoScaleTextComponent = true;

		public const int MagiclimbecRechargeID = 12;

		public static float LoadTime = 0f;

		public static bool IsLog = true;
	}
}

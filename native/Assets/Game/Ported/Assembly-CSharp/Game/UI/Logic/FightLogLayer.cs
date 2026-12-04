// Ported from the 2.1 arm64 build (Game.UI.Logic.FightLogLayer). All methods ported, .cctor included.
// AddFightLog is empty in the 2.1 build (the log writing was stripped), Save only builds the file name, and Copy only fetches
// the Android clipboard service without putting anything on it: all three kept as they were.
// Revival: Copy's Java calls run only on Android (AndroidJavaClass throws elsewhere).
using System.Collections.Generic;
using System.Globalization;
using System;
using Game.UI.UIMgr;
using Mosframe;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class FightLogLayer : BaseDialogLayer
	{
		public Text TextMsg;

		public DynamicVScrollView LogView;

		public static bool IsShowSysLog = false;

		public const string TurnBeginDiv = "\r\n================\t第{0}的回合({1})开始\t=====";

		public const string TurnEndDiv = "================\t第{0}的回合({1})结束\t=======";

		public const string TalentBeginDiv = "\r\n----------------\t{0}\t天赋开始\t---------";

		public const string TalentEndDiv = "----------------\t{0}\t天赋结束\t-----------";

		public const string TriggerBeginDiv = "\r\n%%%%%%%%%%%%%%%%\t{0}\t触发器开始\t%%%%%%%";

		public const string TriggerEndDiv = "%%%%%%%%%%%%%%%%\t{0}\t触发器结束\t%%%%%%%%%";

		public const string CardBeginDiv = "\r\n%%%%%%%%%%%%%%%%\t{0}\t发牌开始\t%%%%%%%%%";

		public const string CardEndDiv = "%%%%%%%%%%%%%%%%\t{0}\t发牌结束\t%%%%%%%%%%%";

		public const string SkillBeginDiv = "\r\n****************\t{0}\t技能开始\t*********";

		public const string SkillEndDiv = "****************\t{0}\t技能结束\t***********";

		public const string ShowPkgBeginDiv = "\r\n****************\t{0}\t表现包开始\t*******";

		public const string ShowPkgEndDiv = "****************\t{0}\t表现包结束\t*********";

		public const string NormalAtkBeginDiv = "\r\n##############\t{0}\t普攻开始\t#########";

		public const string NormalAtkEndDiv = "##############\t{0}\t普攻结束\t###########";

		public const int LogShowMaxNum = 200;

		public static string BattleBeginTime = "";

		public static string BattleEndTime = "";

		public static string BattleID = "";

		public static bool IsFirstTurn = false;

		public static bool NeedRenew = false;

		public static string LogData = "";

		public static string TotalLogData = "";

		public static List<string> LogDataList = new List<string>(200);

		private static AndroidJavaObject clipboard = null;

		private static AndroidJavaObject activity = null;

		public static void AddFightLog(string log)
		{
		}

		public void Awake()
		{
			if (TextMsg != null)
			{
				TextMsg.text = LogData;
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			LogView.Clear();
			LogView.SetTotalItemCount((SysLogManager.SysLogList.Count > LogDataList.Count) ? SysLogManager.SysLogList.Count : LogDataList.Count);
			if (LogView.scrollRect != null)
			{
				LogView.scrollRect.normalizedPosition = Vector2.zero;
				LogView.scrollRect.StopMovement();
			}
		}

		public void Copy()
		{
			// REVIVAL: the Java clipboard service exists only on Android; AndroidJavaClass throws on other platforms.
			if (Application.platform != RuntimePlatform.Android)
			{
				return;
			}
			activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
			if (activity != null && clipboard == null)
			{
				clipboard = activity.Call<AndroidJavaObject>("getSystemService", new object[1] { "clipboard" });
			}
		}

		public void SwitchSysLog()
		{
			IsShowSysLog = !IsShowSysLog;
			NeedRenew = true;
		}

		public void ClearLog()
		{
			ClearLogData(true);
			if (TextMsg != null)
			{
				TextMsg.text = "";
			}
		}

		public static void ClearLogData(bool IsClearSystemLog = false)
		{
			TotalLogData = "";
			LogDataList.Clear();
			LogData = "";
			if (IsClearSystemLog)
			{
				SysLogManager.ClearLog();
			}
		}

		public static void BuildBattleBeginTime()
		{
			BuildTimeString(ref BattleBeginTime);
		}

		public static void BuildBattleEndTime()
		{
			BuildTimeString(ref BattleEndTime);
		}

		public static void BuildTimeString(ref string timeString)
		{
			CultureInfo provider = CultureInfo.CreateSpecificCulture("zh-CHS");
			timeString = DateTime.UtcNow.ToString("yyyy-MM-dd_hh-mm-ss", provider);
		}

		public void Close()
		{
			LayerManager.CloseLayer();
		}

		public static void Save()
		{
			string.Format("{0}/{2}-{3}_{1}.txt", Application.persistentDataPath, BattleID, BattleBeginTime, BattleEndTime);
		}

		private void Update()
		{
			if (NeedRenew)
			{
				LogView.SetTotalItemCount(IsShowSysLog ? SysLogManager.GetLogMaxNum() : LogDataList.Count);
				NeedRenew = false;
			}
		}

		public static string GetLog(int Index)
		{
			if (IsShowSysLog)
			{
				return SysLogManager.GetLog(Index);
			}
			if (LogDataList.Count > Index)
			{
				return LogDataList[Index];
			}
			return "";
		}
	}
}

// Ported from the 2.1 arm64 build (Game.SDK.SDKManager incl. <>c__DisplayClass45_0).
// All methods ported. Revival: Feiyu (FYSDK2Bridge) and AppsFlyer calls are no-ops; GetInstance builds Revival.Game.RevivalSdk.
using System;
using Game.Manager;
using UnityEngine;
using System.Collections.Generic;

namespace Game.SDK
{
	public class SDKManager
	{
		public const string SDK_EventName_Activation = "reportActivation";

		public const string SDK_EventName_Register = "reportRegister";

		public const string SDK_EventName_ReportOnline = "reportOnline";

		public const string SDK_EventName_ReportFinishGuide = "reportFinishGuide";

		public const string SDK_EventName_ReportSkipGuide = "reportSkipGuide";

		public const string SDK_EventName_ReportStartCheckOut = "reportStartCheckOut";

		public const string SDK_EventName_ReportCancelPay = "reportCancelPay";

		public const string SDK_EventName_ReportPay = "reportPay";

		public const string SDK_EventName_ReportCardLevel = "reportCardLevel";

		public const string SDK_EventName_ReportPaytimes = "reportPaytimes";

		public const string SDK_EventName_ReportPassGolden = "reportPassGolden";

		public const string SDK_EventName_ReportPassPlus = "reportPassPlus";

		public const string SDK_EventName_ReportPaymentTotal = "reportPaymentTotal";

		public const string SDK_EventName_ReportVictoryTotal = "reportVictoryTotal";

		public const string SDK_Event_PayCallback = "SDK_Event_PayCallback";

		public const string SDK_Event_ShareFinish = "SDK_Event_ShareFinish";

		public const string SDK_Event_AccountLinkCheck = "SDK_Event_AccountLinkCheck";

		public const string SDK_Event_AccountLinkCallBack = "SDK_Event_AccountLinkCallBack";

		public const string SDK_Event_LoginSuccess = "SDK_Event_LoginSuccess";

		public const string SDK_Event_Logout = "SDK_Event_Logout";

		public const string SDK_Event_Tutorial_level = "reportTutorialLevel";

		public const string SDK_Event_BattlePass_level = "reportBattlePasslevel";

		public const string SDK_Event_Star_level = "reportStarlevel";

		public const string SDK_Event_Star_UpGrade = "reportStarUpGrade";

		public const string SDK_Event_Unlock_Task = "reportUnlockTask";

		public const string SDK_Event_Unlock_Item = "reportUnlockItem";

		public const string SDK_Event_FinishTask = "reportFinishTask";

		public const string SDK_Event_DiamondDraw = "reportDraw";

		public const string SDK_Event_CardUpGrad = "reportCardUpGrad";

		public const string SDK_Event_FWBonus = "reportFWBounus";

		public const string SDK_Event_BuyGoldCoin = "reportBuyGoldCoin";

		public const string SDK_Event_TradeSuccess = "reportTradSuccess";

		private static SDKInterface _sdk;

		private static List<int> TotalPayments = new List<int>();

		public static bool AUTO_LOGIN { get; set; }

		public static SDKInterface GetInstance()
		{
			if (_sdk == null)
			{
				// REVIVAL: the Feiyu SDK is gone (original: new SDKFeiyu()). RevivalSdk sends payments straight to the server
				// (/usercenter/pay, crystals) and answers like the SDK's pay callback; the rest is the non-SDK behaviour.
				_sdk = new Revival.Game.RevivalSdk();
			}
			return _sdk;
		}

		public static void FYShareAdd()
		{
			if (SysPlatform.IsUsingSDK())
			{
				// REVIVAL: no Feiyu SDK. Original:
				// FYSDK2JsonData data = new FYSDK2JsonData(); data["plugin"] = "FYSHPluginFB";
				// FYSDK2Bridge.GetInstance().CallFunc("FYShare", "add", data);
				Debug.Log("[Feiyu sdk] FYShare.add");
			}
		}

		public static void FYShare(string title, string content, string url)
		{
			if (SysPlatform.IsUsingSDK())
			{
				// REVIVAL: no Feiyu SDK. Original: FYSDK2JsonData {title, content, image = "", url, mediaType = "web"}
				// -> FYSDK2Bridge.GetInstance().CallFunc("FYShare", "share", data).
				Debug.Log(string.Concat(new string[6] { "[Feiyu sdk] FYShare.share title:", title, ", content:", content, ", url:", url }));
			}
		}

		public static void DoKillGame()
		{
			// REVIVAL: no Feiyu SDK. Original: FYSDK2Bridge.GetInstance().DoKillGame() (unconditional), which ends the app
			// (e.g. after "Update complete. Please restart the game!"): the same here.
			UnityEngine.Application.Quit();
		}

		public static void AddSDKEvents(string str, float value = 0f, string key = "")
		{
			SetFaceBookAndFireBaseEvent(str, value);
		}

		private static void SetFaceBookAndFireBaseEvent(string name, float value = 0f)
		{
			try
			{
				if (SysPlatform.IsUsingSDK())
				{
					if (value.Equals(0f))
					{
						// REVIVAL: no Feiyu SDK. Original: FYSDK2Bridge.GetInstance().AddFBEventLog(name);
					}
					else
					{
						// REVIVAL: no Feiyu SDK. Original: FYSDK2Bridge.GetInstance().AddFBParmsEventLog(name, value);
					}
				}
			}
			catch (Exception ex)
			{
				// PORT?: the exception member is a virtual call (vtable 0x178); Message assumed.
				Debug.Log("AddFacebookEvents = " + ex.Message);
			}
		}

		private static void SetAppsFkyerEvent(string name, float value = 0f, string key = "")
		{
			try
			{
				if (value.Equals(0f) || string.IsNullOrEmpty(key))
				{
					// REVIVAL: no AppsFlyer. Original: SDKAppsFlyer.TrackEvent(name);
				}
				else
				{
					Dictionary<string, string> eventValues = new Dictionary<string, string>();
					eventValues.Add(key, value.ToString());
					// REVIVAL: no AppsFlyer. Original: SDKAppsFlyer.TrackEvent(name, eventValues);
				}
			}
			catch (Exception ex)
			{
				// PORT?: the exception member is a virtual call (vtable 0x178); Message assumed.
				Debug.Log("==SDKAppsFlyer = " + ex.Message);
			}
		}

		public static void IsAddEventTotalPayment(int oldTotalPay, int newTotalPay)
		{
			if (TotalPayments.Count == 0)
			{
				string[] array = LoadConfigMgr.GetGlobalConfig("totalPayment").value.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					int result = 0;
					int.TryParse(array[i], out result);
					TotalPayments.Add(result);
				}
			}
			if (TotalPayments.Find((int x) => oldTotalPay < x && newTotalPay >= x) != 0)
			{
				AddSDKEvents("reportPaymentTotal", newTotalPay);
			}
			if (newTotalPay >= 1)
			{
				AddSDKEvents("reportPaytimes");
			}
		}
	}
}

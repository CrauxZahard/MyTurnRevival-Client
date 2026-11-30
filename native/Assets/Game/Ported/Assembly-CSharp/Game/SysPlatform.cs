// Ported: all (from the 2.1 arm64 build; GetOs is the Android build's constant 2). Nothing left PORT?.
using Game.SDK;
using Tools;
using UnityEngine;

namespace Game
{
	public class SysPlatform
	{
		public enum OSEnum
		{
			iOS = 1,
			Android = 2,
			H5 = 3,
			Windows = 4
		}

		public enum SDKAreaEnum
		{
			CN = 1,
			Oversea = 2,
			Japan = 3
		}

		private static bool SDK_FLAG = true;

		public static SDKAreaEnum SDKArea = SDKAreaEnum.Oversea;

		public static void DisableSDK()
		{
			SDK_FLAG = false;
		}

		public static bool IsUsingSDK()
		{
			// REVIVAL: the original returns SDK_FLAG (true unless DisableSDK). No Feiyu/AppsFlyer/Adjust/Bugly SDKs exist here.
			return false;
		}

		public static string GetUuid()
		{
			if (IsUsingSDK())
			{
				return Singleton<SDKData>.Ref().Uuid;
			}
			return "";
		}

		public static bool isLogin()
		{
			if (IsUsingSDK())
			{
				return !string.IsNullOrEmpty(Singleton<SDKData>.Ref().Uuid);
			}
			return true;
		}

		public static bool IsDebug()
		{
			return AppInfo.BuildType.ToLower().Equals("debug");
		}

		public static void HideDebugCompent(GameObject gameObject)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(IsDebug());
			}
		}

		public static int GetOs()
		{
			return 2;
		}
	}
}

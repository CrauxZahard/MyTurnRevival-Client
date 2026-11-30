// Ported: all. The original GetDeviceID already returns SystemInfo.deviceUniqueIdentifier (no Java/ObjC bridge).
using UnityEngine;

namespace Tools
{
	public class ExternalAPI
	{
		public static string GetDeviceID()
		{
			return SystemInfo.deviceUniqueIdentifier;
		}
	}
}

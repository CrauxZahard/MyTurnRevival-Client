// Ported from the 2.1 arm64 build (Game.UI.Logic.SysLogManager incl. .cctor). All methods ported.
// Revival: none needed.
using System.Collections.Generic;
using System.Text;

namespace Game.UI.Logic
{
	public class SysLogManager
	{
		private const int MaxLogCount = 500;

		public static List<string> SysLogList = new List<string>();

		public static void ClearLog()
		{
			SysLogList.Clear();
		}

		public static string BuildAllLogString()
		{
			return BuildLogString(MaxLogCount);
		}

		public static int GetLogMaxNum()
		{
			if (SysLogList.Count > MaxLogCount)
			{
				return MaxLogCount;
			}
			return SysLogList.Count;
		}

		public static string GetLog(int index)
		{
			if (SysLogList.Count <= index)
			{
				return "";
			}
			if (SysLogList.Count > MaxLogCount)
			{
				return SysLogList[index + SysLogList.Count - MaxLogCount];
			}
			return SysLogList[index];
		}

		public static string BuildLogString(int LogMaxNum)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (SysLogList.Count > LogMaxNum)
			{
				for (int i = SysLogList.Count - LogMaxNum; i < SysLogList.Count; i++)
				{
					stringBuilder.AppendFormat(SysLogList[i]);
				}
			}
			else
			{
				for (int j = 0; j < SysLogList.Count; j++)
				{
					stringBuilder.AppendFormat(SysLogList[j]);
				}
			}
			return stringBuilder.ToString();
		}
	}
}

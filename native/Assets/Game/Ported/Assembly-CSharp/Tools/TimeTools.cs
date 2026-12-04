// Ported: all (from the 2.1 arm64 build). Nothing left PORT?.
// Server time = last server timestamp (ms) + elapsed local time since it arrived. The "Pb" variant (AddField.tm of
// every request) uses DateTime.UtcNow for the elapsed part instead of Time.realtimeSinceStartup.
// REVIVAL: the client counts dates in UTC, like the server (seasons, Rank Chest month, pass season, daily/weekly resets):
// the converters keep the 1970 epoch in UTC (the original went through TimeZone.CurrentTimeZone.ToLocalTime) and every
// DateTime.Now in the ported code is DateTime.UtcNow (the live APK patches DateTime.get_Now -> get_UtcNow the same way).
using System;
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class TimeTools
	{
		private long _serverTimeMs;

		private long _updateTimeMs;

		private long _serverTimeMsPb;

		private long _updateTimeMsPb;

		private static DateTime _date1970 = new DateTime(1970, 1, 1);

		public long serverTimeMs
		{
			get
			{
				return _serverTimeMs;
			}
		}

		public long GetServerTime()
		{
			return (long)(Time.realtimeSinceStartup * 1000f - (float)_updateTimeMs) / 1000 + _serverTimeMs / 1000;
		}

		public DateTime GetServerDateTime()
		{
			return ConvertToDateTime(GetServerTime());
		}

		public long GetServerTimeMs()
		{
			return (long)(Time.realtimeSinceStartup * 1000f) - _updateTimeMs + _serverTimeMs;
		}

		public int GetServerTimeMsTolua()
		{
			return (int)((long)(Time.realtimeSinceStartup * 1000f) - _updateTimeMs + _serverTimeMs);
		}

		public void UpdateServerTime(long nowtime)
		{
			_serverTimeMs = nowtime;
			_updateTimeMs = (long)(Time.realtimeSinceStartup * 1000f);
			UpdateServerTimePb(nowtime);
		}

		public long GetServerTimePb()
		{
			return ConvertDateTimeToInt(DateTime.UtcNow) - _updateTimeMsPb / 1000 + _serverTimeMsPb / 1000;
		}

		public long GetServerTimeMsPb()
		{
			return ConvertDateTimeToIntMs(DateTime.UtcNow) - _updateTimeMsPb + _serverTimeMsPb;
		}

		private void UpdateServerTimePb(long nowtime)
		{
			_serverTimeMsPb = nowtime;
			_updateTimeMsPb = ConvertDateTimeToIntMs(DateTime.UtcNow);
		}

		public bool IsCurMonth(long time)
		{
			DateTime dateTime = ConvertToDateTime(time);
			DateTime serverDateTime = GetServerDateTime();
			if (dateTime.Month == serverDateTime.Month)
			{
				return dateTime.Year == serverDateTime.Year;
			}
			return false;
		}

		public bool IsEqualOrGreaterThan(long time)
		{
			return GetServerTime() >= time;
		}

		public bool IsDuringPeriod(long startTime, long endTime)
		{
			long serverTime = GetServerTime();
			if (serverTime >= startTime)
			{
				return serverTime <= endTime;
			}
			return false;
		}

		public static bool Convert(long endTime, out int days, out int hours, out int minutes)
		{
			days = 0;
			hours = 0;
			minutes = 0;
			long serverTime = Singleton<TimeTools>.Ref().GetServerTime();
			if (endTime - serverTime < 1)
			{
				return false;
			}
			TimeSpan timeSpan = ConvertToDateTime(endTime).Subtract(ConvertToDateTime(serverTime));
			days = timeSpan.Days;
			hours = timeSpan.Hours;
			minutes = timeSpan.Minutes;
			return true;
		}

		public static DateTime ConvertToDateTime(long timeStamp)
		{
			return _date1970.AddSeconds(timeStamp);
		}

		public static DateTime ConvertMsToDateTime(long timeStampMs)
		{
			return _date1970.AddMilliseconds(timeStampMs);
		}

		public static long ConvertDateTimeToInt(DateTime time)
		{
			DateTime dateTime = _date1970;
			return (int)(time - dateTime).TotalSeconds;
		}

		public static long ConvertDateTimeToIntMs(DateTime time)
		{
			DateTime dateTime = _date1970;
			return (long)(time - dateTime).TotalMilliseconds;
		}

		public static long CreateCurTime()
		{
			return ConvertDateTimeToInt(DateTime.UtcNow);
		}

		public static long CreateCurTimeMs()
		{
			return ConvertDateTimeToIntMs(DateTime.UtcNow);
		}

		public static string GetTimeStampMs()
		{
			return System.Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalMilliseconds).ToString();
		}

		public static int GetCurMonth()
		{
			return ConvertToDateTime((int)Singleton<TimeTools>.Ref().GetServerTime()).Month;
		}

		public static int GetCurDay()
		{
			return ConvertToDateTime((int)Singleton<TimeTools>.Ref().GetServerTime()).Day;
		}

		public static DayOfWeek GetCurWeek()
		{
			return ConvertToDateTime((int)Singleton<TimeTools>.Ref().GetServerTime()).DayOfWeek;
		}

		public static void SetTimeText(Text txt, long time)
		{
			int num = (int)Singleton<TimeTools>.Ref().GetServerTime();
			DateTime value = ConvertToDateTime(time);
			TimeSpan timeSpan = ConvertToDateTime(num).Subtract(value);
			int days = timeSpan.Days;
			int hours = timeSpan.Hours;
			int minutes = timeSpan.Minutes;
			if (days >= 1)
			{
				txt.text = string.Format(LanguageMgr.LanguageUI("common_time_format_a-few-days-ago"), days);
			}
			else if (hours >= 1)
			{
				txt.text = string.Format(LanguageMgr.LanguageUI("common_time_format_a-few-hours-ago"), hours);
			}
			else if (minutes >= 1)
			{
				txt.text = string.Format(LanguageMgr.LanguageUI("common_time_format_a-few-minutes-ago"), minutes);
			}
			else
			{
				txt.text = string.Format(LanguageMgr.LanguageUI("common_time_format_just-now"), Array.Empty<object>());
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Controller.Battle.BattleDSLParse). All methods ported.
// Command syntax: space separated "key:value" (one to one) and "key=sub:value" (one to many, into a nested dictionary).
using System;
using System.Collections.Generic;
using Tools;

namespace Game.Controller.Battle
{
	public class BattleDSLParse
	{
		public static Dictionary<string, object> Parse(string fullCommand)
		{
			Dictionary<string, object> output = new Dictionary<string, object>();
			int start = Skip(fullCommand, 0, fullCommand.Length);
			while (start != fullCommand.Length)
			{
				int equal = fullCommand.IndexOf('=', start);
				int colon = fullCommand.IndexOf(':', start);
				int space = fullCommand.IndexOf(' ', start);
				bool both = colon != -1 && equal != -1;
				if ((colon == -1 && equal != -1) || (equal < colon && both))
				{
					ParseOneToMul(Utility.CheckSubstring(fullCommand, start, space), ref output);
				}
				else
				{
					if (!(equal == -1 && colon != -1) && !(equal > colon && both))
					{
						throw new ArgumentException(string.Format("命令异常: {0}", fullCommand));
					}
					ParseOneToOne(Utility.CheckSubstring(fullCommand, start, space), ref output);
				}
				int length = fullCommand.Length;
				start = (space == -1) ? length : Skip(fullCommand, space, length);
			}
			return output;
		}

		// First index in [start, end) of a char above ' ', else end.
		private static int Skip(string src, int start, int end)
		{
			for (; start != end; start++)
			{
				if (src[start] > ' ')
				{
					return start;
				}
			}
			return end;
		}

		private static void ParseOneToOne(string value, ref Dictionary<string, object> output)
		{
			int colon = value.IndexOf(':');
			int space = value.IndexOf(' ', colon);
			string key = Utility.CheckSubstring(value, 0, colon);
			string text = Utility.CheckSubstring(value, colon + 1, space);
			if (!output.ContainsKey(key))
			{
				output.Add(key, ParseValue(text));
			}
		}

		private static void ParseOneToMul(string value, ref Dictionary<string, object> output)
		{
			object sub = null;
			int equal = value.IndexOf('=');
			string key = Utility.CheckSubstring(value, 0, equal);
			if (!output.TryGetValue(key, out sub))
			{
				sub = new Dictionary<string, object>();
				output.Add(key, sub);
			}
			Dictionary<string, object> subOutput = sub as Dictionary<string, object>;
			ParseOneToOne(Utility.CheckSubstring(value, equal + 1), ref subOutput);
		}

		private static object ParseValue(string value)
		{
			int intValue;
			if (int.TryParse(value, out intValue))
			{
				return intValue;
			}
			float floatValue;
			if (float.TryParse(value, out floatValue))
			{
				return floatValue;
			}
			return value;
		}
	}
}

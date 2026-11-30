// Ported: all (incl. Data). Only change: ParseNumber parses with the invariant culture (REVIVAL).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MojoUnity
{
	public static class Json
	{
		private class Data
		{
			public string json;

			public int index;

			public StringBuilder sb;

			public Data(string json)
			{
				this.json = json;
				index = 0;
				sb = new StringBuilder();
			}
		}

		private const int JsonObjectInitCapacity = 8;

		private const int JsonArrayInitCapacity = 8;

		public static JsonValue Parse(string json)
		{
			Data data = new Data(json);
			return ParseValue(data);
		}

		private static JsonValue ParseValue(Data data)
		{
			SkipWhiteSpace(data);
			char c = data.json[data.index];
			switch (c)
			{
			case '{':
				return ParseObject(data);
			case '[':
				return ParseArray(data);
			case '"':
				return ParseString(data);
			case '-':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				return ParseNumber(data);
			case 'f':
				if (data.json[data.index + 1] == 'a' && data.json[data.index + 2] == 'l' && data.json[data.index + 3] == 's' && data.json[data.index + 4] == 'e')
				{
					data.index += 5;
					return new JsonValue(JsonType.Bool, 0.0);
				}
				break;
			case 't':
				if (data.json[data.index + 1] == 'r' && data.json[data.index + 2] == 'u' && data.json[data.index + 3] == 'e')
				{
					data.index += 4;
					return new JsonValue(JsonType.Bool, 1.0);
				}
				break;
			case 'n':
				if (data.json[data.index + 1] == 'u' && data.json[data.index + 2] == 'l' && data.json[data.index + 3] == 'l')
				{
					data.index += 4;
					return new JsonValue(JsonType.Null, null);
				}
				break;
			}
			throw new Exception(string.Format("Json ParseValue error on char '{0}' index at '{1}' ", data.json[data.index], data.index));
		}

		private static JsonValue ParseObject(Data data)
		{
			Dictionary<string, JsonValue> dictionary = new Dictionary<string, JsonValue>(8);
			data.index++;
			while (true)
			{
				SkipWhiteSpace(data);
				if (data.json[data.index] == '}')
				{
					break;
				}
				DebugTool.Assert(data.json[data.index] == '"', "Json ParseObject error, char '{0}' should be '\"' ", data.json[data.index]);
				int num = ++data.index;
				while (true)
				{
					char c = data.json[data.index++];
					if (c == '\\')
					{
						data.index++;
					}
					else if (c == '"')
					{
						break;
					}
				}
				string text = data.json.Substring(num, data.index - num - 1);
				SkipWhiteSpace(data);
				DebugTool.Assert(data.json[data.index] == ':', "Json ParseObject error, after key = {0}, char '{1}' should be ':' ", text, data.json[data.index]);
				data.index++;
				dictionary.Add(text, ParseValue(data));
				SkipWhiteSpace(data);
				if (data.json[data.index] == ',')
				{
					data.index++;
					continue;
				}
				DebugTool.Assert(data.json[data.index] == '}', "Json ParseObject error, after key = {0}, char '{1}' should be '}' ", text, data.json[data.index]);
				break;
			}
			data.index++;
			return new JsonValue(JsonType.Object, dictionary);
		}

		private static JsonValue ParseArray(Data data)
		{
			List<JsonValue> list = new List<JsonValue>(8);
			data.index++;
			while (true)
			{
				SkipWhiteSpace(data);
				if (data.json[data.index] == ']')
				{
					break;
				}
				list.Add(ParseValue(data));
				SkipWhiteSpace(data);
				if (data.json[data.index] == ',')
				{
					data.index++;
					continue;
				}
				DebugTool.Assert(data.json[data.index] == ']', "Json ParseArray error, char '{0}' should be ']' ", data.json[data.index]);
				break;
			}
			data.index++;
			return new JsonValue(JsonType.Array, list);
		}

		private static JsonValue ParseString(Data data)
		{
			data.index++;
			int num = data.index;
			string value;
			while (true)
			{
				char c = data.json[data.index++];
				if (c == '"')
				{
					break;
				}
				if (c != '\\')
				{
					continue;
				}
				int num2 = data.index;
				char c2 = data.json[data.index++];
				char value2;
				switch (c2)
				{
				case '"':
					value2 = '"';
					break;
				case '\'':
					value2 = '\'';
					break;
				case '\\':
					value2 = '\\';
					break;
				case '/':
					value2 = '/';
					break;
				case 'b':
					value2 = '\b';
					break;
				case 'f':
					value2 = '\f';
					break;
				case 'n':
					value2 = '\n';
					break;
				case 'r':
					value2 = '\r';
					break;
				case 't':
					value2 = '\t';
					break;
				case 'u':
					value2 = GetUnicodeCodePoint(data.json[data.index], data.json[data.index + 1], data.json[data.index + 2], data.json[data.index + 3]);
					data.index += 4;
					break;
				default:
					// Unknown escape: left in the raw text (start is not moved).
					continue;
				}
				data.sb.Append(data.json, num, num2 - num - 1).Append(value2);
				num = data.index;
			}
			if (data.sb.Length != 0)
			{
				value = data.sb.Append(data.json, num, data.index - num - 1).ToString();
				data.sb.Length = 0;
			}
			else
			{
				value = data.json.Substring(num, data.index - num - 1);
			}
			return new JsonValue(JsonType.String, value);
		}

		private static JsonValue ParseNumber(Data data)
		{
			int index = data.index;
			while (true)
			{
				switch (data.json[++data.index])
				{
				case '+':
				case '-':
				case '.':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
				case 'E':
				case 'e':
					continue;
				}
				break;
			}
			string text = data.json.Substring(index, data.index - index);
			double result;
			// REVIVAL: the original calls double.TryParse(text, out result) (current culture); the invariant culture keeps
			// '.' as the decimal point on PCs with e.g. a German locale. Same result on the original's devices.
			if (double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result))
			{
				return new JsonValue(JsonType.Number, result);
			}
			throw new Exception(string.Format("Json ParseNumber error, can not parse string [{0}]", text));
		}

		private static void SkipWhiteSpace(Data data)
		{
			while (true)
			{
				switch (data.json[data.index])
				{
				case '\t':
				case '\n':
				case '\r':
				case ' ':
					data.index++;
					continue;
				}
				break;
			}
		}

		private static char GetUnicodeCodePoint(char c1, char c2, char c3, char c4)
		{
			return (char)((UnicodeCharToInt(c1) << 12) + (UnicodeCharToInt(c2) << 8) + (UnicodeCharToInt(c3) << 4) + UnicodeCharToInt(c4));
		}

		private static int UnicodeCharToInt(char c)
		{
			switch (c)
			{
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				return c - 48;
			case 'A':
			case 'a':
				return 10;
			case 'B':
			case 'b':
				return 11;
			case 'C':
			case 'c':
				return 12;
			case 'D':
			case 'd':
				return 13;
			case 'E':
			case 'e':
				return 14;
			case 'F':
			case 'f':
				return 15;
			default:
				throw new Exception(string.Format("Json Unicode char '{0}' error", c));
			}
		}
	}
}

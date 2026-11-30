// Ported from the 2.1 arm64 IL2CPP code (Tools.PinyinTools: GetPinyin, GetFirstPinyin). All ported.
// No static tables here: the pinyin data lives in Microsoft's ChnCharInfo.dll (Plugins/Ripped), used through ChineseChar.
using Microsoft.International.Converters.PinYinConverter;

namespace Tools
{
	public class PinyinTools
	{
		public static string GetPinyin(string str)
		{
			string text = string.Empty;
			char c = '\0';
			for (int i = 0; i < str.Length; i++)
			{
				try
				{
					c = str[i];
					ChineseChar chineseChar = new ChineseChar(c);
					string pinyin = chineseChar.Pinyins[0].ToString();
					// Drop the trailing tone digit ("ZHONG1" -> "ZHONG").
					text += pinyin.Substring(0, pinyin.Length - 1);
				}
				catch
				{
					text += c.ToString();
				}
			}
			return text;
		}

		public static string GetFirstPinyin(string str)
		{
			string text = string.Empty;
			char c = '\0';
			for (int i = 0; i < str.Length; i++)
			{
				try
				{
					c = str[i];
					ChineseChar chineseChar = new ChineseChar(c);
					text += chineseChar.Pinyins[0].ToString().Substring(0, 1);
				}
				catch
				{
					text += c.ToString();
				}
			}
			return text;
		}
	}
}

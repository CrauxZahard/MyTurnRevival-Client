// Ported from the 2.1 arm64 IL2CPP code (Tools.SecurityTool.Base64: Encrypt, Decrypt). Nothing left PORT?.
// Decrypt's landing pad (exception type 1 = any) falls back to string.Empty, as the original's catch does.
using System;
using System.Text;

namespace Tools
{
	public class SecurityTool
	{
		public static class Base64
		{
			public static string Encrypt(string src)
			{
				if (string.IsNullOrEmpty(src))
				{
					return string.Empty;
				}
				return Convert.ToBase64String(Encoding.UTF8.GetBytes(src));
			}

			public static string Decrypt(string src)
			{
				if (string.IsNullOrEmpty(src) || src.Length % 4 != 0)
				{
					return string.Empty;
				}
				try
				{
					return Encoding.UTF8.GetString(Convert.FromBase64String(src));
				}
				catch (Exception)
				{
					return string.Empty;
				}
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Config.Cfg_Recharge_JsonData, the members outside the generated config pattern). All members ported.
// tools/native_gen_cfg.py creates this file once and never overwrites it.

namespace Game.Config
{
	public partial class Cfg_Recharge_JsonData
	{
		// Ported (RVA 0x120cbec): countryCode is a list like [["US","USD",199],...]; picks the entry for code, else the
		// Constant.DefaultCountryCode entry.
		public void ParseCountryCode(string code)
		{
			if (!string.IsNullOrEmpty(theCountryCode) || string.IsNullOrEmpty(countryCode))
			{
				return;
			}
			string text = countryCode.Replace("\"", "").Replace("],[", "|");
			text = text.Substring(2);
			text = text.Substring(0, text.Length - 2);
			string[] entries = text.Split('|');
			string defaultCode = string.Empty;
			string defaultCurrency = string.Empty;
			int defaultAmount = 0;
			for (int i = 0; i < entries.Length; i++)
			{
				string[] parts = entries[i].Split(',');
				if (Constant.DefaultCountryCode == parts[0])
				{
					defaultCode = parts[0];
					defaultCurrency = parts[1];
					defaultAmount = int.Parse(parts[2]);
				}
				if (parts[0] == code)
				{
					theCountryCode = parts[0];
					theCurrency = parts[1];
					amountExchange = int.Parse(parts[2]);
					return;
				}
			}
			theCountryCode = defaultCode;
			theCurrency = defaultCurrency;
			amountExchange = defaultAmount;
		}
	}
}

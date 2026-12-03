// Ported from the 2.1 arm64 build (Game.Config.Cfg_Recharge_JsonReader, the members outside the generated config pattern). All members ported.
// tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Recharge_JsonReader
	{
		// Ported (RVA 0x120d0c0).
		public static Cfg_Recharge_JsonData GetRechargeConfig(int id)
		{
			Cfg_Recharge_JsonData value = null;
			Cfg_Recharge_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Recharge_Json.json") as Cfg_Recharge_JsonReader;
			if (reader != null && reader.mDataInFile.TryGetValue(id, out value))
			{
				value.ParseCountryCode(Tools.Singleton<Game.Model.PlayerModel>.Ref().CountryCode);
			}
			return value;
		}

		// Ported (RVA 0x120d1f0).
		public static string GetRechargeAmountText(int id)
		{
			Cfg_Recharge_JsonData rechargeConfig = GetRechargeConfig(id);
			if (rechargeConfig != null)
			{
				return GetRechargeAmountFormat(rechargeConfig.amountExchange, rechargeConfig.theCurrency);
			}
			return string.Empty;
		}

		// Ported (RVA 0x120d268).
		private static string GetRechargeAmountFormat(int amountExchange, string currency)
		{
			if (string.IsNullOrEmpty(currency))
			{
				return string.Empty;
			}
			float num = (float)amountExchange / 100f;
			return num.ToString("#0.##") + " " + Game.Manager.LanguageMgr.LanguageUI("UI_Shop_" + currency);
		}
	}
}

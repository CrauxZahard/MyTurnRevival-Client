// Not ported yet: the members of Cfg_Recharge_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Recharge_JsonReader
	{
		public static Cfg_Recharge_JsonData GetRechargeConfig(int id)
		{
			return null;
		}

		public static string GetRechargeAmountText(int id)
		{
			return null;
		}

		private static string GetRechargeAmountFormat(int amountExchange, string currency)
		{
			return null;
		}
	}
}

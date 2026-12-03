// Ported from the 2.1 arm64 build (Game.Config.Cfg_Equip_JsonData, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.

namespace Game.Config
{
	public partial class Cfg_Equip_JsonData
	{
		// Ported (2.1 arm64): .cctor.
		private static readonly string[] ms_RareName = new string[5] { "common_???", "common_normal", "common_rare", "common_epic", "common_legend" };

		// Ported (2.1 arm64).
		public string GetRareName()
		{
			if (rare < ms_RareName.Length && rare >= 1)
			{
				return Game.Manager.LanguageMgr.LanguageUI(ms_RareName[rare]);
			}
			return Game.Manager.LanguageMgr.LanguageUI("common_???");
		}
	}
}

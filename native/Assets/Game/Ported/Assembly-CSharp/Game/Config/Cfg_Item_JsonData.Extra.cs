// Ported from the 2.1 arm64 build (Game.Config.Cfg_Item_JsonData, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.

namespace Game.Config
{
	public partial class Cfg_Item_JsonData
	{
		// Ported (2.1 arm64).
		public ItemType GetItemType()
		{
			return (ItemType)itemType;
		}
	}
}

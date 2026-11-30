// Not ported yet: the members of Cfg_Item_JsonData outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.

namespace Game.Config
{
	public partial class Cfg_Item_JsonData
	{
		public ItemType GetItemType()
		{
			return ItemType.None;
		}
	}
}

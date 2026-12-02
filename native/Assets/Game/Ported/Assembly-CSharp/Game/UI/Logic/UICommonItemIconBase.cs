// Ported from the 2.1 arm64 build (Game.UI.Logic.UICommonItemIconBase). All methods ported.
using Game.Manager;

namespace Game.UI.Logic
{
	public abstract class UICommonItemIconBase : RecycleAsset
	{
		public int ItemId { get; set; }

		public virtual void Init(int itemId, int num)
		{
			ItemId = itemId;
		}

		public abstract void SetGray(bool gray = true);

		public abstract void OnClick();
	}
}

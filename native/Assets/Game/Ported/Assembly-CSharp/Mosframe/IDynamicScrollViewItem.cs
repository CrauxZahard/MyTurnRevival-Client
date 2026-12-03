// Ported from the 2.1 arm64 build (Mosframe.IDynamicScrollViewItem). All methods ported.
// Revival: none needed.
using UnityEngine.EventSystems;

namespace Mosframe
{
	public class IDynamicScrollViewItem : UIBehaviour
	{
		public DynamicScrollView mDynamicScrollView;

		public virtual void OnUpdateItem(int index)
		{
		}

		public virtual void OnResetExpandItem()
		{
		}

		protected override void OnDestroy()
		{
			mDynamicScrollView = null;
		}
	}
}

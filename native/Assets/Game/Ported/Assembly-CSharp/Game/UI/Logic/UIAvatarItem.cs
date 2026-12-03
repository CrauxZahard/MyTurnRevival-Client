// Ported from the 2.1 arm64 build (Game.UI.Logic.UIAvatarItem). All methods ported.
using Game.Model;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIAvatarItem : UICollectingItem
	{
		public GameObject DisabledMask;

		public GameObject Highlight;

		protected override void ResetOnce()
		{
			base.ResetOnce();
			if (Highlight != null)
			{
				Highlight.SetActive(false);
			}
			SetUsing(false);
		}

		protected override void SetStatus()
		{
			base.SetStatus();
			if (base.Item != null && base.Item.Status == CollectingStatus.Unlocked && DisabledMask != null)
			{
				DisabledMask.SetActive(true);
			}
		}

		protected override void ResetStatus()
		{
			base.ResetStatus();
			if (DisabledMask != null)
			{
				DisabledMask.SetActive(false);
			}
		}

		public override void SetHighlight(bool highlight = true)
		{
			base.SetHighlight(highlight);
			if (Highlight != null)
			{
				Highlight.SetActive(highlight);
			}
		}
	}
}

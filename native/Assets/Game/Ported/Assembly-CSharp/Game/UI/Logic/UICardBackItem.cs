// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardBackItem). All methods ported.
using Game.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardBackItem : UICollectingItem
	{
		public GameObject DisabledMask;

		public Text Name;

		public GameObject Highlight;

		protected override void UIUpdateOnce()
		{
			base.UIUpdateOnce();
			if (Name != null)
			{
				Name.text = Item.Name;
			}
		}

		protected override void ResetOnce()
		{
			base.ResetOnce();
			if (Name != null)
			{
				Name.text = string.Empty;
			}
			if (Highlight != null)
			{
				Highlight.SetActive(false);
			}
		}

		protected override void SetStatus()
		{
			base.SetStatus();
			if (Item != null && Item.Status == CollectingStatus.Unlocked && DisabledMask != null)
			{
				DisabledMask.SetActive(true);
			}
			Revival.Game.CosmeticLocks.SetGray(Icon, Item != null && Item.Status == CollectingStatus.Locked); // REVIVAL: gray like the monuments (2.1: the mask)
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

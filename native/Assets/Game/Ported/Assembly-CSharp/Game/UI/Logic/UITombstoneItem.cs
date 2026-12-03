// Ported from the 2.1 arm64 build (Game.UI.Logic.UITombstoneItem). All methods ported.
using Game.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITombstoneItem : UICollectingItem
	{
		public Material GrayMaterial;

		// .cctor: b = 0x26ef1ac in the .so (70/255); the "gray" really is this yellowish tint in the original.
		protected static Color GrayColor = new Color(1f, 1f, 0.27450982f, 1f);

		public Text Name;

		public GameObject Highlight;

		protected override void UIUpdateOnce()
		{
			base.UIUpdateOnce();
			if (Name != null)
			{
				Name.text = base.Item.Name;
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
			if (base.Item != null && Icon != null)
			{
				Icon.material = (base.Item.Status == CollectingStatus.Activated) ? null : GrayMaterial;
				Icon.color = (base.Item.Status == CollectingStatus.Activated) ? Color.white : GrayColor;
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

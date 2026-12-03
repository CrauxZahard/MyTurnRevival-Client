// Ported from the 2.1 arm64 build (Game.UI.Logic.UIEmojiItem). All methods ported.
using Game.Model;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIEmojiItem : UICollectingItem
	{
		public GameObject DisabledMask;

		protected override void SetStatus()
		{
			base.SetStatus();
			if (base.Item.Status != CollectingStatus.Activated && DisabledMask != null)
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

		protected override void OnItemSelectedEvent(params object[] param)
		{
		}
	}
}

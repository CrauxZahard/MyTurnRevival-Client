// Ported from the 2.1 arm64 build (Game.UI.Logic.UIAvatarFrameItem). All methods ported.
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIAvatarFrameItem : UICollectingItem
	{
		public GameObject DisabledMask;

		public Material GrayMaterial;

		protected static Color GrayColor = new Color(1f, 1f, 0.27450982f, 1f);

		public GameObject Highlight;

		public Image Avatar;

		protected override void UIUpdateOnce()
		{
			base.UIUpdateOnce();
			if (base.Item != null)
			{
				string fullName = (base.Item as CollectingModel.AvatarFrameItem).AvatarPath;
				int inUsingID = Singleton<CollectingModel>.Ref().GetInUsingID(CollectingType.Avatar);
				if (inUsingID != Singleton<PlayerModel>.Ref().BaseInfo.avatarID)
				{
					fullName = CollectingModel.AvatarPath(inUsingID);
				}
				Avatar.sprite = UITools.LoadObject<Sprite>(fullName);
			}
		}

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
			if (base.Item == null)
			{
				return;
			}
			if (base.Item.Status == CollectingStatus.Unlocked && DisabledMask != null)
			{
				DisabledMask.SetActive(true);
			}
			if (Icon != null)
			{
				Revival.Game.CosmeticLocks.SetGray(Icon, base.Item.Status != CollectingStatus.Activated); // REVIVAL: one gray for all cosmetics
				Revival.Game.CosmeticLocks.SetGray(Avatar, base.Item.Status == CollectingStatus.Locked);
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

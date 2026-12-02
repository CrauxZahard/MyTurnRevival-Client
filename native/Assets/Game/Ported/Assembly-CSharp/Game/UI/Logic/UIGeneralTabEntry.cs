// Ported from the 2.1 arm64 build (Game.UI.Logic.UIGeneralTabEntry). All methods ported (incl. ctor field initializers).
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIGeneralTabEntry : UITabEntry
	{
		public Image Icon;

		public Image HighlightIcon;

		public Text Title;

		public Color TitleNormlColor = Color.white;

		public Color TitleHighlightColor = Color.yellow;

		public override void SwapIn()
		{
			// the 2018 SpriteState's third sprite (offset 0x10) is m_DisabledSprite
			Tab.image.sprite = Tab.spriteState.disabledSprite;
			Title.color = TitleHighlightColor;
			if (Icon != null)
			{
				Icon.enabled = false;
			}
			if (HighlightIcon != null)
			{
				HighlightIcon.enabled = true;
			}
		}

		public override void SwapOut()
		{
			Tab.image.sprite = Tab.spriteState.highlightedSprite;
			Title.color = TitleNormlColor;
			if (Icon != null)
			{
				Icon.enabled = true;
			}
			if (HighlightIcon != null)
			{
				HighlightIcon.enabled = false;
			}
		}
	}
}

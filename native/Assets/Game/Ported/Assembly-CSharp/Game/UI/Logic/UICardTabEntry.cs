// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardTabEntry). All methods ported.
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardTabEntry : UITabEntry
	{
		public Image Icon;

		public Color IconNormalColor = Color.white;

		public Color IconHighlightColor = Color.yellow;

		public Text Title;

		public Color TitleNormlColor = Color.white;

		public Color TitleHighlightColor = Color.yellow;

		public override void SwapIn()
		{
			Icon.color = IconHighlightColor;
			Title.color = TitleHighlightColor;
		}

		public override void SwapOut()
		{
			Icon.color = IconNormalColor;
			Title.color = TitleNormlColor;
		}
	}
}

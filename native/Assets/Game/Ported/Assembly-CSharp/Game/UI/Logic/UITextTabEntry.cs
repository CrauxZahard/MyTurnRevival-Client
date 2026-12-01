// Ported from the 2.1 arm64 build (Game.UI.Logic.UITextTabEntry). All methods ported (incl. ctor field initializers).
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITextTabEntry : UITabEntry
	{
		public Text Title;

		public Color TitleNormlColor = Color.white;

		public Color TitleHighlightColor = Color.yellow;

		public override void SwapIn()
		{
			Title.color = TitleHighlightColor;
		}

		public override void SwapOut()
		{
			Title.color = TitleNormlColor;
		}
	}
}

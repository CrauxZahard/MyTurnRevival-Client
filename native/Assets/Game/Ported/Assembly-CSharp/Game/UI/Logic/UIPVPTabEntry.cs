// Ported from the 2.1 arm64 build (Game.UI.Logic.UIPVPTabEntry). All methods ported.
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIPVPTabEntry : UITabEntry
	{
		public GameObject SelectEffect;

		public Text Title;

		public Color DefaulColor;

		public Color HighlightColor;

		public override void SwapIn()
		{
			if (Title != null)
			{
				Title.color = HighlightColor;
			}
			if (SelectEffect != null)
			{
				SelectEffect.gameObject.SetActive(true);
			}
		}

		public override void SwapOut()
		{
			if (Title != null)
			{
				Title.color = DefaulColor;
			}
			if (SelectEffect != null)
			{
				SelectEffect.gameObject.SetActive(false);
			}
		}
	}
}

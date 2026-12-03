// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleEmojiIcon). All methods ported, incl. .cctor
// (normalColor = Color.cyan, disabledColor = Color.blue) and the ctor's interactable = true.
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattleEmojiIcon : UIEmojiIcon
	{
		public Button EmojiButon;

		private static Color normalColor = Color.cyan;

		private static Color disabledColor = Color.blue;

		private bool interactable = true;

		public bool Interactable
		{
			get
			{
				return interactable;
			}
			set
			{
				if (interactable != value)
				{
					interactable = value;
					SetInteractable(value);
				}
			}
		}

		private void SetInteractable(bool interactable)
		{
			Color color = (interactable ? normalColor : disabledColor);
			EmojiButon.interactable = interactable;
			Icon.color = color;
		}
	}
}

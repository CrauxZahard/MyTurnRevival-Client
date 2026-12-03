// Ported from the 2.1 arm64 build (Game.UI.Logic.PvpCardViewPointer). All methods ported.
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI.Logic
{
	public class PvpCardViewPointer : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		[SerializeField]
		private PvpCardView cardView;

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (cardView == null)
			{
				return;
			}
			cardView.OnPointerEnter(eventData);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (cardView == null)
			{
				return;
			}
			cardView.OnPointerExit(eventData);
		}
	}
}

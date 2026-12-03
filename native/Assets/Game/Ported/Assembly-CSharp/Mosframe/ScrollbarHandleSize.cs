// Ported from the 2.1 arm64 build (Mosframe.ScrollbarHandleSize). All methods ported, incl. the ctor field
// initializers (maxSize 1, minSize 0.1).
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Mosframe
{
	[DisallowMultipleComponent]
	public class ScrollbarHandleSize : UIBehaviour
	{
		public float maxSize = 1f;

		public float minSize = 0.1f;

		private ScrollRect scrollRect;

		protected override void Awake()
		{
			base.Awake();
			scrollRect = GetComponent<ScrollRect>();
		}

		protected override void OnEnable()
		{
			scrollRect.onValueChanged.AddListener(onValueChanged);
		}

		protected override void OnDisable()
		{
			scrollRect.onValueChanged.RemoveListener(onValueChanged);
		}

		public void onValueChanged(Vector2 value)
		{
			Scrollbar hbar = scrollRect.horizontalScrollbar;
			if (hbar != null)
			{
				if (hbar.size > maxSize)
				{
					hbar.size = maxSize;
				}
				else if (hbar.size < minSize)
				{
					hbar.size = minSize;
				}
			}
			Scrollbar vbar = scrollRect.verticalScrollbar;
			if (vbar != null)
			{
				if (vbar.size > maxSize)
				{
					vbar.size = maxSize;
				}
				else if (vbar.size < minSize)
				{
					vbar.size = minSize;
				}
			}
		}
	}
}

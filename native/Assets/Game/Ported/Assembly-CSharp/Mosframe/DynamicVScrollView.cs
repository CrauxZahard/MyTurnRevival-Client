// Ported from the 2.1 arm64 build (Mosframe.DynamicVScrollView). All methods ported.
// Revival: none needed.
using UnityEngine;

namespace Mosframe
{
	// PORT?: the original carries [AddComponentMenu(...)] (an editor menu path; its string is not in the dump), left out.
	public class DynamicVScrollView : DynamicScrollView
	{
		protected override float contentAnchoredPosition
		{
			get
			{
				if (_contentRect == null)
				{
					return 0f;
				}
				return -_contentRect.anchoredPosition.y;
			}
			set
			{
				if (!(_contentRect == null))
				{
					_contentRect.anchoredPosition = new Vector2(_contentRect.anchoredPosition.x, -value);
				}
			}
		}

		protected override float contentSize
		{
			get
			{
				return _contentRect.rect.height;
			}
		}

		protected override float viewportSize
		{
			get
			{
				return _viewportRect.rect.height;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_direction = Direction.Vertical;
			_itemSize = itemPrototype.rect.height;
		}
	}
}

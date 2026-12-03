// Ported from the 2.1 arm64 build (Mosframe.DynamicHScrollView). All methods ported.
// Revival: none needed.
using UnityEngine;

namespace Mosframe
{
	// PORT?: the original carries [AddComponentMenu(...)] (an editor menu path; its string is not in the dump), left out.
	public class DynamicHScrollView : DynamicScrollView
	{
		protected override float contentAnchoredPosition
		{
			get
			{
				return _contentRect.anchoredPosition.x;
			}
			set
			{
				_contentRect.anchoredPosition = new Vector2(value, _contentRect.anchoredPosition.y);
			}
		}

		protected override float contentSize
		{
			get
			{
				return _contentRect.rect.width;
			}
		}

		protected override float viewportSize
		{
			get
			{
				return _viewportRect.rect.width;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_direction = Direction.Horizontal;
			_itemSize = itemPrototype.rect.width;
		}
	}
}

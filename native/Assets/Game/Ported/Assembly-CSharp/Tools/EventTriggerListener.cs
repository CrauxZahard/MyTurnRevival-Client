// Ported from the 2.1 arm64 build (Tools.EventTriggerListener). All methods ported.
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tools
{
	public class EventTriggerListener : EventTrigger
	{
		public delegate void VoidDelegate(GameObject go);

		public VoidDelegate onClick;

		public VoidDelegate onDown;

		public VoidDelegate onEnter;

		public VoidDelegate onExit;

		public VoidDelegate onUp;

		public VoidDelegate onSelect;

		public VoidDelegate onUpdateSelect;

		public static EventTriggerListener Get(GameObject go)
		{
			EventTriggerListener eventTriggerListener = go.GetComponent<EventTriggerListener>();
			if (eventTriggerListener == null)
			{
				return go.AddComponent<EventTriggerListener>();
			}
			return eventTriggerListener;
		}

		public override void OnPointerClick(PointerEventData eventData)
		{
			if (onClick != null)
			{
				onClick(gameObject);
			}
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
			if (onDown != null)
			{
				onDown(gameObject);
			}
		}

		public override void OnPointerEnter(PointerEventData eventData)
		{
			if (onEnter != null)
			{
				onEnter(gameObject);
			}
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
			if (onExit != null)
			{
				onExit(gameObject);
			}
		}

		public override void OnPointerUp(PointerEventData eventData)
		{
			if (onUp != null)
			{
				onUp(gameObject);
			}
		}

		public override void OnSelect(BaseEventData eventBaseData)
		{
			if (onSelect != null)
			{
				onSelect(gameObject);
			}
		}

		public override void OnUpdateSelected(BaseEventData eventBaseData)
		{
			if (onUpdateSelect != null)
			{
				onUpdateSelect(gameObject);
			}
		}
	}
}

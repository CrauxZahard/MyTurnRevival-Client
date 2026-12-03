// Ported from the 2.1 arm64 build (TouchEvent). All methods ported, incl. the ctor's UnityEvent initializers.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class TouchEvent : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
	public UnityEvent onPress = new UnityEvent();

	public UnityEvent onPressEnd = new UnityEvent();

	public UnityEvent onRelease = new UnityEvent();

	private bool _isPressBegin;

	private Vector2 _lastPointerPosition;

	public void OnPointerDown(PointerEventData eventData)
	{
		_lastPointerPosition = eventData.position;
		OnPress();
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (eventData.position == _lastPointerPosition)
		{
			OnPressEnd();
			OnRelease();
		}
	}

	public void OnDrop(PointerEventData eventData)
	{
		OnPressEnd();
		OnRelease();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		OnPress();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		OnPressEnd();
	}

	private void OnPress()
	{
		if (_isPressBegin)
		{
			return;
		}
		_isPressBegin = true;
		onPress.Invoke();
	}

	private void OnPressEnd()
	{
		if (!_isPressBegin)
		{
			return;
		}
		_isPressBegin = false;
		onPressEnd.Invoke();
	}

	private void OnRelease()
	{
		onRelease.Invoke();
	}
}

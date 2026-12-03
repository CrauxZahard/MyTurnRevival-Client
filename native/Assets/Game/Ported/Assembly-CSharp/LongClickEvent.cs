// Ported from the 2.1 arm64 build (LongClickEvent). All methods ported, incl. ctor field initializers (hold 0.5 s,
// scroll check 0.1).
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class LongClickEvent : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler, IDropHandler
{
	public UnityEvent onLongPress = new UnityEvent();

	public UnityEvent onLongPressEnd = new UnityEvent();

	public UnityEvent onLongPressCancel = new UnityEvent();

	private readonly float _holdTime = 0.5f;

	private readonly float _scrollCheckDistance = 0.1f;

	private bool _isLongPressBegin;

	private Vector2 _lastPointerPosition;

	private Vector3 _lastGameObjectPos;

	public void OnPointerDown(PointerEventData eventData)
	{
		_lastGameObjectPos = transform.position;
		_lastPointerPosition = eventData.position;
		Invoke("OnLongPress", _holdTime);
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (eventData.position == _lastPointerPosition)
		{
			DoLongPressEnd();
		}
		else
		{
			DoLongPressCancel();
		}
	}

	public void OnDrop(PointerEventData eventData)
	{
		DoLongPressEnd();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		DoLongPressCancel();
	}

	private void DoLongPressEnd()
	{
		CancelInvoke("OnLongPress");
		OnLongPressEnd();
	}

	private void DoLongPressCancel()
	{
		CancelInvoke("OnLongPress");
		OnLongPressCancel();
	}

	private void OnLongPress()
	{
		if (Mathf.Abs(_lastGameObjectPos.y - transform.position.y) < _scrollCheckDistance)
		{
			_isLongPressBegin = true;
			onLongPress.Invoke();
		}
	}

	private void OnLongPressEnd()
	{
		if (_isLongPressBegin)
		{
			_isLongPressBegin = false;
			onLongPressEnd.Invoke();
		}
	}

	private void OnLongPressCancel()
	{
		if (_isLongPressBegin)
		{
			_isLongPressBegin = false;
			onLongPressCancel.Invoke();
		}
	}
}

// Ported from the 2.1 arm64 build (ScrollRectEx). All methods ported.
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollRectEx : ScrollRect
{
	public Action BeginAction;

	public Action DragAction;

	public Action EndDragAction;

	public Action<Vector2> OnValueChanged;

	private bool _dragging;

	public bool dragging
	{
		get
		{
			return _dragging;
		}
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		_dragging = true;
		base.OnBeginDrag(eventData);
		if (BeginAction != null)
		{
			BeginAction();
		}
	}

	public override void OnDrag(PointerEventData eventData)
	{
		base.OnDrag(eventData);
		if (DragAction != null)
		{
			DragAction();
		}
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		_dragging = false;
		base.OnEndDrag(eventData);
		if (EndDragAction != null)
		{
			EndDragAction();
		}
	}

	public void ScrollViewValueChange(Vector2 vector2)
	{
		if (OnValueChanged != null)
		{
			OnValueChanged(vector2);
		}
	}
}

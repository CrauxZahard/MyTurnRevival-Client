// Ported from the 2.1 arm64 build (UIMutilAwardScrollRect). All methods ported.
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIMutilAwardScrollRect : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	public ScrollRect sRect;

	private bool _isDrag;

	private float _beginMove_X;

	public Action LeftMove;

	public Action RightMove;

	public float m_targetPos { get; set; }

	public float smooting { get; set; }

	private void Update()
	{
		if (!_isDrag)
		{
			sRect.horizontalNormalizedPosition = Mathf.Lerp(sRect.horizontalNormalizedPosition, m_targetPos, Time.deltaTime * smooting);
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		_beginMove_X = eventData.position.x;
		_isDrag = true;
	}

	public void OnDrag(PointerEventData eventData)
	{
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (eventData.position.x - _beginMove_X > 100f)
		{
			if (LeftMove != null)
			{
				LeftMove();
			}
		}
		else if (RightMove != null)
		{
			RightMove();
		}
		_isDrag = false;
	}
}

// Ported: all (field initializers from .ctor). Nothing left PORT?.
using UnityEngine;
using UnityEngine.EventSystems;

public class PointerClickListener : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
	public delegate void VoidDelegate(GameObject go);

	public delegate void VoidDelegate2(GameObject go, params object[] param);

	public delegate void VoidDelegateLongBegin(GameObject go);

	public delegate void VoidDelegateLongBegin2(GameObject go, params object[] param);

	public delegate void VoidDelegateLongEnd(GameObject go);

	public delegate void VoidDelegateLongEnd2(GameObject go, params object[] param);

	public VoidDelegate onClick;

	public VoidDelegate2 onClick2;

	private bool _clickIntervalCheck;

	private object[] _mParameter;

	private float _lastClickTime;

	private float _clickInterval = 1f;

	public VoidDelegateLongBegin onLongClickBegin;

	public VoidDelegateLongBegin2 onLongClickBegin2;

	public VoidDelegateLongEnd onLongClickEnd;

	public VoidDelegateLongEnd2 onLongClickEnd2;

	private bool _needLongClick;

	private float _longClickInterval = 0.36f;

	private float _longClickTime;

	private bool _isPointerDown;

	private bool _longPressTriggered;

	private object[] _mParameterBeginLongClick;

	private object[] _mParameterEndLongClick;

	public void SetParam(params object[] param)
	{
		_mParameter = param;
	}

	public void SetParamBeginLongClick(params object[] param)
	{
		_mParameterBeginLongClick = param;
	}

	public void SetParamEndLongClick(params object[] param)
	{
		_mParameterEndLongClick = param;
	}

	private void OnDestroy()
	{
		onClick = null;
		onClick2 = null;
		onLongClickBegin = null;
		onLongClickBegin2 = null;
		onLongClickEnd = null;
		onLongClickEnd2 = null;
	}

	public static PointerClickListener Get(GameObject go, params object[] param)
	{
		// param is not used by the original.
		PointerClickListener pointerClickListener = go.GetComponent<PointerClickListener>();
		if (pointerClickListener == null)
		{
			return go.AddComponent<PointerClickListener>();
		}
		return pointerClickListener;
	}

	public void EnableClickIntervalCheck(bool enable)
	{
		_clickIntervalCheck = enable;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (_clickIntervalCheck)
		{
			if (Time.fixedTime - _lastClickTime < _clickInterval)
			{
				return;
			}
			_lastClickTime = Time.fixedTime;
		}
		if (_longPressTriggered)
		{
			return;
		}
		if (_mParameter != null)
		{
			if (onClick2 != null)
			{
				onClick2(base.gameObject, _mParameter);
			}
		}
		else if (onClick != null)
		{
			onClick(base.gameObject);
		}
	}

	public void EnableLongClick(bool enable)
	{
		_needLongClick = enable;
	}

	private void Update()
	{
		if (!_needLongClick || !_isPointerDown || _longPressTriggered || !(Time.fixedTime - _longClickTime > _longClickInterval))
		{
			return;
		}
		if (_mParameterBeginLongClick != null)
		{
			if (onLongClickBegin2 != null)
			{
				onLongClickBegin2(base.gameObject, _mParameterBeginLongClick);
			}
		}
		else if (onLongClickBegin != null)
		{
			onLongClickBegin(base.gameObject);
		}
		_longPressTriggered = true;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (_needLongClick)
		{
			_isPointerDown = true;
			_longPressTriggered = false;
			_longClickTime = Time.fixedTime;
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (!_needLongClick)
		{
			return;
		}
		_isPointerDown = false;
		if (!(Time.fixedTime - _longClickTime > _longClickInterval))
		{
			return;
		}
		if (_mParameterEndLongClick != null)
		{
			if (onLongClickEnd2 != null)
			{
				onLongClickEnd2(base.gameObject, _mParameterEndLongClick);
			}
		}
		else if (onLongClickEnd != null)
		{
			onLongClickEnd(base.gameObject);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (_needLongClick)
		{
			_isPointerDown = false;
		}
	}
}

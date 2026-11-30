// Ported from the 2.1 arm64 IL2CPP code (Tools.UITouchEffect incl. TouchAttr). All ported.
using Game.UI.Logic;
using UnityEngine;

namespace Tools
{
	public class UITouchEffect : MonoBehaviour
	{
		private class TouchAttr
		{
			public int touchId { get; set; }

			public float deltaTime { get; set; }

			public TouchAttr(int touchId)
			{
				this.touchId = touchId;
				deltaTime = 0f;
			}

			public void Reset()
			{
				touchId = 0;
				deltaTime = 0f;
			}
		}

		public Camera UICamera;

		private const float MOVE_INTERVAL = 0.2f;

		private const float LONG_PRESS_INTERVAL = 0.3f;

		private RectTransform _rectTrans;

		private TouchAttr _touch = new TouchAttr(0);

		private void Awake()
		{
			_rectTrans = GetComponent<RectTransform>();
		}

		private void OnDestroy()
		{
			_touch = null;
		}

		private void Update()
		{
			if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
			{
				FingerTouches();
			}
			else
			{
				MouseTouch();
			}
		}

		private void MouseTouch()
		{
			if (Input.GetMouseButtonDown(0))
			{
				PlayEffect(Input.mousePosition);
			}
			if (Input.GetMouseButtonUp(0))
			{
				_touch.Reset();
			}
		}

		private void FingerTouches()
		{
			if (Input.touchCount < 1)
			{
				return;
			}
			Touch touch = Input.GetTouch(0);
			switch (touch.phase)
			{
			case TouchPhase.Began:
				PlayEffect(touch.position);
				break;
			case TouchPhase.Ended:
				if (_touch.touchId >= 1)
				{
					_touch.Reset();
				}
				break;
			}
		}

		private void PlayEffect(Vector2 position)
		{
			UITouchEffectItem uITouchEffectItem = UxShareManager.CreateShareUI<UITouchEffectItem>("CommonTouchEffect", transform);
			if (uITouchEffectItem != null)
			{
				uITouchEffectItem.gameObject.SetActive(false);
			}
			if (uITouchEffectItem != null)
			{
				uITouchEffectItem.transform.localPosition = ScreenPointToLocalPoint(position);
				uITouchEffectItem.PlayEffect();
			}
		}

		private Vector2 ScreenPointToLocalPoint(Vector2 screenPoint)
		{
			Vector2 localPoint = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_rectTrans, screenPoint, UICamera, out localPoint);
			return localPoint;
		}
	}
}

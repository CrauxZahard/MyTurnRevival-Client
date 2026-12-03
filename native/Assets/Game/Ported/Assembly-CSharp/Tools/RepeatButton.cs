// Ported from the 2.1 arm64 build (Tools.RepeatButton). All methods ported, incl. ctor field initializers
// (interval 0.1, both events created).
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Tools
{
	public class RepeatButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		public bool invokeOnce;

		private bool hadInvoke;

		public float interval = 0.1f;

		private bool isPointerDown;

		private float recordTime;

		public UnityEvent OnPress = new UnityEvent();

		public UnityEvent OnRelease = new UnityEvent();

		private void Start()
		{
		}

		private void Update()
		{
			if ((!invokeOnce || !hadInvoke) && isPointerDown && Time.time - recordTime > interval)
			{
				OnPress.Invoke();
				hadInvoke = true;
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			isPointerDown = true;
			recordTime = Time.time;
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			isPointerDown = false;
			hadInvoke = false;
			OnRelease.Invoke();
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			isPointerDown = false;
			hadInvoke = false;
			OnRelease.Invoke();
		}
	}
}

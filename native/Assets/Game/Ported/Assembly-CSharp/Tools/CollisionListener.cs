// Ported from the 2.1 arm64 build (Tools.CollisionListener). All methods ported.
using UnityEngine;
using UnityEngine.Events;

namespace Tools
{
	public sealed class CollisionListener : MonoBehaviour
	{
		public Camera Camera;

		public GameObject Target;

		public UnityEvent OnCollisionEvent;

		private void Update()
		{
			Vector2 screenPos;
			bool touched;
			if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
			{
				touched = TouchPosition(out screenPos);
			}
			else
			{
				touched = MousePosition(out screenPos);
			}
			if (!touched)
			{
				return;
			}
			Ray ray = Camera.ScreenPointToRay(screenPos);
			RaycastHit hit;
			if (Physics.Raycast(ray, out hit) && Target == hit.collider.gameObject && OnCollisionEvent != null)
			{
				OnCollisionEvent.Invoke();
			}
		}

		private bool TouchPosition(out Vector2 screenPos)
		{
			Touch touch = default(Touch);
			int touchCount = Input.touchCount;
			if (touchCount > 0)
			{
				touch = Input.GetTouch(0);
				screenPos = touch.position;
			}
			else
			{
				screenPos = Vector2.zero;
			}
			return touchCount > 0;
		}

		private bool MousePosition(out Vector2 screenPos)
		{
			bool down = Input.GetMouseButtonDown(0);
			if (down)
			{
				screenPos = Input.mousePosition;
			}
			else
			{
				screenPos = Vector2.zero;
			}
			return down;
		}
	}
}

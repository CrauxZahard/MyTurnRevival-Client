// Ported from the 2.1 arm64 IL2CPP code (SuperScrollView.ClickEventListener). All ported.
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SuperScrollView
{
	public class ClickEventListener : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
	{
		private Action<GameObject> mClickedHandler;

		private Action<GameObject> mDoubleClickedHandler;

		private Action<GameObject> mOnPointerDownHandler;

		private Action<GameObject> mOnPointerUpHandler;

		private bool mIsPressed;

		public bool IsPressd
		{
			get
			{
				return mIsPressed;
			}
		}

		public static ClickEventListener Get(GameObject obj)
		{
			ClickEventListener listener = obj.GetComponent<ClickEventListener>();
			if (listener == null)
			{
				listener = obj.AddComponent<ClickEventListener>();
			}
			return listener;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.clickCount == 2)
			{
				if (mDoubleClickedHandler != null)
				{
					mDoubleClickedHandler(gameObject);
				}
			}
			else if (mClickedHandler != null)
			{
				mClickedHandler(gameObject);
			}
		}

		public void SetClickEventHandler(Action<GameObject> handler)
		{
			mClickedHandler = handler;
		}

		public void SetDoubleClickEventHandler(Action<GameObject> handler)
		{
			mDoubleClickedHandler = handler;
		}

		public void SetPointerDownHandler(Action<GameObject> handler)
		{
			mOnPointerDownHandler = handler;
		}

		public void SetPointerUpHandler(Action<GameObject> handler)
		{
			mOnPointerUpHandler = handler;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			mIsPressed = true;
			if (mOnPointerDownHandler != null)
			{
				mOnPointerDownHandler(gameObject);
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			mIsPressed = false;
			if (mOnPointerUpHandler != null)
			{
				mOnPointerUpHandler(gameObject);
			}
		}
	}
}

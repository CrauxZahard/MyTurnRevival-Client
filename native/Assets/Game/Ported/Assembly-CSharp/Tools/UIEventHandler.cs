// Ported from the 2.1 arm64 build (Tools.UIEventHandler incl. <>c__DisplayClass20_0/21_0 as lambdas). All methods
// ported, incl. ctor field initializers (_lastPointerId = -1). Tweens: DOMove 0.2s, Ease.OutExpo (0x12).
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Tools
{
	public class UIEventHandler : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
	{
		public delegate void EventCallback(UIEventHandler handler);

		public Vector2 BeginDragEventPosition = Vector2.zero;

		public Vector3 BeginDragWorldPosition = Vector3.zero;

		private int _lastPointerId = -1;

		public Object ExtendObj;

		public bool IsEnableDrag;

		public EventCallback BeginDragCallbackFunc;

		public EventCallback DragingCallbackFunc;

		public EventCallback EndDragCallbackFunc;

		public EventCallback ClickCallbackFunc;

		public EventCallback DownCallbackFunc;

		public EventCallback UpCallbackFunc;

		private Camera ms_UICamera;

		private Camera GetUICamera()
		{
			if (ms_UICamera != null)
			{
				return ms_UICamera;
			}
			GameObject canvasObj = GameObject.Find("LayerUI/Canvas");
			if (canvasObj == null)
			{
				return null;
			}
			Canvas canvas = canvasObj.GetComponent<Canvas>();
			if (canvas == null)
			{
				return null;
			}
			ms_UICamera = canvas.worldCamera;
			return ms_UICamera;
		}

		public void SetEnableDrag(bool flag)
		{
			IsEnableDrag = flag;
		}

		public Vector3 GetRayToZPos(float z, ref Ray ray)
		{
			return ray.origin + ray.direction * ((z - ray.origin.z) / ray.direction.z);
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (!IsEnableDrag || _lastPointerId != eventData.pointerId)
			{
				return;
			}
			Camera uICamera = GetUICamera();
			if (uICamera == null)
			{
				return;
			}
			Ray ray = uICamera.ScreenPointToRay(eventData.position);
			Vector3 rayToZPos = GetRayToZPos(transform.position.z, ref ray);
			if (transform.parent != null)
			{
				transform.localPosition = transform.parent.InverseTransformPoint(rayToZPos);
			}
			else
			{
				transform.localPosition = rayToZPos;
			}
			if (DragingCallbackFunc != null)
			{
				DragingCallbackFunc(this);
			}
		}

		public void OnDragOld(PointerEventData eventData)
		{
			if (!IsEnableDrag || _lastPointerId != eventData.pointerId)
			{
				return;
			}
			Camera uICamera = GetUICamera();
			if (uICamera == null)
			{
				return;
			}
			Vector3 vector = eventData.position - BeginDragEventPosition;
			// The original divides DesignResolution.y by Screen.height for both axes.
			float num = Game.Constant.DesignResolution.y / (float)Screen.height;
			float num2 = Game.Constant.DesignResolution.y / (float)Screen.height;
			vector.x *= num;
			vector.y *= num2;
			if (transform.parent != null)
			{
				transform.localPosition = transform.parent.InverseTransformPoint(BeginDragWorldPosition) + vector;
			}
			else
			{
				transform.localPosition = BeginDragWorldPosition + vector;
			}
			if (DragingCallbackFunc != null)
			{
				DragingCallbackFunc(this);
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (IsEnableDrag)
			{
				BeginDragEventPosition = eventData.position;
				BeginDragWorldPosition = transform.position;
				_lastPointerId = eventData.pointerId;
				if (BeginDragCallbackFunc != null)
				{
					BeginDragCallbackFunc(this);
				}
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			_lastPointerId = -1;
			if (IsEnableDrag && EndDragCallbackFunc != null)
			{
				EndDragCallbackFunc(this);
			}
		}

		public void MoveBackToBeginDrag(UnityAction animFinishCallback = null)
		{
			bool isEnableDrag = IsEnableDrag;
			IsEnableDrag = false;
			DOTween.Sequence().Insert(0f, transform.DOMove(BeginDragWorldPosition, 0.2f)).SetEase(Ease.OutExpo).SetId("UIEventHandler_MoveBack")
				.OnComplete(delegate
				{
					IsEnableDrag = isEnableDrag;
					if (animFinishCallback != null)
					{
						animFinishCallback();
					}
				});
		}

		public void MoveTo(Vector3 position, UnityAction animFinishCallback = null)
		{
			bool isEnableDrag = IsEnableDrag;
			IsEnableDrag = false;
			DOTween.Sequence().Insert(0f, transform.DOMove(position, 0.2f)).SetEase(Ease.OutExpo).SetId("UIEventHandler_MoveTo")
				.OnComplete(delegate
				{
					IsEnableDrag = isEnableDrag;
					if (animFinishCallback != null)
					{
						animFinishCallback();
					}
				});
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (ClickCallbackFunc != null)
			{
				ClickCallbackFunc(this);
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (DownCallbackFunc != null)
			{
				DownCallbackFunc(this);
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (UpCallbackFunc != null)
			{
				UpCallbackFunc(this);
			}
		}
	}
}

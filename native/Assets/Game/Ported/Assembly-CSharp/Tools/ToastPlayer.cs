// Ported: all. Nothing left PORT?.
using System.Collections.Generic;
using Game.Manager;
using Game.UI.Logic;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class ToastPlayer : MonoBehaviour
	{
		public enum PlayMode
		{
			MinPlayTick = 0,
			LastPlayEnd = 1
		}

		public const string TOASTPANEL_PATH = "UI_Common_Toast_ToastPanel_Prefab";

		public const string POS_CONTROL = "PosControl";

		public const string CRIT_IMAGE = "CritImage";

		public const string TEXT = "Text";

		public const string IMAGE = "Image";

		public Queue<Toast> ToastList = new Queue<Toast>();

		private Toast m_PlayingToast;

		public ToastPanel toastPanel;

		public PlayMode playMode = PlayMode.LastPlayEnd;

		private float MinPlayTick = 0.2f;

		private float PassTime;

		private int PlayingAnim;

		public ToastManage.Kind CanvasType;

		public static ToastPlayer Create(PlayMode mode = PlayMode.LastPlayEnd)
		{
			GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("UI_Common_Toast_ToastPanel_Prefab"));
			if (gameObject == null)
			{
				return null;
			}
			ToastPlayer toastPlayer = gameObject.GetComponent<ToastPlayer>();
			if (toastPlayer == null)
			{
				toastPlayer = gameObject.AddComponent<ToastPlayer>();
			}
			toastPlayer.toastPanel = gameObject.GetComponent<ToastPanel>();
			toastPlayer.playMode = mode;
			return toastPlayer;
		}

		public void SetParent(GameObject parent, ToastManage.Kind kind)
		{
			CanvasType = kind;
			SetCanvas(parent);
			SetPos(parent);
		}

		private void SetCanvas(GameObject parent)
		{
			Canvas canvas = toastPanel.canvas;
			if (CanvasType == ToastManage.Kind.Top)
			{
				canvas.transform.SetParent(parent.transform);
				toastPanel.canvas.renderMode = RenderMode.ScreenSpaceOverlay;
				toastPanel.canvas.transform.position = Vector3.zero;
				CanvasScaler canvasScaler = toastPanel.canvasScaler;
				canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
				canvasScaler.referenceResolution = new Vector2(1280f, 720f);
				canvasScaler.matchWidthOrHeight = 0f;
			}
			else
			{
				canvas.gameObject.layer = LayerMask.NameToLayer("TransparentFX");
				toastPanel.canvas.sortingLayerName = "UITOP";
				toastPanel.canvas.transform.SetParent(parent.transform);
				toastPanel.canvas.renderMode = RenderMode.WorldSpace;
				toastPanel.canvas.worldCamera = PvpScene.Instance.SelectTargetFx;
				toastPanel.canvas.transform.localScale = parent.transform.lossyScale;
				toastPanel.canvas.gameObject.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero;
			}
		}

		private void SetPos(GameObject parent)
		{
			Transform transform = toastPanel.posControl.transform;
			if (CanvasType != ToastManage.Kind.World)
			{
				transform.position = Vector3.zero;
				return;
			}
			transform.localScale = Vector3.one * 0.02f;
			toastPanel.posControl.SetParentNode(parent);
			toastPanel.posControl.IsUpdate(true);
		}

		private void SetToastObject(GameObject toastObject)
		{
			switch (CanvasType)
			{
			case ToastManage.Kind.Top:
				toastObject.transform.localScale = Vector3.one * 80f;
				break;
			case ToastManage.Kind.World:
				toastObject.transform.localScale = Vector3.one;
				break;
			}
		}

		public void Play(Toast toast)
		{
			if (CanvasType == ToastManage.Kind.Top && playMode == PlayMode.LastPlayEnd)
			{
				if (m_PlayingToast != null)
				{
					OnPlayEndListener();
				}
				BeginPlayingToast(toast);
				m_PlayingToast = toast;
			}
			else
			{
				toast.gameObject.SetActive(false);
				ToastList.Enqueue(toast);
				if (playMode == PlayMode.LastPlayEnd && !base.enabled)
				{
					RunToast();
				}
			}
			base.enabled = true;
		}

		private void Update()
		{
			if (playMode == PlayMode.LastPlayEnd)
			{
				return;
			}
			if (ToastList.Count == 0)
			{
				base.enabled = false;
			}
			if (PlayingAnim != 0 && PassTime < MinPlayTick)
			{
				PassTime += Time.deltaTime;
				return;
			}
			PassTime = 0f;
			PlayingAnim++;
			// Same as BeginPlayingToast, minus its null check (inlined in the original).
			Toast toast = ToastList.Dequeue();
			toast.gameObject.SetActive(true);
			SetCanvas(toast.ParentNode);
			SetPos(toast.ParentNode);
			toast.ToastAnim.SetCallBack(OnPlayEndListener);
			toast.transform.SetParent(toastPanel.posControl.transform);
			toast.transform.localPosition = Vector3.zero;
			toast.transform.localScale = Vector3.one;
		}

		private void RunToast()
		{
			if (ToastList.Count >= 1)
			{
				BeginPlayingToast(ToastList.Dequeue());
			}
			else
			{
				base.enabled = false;
			}
		}

		private void BeginPlayingToast(Toast toast)
		{
			if (!(toast == null))
			{
				toast.gameObject.SetActive(true);
				SetCanvas(toast.ParentNode);
				SetPos(toast.ParentNode);
				toast.ToastAnim.SetCallBack(OnPlayEndListener);
				toast.transform.SetParent(toastPanel.posControl.transform);
				toast.transform.localPosition = Vector3.zero;
				toast.transform.localScale = Vector3.one;
			}
		}

		protected void OnPlayEndListener()
		{
			PlayingAnim--;
			if (playMode == PlayMode.LastPlayEnd)
			{
				RunToast();
			}
			if (m_PlayingToast != null && m_PlayingToast.gameObject.activeSelf)
			{
				RecycleAsset component = m_PlayingToast.GetComponent<RecycleAsset>();
				if (component != null)
				{
					component.DoRecycle();
				}
				else
				{
					UnityEngine.Object.Destroy(m_PlayingToast.gameObject);
				}
				m_PlayingToast = null;
			}
		}
	}
}

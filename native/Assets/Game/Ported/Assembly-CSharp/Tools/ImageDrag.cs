// Ported from the 2.1 arm64 build (Tools.ImageDrag). All methods ported, incl. the _screenSize initializer
// (Screen.width/height at construction). SwitchTimeFormat keeps the original "> 10" checks (10 shows as "010").
using System.Text;
using Game.Manager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Tools
{
	public class ImageDrag : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		public Text StateTxt;

		public Image BgImg;

		private RectTransform rectTransform;

		private RectTransform parentRectTransform;

		private bool _canDrag;

		private bool _startRecording;

		private float _lastTime;

		private int _timeCount;

		// PORT?: read in the MonoBehaviour constructor as in the original; if Unity 6 refuses Screen.* there, move to Awake.
		private readonly float[] _screenSize = new float[2]
		{
			Screen.width,
			Screen.height
		};

		private void Awake()
		{
			if (!rectTransform)
			{
				rectTransform = GetComponent<RectTransform>();
			}
			if (!parentRectTransform)
			{
				GameObject touchEffect = GameObject.Find("UI_Common_TouchEffect");
				if ((bool)touchEffect)
				{
					parentRectTransform = touchEffect.transform.GetComponent<RectTransform>();
				}
			}
		}

		private void Start()
		{
			UITools.ReceiveMessage("GameRecorderManager.UpdateImageDrag", OnUpdateResetTxt);
		}

		private void Update()
		{
			if (_startRecording && Time.realtimeSinceStartup - _lastTime >= 1f)
			{
				_lastTime = Time.realtimeSinceStartup;
				_timeCount++;
				StateTxt.text = SwitchTimeFormat(_timeCount);
			}
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("GameRecorderManager.UpdateImageDrag", OnUpdateResetTxt);
		}

		private string SwitchTimeFormat(int timeCount)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = timeCount / 60;
			int num2 = timeCount % 60;
			string value = (num > 10) ? num.ToString() : string.Format("0{0}", num);
			string value2 = (num2 > 10) ? num2.ToString() : string.Format("0{0}", num2);
			return stringBuilder.Append(value).Append(":").Append(value2).ToString();
		}

		public void ShowDrapVidoWindow(bool isShow)
		{
			if (isShow && (bool)parentRectTransform)
			{
				transform.SetParent(parentRectTransform.transform);
				transform.localScale = Vector3.one;
				transform.localPosition = Vector3.zero;
				rectTransform.anchoredPosition = new Vector2(-129f, -127f);
			}
			transform.gameObject.SetActive(isShow);
			ResetTxt();
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			_canDrag = true;
			Debug.Log("开始拖拽！！！");
		}

		public void OnDrag(PointerEventData eventData)
		{
			Vector2 localPoint = default(Vector2);
			if (!_canDrag)
			{
				return;
			}
			if (CheckDragOutScreen(eventData))
			{
				_canDrag = false;
			}
			else if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRectTransform, eventData.position, eventData.enterEventCamera, out localPoint))
			{
				rectTransform.localPosition = localPoint;
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			Debug.Log("结束拖拽！！！");
			_canDrag = false;
		}

		public void OnCancel(BaseEventData eventData)
		{
			if (_canDrag)
			{
				Debug.Log("取消拖拽！！！");
			}
		}

		private bool CheckDragOutScreen(PointerEventData eventData)
		{
			Vector2 position = eventData.position;
			if (position.x < 50f || position.y < 50f || position.x > _screenSize[0] + -50f || position.y > _screenSize[1] + -50f)
			{
				return true;
			}
			return false;
		}

		private void SetTextData(string str)
		{
			StateTxt.text = str;
		}

		private void ResetTxt()
		{
			// The original reads GameRecorderManager._isRecording directly (GetRecordState() inlined).
			_startRecording = GameRecorderManager.Instance.GetRecordState();
			string assetName;
			if (_startRecording)
			{
				assetName = LoadConfigMgr.GetResourceCode("UI_Common_Recording");
				_lastTime = Time.realtimeSinceStartup;
				_timeCount = 0;
				StateTxt.text = "00:00";
			}
			else
			{
				assetName = LoadConfigMgr.GetResourceCode("UI_Common_Record");
			}
			BgImg.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(assetName);
			StateTxt.transform.parent.gameObject.SetActive(_startRecording);
		}

		private void OnUpdateResetTxt(params object[] param)
		{
			Debug.Log("-------OnUpdateResetTxt--------");
			ResetTxt();
		}

		public void OnButtonClick()
		{
			if (!_canDrag)
			{
				GameRecorderManager.Instance.PlayRecorder();
				ResetTxt();
			}
		}
	}
}

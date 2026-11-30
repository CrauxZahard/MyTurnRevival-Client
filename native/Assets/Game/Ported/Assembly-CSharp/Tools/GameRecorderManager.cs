// Ported from the 2.1 arm64 build (Tools.GameRecorderManager incl. <DelayCallRecord>d__13, <DelaySaveVideo>d__14).
// All methods ported. Revival: the screen-recording SDK (AndroidRecord, com.zxhd.projectc.AndroidUtil) is not
// shipped, so the machine never supports recording and every AndroidRecord call is a no-op (// REVIVAL:).
using System;
using System.Collections;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using UnityEngine;

namespace Tools
{
	public class GameRecorderManager : MonoBehaviour
	{
		public const string UpdateImageDragEvent = "GameRecorderManager.UpdateImageDrag";

		private bool _isRecording;

		private AndroidRecord _androidUtils;

		private ImageDrag _imageDrap;

		private int _openRecording;

		private int _androidSupportRecrodAPI;

		private static GameRecorderManager _instance;

		private bool _isPaused;

		public static GameRecorderManager Instance
		{
			get
			{
				if (_instance == null)
				{
					GameObject gameObject = new GameObject("GameRecorderManager");
					_instance = gameObject.AddComponent<GameRecorderManager>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					Debug.Log("GameRecorderManager Created!");
				}
				return _instance;
			}
		}

		private void Awake()
		{
			if (_instance != null)
			{
				return;
			}
			_instance = this;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("openRecording").value, out _openRecording);
			int.TryParse(LoadConfigMgr.GetGlobalConfig("androidSupportRecrodAPI").value, out _androidSupportRecrodAPI);
			if (!_androidUtils)
			{
				_androidUtils = UnityEngine.Object.FindObjectOfType<AndroidRecord>();
			}
		}

		public void OnStartIosRecording()
		{
			_isRecording = true;
			UITools.DispatchMessage("GameRecorderManager.UpdateImageDrag", Array.Empty<object>());
		}

		public void OnStopIosRecording()
		{
			_isRecording = false;
			UITools.DispatchMessage("GameRecorderManager.UpdateImageDrag", Array.Empty<object>());
		}

		private void OnDestroy()
		{
			Debug.Log("~GameRecorderManager was destroy");
			StopRecorder();
		}

		private IEnumerator DelayCallRecord()
		{
			yield return new WaitForSeconds(0.1f);
			// REVIVAL: no recording SDK; original: _androidUtils.StartRecording();
		}

		private IEnumerator DelaySaveVideo()
		{
			yield return new WaitForSeconds(1f);
			// REVIVAL: no recording SDK; original: _androidUtils.SaveVideoToGallery();
		}

		public void OnClickOpenGallery()
		{
			// REVIVAL: no recording SDK; original: _androidUtils.OpenGallery();
		}

		public bool ForceCloseRecording()
		{
			return _openRecording == 0;
		}

		public bool JudgeMechineSupportRecording()
		{
			if (_openRecording == 0)
			{
				return false;
			}
			// REVIVAL: the original asks the Android plugin:
			// new AndroidJavaClass("com.zxhd.projectc.AndroidUtil").CallStatic<int>("GetAndroidVersion") >= _androidSupportRecrodAPI
			// The plugin is not shipped (and AndroidJavaClass throws off Android), so recording is never supported.
			return false;
		}

		public void JudgeShowRecorder()
		{
			if (JudgeMechineSupportRecording())
			{
				SceneType sceneType = GameSceneManager.Instance.CurSceneType();
				int playerRecorderData = GetPlayerRecorderData();
				if (playerRecorderData == 1)
				{
					LoadDragWindow();
					return;
				}
				if (playerRecorderData == 3 && sceneType == SceneType.PVPScene && !Singleton<PvpSceneModel>.Ref().IsWatch && !Singleton<PvpSceneModel>.Ref().IsTv)
				{
					StartRecorder();
				}
			}
			HideDragWindow();
		}

		public void PlayRecorder()
		{
			if (_isRecording)
			{
				StopRecorder();
			}
			else
			{
				StartRecorder();
			}
		}

		public void StartRecorder()
		{
			if (!_isRecording)
			{
				// REVIVAL: no recording SDK; original: _androidUtils.PrepareRecorder();
				StartCoroutine(DelayCallRecord());
			}
		}

		public void StopRecorder()
		{
			if (_isRecording)
			{
				// REVIVAL: no recording SDK; original: _androidUtils.StopRecording();
				StartCoroutine(DelaySaveVideo());
			}
		}

		public void CancelRecorder()
		{
			if (_isRecording)
			{
				// REVIVAL: no recording SDK; original: _androidUtils.StopRecording();
			}
		}

		public void StopAutoRecorder()
		{
			if (GetPlayerRecorderData() == 3)
			{
				StopRecorder();
			}
		}

		public void LoadDragWindow()
		{
			if (!_imageDrap)
			{
				GameObject gameObject = AssetBundleManager.Instance.LoadAsset<GameObject>(LoadConfigMgr.GetResourceCode("UI_Common_ImageDrag"));
				if (gameObject == null)
				{
					Debug.LogWarningFormat("CreateShareUI Failed! {0} is not exist.", Array.Empty<object>());
					return;
				}
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
				if (gameObject2)
				{
					_imageDrap = gameObject2.transform.GetComponent<ImageDrag>();
					if (_imageDrap == null)
					{
						return;
					}
				}
			}
			_imageDrap.ShowDrapVidoWindow(true);
		}

		public void HideDragWindow()
		{
			if (_imageDrap)
			{
				_imageDrap.ShowDrapVidoWindow(false);
			}
		}

		public void SetRecordDtate(bool isStart)
		{
			_isRecording = isStart;
			UITools.DispatchMessage("GameRecorderManager.UpdateImageDrag", Array.Empty<object>());
		}

		public bool GetRecordState()
		{
			return _isRecording;
		}

		public int GetPlayerRecorderData()
		{
			if (Singleton<PlayerModel>.Ref().AccountInfo == null)
			{
				return 0;
			}
			return PlayerPrefs.GetInt(string.Format("{0}PlayerRecorderData", Singleton<PlayerModel>.Ref().AccountInfo.userId));
		}

		public void SavePlayerRecorderData(int sign)
		{
			PlayerPrefs.SetInt(string.Format("{0}PlayerRecorderData", Singleton<PlayerModel>.Ref().AccountInfo.userId), sign);
			CancelRecorder();
		}

		private void OnEnable()
		{
			_isPaused = false;
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			_isPaused = !hasFocus;
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			_isPaused = pauseStatus;
			if (_isRecording && pauseStatus)
			{
				CancelRecorder();
			}
		}
	}
}

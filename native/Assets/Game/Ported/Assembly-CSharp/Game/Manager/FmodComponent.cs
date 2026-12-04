// Ported from the 2.1 arm64 build (Game.Manager.FmodComponent incl. <PlayAudioDelayCo>d__32, <PlayLoopAudioCo>d__36).
// All methods ported from the 2.1 arm64 build; FMOD for Unity 2.00.09 (the FMOD calls themselves are in FmodManager).
// Checked method by method against the original: the volumes living in PlayerPrefs ("MusicSwitch", "SoundEffectSwitch",
// default 1) and being applied to the FMOD buses in Start is the original's behaviour.
// PORT?: _releaseInterval carries a [Header] attribute in the original whose text was not recovered (inspector only).
using System;
using System.Collections;
using FMOD.Studio;
using Game.Config;
using Tools;
using UnityEngine;

namespace Game.Manager
{
	public class FmodComponent : MonoBehaviour
	{
		public const char FMOD_SPLIT_CHAR = '@';

		public static FmodComponent Instance;

		private FmodManager _fmodManager;

		[SerializeField]
		private int _releaseInterval = 120;

		public float BgVolume
		{
			get
			{
				return PlayerPrefs.GetFloat("MusicSwitch", 1f);
			}
			set
			{
				SetBGMVolume(value);
				PlayerPrefs.SetFloat("MusicSwitch", value);
				PlayerPrefs.Save();
			}
		}

		public float AudioVolmue
		{
			get
			{
				return PlayerPrefs.GetFloat("SoundEffectSwitch", 1f);
			}
			set
			{
				SetAudioVolume(value);
				PlayerPrefs.SetFloat("SoundEffectSwitch", value);
				PlayerPrefs.Save();
			}
		}

		public static FmodComponent Create()
		{
			Debug.LogWarning("FmodComponent Create");
			GameObject gameObject = new GameObject("FmodComponent");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			Instance = gameObject.AddComponent<FmodComponent>();
			return Instance;
		}

		public static void ReCreate()
		{
			if (!(Instance == null))
			{
				Instance.UnLoadBanks(LoadConfigMgr.GetResourceCode("Fmod_Master_strings"));
				Instance.UnLoadBanks(LoadConfigMgr.GetResourceCode("Fmod_Master"));
				Instance.Start();
			}
		}

		private void Awake()
		{
			_fmodManager = new FmodManager(_releaseInterval);
			if (Instance == null)
			{
				Instance = this;
			}
		}

		private void Start()
		{
			LoadBanks(LoadConfigMgr.GetResourceCode("Fmod_Master_strings"));
			LoadBanks(LoadConfigMgr.GetResourceCode("Fmod_Master"));
			BgVolume = PlayerPrefs.GetFloat("MusicSwitch", 1f);
			AudioVolmue = PlayerPrefs.GetFloat("SoundEffectSwitch", 1f);
		}

		private void Update()
		{
			_fmodManager.OnUpdate();
		}

		private void OnDestroy()
		{
			StopAllAudio();
			StopBGM();
		}

		public bool LoadBanks(string assetName, Action onComplete = null)
		{
			return _fmodManager.LoadBanks(assetName, onComplete);
		}

		public bool UnLoadBanks(string assetName, Action onComplete = null)
		{
			return _fmodManager.UnLoadBanks(assetName, onComplete);
		}

		public void PlayBGMByKey(string key, Action finishCallback = null)
		{
			if (!string.IsNullOrEmpty(key))
			{
				string audioPathByName = GetAudioPathByName(key);
				if (!string.IsNullOrEmpty(audioPathByName))
				{
					PlayBGM(audioPathByName, finishCallback);
				}
			}
		}

		public void PlayBGM(string assetMixPath, Action finishCallback = null)
		{
			if (!string.IsNullOrEmpty(assetMixPath))
			{
				string[] array = assetMixPath.Split('@');
				string assetPath = "";
				string eventName = "";
				if (array.Length == 2)
				{
					assetPath = array[0];
					eventName = array[1];
				}
				PlayBGM(assetPath, eventName, finishCallback);
			}
		}

		public void PlayBGM(string assetPath, string eventName, Action finishCallback = null)
		{
			if (LoadBanks(assetPath))
			{
				_fmodManager.PlayBGM(eventName, finishCallback);
			}
		}

		public float GetBGMVolume()
		{
			return _fmodManager.GetBGMVolume();
		}

		public void SetBGMVolume(float value)
		{
			_fmodManager.SetBGMVolume(value);
		}

		public void PauseBGM(bool pause)
		{
			_fmodManager.PauseBGM(pause);
		}

		public void StopBGM()
		{
			_fmodManager.StopBGM();
		}

		public void ResumeBGM()
		{
			_fmodManager.StartBGM();
		}

		public void SetAudioVolume(float value)
		{
			_fmodManager.SetSfxVolume(value);
		}

		public int PlayAudioByKey(string key)
		{
			if (!string.IsNullOrEmpty(key))
			{
				string audioPathByName = GetAudioPathByName(key);
				if (!string.IsNullOrEmpty(audioPathByName))
				{
					return PlayAudio(audioPathByName);
				}
			}
			return -1;
		}

		public int PlayAudio(string assetMixPath)
		{
			if (string.IsNullOrEmpty(assetMixPath))
			{
				return -1;
			}
			string[] array = assetMixPath.Split('@');
			string assetPath = "";
			string eventName = "";
			if (array.Length == 2)
			{
				assetPath = array[0];
				eventName = array[1];
			}
			return PlayAudio(assetPath, eventName);
		}

		public int PlayAudio(string assetPath, string eventName)
		{
			return PlayAudio(assetPath, eventName, AudioVolmue, null, 0f, true, Vector3.zero);
		}

		public void PlayAudioByKeyDelay(string key, float delay, Action finishCallback = null)
		{
			StartCoroutine(PlayAudioDelayCo(GetAudioPathByName(key), delay, finishCallback));
		}

		public void PlayAudioDelay(string assetMixPath, float delay, Action finishCallback = null)
		{
			StartCoroutine(PlayAudioDelayCo(assetMixPath, delay, finishCallback));
		}

		private IEnumerator PlayAudioDelayCo(string assetMixPath, float delay, Action finishCallback = null)
		{
			// finishCallback is not used by the original either (the iterator has no field for it).
			yield return new WaitForSeconds(delay);
			PlayAudio(assetMixPath);
		}

		public void PlayLoopAudioByKey(string key, float loopTime, Action finishCallback = null)
		{
			PlayLoopAudio(GetAudioPathByName(key), loopTime, finishCallback);
		}

		public void PlayLoopAudio(string assetMixPath, float loopTime, Action finishCallback = null)
		{
			if (!string.IsNullOrEmpty(assetMixPath))
			{
				string[] array = assetMixPath.Split('@');
				string assetPath = "";
				string eventName = "";
				if (array.Length == 2)
				{
					assetPath = array[0];
					eventName = array[1];
				}
				PlayLoopAudio(assetPath, eventName, loopTime, finishCallback);
			}
		}

		public void PlayLoopAudio(string assetPath, string eventName, float loopTime, Action finishCallback = null)
		{
			int id = PlayAudio(assetPath, eventName, AudioVolmue, null, 0f, true, Vector3.zero);
			StartCoroutine(PlayLoopAudioCo(id, loopTime, finishCallback));
		}

		private IEnumerator PlayLoopAudioCo(int id, float loopTime, Action finishCallback = null)
		{
			yield return new WaitForSeconds(loopTime);
			StopAudio(id, FMOD.Studio.STOP_MODE.IMMEDIATE);
			if (finishCallback != null)
			{
				finishCallback();
			}
		}

		public int PlayAudio(string assetPath, string eventName, float volume = 1f, string parameterName = null, float value = 0f, bool is3D = false, Vector3 pos3D = default(Vector3))
		{
			if (LoadBanks(assetPath))
			{
				return _fmodManager.PlayAudio(eventName, volume, parameterName, value, is3D, pos3D);
			}
			return -1;
		}

		private static string GetAudioPathByName(string audioKey)
		{
			string result = string.Empty;
			Cfg_Audio_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_Audio_Json.json") as Cfg_Audio_JsonReader).DataInFile.TryGetValue(audioKey, out value);
			if (value != null)
			{
				result = value.fmod_audio_path;
			}
			else
			{
				Debug.LogWarningFormat("Play Audio Error. audioKey:{0} is not exist in table.", audioKey);
			}
			return result;
		}

		public void SetParameterForAudio(int serialId, string parameterName, float value)
		{
			_fmodManager.SetParameterForAudio(serialId, parameterName, value);
		}

		public bool PausedAudio(int serialId, bool paused = true)
		{
			return _fmodManager.PausedAudio(serialId, paused);
		}

		public bool StopAudio(int serialId, FMOD.Studio.STOP_MODE mode = FMOD.Studio.STOP_MODE.IMMEDIATE)
		{
			return _fmodManager.StopAudio(serialId, mode);
		}

		public void StopAllAudio()
		{
			_fmodManager.StopAllAudio();
		}
	}
}

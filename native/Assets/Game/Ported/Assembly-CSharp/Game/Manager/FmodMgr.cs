// Ported from the 2.1 arm64 build (Game.Manager.FmodMgr incl. <updateSnd>d__12).
// All methods ported from the 2.1 arm64 build; FMOD for Unity 2.00.09.
// Not used by the game (no caller in 2.1; sound goes through FmodComponent). Init loads "Master"/"Master.strings" by name
// (RuntimeManager.LoadBank(string), i.e. from StreamingAssets) exactly as the original does.
using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace Game.Manager
{
	public class FmodMgr : MonoBehaviour
	{
		private static FmodMgr _instance;

		[HideInInspector]
		public float updateTime = 0.5f;

		private List<EventInstance> _soundList;

		public static FmodMgr instance
		{
			get
			{
				if (_instance == null)
				{
					// Unity 6: FindObjectOfType -> FindFirstObjectByType (same result for a single instance).
					_instance = Object.FindFirstObjectByType(typeof(FmodMgr)) as FmodMgr;
					if (_instance == null)
					{
						_instance = new GameObject("FmodManager").AddComponent<FmodMgr>();
					}
				}
				return _instance;
			}
		}

		public static GameObject gameobject
		{
			get
			{
				return instance.gameObject;
			}
		}

		private void Awake()
		{
			_soundList = new List<EventInstance>();
			Object.DontDestroyOnLoad(this);
		}

		public static void Create()
		{
			instance.Init();
		}

		public void Init()
		{
			RuntimeManager.LoadBank("Master", false);
			RuntimeManager.LoadBank("Master.strings", false);
		}

		private void Start()
		{
			StartCoroutine(updateSnd());
		}

		public void Play(string path)
		{
			string text = "event:/" + path;
			RuntimeManager.CreateInstance(text).start();
		}

		private IEnumerator updateSnd()
		{
			while (true)
			{
				for (int i = 0; i < _soundList.Count; i++)
				{
					PLAYBACK_STATE state;
					_soundList[i].getPlaybackState(out state);
					if (state == PLAYBACK_STATE.STOPPED)
					{
						_soundList.RemoveAt(i);
						i--;
					}
				}
				yield return new WaitForSeconds(updateTime);
			}
		}

		private void addToUpdateAttribute(EventInstance value)
		{
			if (!_soundList.Contains(value))
			{
				_soundList.Add(value);
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Game.Manager.FmodMgr incl. <updateSnd>d__12).
// All methods ported. Revival: no FMOD; every FMOD call (RuntimeManager.LoadBank/CreateInstance, EventInstance.*) is a no-op.
using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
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
			// REVIVAL: no FMOD. Original: RuntimeManager.LoadBank("Master"); RuntimeManager.LoadBank("Master.strings");
		}

		private void Start()
		{
			StartCoroutine(updateSnd());
		}

		public void Play(string path)
		{
			string text = "event:/" + path;
			// REVIVAL: no FMOD. Original: RuntimeManager.CreateInstance(text).start();
		}

		private IEnumerator updateSnd()
		{
			while (true)
			{
				for (int i = 0; i < _soundList.Count; i++)
				{
					// REVIVAL: no FMOD. Original: _soundList[i].getPlaybackState(out state); and when state == STOPPED (2):
					// _soundList.RemoveAt(i); i--;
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

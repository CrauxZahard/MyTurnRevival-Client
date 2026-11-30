// Ported from the 2.1 arm64 build (Game.Manager.FmodManager).
// All methods ported. Revival: no FMOD (no banks/events exist). Every FMOD call (RuntimeManager.*, EventInstance.*, Bus.*)
// is a no-op and an EventInstance is never valid; the pure C# bookkeeping (serials, dictionaries, callbacks) is kept.
using System;
using System.Collections.Generic;
using FMOD;
using FMOD.Studio;
using Tools;
using UnityEngine;

namespace Game.Manager
{
	public class FmodManager
	{
		public const string MusicBusPath = "bus:/Master/Music";

		public const string SfxBusPath = "bus:/Master/Sfx";

		private string m_CurrBGMAudio;

		private EventInstance BGMEvent;

		private TimeAction m_CurrBGMTimeAction;

		private Action m_bgFinishCallback;

		private int m_ReleaseInterval = 120;

		private float m_NextReleaseTime;

		private int m_Serial;

		private Dictionary<int, EventInstance> m_CurrAudioEventsDic = new Dictionary<int, EventInstance>();

		private LinkedList<int> m_NeedRemoveList = new LinkedList<int>();

		internal FmodManager(int releaseInterval)
		{
			m_ReleaseInterval = releaseInterval;
		}

		// REVIVAL: no FMOD; stands in for EventInstance.isValid(), which is never true without FMOD.
		private static bool IsValid(EventInstance instance)
		{
			return false;
		}

		internal void OnUpdate()
		{
			if (Time.time > m_NextReleaseTime + (float)m_ReleaseInterval)
			{
				m_NextReleaseTime = Time.time;
				Release();
			}
			if (m_bgFinishCallback != null && IsValid(BGMEvent))
			{
				// REVIVAL: no FMOD. Original: BGMEvent.getPlaybackState(out state); if (state == PLAYBACK_STATE.STOPPED)
				// m_bgFinishCallback?.Invoke();
			}
		}

		internal bool LoadBanks(string assetName, Action onComplete = null)
		{
			// REVIVAL: no FMOD. Original: TextAsset bank = AssetBundleManager.Instance.LoadAsset<TextAsset>(assetName);
			// if (bank == null) { Debug.LogWarning("LoadBanks fail : " + assetName); return false; }
			// RuntimeManager.LoadBank(bank);
			if (onComplete != null)
			{
				onComplete();
			}
			return true;
		}

		internal bool UnLoadBanks(string assetName, Action onComplete = null)
		{
			// REVIVAL: no FMOD. Original: TextAsset bank = AssetBundleManager.Instance.LoadAsset<TextAsset>(assetName);
			// if (bank == null) { Debug.LogWarning("UnLoadBanks fail : " + assetName); return false; }
			// RuntimeManager.UnloadBank(bank.name);
			if (onComplete != null)
			{
				onComplete();
			}
			return true;
		}

		public string GetEventName(string eventName)
		{
			return eventName;
		}

		internal void PlayBGM(string bgmPath, Action finishCallback = null)
		{
			m_CurrBGMAudio = bgmPath;
			m_bgFinishCallback = finishCallback;
			CheckBGMEventInstance();
		}

		private void CheckBGMEventInstance(string switchName, float value)
		{
			// REVIVAL: no FMOD. Original: BGMEvent.setParameterByName(switchName, value);
		}

		internal float GetBGMVolume()
		{
			return GetBusVolume("bus:/Master/Music");
		}

		internal void SetBGMVolume(float value)
		{
			SetBusVolume("bus:/Master/Music", value);
		}

		internal void SetSfxVolume(float value)
		{
			SetBusVolume("bus:/Master/Sfx", value);
		}

		private float GetBusVolume(string path)
		{
			float volume = 0f;
			// REVIVAL: no FMOD. Original: RuntimeManager.GetBus(path).getVolume(out volume);
			return volume;
		}

		private void SetBusVolume(string path, float value)
		{
			// REVIVAL: no FMOD. Original: RuntimeManager.GetBus(path).setVolume(value);
		}

		internal void PauseBGM(bool pause)
		{
			if (!IsValid(BGMEvent))
			{
				CheckBGMEventInstance();
			}
			if (IsValid(BGMEvent))
			{
				// REVIVAL: no FMOD. Original: BGMEvent.setPaused(pause);
			}
		}

		private void CheckBGMEventInstance()
		{
			if (string.IsNullOrEmpty(m_CurrBGMAudio))
			{
				return;
			}
			if (IsValid(BGMEvent))
			{
				// REVIVAL: no FMOD. Original: BGMEvent.stop(STOP_MODE.IMMEDIATE); BGMEvent.release();
			}
			// REVIVAL: no FMOD. Original: BGMEvent = RuntimeManager.CreateInstance(m_CurrBGMAudio);
			// BGMEvent.set3DAttributes(RuntimeUtils.To3DAttributes(Vector3.zero)); BGMEvent.start();
		}

		private RESULT BeatEventCallback(EVENT_CALLBACK_TYPE type, EventInstance instance, IntPtr parameterPtr)
		{
			if (m_bgFinishCallback != null)
			{
				m_bgFinishCallback();
			}
			return RESULT.OK;
		}

		internal void StopBGM(bool fadeOut = false)
		{
			if (IsValid(BGMEvent))
			{
				m_bgFinishCallback = null;
				// REVIVAL: no FMOD. Original: BGMEvent.stop(fadeOut ? STOP_MODE.ALLOWFADEOUT : STOP_MODE.IMMEDIATE);
			}
		}

		internal void StartBGM()
		{
			CheckBGMEventInstance();
		}

		internal int PlayAudio(string eventPath, float volume = 1f, string parameterName = null, float value = 0f, bool is3D = false, Vector3 pos3D = default(Vector3))
		{
			if (string.IsNullOrEmpty(eventPath))
			{
				return -1;
			}
			EventInstance eventInstance = default(EventInstance);
			// REVIVAL: no FMOD. Original: eventInstance = RuntimeManager.CreateInstance(eventPath); eventInstance.setVolume(volume);
			// if (!string.IsNullOrEmpty(parameterName)) eventInstance.setParameterByName(parameterName, value);
			// if (is3D) eventInstance.set3DAttributes(RuntimeUtils.To3DAttributes(pos3D)); eventInstance.start();
			int serial = m_Serial++;
			m_CurrAudioEventsDic[serial] = eventInstance;
			return serial;
		}

		internal void SetParameterForAudio(int serialId, string parameterName, float value)
		{
			EventInstance value2;
			if (m_CurrAudioEventsDic.TryGetValue(serialId, out value2) && IsValid(value2))
			{
				// REVIVAL: no FMOD. Original: value2.setParameterByName(parameterName, value);
			}
		}

		internal bool PausedAudio(int serialId, bool paused = true)
		{
			EventInstance value;
			if (m_CurrAudioEventsDic.TryGetValue(serialId, out value) && IsValid(value))
			{
				// REVIVAL: no FMOD. Original: return value.setPaused(paused) == RESULT.OK;
				return true;
			}
			return false;
		}

		internal bool StopAudio(int serialId, FMOD.Studio.STOP_MODE mode = FMOD.Studio.STOP_MODE.IMMEDIATE)
		{
			EventInstance value;
			if (m_CurrAudioEventsDic.TryGetValue(serialId, out value) && IsValid(value))
			{
				// REVIVAL: no FMOD. Original: RESULT result = value.stop(mode); value.release();
				m_CurrAudioEventsDic.Remove(serialId);
				return true;
			}
			return false;
		}

		internal void StopAllAudio()
		{
			foreach (KeyValuePair<int, EventInstance> item in m_CurrAudioEventsDic)
			{
				if (IsValid(item.Value))
				{
					// REVIVAL: no FMOD. Original: item.Value.stop(STOP_MODE.IMMEDIATE); item.Value.release();
				}
			}
			m_CurrAudioEventsDic.Clear();
		}

		private void Release()
		{
			foreach (KeyValuePair<int, EventInstance> item in m_CurrAudioEventsDic)
			{
				// REVIVAL: no FMOD. Original: if (item.Value.isValid()) { item.Value.getPlaybackState(out state);
				// if (state == PLAYBACK_STATE.STOPPED) { item.Value.release(); m_NeedRemoveList.AddLast(item.Key); } }
				// Without FMOD nothing ever plays, so every instance counts as stopped.
				m_NeedRemoveList.AddLast(item.Key);
			}
			LinkedListNode<int> linkedListNode = m_NeedRemoveList.First;
			while (linkedListNode != null)
			{
				LinkedListNode<int> next = linkedListNode.Next;
				m_CurrAudioEventsDic.Remove(linkedListNode.Value);
				m_NeedRemoveList.Remove(linkedListNode);
				linkedListNode = next;
			}
		}
	}
}

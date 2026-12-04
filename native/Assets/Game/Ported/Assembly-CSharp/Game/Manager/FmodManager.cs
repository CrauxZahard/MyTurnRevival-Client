// Ported from the 2.1 arm64 build (Game.Manager.FmodManager).
// All methods ported from the 2.1 arm64 build; FMOD for Unity 2.00.09.
// Banks: FmodComponent passes the bank's asset path (e.g. "Assets/HotRes/Music/Music_Login.bytes"); LoadBanks loads it as a
// TextAsset from the asset bundles (AssetBundleManager.LoadAsset<TextAsset>) and hands it to RuntimeManager.LoadBank(TextAsset)
// (loadBankMemory, ref-counted by the TextAsset's name); UnLoadBanks calls RuntimeManager.UnloadBank(asset.name).
// BeatEventCallback is never registered with FMOD by the original (no setCallback call anywhere in the class).
using System;
using System.Collections.Generic;
using FMOD;
using FMOD.Studio;
using FMODUnity;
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

		internal void OnUpdate()
		{
			if (Time.time > m_NextReleaseTime + (float)m_ReleaseInterval)
			{
				m_NextReleaseTime = Time.time;
				Release();
			}
			if (m_bgFinishCallback != null && BGMEvent.isValid())
			{
				PLAYBACK_STATE state;
				BGMEvent.getPlaybackState(out state);
				if (state == PLAYBACK_STATE.STOPPED && m_bgFinishCallback != null)
				{
					m_bgFinishCallback();
				}
			}
		}

		internal bool LoadBanks(string assetName, Action onComplete = null)
		{
			TextAsset textAsset = AssetBundleManager.Instance.LoadAsset<TextAsset>(assetName);
			if (textAsset == null)
			{
				UnityEngine.Debug.LogWarning("LoadBanks fail : " + assetName);
				return false;
			}
			RuntimeManager.LoadBank(textAsset, false);
			if (onComplete != null)
			{
				onComplete();
			}
			return true;
		}

		internal bool UnLoadBanks(string assetName, Action onComplete = null)
		{
			TextAsset textAsset = AssetBundleManager.Instance.LoadAsset<TextAsset>(assetName);
			if (textAsset == null)
			{
				UnityEngine.Debug.LogWarning("UnLoadBanks fail : " + assetName);
				return false;
			}
			RuntimeManager.UnloadBank(textAsset.name);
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
			BGMEvent.setParameterByName(switchName, value, false);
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
			RuntimeManager.GetBus(path).getVolume(out volume);
			return volume;
		}

		private void SetBusVolume(string path, float value)
		{
			RuntimeManager.GetBus(path).setVolume(value);
		}

		internal void PauseBGM(bool pause)
		{
			if (!BGMEvent.isValid())
			{
				CheckBGMEventInstance();
			}
			if (BGMEvent.isValid())
			{
				BGMEvent.setPaused(pause);
			}
		}

		private void CheckBGMEventInstance()
		{
			if (string.IsNullOrEmpty(m_CurrBGMAudio))
			{
				return;
			}
			if (BGMEvent.isValid())
			{
				BGMEvent.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
				BGMEvent.release();
			}
			BGMEvent = RuntimeManager.CreateInstance(m_CurrBGMAudio);
			BGMEvent.set3DAttributes(RuntimeUtils.To3DAttributes(Vector3.zero));
			BGMEvent.start();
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
			if (BGMEvent.isValid())
			{
				m_bgFinishCallback = null;
				BGMEvent.stop(fadeOut ? FMOD.Studio.STOP_MODE.ALLOWFADEOUT : FMOD.Studio.STOP_MODE.IMMEDIATE);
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
			EventInstance eventInstance = RuntimeManager.CreateInstance(eventPath);
			eventInstance.setVolume(volume);
			if (!string.IsNullOrEmpty(parameterName))
			{
				eventInstance.setParameterByName(parameterName, value, false);
			}
			if (is3D)
			{
				eventInstance.set3DAttributes(RuntimeUtils.To3DAttributes(pos3D));
			}
			eventInstance.start();
			int serial = m_Serial++;
			m_CurrAudioEventsDic[serial] = eventInstance;
			return serial;
		}

		internal void SetParameterForAudio(int serialId, string parameterName, float value)
		{
			EventInstance value2;
			if (m_CurrAudioEventsDic.TryGetValue(serialId, out value2) && value2.isValid())
			{
				value2.setParameterByName(parameterName, value, false);
			}
		}

		internal bool PausedAudio(int serialId, bool paused = true)
		{
			EventInstance value;
			if (m_CurrAudioEventsDic.TryGetValue(serialId, out value) && value.isValid())
			{
				return value.setPaused(paused) == RESULT.OK;
			}
			return false;
		}

		internal bool StopAudio(int serialId, FMOD.Studio.STOP_MODE mode = FMOD.Studio.STOP_MODE.IMMEDIATE)
		{
			EventInstance value;
			if (m_CurrAudioEventsDic.TryGetValue(serialId, out value) && value.isValid())
			{
				RESULT result = value.stop(mode);
				value.release();
				m_CurrAudioEventsDic.Remove(serialId);
				return result == RESULT.OK;
			}
			return false;
		}

		internal void StopAllAudio()
		{
			foreach (KeyValuePair<int, EventInstance> item in m_CurrAudioEventsDic)
			{
				EventInstance value = item.Value;
				if (value.isValid())
				{
					value.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
					value.release();
				}
			}
			m_CurrAudioEventsDic.Clear();
		}

		private void Release()
		{
			foreach (KeyValuePair<int, EventInstance> item in m_CurrAudioEventsDic)
			{
				EventInstance value = item.Value;
				if (value.isValid())
				{
					PLAYBACK_STATE state;
					value.getPlaybackState(out state);
					if (state == PLAYBACK_STATE.STOPPED)
					{
						m_NeedRemoveList.AddLast(item.Key);
						value.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
						value.release();
					}
				}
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

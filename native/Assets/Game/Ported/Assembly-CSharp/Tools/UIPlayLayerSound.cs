// Ported from the 2.1 arm64 IL2CPP code (Tools.UIPlayLayerSound). All ported.
using Game.Manager;
using UnityEngine;

namespace Tools
{
	public class UIPlayLayerSound : MonoBehaviour
	{
		public string OpenLayerSoundKey = "";

		public string CloseLayerSoundKey = "";

		public string OnEnableSoundKey = "";

		public float volume = 1f;

		public bool OnReplaceScene;

		private void Awake()
		{
		}

		private void Start()
		{
			PlaySound(OpenLayerSoundKey);
		}

		private void OnEnable()
		{
			PlaySound(OnEnableSoundKey);
		}

		private void OnDisable()
		{
			PlaySound(CloseLayerSoundKey);
		}

		public void PlaySound(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				// FmodComponent routes this to AudioMgr in the revival.
				FmodComponent.Instance.PlayAudioByKey(path);
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Tools.UIPlayLayerBGM). All methods ported (both keys default to "").
using Game.Manager;
using UnityEngine;

namespace Tools
{
	public class UIPlayLayerBGM : MonoBehaviour
	{
		public string OpenLayerSoundKey = "";

		public string CloseLayerSoundKey = "";

		public bool StopMusicOnDestory;

		private void Awake()
		{
		}

		private void Start()
		{
			PlaySound(OpenLayerSoundKey);
		}

		private void OnDisable()
		{
			if (StopMusicOnDestory)
			{
				FmodComponent.Instance.StopBGM();
			}
			else
			{
				PlaySound(CloseLayerSoundKey);
			}
		}

		public void PlaySound(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				FmodComponent.Instance.PlayBGMByKey(path);
			}
		}
	}
}

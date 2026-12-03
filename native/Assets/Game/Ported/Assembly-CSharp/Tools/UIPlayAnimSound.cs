// Ported from the 2.1 arm64 build (Tools.UIPlayAnimSound). All methods ported (SoundKey "", Volume 1; Volume is
// never read, as in the original).
using Game.Manager;
using UnityEngine;

namespace Tools
{
	public class UIPlayAnimSound : MonoBehaviour
	{
		public string SoundKey = "";

		public float Volume = 1f;

		public float Delay;

		private void Awake()
		{
		}

		private void OnEnable()
		{
			PlaySound(SoundKey);
		}

		public void PlaySound(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				FmodComponent.Instance.PlayAudioByKeyDelay(path, Delay);
			}
		}
	}
}

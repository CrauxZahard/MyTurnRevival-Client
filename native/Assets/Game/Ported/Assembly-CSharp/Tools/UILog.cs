// Ported from the 2.1 arm64 IL2CPP code (Tools.UILog). All ported.
using Game.Controller;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class UILog : MonoBehaviour
	{
		public int StepId;

		private Button button;

		private void Awake()
		{
			button = GetComponent<Button>();
			button.onClick.AddListener(OnStartLogging);
		}

		private void OnDestroy()
		{
			button.onClick.RemoveAllListeners();
		}

		public void OnStartLogging()
		{
			if (StepId >= 1)
			{
				Singleton<PlayerController>.Ref().OnReq1618(StepId);
			}
		}
	}
}

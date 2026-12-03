// Ported from the 2.1 arm64 build (ServerState). All methods ported.
using Game;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class ServerState : MonoBehaviour
{
	private void OnEnable()
	{
		Text text = GetComponent<Text>();
		SysPlatform.HideDebugCompent(text.gameObject);
		text.text = string.Format("{0}_{1}_{2}", PlayerPrefs.GetString("ServerName", ""), "Android", AppInfo.SvnVersion);
	}
}

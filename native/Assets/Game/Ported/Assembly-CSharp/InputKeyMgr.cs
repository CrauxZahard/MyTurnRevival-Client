// Ported from the 2.1 arm64 build (InputKeyMgr). All methods ported (Escape -> SDK DoExitGame).
using Game.SDK;
using UnityEngine;

public class InputKeyMgr : MonoBehaviour
{
	private void Awake()
	{
		Object.DontDestroyOnLoad(gameObject);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			SDKManager.GetInstance().DoExitGame();
		}
	}
}

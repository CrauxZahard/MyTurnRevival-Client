// Ported from the 2.1 arm64 IL2CPP code (Tools.CameraPlatformAdapt). All ported.
using UnityEngine;

namespace Tools
{
	public class CameraPlatformAdapt : MonoBehaviour
	{
		private void Awake()
		{
			bool flag = SystemCap.IsSupportHDR();
			Camera component = GetComponent<Camera>();
			if (!flag)
			{
				Debug.LogWarning("CameraPlatformAdapt warning, this hardware do not support wide bit texture, close HDR and MSAA.");
			}
			component.allowHDR = flag;
			component.allowMSAA = false;
		}
	}
}

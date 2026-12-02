// Ported from the 2.1 arm64 IL2CPP code (PullToRefreshViewItem): only the default .ctor (no field initializers); nothing else to port.
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView
{
	public class PullToRefreshViewItem : MonoBehaviour
	{
		public GameObject Root;

		public Text Text;

		public GameObject Arrow;

		public GameObject WaitingIcon;
	}
}

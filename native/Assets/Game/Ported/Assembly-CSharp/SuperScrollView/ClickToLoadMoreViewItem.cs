// Ported from the 2.1 arm64 IL2CPP code (ClickToLoadMoreViewItem): only the default .ctor (no field initializers); nothing else to port.
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView
{
	public class ClickToLoadMoreViewItem : MonoBehaviour
	{
		public Button RootButton;

		public Text Text;

		public GameObject WaitingIcon;
	}
}

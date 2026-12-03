// Ported from the 2.1 arm64 build (Game.UI.Logic.UI_Battle_Result_WinFailAnim). All methods ported.
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UI_Battle_Result_WinFailAnim : MonoBehaviour
	{
		public Button BtnTouchClose;

		private Animator _animator;

		private void Awake()
		{
			_animator = GetComponent<Animator>();
		}

		private void Start()
		{
			BtnTouchClose.interactable = false;
		}

		public void PlayShortAnim()
		{
			_animator.SetTrigger("PlayShortAnim");
		}

		public void PlayLongAnim()
		{
			_animator.SetTrigger("PlayLongAnim");
		}

		public void PlayAnimFinish()
		{
			BtnTouchClose.interactable = true;
		}
	}
}

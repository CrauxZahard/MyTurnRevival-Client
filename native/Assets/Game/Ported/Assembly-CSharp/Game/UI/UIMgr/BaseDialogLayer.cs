// Ported from the 2.1 arm64 build (Game.UI.UIMgr.BaseDialogLayer). All methods ported.
using UnityEngine;

namespace Game.UI.UIMgr
{
	public class BaseDialogLayer : AnimateLayer
	{
		public override void OnEnter(Intent intent)
		{
			Debug.Log("BaseDialogLayer OnEnter");
			base.OnEnter(intent);
			EnterLayerAnim();
			BlockBackGroundColor();
			BlockTouchAction();
		}

		public override void OnExit()
		{
			Debug.Log("BaseDialogLayer OnExit");
			base.OnExit();
		}
	}
}

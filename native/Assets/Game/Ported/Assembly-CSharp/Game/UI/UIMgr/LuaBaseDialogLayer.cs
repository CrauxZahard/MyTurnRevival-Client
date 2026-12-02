// Ported from the 2.1 arm64 IL2CPP code (Game.UI.UIMgr.LuaBaseDialogLayer: all methods). Nothing left PORT?.
// The layer component of the Lua windows (notice, activities): C# sets up the layer, Lua fills it.
using Game.Manager;
using UnityEngine;

namespace Game.UI.UIMgr
{
	public class LuaBaseDialogLayer : AnimateLayer
	{
		public override void OnEnter(Intent intent)
		{
			Debug.Log("LuaBaseDialogLayer OnEnter");
			base.OnEnter(intent);
			BlockBackGroundColor();
			BlockTouchAction();
			LuaManager.Instance.GetFunction("CSharpToEnterWindow").Call(base.transform.gameObject);
		}

		public override void OnExit()
		{
			Debug.Log("LuaBaseDialogLayer OnExit");
			base.OnExit();
			LuaManager.Instance.GetFunction("CSharpToCloseWindow").Call(base.transform.name);
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIRechargeLayer). All methods ported.
using System;
using Game.UI.UIMgr;

namespace Game.UI.Logic
{
	public class UIRechargeLayer : BaseDialogLayer
	{
		public const string CallbackKey = "CallBack";

		private Action _callback;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_callback = extras.GetObject<Action>(CallbackKey);
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_callback != null)
			{
				_callback();
			}
		}

		public void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Recharge_Prefab));
		}
	}
}

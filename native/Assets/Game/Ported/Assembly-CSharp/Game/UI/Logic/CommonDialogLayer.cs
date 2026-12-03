// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonDialogLayer). All methods ported.
using Game.UI.UIMgr;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonDialogLayer : BaseDialogLayer
	{
		public Text TextMsg;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			TextMsg.text = intent.GetExtras().GetString("msg");
		}
	}
}

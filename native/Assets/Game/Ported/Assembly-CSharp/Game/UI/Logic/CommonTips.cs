// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonTips). All methods ported, incl. the ctor field initializers
// (Offset zero, MaxSize 450x550, InitSize 450x150). ResetPosition is empty in the original.
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonTips : BaseDialogLayer
	{
		public Text TextMsg;

		public RectTransform TipsBg;

		public RectTransform ScrollView;

		public Vector2 Offset = Vector2.zero;

		public Vector2 MaxSize = new Vector2(450f, 550f);

		public Vector2 InitSize = new Vector2(450f, 150f);

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			TextMsg.text = intent.GetExtras().GetString("msg");
			ResetSize();
		}

		private void ResetPosition()
		{
		}

		private void ResetSize()
		{
			float x = Mathf.Clamp(TextMsg.rectTransform.sizeDelta.x, InitSize.x, MaxSize.x);
			float y = Mathf.Clamp(TextMsg.rectTransform.sizeDelta.y, InitSize.y, MaxSize.y);
			TipsBg.sizeDelta = new Vector2(x, y);
			ScrollView.sizeDelta = new Vector2(x + -30f, y + -40f);
		}
	}
}

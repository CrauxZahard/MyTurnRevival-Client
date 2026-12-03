// Ported from the 2.1 arm64 build (Game.UI.Logic.LogItem). All methods ported.
using Mosframe;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class LogItem : IDynamicScrollViewItem
	{
		public Text TextMsg;

		public override void OnUpdateItem(int index)
		{
			base.OnUpdateItem(index);
			TextMsg.text = FightLogLayer.GetLog(index);
			float y = TextMsg.rectTransform.sizeDelta.y;
			TextMsg.rectTransform.sizeDelta = new Vector2(TextMsg.preferredWidth, y);
		}
	}
}

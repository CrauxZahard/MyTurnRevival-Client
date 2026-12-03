// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendCallupCurrencyRewardItem). All methods ported.
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendCallupCurrencyRewardItem : UIFriendCallupRewardItem
	{
		public Text Num;

		public void Init(int itemId, int num, string iconPath)
		{
			Init(itemId, iconPath);
			Num.text = num.ToString();
		}
	}
}

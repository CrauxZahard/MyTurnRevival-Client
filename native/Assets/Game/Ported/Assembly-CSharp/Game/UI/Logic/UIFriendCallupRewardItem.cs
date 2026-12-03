// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendCallupRewardItem). All methods ported.
using Game.Config;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendCallupRewardItem : MonoBehaviour
	{
		public Image Icon;

		private int _itemId;

		public void Init(int itemId, string iconPath)
		{
			_itemId = itemId;
			Icon.sprite = UITools.LoadObject<Sprite>(iconPath);
		}

		public void OnItemClicked()
		{
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_itemId);
			if (config != null)
			{
				UITools.ShowAwardTips(config.itemName, transform.position, Vector2.zero);
			}
		}
	}
}

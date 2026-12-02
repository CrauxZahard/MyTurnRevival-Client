// Ported from the 2.1 arm64 build (Game.UI.Logic.UIShopDiscountSkinItem). All methods ported.
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIShopDiscountSkinItem : MonoBehaviour
	{
		public Image Icon;

		public Text Name;

		private ShopModel.DiscountItem.CardAwardItem _award;

		public ShopModel.DiscountItem.CardAwardItem award
		{
			get
			{
				return _award;
			}
			set
			{
				_award = value;
				Reset();
				InitUI();
			}
		}

		private void Reset()
		{
			Name.text = string.Empty;
		}

		private void InitUI()
		{
			if (_award != null)
			{
				Icon.sprite = UITools.LoadObject<Sprite>(_award.ExtensionField);
				Name.text = _award.Name;
			}
		}
	}
}

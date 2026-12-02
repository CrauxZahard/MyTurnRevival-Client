// Ported from the 2.1 arm64 build (Game.UI.Logic.UIShopDiscountAwardItem). All methods ported.
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIShopDiscountAwardItem : MonoBehaviour
	{
		public Image Icon;

		public Text Num;

		private ShopModel.DiscountItem.AwardItem _award;

		public ShopModel.DiscountItem.AwardItem award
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
			Num.text = string.Empty;
		}

		private void InitUI()
		{
			if (_award != null)
			{
				Icon.sprite = UITools.LoadObject<Sprite>(_award.IconPath);
				Num.text = _award.ItemNum > 1 ? _award.ItemNum.ToString() : string.Empty;
			}
		}
	}
}

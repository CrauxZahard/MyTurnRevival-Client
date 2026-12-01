// Ported from the 2.1 arm64 build (Game.UI.Logic.UIProfileTabEntry). All methods ported (incl. ctor field initializers).
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIProfileTabEntry : UITabEntry
	{
		public Image ImgNormalTab;

		public Image ImgSelectTab;

		public Text TxtTab;

		private string[] colorStrs = new string[2] { "#cc8854", "#feffb9" };

		private Color[] colors = new Color[2] { Color.black, Color.black };

		private void SetTextColor(bool isIn)
		{
			ColorUtility.TryParseHtmlString(colorStrs[0], out colors[0]);
			ColorUtility.TryParseHtmlString(colorStrs[1], out colors[1]);
			TxtTab.color = colors[isIn ? 1 : 0];
		}

		private void SetImgSelectState(bool isIn)
		{
			ImgNormalTab.gameObject.SetActive(!isIn);
			ImgSelectTab.gameObject.SetActive(isIn);
		}

		public override void SwapIn()
		{
			SetTextColor(true);
			SetImgSelectState(true);
		}

		public override void SwapOut()
		{
			SetTextColor(false);
			SetImgSelectState(false);
		}
	}
}

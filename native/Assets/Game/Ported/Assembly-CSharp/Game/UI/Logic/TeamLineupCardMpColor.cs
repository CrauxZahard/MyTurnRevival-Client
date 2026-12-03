// Ported from the 2.1 arm64 build (Game.UI.Logic.TeamLineupCardMpColor). All methods ported (Init; ctor is empty).
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class TeamLineupCardMpColor : RecycleAsset
	{
		public Image ImgColor;

		public void Init(float height, float offsetY, int ty)
		{
			RectTransform rt = ImgColor.rectTransform;
			rt.sizeDelta = new Vector2(ImgColor.rectTransform.sizeDelta.x, height);
			rt = ImgColor.rectTransform;
			rt.anchoredPosition = new Vector2(ImgColor.rectTransform.anchoredPosition.x, offsetY);
		}
	}
}

// Ported: all. Nothing left PORT?.
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class AutoScaleText : MonoBehaviour
	{
		private const float _scaleValue = 2f;

		private const int _scaleValueInt = 2;

		private const int _spacing = 1;

		private void Start()
		{
			AutoReSize();
		}

		private void AutoReSize()
		{
			Text[] componentsInChildren = base.gameObject.GetComponentsInChildren<Text>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Text text = componentsInChildren[i];
				if (!(text.gameObject.GetComponent<IgnoreAutoScaleText>() != null) && !text.name.Contains("_AutoReSize"))
				{
					text.name = text.name + "_AutoReSize";
					text.fontSize = text.fontSize * 2;
					RectTransform rectTransform = text.rectTransform;
					rectTransform.sizeDelta = rectTransform.sizeDelta * 2f;
					Transform transform = text.transform;
					transform.localScale = transform.localScale / 2f;
					if (text.resizeTextForBestFit)
					{
						text.resizeTextMinSize = text.resizeTextMinSize * 2;
						text.resizeTextMaxSize = text.fontSize;
					}
				}
			}
		}

		public static Vector2 AutoResize(Text text, RectTransform.Axis axis = RectTransform.Axis.Vertical)
		{
			if (text == null || text.name.Contains("_AutoReSize") || string.IsNullOrEmpty(text.text))
			{
				return Vector2.zero;
			}
			TextGenerationSettings generationSettings = text.GetGenerationSettings(text.rectTransform.rect.size);
			Vector2 generationExtents = generationSettings.generationExtents;
			if (axis == RectTransform.Axis.Vertical)
			{
				generationExtents = new Vector2(generationExtents.x, Screen.height);
			}
			else
			{
				generationExtents = new Vector2(Screen.width, generationExtents.y);
			}
			generationSettings.generationExtents = generationExtents;
			new TextGenerator().Populate(text.text, generationSettings);
			Vector2 result = Vector2.zero;
			if (axis == RectTransform.Axis.Vertical)
			{
				result = new Vector2(generationExtents.x, text.preferredHeight);
			}
			else
			{
				result = new Vector2(text.preferredWidth, generationExtents.y);
			}
			text.name = text.name + "_AutoReSize";
			text.fontSize = text.fontSize * 2;
			Vector2 sizeDelta = result * 2f;
			if (axis == RectTransform.Axis.Vertical)
			{
				sizeDelta.y += 1f;
			}
			else
			{
				sizeDelta.x += 1f;
			}
			text.rectTransform.sizeDelta = sizeDelta;
			Transform transform = text.transform;
			transform.localScale = transform.localScale / 2f;
			if (text.resizeTextForBestFit)
			{
				text.resizeTextMinSize = text.resizeTextMinSize * 2;
				text.resizeTextMaxSize = text.fontSize;
			}
			return result;
		}
	}
}

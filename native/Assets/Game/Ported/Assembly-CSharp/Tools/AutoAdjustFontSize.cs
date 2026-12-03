// Ported from the 2.1 arm64 build (Tools.AutoAdjustFontSize). All methods ported, incl. ctor field initializers
// (Max_Font_Size 23, Min_Font_Size 10).
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class AutoAdjustFontSize : MonoBehaviour
	{
		public int Max_Font_Size = 23;

		public int Min_Font_Size = 10;

		protected Text _text;

		protected RectTransform _rectTransfrom;

		private void Awake()
		{
			_text = GetComponent<Text>();
			_text.RegisterDirtyVerticesCallback(OnTextChange);
			_rectTransfrom = GetComponent<RectTransform>();
		}

		public void OnTextChange()
		{
			while (_text.preferredHeight > _rectTransfrom.rect.height && _text.fontSize > Min_Font_Size)
			{
				_text.fontSize = _text.fontSize - 1;
			}
		}
	}
}

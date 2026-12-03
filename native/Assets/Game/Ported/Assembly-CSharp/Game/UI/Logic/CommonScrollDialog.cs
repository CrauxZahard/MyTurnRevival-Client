// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonScrollDialog). All methods ported.
// As in the original, the TextAnchor field is never written: the anchor read from the bundle is only a local.
using System;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonScrollDialog : BaseDialogLayer
	{
		public const string CommonScrollDialogTitle = "CommonScrollDialogTitle";

		public const string CommonScrollDialogBody = "CommonScrollDialogBody";

		public Text TextTitle;

		public Text TextBody;

		public Text ButtonText;

		private TextAnchor TextAnchor;

		private Action _callbackOk;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			string buttonText = extras.GetString("buttonText");
			TextAnchor textAnchor = extras.GetObject<TextAnchor>("textAnchor");
			string title = extras.GetString(CommonScrollDialogTitle);
			string body = extras.GetString(CommonScrollDialogBody);
			_callbackOk = (Action)extras.GetObject("callbackOK");
			if (!string.IsNullOrEmpty(buttonText))
			{
				ButtonText.text = extras.GetString("buttonText");
			}
			if (!string.IsNullOrEmpty(title))
			{
				TextTitle.text = title;
			}
			if (!string.IsNullOrEmpty(body))
			{
				TextBody.text = body;
				TextBody.alignment = textAnchor;
			}
		}

		public void OnClickOK()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Common_Scroll_Dialog_Prefab));
			if (_callbackOk != null)
			{
				_callbackOk();
			}
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}
	}
}

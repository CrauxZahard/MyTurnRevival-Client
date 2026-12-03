// Ported from the 2.1 arm64 build (Game.UI.Logic.UIAlertDialogLayer). All methods ported.
using System;
using Game.Manager;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIAlertDialogLayer : BaseDialogLayer
	{
		public const string TitleKey = "UIAlertDialogLayer.Title";

		public const string DescriptionKey = "UIAlertDialogLayer.Description";

		public const string MessageKey = "UIAlertDialogLayer.Message";

		public const string AlertTipsKey = "UIAlertDialogLayer.AlertTips";

		public const string CancelButtonTextKey = "UIAlertDialogLayer.CancelButtonText";

		public const string OKButtonTextKey = "UIAlertDialogLayer.OKButtonText";

		public const string UIAlertActionStyleKey = "UIAlertDialogLayer.UIAlertActionStyle";

		public const string CallbackKey = "UIAlertDialogLayer.Callback";

		public Text Title;

		public LayoutElement DescriptionLayout;

		public Text Description;

		public Text Message;

		public GameObject AlertTipsObj;

		public Text AlertTips;

		public GameObject CancelButton;

		public Text CancelButtonText;

		public Text OKButtonText;

		protected Action _callback;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras == null)
			{
				return;
			}
			string title = extras.GetString("UIAlertDialogLayer.Title");
			if (string.IsNullOrEmpty(title))
			{
				title = LanguageMgr.LanguageUI("system_1");
			}
			Title.text = title;
			string desc = extras.GetString("UIAlertDialogLayer.Description");
			Description.text = desc;
			DescriptionLayout.preferredHeight = AutoScaleText.AutoResize(Description, RectTransform.Axis.Vertical).y;
			DescriptionLayout.gameObject.SetActive(!string.IsNullOrEmpty(desc));
			Message.text = extras.GetString("UIAlertDialogLayer.Message");
			string alertTips = extras.GetString("UIAlertDialogLayer.AlertTips");
			AlertTips.text = alertTips;
			AlertTipsObj.SetActive(!string.IsNullOrEmpty(alertTips));
			UIAlertActionStyle style = (UIAlertActionStyle)extras.GetInt("UIAlertDialogLayer.UIAlertActionStyle");
			CancelButton.SetActive(style == UIAlertActionStyle.Default);
			if (style == UIAlertActionStyle.Default)
			{
				string cancelText = extras.GetString("UIAlertDialogLayer.CancelButtonText");
				if (string.IsNullOrEmpty(cancelText))
				{
					cancelText = LanguageMgr.LanguageUI("common_btn_cancel_withSpace");
				}
				CancelButtonText.text = cancelText;
			}
			string okText = extras.GetString("UIAlertDialogLayer.OKButtonText");
			if (string.IsNullOrEmpty(okText))
			{
				okText = LanguageMgr.LanguageUI("common_btn_ok_withSpace");
			}
			OKButtonText.text = okText;
			_callback = extras.GetObject<Action>("UIAlertDialogLayer.Callback");
		}

		public void OnCancelClicked()
		{
			OnClose();
		}

		public void OnOKClicked()
		{
			OnClose();
			if (_callback != null)
			{
				_callback();
			}
		}

		protected void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UIAlertDialogLayer), true);
		}

		public static void Show(string msg, string okButtonText = "", Action callback = null, UIAlertActionStyle alertActionStyle = UIAlertActionStyle.Default, string title = "", string desc = "", string alertTips = "", string cancelButtonText = "")
		{
			Intent intent = new Intent(LayerType.UIAlertDialogLayer);
			intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY);
			Bundle bundle = new Bundle();
			bundle.PutString("UIAlertDialogLayer.Title", title);
			bundle.PutString("UIAlertDialogLayer.Description", desc);
			bundle.PutString("UIAlertDialogLayer.Message", msg);
			bundle.PutString("UIAlertDialogLayer.AlertTips", alertTips);
			bundle.PutString("UIAlertDialogLayer.OKButtonText", okButtonText);
			bundle.PutString("UIAlertDialogLayer.CancelButtonText", cancelButtonText);
			bundle.PutInt("UIAlertDialogLayer.UIAlertActionStyle", (int)alertActionStyle);
			bundle.PutObject<Action>("UIAlertDialogLayer.Callback", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIPrivacyPolicyDialog). All methods ported.
using System;
using Game.Manager;
using Game.UI.UIMgr;
using Tools;

namespace Game.UI.Logic
{
	public class UIPrivacyPolicyDialog : BaseDialogLayer
	{
		public HyperlinkText hyperlinkText;

		private Action _callbackOk;

		private Action _callbackCancel;

		private void Awake()
		{
			hyperlinkText.SetLinkColor("#FFE96F");
			hyperlinkText.text = LanguageMgr.LanguageUI("UI_PrivacyPolicy_3");
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			_callbackOk = (Action)extras.GetObject("callbackOK");
			_callbackCancel = (Action)extras.GetObject("callbackCancel");
		}

		public void OnClickOK()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.PrivacyPolicyDialogLayer));
			if (_callbackOk != null)
			{
				_callbackOk();
			}
		}

		public void OnClickCancel()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.PrivacyPolicyDialogLayer), false);
			if (_callbackCancel != null)
			{
				_callbackCancel();
			}
		}

		public void InvokeCancel()
		{
			if (_callbackCancel != null)
			{
				_callbackCancel();
			}
		}
	}
}

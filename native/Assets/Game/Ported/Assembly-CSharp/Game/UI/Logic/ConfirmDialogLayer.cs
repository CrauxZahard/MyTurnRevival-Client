// Ported from the 2.1 arm64 build (Game.UI.Logic.ConfirmDialogLayer). All methods ported.
using System;
using Game.Manager;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class ConfirmDialogLayer : BaseDialogLayer
	{
		public Text TextMsg;

		public Text TextTitle;

		public Text ButtonText;

		public Image BtnIcon;

		private Action _callbackOk;

		private Action _callbackCancel;

		private Action _callbackClose;

		private string _buttonIconPath;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			TextMsg.text = extras.GetString("msg");
			TextTitle.text = extras.GetString("title");
			if (!string.IsNullOrEmpty(extras.GetString("buttonText")))
			{
				ButtonText.text = extras.GetString("buttonText");
			}
			_buttonIconPath = extras.GetString("iconPath");
			if (!string.IsNullOrEmpty(_buttonIconPath))
			{
				SetButtonIcon();
			}
			_callbackOk = (Action)extras.GetObject("callbackOK");
			_callbackCancel = (Action)extras.GetObject("callbackCancel");
			_callbackClose = (Action)extras.GetObject("callbackClose");
		}

		private void SetButtonIcon()
		{
			if (BtnIcon != null)
			{
				BtnIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_buttonIconPath);
				BtnIcon.SetNativeSize();
				ButtonText.gameObject.SetActive(false);
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_callbackClose != null)
			{
				_callbackClose();
			}
		}

		public void OnClickOK()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.ConfirmDialogLayer), true);
			if (_callbackOk != null)
			{
				_callbackOk();
			}
		}

		public void OnClickCancel()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.ConfirmDialogLayer), true);
			if (_callbackCancel != null)
			{
				_callbackCancel();
			}
		}
	}
}

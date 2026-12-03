// Ported from the 2.1 arm64 build (Game.UI.Logic.AlertDialogLayer). All methods ported.
using System;
using Game.Manager;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class AlertDialogLayer : BaseDialogLayer
	{
		public Text TextMsg;

		public Image BtnIcon;

		public Text BtnTxt;

		private Action _callback;

		private string _buttonIconPath;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			TextMsg.text = extras.GetString("msg");
			_callback = (Action)extras.GetObject("callback");
			_buttonIconPath = extras.GetString("iconPath");
			if (!string.IsNullOrEmpty(_buttonIconPath))
			{
				SetButtonIcon();
			}
		}

		private void SetButtonIcon()
		{
			if (BtnIcon != null)
			{
				BtnIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_buttonIconPath);
				BtnIcon.SetNativeSize();
				BtnTxt.gameObject.SetActive(false);
			}
		}

		public void OnClickOK()
		{
			if (_callback != null)
			{
				_callback();
			}
			LayerManager.CloseLayerJustName(new Intent(LayerType.AlertDialogLayer));
		}
	}
}

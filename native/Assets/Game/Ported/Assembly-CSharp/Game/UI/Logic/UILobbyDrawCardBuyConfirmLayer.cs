// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyDrawCardBuyConfirmLayer). All methods ported.
using System;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyDrawCardBuyConfirmLayer : BaseDialogLayer
	{
		public const string BuyInfoModelKey = "BuyInfoModel";

		public const string CallBackKey = "CallBack";

		public Text Title;

		public Text SubTitle;

		public Text Description;

		public Image Icon;

		public Image ConsumeIcon;

		public Text ConsumeNum;

		protected BuyInfoModel _buyInfoModel;

		private Action<bool> _callback;

		private bool confirmed;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_buyInfoModel = extras.GetObject<BuyInfoModel>(BuyInfoModelKey);
				_callback = extras.GetObject<Action<bool>>(CallBackKey);
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_callback != null)
			{
				_callback(confirmed);
			}
		}

		private void InitUI()
		{
			if (_buyInfoModel == null)
			{
				return;
			}
			Title.text = _buyInfoModel.Name;
			SubTitle.text = string.IsNullOrEmpty(_buyInfoModel.SubTitle) ? string.Empty : _buyInfoModel.SubTitle;
			Description.text = string.IsNullOrEmpty(_buyInfoModel.Description) ? string.Empty : _buyInfoModel.Description;
			Icon.sprite = UITools.LoadObject<Sprite>(_buyInfoModel.IconPath);
			if (!string.IsNullOrEmpty(_buyInfoModel.ConsumeIconPath))
			{
				ConsumeIcon.sprite = UITools.LoadObject<Sprite>(_buyInfoModel.ConsumeIconPath);
			}
			ConsumeNum.text = _buyInfoModel.ConsumeNum.ToString();
		}

		private void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_DrawCard_BuyConfirm_Layer), true);
		}

		public void OnBuyClicked()
		{
			confirmed = true;
			OnClose();
		}
	}
}

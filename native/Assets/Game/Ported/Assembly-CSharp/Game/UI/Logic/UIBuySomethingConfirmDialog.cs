// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBuySomethingConfirmDialog). All methods ported.
using System;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBuySomethingConfirmDialog : BaseDialogLayer
	{
		public const string BuyInfoModelKey = "BuyInfoModel";

		public const string OnBuyCallBackKey = "OnBuyCallBack";

		public Text Name;

		public Text SubTitle;

		public Text Description;

		public Text ConsumeNum;

		protected BuyInfoModel _buyInfoModel;

		private Action _buyCallback;

		public void Awake()
		{
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_buyInfoModel = extras.GetObject<BuyInfoModel>(BuyInfoModelKey);
				_buyCallback = extras.GetObject<Action>(OnBuyCallBackKey);
			}
			InitUI();
		}

		protected void InitUI()
		{
			if (_buyInfoModel != null)
			{
				Name.text = _buyInfoModel.Name;
				SubTitle.text = _buyInfoModel.SubTitle;
				Description.text = _buyInfoModel.Description;
				ConsumeNum.text = _buyInfoModel.ExtensionField;
			}
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}

		public void OnBuyClicked()
		{
			OnClickClose();
			if (_buyCallback != null)
			{
				_buyCallback();
			}
		}
	}
}

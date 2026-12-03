// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyMainScoreDialog). All methods ported, incl. the ctor initializer.
using System;
using Game.Manager;
using Game.UI.UIMgr;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyMainScoreDialog : BaseDialogLayer
	{
		public Image ImgIcon;

		public Text TxtTitle;

		public Text TxtDes;

		private Action _clickClose;

		private Action _clickGotoMarket;

		private string _platName = string.Empty;

		public void Awake()
		{
			_platName = "GooglePlay";
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_clickClose = intent.GetExtras().GetObject("CloseAction") as Action;
			_clickGotoMarket = intent.GetExtras().GetObject("GotoMarketAction") as Action;
			OnInitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			_clickClose = null;
		}

		private void OnInitUI()
		{
			TxtTitle.text = string.Format(LanguageMgr.LanguageUI("UI_MainUI_Score_01"), _platName);
			TxtDes.text = string.Format(LanguageMgr.LanguageUI("UI_MainUI_Score_02"), _platName);
		}

		public void OnClickGotoMarket()
		{
			OnClickCloseLayer();
			if (_clickGotoMarket != null)
			{
				_clickGotoMarket();
			}
		}

		public void OnClickCloseLayer()
		{
			if (_clickClose != null)
			{
				_clickClose();
			}
			LayerManager.CloseLayer();
		}
	}
}

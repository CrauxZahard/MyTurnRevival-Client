// Ported from the 2.1 arm64 build (Game.UI.Logic.ChooseCardDialogLayer). All methods ported, incl. the .ctor
// initializers (_isShow = true, btnVal = { ui_battle_13, ui_battle_14 }).
using Game.Controller;
using Game.Manager;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Tools;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class ChooseCardDialogLayer : BaseDialogLayer
	{
		public Text BtnTxt;

		public Button btn;

		private bool _isShow = true;

		private readonly string[] btnVal = new string[2]
		{
			LanguageMgr.LanguageUI("ui_battle_13"),
			LanguageMgr.LanguageUI("ui_battle_14")
		};

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.CardSelectInterface.ToString(), null, false, true);
			bool isHideButton = intent.GetExtras().GetBool("isHideButton");
			btn.gameObject.SetActive(!isHideButton);
			BtnTxt.text = btnVal[_isShow ? 0 : 1];
			if (Singleton<PvpSceneModel>.Ref().IsTv || Singleton<PvpSceneModel>.Ref().IsWatch)
			{
				btn.gameObject.SetActive(false);
			}
		}

		public void OnClickHide()
		{
			BtnTxt.text = btnVal[_isShow ? 1 : 0];
			_isShow = !_isShow;
			Singleton<PvpChooseCardController>.Ref().ShowOrHideChooseCards(TeamType.My, _isShow);
		}
	}
}

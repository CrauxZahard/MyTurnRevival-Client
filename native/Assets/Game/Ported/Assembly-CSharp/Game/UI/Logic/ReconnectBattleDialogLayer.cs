// Ported from the 2.1 arm64 build (Game.UI.Logic.ReconnectBattleDialogLayer incl. <AutoBattle>d__5). All methods ported.
using System.Collections;
using Game.Controller;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class ReconnectBattleDialogLayer : BaseDialogLayer
	{
		public Text TextMsg;

		public Text TextTitle;

		private string _msg;

		private WaitForSeconds _wfs;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_wfs = new WaitForSeconds(0.5f);
			Bundle extras = intent.GetExtras();
			TextTitle.text = extras.GetString("title");
			_msg = extras.GetString("msg");
			TextMsg.text = _msg;
			StartCoroutine(AutoBattle());
		}

		// Animates "msg." "msg.." "msg..." every 0.5 s, then closes the dialog and starts the battle.
		private IEnumerator AutoBattle()
		{
			yield return _wfs;
			TextMsg.text = _msg + ".";
			yield return _wfs;
			TextMsg.text = _msg + "..";
			yield return _wfs;
			TextMsg.text = _msg + "...";
			yield return _wfs;
			LayerManager.CloseLayer();
			Singleton<PvpSceneController>.Ref().StartBattle();
			yield return null;
		}
	}
}

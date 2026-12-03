// Ported from the 2.1 arm64 build (Game.UI.Logic.TeamLineupALert). All methods ported (OnEnter inlines FillUI).
using System;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class TeamLineupALert : BaseDialogLayer
	{
		public Text TextMsg;

		public Button BtnCLose;

		private TeamLineupModel _teamLineupModel;

		private Action _onCancelCallback;

		private Action _onContinueCallback;

		private Intent _intent;

		private void Awake()
		{
			_teamLineupModel = Singleton<TeamLineupModel>.Ref();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_intent = intent;
			Bundle extras = intent.GetExtras();
			string msg = extras.GetString("msg");
			_onCancelCallback = extras.GetObject("onCancelCallback") as Action;
			_onContinueCallback = extras.GetObject("onContinueCallback") as Action;
			FillUI(msg);
		}

		private void FillUI(string msg)
		{
			TextMsg.text = msg;
		}

		public void OnClickClose()
		{
			SetResult(1, _intent);
			LayerManager.CloseLayer();
			if (_onContinueCallback != null)
			{
				_onContinueCallback();
			}
		}

		public void OnClickCancel()
		{
			SetResult(0, _intent);
			_teamLineupModel.ResetCurTeamLineup();
			if (_onCancelCallback != null)
			{
				_onCancelCallback();
			}
		}
	}
}

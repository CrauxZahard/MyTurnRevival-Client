// Ported from the 2.1 arm64 build (Game.UI.Logic.TeamLineupReNameDialog). All methods ported, incl. the lambdas
// <>c.<OnClickConfirm>b__7_0 / b__7_1.
// Ctor initializer: oldName = "".
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class TeamLineupReNameDialog : BaseDialogLayer
	{
		public InputField NameInputField;

		private TeamLineupModel _teamLineupModel;

		private TeamLineupController _teamLineupController;

		private int _teamLineupIndex;

		private string oldName = "";

		private void Awake()
		{
			_teamLineupModel = Singleton<TeamLineupModel>.Ref();
			_teamLineupController = Singleton<TeamLineupController>.Ref();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			int id = intent.GetExtras().GetInt("id");
			_teamLineupIndex = id;
			TeamLineupModel.TeamLineup teamLineup = _teamLineupModel.Get(1, id);
			if (teamLineup != null && NameInputField != null)
			{
				oldName = teamLineup.name;
				NameInputField.text = oldName;
			}
		}

		public void OnClickConfirm()
		{
			string errorMsg = null;
			string dest = null;
			if (!_teamLineupModel.CheckTeamLineup(out errorMsg))
			{
				LayerManager.CloseLayer();
				Singleton<TeamLineupController>.Ref().ShowTeamLineupALert(errorMsg, null, delegate
				{
					LayerManager.CloseLayer();
					LayerManager.CloseLayer();
				});
				return;
			}
			if (NameInputField == null)
			{
				return;
			}
			string text = NameInputField.text.Trim();
			if (oldName.Equals(text))
			{
				LayerManager.CloseLayer();
				return;
			}
			if (string.IsNullOrEmpty(text))
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("ui_lobby_teamlineup_13"));
				return;
			}
			if (Utility.CalculatePlaces(text) > int.Parse(LoadConfigMgr.GetGlobalConfig("maxDeckNiceName").value))
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("ui_lobby_teamlineup_25"));
				return;
			}
			if (Cfg_NameFilter_JsonReader.Replace(text, out dest, '*'))
			{
				NameInputField.text = dest;
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("profile_21"));
				return;
			}
			TeamLineupModel.TeamLineup teamLineup = _teamLineupModel.Get(1, _teamLineupIndex);
			if (teamLineup != null)
			{
				teamLineup.name = dest;
				Lineup lineup = _teamLineupModel.ChangeTeamLineup2Protocol(teamLineup);
				_teamLineupController.OnReq1201(lineup, delegate(AddField s)
				{
					LayerManager.CloseLayer();
					UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineMainUI");
				}, true);
			}
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}
	}
}

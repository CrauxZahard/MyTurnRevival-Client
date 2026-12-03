// Ported from the 2.1 arm64 build (Game.UI.Logic.TeamLineupCreateDialog). All methods ported; CreateList is empty in
// the original. Ctor initializer: _maxTeamLineupNum = 5.
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class TeamLineupCreateDialog : BaseDialogLayer
	{
		public GameObject TeamLineupAddNewItemPrefab;

		public RectTransform PanelList;

		private int _maxTeamLineupNum = 5;

		private TeamLineupModel _teamLineupModel;

		private void Awake()
		{
			_teamLineupModel = Singleton<TeamLineupModel>.Ref();
			int.TryParse(LoadConfigMgr.GetGlobalConfig("maxTeamLineupNum").value, out _maxTeamLineupNum);
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
		}

		private void CreateList()
		{
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}
	}
}

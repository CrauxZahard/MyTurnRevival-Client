// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleStatusHelpDialog). All methods ported, incl. the .ctor
// initializer (Column = 2).
using Game.Model.Battle;
using Game.UI.UIMgr;
using Mosframe;
using Tools;

namespace Game.UI.Logic
{
	public class UIBattleStatusHelpDialog : BaseDialogLayer
	{
		public DynamicScrollView ScrollView;

		private readonly int Column = 2;

		private BattleStatusModel _battleStatusModel;

		private void Awake()
		{
			_battleStatusModel = Singleton<BattleStatusModel>.Ref();
			_battleStatusModel.CheckAllHeroStatus();
		}

		private void Start()
		{
			CreateListView();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_battleStatusModel.Reset();
		}

		private void CreateListView()
		{
			var list = _battleStatusModel.GetBySort();
			if (list != null)
			{
				ScrollView.SetTotalItemCount((list.Count + Column - 1) / Column);
			}
		}
	}
}

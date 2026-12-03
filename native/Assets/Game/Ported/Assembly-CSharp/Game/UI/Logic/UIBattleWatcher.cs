// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleWatcher). All methods ported.
using Game.Model.PVP;
using Game.UI.UIMgr;
using Mosframe;
using Tools;

namespace Game.UI.Logic
{
	public class UIBattleWatcher : BaseDialogLayer
	{
		public DynamicScrollView ScrollView;

		private void Awake()
		{
			UITools.ReceiveMessage("ProtRsp1130", OnWatchBattle);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			UITools.RemoveMessage("ProtRsp1130", OnWatchBattle);
		}

		private void Start()
		{
			if (!(ScrollView == null))
			{
				ScrollView.SetTotalItemCount(Singleton<PvpSceneModel>.Ref().GetWatcherRequser().Count);
			}
		}

		private void OnWatchBattle(object[] param)
		{
			if (!(ScrollView == null))
			{
				ScrollView.SetTotalItemCount(Singleton<PvpSceneModel>.Ref().GetWatcherRequser().Count);
			}
		}
	}
}

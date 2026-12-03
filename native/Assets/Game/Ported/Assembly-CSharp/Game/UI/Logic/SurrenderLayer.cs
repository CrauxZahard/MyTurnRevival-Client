// Ported from the 2.1 arm64 build (Game.UI.Logic.SurrenderLayer). All methods ported.
using Game.Controller;
using Game.UI.UIMgr;
using Tools;

namespace Game.UI.Logic
{
	public class SurrenderLayer : BaseDialogLayer
	{
		public void OnCancel()
		{
			LayerManager.CloseLayer();
		}

		public void OnSurrender()
		{
			Singleton<PvpSceneController>.Ref().OnReq1113(1);
			LayerManager.CloseLayer();
		}
	}
}

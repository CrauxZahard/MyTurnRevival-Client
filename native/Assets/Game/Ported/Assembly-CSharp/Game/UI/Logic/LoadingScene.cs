// Ported from the 2.1 arm64 build (Game.UI.Logic.LoadingScene). All methods ported.
// Revival: none needed (LoginLog is the game's own step log).
using Game.Controller;
using Game.UI.UIMgr;

namespace Game.UI.Logic
{
	public class LoadingScene : BaseScene
	{
		public override void Awake()
		{
			base.Awake();
			Intent intent = new Intent(LayerType.UI_CommonLoadingLayer_Prefab);
			intent.SetAction(Intent.ACTION_MASK_ALL | Intent.ACTION_ROOT_LAYER);
			LayerManager.ShowLayer(intent);
			LoginController.LoginLog(501, "");
		}
	}
}

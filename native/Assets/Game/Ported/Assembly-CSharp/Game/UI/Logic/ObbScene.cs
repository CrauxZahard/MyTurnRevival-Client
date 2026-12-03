// Ported from the 2.1 arm64 build (Game.UI.Logic.ObbScene). All methods ported.
// Revival: never entered (MainScene skips the OBB check, see CheckDownloadMgr.CheckObb); kept faithful.
using Game.UI.UIMgr;

namespace Game.UI.Logic
{
	public class ObbScene : BaseScene
	{
		private void Start()
		{
			Intent intent = new Intent(LayerType.UpgraerResLayer);
			intent.SetAction(0xC00);
			Bundle bundle = new Bundle().PutBool("obb", true);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}
	}
}

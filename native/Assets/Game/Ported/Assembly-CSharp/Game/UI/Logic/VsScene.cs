// Ported from the 2.1 arm64 build (Game.UI.Logic.VsScene). All methods ported.
// Revival: none needed.
using Game.UI.UIMgr;
using Tools;

namespace Game.UI.Logic
{
	public class VsScene : BaseScene
	{
		public override void Awake()
		{
			base.Awake();
			Intent intent = new Intent(LayerType.UI_Common_VsLayer_Prefab);
			intent.SetAction(Intent.ACTION_MASK_ALL | Intent.ACTION_ROOT_LAYER);
			LayerManager.ShowLayer(intent);
			GameRecorderManager.Instance.JudgeShowRecorder();
		}
	}
}

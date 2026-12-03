// Ported from the 2.1 arm64 build (Game.UI.Logic.BattleLoadingScene). All methods ported.
// Revival: none needed.
using Game.UI.UIMgr;

namespace Game.UI.Logic
{
	public class BattleLoadingScene : BaseScene
	{
		public override void Awake()
		{
			base.Awake();
			Intent intent = new Intent(LayerType.UI_BattleLoadingLayer_Prefab);
			intent.SetAction(Intent.ACTION_MASK_ALL | Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_NONE);
			LayerManager.ShowLayer(intent);
		}
	}
}

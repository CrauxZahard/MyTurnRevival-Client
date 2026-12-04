// Ported from the 2.1 arm64 build (Game.UI.Logic.UpgradeScene). All methods ported.
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UpgradeScene : BaseScene
	{
		private void Start()
		{
			Intent intent = new Intent(LayerType.UpgraerResLayer);
			intent.SetAction(Intent.ACTION_MASK_ALL | Intent.ACTION_ROOT_LAYER);
			LayerManager.ShowLayer(intent);
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UpgradeScene). All methods ported.
// Revival: the in-app hot update is gone (the shell downloads everything before the game code runs). Start no longer
// shows UgradeResLayer (whose CheckDownloadMgr run downloads the update); it goes straight on with what UgradeResLayer
// does when the download run ends with DownloadAllFinish: RestartGame -> InitAssetBundleManager -> LoadBaseAssetBundle
// (UgradeResLayer 0xed4a38 / 0xed4c90 / 0xed4d48), which reloads the base bundles and configs and enters Scene_Login.
using Game.Manager;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UpgradeScene : BaseScene
	{
		private void Start()
		{
			// Original:
			//   Intent intent = new Intent(LayerType.UpgraerResLayer);
			//   intent.SetAction(Intent.ACTION_MASK_ALL | Intent.ACTION_ROOT_LAYER);
			//   LayerManager.ShowLayer(intent);
			// REVIVAL: no update to download; continue as UgradeResLayer does after "NotUpgrade"/"DownloadAllFinish"
			// (its SDK EventResourceLoad call and progress bar are skipped).
			Debug.Log("NotUpgrade");
			RevivalRestartGame();
		}

		// REVIVAL: UgradeResLayer.RestartGame
		private void RevivalRestartGame()
		{
			MainScene.ClearAllGameSingleton();
			LayerManager.GetInstance().ClearSceneData();
			AssetBundleManager.Instance.ReleaseForRestartGame();
			RevivalInitAssetBundleManager();
		}

		// REVIVAL: UgradeResLayer.InitAssetBundleManager
		private void RevivalInitAssetBundleManager()
		{
			AssetBundleManager.Instance.LoadMainManifestAsync(RevivalLoadBaseAssetBundle);
		}

		// REVIVAL: UgradeResLayer.LoadBaseAssetBundle
		private void RevivalLoadBaseAssetBundle()
		{
			AssetBundleManager.Instance.LoadAssetBundle(new string[7] { "assets/hotres/cfg.bundle", "assets/hotres/shaders.bundle", "assets/hotres/ui/ui_maincommon.bundle", "assets/hotres/ui/ui_common.bundle", "assets/hotres/materials.bundle", "assets/hotres/audio.bundle", "assets/hotres/lua.bundle" });
			Singleton<LoadConfigMgr>.Ref().LoadAll();
			FmodComponent.ReCreate();
			GameSceneManager.Instance.EnterLoginScene(false);
		}
	}
}

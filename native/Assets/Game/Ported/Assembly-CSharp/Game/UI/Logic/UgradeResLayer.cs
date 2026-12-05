// Ported from the 2.1 arm64 build (Game.UI.Logic.UgradeResLayer). All methods ported, incl. the lambdas
// <DownloadRes>b__11_0..4 and <>c.<ShowQuitGameDialog>b__12_0. The switch on DownloadModel.Status in b__11_0: jump
// table read from the .so (Error / DownloadStart / DownloadEnd / UnZipStart / UnZipEnd / NotUpgrade / DownloadAllFinish /
// UnZipError / FileCheckError / IOError; UpgradeApp and UpgradeRes do nothing). The interface call on
// SDKManager.GetInstance() there is slot 26 of SDKInterface = EventResourceLoad.
// REVIVAL: when the update brings new code (Game.dll, AOT metadata, the scenes bundle: Revival.Game.Entry.NeedsAppRestart),
// DownloadAllFinish starts the app again instead of RestartGame (the loaded code cannot be replaced in a running app), or,
// where it cannot (Windows), shows the original's ShowQuitGameDialog ("Update complete. Please restart the game!").
using Tools;
using Game.Manager;
using Game.Manager.Net;
using Game.SDK;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UgradeResLayer : BaseLayer
	{
		public Image ProgressBar;

		public Text ProgressText;

		public Text DownloadText;

		private Download _downLoad;

		private bool _isDownloadObb;

		private bool _revivalNeedsAppRestart;

		private float _curProgress
		{
			get
			{
				if (ProgressBar != null)
				{
					return ProgressBar.fillAmount;
				}
				return 0f;
			}
			set
			{
				if (ProgressBar != null)
				{
					ProgressBar.fillAmount = value;
				}
			}
		}

		private void Start()
		{
			// REVIVAL: see the header (the list CheckDownloadMgr filled before this layer opened)
			var fileInfos = Singleton<DownloadModel>.Ref().FileInfos;
			_revivalNeedsAppRestart = fileInfos != null && fileInfos.Exists(f => Revival.Game.Entry.NeedsAppRestart(f.path));
			if (_isDownloadObb)
			{
				_downLoad = new DownloadAsset();
			}
			else
			{
				_downLoad = new DownloadMgr();
			}
			DownloadRes();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_isDownloadObb = extras.GetBool("obb");
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (_downLoad != null)
			{
				_downLoad.StopDownload();
				_downLoad = null;
			}
		}

		private void DownloadRes()
		{
			_downLoad.StartDownload(this, delegate(DownloadModel.Status status, string info)
			{
				switch (status)
				{
				case DownloadModel.Status.Error:
					Debug.LogWarningFormat("DownLoad Fail! {0}", info);
					UITools.ShowAlertBlock(LanguageMgr.LanguageUI("UI_Download_2") + "\n" + info, delegate
					{
						LayerManager.CloseLayer();
						DownloadRes();
					});
					break;
				case DownloadModel.Status.DownloadStart:
					Debug.Log("DownloadStart");
					break;
				case DownloadModel.Status.DownloadEnd:
					Debug.Log("DownloadEnd");
					break;
				case DownloadModel.Status.UnZipStart:
					Debug.Log(info);
					SetFullProgress();
					ProgressText.text = LanguageMgr.LanguageUI("UI_Download_3");
					break;
				case DownloadModel.Status.UnZipEnd:
					Debug.Log(info);
					ProgressText.text = LanguageMgr.LanguageUI("UI_Download_4");
					break;
				case DownloadModel.Status.NotUpgrade:
					Debug.Log("NotUpgrade");
					break;
				case DownloadModel.Status.DownloadAllFinish:
					Debug.Log("DownloadAllFinish");
					SDKManager.GetInstance().EventResourceLoad();
					if (_isDownloadObb)
					{
						_downLoad.OnDownloadFinish();
						break;
					}
					SetFullProgress();
					if (_revivalNeedsAppRestart)
					{
						// REVIVAL: see the header. Where the app cannot start itself again (Windows: IL2CPP has no
						// Process.Start), the original's own "Update complete. Please restart the game!" and quit.
						if (Revival.Game.Entry.CanRestartApp) Revival.Game.Entry.RestartApp();
						else ShowQuitGameDialog();
						break;
					}
					RestartGame();
					break;
				case DownloadModel.Status.UnZipError:
					UITools.ShowAlertBlock(info, delegate
					{
						LayerManager.CloseLayer();
						_downLoad.RemoveDownloadFailFiles();
						DownloadRes();
					});
					break;
				case DownloadModel.Status.FileCheckError:
					Debug.LogWarningFormat("DownLoad Fail! {0}", info);
					UITools.ShowAlertBlock(LanguageMgr.LanguageUI("UI_Download_5") + "\n" + info, delegate
					{
						LayerManager.CloseLayer();
						DownloadRes();
					});
					break;
				case DownloadModel.Status.IOError:
					Debug.LogWarningFormat("DownLoad Fail! {0}", info);
					UITools.ShowAlertBlock(info, delegate
					{
						LayerManager.CloseLayer();
						DownloadRes();
					});
					break;
				}
			});
		}

		private void ShowQuitGameDialog()
		{
			Singleton<DownloadModel>.Ref().UpgradeResFinish = true;
			UITools.ShowQuitGameDialog(LanguageMgr.LanguageUI("system_9"), delegate
			{
				Singleton<DownloadModel>.Ref().UpgradeResFinish = false;
				Caching.ClearCache();
				SDKManager.DoKillGame();
			});
		}

		private void SetProgress(float progress)
		{
			_curProgress = progress;
		}

		private void SetFullProgress()
		{
			ProgressText.text = string.Format(LanguageMgr.LanguageUI("ui_resource_upgrade"), 100);
			_curProgress = 1f;
		}

		private void Update()
		{
			if (_downLoad != null && !_downLoad.IsStop)
			{
				_curProgress = _downLoad.GetProcess();
				ProgressText.text = string.Format(LanguageMgr.LanguageUI("ui_resource_upgrade"), (int)(_downLoad.GetProcess() * 100f));
				SetDownloadText();
			}
		}

		private void SetDownloadText()
		{
			// The original calls GetCurrentLength once without using the result.
			_downLoad.GetCurrentLength();
			if (_downLoad.GetLength() > 0)
			{
				DownloadText.text = DownloadModel.GetByteStr(_downLoad.GetCurrentLength()) + "/" + DownloadModel.GetByteStr(_downLoad.GetLength());
			}
			else
			{
				DownloadText.text = "";
			}
		}

		private void RestartGame()
		{
			MainScene.ClearAllGameSingleton();
			LayerManager.GetInstance().ClearSceneData();
			AssetBundleManager.Instance.ReleaseForRestartGame();
			InitAssetBundleManager();
		}

		private void InitAssetBundleManager()
		{
			AssetBundleManager.Instance.LoadMainManifestAsync(LoadBaseAssetBundle);
		}

		private void LoadBaseAssetBundle()
		{
			AssetBundleManager.Instance.LoadAssetBundle(new string[7] { "assets/hotres/cfg.bundle", "assets/hotres/shaders.bundle", "assets/hotres/ui/ui_maincommon.bundle", "assets/hotres/ui/ui_common.bundle", "assets/hotres/materials.bundle", "assets/hotres/audio.bundle", "assets/hotres/lua.bundle" });
			Singleton<LoadConfigMgr>.Ref().LoadAll();
			FmodComponent.ReCreate();
			GameSceneManager.Instance.EnterLoginScene(false);
		}
	}
}

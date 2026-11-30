// Ported: all (incl. <>c__DisplayClass33_0 lambda, <WaitNextFrame>d__38 and <ReplaceSceneEnumerator>d__39 as yield iterators).
// REVIVAL: EnableLog keeps Unity logging on in dev builds (docs/CLIENT_PATCHES.md). Nothing left PORT?.
// Scenes are loaded by name with SceneManager.LoadSceneAsync(SceneType.Name, Single); the names come from
// SceneType's .cctor ("Scene_Login", "Scene_Home", ...), the scenes are in the build (not in asset bundles).
using System;
using System.Collections;
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Tool;
using Tools;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.UI.UIMgr
{
	public class GameSceneManager : MonoBehaviour
	{
		private Scene _mCurScene;

		private SceneType _mCurSceneType;

		public static GameSceneManager GMonoBehaviourObj;

		private WaitForEndOfFrame _waitForEndOfFrame = new WaitForEndOfFrame();

		private bool _isStoreData;

		private List<string> _preLoadABs = new List<string>();

		private List<string> _preLoadAssets = new List<string>();

		private List<string> _preLoadPrefabs = new List<string>();

		private List<string> _preLoadSelfRecyclePrefabs = new List<string>();

		private Action _preLoadFunc;

		public static GameSceneManager Instance
		{
			get
			{
				if (GMonoBehaviourObj == null)
				{
					new GameObject("GameSceneManager").AddComponent<GameSceneManager>();
					Debug.Log("GameSceneManager Created!");
				}
				return GMonoBehaviourObj;
			}
		}

		private void Awake()
		{
			if (GMonoBehaviourObj != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			Application.targetFrameRate = Singleton<SettingsController>.Ref().GetFps();
			GMonoBehaviourObj = this;
			Input.multiTouchEnabled = false;
			EnableLog();
		}

		private void EnableLog()
		{
			// REVIVAL: the original turns Debug.unityLogger off; dev builds keep Unity's default (on) so the
			// game's own Debug.Log lines show up (CLIENT_PATCHES "GameSceneManager.EnableLog -> no-op").
			// (checked at run time: this hot-update DLL is compiled without DEVELOPMENT_BUILD, the shell decides)
			if (!Debug.isDebugBuild)
			{
				Debug.unityLogger.logEnabled = false;
			}
		}

		public static void Create()
		{
			_ = Instance;
		}

		private Scene CurScene()
		{
			return _mCurScene;
		}

		public SceneType CurSceneType()
		{
			return _mCurSceneType;
		}

		public void CLaerPreLoad()
		{
			_preLoadABs.Clear();
			_preLoadAssets.Clear();
			_preLoadPrefabs.Clear();
			_preLoadSelfRecyclePrefabs.Clear();
			_preLoadFunc = null;
			_isStoreData = false;
		}

		// Called by the new scene (BaseScene.PreLoadResource): everything queued by Enter*Scene is loaded synchronously.
		public void PreLoad()
		{
			if (_preLoadABs != null && _preLoadABs.Count >= 1)
			{
				for (int i = 0; i < _preLoadABs.Count; i++)
				{
					AssetBundleManager.Instance.LoadAssetBundle(_preLoadABs[i]);
				}
			}
			if (_preLoadAssets != null && _preLoadAssets.Count >= 1)
			{
				for (int j = 0; j < _preLoadAssets.Count; j++)
				{
					AssetBundleManager.Instance.LoadAsset<UnityEngine.Object>(_preLoadAssets[j]);
				}
			}
			if (_preLoadPrefabs != null && _preLoadPrefabs.Count >= 1)
			{
				for (int k = 0; k < _preLoadPrefabs.Count; k++)
				{
					AssetBundleManager.Instance.LoadPrefab<RecycleAsset>(_preLoadPrefabs[k], true);
				}
			}
			if (_preLoadSelfRecyclePrefabs != null && _preLoadSelfRecyclePrefabs.Count >= 1)
			{
				for (int l = 0; l < _preLoadSelfRecyclePrefabs.Count; l++)
				{
					AssetBundleManager.Instance.LoadPrefab<SelfRecycle>(_preLoadSelfRecyclePrefabs[l], true);
				}
			}
			if (_preLoadFunc != null)
			{
				_preLoadFunc();
			}
			CLaerPreLoad();
		}

		public void SetIsStoreData(bool isStoreData)
		{
			_isStoreData = isStoreData;
		}

		public void AddPreLoadAssetBund(List<string> list)
		{
			_preLoadABs.AddRange(list);
		}

		public void AddPreLoadAssetBund(string assetBundlePath)
		{
			if (!string.IsNullOrEmpty(assetBundlePath))
			{
				_preLoadABs.Add(assetBundlePath);
			}
		}

		public void AddPreLoadAsset(List<string> list)
		{
			_preLoadAssets.AddRange(list);
		}

		public void AddPreLoadPrefab(List<string> list)
		{
			_preLoadPrefabs.AddRange(list);
		}

		public void AddPreLoadPrefab(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				_preLoadPrefabs.Add(path);
			}
		}

		public void AddPreLoadRecyclePrefab(List<string> list)
		{
			_preLoadSelfRecyclePrefabs.AddRange(list);
		}

		public void AddPreLoadFunc(Action action)
		{
			_preLoadFunc = action;
		}

		public void EnterUpgradeScene()
		{
			ReplaceScene(SceneType.UpgradeScene, null, null);
		}

		public void EnterObbScene()
		{
			ReplaceScene(SceneType.ObbScene, null, null);
		}

		public void EnterReconnectBattleScene()
		{
			ReplaceScene(SceneType.ReconnectBattleLoadingScene);
		}

		public void EnterHomeScene(bool needLoadingScene = true)
		{
			Singleton<PvpSceneModel>.Ref().ResetWatchStatus();
			Singleton<PvpSceneModel>.Ref().ResetTvStatus();
			AddPreLoadAssetBund(new List<string> { "assets/hotres/ui/ui_lobby.bundle" });
			Singleton<CardController>.Ref().AddPreLoadCommonCardItem();
			Singleton<PlayerController>.Ref().AddPreLoadCommonCardSimple();
			ReplaceScene(SceneType.HomeScene, needLoadingScene ? SceneType.LoadingScene : null, null);
		}

		public void EnterLoginScene(bool needLoadingScene = true)
		{
			AddPreLoadAssetBund(new List<string> { "assets/hotres/ui/ui_active.bundle", "assets/hotres/ui/ui_sdk.bundle" });
			ReplaceScene(SceneType.LoginScene, needLoadingScene ? SceneType.LoadingScene : null, null);
		}

		public void EnterBattleScene(bool needLoadingScene, bool isShowVSLoading, bool storeData, Action onSceneLoadCompleted = null)
		{
			_isStoreData = storeData;
			StartCoroutine(WaitNextFrame(needLoadingScene, isShowVSLoading, onSceneLoadCompleted));
		}

		public void EnterCommonScene(string preloadBundlePath, Action onSceneLoadCompleted = null)
		{
			if (!string.IsNullOrEmpty(preloadBundlePath))
			{
				AddPreLoadAssetBund(preloadBundlePath);
			}
			ReplaceScene(SceneType.CommonScene, null, delegate
			{
				CreateCommonRootLayer();
				if (onSceneLoadCompleted != null)
				{
					onSceneLoadCompleted();
				}
			});
		}

		public static Scene GetCurScene()
		{
			return Instance._mCurScene;
		}

		private static void ReplaceScene(SceneType sceneType)
		{
			GameSceneManager instance = Instance;
			instance.StartCoroutine(instance.ReplaceSceneEnumerator(sceneType));
		}

		private static void ReplaceScene(SceneType sceneType, SceneType loadingSceneType = null, Action onCompleted = null)
		{
			GameSceneManager instance = Instance;
			instance.StartCoroutine(instance.ReplaceSceneEnumerator(sceneType, loadingSceneType, onCompleted));
		}

		private void ReplaceSceneAsync(SceneType sceneType, SceneType loadingSceneType = null, Action onCompleted = null)
		{
			StartCoroutine(ReplaceSceneEnumerator(sceneType, loadingSceneType, onCompleted));
		}

		private IEnumerator WaitNextFrame(bool needLoadingScene, bool isShowVSLoading, Action onSceneLoadCompleted)
		{
			yield return new WaitForSeconds(0.1f);
			AddPreLoadAssetBund(new List<string> { "assets/hotres/ui/ui_battle.bundle", "assets/hotres/char/char_common.bundle" });
			if (Singleton<TutorialModel>.Ref().IsTutorialLevel())
			{
				AddPreLoadAssetBund("assets/hotres/ui/ui_tutoriallevel.bundle");
			}
			SceneType sceneType = (isShowVSLoading ? SceneType.VsScene : SceneType.LoadingScene);
			ReplaceScene(SceneType.PVPScene, needLoadingScene ? sceneType : null, onSceneLoadCompleted);
			yield return null;
		}

		private IEnumerator ReplaceSceneEnumerator(SceneType sceneType, SceneType loadingSceneType = null, Action onCompleted = null)
		{
			if (loadingSceneType != null)
			{
				CreateLoadingLayer(loadingSceneType);
				if (loadingSceneType == SceneType.VsScene)
				{
					float result = 0f;
					GetLoadTime(out result);
					yield return new WaitForSeconds(result);
				}
				yield return _waitForEndOfFrame;
			}
			AssetBundleManager.Instance.Release();
			DoOnMainThread.ClearNetWorkInfo();
			yield return _waitForEndOfFrame;
			StoreLastSceneData();
			AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneType.Name, LoadSceneMode.Single);
			_mCurSceneType = sceneType;
			asyncOperation.allowSceneActivation = false;
			while (!asyncOperation.isDone)
			{
				if (asyncOperation.progress >= 0.9f)
				{
					_mCurScene = SceneManager.GetSceneByName(sceneType.Name);
					asyncOperation.allowSceneActivation = true;
				}
				yield return null;
			}
			if (onCompleted != null)
			{
				onCompleted();
			}
		}

		// Inlined in the original iterator: float.TryParse(LoadConfigMgr.GetGlobalConfig("loadTime")?.value, out result).
		private static void GetLoadTime(out float result)
		{
			float.TryParse(LoadConfigMgr.GetGlobalConfig("loadTime")?.value, out result);
		}

		private void CreateCommonRootLayer()
		{
			Intent intent = new Intent(LayerType.UI_CommonRootLayer);
			intent.SetAction(Intent.ACTION_MASK_ALL | Intent.ACTION_ROOT_LAYER | Intent.ACTION_DONOT_STORE);
			LayerManager.ShowLayer(intent);
		}

		private void CreateLoadingLayer(SceneType loadingSceneType)
		{
			LayerType type;
			if (loadingSceneType == SceneType.LoadingScene)
			{
				type = LayerType.UI_CommonLoadingLayer_Prefab;
			}
			else
			{
				if (loadingSceneType != SceneType.VsScene)
				{
					return;
				}
				type = LayerType.UI_Common_VsLayer_Prefab;
			}
			Intent intent = new Intent(type);
			intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_MASK_ALL | Intent.ACTION_DONOT_STORE);
			LayerManager.ShowLayer(intent);
		}

		private void StoreLastSceneData()
		{
			if (_isStoreData)
			{
				if (LayerManager.GetInstance() != null)
				{
					LayerManager.GetInstance().StoreData(_mCurScene.name, _isStoreData);
				}
				_isStoreData = false;
			}
		}
	}
}

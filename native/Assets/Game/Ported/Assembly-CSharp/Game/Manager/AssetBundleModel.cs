// Ported from the 2.1 arm64 IL2CPP code (Game.Manager.AssetBundleModel, incl. AssetBundleInfo and the .cctor).
// All methods ported, nothing left PORT?. REVIVAL: InitResourcePath reads downloaded bundles from the shell's hot dir
// (Revival.Game.Entry.HotDir + "/bundles") instead of persistentDataPath + "/Assetbundles/Android".
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Game.UI.Logic;
using Tools;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Manager
{
	[Serializable]
	public class AssetBundleModel
	{
		[Serializable]
		public enum LoadType
		{
			None = 0,
			Keep = 1,
			Release = 2,
			ManualRelease = 3
		}

		[Serializable]
		public class AssetBundleInfo
		{
			public string ABName;

			public AssetBundle AB;

			public string[] DependenceAB;

			public LoadType Lty = LoadType.Release;
		}

		[CompilerGenerated]
		private readonly Dictionary<string, AssetBundleInfo> AssetBundleInfos__BackingField = new Dictionary<string, AssetBundleInfo>();

		[CompilerGenerated]
		private readonly Dictionary<string, string> AssetPathMap__BackingField = new Dictionary<string, string>();

		[CompilerGenerated]
		private readonly List<AssetBundleInfo> ReleaseAbList__BackingField = new List<AssetBundleInfo>();

		[CompilerGenerated]
		private readonly List<AssetBundleInfo> KeepAbList__BackingField = new List<AssetBundleInfo>();

		[CompilerGenerated]
		private readonly List<AssetBundleInfo> ManualReleaseAbList__BackingField = new List<AssetBundleInfo>();

		[CompilerGenerated]
		private readonly Dictionary<string, RecyclePool> AssetRecyclePool__BackingField = new Dictionary<string, RecyclePool>();

		public static string PlatformPath = "";

		public static string GlobeManifestName = "";

		public static string ResRealPath = "";

		public static string ResAddPath = "";

		public static string GlobeManifestPath = "";

		public static string GlobeManifestPathHotRes = "";

		public static string AssetBundleSuffix = ".bundle";

		public static string AssetBundleRoot = "assets/hotres/";

		public static string AssetBundleDirChar = AssetBundleRoot + "Char";

		public static string AssetBundleDirHero = AssetBundleRoot + "Hero";

		public static string AssetBundleDirBattleground = AssetBundleRoot + "Battleground";

		public static string AssetBundleDirUI = AssetBundleRoot + "UI";

		public static string AssetBundleDirUICommon = AssetBundleRoot + "UI/UI_Common";

		public static string AssetBundleDirUIMainCommon = AssetBundleRoot + "UI/UI_MainCommon";

		public static string AssetBundleDirSglPic = AssetBundleRoot + "SglPic";

		public static string AssetBundleDirMusic = AssetBundleRoot + "Music";

		public static string AssetBundleDirVocal = AssetBundleRoot + "Vocal";

		public static string AssetBundleDirCfg = AssetBundleRoot + "Cfg";

		public static string AssetBundleDirShaders = AssetBundleRoot + "Shaders";

		public static string AssetBundleDirAudio = AssetBundleRoot + "Audio";

		public static string AssetBundleDirLua = AssetBundleRoot + "Lua";

		public static string AssetBundleDirMaterials = AssetBundleRoot + "Materials";

		public static string AssetBundNameMultiple = "multiple";

		public static readonly bool USE_ASSET_BUNDLE = true;

		public Dictionary<string, AssetBundleInfo> AssetBundleInfos
		{
			[CompilerGenerated]
			get
			{
				return AssetBundleInfos__BackingField;
			}
		}

		public Dictionary<string, string> AssetPathMap
		{
			[CompilerGenerated]
			get
			{
				return AssetPathMap__BackingField;
			}
		}

		public List<AssetBundleInfo> ReleaseAbList
		{
			[CompilerGenerated]
			get
			{
				return ReleaseAbList__BackingField;
			}
		}

		public List<AssetBundleInfo> KeepAbList
		{
			[CompilerGenerated]
			get
			{
				return KeepAbList__BackingField;
			}
		}

		public List<AssetBundleInfo> ManualReleaseAbList
		{
			[CompilerGenerated]
			get
			{
				return ManualReleaseAbList__BackingField;
			}
		}

		public Dictionary<string, RecyclePool> AssetRecyclePool
		{
			[CompilerGenerated]
			get
			{
				return AssetRecyclePool__BackingField;
			}
		}

		public AssetBundleModel()
		{
			InitResourcePath();
		}

		public void Clear()
		{
			AssetPathMap.Clear();
			KeepAbList.Clear();
			ReleaseAbList.Clear();
			ManualReleaseAbList.Clear();
			ClearAssetBundleInfos();
			ClearAssetRecyclePools(true);
		}

		public void AddManualReleaseAb(AssetBundleInfo abInfo)
		{
			if (abInfo == null)
			{
				return;
			}
			if (abInfo.Lty == LoadType.Keep)
			{
				if (!KeepAbList.Contains(abInfo))
				{
					KeepAbList.Add(abInfo);
				}
			}
			else if (!ManualReleaseAbList.Contains(abInfo))
			{
				ManualReleaseAbList.Add(abInfo);
			}
		}

		public void ReleaseManualReleaseAb()
		{
			foreach (AssetBundleInfo abInfo in ManualReleaseAbList)
			{
				if (abInfo.AB != null)
				{
					abInfo.AB.Unload(false);
					abInfo.AB = null;
				}
				abInfo.DependenceAB = null;
				abInfo.Lty = LoadType.Release;
			}
			ManualReleaseAbList.Clear();
		}

		public void AddReleaseAb(AssetBundleInfo abInfo)
		{
			if (abInfo == null || abInfo.Lty == LoadType.ManualRelease)
			{
				return;
			}
			if (abInfo.Lty == LoadType.Keep)
			{
				if (!KeepAbList.Contains(abInfo))
				{
					KeepAbList.Add(abInfo);
				}
			}
			else if (!ReleaseAbList.Contains(abInfo))
			{
				ReleaseAbList.Add(abInfo);
			}
		}

		public void ClearAssetBundleInfos()
		{
			AssetBundleInfos.Clear();
		}

		public bool CheckAssetBundleInfo(string abName)
		{
			return AssetBundleInfos.ContainsKey(abName);
		}

		public AssetBundleInfo GetAssetBundleInfo(string abName)
		{
			AssetBundleInfo value = null;
			AssetBundleInfos.TryGetValue(abName, out value);
			return value;
		}

		public bool RemoveAssetBundleInfo(string abName)
		{
			return AssetBundleInfos.Remove(abName);
		}

		public void AddAssetBundleInfo(string abName, AssetBundleInfo assetBundleInfo)
		{
			if (!AssetBundleInfos.ContainsKey(abName))
			{
				AssetBundleInfos.Add(abName, assetBundleInfo);
			}
		}

		public void ReleaseAssetBundleInfo(AssetBundleInfo abInfo)
		{
			if (abInfo == null)
			{
				return;
			}
			if (abInfo.AB != null)
			{
				abInfo.AB.Unload(false);
				abInfo.AB = null;
			}
			abInfo.DependenceAB = null;
		}

		public void ClearAssetRecyclePools(bool isExitGame = false)
		{
			Dictionary<string, RecyclePool> keep = new Dictionary<string, RecyclePool>();
			foreach (KeyValuePair<string, RecyclePool> item in AssetRecyclePool)
			{
				int maxCount = UxShareManager.IsJudgeDestoryShareUI(item.Key);
				if (maxCount != 0 && !isExitGame)
				{
					item.Value.JudgeNeedClear(maxCount);
					keep.Add(item.Key, item.Value);
				}
				else
				{
					item.Value.Clear();
				}
			}
			AssetRecyclePool.Clear();
			foreach (KeyValuePair<string, RecyclePool> item2 in keep)
			{
				AssetRecyclePool.Add(item2.Key, item2.Value);
			}
			keep.Clear();
		}

		public RecyclePool GetAssetRecyclePool(string assetName)
		{
			RecyclePool value = null;
			if (!AssetRecyclePool.TryGetValue(assetName, out value))
			{
				value = new RecyclePool();
				AssetRecyclePool.Add(assetName, value);
			}
			return value;
		}

		public void RecycleAsset(RecycleAsset asset)
		{
			if (asset == null)
			{
				return;
			}
			RecyclePool value = null;
			if (!AssetRecyclePool.TryGetValue(asset.GetAssetKey(), out value))
			{
				value = new RecyclePool();
				AssetRecyclePool.Add(asset.GetAssetKey(), value);
			}
			value.DoRecycle(asset);
		}

		private void InitResourcePath()
		{
			PlatformPath = "Assetbundles/Android";
			GlobeManifestName = "Android";
			ResRealPath = string.Format("{0}/{1}", Application.streamingAssetsPath, PlatformPath);
			// REVIVAL: the original is string.Format("{0}/{1}", Application.persistentDataPath, PlatformPath), filled by the
			// old in-app hot update. The shell now downloads the bundles into <HotDir>/bundles (same folder as
			// Revival.Game.Entry.LoadBundle): each bundle at its bundle name as relative path (e.g.
			// assets/hotres/cfg.bundle) and the main manifest bundle as a file named "Android".
			ResAddPath = string.Format("{0}/{1}", Revival.Game.Entry.HotDir, "bundles");
			GlobeManifestPath = string.Format("{0}/{1}", ResRealPath, GlobeManifestName);
			GlobeManifestPathHotRes = string.Format("{0}/{1}", ResAddPath, GlobeManifestName);
			Debug.LogFormat("streamingAssetsPath:{0}", ResRealPath);
			Debug.LogFormat("persistentDataPath:{0}", ResAddPath);
		}

		public static string GetResBasePath(string path)
		{
			StringBuilder sb = new StringBuilder();
			sb.Clear();
			sb.Append(ResAddPath).Append("/").Append(path);
			if (!File.Exists(sb.ToString()))
			{
				sb.Clear();
				sb.Append(ResRealPath).Append("/").Append(path);
			}
			return sb.ToString();
		}

		public static string GetGlobeManifestPath()
		{
			StringBuilder sb = new StringBuilder();
			sb.Clear();
			if (File.Exists(GlobeManifestPathHotRes) && FileTools.GetFileLength(GlobeManifestPathHotRes) >= 1)
			{
				sb.Append(GlobeManifestPathHotRes);
			}
			else
			{
				sb.Append(GlobeManifestPath);
			}
			return sb.ToString();
		}
	}
}

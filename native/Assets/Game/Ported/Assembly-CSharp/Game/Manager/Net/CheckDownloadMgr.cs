// Ported from the 2.1 arm64 build (Game.Manager.Net.CheckDownloadMgr incl. <Execute>d__7, <DownloadOneFileOc>d__14, <>c,
// <>c__DisplayClass10_0). All methods ported.
// Revival: the old in-app hot update is replaced by the shell, which has already updated everything:
//   Start, CheckNeedDownloadFile and CheckObb report "nothing to download" (original logic kept in comments);
//   ClearDownLoadRes never touches Application.persistentDataPath/hot (the shell's folder).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Game.Controller;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.Networking;

namespace Game.Manager.Net
{
	public class CheckDownloadMgr
	{
		private Coroutine _coroutine;

		private MonoBehaviour _obj;

		private int _timeOut = 10;

		private static string[] resFileData;

		public bool Start(MonoBehaviour obj)
		{
			// REVIVAL: the shell already updated everything; never start the old resource download. Original:
			// if (CheckUpgradeRes()) { RunCoroutine(obj); return true; } return false;
			return false;
		}

		private void RunCoroutine(MonoBehaviour obj)
		{
			_obj = obj;
			StopCoroutine();
			_coroutine = obj.StartCoroutine(Execute());
		}

		private void StopDownload()
		{
			StopCoroutine();
		}

		private void StopCoroutine()
		{
			if (_obj != null && _coroutine != null)
			{
				_obj.StopCoroutine(_coroutine);
			}
		}

		private IEnumerator Execute()
		{
			string text = DownloadMgr.UrlPathCombine(AssetBundleModel.PlatformPath, DownloadModel.VersionFileName);
			Debug.LogFormat("DownloadResVersion:{0}", text);
			using (UnityWebRequest webRequest = UnityWebRequest.Get(text))
			{
				string localResVersionPath = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, DownloadModel.VersionFileName + ".tmp");
				string directoryName = Path.GetDirectoryName(localResVersionPath);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				webRequest.timeout = _timeOut;
				Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.HotUpdate);
				LoginController.LoginLog(602);
				DownloadHandlerFile downloadHandlerFile = new DownloadHandlerFile(localResVersionPath);
				// PORT?: the binary checks the new DownloadHandlerFile for null and leaves the using block if it is.
				if (downloadHandlerFile == null)
				{
					yield break;
				}
				webRequest.downloadHandler = downloadHandlerFile;
				yield return webRequest.SendWebRequest();
				// Unity 6: isNetworkError / isHttpError -> result.
				if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
				{
					string text2 = string.Format(LanguageMgr.LanguageUI("system_6"), webRequest.error, webRequest.responseCode);
					webRequest.Dispose();
					webRequest.downloadHandler.Dispose();
					FileTools.RemoveFile(localResVersionPath);
					Debug.LogWarning(text2);
					ShowError(text2);
					StopCoroutine();
					LoginController.LoginLog(603, text2);
					yield return null;
					yield break;
				}
				// PORT?: the try range is not visible in the arm64; the catch logs the exception with Debug.LogWarning and
				// leaves the using block. Placed around the success branch (the only part without a yield).
				try
				{
					Debug.Log("File successfully downloaded and saved to " + localResVersionPath);
					LoginController.LoginLog(604);
					ProcressUpdateFile();
				}
				catch (Exception message)
				{
					Debug.LogWarning(message);
				}
			}
		}

		private void ShowError(string msg)
		{
			UITools.ShowAlertBlock(msg, delegate
			{
				LayerManager.CloseLayer();
				RunCoroutine(_obj);
			});
		}

		private void ProcressUpdateFile()
		{
			List<DownloadModel.FileInfo> updateFiles = GetUpdateFiles();
			Singleton<DownloadModel>.Ref().FileInfos = updateFiles;
			ShowDownloadLayer(DownloadModel.GetByteStr(DownloadModel.GetUpdateFileSize(updateFiles)));
		}

		private List<DownloadModel.FileInfo> GetUpdateFiles()
		{
			List<DownloadModel.FileInfo> list = null;
			List<DownloadModel.FileInfo> resVersion = GetResVersion(DownloadModel.VersionFileName + ".tmp");
			List<DownloadModel.FileInfo> resVersion2 = GetResVersion(DownloadModel.VersionFileName);
			List<DownloadModel.FileInfo> lastDownloadFileInfos = DownloadMgr.GetLastDownloadFileInfos();
			if (resVersion != null)
			{
				list = new List<DownloadModel.FileInfo>();
				foreach (DownloadModel.FileInfo item in resVersion)
				{
					DownloadModel.FileInfo info = item;
					DownloadModel.FileInfo fileInfo = lastDownloadFileInfos.Find((DownloadModel.FileInfo p) => p.path.Equals(info.path));
					if (fileInfo != null)
					{
						if (!fileInfo.finish || !fileInfo.hash.Equals(info.hash))
						{
							list.Add(info);
						}
					}
					else if (resVersion2 != null)
					{
						DownloadModel.FileInfo fileInfo2 = resVersion2.Find((DownloadModel.FileInfo p) => p.path.Equals(info.path));
						if (fileInfo2 == null || !fileInfo2.hash.Equals(info.hash))
						{
							list.Add(info);
						}
					}
					else
					{
						list.Add(info);
					}
				}
				Debug.LogFormat("CompareUpdateFile:{0}, updateFile count:{1}", DownloadModel.VersionFileName, list.Count);
			}
			return list;
		}

		public static bool CheckNeedDownloadFile(string abName)
		{
			// REVIVAL: the shell already updated everything; no asset bundle needs a download. Original: read
			// Path.Combine(LocalPathBase, AssetBundleModel.PlatformPath, VersionFileName) (resFileData if set, else ReadAllLines),
			// find the first line i >= 1 whose ToLower() contains abName.ToLower(), split it by '|' into a FileInfo
			// {path, hash, size (long.TryParse [2]), crc [3]}, DownloadOneFile(it) and return true; otherwise false.
			return false;
		}

		public static void DownloadOneFile(DownloadModel.FileInfo fileInfo)
		{
			if (GameSceneManager.Instance != null)
			{
				GameSceneManager.Instance.StartCoroutine(DownloadOneFileOc(fileInfo));
			}
		}

		public static IEnumerator DownloadOneFileOc(DownloadModel.FileInfo fileInfo)
		{
			string text = DownloadMgr.UrlPathCombine(AssetBundleModel.PlatformPath, fileInfo.path);
			string saveLocalPath = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, fileInfo.path);
			Debug.LogFormat("Download:{0} ===> {1}", text, saveLocalPath);
			UnityWebRequest uwr = UnityWebRequest.Get(text);
			uwr.downloadHandler = new DownloadHandlerFile(saveLocalPath);
			uwr.timeout = 600;
			yield return uwr.SendWebRequest();
			// Unity 6: isNetworkError / isHttpError -> result.
			if (uwr.result == UnityWebRequest.Result.ConnectionError || uwr.result == UnityWebRequest.Result.ProtocolError)
			{
				Debug.LogError(uwr.error);
			}
			else
			{
				if (FileTools.GetMD5(AssetBundleModel.GetResBasePath(fileInfo.path)) != fileInfo.crc)
				{
					FileTools.RemoveFile(saveLocalPath);
				}
				Debug.Log("File successfully downloaded and saved to " + saveLocalPath);
			}
			uwr.Dispose();
		}

		private List<DownloadModel.FileInfo> GetResVersion(string fileName)
		{
			string path = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, fileName);
			if (File.Exists(path))
			{
				return ReadResVersionFile(File.ReadAllLines(path));
			}
			return null;
		}

		private List<DownloadModel.FileInfo> ReadResVersionFile(string[] data)
		{
			List<DownloadModel.FileInfo> list = new List<DownloadModel.FileInfo>();
			try
			{
				if (data != null && data.Length >= 2)
				{
					for (int i = 1; i < data.Length; i++)
					{
						string[] array = data[i].Split('|');
						DownloadModel.FileInfo fileInfo = new DownloadModel.FileInfo();
						fileInfo.path = array[0];
						fileInfo.hash = array[1];
						long result = 0L;
						long.TryParse(array[2], out result);
						fileInfo.size = result;
						fileInfo.crc = array[3];
						list.Add(fileInfo);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("ReadResVersionFile data error:" + ex.ToString());
			}
			return list;
		}

		private void ShowDownloadLayer(string downloadSize)
		{
			Singleton<DownloadModel>.Ref().UpgradeResFinish = true;
			UITools.ShowConfirmBlock(string.Format(LanguageMgr.LanguageUI("system_7"), downloadSize), delegate
			{
				Singleton<DownloadModel>.Ref().UpgradeResFinish = false;
				LayerManager.CloseLayer();
				Singleton<PvpSceneController>.Ref().ExitFight();
				GameSceneManager.Instance.EnterUpgradeScene();
			}, delegate
			{
				LoginController.LoginLog(605);
				Singleton<DownloadModel>.Ref().UpgradeResFinish = false;
				Singleton<DownloadModel>.Ref().Clear();
				if (!Singleton<LoginController>.Ref().ReturnToLoginScene())
				{
					LayerManager.CloseLayer();
				}
			});
		}

		private bool CheckUpgradeRes()
		{
			string text = PlayerPrefs.GetString("ResVersion");
			string resVersion = Singleton<LoginModel>.Ref().resVersion;
			Debug.LogFormat("resVersion:{0}, serverResVersion:{1}", text, resVersion);
			if (string.IsNullOrEmpty(resVersion) || text.Equals(resVersion))
			{
				return CheckResVersionError();
			}
			return true;
		}

		private bool CheckResVersionError()
		{
			string value = LoadConfigMgr.GetGlobalConfig("version").value;
			string resVersion = Singleton<LoginModel>.Ref().resVersion;
			string text = PlayerPrefs.GetString("ResVersion");
			Debug.LogFormat("cfgResVersion:{0}, serverResVersion:{1}", value, resVersion);
			if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(resVersion))
			{
				return false;
			}
			if (value.Equals(resVersion) && (string.IsNullOrEmpty(text) || value.Equals(text)))
			{
				return false;
			}
			ClearDownLoadRes();
			return true;
		}

		private static bool CheckPlatform()
		{
			return false;
		}

		public static void CheckAndClearAppVersion()
		{
			string text = PlayerPrefs.GetString("AppVersionCode");
			Debug.LogWarningFormat("CheckAppVersion appVer:{0},SvnVersion:{1} ", text, AppInfo.SvnVersion);
			if (!AppInfo.SvnVersion.Equals(text))
			{
				if (!string.IsNullOrEmpty(text))
				{
					ClearDownLoadRes();
					ClearPlayerPrefs();
				}
				PlayerPrefs.SetString("AppVersionCode", AppInfo.SvnVersion);
				PlayerPrefs.Save();
			}
		}

		private static void ClearPlayerPrefs()
		{
			PlayerPrefs.DeleteKey("ServerName");
			PlayerPrefs.DeleteKey("ServerID");
			PlayerPrefs.DeleteKey("UserName");
		}

		private static void ClearDownLoadRes()
		{
			string text = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath);
			Debug.LogWarning("ClearDownLoadRes start");
			// REVIVAL: never delete the shell's hot-update folder (persistentDataPath/hot) or anything under it.
			if (Directory.Exists(text) && !IsUnderShellHotFolder(text))
			{
				Directory.Delete(text, true);
				Debug.LogWarningFormat("CheckAppVersion del {0} finish", text);
			}
			PlayerPrefs.DeleteKey("ResVersion");
			// REVIVAL: DownloadAsset.ClearDownLoadRes() sweeps *.zip / *.tmp files under persistentDataPath, which can reach the
			// shell's hot folder; skipped. Original: DownloadAsset.ClearDownLoadRes();
			DownloadAsset.ClearVersionMd5File();
			Debug.LogWarning("ClearDownLoadRes end");
		}

		// REVIVAL: true when path is Application.persistentDataPath/hot or inside it.
		private static bool IsUnderShellHotFolder(string path)
		{
			string fullPath = Path.GetFullPath(Path.Combine(Application.persistentDataPath, "hot")).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			string fullPath2 = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			if (fullPath2.Equals(fullPath, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (fullPath2.StartsWith(fullPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || fullPath2.StartsWith(fullPath + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			// The hot folder lies inside this path: deleting it would delete the hot folder too.
			return fullPath.StartsWith(fullPath2 + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || fullPath.StartsWith(fullPath2 + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
		}

		public static string DownloadDebugInfo()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string path = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, DownloadModel.VersionFileName + ".tmp");
			string path2 = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, DownloadModel.VersionFileName);
			if (File.Exists(path))
			{
				stringBuilder.Append(DownloadModel.VersionFileName).Append(".tmp").Append(" exit.  \n");
			}
			if (File.Exists(path2))
			{
				stringBuilder.Append(DownloadModel.VersionFileName).Append(" exit.  \n");
				stringBuilder.Append(File.ReadAllText(path2));
			}
			return stringBuilder.ToString();
		}

		public bool CheckObb()
		{
			Debug.Log("CheckObb obb:" + AppInfo.obb);
			// REVIVAL: the shell already updated everything; no OBB download. Original: if ("0".Equals(AppInfo.obb)) return false;
			// path = LocalPathBase + "/Assetbundles/" + DownloadModel.GetVersionMd5File(); the OBB is needed unless that file
			// exists and contains md5 + "_1"; if needed: LoginController.LoginStep(DownloadObb), GameSceneManager.EnterObbScene(),
			// result true; then Debug.Log(string.Format("CheckObb versionMd5FilePath:{0}, needDownloadObb:{1}", path, need)).
			return false;
		}
	}
}

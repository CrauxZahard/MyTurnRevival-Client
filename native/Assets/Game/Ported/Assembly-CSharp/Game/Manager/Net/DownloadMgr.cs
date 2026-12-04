// Ported from the 2.1 arm64 build (Game.Manager.Net.DownloadMgr incl. <Execute>d__12, <DownloadAllFiles>d__13,
// <Download>d__14). All methods ported.
// Per file of DownloadModel.FileInfos: GET <LoginModel.resUrl>/Assetbundles/Android/<path> into
// persistentDataPath/Assetbundles/Android/<path>.tmp (MyDownloadHandler; resumed with a Range header), renamed to <path>
// when complete, then checked against the crc column (md5). Progress of unfinished files is kept in
// .../Assetbundles/Android/LastDownloadFileInfo. At the end updateFiles.tmp becomes updateFiles and PlayerPrefs
// "ResVersion" = LoginModel.resVersion.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Game.Controller;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.Networking;

namespace Game.Manager.Net
{
	public class DownloadMgr : Download
	{
		private UnityWebRequest _webRequest;

		private MyDownloadHandler _downloadHandlerFile;

		private Coroutine _coroutine;

		private MonoBehaviour _obj;

		private Dictionary<string, DownloadModel.FileInfo> _downloadFilesInfo;

		private int _timeOut;

		private int _totalDownloadFileNum;

		private int _totalLeftDownloadFileNum;

		private long _downloadFileSize;

		private long _localFileLength;

		public DownloadMgr()
		{
			_timeOut = 100;
			// PORT?: the inlined ctor also sets IsStop = true; probably Download's field initializer / ctor (Download is a stub).
			IsStop = true;
		}

		public override void StartDownload(MonoBehaviour obj, Action<DownloadModel.Status, string> callback = null)
		{
			if (_downloadFilesInfo == null)
			{
				_downloadFilesInfo = new Dictionary<string, DownloadModel.FileInfo>();
			}
			_downloadFilesInfo.Clear();
			LoginController.LoginLog(606, "");
			_obj = obj;
			IsStop = false;
			StopCoroutine();
			_coroutine = obj.StartCoroutine(Execute(callback));
		}

		public override void StopDownload()
		{
			StopCoroutine();
			Destroy();
		}

		private IEnumerator Execute(Action<DownloadModel.Status, string> callback = null)
		{
			ReadLastDownloadFileInfo();
			yield return DownloadAllFiles(callback);
		}

		private IEnumerator DownloadAllFiles(Action<DownloadModel.Status, string> callback = null)
		{
			List<DownloadModel.FileInfo> updateFiles = Singleton<DownloadModel>.Ref().FileInfos;
			if (updateFiles != null && updateFiles.Count != 0)
			{
				_localFileLength = 0L;
				_downloadFileSize = DownloadModel.GetUpdateFileSize(updateFiles);
				_totalDownloadFileNum = updateFiles.Count;
				_totalLeftDownloadFileNum = updateFiles.Count;
				while (updateFiles.Count > 0)
				{
					if (IsStop)
					{
						WriteLastDownloadFileInfo();
						yield break;
					}
					// PORT?: the arm64 checks Count again here and ends the coroutine (without DownloadFinish) when it is 0.
					if (updateFiles.Count == 0)
					{
						yield break;
					}
					DownloadModel.FileInfo fileInfo = updateFiles[0];
					string path = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, fileInfo.path + ".tmp");
					yield return Download(fileInfo, UrlPathCombine(AssetBundleModel.PlatformPath, fileInfo.path), path, callback);
					_totalLeftDownloadFileNum = (_totalLeftDownloadFileNum < 2) ? 1 : (_totalLeftDownloadFileNum - 1);
				}
			}
			else if (callback != null)
			{
				callback(DownloadModel.Status.NotUpgrade, string.Empty);
			}
			DownloadFinish(callback);
			Destroy();
		}

		private IEnumerator Download(DownloadModel.FileInfo fileInfo, string url, string path, Action<DownloadModel.Status, string> callback = null)
		{
			Debug.LogFormat("Download:{0} ===> {1}", url, path);
			long localFileLength = GetLocalFileLength(fileInfo, path);
			_webRequest = UnityWebRequest.Get(url);
			_webRequest.timeout = _timeOut;
			float st = Time.time;
			_downloadHandlerFile = new MyDownloadHandler(_webRequest, path, 1048576);
			_webRequest.downloadHandler = _downloadHandlerFile;
			UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Start);
			if (localFileLength > 0 && localFileLength < fileInfo.size)
			{
				_localFileLength += localFileLength;
				Debug.LogWarning(string.Format("Range:{0} , _localFileLength: {1}", localFileLength, _localFileLength));
				_webRequest.SetRequestHeader("Range", "bytes=" + localFileLength + "-");
			}
			if (callback != null)
			{
				callback(DownloadModel.Status.DownloadStart, string.Empty);
			}
			yield return _webRequest.SendWebRequest();
			Debug.LogFormat("end download...{0}, {1}", Time.time - st, Time.time);
			if (callback != null)
			{
				callback(DownloadModel.Status.DownloadEnd, string.Empty);
			}
			if (_downloadHandlerFile.isError)
			{
				LoginController.LoginLog(607, _downloadHandlerFile.error);
				if (callback != null)
				{
					callback(DownloadModel.Status.IOError, _downloadHandlerFile.error);
				}
				StopDownload();
				FileTools.RemoveFile(path);
				UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Remove);
				yield break;
			}
			if (_webRequest != null)
			{
				// Unity 6: isNetworkError / isHttpError -> result. PORT?: DataProcessingError (a download handler that failed,
				// which 2018/2019 reported as a network error) is counted as a network error too.
				bool isNetworkError = _webRequest.result == UnityWebRequest.Result.ConnectionError || _webRequest.result == UnityWebRequest.Result.DataProcessingError;
				if (isNetworkError)
				{
					LoginController.LoginLog(607, isNetworkError.ToString());
					if (callback != null)
					{
						callback(DownloadModel.Status.Error, _webRequest.error);
					}
					StopDownload();
					UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Fail);
					yield break;
				}
				if (_webRequest.result == UnityWebRequest.Result.ProtocolError)
				{
					LoginController.LoginLog(607, _webRequest.responseCode.ToString());
					if (callback != null)
					{
						callback(DownloadModel.Status.Error, string.Format("responseCode:{0}", _webRequest.responseCode));
					}
					StopDownload();
					FileTools.RemoveFile(path);
					UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Remove);
					yield break;
				}
			}
			if (CheckAbCrc(fileInfo))
			{
				UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Finish);
				if (_webRequest != null && _webRequest.downloadedBytes != 0)
				{
					_localFileLength += (long)_webRequest.downloadedBytes;
				}
				yield break;
			}
			LoginController.LoginLog(607, "FileCheckError, " + fileInfo.path);
			if (callback != null)
			{
				callback(DownloadModel.Status.FileCheckError, fileInfo.path);
			}
			StopDownload();
			FileTools.RemoveFile(Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, fileInfo.path));
			UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Remove);
		}

		private bool CheckAbCrc(DownloadModel.FileInfo fileInfo)
		{
			bool flag = CheckAbMd5(fileInfo.path, fileInfo.crc);
			Debug.Log(string.Format("CheckAbCrc {0}, crc: {1}, result: {2}", fileInfo.path, fileInfo.crc, flag));
			return flag;
		}

		private bool CheckAbMd5(string abPath, string hash)
		{
			return FileTools.GetMD5(AssetBundleModel.GetResBasePath(abPath)) == hash;
		}

		private void StopCoroutine()
		{
			if (_obj != null && _coroutine != null)
			{
				_obj.StopCoroutine(_coroutine);
			}
		}

		private void Destroy()
		{
			if (_webRequest != null)
			{
				IsStop = true;
				if (_downloadHandlerFile != null)
				{
					_downloadHandlerFile.Dispose();
					_downloadHandlerFile = null;
				}
				_webRequest.Dispose();
				_webRequest = null;
			}
		}

		private void DownloadFinish(Action<DownloadModel.Status, string> callback = null)
		{
			Debug.LogFormat("DownloadAllFiles finish.......");
			RemoveLastDownloadFileInfo();
			ReNameLocalResVersion();
			ResetResVersion();
			LoginController.LoginLog(608, "");
			if (callback != null)
			{
				callback(DownloadModel.Status.DownloadAllFinish, string.Empty);
			}
		}

		public void ResetResVersion()
		{
			string resVersion = Singleton<LoginModel>.Ref().resVersion;
			Debug.LogFormat("ResetResVersion :{0}", resVersion);
			PlayerPrefs.SetString("ResVersion", resVersion);
			PlayerPrefs.Save();
		}

		private void ReNameLocalResVersion()
		{
			string text = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, DownloadModel.VersionFileName + ".tmp");
			string text2 = text;
			if (text.EndsWith(".tmp"))
			{
				text2 = text.Substring(0, text.LastIndexOf('.'));
			}
			if (File.Exists(text2))
			{
				FileTools.RemoveFile(text2);
			}
			FileTools.ReNameFile(text, text2);
		}

		private long GetLocalFileLength(DownloadModel.FileInfo fileInfo, string path)
		{
			DownloadModel.FileInfo value = null;
			if (_downloadFilesInfo.TryGetValue(fileInfo.path, out value) && !value.finish && value.hash.Equals(fileInfo.hash))
			{
				long fileLength = FileTools.GetFileLength(path);
				Debug.LogFormat("Continue Download:{0}, from:{1}", fileInfo.path, fileLength);
				return fileLength;
			}
			return 0L;
		}

		private void UpdateLastDownloadFileInfo(DownloadModel.FileInfo fileInfo, DownloadModel.FileInfoType ty)
		{
			DownloadModel.FileInfo value = null;
			if (ty == DownloadModel.FileInfoType.Finish)
			{
				Singleton<DownloadModel>.Ref().FileInfos.Remove(fileInfo);
			}
			fileInfo.finish = ty == DownloadModel.FileInfoType.Finish;
			if (_downloadFilesInfo.TryGetValue(fileInfo.path, out value))
			{
				if (ty == DownloadModel.FileInfoType.Remove)
				{
					_downloadFilesInfo.Remove(fileInfo.path);
				}
				else
				{
					_downloadFilesInfo[fileInfo.path] = fileInfo;
				}
			}
			else
			{
				_downloadFilesInfo.Add(fileInfo.path, fileInfo);
			}
			WriteLastDownloadFileInfo();
		}

		private void RemoveLastDownloadFileInfo()
		{
			string text = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, DownloadModel.LastDownloadFileInfo);
			if (File.Exists(text))
			{
				FileTools.RemoveFile(text);
			}
		}

		// File format: "path|hash|size|crc|finish(1/0)," per entry.
		private void WriteLastDownloadFileInfo()
		{
			string text = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, DownloadModel.LastDownloadFileInfo);
			// PORT?: the start of the try range is not visible in the arm64; the catch (Exception) only deletes the file.
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<string, DownloadModel.FileInfo> item in _downloadFilesInfo)
				{
					stringBuilder.Append(item.Value.path).Append("|").Append(item.Value.hash)
						.Append("|")
						.Append(item.Value.size)
						.Append("|")
						.Append(item.Value.crc)
						.Append("|")
						.Append(item.Value.finish ? 1 : 0)
						.Append(",");
				}
				File.WriteAllText(text, stringBuilder.ToString());
			}
			catch (Exception)
			{
				if (File.Exists(text))
				{
					FileTools.RemoveFile(text);
				}
			}
		}

		private void ReadLastDownloadFileInfo()
		{
			foreach (DownloadModel.FileInfo lastDownloadFileInfo in GetLastDownloadFileInfos())
			{
				DownloadModel.FileInfo value;
				if (!_downloadFilesInfo.TryGetValue(lastDownloadFileInfo.path, out value))
				{
					_downloadFilesInfo.Add(lastDownloadFileInfo.path, lastDownloadFileInfo);
				}
			}
		}

		public override float GetProcess()
		{
			if (_webRequest != null && GetLength() > 0)
			{
				return (float)GetCurrentLength() / (float)GetLength();
			}
			return 0f;
		}

		public override long GetCurrentLength()
		{
			if (_webRequest != null)
			{
				return _localFileLength + (long)_webRequest.downloadedBytes;
			}
			return 0L;
		}

		public override long GetLength()
		{
			return _downloadFileSize;
		}

		public static string UrlPathCombine(params string[] param)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = Singleton<LoginModel>.Ref().resUrl;
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			stringBuilder.Append(text);
			if (param != null)
			{
				for (int i = 0; i < param.Length; i++)
				{
					stringBuilder.Append(param[i]);
					if (i != param.Length - 1)
					{
						stringBuilder.Append("/");
					}
				}
			}
			return stringBuilder.ToString();
		}

		public static List<DownloadModel.FileInfo> GetLastDownloadFileInfos()
		{
			List<DownloadModel.FileInfo> list = new List<DownloadModel.FileInfo>();
			string path = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, DownloadModel.LastDownloadFileInfo);
			if (File.Exists(path))
			{
				string[] array = File.ReadAllText(path).Split(',');
				if (array != null && array.Length >= 1)
				{
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split('|');
						if (array2 != null && array2.Length == 5)
						{
							DownloadModel.FileInfo fileInfo = new DownloadModel.FileInfo();
							fileInfo.path = array2[0];
							fileInfo.hash = array2[1];
							fileInfo.size = long.Parse(array2[2]);
							fileInfo.crc = array2[3];
							fileInfo.finish = int.Parse(array2[4]) == 1;
							list.Add(fileInfo);
						}
					}
				}
			}
			return list;
		}
	}
}

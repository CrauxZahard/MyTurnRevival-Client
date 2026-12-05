// Ported from the 2.1 arm64 build (Game.Manager.Net.DownloadMgr incl. <Execute>d__12, <DownloadAllFiles>d__13,
// <Download>d__14).
// Per file of DownloadModel.FileInfos: GET <LoginModel.resUrl>/Assetbundles/Android/<path> into
// persistentDataPath/Assetbundles/Android/<path>.tmp (MyDownloadHandler; resumed with a Range header), renamed to <path>
// when complete, then checked against the crc column (md5). Progress of unfinished files is kept in
// .../Assetbundles/Android/LastDownloadFileInfo. At the end updateFiles.tmp becomes updateFiles and PlayerPrefs
// "ResVersion" = LoginModel.resVersion.
// REVIVAL (download speed; same screen, callbacks, files and progress numbers): the original fetched one file at a time
// (each costing a request plus a few frames, ~4000 files), rewrote the whole LastDownloadFileInfo twice per file and read
// every file back for its md5. Here up to Parallel files download at once (finished ones are picked up every frame),
// LastDownloadFileInfo is written at most once a second (and on every stop, error and the end), the md5 is taken while
// the data arrives (MyDownloadHandler.Md5), a failed request is retried before the original error dialog appears, a file
// that fails its check is fetched once more from scratch (this also covers a server that answers a Range request with
// the whole file), and a leftover .tmp without a resume record is deleted instead of appended to.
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
		// REVIVAL: files downloaded at the same time, and attempts per file before the error dialog
		private const int Parallel = 6;

		private const int Attempts = 3;

		private class Transfer
		{
			public DownloadModel.FileInfo info;

			public string tmpPath;

			public UnityWebRequest request;

			public MyDownloadHandler handler;

			public int attempt;
		}

		private readonly List<Transfer> _active = new List<Transfer>();

		private Coroutine _coroutine;

		private MonoBehaviour _obj;

		private Dictionary<string, DownloadModel.FileInfo> _downloadFilesInfo;

		private int _timeOut;

		private int _totalDownloadFileNum;

		private int _totalLeftDownloadFileNum;

		private long _downloadFileSize;

		private long _localFileLength;

		private bool _started;

		private bool _infoDirty;

		private float _infoWrittenAt;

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
				float t0 = Time.realtimeSinceStartup;
				_localFileLength = 0L;
				_downloadFileSize = DownloadModel.GetUpdateFileSize(updateFiles);
				_totalDownloadFileNum = updateFiles.Count;
				_totalLeftDownloadFileNum = updateFiles.Count;
				// a copy: finished files leave updateFiles (UpdateLastDownloadFileInfo), as in the original
				Queue<DownloadModel.FileInfo> queue = new Queue<DownloadModel.FileInfo>(updateFiles);
				while (queue.Count > 0 || _active.Count > 0)
				{
					if (IsStop)
					{
						WriteLastDownloadFileInfo();
						yield break;
					}
					while (_active.Count < Parallel && queue.Count > 0)
					{
						Begin(new Transfer { info = queue.Dequeue() }, callback);
					}
					yield return null;
					for (int i = _active.Count - 1; i >= 0; i--)
					{
						Transfer t = _active[i];
						if (!t.request.isDone)
						{
							continue;
						}
						_active.RemoveAt(i);
						if (!Complete(t, callback))
						{
							WriteLastDownloadFileInfo();
							yield break;
						}
					}
					if (_infoDirty && Time.realtimeSinceStartup - _infoWrittenAt > 1f)
					{
						WriteLastDownloadFileInfo();
					}
				}
				Debug.LogFormat("DownloadAllFiles: {0} files, {1} in {2:0.0} s", _totalDownloadFileNum,
					DownloadModel.GetByteStr(_downloadFileSize), Time.realtimeSinceStartup - t0);
			}
			else if (callback != null)
			{
				callback(DownloadModel.Status.NotUpgrade, string.Empty);
			}
			DownloadFinish(callback);
			Destroy();
		}

		// Starts (or restarts) one file: resumes its .tmp when LastDownloadFileInfo says it was begun with the same hash.
		private void Begin(Transfer t, Action<DownloadModel.Status, string> callback)
		{
			DownloadModel.FileInfo fileInfo = t.info;
			t.tmpPath = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, fileInfo.path + ".tmp");
			long localFileLength = GetLocalFileLength(fileInfo, t.tmpPath);
			if (localFileLength <= 0 || localFileLength >= fileInfo.size)
			{
				// nothing to resume: a leftover .tmp would otherwise be appended to
				localFileLength = 0L;
				if (File.Exists(t.tmpPath))
				{
					FileTools.RemoveFile(t.tmpPath);
				}
			}
			t.request = UnityWebRequest.Get(UrlPathCombine(AssetBundleModel.PlatformPath, fileInfo.path));
			t.request.timeout = _timeOut;
			t.handler = new MyDownloadHandler(t.request, t.tmpPath, 262144);
			t.request.downloadHandler = t.handler;
			UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Start);
			if (localFileLength > 0)
			{
				_localFileLength += localFileLength;
				t.request.SetRequestHeader("Range", "bytes=" + localFileLength + "-");
			}
			callback?.Invoke(DownloadModel.Status.DownloadStart, string.Empty);
			t.request.SendWebRequest();
			_started = true;
			_active.Add(t);
		}

		// A finished request: true to go on, false after an error the player has to answer (the original's dialogs).
		private bool Complete(Transfer t, Action<DownloadModel.Status, string> callback)
		{
			callback?.Invoke(DownloadModel.Status.DownloadEnd, string.Empty);
			DownloadModel.FileInfo fileInfo = t.info;
			UnityWebRequest req = t.request;
			MyDownloadHandler handler = t.handler;
			string finalPath = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, fileInfo.path);
			bool ioError = handler.isError;
			string ioMessage = handler.error;
			bool networkError = req.result == UnityWebRequest.Result.ConnectionError || req.result == UnityWebRequest.Result.DataProcessingError;
			bool protocolError = req.result == UnityWebRequest.Result.ProtocolError;
			long responseCode = req.responseCode;
			string netMessage = networkError ? req.error : string.Format("responseCode:{0}", responseCode);
			ulong downloaded = req.downloadedBytes;
			string md5 = handler.Md5;
			handler.Dispose();
			req.Dispose();
			if (ioError)
			{
				// the disk (full, not writable): the original's IO dialog
				Debug.LogWarningFormat("Download {0}: {1}", fileInfo.path, ioMessage);
				LoginController.LoginLog(607, ioMessage);
				FileTools.RemoveFile(t.tmpPath);
				UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Remove);
				Fail(callback, DownloadModel.Status.IOError, ioMessage);
				return false;
			}
			if (networkError || protocolError)
			{
				Debug.LogWarningFormat("Download {0} (attempt {1}): {2}", fileInfo.path, t.attempt + 1, netMessage);
				if (protocolError)
				{
					// an error page is not the file: drop what was written (the handler renames completed content)
					RemoveFile(t.tmpPath);
					RemoveFile(finalPath);
					UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Remove);
				}
				else
				{
					UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Fail);   // resumed on the next attempt
				}
				if (++t.attempt < Attempts)
				{
					Begin(t, callback);
					return true;
				}
				LoginController.LoginLog(607, networkError ? networkError.ToString() : responseCode.ToString());
				Fail(callback, DownloadModel.Status.Error, netMessage);
				return false;
			}
			bool ok = File.Exists(finalPath) && (md5 ?? FileTools.GetMD5(finalPath)) == fileInfo.crc;
			if (ok)
			{
				_localFileLength += (long)downloaded;
				UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Finish);
				_totalLeftDownloadFileNum = (_totalLeftDownloadFileNum < 2) ? 1 : (_totalLeftDownloadFileNum - 1);
				return true;
			}
			Debug.LogWarningFormat("Download {0}: md5 check failed (attempt {1})", fileInfo.path, t.attempt + 1);
			RemoveFile(finalPath);
			UpdateLastDownloadFileInfo(fileInfo, DownloadModel.FileInfoType.Remove);   // the next attempt starts from scratch
			if (++t.attempt < Attempts)
			{
				Begin(t, callback);
				return true;
			}
			LoginController.LoginLog(607, "FileCheckError, " + fileInfo.path);
			Fail(callback, DownloadModel.Status.FileCheckError, fileInfo.path);
			return false;
		}

		// The original's error path: report once, stop everything. Files still in flight keep their .tmp and resume record.
		private void Fail(Action<DownloadModel.Status, string> callback, DownloadModel.Status status, string info)
		{
			foreach (Transfer t in _active)
			{
				UpdateLastDownloadFileInfo(t.info, DownloadModel.FileInfoType.Fail);
			}
			callback?.Invoke(status, info);
			StopDownload();
		}

		private static void RemoveFile(string path)
		{
			if (File.Exists(path))
			{
				FileTools.RemoveFile(path);
			}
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
			if (_active.Count > 0)
			{
				foreach (Transfer t in _active)
				{
					t.request.Abort();
					t.handler.Dispose();
					t.request.Dispose();
				}
				_active.Clear();
				WriteLastDownloadFileInfo();
			}
			if (_started)
			{
				IsStop = true;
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
				return FileTools.GetFileLength(path);
			}
			return 0L;
		}

		// REVIVAL: marks LastDownloadFileInfo for writing (the download loop writes it at most once a second; stops,
		// errors and the end write it at once) instead of rewriting the whole file on every change.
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
			else if (ty != DownloadModel.FileInfoType.Remove)
			{
				_downloadFilesInfo.Add(fileInfo.path, fileInfo);
			}
			_infoDirty = true;
		}

		private void RemoveLastDownloadFileInfo()
		{
			string text = Path.Combine(DownloadModel.LocalPathBase, AssetBundleModel.PlatformPath, DownloadModel.LastDownloadFileInfo);
			if (File.Exists(text))
			{
				FileTools.RemoveFile(text);
			}
			_infoDirty = false;
		}

		// File format: "path|hash|size|crc|finish(1/0)," per entry.
		private void WriteLastDownloadFileInfo()
		{
			_infoDirty = false;
			_infoWrittenAt = Time.realtimeSinceStartup;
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
			if (_started && GetLength() > 0)
			{
				return (float)GetCurrentLength() / (float)GetLength();
			}
			return 0f;
		}

		public override long GetCurrentLength()
		{
			if (!_started)
			{
				return 0L;
			}
			long inFlight = 0L;
			foreach (Transfer t in _active)
			{
				inFlight += (long)t.request.downloadedBytes;
			}
			return _localFileLength + inFlight;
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

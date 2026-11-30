// Ported from the 2.1 arm64 build (Game.Manager.Net.DownloadModel incl. FileInfo, <>c__DisplayClass17_0). All methods ported.
using System.Collections.Generic;
using Game.Model;
using Tools;
using UnityEngine;

namespace Game.Manager.Net
{
	public class DownloadModel : BaseModel
	{
		public enum Status
		{
			Error = -1,
			DownloadStart = 1,
			DownloadEnd = 2,
			UnZipStart = 3,
			UnZipEnd = 4,
			UpgradeApp = 5,
			UpgradeRes = 6,
			NotUpgrade = 7,
			DownloadAllFinish = 8,
			UnZipError = 9,
			FileCheckError = 10,
			IOError = 11
		}

		public class FileInfo
		{
			public string path;

			public string hash;

			public string crc;

			public long size;

			public bool finish;
		}

		public enum FileInfoType
		{
			Start = 0,
			Finish = 1,
			Fail = 2,
			Remove = 3
		}

		private List<FileInfo> _fileInfos;

		public static string LocalPathBase = Application.persistentDataPath;

		public static string VersionFileName = "updateFiles";

		public static string LastDownloadFileInfo = "LastDownloadFileInfo";

		public bool UpgradeResFinish;

		public List<FileInfo> FileInfos
		{
			get
			{
				return _fileInfos;
			}
			set
			{
				Clear();
				_fileInfos = value;
			}
		}

		public DownloadModel()
		{
			if (_fileInfos == null)
			{
				_fileInfos = new List<FileInfo>();
			}
		}

		public void Clear()
		{
			_fileInfos.Clear();
		}

		public static string GetObbName(string suffix)
		{
			return string.Format("main_{0}_{1}_{2}_{3}.{4}", AppInfo.ApplicationIdentifier, AppInfo.BundleVersion, AppInfo.SvnVersion, "Android", suffix);
		}

		public static string GetVersionMd5File()
		{
			string text = "obb" + AppInfo.ApplicationIdentifier + AppInfo.BundleVersion + AppInfo.SvnVersion;
			string mD5ByString = FileTools.GetMD5ByString(text);
			Debug.Log("GetVersionMd5File fileName:" + text + ", fileNameMd5:" + mD5ByString);
			return mD5ByString;
		}

		public static string GetVersionMd5FilePath()
		{
			string text = LocalPathBase + "/Assetbundles/" + GetVersionMd5File();
			Debug.Log("GetVersionMd5FilePath :" + text);
			return text;
		}

		public static string GetByteStr(long size)
		{
			if (size > 1073741824)
			{
				return string.Format("{0:N2}GB", (float)size / 1073741824f);
			}
			if (size > 1048576)
			{
				return string.Format("{0:N2}MB", (float)size / 1048576f);
			}
			return string.Format("{0:N2}KB", (float)size / 1024f);
		}

		public static long GetUpdateFileSize(List<FileInfo> fileInfos)
		{
			if (fileInfos == null)
			{
				return 0L;
			}
			long size = 0L;
			fileInfos.ForEach(delegate(FileInfo f)
			{
				size += f.size;
			});
			return size;
		}
	}
}

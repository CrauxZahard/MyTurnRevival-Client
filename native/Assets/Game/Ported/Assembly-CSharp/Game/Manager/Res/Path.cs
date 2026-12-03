// Ported from the 2.1 arm64 build (Game.Manager.Res.Path). All methods ported, incl. the .cctor (PATH_DYNAMIC).
using System.IO;
using UnityEngine;

namespace Game.Manager.Res
{
	public class Path
	{
		private static readonly string PATH_DYNAMIC = Application.streamingAssetsPath + "/Assetbundles/Android/";

		public static string QueryFullDirector(string path)
		{
			if (Directory.Exists(PATH_DYNAMIC + path))
			{
				return PATH_DYNAMIC + path;
			}
			return null;
		}

		public static string QueryFullFile(string path)
		{
			Debug.Log("path~~:=" + PATH_DYNAMIC + path);
			if (File.Exists(PATH_DYNAMIC + path))
			{
				return PATH_DYNAMIC + path;
			}
			return null;
		}

		public static string GetDynamicPath(string path)
		{
			return PATH_DYNAMIC + path;
		}

		public static string GetShortPath(string path)
		{
			if (path.Substring(0, PATH_DYNAMIC.Length) == PATH_DYNAMIC)
			{
				return path.Substring(PATH_DYNAMIC.Length);
			}
			return null;
		}

		public static string GetFileDirector(string fullName)
		{
			int num = fullName.LastIndexOf('/');
			if (num != -1)
			{
				return fullName.Substring(0, num);
			}
			return fullName;
		}

		public static string GetFileExtName(string fullName)
		{
			return fullName.Substring(fullName.LastIndexOf('.') + 1);
		}

		public static string GetFileName(string fullName)
		{
			return fullName.Substring(fullName.LastIndexOf('/') + 1);
		}
	}
}

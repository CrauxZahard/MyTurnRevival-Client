// Ported from the 2.1 arm64 build (Function). All methods ported: build helpers (command-line "project-..." args into
// CommandLineArgs, project/obb names, folder delete/copy). Nothing in the game calls them.
using System;
using System.IO;

public class Function
{
	public static string ProjectName
	{
		get
		{
			return string.Format("{0}_{1}_{2}_{3}", "Project-C", CommandLineArgs.CHANNEL, CommandLineArgs.VERSION, CommandLineArgs.SVN_VERSION);
		}
	}

	public static void InitCommandLineArgs()
	{
		string channel = "unkown";
		string version = "1.0.0";
		string unpack = "0";
		string svnVersion = "0";
		string pkgName = "com.zxhd.projectc";
		string usingSdk = "0";
		string sdkArea = "";
		string buildType = "debug";
		string obb = "0";
		string loginUrl = "47.106.241.184";
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			string text = commandLineArgs[i];
			if (text.StartsWith("project"))
			{
				string[] array = text.Split("-"[0]);
				channel = array[1];
				version = array[2];
				unpack = array[3];
				svnVersion = array[4];
				pkgName = array[5];
				usingSdk = array[6];
				sdkArea = array[7];
				buildType = array[8];
				obb = array[9];
				loginUrl = array[10];
				break;
			}
		}
		CommandLineArgs.CHANNEL = channel;
		CommandLineArgs.PKG_NAME = pkgName;
		CommandLineArgs.SVN_VERSION = int.Parse(svnVersion);
		CommandLineArgs.UNPACK = int.Parse(unpack);
		CommandLineArgs.VERSION = version;
		CommandLineArgs.USING_SDK = int.Parse(usingSdk) > 0;
		CommandLineArgs.SDK_AREA = sdkArea;
		CommandLineArgs.BUILD_TYPE = buildType;
		CommandLineArgs.OBB = obb;
		CommandLineArgs.LOGIN_URL = loginUrl;
	}

	public static void DeleteFolder(string dir)
	{
		if (!Directory.Exists(dir))
		{
			return;
		}
		string[] fileSystemEntries = Directory.GetFileSystemEntries(dir);
		foreach (string text in fileSystemEntries)
		{
			if (File.Exists(text))
			{
				FileInfo fileInfo = new FileInfo(text);
				if (fileInfo.Attributes.ToString().IndexOf("ReadOnly") != -1)
				{
					fileInfo.Attributes = FileAttributes.Normal;
				}
				File.Delete(text);
			}
			else
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				if (directoryInfo.GetFiles().Length != 0)
				{
					DeleteFolder(directoryInfo.FullName);
				}
				Directory.Delete(text);
			}
		}
	}

	public static void CopyDirectory(string sourcePath, string destinationPath)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(sourcePath);
		Directory.CreateDirectory(destinationPath);
		FileSystemInfo[] fileSystemInfos = directoryInfo.GetFileSystemInfos();
		foreach (FileSystemInfo fileSystemInfo in fileSystemInfos)
		{
			string text = Path.Combine(destinationPath, fileSystemInfo.Name);
			if (fileSystemInfo is FileInfo)
			{
				File.Copy(fileSystemInfo.FullName, text);
				continue;
			}
			Directory.CreateDirectory(text);
			CopyDirectory(fileSystemInfo.FullName, text);
		}
	}

	public static string GetObbNameForBuild(string packageName, string target)
	{
		return string.Format("main_{0}_{1}_{2}_{3}.zip", packageName, CommandLineArgs.VERSION, CommandLineArgs.SVN_VERSION, target);
	}
}

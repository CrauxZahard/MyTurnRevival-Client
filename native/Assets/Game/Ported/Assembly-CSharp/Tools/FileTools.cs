// Ported from the 2.1 arm64 IL2CPP code (Tools.FileTools incl. <>c__DisplayClass8_0 lambdas of CopyFolder). All methods ported;
// PORT?: the logged member of caught IOExceptions (vtable slot 7 = StackTrace) and the catch type of CopyFile.
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Tools
{
	public class FileTools
	{
		public static long GetFileLength(string filePath)
		{
			long length = 0L;
			try
			{
				if (File.Exists(filePath))
				{
					using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
					{
						length = fileStream.Length;
					}
				}
				else
				{
					Debug.LogWarningFormat("file not found:{0}", filePath);
				}
			}
			catch (Exception message)
			{
				length = 0L;
				Debug.LogWarning(message);
			}
			return length;
		}

		public static bool ReNameFile(string filePath, string newFilePath)
		{
			try
			{
				if (File.Exists(filePath))
				{
					FileInfo fileInfo = new FileInfo(filePath);
					FileInfo newFileInfo = new FileInfo(newFilePath);
					if (!Directory.Exists(newFileInfo.DirectoryName))
					{
						Directory.CreateDirectory(newFileInfo.DirectoryName);
					}
					fileInfo.MoveTo(newFilePath);
					return true;
				}
				Debug.LogWarningFormat("file not found:{0}", filePath);
			}
			catch (IOException ex)
			{
				// PORT?: virtual slot 7 of Exception = get_StackTrace (Message would be slot 5)
				Debug.LogWarning(ex.StackTrace);
			}
			return false;
		}

		public static bool ReNameDir(string dirPath, string newDirPath)
		{
			try
			{
				if (Directory.Exists(dirPath))
				{
					new DirectoryInfo(dirPath).MoveTo(newDirPath);
					return true;
				}
				Debug.LogWarningFormat("dir not found:{0}", dirPath);
			}
			catch (IOException ex)
			{
				// PORT?: slot 7 = StackTrace, see ReNameFile
				Debug.LogWarning(ex.StackTrace);
			}
			return false;
		}

		public static bool CopyFile(string filePath, string destFileName)
		{
			bool result = false;
			try
			{
				if (File.Exists(filePath))
				{
					FileInfo fileInfo = new FileInfo(filePath);
					FileInfo destFileInfo = new FileInfo(destFileName);
					if (!Directory.Exists(destFileInfo.DirectoryName))
					{
						Directory.CreateDirectory(destFileInfo.DirectoryName);
					}
					result = true;
					fileInfo.CopyTo(destFileName, true);
				}
				else
				{
					Debug.LogWarningFormat("file not found:{0}", filePath);
				}
			}
			catch (IOException ex) // PORT?: the catch type is loaded by an outlined stub; IOException like the sibling methods
			{
				result = false;
				// PORT?: slot 7 = StackTrace, see ReNameFile
				Debug.LogWarning(ex.StackTrace);
			}
			return result;
		}

		public static bool RemoveFile(string filePath)
		{
			try
			{
				if (File.Exists(filePath))
				{
					File.Delete(filePath);
					return true;
				}
				Debug.LogWarningFormat("file not found:{0}", filePath);
			}
			catch (IOException ex)
			{
				// PORT?: slot 7 = StackTrace, see ReNameFile
				Debug.LogWarning(ex.StackTrace);
			}
			return false;
		}

		public static string GetMD5(string fileName)
		{
			try
			{
				FileStream fileStream = new FileStream(fileName, FileMode.Open);
				byte[] hash = new MD5CryptoServiceProvider().ComputeHash(fileStream);
				fileStream.Close();
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < hash.Length; i++)
				{
					stringBuilder.Append(hash[i].ToString("x2"));
				}
				return stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				throw new Exception("GetMD5HashFromFile() fail,error:" + ex.Message);
			}
		}

		public static string GetMD5ByString(string text)
		{
			try
			{
				MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
				byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(text));
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < hash.Length; i++)
				{
					stringBuilder.Append(hash[i].ToString("x2"));
				}
				return stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				throw new Exception("GetMD5ByString() fail,error:" + ex.Message);
			}
		}

		public static bool TouchFile(string filePath, string text)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				return false;
			}
			File.WriteAllText(filePath, text);
			return true;
		}

		public static void CopyFolder(string sourcePath, string destPath)
		{
			try
			{
				if (Directory.Exists(sourcePath))
				{
					if (!Directory.Exists(destPath))
					{
						Directory.CreateDirectory(destPath);
					}
					new List<string>(Directory.GetFiles(sourcePath)).ForEach(delegate(string c)
					{
						string destFileName = Path.Combine(new string[2] { destPath, Path.GetFileName(c) });
						File.Copy(c, destFileName, true);
					});
					new List<string>(Directory.GetDirectories(sourcePath)).ForEach(delegate(string c)
					{
						string destDir = Path.Combine(new string[2] { destPath, Path.GetFileName(c) });
						CopyFolder(c, destDir);
					});
				}
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
	}
}

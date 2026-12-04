// Ported from the 2.1 arm64 build (Game.Manager.Net.MyDownloadHandler). All methods ported.
// Writes the response into _localFilePath (DownloadMgr passes "<file>.tmp"), appending to what is already there (resume),
// and renames it to the name without ".tmp" when the content is complete.
using System;
using System.IO;
using Tools;
using UnityEngine;
using UnityEngine.Networking;

namespace Game.Manager.Net
{
	public class MyDownloadHandler : DownloadHandlerScript
	{
		private int _contentLength;

		private int _received;

		private FileStream _stream;

		private string _localFilePath;

		public bool isError;

		public string error;

		private UnityWebRequest _webRequest;

		public int contentLength
		{
			get
			{
				if (_received <= _contentLength)
				{
					return _contentLength;
				}
				return _received;
			}
		}

		// PORT?: fileShare is not used (the FileStream is opened with the 3-argument constructor).
		public MyDownloadHandler(UnityWebRequest webRequest, string localFilePath, int bufferSize = 1048576, FileShare fileShare = FileShare.ReadWrite)
			: base(new byte[bufferSize])
		{
			_webRequest = webRequest;
			_localFilePath = localFilePath;
			string directoryName = Path.GetDirectoryName(localFilePath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			_contentLength = -1;
			_stream = new FileStream(localFilePath, FileMode.OpenOrCreate, FileAccess.Write);
			_received = (_stream.Length > 0) ? ((int)_stream.Length) : 0;
			if (_received > 0)
			{
				_stream.Seek(_stream.Length, SeekOrigin.Begin);
			}
		}

		protected override float GetProgress()
		{
			int num = contentLength;
			if (num <= 0)
			{
				return 0f;
			}
			return Mathf.Clamp01((float)_received / (float)num);
		}

		// The original overrides ReceiveContentLength(int), which Unity 6 only reaches through the default
		// ReceiveContentLengthHeader(ulong) (and marks obsolete): the same body on the current callback.
		protected override void ReceiveContentLengthHeader(ulong contentLengthHeader)
		{
			int contentLength = (int)contentLengthHeader;
			if (_stream != null)
			{
				contentLength += (int)_stream.Length;
			}
			_contentLength = contentLength;
		}

		protected override bool ReceiveData(byte[] data, int dataLength)
		{
			try
			{
				if (data == null || data.Length <= 0)
				{
					Debug.Log("ReceiveData - received a null/empty buffer");
					return false;
				}
				_received += dataLength;
				_stream.Write(data, 0, dataLength);
				_stream.Flush();
				return true;
			}
			catch (Exception ex)
			{
				isError = true;
				FormatError(ex.ToString());
				CloseStream();
				base.Dispose();
				_webRequest.Abort();
				return false;
			}
		}

		private void FormatError(string e)
		{
			error = e.ToLower().Contains("Disk full".ToLower()) ? "Disk full" : e;
		}

		public long GetContentLength()
		{
			return _contentLength;
		}

		protected override void CompleteContent()
		{
			CloseStream();
			ReName();
		}

		public new void Dispose()
		{
			CloseStream();
			base.Dispose();
		}

		private void CloseStream()
		{
			try
			{
				if (_stream != null)
				{
					_stream.Close();
					_stream.Dispose();
					_stream = null;
				}
			}
			catch (Exception ex)
			{
				isError = true;
				FormatError(ex.ToString());
			}
		}

		private void ReName()
		{
			string text = _localFilePath;
			if (_localFilePath.EndsWith(".tmp"))
			{
				text = _localFilePath.Substring(0, _localFilePath.LastIndexOf('.'));
			}
			if (File.Exists(text))
			{
				FileTools.RemoveFile(text);
			}
			if (FileTools.ReNameFile(_localFilePath, text))
			{
				_localFilePath = text;
			}
		}
	}
}

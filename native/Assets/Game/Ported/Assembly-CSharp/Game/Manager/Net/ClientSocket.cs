// Ported: all (from the 2.1 arm64 build). Nothing left PORT? except the exception member logged by GetIPType/GetIPAddress.
// Threading: OnConnect/OnRead/the send callback run on .NET socket threads and call _onResult there (as the original);
// PBNetMgr is what moves results to the main thread.
using System;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using Game.Manager;
using UnityEngine;

namespace Game.Manager.Net
{
	public class ClientSocket
	{
		private enum ADDRESSFAM
		{
			IPv4 = 0,
			IPv6 = 1
		}

		public enum EStatus
		{
			CONN_OK = 0,
			CONN_ERR = 1,
			CONN_TIMEOUT = 2,
			SEND_BEG = 3,
			SEND_END = 4,
			SEND_ERR = 5,
			RECV_END = 6,
			RECV_ERR = 7
		}

		public delegate void OnResult(EStatus status, byte[] buffer);

		public class StateObject
		{
			public TcpClient client;

			public NetworkStream socketStream;

			public StateObject(TcpClient pclient, NetworkStream psocketStream)
			{
				client = pclient;
				socketStream = psocketStream;
			}
		}

		public static readonly int CONN_TIMEOUT = 60;

		public static readonly int SEND_TIMEOUT = 1000;

		public static readonly int RECV_TIMEOUT = 3000;

		public static readonly int SEND_BUFFER_SIZE = 16384;

		public static readonly int RECV_BUFFER_SIZE = 1048576;

		public static readonly int PACK_SIZE = 4;

		private int _rstorage;

		private OnResult _onResult;

		private TcpClient _tcpClient;

		private readonly byte[] _rbuffer = new byte[RECV_BUFFER_SIZE];

		public void Connect(string host, int port, OnResult onResult)
		{
			int socketConnTimeout = 0;
			CloseSocket();
			_rstorage = 0;
			_onResult = onResult;
			string server = CreateSocket(host);
			int.TryParse(LoadConfigMgr.GetGlobalConfig("socketConnTimeout").value, out socketConnTimeout);
			Debug.LogWarning(string.Format("socket connect 111 host:{0}, port:{1}, socketConnTimeout:{2}", host, port, socketConnTimeout));
			IAsyncResult ar = _tcpClient.BeginConnect(server, port, OnConnect, _tcpClient);
			// Blocks the caller (main thread) until connected or timed out, as the original does.
			bool success = ar.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(socketConnTimeout));
			Debug.LogWarning(string.Format("socket connect 222 host:{0}, port:{1} {2}", host, port, success));
			if (!success)
			{
				CloseSocket();
				_onResult(EStatus.CONN_TIMEOUT, null);
				throw new Exception("Failed to connect.");
			}
		}

		private void OnConnect(IAsyncResult ar)
		{
			TcpClient tcpClient = ar.AsyncState as TcpClient;
			if (tcpClient == null)
			{
				return;
			}
			TcpClient validConn = _tcpClient;
			if (tcpClient.Client == null)
			{
				return;
			}
			try
			{
				tcpClient.EndConnect(ar);
				if (tcpClient != validConn)
				{
					Debug.LogWarning("validConn CloseSocket.....");
					tcpClient.Close();
				}
				if (tcpClient.Connected)
				{
					Debug.LogWarning("socket connect success");
					_onResult(EStatus.CONN_OK, null);
					RecvMessage();
				}
				else
				{
					Debug.LogWarning("socket connect fail");
					_onResult(EStatus.CONN_ERR, null);
				}
			}
			catch (Exception ex)
			{
				if (tcpClient != validConn)
				{
					tcpClient.Close();
					return;
				}
				Debug.LogWarning("socket connect fail, " + ex.ToString());
				_onResult(EStatus.CONN_ERR, null);
			}
		}

		public void CloseSocket()
		{
			if (_tcpClient != null)
			{
				_tcpClient.Close();
				_tcpClient = null;
				Debug.LogWarning("CloseSocket.....");
			}
		}

		private string CreateSocket(string server)
		{
			string newServerIp = "";
			AddressFamily IPType = AddressFamily.InterNetwork;
			int socketRecvTimeout = 0;
			if (IsIPAddress(server))
			{
				GetIPType(server, out newServerIp, out IPType);
				newServerIp = string.IsNullOrEmpty(newServerIp) ? server : newServerIp;
			}
			else
			{
				newServerIp = GetIPAddress(server, ADDRESSFAM.IPv6);
				if (string.IsNullOrEmpty(newServerIp))
				{
					newServerIp = GetIPAddress(server, ADDRESSFAM.IPv4);
				}
				else
				{
					IPType = AddressFamily.InterNetworkV6;
				}
				if (string.IsNullOrEmpty(newServerIp))
				{
					Debug.LogWarningFormat("Can't get IP address", Array.Empty<object>());
					// The original returns the host unchanged without creating a TcpClient (Connect then throws on it).
					return server;
				}
			}
			int.TryParse(LoadConfigMgr.GetGlobalConfig("socketRecvTimeout").value, out socketRecvTimeout);
			Debug.LogFormat("Connecting to {0}, protocol {1}, socketRecvTimeout:{2}", newServerIp, IPType, socketRecvTimeout);
			TcpClient tcpClient = new TcpClient(IPType);
			tcpClient.ReceiveTimeout = socketRecvTimeout * 1000;
			tcpClient.SendTimeout = SEND_TIMEOUT;
			tcpClient.NoDelay = true;
			tcpClient.ExclusiveAddressUse = true;
			tcpClient.LingerState = new LingerOption(true, 0);
			tcpClient.ReceiveBufferSize = RECV_BUFFER_SIZE;
			tcpClient.SendBufferSize = SEND_BUFFER_SIZE;
			_tcpClient = tcpClient;
			return newServerIp;
		}

		public bool IsConnected()
		{
			if (_tcpClient != null)
			{
				return _tcpClient.Connected;
			}
			return false;
		}

		public void SendMessage(byte[] protoBuff)
		{
			if (_tcpClient != null && _tcpClient.Connected && _tcpClient.GetStream().CanWrite)
			{
				_onResult(EStatus.SEND_BEG, null);
				NetworkStream stream = _tcpClient.GetStream();
				stream.BeginWrite(protoBuff, 0, protoBuff.Length, delegate(IAsyncResult ar)
				{
					// <SendMessage>b__14_0
					try
					{
						// The original reads AsyncState and never calls EndWrite.
						object state = ar.AsyncState;
						_onResult(EStatus.SEND_END, null);
					}
					catch (Exception ex)
					{
						Debug.LogWarningFormat("SendMessage error.......", ex);
						_onResult(EStatus.SEND_ERR, null);
					}
				}, stream);
			}
		}

		private void RecvMessage()
		{
			if (_tcpClient != null && _tcpClient.GetStream().CanRead)
			{
				NetworkStream stream = _tcpClient.GetStream();
				stream.BeginRead(_rbuffer, _rstorage, RECV_BUFFER_SIZE - _rstorage, OnRead, new StateObject(_tcpClient, stream));
			}
		}

		private void OnRead(IAsyncResult ar)
		{
			StateObject stateObject = ar.AsyncState as StateObject;
			if (stateObject == null)
			{
				return;
			}
			TcpClient client = stateObject.client;
			if (client == null || !client.Connected)
			{
				return;
			}
			NetworkStream socketStream = stateObject.socketStream;
			TcpClient validConn = _tcpClient;
			try
			{
				int num = socketStream.EndRead(ar);
				if (num > 0)
				{
					_rstorage += num;
					PackMessage();
					RecvMessage();
				}
				else if (client != validConn)
				{
					socketStream.Close();
					client.Close();
				}
				else
				{
					_onResult(EStatus.RECV_ERR, null);
				}
			}
			catch (Exception message)
			{
				if (client != validConn)
				{
					socketStream.Close();
					client.Close();
					return;
				}
				Debug.LogWarning(message);
				_onResult(EStatus.RECV_ERR, null);
			}
		}

		private void PackMessage()
		{
			// Frame: [int32 big-endian length including these 4 bytes][body]; each body goes out as RECV_END.
			int offset = 0;
			int remain;
			while (true)
			{
				int packlen;
				if (_rstorage - offset < PACK_SIZE)
				{
					packlen = 0;
				}
				else
				{
					packlen = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(_rbuffer, offset));
					if (packlen > RECV_BUFFER_SIZE)
					{
						Debug.LogWarningFormat("packlen > RECV_BUFFER_SIZE, packlen == {0}", packlen);
					}
				}
				remain = _rstorage - offset;
				if (packlen < 1 || remain < packlen)
				{
					break;
				}
				byte[] array = new byte[packlen - 4];
				Array.Copy(_rbuffer, offset + 4, array, 0, packlen - 4);
				offset += packlen;
				_onResult(EStatus.RECV_END, array);
			}
			_rstorage = remain;
			Array.Copy(_rbuffer, offset, _rbuffer, 0, remain);
		}

		private string GetIPv6(string host)
		{
			// The iOS native IPv6 lookup is compiled out on this build: always "host&&ipv4".
			return host + "&&ipv4";
		}

		private void GetIPType(string serverIp, out string newServerIp, out AddressFamily IPType)
		{
			IPType = AddressFamily.InterNetwork;
			newServerIp = serverIp;
			try
			{
				string iPv = GetIPv6(serverIp);
				if (!string.IsNullOrEmpty(iPv))
				{
					string[] array = Regex.Split(iPv, "&&");
					if (array != null && array.Length >= 2 && array[1] == "ipv6")
					{
						newServerIp = array[0];
						IPType = AddressFamily.InterNetworkV6;
					}
				}
			}
			catch (Exception ex)
			{
				// PORT?: virtual slot 5 of Exception; taken as Message.
				Debug.LogWarningFormat("GetIPv6 error: {0}", ex.Message);
			}
		}

		private string GetIPAddress(string hostName, ADDRESSFAM AF)
		{
			if (AF == ADDRESSFAM.IPv6 && !Socket.OSSupportsIPv6)
			{
				return null;
			}
			if (string.IsNullOrEmpty(hostName))
			{
				return null;
			}
			string result = "";
			try
			{
				IPAddress[] addressList = Dns.GetHostEntry(hostName).AddressList;
				for (int i = 0; i < addressList.Length; i++)
				{
					IPAddress iPAddress = addressList[i];
					switch (AF)
					{
					case ADDRESSFAM.IPv4:
						if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
						{
							result = iPAddress.ToString();
						}
						break;
					case ADDRESSFAM.IPv6:
						if (iPAddress.AddressFamily == AddressFamily.InterNetworkV6)
						{
							result = iPAddress.ToString();
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				// PORT?: virtual slot 5 of Exception; taken as Message.
				Debug.LogWarningFormat("GetIPAddress error: {0}", ex.Message);
			}
			return result;
		}

		private bool IsIPAddress(string data)
		{
			return Regex.Match(data, "\\b\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\b").Success;
		}
	}
}

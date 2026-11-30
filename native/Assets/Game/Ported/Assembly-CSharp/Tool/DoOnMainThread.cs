// Ported: all (incl. <>c__DisplayClass4_0 -> lambda, .cctor). Nothing left PORT?.
using System;
using System.Collections.Concurrent;
using Game.Manager;
using Tools;
using UnityEngine;

namespace Tool
{
	public class DoOnMainThread : MonoBehaviour
	{
		public static readonly ConcurrentQueue<Action> ExecuteOnMainThread = new ConcurrentQueue<Action>();

		private static int _cmdID;

		private static bool _isShowNetWorkLoading;

		public void Update()
		{
			while (ExecuteOnMainThread.Count > 0)
			{
				Action action = null;
				ExecuteOnMainThread.TryDequeue(out action);
				if (action != null)
				{
					action();
				}
			}
		}

		public static void ShowNetWorkLoading(int cmdID, PBNetMgr.EnumLoadingStyle loadingStyle)
		{
			if (_isShowNetWorkLoading)
			{
				return;
			}
			_cmdID = cmdID;
			_isShowNetWorkLoading = true;
			ExecuteOnMainThread.Enqueue(delegate
			{
				UITools.ShowCommonLoadingIcon(30, loadingStyle);
			});
		}

		public static void HideNetWorkLoading(int recvCmdID)
		{
			if (recvCmdID != 0 && _cmdID == recvCmdID)
			{
				ClearNetWorkInfo();
				UITools.HideCommonLoadingIcon();
			}
		}

		public static void ClearNetWorkInfo()
		{
			_cmdID = 0;
			_isShowNetWorkLoading = false;
		}
	}
}

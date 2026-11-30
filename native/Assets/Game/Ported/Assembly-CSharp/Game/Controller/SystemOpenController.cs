// Ported from the 2.1 arm64 build (Game.Controller.SystemOpenController). All methods ported.
using System;
using System.Collections.Generic;
using System.IO;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using Tools;

namespace Game.Controller
{
	public class SystemOpenController
	{
		private PBNetMgr _pBNetMgr;

		private SystemOpenModel _systemOpenModel;

		public static readonly int PID2301 = 2301;

		public static readonly string ProtRsp2301 = "Rsp2301";

		public static readonly string SystemOpenEvent = "SystemOpenController.SystemOpenEvent";

		public SystemOpenController()
		{
			_pBNetMgr = Singleton<PBNetMgr>.Ref();
			_systemOpenModel = Singleton<SystemOpenModel>.Ref();
			_pBNetMgr.RegMessage(PID2301, OnRsp2301);
		}

		public void OnReq2301(int id, Action<AddField> action = null)
		{
			request2301 request = new request2301();
			request.SystemID = id;
			_pBNetMgr.SendMessage(PID2301, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp2301(AddField extMessage, Stream stream)
		{
			response2301.Parser.ParseFrom(stream);
			UITools.DispatchMessage(ProtRsp2301, Array.Empty<object>());
			return true;
		}

		public bool CheckSystemOpen(SystemOpenModel.EnumSystemID id, bool IsShowTip = true)
		{
			SystemOpenModel.SystemOpen systemOpen = _systemOpenModel.Get(id);
			if (systemOpen != null)
			{
				return systemOpen.isOpen;
			}
			// IsShowTip is not used in the 2.1 build.
			return false;
		}

		public void ExcuteSystemOpen(SystemOpenModel.EnumTriggerLayer triggerLayer)
		{
			// 2.1 passes 0 as arenaSegment.
			List<SystemOpenModel.SystemOpen> systemOpen = _systemOpenModel.GetSystemOpen(triggerLayer, 0);
			if (systemOpen == null || systemOpen.Count == 0)
			{
				return;
			}
			foreach (SystemOpenModel.SystemOpen item in systemOpen)
			{
				UITools.DispatchMessage(SystemOpenEvent + item.id, item);
			}
		}

		public void PlaySystemOpenAnim(SystemOpenModel.SystemOpen systemOpen, Action action)
		{
			if (_systemOpenModel.IsPlayingSystemOpen)
			{
				_systemOpenModel.SystemOpenAnimList.Enqueue(Tuple.Create(systemOpen, action));
				return;
			}
			_systemOpenModel.IsPlayingSystemOpen = true;
			ShowSystemOpenLayer();
			if (action != null)
			{
				action();
			}
		}

		public void PlaySystemOpenAnimFinish()
		{
			_systemOpenModel.IsPlayingSystemOpen = false;
			LayerManager.CloseLayerByName(new Intent(LayerType.Ux_SystemOpenLayer_Prefab));
			if (_systemOpenModel.SystemOpenAnimList.Count != 0 && _systemOpenModel.SystemOpenAnimList.Count >= 1)
			{
				Tuple<SystemOpenModel.SystemOpen, Action> tuple = _systemOpenModel.SystemOpenAnimList.Dequeue();
				PlaySystemOpenAnim(tuple.Item1, tuple.Item2);
			}
		}

		public void ShowSystemOpenLayer()
		{
			Intent intent = new Intent(LayerType.Ux_SystemOpenLayer_Prefab);
			intent.SetAction(Intent.ACTION_TOUCH_BLOCK);
			LayerManager.ShowLayer(intent);
		}
	}
}

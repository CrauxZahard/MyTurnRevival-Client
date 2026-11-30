// Ported from the 2.1 arm64 build (Game.Controller.MarqueeController). All methods ported. Revival: none.
using System.IO;
using Game.Manager;
using Game.Model;
using Protocol;
using Tools;

namespace Game.Controller
{
	public class MarqueeController
	{
		private PBNetMgr _pBNetMgr;

		public const string MarqueeUpdateEvent = "MarqueeController.MarqueeUpdateEvent";

		public const string MarqueeRemoveEvent = "MarqueeController.MarqueeRemoveEvent";

		public const int PID2401 = 2401;

		public const int PID2402 = 2402;

		public MarqueeController()
		{
			_pBNetMgr = Singleton<PBNetMgr>.Ref();
			_pBNetMgr.RegMessage(PID2401, OnRsp2401);
			_pBNetMgr.RegMessage(PID2402, OnRsp2402);
		}

		private bool OnRsp2401(AddField extMessage, Stream stream)
		{
			response2401 response = response2401.Parser.ParseFrom(stream);
			Singleton<MarqueeModel>.Ref().Update(response.Marquee);
			UITools.DispatchMessage(MarqueeUpdateEvent);
			return true;
		}

		private bool OnRsp2402(AddField extMessage, Stream stream)
		{
			response2402 response = response2402.Parser.ParseFrom(stream);
			Singleton<MarqueeModel>.Ref().Remove(response.MId);
			UITools.DispatchMessage(MarqueeRemoveEvent);
			return true;
		}
	}
}

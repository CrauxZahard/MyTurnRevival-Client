// Ported from the 2.1 arm64 IL2CPP code (Game.Model.CallUpAward: .ctor, AwardState get/set). All ported.
using Protocol;
using Tools;

namespace Game.Model
{
	public class CallUpAward
	{
		public int AwardIndexId;

		public int AwardId;

		public int Num;

		public int WinNum;

		private Protocol.CallUpAward.Types.AwardState _awardState;

		public Protocol.CallUpAward.Types.AwardState AwardState
		{
			get
			{
				if (_awardState == Protocol.CallUpAward.Types.AwardState.Unfinshed)
				{
					// Unfinshed is re-evaluated from the local task progress: false -> Unfinshed (0), true -> Finshed (1).
					return (Protocol.CallUpAward.Types.AwardState)(Singleton<CallupModel>.Ref().IsAwardTaskFinished(Num, WinNum) ? 1 : 0);
				}
				return _awardState;
			}
			set
			{
				_awardState = value;
			}
		}

		public CallUpAward(int awardIndexId, int awardId, int awardState, int num, int winNum)
		{
			AwardIndexId = awardIndexId;
			AwardId = awardId;
			_awardState = (Protocol.CallUpAward.Types.AwardState)awardState;
			Num = num;
			WinNum = winNum;
		}
	}
}

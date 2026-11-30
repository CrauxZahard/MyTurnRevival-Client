// Ported from the 2.1 arm64 build (Game.Model.CallupModel incl. <>c and <>c__DisplayClass7..13_0). All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Google.Protobuf.Collections;
using Protocol;

namespace Game.Model
{
	public class CallupModel : BaseModel
	{
		public CallUpRole Follow;

		public List<CallUpRole> Followers = new List<CallUpRole>();

		public List<CallUpAward> Awards = new List<CallUpAward>();

		private const int MAX_FOLLOWER_COUNT = 6;

		public void Clear()
		{
			Follow = null;
			Followers.Clear();
			Awards.Clear();
		}

		public void Parse(CallUpRole up, RepeatedField<CallUpRole> downs, RepeatedField<Protocol.CallUpAward> callupAwards)
		{
			int num = 0;
			int winNum = 0;
			Clear();
			Follow = up;
			foreach (CallUpRole down in downs)
			{
				Followers.Add(down);
			}
			foreach (Protocol.CallUpAward callupAward in callupAwards)
			{
				int awardId = callupAward.AwardId;
				int result;
				int.TryParse(LoadConfigMgr.GetGlobalConfig("CallUpAward" + awardId).value, out result);
				ParseConfig(awardId, out num, out winNum);
				// The 2.1 build inlines the CallUpAward constructor here (fields set directly).
				Awards.Add(new CallUpAward(awardId, result, (int)callupAward.AwardState, num, winNum));
			}
		}

		private void ParseConfig(int awardIndexId, out int num, out int winNum)
		{
			num = 0;
			winNum = 0;
			Cfg_GlobalConfig_JsonData globalConfig = LoadConfigMgr.GetGlobalConfig("CallUpCon" + awardIndexId);
			if (globalConfig != null && !string.IsNullOrEmpty(globalConfig.value))
			{
				string[] array = globalConfig.value.Split(';');
				if (array != null && array.Length >= 2)
				{
					int.TryParse(array[0], out num);
					int.TryParse(array[1], out winNum);
				}
			}
		}

		public void UpdateAwardState(int awardIndexId)
		{
			int num = Awards.FindIndex((CallUpAward x) => x.AwardIndexId == awardIndexId);
			if (num != -1)
			{
				Awards[num].AwardState = Protocol.CallUpAward.Types.AwardState.Collected;
			}
		}

		public bool IsAwardTaskFinished(int num, int winNum)
		{
			if (Followers.Count < 1)
			{
				return false;
			}
			List<CallUpRole> list = Followers.FindAll((CallUpRole x) => (x.BindState == 1 || x.BindState == 2) && x.WinNum >= winNum);
			if (list == null)
			{
				return false;
			}
			return list.Count >= num;
		}

		public int GetCompletedAwardTaskNum(int winNum)
		{
			if (Followers.Count < 1)
			{
				return 0;
			}
			List<CallUpRole> list = Followers.FindAll((CallUpRole x) => (x.BindState == 1 || x.BindState == 2) && x.WinNum >= winNum);
			if (list == null)
			{
				return 0;
			}
			return list.Count;
		}

		public void UpdateCallup(int userId, int winNum, string name)
		{
			if (Follow != null && Follow.UserId == userId)
			{
				Follow.WinNum = winNum;
				Follow.UserName = name;
			}
			if (Followers.Count >= 1)
			{
				int num = Followers.FindIndex((CallUpRole x) => x.UserId == userId);
				if (num != -1)
				{
					Followers[num].UserName = name;
					Followers[num].WinNum = winNum;
				}
			}
		}

		public void UpdateCallup(bool isUp, int userId, CallUpRole callup)
		{
			if (callup == null)
			{
				return;
			}
			if (isUp)
			{
				Follow = callup;
				return;
			}
			int num = Followers.FindIndex((CallUpRole x) => x.UserId == userId);
			if (num != -1)
			{
				Followers[num] = callup;
			}
		}

		public void AddCallup(bool isUp, CallUpRole callup)
		{
			if (callup == null)
			{
				return;
			}
			if (isUp)
			{
				Follow = callup;
				return;
			}
			int num = Followers.FindIndex((CallUpRole x) => x.UserId == callup.UserId);
			if (num != -1)
			{
				Followers[num] = callup;
			}
			else if (Followers.Count <= 5)
			{
				Followers.Add(callup);
			}
		}

		public void RemoveCallup(bool isUp, int userId)
		{
			if (isUp)
			{
				Follow = null;
			}
			else
			{
				Followers.RemoveAll((CallUpRole x) => x.UserId == userId);
			}
		}

		public void RemoveCallup(RepeatedField<UnBindUpRole> unbinds)
		{
			if (unbinds == null || unbinds.Count < 1)
			{
				return;
			}
			foreach (UnBindUpRole unbind in unbinds)
			{
				RemoveCallup(unbind.IsUp, unbind.UserId);
			}
		}

		public bool IsAwardsCollectable()
		{
			if (Awards == null || Awards.Count < 1)
			{
				return false;
			}
			return Awards.Exists((CallUpAward x) => x.AwardState != Protocol.CallUpAward.Types.AwardState.Collected);
		}

		public bool HasUncollectedAward()
		{
			if (Awards == null || Awards.Count < 1)
			{
				return false;
			}
			return Awards.Exists((CallUpAward x) => x.AwardState == Protocol.CallUpAward.Types.AwardState.Finshed);
		}

		public int GetRedPointNum()
		{
			int result = 0;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("CallUpSwitch").value, out result);
			if (result == 0 || !IsAwardsCollectable())
			{
				return 0;
			}
			if (HasUncollectedAward())
			{
				return 1;
			}
			return Followers.Exists((CallUpRole x) => x.BindState == 0) ? 1 : 0;
		}
	}
}

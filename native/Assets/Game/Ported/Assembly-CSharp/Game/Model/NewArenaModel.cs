// Ported from the 2.1 arm64 build (Game.Model.NewArenaModel incl. NewArena, NewArenaRank, Ranking, DuelReward and all
// compiler-generated closures). All methods ported.
using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model.PVP;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Model
{
	public class NewArenaModel : BaseModel
	{
		public enum MatchType
		{
			BeginMatch = 1,
			CancelMatch = 2
		}

		public enum AreanRewardType
		{
			None = 0,
			StarReward = 1,
			FirstWinReward = 2,
			RankReward = 3
		}

		public enum StarRewardStatus
		{
			None = -1,
			Available = 0,
			Received = 1
		}

		public enum WeekRewardStatus
		{
			None = -1,
			UnAvailable = 0,
			Available = 1,
			Received = 2
		}

		public enum FirstWinStatus
		{
			None = 0,
			Available = 1,
			Received = 2
		}

		public enum StarUnlockFuncType
		{
			Unlock_TaskUI = 1,
			Unlock_ArenaUI = 2,
			Unlock_RankUI = 3
		}

		public class NewArena
		{
			public int starLv;

			public int star;

			public int lastStarLv;

			public int lastStar;

			public List<StarReward> starRewards;

			public FirstWinStatus firstWinSt;

			public int winBattleCount;

			public int firstWinNextRefreshTime;

			public List<StarUnlockFunc> starUnlocks;

			public NewArena()
			{
				starUnlocks = new List<StarUnlockFunc>();
				starRewards = new List<StarReward>();
				(Singleton<CfgMgr>.Ref().GetFile("Cfg_ArenaStarTotal_Json.json") as Cfg_ArenaStarTotal_JsonReader).ListData.ForEach(delegate(Cfg_ArenaStarTotal_JsonData cfg)
				{
					if (cfg.totalStar != 0)
					{
						starRewards.Add(new StarReward
						{
							cfg = cfg,
							status = StarRewardStatus.None
						});
						if (cfg.unlock >= 1)
						{
							starUnlocks.Add(new StarUnlockFunc
							{
								starLv = cfg.lv,
								totalStar = cfg.totalStar,
								unlockType = (StarUnlockFuncType)cfg.unlock,
								status = StarRewardStatus.None
							});
						}
					}
				});
			}

			public StarReward GetAvailableStarReward()
			{
				return starRewards.Find((StarReward s) => s.status == StarRewardStatus.Available);
			}

			public StarReward GetStarRewardByStar(int totalStar)
			{
				return starRewards.Find((StarReward s) => s.cfg.totalStar == totalStar);
			}

			public void RefreshStarRewards(RepeatedField<ArenaReward> rewards)
			{
				StarReward lastAvailable = null;
				List<ArenaReward> list = rewards.ToList();
				list.Sort((ArenaReward a, ArenaReward b) => a.AwardCode.CompareTo(b.AwardCode));
				lastAvailable = null;
				foreach (ArenaReward reward in list)
				{
					StarReward starReward = starRewards.Find((StarReward s) => s.cfg.awardCode == reward.AwardCode);
					if (starReward == null)
					{
						continue;
					}
					RefreshStarUnlockStatus(starReward.cfg.lv, (StarRewardStatus)reward.ReceiveState);
					starReward.status = (StarRewardStatus)reward.ReceiveState;
					if (starReward.status != StarRewardStatus.Available)
					{
						continue;
					}
					if (lastAvailable != null)
					{
						if (lastAvailable.cfg.lv <= starReward.cfg.lv)
						{
							starReward.status = StarRewardStatus.None;
							continue;
						}
						StarReward previous = starRewards.Find((StarReward s) => s.cfg.id == lastAvailable.cfg.id);
						if (previous != null)
						{
							previous.status = StarRewardStatus.None;
						}
					}
					lastAvailable = starReward;
				}
				lastAvailable = null;
			}

			public void RefreshStarUnlockAvailabel(int lv)
			{
				foreach (StarUnlockFunc starUnlock in starUnlocks)
				{
					if (starUnlock.starLv <= lv && starUnlock.status != StarRewardStatus.Received)
					{
						starUnlock.status = StarRewardStatus.Available;
					}
				}
			}

			public void RefreshStarUnlockStatus(int lv, StarRewardStatus status)
			{
				StarUnlockFunc starUnlockFunc = starUnlocks.Find((StarUnlockFunc s) => s.starLv == lv);
				if (starUnlockFunc != null && starUnlockFunc.status != StarRewardStatus.Received)
				{
					starUnlockFunc.status = status;
				}
			}

			public bool JudegeStarUnlock(StarUnlockFuncType starUnlockFuncType)
			{
				StarUnlockFunc starUnlockFunc = starUnlocks.Find((StarUnlockFunc s) => s.unlockType == starUnlockFuncType);
				if (starUnlockFunc != null)
				{
					return starUnlockFunc.status == StarRewardStatus.Received;
				}
				return false;
			}

			public StarUnlockFunc GetStarUnlockData(StarUnlockFuncType type)
			{
				return starUnlocks.Find((StarUnlockFunc s) => s.unlockType == type);
			}
		}

		public class NewArenaRank
		{
			public Protocol.NewArenaRank selfRank;

			public List<Protocol.NewArenaRank> ranks = new List<Protocol.NewArenaRank>();

			public List<string> months;

			public int battleType;
		}

		public class StarReward
		{
			public Cfg_ArenaStarTotal_JsonData cfg;

			public StarRewardStatus status;
		}

		public class StarUnlockFunc
		{
			public int starLv;

			public int totalStar;

			public StarUnlockFuncType unlockType;

			public StarRewardStatus status;
		}

		public class Ranking
		{
			public int lastScore;

			public int maxScore;

			public int maxWeekScore;

			public int score;

			public int rank;

			public string month;

			public int weekWinBc;

			public WeekRewardStatus weekRewardStatus;

			public int nextSeasonEndTime;

			public int lastWeekScore;

			public List<ItemRecord> seasonRewards;

			public ItemRecord GetAvailableStarReward()
			{
				if (seasonRewards == null)
				{
					return null;
				}
				return seasonRewards.Find((ItemRecord r) => r.Receive == 0);
			}
		}

		public class DuelReward
		{
			public int id;

			public int rank;

			public string name;

			public string icon;

			public List<DuelRewardItem> duelRewardItems = new List<DuelRewardItem>();

			public RewardStatus status;
		}

		public class DuelRewardItem
		{
			public int id;

			public string icon;

			public int num;
		}

		public enum RewardStatus
		{
			UnAvailable = -1,
			Available = 0,
			Received = 1
		}

		private List<DuelReward> duelRewards = new List<DuelReward>();

		private List<DuelReward> standardRewards = new List<DuelReward>();

		public NewArena newArena;

		public NewArenaRank newArenaRank;

		public Protocol.Ranking ranking;

		public Protocol.Ranking standard;

		public int lastScore;

		public int lastStandarScore;

		public bool receiveSeasonWard;

		public int starNumOfArenaReward;

		public AreanRewardType saveArenaRewardType;

		public RepeatedField<int> lables;

		public List<DuelReward> DuelRewards
		{
			get
			{
				return duelRewards;
			}
		}

		public List<DuelReward> StandardRewards
		{
			get
			{
				return standardRewards;
			}
		}

		public void Clear()
		{
			newArena = null;
			newArenaRank = null;
			ranking = null;
			standard = null;
			starNumOfArenaReward = 0;
			saveArenaRewardType = AreanRewardType.None;
		}

		public void ClearSeasonReward()
		{
			if (ranking != null && ranking.SeasonRewards != null)
			{
				ranking.SeasonRewards.Clear();
			}
		}

		public void SaveLastRankScore(int score)
		{
			lastScore = score;
		}

		public void SaveLastStandardScore(int score)
		{
			lastStandarScore = score;
		}

		public void SaveLables(RepeatedField<int> lables)
		{
			this.lables = lables;
			Debug.LogWarning(lables);
		}

		public void SetContinuousField(bool isWin, BattleType type)
		{
			switch (type)
			{
			case BattleType.Training:
			case BattleType.Standard:
			case BattleType.Peak:
			case BattleType.Ranking:
				RecordTaskOpenBattleWinCount(isWin);
				break;
			}
		}

		public int GetBattleWinCount(string name)
		{
			return PlayerPrefs.GetInt(string.Format("{0}{1}", Singleton<PlayerModel>.Ref().AccountInfo.userId, name));
		}

		private void RecordTaskOpenBattleWinCount(bool isWin)
		{
			bool unlocked = Singleton<MainUIModel>.Ref().GetMainUIFuncIsUnlock(FunctionType.Func_TaskSwitch);
			int userId = Singleton<PlayerModel>.Ref().AccountInfo.userId;
			if (unlocked && isWin)
			{
				int winNum = PlayerPrefs.GetInt(string.Format("{0}{1}", userId, "TaskSeriesWinNum"));
				PlayerPrefs.SetInt(string.Format("{0}{1}", Singleton<PlayerModel>.Ref().AccountInfo.userId, "TaskSeriesWinNum"), winNum + 1);
			}
			else
			{
				PlayerPrefs.SetInt(string.Format("{0}{1}", userId, "TaskSeriesWinNum"), 0);
			}
		}

		public NewArena ParseNewArena(Protocol.NewArena newArena)
		{
			if (newArena == null)
			{
				return null;
			}
			if (this.newArena == null)
			{
				this.newArena = new NewArena();
			}
			this.newArena.lastStarLv = this.newArena.starLv;
			this.newArena.lastStar = this.newArena.star;
			this.newArena.starLv = (newArena.StarLv >= 1) ? newArena.StarLv : 1;
			this.newArena.star = newArena.Stars;
			this.newArena.RefreshStarRewards(newArena.Rewards);
			this.newArena.RefreshStarUnlockAvailabel(newArena.StarLv);
			this.newArena.firstWinSt = (FirstWinStatus)newArena.FirstWinSt;
			this.newArena.winBattleCount = newArena.WinBattleCount;
			this.newArena.firstWinNextRefreshTime = newArena.FirstWinNextRefreshTime;
			return this.newArena;
		}

		public void ParseNewArenaStars(int stars)
		{
			newArena.star = stars;
		}

		public Protocol.Ranking ParseStandard(Protocol.Ranking ranking)
		{
			if (ranking == null)
			{
				return null;
			}
			standard = ranking;
			Singleton<NewArenaController>.Ref().ParseDuelRewards(standardRewards, ranking, BattleType.Standard);
			return standard;
		}

		public Protocol.Ranking ParseRanking(Protocol.Ranking ranking)
		{
			if (ranking == null)
			{
				return null;
			}
			this.ranking = ranking;
			Singleton<NewArenaController>.Ref().ParseDuelRewards(duelRewards, ranking, BattleType.Ranking);
			return this.ranking;
		}

		public NewArenaRank ParseNewArenaRank(response1442 response1442)
		{
			if (response1442 == null)
			{
				return null;
			}
			if (newArenaRank == null)
			{
				newArenaRank = new NewArenaRank();
			}
			newArenaRank.ranks.Clear();
			newArenaRank.selfRank = response1442.SelfRank;
			newArenaRank.ranks.AddRange(response1442.Ranks);
			newArenaRank.months = response1442.Months.ToList();
			newArenaRank.battleType = response1442.BattleType;
			return newArenaRank;
		}

		public bool IsRankingUnavailable(out int star)
		{
			int result = 0;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("rankModeUnlock").value, out result);
			star = result;
			if (Singleton<NewArenaModel>.Ref().ranking == null)
			{
				return true;
			}
			return Singleton<NewArenaModel>.Ref().ranking.Rank < 1;
		}

		public List<DuelReward> GetRewardDataByBattleType(BattleType battleType)
		{
			if (battleType != BattleType.Standard)
			{
				return duelRewards;
			}
			return standardRewards;
		}
	}
}

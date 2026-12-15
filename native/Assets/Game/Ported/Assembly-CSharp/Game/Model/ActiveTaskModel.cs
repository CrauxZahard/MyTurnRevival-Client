// Ported from the 2.1 arm64 build (Game.Model.ActiveTaskModel incl. <>c and <>c__DisplayClass14/15/19/20/21/22/30/52_0).
// All methods ported. Revival: bottomless reward count follows cheese gains (MonitorActiveTaskEvent). (SDKManager.AddSDKEvents / DoPay are left to SDKManager, which handles the no-SDK case).
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.SDK;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Model
{
	public class ActiveTaskModel
	{
		public enum LevelRewardType
		{
			Small = 1,
			Big = 2
		}

		public enum AwardType
		{
			Normal = 1,
			ForPay = 2
		}

		public enum AwardState
		{
			None = -1,
			CanReceived = 0,
			Received = 1,
			NoneTask = 2
		}

		public class WarOrderTask
		{
			public int taskId;

			public ActiveType taskType;

			public AwardState state = AwardState.None;

			public AwardState serverState = AwardState.None;

			public int step;

			public int oldStep;

			public Cfg_Task_JsonData taskData;

			public WarOrderTask(Task task, Cfg_Task_JsonData taskData, ActiveType taskType)
			{
				int result = 0;
				taskId = task.Id;
				serverState = (AwardState)task.State;
				step = task.Step;
				this.taskData = taskData;
				this.taskType = taskType;
				if (taskData.conType == 29)
				{
					int.TryParse(this.taskData.conPara2, out result);
					// Note: writes into the shared config row (as the original does).
					this.taskData.conPara1 = Singleton<ActiveTaskModel>.Ref().GetTaskFromEventConfig(result, this.taskData.conPara3);
				}
			}
		}

		public class ActiveLevelReward
		{
			public int level;

			public LevelRewardType normallevelRewardType;

			public LevelRewardType forPaylevelRewardType;

			public int param1;

			public Cfg_ActiveReward_JsonData normalReward;

			public int param2;

			public Cfg_ActiveReward_JsonData forPayReward;

			public ActiveLevelReward(int level, Cfg_ActiveReward_JsonData normalReward, Cfg_ActiveReward_JsonData forPayReward, LevelRewardType levelRewardType, LevelRewardType payRewardType, int param1 = 0, int param2 = 0)
			{
				this.level = level;
				this.normalReward = normalReward;
				this.forPayReward = forPayReward;
				normallevelRewardType = levelRewardType;
				forPaylevelRewardType = payRewardType;
				this.param1 = param1;
				this.param2 = param2;
			}
		}

		public class SignStats
		{
			public int activityId;

			public int signId;

			public int signStats;

			public SignSection section;
		}

		public class DailyTasks
		{
			public Dictionary<int, List<WarOrderTask>> warOrderTaskDic;

			public int[] nextTaskResetTime = new int[3];

			public int changeTaskCount;

			public int finishTutorialCount;

			public bool isTutorialTask;

			public DailyTasks()
			{
				if (warOrderTaskDic == null)
				{
					warOrderTaskDic = new Dictionary<int, List<WarOrderTask>>();
				}
			}
		}

		public Active curActive = new Active();

		public SignStats curSignStats = new SignStats();

		public DailyTasks curActiveTask = new DailyTasks();

		public bool IsOptionalItemReward;

		public float lastTaskItemClickTime;

		public readonly List<ActiveLevelReward> levelRewardList = new List<ActiveLevelReward>();

		private Product _product;

		public int CreateLevelRewardList(int month)
		{
			levelRewardList.Clear();
			Cfg_ActiveReward_JsonReader cfg_ActiveReward_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveReward_Json.json") as Cfg_ActiveReward_JsonReader;
			if (cfg_ActiveReward_JsonReader == null)
			{
				return 0;
			}
			List<Cfg_ActiveReward_JsonData> normalCfgs;
			List<Cfg_ActiveReward_JsonData> forPayCfgs;
			cfg_ActiveReward_JsonReader.GetSortedAwardsCfgs(month, out normalCfgs, out forPayCfgs);
			if (normalCfgs != null && forPayCfgs != null)
			{
				int count = normalCfgs.Count;
				int count2 = forPayCfgs.Count;
				int i = 0;
				int j = 0;
				while (i < count && j < count2)
				{
					Cfg_ActiveReward_JsonData normal = normalCfgs[i];
					if (normal.activeLv < forPayCfgs[j].activeLv)
					{
						int param;
						LevelRewardType activeLevelRewardType = GetActiveLevelRewardType(normal.commonAward, normal.choiceAward1, out param);
						levelRewardList.Add(new ActiveLevelReward(normal.activeLv, normal, null, activeLevelRewardType, LevelRewardType.Small, param));
						i++;
						continue;
					}
					if (normal.activeLv == forPayCfgs[j].activeLv)
					{
						if (Cfg_ActiveReward_JsonReader.IsAwardValid(normal) && Cfg_ActiveReward_JsonReader.IsAwardValid(forPayCfgs[j]))
						{
							int param3;
							LevelRewardType payRewardType = GetActiveLevelRewardType(forPayCfgs[j].commonAward, forPayCfgs[j].choiceAward1, out param3);
							Cfg_ActiveReward_JsonData forPay = forPayCfgs[j];
							int param2;
							LevelRewardType activeLevelRewardType2 = GetActiveLevelRewardType(normal.commonAward, normal.choiceAward1, out param2);
							levelRewardList.Add(new ActiveLevelReward(normal.activeLv, normal, forPay, activeLevelRewardType2, payRewardType, param2, param3));
						}
						i++;
					}
					else
					{
						Cfg_ActiveReward_JsonData forPay2 = forPayCfgs[j];
						int param4;
						LevelRewardType payRewardType2 = GetActiveLevelRewardType(forPay2.commonAward, forPay2.choiceAward1, out param4);
						levelRewardList.Add(new ActiveLevelReward(forPay2.activeLv, null, forPay2, LevelRewardType.Small, payRewardType2, 0, param4));
					}
					j++;
				}
				for (; i < count; i++)
				{
					Cfg_ActiveReward_JsonData normal2 = normalCfgs[i];
					int param5;
					LevelRewardType activeLevelRewardType3 = GetActiveLevelRewardType(normal2.commonAward, normal2.choiceAward1, out param5);
					levelRewardList.Add(new ActiveLevelReward(normal2.activeLv, normal2, null, activeLevelRewardType3, LevelRewardType.Small, param5));
				}
				for (; j < count2; j++)
				{
					Cfg_ActiveReward_JsonData forPay3 = forPayCfgs[j];
					int param6;
					LevelRewardType payRewardType3 = GetActiveLevelRewardType(forPay3.commonAward, forPay3.choiceAward1, out param6);
					levelRewardList.Add(new ActiveLevelReward(forPay3.activeLv, null, forPay3, LevelRewardType.Small, payRewardType3, 0, param6));
				}
			}
			return levelRewardList.Count;
		}

		public int GetLevelRewardIndex(int level)
		{
			if (levelRewardList == null)
			{
				return -1;
			}
			return levelRewardList.FindIndex((ActiveLevelReward r) => r.level == level);
		}

		public Cfg_ActiveReward_JsonData FindLevelReward(int level, AwardType awardType)
		{
			if (levelRewardList == null)
			{
				return null;
			}
			ActiveLevelReward activeLevelReward = levelRewardList.Find((ActiveLevelReward r) => r.level == level);
			if (activeLevelReward == null)
			{
				return null;
			}
			if (awardType == AwardType.Normal)
			{
				return activeLevelReward.normalReward;
			}
			return activeLevelReward.forPayReward;
		}

		public void Clear()
		{
			curActive = null;
			curSignStats = null;
			curActiveTask = null;
			lastTaskItemClickTime = 0f;
		}

		private LevelRewardType GetActiveLevelRewardType(int commonAwardID, int choiceAwardID, out int param)
		{
			param = 0;
			int num = Math.Max(commonAwardID, choiceAwardID);
			if (num >= 1)
			{
				Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(num);
				if (commonAwardID >= 1 && config != null && config.itemId1 >= 1)
				{
					param = config.itemNum1;
					return JudgeIsSkinItem(config.itemId1);
				}
			}
			return LevelRewardType.Small;
		}

		public LevelRewardType JudgeIsSkinItem(int itemID)
		{
			Cfg_Item_JsonData value = null;
			Cfg_Item_JsonReader cfg_Item_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			if (cfg_Item_JsonReader != null && cfg_Item_JsonReader.DataInFile.TryGetValue(itemID, out value) && value.itemType == 8)
			{
				return LevelRewardType.Big;
			}
			return LevelRewardType.Small;
		}

		public int GetLevelRewardState(int level, AwardType awardType)
		{
			if (curActive == null || curActive.awards == null || curActive.level < level)
			{
				return -1;
			}
			ActiveRecord activeRecord = curActive.awards.Find((ActiveRecord a) => a.ActiveLv == level && a.AwardType == (int)awardType);
			if (activeRecord != null)
			{
				return activeRecord.ReceiveState;
			}
			ActiveLevelReward activeLevelReward = levelRewardList.Find((ActiveLevelReward s) => s.level == level);
			if (activeLevelReward == null)
			{
				return -1;
			}
			switch (awardType)
			{
			case AwardType.ForPay:
				if (activeLevelReward.forPayReward == null || !curActive.pState)
				{
					return -1;
				}
				break;
			case AwardType.Normal:
				if (activeLevelReward.normalReward == null)
				{
					return -1;
				}
				break;
			default:
				return -1;
			}
			return (curActive.level < level) ? (-1) : 0;
		}

		public bool ExistsAwardItem(int level)
		{
			if (curActive == null || curActive.awards == null)
			{
				return false;
			}
			return levelRewardList.Exists((ActiveLevelReward c) => c.level <= level && ((c.normalReward != null && !ExistsAwards(c.level, AwardType.Normal)) || (curActive.pState && c.forPayReward != null && !ExistsAwards(c.level, AwardType.ForPay))));
		}

		public bool ExistsAwardItem(int level, AwardType type)
		{
			if (curActive == null || curActive.awards == null)
			{
				return false;
			}
			return levelRewardList.Exists((ActiveLevelReward c) => c.level <= level && ((c.normalReward != null && type == AwardType.Normal && !ExistsAwards(c.level, AwardType.Normal)) || (curActive.pState && type == AwardType.ForPay && c.forPayReward != null && !ExistsAwards(c.level, AwardType.ForPay))));
		}

		public bool ExistsAwards(int level, AwardType type)
		{
			if (curActive == null || curActive.awards == null)
			{
				return false;
			}
			return curActive.awards.Exists((ActiveRecord a) => a.ActiveLv == level && a.AwardType == (int)type && a.ReceiveState == 1);
		}

		public int SetLvAwardCount(RepeatedField<int> lvAwards)
		{
			return 0;
		}

		public void SetResetPromptState(bool invalid = true)
		{
			if (curActive != null)
			{
				curActive.resetPrompt = !invalid;
			}
		}

		public void UpdateActiveAward(RepeatedField<CAwardMsg> awards)
		{
			if (awards == null || awards.Count < 1)
			{
				return;
			}
			foreach (CAwardMsg award in awards)
			{
				if (award.RealAward != null && award.RealAward != null && award.RealAward.Bagitem != null)
				{
					int itemid = award.RealAward.Bagitem.Itemid;
					int itemnum = award.RealAward.Bagitem.Itemnum;
					Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemid);
					if (config != null && config.GetItemType() == ItemType.ActiveTask)
					{
						UpdateActiveData(itemnum);
					}
				}
			}
		}

		public void UpdateActiveData(int totalExp)
		{
			if (curActive == null)
			{
				return;
			}
			curActive.lastAllExp = curActive.allExp;
			curActive.lastLevel = curActive.level;
			curActive.lastLvExp = curActive.lvExp;
			curActive.allExp = totalExp;
			curActive.level = GetLevelFromExp(curActive.allExp);
			curActive.lvExp = GetCurExpFromLevel(curActive.level, curActive.allExp);
			if (curActive.lastLevel != 0 && curActive.lastLevel != curActive.level)
			{
				SDKManager.AddSDKEvents("reportBattlePasslevel", curActive.level - 1, "");
			}
		}

		public void UpdateActiveExtraCheeseConvert(int extraCheeseConvertNum)
		{
			if (curActive != null)
			{
				curActive.extraAwardNum = extraCheeseConvertNum;
			}
		}

		public void ParseActive(Protocol.Active active)
		{
			if (active == null)
			{
				return;
			}
			if (curActive == null)
			{
				curActive = new Active();
			}
			UpdateActiveData(active.AllExp);
			curActive.passAccExp = 0;
			if (active.Awards != null)
			{
				curActive.awards = active.Awards.ToList();
				curActive.awards.Sort((ActiveRecord a, ActiveRecord b) => a.ActiveLv.CompareTo(b.ActiveLv));
			}
			curActive.payState = active.PState;
			curActive.pState = active.PState > 0;
			curActive.resetTime = GetActiveSeasonEndData(active.SeasonId);
			curActive.resetPrompt = active.ResetPrompt == 1;
			curActive.month = active.SeasonId;
			curActive.weekExp = active.WeekExp;
			curActive.extraAwardNum = active.ExtraAwardNum;
			CreateLevelRewardList(active.SeasonId);
			RemoveTeamLineupButtonRedPointKey(curActive.pState);
		}

		public void ParseActiveTaskData(ActiveTasks activeTasks)
		{
			if (activeTasks != null)
			{
				if (curActiveTask == null)
				{
					curActiveTask = new DailyTasks();
				}
				curActiveTask.warOrderTaskDic.Clear();
				ParseActiveTask(activeTasks.DayTasks, ActiveType.Day);
				ParseActiveTask(activeTasks.WeekTasks, ActiveType.Week);
				ParseActiveTask(activeTasks.MonthTasks, ActiveType.Month);
			}
		}

		public void RefreshActiveTaskData(int taskID, int taskType)
		{
			List<WarOrderTask> value = null;
			if (curActiveTask.warOrderTaskDic.TryGetValue(taskType, out value))
			{
				value.RemoveAll((WarOrderTask s) => s.taskId == taskID);
			}
		}

		public void ParseSignData(Protocol.SignStats signStats)
		{
			if (curSignStats == null)
			{
				curSignStats = new SignStats();
			}
			curSignStats.section = (SignSection)signStats.Section;
			curSignStats.signId = signStats.SignId;
			curSignStats.signStats = (!signStats.IsSign) ? 1 : 2;
		}

		public void ParseActiveTask(RepeatedField<ActiveTask> activeTasks, ActiveType taskType, bool isLogin = false)
		{
			if (activeTasks == null || activeTasks.Count == 0)
			{
				return;
			}
			foreach (ActiveTask activeTask in activeTasks)
			{
				curActiveTask.nextTaskResetTime[(int)taskType] = activeTask.NextRefreshTime;
				foreach (Task task in activeTask.Tasks)
				{
					Cfg_Task_JsonData value = null;
					if (!(Singleton<CfgMgr>.Ref().GetFile("Cfg_Task_Json.json") as Cfg_Task_JsonReader).DataInFile.TryGetValue(task.Id, out value))
					{
						continue;
					}
					List<WarOrderTask> value2 = null;
					if (curActiveTask.warOrderTaskDic.TryGetValue((int)taskType, out value2))
					{
						value2.Add(new WarOrderTask(task, value, taskType));
						continue;
					}
					List<WarOrderTask> list = new List<WarOrderTask>();
					list.Add(new WarOrderTask(task, value, taskType));
					curActiveTask.warOrderTaskDic[(int)taskType] = list;
				}
			}
		}

		public bool IsHeroDoTask(int heroId)
		{
			return false;
		}

		public int GetLevelUpExp(int level)
		{
			Cfg_ActiveLevel_JsonData value = null;
			Cfg_ActiveLevel_JsonData value2 = null;
			Cfg_ActiveLevel_JsonReader cfg_ActiveLevel_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveLevel_Json.json") as Cfg_ActiveLevel_JsonReader;
			if (cfg_ActiveLevel_JsonReader == null || !cfg_ActiveLevel_JsonReader.DataInFile.TryGetValue(level, out value))
			{
				return 0;
			}
			int num = value.needActiveExp;
			if (level >= 2 && cfg_ActiveLevel_JsonReader.DataInFile.TryGetValue(level - 1, out value2))
			{
				num -= value2.needActiveExp;
			}
			return num;
		}

		public int GetLevelFromExp(int exp)
		{
			Cfg_ActiveLevel_JsonReader cfg_ActiveLevel_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveLevel_Json.json") as Cfg_ActiveLevel_JsonReader;
			if (cfg_ActiveLevel_JsonReader == null)
			{
				return 1;
			}
			Dictionary<int, Cfg_ActiveLevel_JsonData> dataInFile = cfg_ActiveLevel_JsonReader.DataInFile;
			if (dataInFile[cfg_ActiveLevel_JsonReader.DataInFile.Count].needActiveExp > exp)
			{
				foreach (KeyValuePair<int, Cfg_ActiveLevel_JsonData> item in cfg_ActiveLevel_JsonReader.DataInFile)
				{
					if (item.Value.needActiveExp >= exp)
					{
						if (item.Value.needActiveExp == exp)
						{
							return item.Value.activeLv;
						}
						return item.Value.activeLv - 1;
					}
				}
				return 1;
			}
			return dataInFile[cfg_ActiveLevel_JsonReader.DataInFile.Count].activeLv;
		}

		public long GetActiveSeasonEndData(int seasonId)
		{
			Cfg_ActiveSeason_JsonData value = null;
			Cfg_ActiveSeason_JsonReader cfg_ActiveSeason_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveSeason_Json.json") as Cfg_ActiveSeason_JsonReader;
			if (cfg_ActiveSeason_JsonReader != null && cfg_ActiveSeason_JsonReader.DataInFile.TryGetValue(seasonId, out value))
			{
				return value.endDate;
			}
			return 0L;
		}

		public int GetCurExpFromLevel(int level, int totalExp)
		{
			Cfg_ActiveLevel_JsonData value = null;
			Cfg_ActiveLevel_JsonReader cfg_ActiveLevel_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveLevel_Json.json") as Cfg_ActiveLevel_JsonReader;
			if (cfg_ActiveLevel_JsonReader != null && cfg_ActiveLevel_JsonReader.DataInFile.TryGetValue(level, out value))
			{
				return totalExp - value.needActiveExp;
			}
			return 0;
		}

		public float GetActiveProgress()
		{
			if (curActive == null)
			{
				return 0f;
			}
			int levelUpExp = GetLevelUpExp(curActive.level);
			if (levelUpExp < 1)
			{
				return 0f;
			}
			return (float)curActive.lvExp / (float)levelUpExp;
		}

		public float GetActiveProgress(int lv, ref int outLvExp, ref int outPreTotalExp)
		{
			int levelUpExp = GetLevelUpExp(lv + 1);
			int num = outLvExp - outPreTotalExp;
			if (num >= 0)
			{
				outLvExp = num;
			}
			outPreTotalExp = levelUpExp;
			if (levelUpExp >= 1)
			{
				return (float)outLvExp / (float)levelUpExp;
			}
			return 0f;
		}

		public int GetLatestRewardLevel()
		{
			if (curActive == null || curActive.awards == null || curActive.awards.Count < 1)
			{
				return 0;
			}
			int num = levelRewardList.FindIndex((ActiveLevelReward s) => s.level <= curActive.level && ((s.normalReward != null && !ExistsAwards(s.level, AwardType.Normal)) || (s.forPayReward != null && curActive.pState && !ExistsAwards(s.level, AwardType.ForPay))));
			if (num == -1)
			{
				num = Mathf.Min(levelRewardList.Count, curActive.level) - 1;
			}
			return Mathf.Max(0, num);
		}

		public int GetLatestRewardItemIndex()
		{
			return GetLatestRewardLevel();
		}

		public bool IsReachMaxRewardLevel()
		{
			return GetLatestRewardLevel() >= levelRewardList.Count;
		}

		public void MonitorActiveTaskEvent(AwardMsg award)
		{
			if (award == null || award.Bagitem == null)
			{
				return;
			}
			if (award.Bagitem.Itemid == 66)
			{
				int itemnum = award.Bagitem.Itemnum;
				if (curActive != null)
				{
					curActive.extraAwardNum = itemnum;
				}
				return;
			}
			ItemModel.Item item = Singleton<ItemModel>.Ref().ParseItem(award.Bagitem);
			if (item.cfg.itemType == 9)
			{
				// REVIVAL: cheese past the last level also earns bottomless rewards (every cheeseNumForExtraReward). The server only
				// sent the count at login (Active.extraAwardNum) and after a claim (2072), so a reward earned in a battle or task
				// could not be claimed until a relogin (live report 2026-12-13). Count the steps crossed, as the server does.
				int before = curActive != null ? curActive.allExp : 0;
				UpdateActiveData(item.num);
				if (curActive != null)
				{
					curActive.extraAwardNum += Mathf.Max(0, ExtraStepsAt(item.num) - ExtraStepsAt(before));
				}
				UITools.DispatchMessage("ActiveTaskController.OnRefreshTotalExp", Array.Empty<object>());
				UITools.DispatchMessage("ActiveTaskController.OnRedPointRefresh", Array.Empty<object>());
				UITools.DispatchMessage("MainUIController.RefreshWarOrderEvent", Array.Empty<object>());
			}
		}

		// REVIVAL: bottomless rewards earned by this much cheese (server/src/active.ts extraAvailable, before claims).
		private int ExtraStepsAt(int exp)
		{
			Cfg_ActiveLevel_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveLevel_Json.json") as Cfg_ActiveLevel_JsonReader;
			if (reader == null || reader.DataInFile.Count == 0)
			{
				return 0;
			}
			int top = 0;
			foreach (Cfg_ActiveLevel_JsonData row in reader.DataInFile.Values)
			{
				top = Mathf.Max(top, row.needActiveExp);
			}
			int step = 0;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("cheeseNumForExtraReward")?.value, out step);
			if (step <= 0)
			{
				step = 500;
			}
			return exp > top ? (exp - top) / step : 0;
		}

		public int GetRedPointNum(int level = -1)
		{
			if (curActive == null)
			{
				return 0;
			}
			return JudgeRedPoint(level);
		}

		private int JudgeRedPoint(int level)
		{
			int num = 0;
			Cfg_ActiveLevel_JsonReader cfg_ActiveLevel_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveLevel_Json.json") as Cfg_ActiveLevel_JsonReader;
			if (cfg_ActiveLevel_JsonReader != null)
			{
				foreach (KeyValuePair<int, Cfg_ActiveLevel_JsonData> item in cfg_ActiveLevel_JsonReader.DataInFile)
				{
					if (GetLevelRewardState(item.Value.activeLv, AwardType.Normal) == 0)
					{
						num++;
					}
					if (GetLevelRewardState(item.Value.activeLv, AwardType.ForPay) == 0)
					{
						num++;
					}
					if (level >= 0 && item.Value.activeLv > level)
					{
						break;
					}
				}
			}
			int num2 = 0;
			if (Singleton<ActiveTaskModel>.Ref().curActive != null)
			{
				num2 = Singleton<ActiveTaskModel>.Ref().curActive.extraAwardNum;
			}
			return num2 + num;
		}

		public void ProductDoPayData(Cfg_Recharge_JsonData cfg)
		{
			_product = SDKManager.GetInstance().DoPay(cfg.id, cfg.productIdentity, cfg.name, cfg.amountExchange, cfg.theCurrency, cfg.currencyNum);
		}

		public Product GetProductPayData()
		{
			return _product;
		}

		private void RemoveTeamLineupButtonRedPointKey(bool activeState)
		{
			if (!activeState)
			{
				PlayerPrefs.DeleteKey(string.Format("teamLineUpRedPoint_{0}_{1}", Singleton<PlayerModel>.Ref().AccountInfo.userId, 5));
				PlayerPrefs.DeleteKey(string.Format("teamLineUpRedPoint_{0}_{1}", Singleton<PlayerModel>.Ref().AccountInfo.userId, 6));
			}
		}

		public int GetTaskRedNum()
		{
			return Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.BattlePassTaskAward);
		}

		public int GetTaskNewRedNum()
		{
			return Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.BattlePassTask);
		}

		public int GetTaskNewRedNumByTaskType(ActiveType taskType)
		{
			List<int> redPosListFromType = Singleton<RedPointModel>.Ref().GetRedPosListFromType(21);
			if (redPosListFromType != null && redPosListFromType.Count >= 1)
			{
				return redPosListFromType.Exists((int s) => s == (int)taskType) ? 1 : 0;
			}
			return 0;
		}

		public int GetTaskRedNumByTaskType(ActiveType taskType)
		{
			List<WarOrderTask> value = null;
			if (curActiveTask == null || curActiveTask.warOrderTaskDic == null)
			{
				return 0;
			}
			if (curActiveTask.warOrderTaskDic.TryGetValue((int)taskType, out value))
			{
				return value.Exists((WarOrderTask s) => s.step >= s.taskData.conPara1) ? 1 : 0;
			}
			return 0;
		}

		public int GetTaskRedNumLocal()
		{
			int num = 0;
			if (curActiveTask == null || curActiveTask.warOrderTaskDic == null)
			{
				return 0;
			}
			foreach (KeyValuePair<int, List<WarOrderTask>> item in curActiveTask.warOrderTaskDic)
			{
				num += GetTaskRedNumByTaskType((ActiveType)item.Key);
			}
			return num;
		}

		public int GetTaskFromEventConfig(int a, int b)
		{
			DateTime serverDateTime = Singleton<TimeTools>.Ref().GetServerDateTime();
			Cfg_EventConfig_JsonReader cfg_EventConfig_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_EventConfig_Json.json") as Cfg_EventConfig_JsonReader;
			int num = 0;
			foreach (Cfg_EventConfig_JsonData value in cfg_EventConfig_JsonReader.DataInFile.Values)
			{
				if (value.monthly != 0)
				{
					DateTime dateTime = TimeTools.ConvertToDateTime(value.startDate);
					if (dateTime.Year == serverDateTime.Year && dateTime.Month == serverDateTime.Month && value.taskID != null)
					{
						num += value.taskID.Count;
					}
				}
			}
			return Mathf.FloorToInt((float)a / 100f * (float)num / (float)b) * b;
		}
	}
}

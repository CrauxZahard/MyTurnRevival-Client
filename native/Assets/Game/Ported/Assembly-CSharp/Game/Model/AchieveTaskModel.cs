// Ported from the 2.1 arm64 build (Game.Model.AchieveTaskModel incl. <>c__DisplayClass18/37/38_0).
// All methods ported. Revival: none.
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Model.PVP;
using Game.UI.Logic;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Model
{
	public class AchieveTaskModel : BaseModel
	{
		public enum TaskType
		{
			FriendTask = 101,
			RankTask = 102,
			CumulativeloginTask = 103,
			CumulativeRecharge = 104,
			CardTotalLevelTask = 105,
			CollectTask = 106,
			SpecCardWinBattle = 107,
			CardSwap = 108,
			SpecTypeWinBattle = 109
		}

		public enum AchieveAwardState
		{
			None = -1,
			Available = 0,
			Received = 1
		}

		public class AchieveTaskItem
		{
			public Cfg_Task_JsonData achieveReward;

			public AchieveAwardState achieveAwardState;

			public int curPoint;
		}

		public class AwardData
		{
			public string IconPath;

			public int Num;

			public int ItemID;

			public ItemType ItemType;
		}

		public class BaseTask
		{
			public int loginDays;

			public string loginDate;

			public int taskPointTakeCount;

			public int cardSwapCount;

			public int totalCostMoney;
		}

		// Item 120609 (type Coin) is the achievement point item.
		private const int AchievePointItemID = 120609;

		public List<Task> AchieveTaskData = new List<Task>();

		public BaseTask BaseTaskInfo;

		public int AchieveRewardTotalPoint;

		public int AchieveRewardID;

		public int OwnAchieveItemPoint;

		private Dictionary<int, AchievementTask> achievementTasks = new Dictionary<int, AchievementTask>();

		public int curChapter;

		public int curMaxChapter;

		public AchieveTaskModel()
		{
			int.TryParse(LoadConfigMgr.GetGlobalConfig("achievementRewardTotalPoint").value, out AchieveRewardTotalPoint);
			int.TryParse(LoadConfigMgr.GetGlobalConfig("achievementRewardId").value, out AchieveRewardID);
		}

		public void ParseBase(Base baseData)
		{
			BaseTask baseTask = new BaseTask();
			baseTask.loginDays = baseData.LoginDays;
			baseTask.loginDate = baseData.LoginDate;
			baseTask.taskPointTakeCount = baseData.TaskPointTakeCount;
			baseTask.cardSwapCount = baseData.CardSwapCount;
			BaseTaskInfo = baseTask;
		}

		public void ParseBaseCostMoney(int count)
		{
			if (BaseTaskInfo != null)
			{
				BaseTaskInfo.totalCostMoney = count;
			}
		}

		public void OnAchPointAwardReceiveNum(int count)
		{
			if (BaseTaskInfo != null)
			{
				BaseTaskInfo.taskPointTakeCount = count;
			}
		}

		public void OnRefreshCardSwap(int count)
		{
			if (BaseTaskInfo != null)
			{
				BaseTaskInfo.cardSwapCount = count;
			}
			UITools.DispatchMessage("AchieveTaskController.OnRedPointRefresh", System.Array.Empty<object>());
		}

		public void OnRefreshCostMoney(int count)
		{
			if (BaseTaskInfo != null)
			{
				BaseTaskInfo.totalCostMoney = count;
				UITools.DispatchMessage("AchieveTaskController.OnRedPointRefresh", System.Array.Empty<object>());
			}
		}

		public void ParseAchieve(RepeatedField<Task> achieveTask)
		{
			if (achieveTask == null)
			{
				return;
			}
			AchieveTaskData.Clear();
			foreach (Task item in achieveTask)
			{
				AchieveTaskData.Add(item);
			}
		}

		public void AddFinishTask(Task task)
		{
			AchieveTaskData.Add(task);
		}

		public bool isExistFinishTaskList(int taskID)
		{
			return AchieveTaskData.Exists((Task s) => s.Id == taskID);
		}

		public AwardData GetAwardDataFromAwardID(int awardId)
		{
			AwardData awardData = new AwardData();
			Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			List<ItemModel.Item> list = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader).BuildAwardItemList(awardId);
			for (int i = 0; i < list.Count; i++)
			{
				ItemModel.Item item = list[i];
				Cfg_Item_JsonData value = null;
				if (itemReader.DataInFile.TryGetValue(item.id, out value))
				{
					awardData.IconPath = value.icon;
					awardData.Num = item.num;
					awardData.ItemID = item.id;
					awardData.ItemType = item.cfg.GetItemType();
					break;
				}
			}
			return awardData;
		}

		public AwardData GetSelectAwardFromSelectID(int selectId)
		{
			AwardData awardData = new AwardData();
			Cfg_SelectAward_JsonReader selectReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SelectAward_Json.json") as Cfg_SelectAward_JsonReader;
			Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			foreach (Cfg_SelectAward_JsonData value in selectReader.DataInFile.Values)
			{
				if (value.selectId != selectId)
				{
					continue;
				}
				Cfg_Item_JsonData itemData = null;
				if (itemReader.DataInFile.TryGetValue(value.itemId, out itemData))
				{
					awardData.IconPath = value.selectIcon;
					awardData.Num = value.itemNum;
					awardData.ItemID = value.itemId;
					break;
				}
			}
			return awardData;
		}

		public int GetBatterWinFromSelectCardType(Cfg_Task_JsonData cfg_Task_Json)
		{
			int result = 0;
			Protocol.Card cardInfo =Singleton<CardModel>.Ref().GetCardInfo(cfg_Task_Json.conPara3);
			if (cardInfo == null)
			{
				return 0;
			}
			string[] array = cfg_Task_Json.mods.Split(';');
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out result);
				switch ((BattleType)result)
				{
				case BattleType.Training:
					num += cardInfo.ArenaWinCount;
					break;
				case BattleType.Standard:
					num += cardInfo.StandardWinCount;
					break;
				case BattleType.Peak:
					num += cardInfo.PeakWinCount;
					break;
				case BattleType.Ranking:
					num += cardInfo.RankingWinCount;
					break;
				}
			}
			return num;
		}

		public int GetBattleWinNumFormBattleType(BattleType battleType)
		{
			switch (battleType)
			{
			case BattleType.Training:
				if (Singleton<NewArenaModel>.Ref().newArena != null)
				{
					return Singleton<NewArenaModel>.Ref().newArena.winBattleCount;
				}
				break;
			case BattleType.Standard:
				if (Singleton<NewArenaModel>.Ref().standard != null)
				{
					return Singleton<NewArenaModel>.Ref().standard.WinBattleCount;
				}
				break;
			case BattleType.Peak:
				if (Singleton<PeakModel>.Ref().NewPeak != null)
				{
					return Singleton<PeakModel>.Ref().NewPeak.Ranking.WinBattleCount;
				}
				break;
			case BattleType.Ranking:
				if (Singleton<NewArenaModel>.Ref().ranking != null)
				{
					return Singleton<NewArenaModel>.Ref().ranking.WinBattleCount;
				}
				break;
			}
			return 0;
		}

		public int GetRankFromBattleType(BattleType battleType)
		{
			Ranking ranking = null;
			switch (battleType)
			{
			case BattleType.Ranking:
				ranking = Singleton<NewArenaModel>.Ref().ranking;
				break;
			case BattleType.Peak:
				ranking = Singleton<PeakModel>.Ref().NewPeak.Ranking;
				break;
			case BattleType.Standard:
				ranking = Singleton<NewArenaModel>.Ref().standard;
				break;
			}
			if (ranking == null)
			{
				return 0;
			}
			int point = (ranking.MaxScore >= ranking.LastMonthScore) ? ranking.MaxScore : ranking.LastMonthScore;
			return Singleton<MatchLevelModel>.Ref().GetRankDataFromPoint(point, (int)battleType).cfgData.rank;
		}

		public int GetTaskCurNum(Cfg_Task_JsonData taskData)
		{
			int result = 0;
			int result2 = 0;
			int result3 = 0;
			switch ((TaskType)taskData.conType)
			{
			case TaskType.FriendTask:
				return Singleton<FriendModel>.Ref().FindByTy(FriendModel.EnumFriendType.Friend).Count;
			case TaskType.RankTask:
				int.TryParse(taskData.mods, out result);
				return GetRankFromBattleType((BattleType)result);
			case TaskType.CumulativeloginTask:
				return BaseTaskInfo.loginDays;
			case TaskType.CumulativeRecharge:
				return BaseTaskInfo.totalCostMoney;
			case TaskType.CardTotalLevelTask:
				return Singleton<CardModel>.Ref().GetTotalCardLv();
			case TaskType.CollectTask:
				int.TryParse(taskData.conPara2, out result2);
				return Singleton<ItemModel>.Ref().GetOwnedItemTypeTotalNum((ItemType)result2, taskData.conPara3);
			case TaskType.SpecCardWinBattle:
				return GetBatterWinFromSelectCardType(taskData);
			case TaskType.CardSwap:
				return BaseTaskInfo.cardSwapCount;
			case TaskType.SpecTypeWinBattle:
				int.TryParse(taskData.mods, out result3);
				return GetBattleWinNumFormBattleType((BattleType)result3);
			default:
				return 0;
			}
		}

		public RepeatedField<ItemRecord> GetMultiSelectAwardItems(int selectAwardID)
		{
			if (selectAwardID < 1)
			{
				return null;
			}
			RepeatedField<ItemRecord> repeatedField = new RepeatedField<ItemRecord>();
			Cfg_SelectAward_JsonReader selectReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SelectAward_Json.json") as Cfg_SelectAward_JsonReader;
			Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			List<Cfg_SelectAward_JsonData> selectAwards = selectReader.GetSelectAwards(selectAwardID);
			if (selectAwards != null && selectAwards.Count >= 1)
			{
				for (int i = 0; i < selectAwards.Count; i++)
				{
					long serverTime = Singleton<TimeTools>.Ref().GetServerTime();
					if (!itemReader.IsBeginData(selectAwards[i].itemId, serverTime))
					{
						continue;
					}
					if (selectAwards[i].ownFilter == 1 && Singleton<CardModel>.Ref().GetActiveBaseCardByItemID(selectAwards[i].itemId) != null)
					{
						continue;
					}
					if (selectAwards[i].ownFilter != 2 || Singleton<CardModel>.Ref().GetActiveBaseCardByItemID(selectAwards[i].itemId) != null)
					{
						ItemRecord itemRecord = new ItemRecord();
						itemRecord.Index = selectAwards[i].id;
						itemRecord.ItemId = selectAwards[i].itemId;
						itemRecord.ItemNum = selectAwards[i].itemNum;
						itemRecord.Awardid = 0;
						itemRecord.AwardSelectId = selectAwards[i].id;
						repeatedField.Add(itemRecord);
					}
				}
			}
			return repeatedField;
		}

		public int GetRedPointNum()
		{
			return JudegeAchieveTaskAvavible() ? 1 : 0;
		}

		public bool JudegeAchieveTaskAvavible()
		{
			if (OwnAchieveItemPoint >= AchieveRewardTotalPoint * (BaseTaskInfo.taskPointTakeCount + 1))
			{
				return true;
			}
			Cfg_Task_JsonReader cfg_Task_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Task_Json.json") as Cfg_Task_JsonReader;
			foreach (KeyValuePair<int, List<Cfg_Task_JsonData>> achieveShowPosDicDatum in cfg_Task_JsonReader.AchieveShowPosDicData)
			{
				List<AchieveTaskItem> list = new List<AchieveTaskItem>();
				foreach (Cfg_Task_JsonData item in achieveShowPosDicDatum.Value)
				{
					if (Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(item.beginDate))
					{
						int taskCurNum = GetTaskCurNum(item);
						if (!isExistFinishTaskList(item.id) && taskCurNum >= item.conPara1)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		public void Init(RepeatedField<BagItem> bagItems)
		{
			OwnAchieveItemPoint = 0;
			if (bagItems == null || bagItems.Count < 1)
			{
				return;
			}
			Cfg_Item_JsonReader cfg_Item_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			// PORT?: the original also fetches Cfg_FlashCard_Json.json here and never uses it.
			Singleton<CfgMgr>.Ref().GetFile("Cfg_FlashCard_Json.json");
			foreach (BagItem bagItem in bagItems)
			{
				Cfg_Item_JsonData value = null;
				if (cfg_Item_JsonReader.DataInFile.TryGetValue(bagItem.Itemid, out value) && value.itemType == 7 && bagItem.Itemid == AchievePointItemID)
				{
					OwnAchieveItemPoint += bagItem.Itemnum;
				}
			}
		}

		public void OwnAchieveItemValueChange(int num)
		{
			OwnAchieveItemPoint = num;
			UITools.DispatchMessage("AchieveTaskController.OnRefreshAchievePoint", System.Array.Empty<object>());
		}

		public void MonitorAchieveTaskEvent(AwardMsg award)
		{
			if (award == null)
			{
				return;
			}
			bool flag = false;
			if (award.Bagitem != null)
			{
				ItemModel.Item item = Singleton<ItemModel>.Ref().ParseItem(award.Bagitem);
				switch ((ItemType)item.cfg.itemType)
				{
				case ItemType.Hero:
				case ItemType.Equip:
				case ItemType.Battle:
				case ItemType.Skin:
				case ItemType.Emotion:
				case ItemType.CardBack:
				case ItemType.Monument:
				case ItemType.FlashCard:
				case ItemType.Avatar:
				case ItemType.AvatarFrame:
				case ItemType.Map: // REVIVAL
					flag = true;
					break;
				case ItemType.Coin:
					if (item.cfg.itemId == AchievePointItemID)
					{
						OwnAchieveItemValueChange(item.num);
						flag = true;
					}
					break;
				}
			}
			if (flag || award.Role != null || award.Equip != null)
			{
				UITools.DispatchMessage("AchieveTaskController.OnRedPointRefresh", System.Array.Empty<object>());
			}
		}

		public void Clear()
		{
			achievementTasks.Clear();
		}

		public AchievementTask GetAchievementTaskByChapter(int chapter)
		{
			AchievementTask value = null;
			achievementTasks.TryGetValue(chapter, out value);
			return value;
		}

		private void AddAchievementTasks(AchievementTask pAchievementTask)
		{
			if (!achievementTasks.ContainsKey(pAchievementTask.Chapter))
			{
				achievementTasks.Add(pAchievementTask.Chapter, pAchievementTask);
				curChapter = pAchievementTask.Chapter;
			}
		}

		public AchievementTask UpdateAchievementTask(int chapter, int taskID)
		{
			AchievementTask achievementTaskByChapter = GetAchievementTaskByChapter(chapter);
			if (achievementTaskByChapter != null)
			{
				Task task = Utility.Find(achievementTaskByChapter.Tasks, (Task s) => s.Id == taskID);
				if (task != null)
				{
					task.State = 1;
				}
				return achievementTaskByChapter;
			}
			Debug.LogWarning(string.Format("chapter :{0} not found", chapter));
			return null;
		}

		public void UpdateAchievementTask(AchievementTask pAchievementTask)
		{
			if (pAchievementTask == null)
			{
				return;
			}
			AchievementTask achievementTaskByChapter = GetAchievementTaskByChapter(pAchievementTask.Chapter);
			if (achievementTaskByChapter == null)
			{
				AddAchievementTasks(pAchievementTask);
				return;
			}
			foreach (Task task in achievementTaskByChapter.Tasks)
			{
				Task task2 = Utility.Find(pAchievementTask.Tasks, (Task s) => s.Id == task.Id);
				if (task.Step != task2.Step)
				{
					task.Step = task2.Step;
				}
				if (task.State != task2.State)
				{
					task.State = task2.State;
				}
			}
		}

		public Cfg_CareerTask_JsonData GetCareerTask(int chapter)
		{
			Cfg_CareerTask_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_CareerTask_Json.json") as Cfg_CareerTask_JsonReader).DataInFile.TryGetValue(chapter, out value);
			return value;
		}

		public Cfg_Task_JsonData GetTask(int taskID)
		{
			Cfg_Task_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_Task_Json.json") as Cfg_Task_JsonReader).DataInFile.TryGetValue(taskID, out value);
			return value;
		}

		public AchieveAwardState GetTaskStatus(int step, int taskID)
		{
			if (GetTaskCompleteStep(taskID) > step)
			{
				return AchieveAwardState.None;
			}
			return AchieveAwardState.Available;
		}

		public int GetTaskCompleteStep(int taskID)
		{
			return GetTask(taskID).conPara1;
		}
	}
}

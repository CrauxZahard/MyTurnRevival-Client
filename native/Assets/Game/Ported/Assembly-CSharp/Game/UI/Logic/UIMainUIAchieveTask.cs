// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMainUIAchieveTask). All methods ported, incl. <ShowAwardIcon>b__17_0.
// Awake overrides UIView.Awake without calling base (as in the original); the two refresh handlers are registered by
// hand in OnEnter/OnLeave.
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_MianUI_AchieveTask_Prefab")]
	public class UIMainUIAchieveTask : UIView<UIMainUIAchieveTask>
	{
		public Sprite[] bgs;

		public Image ImgAwardBg;

		public Image ImgAward;

		public GameObject AwardNumObj;

		public TextMeshProUGUI TxtTitle;

		public RectTransform BattlePassRedPointTran;

		private AchieveTaskModel achieveTaskModel;

		private AchievementTask achievementTask;

		private Task task;

		private Cfg_CareerTask_JsonData careerTaskCfg;

		public GameObject[] PrpgressObjs;

		protected override void Awake()
		{
			GetData();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			InitUI();
			CreateRedPoint();
			UITools.ReceiveMessage("AchieveTaskController.OnRefreshAchieveTask", OnRefreshAchieveTask);
			UITools.ReceiveMessage("AchieveTaskController.OnRefreshAchieveTaskNewChapter", OnRefreshAchieveTaskNewChapter);
		}

		public override void OnLeave()
		{
			base.OnLeave();
			if (base.transform.gameObject.activeSelf)
			{
				base.transform.gameObject.SetActive(false);
			}
			UITools.RemoveMessage("AchieveTaskController.OnRefreshAchieveTask", OnRefreshAchieveTask);
			UITools.RemoveMessage("AchieveTaskController.OnRefreshAchieveTaskNewChapter", OnRefreshAchieveTaskNewChapter);
		}

		private void GetData()
		{
			achieveTaskModel = Singleton<AchieveTaskModel>.Ref();
			achievementTask = achieveTaskModel.GetAchievementTaskByChapter(achieveTaskModel.curMaxChapter);
			task = achievementTask.Tasks[0];
			careerTaskCfg = achieveTaskModel.GetCareerTask(achieveTaskModel.curMaxChapter);
		}

		private void InitUI()
		{
			if (!base.transform.gameObject.activeSelf)
			{
				base.transform.gameObject.SetActive(true);
			}
			int step = task.Step;
			int taskCompleteStep = achieveTaskModel.GetTaskCompleteStep(task.Id);
			TxtTitle.text = LanguageMgr.LanguageUI(careerTaskCfg.chapterName);
			RefreshProgress();
			ShowAwardIcon();
		}

		private void RefreshProgress()
		{
			for (int i = 0; i < 3; i++)
			{
				PrpgressObjs[i].SetActive(i < task.Step);
			}
		}

		private void ShowAwardIcon()
		{
			Cfg_Task_JsonData cfg_Task_JsonData = achieveTaskModel.GetTask(task.Id);
			AchieveTaskModel.AwardData awardDataFromAwardID = achieveTaskModel.GetAwardDataFromAwardID(cfg_Task_JsonData.awardID);
			if (awardDataFromAwardID == null)
			{
				return;
			}
			ItemType itemType = awardDataFromAwardID.ItemType;
			if (itemType == ItemType.Hero || itemType == ItemType.Equip || itemType == ItemType.Battle)
			{
				ImgAwardBg.sprite = bgs[0];
				CommonCardItem commonCardItem = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", ImgAward.transform);
				commonCardItem.Init(awardDataFromAwardID.ItemID, -1, -1, -1, -1);
				commonCardItem.HideStar();
				commonCardItem.HideTaskImg();
				commonCardItem.HideRarity();
				commonCardItem.HideNewSign();
				commonCardItem.SetTalentActive(false);
				commonCardItem.SetClickAction(delegate
				{
					OnClickEnterAchieveLayer();
				});
			}
			else
			{
				ImgAwardBg.sprite = bgs[1];
				UICommonTalentStoneItem uICommonTalentStoneItem = UxShareManager.CreateShareUI<UICommonTalentStoneItem>("UICommonTalentStoneItem", ImgAward.transform);
				uICommonTalentStoneItem.Init(awardDataFromAwardID.ItemID, awardDataFromAwardID.Num, false);
			}
		}

		private void CreateRedPoint()
		{
			Singleton<RedPointController>.Ref().CreateRedPoint(BattlePassRedPointTran, "Lobby.AchieveTask", null);
			Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.AchieveTask");
		}

		private void SyncRedPoint()
		{
			Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.AchieveTask");
		}

		public void OnClickEnterAchieveLayer()
		{
			Singleton<AchieveTaskController>.Ref().OpenAchieveLayer();
		}

		private void OnRefreshAchieveTask(params object[] param)
		{
			SyncRedPoint();
		}

		private void OnRefreshAchieveTaskNewChapter(params object[] param)
		{
			GetData();
			InitUI();
		}
	}
}

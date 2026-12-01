// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyAchieveFinalItem). All methods ported.
using Game.Config;
using Game.Manager;
using Game.Model;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyAchieveFinalItem : MonoBehaviour
	{
		public Transform ImgIcon;

		public Text TextInfo;

		public GameObject Vfx;

		[SerializeField]
		private GameObject finishFlag;

		private AchieveTaskModel _achieveTaskModel;

		private Cfg_Task_JsonData cfg;

		private int chapter;

		private Task task;

		private AchieveTaskModel.AchieveAwardState status;

		private void Awake()
		{
			_achieveTaskModel = Singleton<AchieveTaskModel>.Ref();
		}

		public void Refresh(int chapter, Task task)
		{
			this.chapter = chapter;
			this.task = task;
			cfg = _achieveTaskModel.GetTask(task.Id);
			SetStatus();
			RefreshUI();
		}

		private void RefreshUI()
		{
			ShowUIText();
			ShowhCard();
			finishFlag.SetActive(status == AchieveTaskModel.AchieveAwardState.Received);
			if (Vfx != null)
			{
				Vfx.SetActive(status == AchieveTaskModel.AchieveAwardState.Available);
			}
		}

		private void ShowUIText()
		{
			TextInfo.text = LanguageMgr.LanguageUI((status != AchieveTaskModel.AchieveAwardState.None) ? "UI_Lobby_Career_Prefab_2" : "UI_Lobby_Career_Prefab_1");
		}

		private void ShowhCard()
		{
			CommonCardDetail componentInChildren = ImgIcon.GetComponentInChildren<CommonCardDetail>();
			if (componentInChildren != null)
			{
				componentInChildren.DoRecycle();
			}
			else
			{
				UICommonTalentStoneItem componentInChildren2 = ImgIcon.GetComponentInChildren<UICommonTalentStoneItem>();
				if (componentInChildren2 != null)
				{
					componentInChildren2.DoRecycle();
				}
			}
			AchievementTask achievementTaskByChapter = _achieveTaskModel.GetAchievementTaskByChapter(_achieveTaskModel.curChapter);
			// The original calls GetTask twice; the first result is unused.
			_achieveTaskModel.GetTask(achievementTaskByChapter.Tasks[0].Id);
			Cfg_Task_JsonData taskCfg = _achieveTaskModel.GetTask(achievementTaskByChapter.Tasks[0].Id);
			AchieveTaskModel.AwardData awardDataFromAwardID = _achieveTaskModel.GetAwardDataFromAwardID(taskCfg.awardID);
			ItemType itemType = awardDataFromAwardID.ItemType;
			if (itemType == ItemType.Hero || itemType == ItemType.Equip || itemType == ItemType.Battle)
			{
				Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(awardDataFromAwardID.ItemID);
				int id = (awardDataFromAwardID.ItemType == ItemType.Hero) ? config.para1 : config.itemId;
				CardModel.CardDetail cardDetail = Singleton<CardModel>.Ref().CreateSingleCardDetail(id, 0, -1, 0, 1);
				Debug.LogWarning(string.Format("taskID:{0}, ItemID:{1}, para1:{2}", achievementTaskByChapter.Tasks[0].Id, awardDataFromAwardID.ItemID, config.para1));
				CommonCardDetail commonCardDetail = UxShareManager.CreateShareUI<CommonCardDetail>("CommonCardDetail", ImgIcon);
				commonCardDetail.Init(cardDetail, false, false);
				commonCardDetail.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
			}
			else
			{
				UICommonTalentStoneItem uICommonTalentStoneItem = UxShareManager.CreateShareUI<UICommonTalentStoneItem>("UICommonTalentStoneItemBig", ImgIcon);
				Debug.LogWarning(string.Format("taskID:{0}, ItemID:{1}, Num:{2}", achievementTaskByChapter.Tasks[0].Id, awardDataFromAwardID.ItemID, awardDataFromAwardID.Num));
				uICommonTalentStoneItem.Init(awardDataFromAwardID.ItemID, awardDataFromAwardID.Num, true);
			}
		}

		private void SetStatus()
		{
			if (task.State == 1)
			{
				status = AchieveTaskModel.AchieveAwardState.Received;
			}
			else
			{
				status = (task.Step < cfg.conPara1) ? AchieveTaskModel.AchieveAwardState.None : AchieveTaskModel.AchieveAwardState.Available;
			}
		}

		public void OnClickTaskAward()
		{
			Debug.LogWarning(string.Format("OnClickTaskAward OnReqFinalReward chapter:{0}", chapter));
			if (status != AchieveTaskModel.AchieveAwardState.None && status != AchieveTaskModel.AchieveAwardState.Received)
			{
				Singleton<AchieveTaskController>.Ref().OnReqFinalReward(chapter, task.Id);
			}
		}
	}
}

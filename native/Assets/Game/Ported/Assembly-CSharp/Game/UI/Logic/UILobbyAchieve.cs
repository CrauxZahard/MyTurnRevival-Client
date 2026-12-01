// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyAchieve). All methods ported.
using Tools;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyAchieve : BaseLayer
	{
		public RectTransform TopRoot;

		private UIMainUITopBars UIMainUITopBars;

		public UILobbyAchieveItem[] ItemTask;

		public UILobbyAchieveFinalItem ItemFinallTask;

		public Text TextChapterName;

		public Button BtnNext;

		public Button BtnPre;

		public Image ImgBg;

		private const string ImgBgPath = "SglPic_Bg_Career";

		private AchieveTaskModel achieveTaskModel;

		private AchieveTaskController achieveTaskController;

		private void Awake()
		{
			achieveTaskModel = Singleton<AchieveTaskModel>.Ref();
			achieveTaskController = Singleton<AchieveTaskController>.Ref();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			CreateTopUI();
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			ReleaseTopUI();
		}

		private void InitUI()
		{
			LoadBackground();
			RefreshItemUI();
			RefreshButton();
		}

		private void LoadBackground()
		{
			if (ImgBg != null)
			{
				ImgBg.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(ImgBgPath));
			}
		}

		private void CreateTopUI()
		{
			if (UIMainUITopBars == null)
			{
				UIMainUITopBars = UILobbyMainUILayer.CreateUITopBars(this, TopRoot.transform, LanguageMgr.LanguageUI("UI_Lobby_MainLayer_Prefab_15"), (UIMainUITopBars.StateMask)72);
			}
		}

		private void ReleaseTopUI()
		{
			if (UIMainUITopBars != null)
			{
				UIMainUITopBars.DoRecycle();
				UIMainUITopBars = null;
			}
		}

		private void RefreshItemUI()
		{
			AchievementTask achievementTaskByChapter = achieveTaskModel.GetAchievementTaskByChapter(achieveTaskModel.curChapter);
			Cfg_CareerTask_JsonData careerTask = achieveTaskModel.GetCareerTask(achievementTaskByChapter.Chapter);
			TextChapterName.text = LanguageMgr.LanguageUI(careerTask.chapterName);
			int count = achievementTaskByChapter.Tasks.Count;
			for (int i = 0; i < count - 1; i++)
			{
				ItemTask[i].Refresh(achievementTaskByChapter.Chapter, achievementTaskByChapter.Tasks[i + 1]);
			}
			ItemFinallTask.Refresh(achievementTaskByChapter.Chapter, achievementTaskByChapter.Tasks[0]);
		}

		private void RefreshButton()
		{
			BtnNext.interactable = achieveTaskController.CheckNextButton();
			BtnPre.interactable = achieveTaskController.CheckPreButton();
		}

		public void OnClickNextChapter()
		{
			achieveTaskController.NextChapter();
		}

		public void OnClickPreChapter()
		{
			achieveTaskController.PreChapter();
		}

		[EventMethod("AchieveTaskController.OnRefreshAchieveTask")]
		private void OnRefreshItem(params object[] param)
		{
			InitUI();
		}

		[EventMethod("AchieveTaskController.OnRefreshAchieveTaskNewChapter")]
		private void OnRefreshAchievePoint(params object[] param)
		{
			InitUI();
		}
	}
}

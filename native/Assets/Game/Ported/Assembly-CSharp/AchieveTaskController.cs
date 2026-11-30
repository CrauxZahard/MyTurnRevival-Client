// Ported from the 2.1 arm64 build (AchieveTaskController, global namespace).
// All methods ported. Revival: none.
using System;
using System.IO;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;

public class AchieveTaskController
{
	private PBNetMgr mPBNetMgr;

	public const string ProtRsp2701 = "Rsp2701";

	public static readonly int PID2701 = 2701;

	public const string ProtRsp2702 = "Rsp2702";

	public static readonly int PID2702 = 2702;

	public const string RefreshAchieveTask = "AchieveTaskController.OnRefreshAchieveTask";

	public const string RefreshAchieveTaskNewChapter = "AchieveTaskController.OnRefreshAchieveTaskNewChapter";

	public const string RefreshAchieveAchievePoint = "AchieveTaskController.OnRefreshAchievePoint";

	public const string RedPointRefreshEvent = "AchieveTaskController.OnRedPointRefresh";

	public AchieveTaskController()
	{
		mPBNetMgr = Singleton<PBNetMgr>.Ref();
		mPBNetMgr.RegMessage(PID2701, OnRsp2701);
		mPBNetMgr.RegMessage(PID2702, OnRsp2702);
	}

	public void OnReq2701(int chapter, Action<AddField> action = null)
	{
		Debug.LogWarning(string.Format("OnReq2701 chapter:{0}", chapter));
		request2701 request = new request2701();
		request.Chapter = chapter;
		mPBNetMgr.SendMessage(PID2701, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2701(AddField extMessage, Stream stream)
	{
		response2701 response = response2701.Parser.ParseFrom(stream);
		Debug.LogWarning(string.Format("OnRsp2701.................................{0}", response.AchievementTask.Chapter));
		Singleton<AchieveTaskModel>.Ref().UpdateAchievementTask(response.AchievementTask);
		if (response.AchievementTask.Chapter > Singleton<AchieveTaskModel>.Ref().curMaxChapter)
		{
			Singleton<AchieveTaskModel>.Ref().curMaxChapter = response.AchievementTask.Chapter;
			UITools.DispatchMessage(RefreshAchieveTaskNewChapter, Array.Empty<object>());
		}
		Singleton<AchieveTaskModel>.Ref().curChapter = response.AchievementTask.Chapter;
		UITools.DispatchMessage(RefreshAchieveTask, response.AchievementTask.Chapter);
		return true;
	}

	public void OnReqFinalReward(int chapter, int taskId, Action<AddField> action = null)
	{
		// PORT?: the original passes null, not action (mov x3, xzr; b OnReq2702).
		OnReq2702(chapter, taskId, null);
	}

	public void OnReq2702(int chapter, int taskId, Action<AddField> action = null)
	{
		request2702 request = new request2702();
		request.Chapter = chapter;
		request.TaskId = taskId;
		mPBNetMgr.SendMessage(PID2702, request, action, true, PBNetMgr.EnumLoadingStyle.CommonLoading);
	}

	private bool OnRsp2702(AddField extMessage, Stream stream)
	{
		response2702 response = response2702.Parser.ParseFrom(stream);
		Singleton<AchieveTaskModel>.Ref().UpdateAchievementTask(response.Chapter, response.TaskId);
		Singleton<AwardController>.Ref().ShowCommonAward(response.Awards, true, "", true, null);
		UITools.DispatchMessage(RedPointRefreshEvent, Array.Empty<object>());
		UITools.DispatchMessage(RefreshAchieveTask, response.Chapter);
		return true;
	}

	public void InitAchievementTask(AchievementTask pAchievementTask)
	{
		Singleton<AchieveTaskModel>.Ref().UpdateAchievementTask(pAchievementTask);
		Singleton<AchieveTaskModel>.Ref().curMaxChapter = pAchievementTask.Chapter;
	}

	public void InitThisChapter()
	{
		int curChapter = Singleton<AchieveTaskModel>.Ref().curChapter;
		if (Singleton<AchieveTaskModel>.Ref().GetAchievementTaskByChapter(curChapter) != null)
		{
			UITools.DispatchMessage(RefreshAchieveTask, curChapter);
		}
	}

	public bool CheckNextButton()
	{
		int curChapter = Singleton<AchieveTaskModel>.Ref().curChapter;
		return curChapter < Singleton<AchieveTaskModel>.Ref().curMaxChapter;
	}

	public bool CheckPreButton()
	{
		return Singleton<AchieveTaskModel>.Ref().curChapter > 1;
	}

	public bool NextChapter()
	{
		int curChapter = Singleton<AchieveTaskModel>.Ref().curChapter;
		if (curChapter == Singleton<AchieveTaskModel>.Ref().curMaxChapter)
		{
			return false;
		}
		int chapter = curChapter + 1;
		Debug.LogWarning(string.Format("NextChapter chapter:{0}", chapter));
		AchievementTask achievementTask = Singleton<AchieveTaskModel>.Ref().GetAchievementTaskByChapter(chapter);
		Debug.LogWarning(string.Format("NextChapter achievementTask:{0}", achievementTask));
		if (achievementTask == null)
		{
			return false;
		}
		Singleton<AchieveTaskModel>.Ref().curChapter = chapter;
		UITools.DispatchMessage(RefreshAchieveTask, chapter);
		return true;
	}

	public bool PreChapter()
	{
		int curChapter = Singleton<AchieveTaskModel>.Ref().curChapter;
		Debug.LogWarning(string.Format("PreChapter chapter:{0}", curChapter));
		int chapter = curChapter - 1;
		if (chapter == 0)
		{
			return false;
		}
		if (Singleton<AchieveTaskModel>.Ref().GetAchievementTaskByChapter(chapter) != null)
		{
			Singleton<AchieveTaskModel>.Ref().curChapter = chapter;
			UITools.DispatchMessage(RefreshAchieveTask, chapter);
		}
		else
		{
			OnReq2701(chapter);
		}
		return true;
	}

	public int GetAvailableReward()
	{
		AchieveTaskModel achieveTaskModel = Singleton<AchieveTaskModel>.Ref();
		AchievementTask achievementTask = achieveTaskModel.GetAchievementTaskByChapter(achieveTaskModel.curMaxChapter);
		foreach (Task task in achievementTask.Tasks)
		{
			Game.Config.Cfg_Task_JsonData taskData = achieveTaskModel.GetTask(task.Id);
			if (task.Step >= taskData.conPara1 && task.State == 0)
			{
				return 1;
			}
		}
		return 0;
	}

	public void OpenAchieveLayer()
	{
		Intent intent = new Intent(LayerType.UI_Lobby_Career_Prefab);
		intent.SetAction(1026);
		LayerManager.ShowLayer(intent);
	}
}

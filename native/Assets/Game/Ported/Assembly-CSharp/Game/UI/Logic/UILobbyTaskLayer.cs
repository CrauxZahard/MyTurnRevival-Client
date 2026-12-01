// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyTaskLayer incl. <>c__DisplayClass15_0, <RefreshTaskCo>d__24).
// All methods ported, incl. the .ctor field initializer.
using Tools;
using System;
using System.Collections;
using System.Collections.Generic;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyTaskLayer : BaseDialogLayer
	{
		public LoopListView LoopListView;

		public Text TitleTxt;

		public Text TextDate;

		private ActiveType _curTaskType;

		public Toggle ToggleDay;

		public Toggle ToggleWeek;

		public Toggle ToggleMonth;

		private bool isInit = true;

		[SerializeField]
		private GameObject EmptyObjectUI;

		[SerializeField]
		private RectTransform[] RedPoints;

		public const string taskTypeTabName = "taskTypeTabName";

		private ActiveTaskModel activeTaskModel;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_curTaskType = (ActiveType)extras.GetInt(taskTypeTabName);
			}
			activeTaskModel = Singleton<ActiveTaskModel>.Ref();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
		}

		private void Start()
		{
			ReqTask(RefreshRedPointTaskType);
		}

		private void ReqTask(Action callback = null)
		{
			Singleton<ActiveTaskController>.Ref().OnReq2068(delegate
			{
				CreateRedPoint();
				if (callback != null)
				{
					callback();
				}
			});
		}

		private void ShowRunTime()
		{
			long serverTime = Singleton<TimeTools>.Ref().GetServerTime();
			TimeSpan timeSpan = TimeTools.ConvertToDateTime(activeTaskModel.curActiveTask.nextTaskResetTime[(int)_curTaskType]) - TimeTools.ConvertToDateTime(serverTime);
			int days = timeSpan.Days;
			int hours = timeSpan.Hours;
			int minutes = timeSpan.Minutes;
			if (TextDate != null)
			{
				string text;
				if (days >= 1)
				{
					text = string.Format(Game.Manager.LanguageMgr.LanguageUI("UI_Lobby_BattlePassTask_Prefab_5"), days);
				}
				else if (hours >= 1)
				{
					text = string.Format(Game.Manager.LanguageMgr.LanguageUI("UI_Lobby_BattlePassTask_Prefab_6"), hours);
				}
				else
				{
					text = string.Format(Game.Manager.LanguageMgr.LanguageUI("UI_Lobby_BattlePassTask_Prefab_8"), minutes);
				}
				TextDate.text = text;
			}
		}

		private void ShowEmptyUI()
		{
			List<ActiveTaskModel.WarOrderTask> value = null;
			bool flag = activeTaskModel.curActiveTask.warOrderTaskDic.TryGetValue((int)_curTaskType, out value);
			bool flag2 = false;
			if (value != null && flag)
			{
				flag2 = value.Count > 0;
			}
			EmptyObjectUI.SetActive(!flag2);
		}

		private void RefreshTask()
		{
			ShowRunTime();
			ShowEmptyUI();
			if (isInit)
			{
				isInit = false;
				LoopListView.ClearSnapData();
				List<ActiveTaskModel.WarOrderTask> value;
				if (activeTaskModel.curActiveTask.warOrderTaskDic.TryGetValue((int)_curTaskType, out value))
				{
					LoopListView.InitListView(value.Count, OnGetItemByIndex);
				}
			}
			else
			{
				LoopListView.ClearSnapData();
				List<ActiveTaskModel.WarOrderTask> value2;
				if (activeTaskModel.curActiveTask.warOrderTaskDic.TryGetValue((int)_curTaskType, out value2))
				{
					LoopListView.SetListItemCount(value2.Count);
				}
			}
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int i)
		{
			List<ActiveTaskModel.WarOrderTask> value = null;
			if (activeTaskModel.curActiveTask.warOrderTaskDic.TryGetValue((int)_curTaskType, out value))
			{
				LoopListViewItem loopListViewItem = listView.NewListViewItem("UI_Lobby_BattlePassTaskItem_Prefab");
				loopListViewItem.GetComponent<ActiveTaskItem>().OnInit(value[i]);
				return loopListViewItem;
			}
			return null;
		}

		public void OnClickTaskType(Toggle toggle)
		{
			if (toggle.isOn)
			{
				isInit = true;
				GetLobbyTypeFromToggle(toggle);
				RefreshTask();
				RefreshRedPointTaskType();
			}
		}

		private void GetLobbyTypeFromToggle(Toggle toggle)
		{
			_curTaskType = (ActiveType)toggle.GetComponent<GameObjectData>().IntValue;
		}

		[EventMethod("Rsp2068")]
		private void OnRefreshTask(params object[] param)
		{
			RefreshTask();
		}

		[EventMethod("Rsp2069")]
		private void RefreshTaskDelay(params object[] param)
		{
			RefreshRedPointTaskAward();
			StartCoroutine(RefreshTaskCo());
		}

		private IEnumerator RefreshTaskCo()
		{
			yield return Game.Constant.WaitSec1;
			RefreshTask();
		}

		private void CreateRedPoint()
		{
			Singleton<RedPointController>.Ref().CreateRedPoint(RedPoints[0], "Lobby.TaskDay");
			Singleton<RedPointController>.Ref().CreateRedPoint(RedPoints[1], "Lobby.TaskWeek");
			Singleton<RedPointController>.Ref().CreateRedPoint(RedPoints[2], "Lobby.TaskMonth");
			Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.TaskDay");
			Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.TaskWeek");
			Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.TaskMonth");
		}

		private void RefreshRedPointTaskType()
		{
			if (Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.BattlePassTask) >= 1)
			{
				Singleton<RedPointController>.Ref().OnSyncStateRedPosProto(RedPosType.BattlePassTask, (int)_curTaskType, 1);
			}
		}

		private void RefreshRedPointTaskAward()
		{
			int taskRedNumLocal = activeTaskModel.GetTaskRedNumLocal();
			RedPointController redPointController = Singleton<RedPointController>.Ref();
			if (taskRedNumLocal != 0)
			{
				redPointController.OnSyncStateRedPointMessage(RedPosType.BattlePassTaskAward);
			}
			else
			{
				redPointController.OnSyncStateRedPosProto(RedPosType.BattlePassTaskAward, 0, 1);
			}
		}
	}
}

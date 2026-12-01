// Ported from the 2.1 arm64 build (Game.UI.Logic.ActiveTaskItem). All methods ported, incl. the .ctor field initializer.
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class ActiveTaskItem : LoopListViewItem
	{
		public GameObject UnFinishTaskObj;

		public Image AwardImg;

		public Image Progress;

		public Text TaskDes;

		public Text FinishTxt;

		public Text TextProgress;

		public Text AwardNum;

		public GameObject AwardEffect;

		public Image AvatarIcon;

		public GameObject AwardObj;

		public GameObject FinishTaskObj;

		private ActiveTaskModel.WarOrderTask _taskData;

		private Vector3 _defauleRewardScale = new Vector3(0.45f, 0.45f, 0.45f);

		private void OnDestroy()
		{
			_taskData = null;
		}

		public void OnInit(ActiveTaskModel.WarOrderTask taskData)
		{
			_taskData = taskData;
			ShowAwardIcon();
			ShowTaskProgress();
			FullUI();
		}

		private void FullUI()
		{
			if (_taskData != null)
			{
				switch (_taskData.state)
				{
				case ActiveTaskModel.AwardState.CanReceived:
					SetUnReceivedTaskState();
					break;
				case ActiveTaskModel.AwardState.Received:
					SetCanReceivedTaskState();
					break;
				}
			}
		}

		private void SetCanReceivedTaskState()
		{
			ShowTaskObj();
			ShowAwardObj();
			SetAvatarIcon();
		}

		private void SetUnReceivedTaskState()
		{
			ShowTaskObj();
			ShowAwardObj();
			SetAvatarIcon();
		}

		private void ShowTaskObj()
		{
			bool active = false;
			bool active2 = false;
			if (_taskData != null)
			{
				active = _taskData.state == ActiveTaskModel.AwardState.CanReceived;
				active2 = _taskData.state == ActiveTaskModel.AwardState.Received;
			}
			UnFinishTaskObj.gameObject.SetActive(active);
			FinishTaskObj.gameObject.SetActive(active2);
			AwardEffect.SetActive(active2);
		}

		private void ShowAwardObj()
		{
			bool active = false;
			if (_taskData != null)
			{
				active = _taskData.state != ActiveTaskModel.AwardState.NoneTask;
			}
			AwardObj.gameObject.SetActive(active);
		}

		private void SetAvatarIcon()
		{
			bool active = false;
			if (_taskData != null && _taskData.taskData.taskIcon != null)
			{
				AvatarIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_taskData.taskData.taskIcon);
				active = true;
			}
			AvatarIcon.transform.parent.gameObject.SetActive(active);
		}

		private Cfg_Item_JsonData GetItemData(int itemType, int conPara)
		{
			Cfg_Item_JsonReader cfg_Item_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			switch (itemType)
			{
			case 6:
				return cfg_Item_JsonReader.GetItemDataFromBattleItemCfgId(conPara);
			case 5:
				return cfg_Item_JsonReader.GetItemDataFromEquipCfgId(conPara);
			case 3:
				return cfg_Item_JsonReader.GetItemDataFromHeroCfgId(conPara);
			default:
				return null;
			}
		}

		private void SetTaskData()
		{
			ShowAwardIcon();
			ShowTaskProgress();
		}

		private void ShowAwardIcon()
		{
			if (_taskData == null)
			{
				return;
			}
			Cfg_Item_JsonReader cfg_Item_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			List<ItemModel.Item> list = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader).BuildAwardItemList(_taskData.taskData.awardID);
			for (int i = 0; i < list.Count; i++)
			{
				ItemModel.Item item = list[i];
				Cfg_Item_JsonData value = null;
				if (!cfg_Item_JsonReader.DataInFile.TryGetValue(item.id, out value))
				{
					continue;
				}
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(value.icon);
				if (sprite != null)
				{
					if (!AwardImg.gameObject.activeSelf)
					{
						AwardImg.gameObject.SetActive(true);
					}
					AwardImg.sprite = sprite;
					AwardImg.SetNativeSize();
					AwardImg.transform.localScale = _defauleRewardScale;
					AwardNum.text = item.num.ToString();
				}
			}
		}

		private void ShowTaskProgress()
		{
			bool flag = false;
			if (_taskData != null)
			{
				int step = _taskData.step;
				int conPara = _taskData.taskData.conPara1;
				flag = step >= conPara;
				// As in the original: the bool (1 when complete) goes into state; 1 is AwardState.Received, which FullUI
				// treats as "can receive" here.
				_taskData.state = (ActiveTaskModel.AwardState)(flag ? 1 : 0);
				TaskDes.text = (step >= conPara) ? _taskData.taskData.taskCompleteDesc : _taskData.taskData.taskDesc;
				FinishTxt.text = (step >= conPara) ? LanguageMgr.LanguageUI("UI_NewMainUI_TaskFinishState") : "";
				TextProgress.text = (step >= conPara) ? "" : string.Format("<color=#FFF0B4>{0}</color><color=#FEB470>/{1}</color>", _taskData.step, _taskData.taskData.conPara1);
				Progress.fillAmount = (float)_taskData.step / (float)_taskData.taskData.conPara1;
			}
			AwardEffect.SetActive(flag);
		}

		public void ClickReward()
		{
			Debug.LogWarning(string.Format("ClickReward {0}, {1}, {2}", _taskData.serverState, _taskData.step, _taskData.taskData.conPara1));
			if (_taskData != null && _taskData.serverState != ActiveTaskModel.AwardState.Received && _taskData.step >= _taskData.taskData.conPara1 && Time.time - Singleton<ActiveTaskModel>.Ref().lastTaskItemClickTime > 2f)
			{
				Singleton<ActiveTaskModel>.Ref().lastTaskItemClickTime = Time.time;
				ResourceAnimEvent();
				Singleton<ActiveTaskController>.Ref().OnReq2069(_taskData.taskType, _taskData.taskId, 0);
			}
		}

		private void ResourceAnimEvent()
		{
			ResourceAnimController.ResourceEvent resourceEvent = Singleton<ResourceAnimController>.Ref().CreateResourceEvent(18, AwardImg.transform.position);
			Singleton<ResourceAnimController>.Ref().AddEvent(resourceEvent, true);
		}
	}
}

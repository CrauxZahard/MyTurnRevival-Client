// Ported from the 2.1 arm64 build (Game.UI.Logic.UIActivityCommonTaskItem). All methods ported, incl. the lambdas
// <OnClickMagiceItem>b__54_0 and <OnClickChange>b__58_0; field initializers from .ctor; [Header] string read from the .so.
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIActivityCommonTaskItem : MonoBehaviour
	{
		public Image ImgBackgroud;

		public GameObject PanelAward;

		public Image ImgAwardIcon;

		public Text TxtAwardNum;

		public Image ImgFinish;

		public GameObject AwardObj2;

		public Image ImgAwardIcon2;

		public Text TxtAwardNum2;

		public Text TxtAwardStep;

		public Text TxtName;

		public Text TxtTaskTime;

		public Text TxtTaskEnd;

		public GameObject UnlockObj;

		public Text TxtLuckTime;

		public GameObject BtnChange;

		public Text TxtBtn;

		public GameObject SkinFlagObj;

		public GameObject SkinFlagObj2;

		[Header("特效")]
		public GameObject AwardEffect;

		private string NONE_AWARDICON_PATH = "UI_Lobby_Activity_Adventure_Mark";

		private string _normal_background_path = "";

		private string _finish_background_path = "";

		private string _received_backgroud_path = "";

		private string _finish_award_mark_path = "";

		private string _awardDes = "";

		private string _awardName = "";

		private int _awardId;

		private int _magicItemId;

		private int _magicItemNum;

		private bool _taskIsOpen = true;

		private Cfg_EventConfig_JsonData _eventCfg;

		private ActivityModel.ActivityTask _taskData;

		private const float deltaTime = 1f;

		private float clickTime;

		public ActivityModel.ActivityTask taskStats
		{
			get
			{
				return _taskData;
			}
			set
			{
				Reset();
				_taskData = value;
				RefreshUI();
			}
		}

		// The original only checks the sign of param.Length (an empty array throws on param[0]).
		public void OnInitUIPath(params object[] param)
		{
			if (param == null || param.Length < 0)
			{
				return;
			}
			_eventCfg = param[0] as Cfg_EventConfig_JsonData;
			if (_eventCfg == null)
			{
				Debug.LogError("Init EventConfig is fail!!!");
				return;
			}
			_normal_background_path = _eventCfg.unfinishedTaskImage;
			_finish_background_path = _eventCfg.taskCompletedImage;
			_received_backgroud_path = _eventCfg.receiveImage;
			_finish_award_mark_path = _eventCfg.sealImage;
		}

		private void Reset()
		{
			SetGameObjectShow(SkinFlagObj, false);
			SetUnlockObjShow(false);
			SetImgFinishShow(false);
			SetBtnShow(false);
			SetTxtStr(TxtName, "");
			SetTxtStr(TxtAwardStep, "");
			SetTxtStr(TxtTaskEnd, "");
			SetTxtStr(TxtTaskTime, "");
			SetTxtStr(TxtLuckTime, "");
			_magicItemNum = 0;
			_taskIsOpen = true;
			_awardDes = "";
			_awardName = "";
			_awardId = 0;
			_magicItemId = 0;
		}

		private void RefreshUI()
		{
			if (_taskData != null)
			{
				_awardId = _taskData.taskCfg.awardID;
				SetTaskStatus();
			}
		}

		private void SetTaskStatus()
		{
			string imgBackground = "";
			switch (_taskData.taskStats)
			{
			case ActivityModel.ActivityStatus.None:
				imgBackground = _normal_background_path;
				SetNoneStatus();
				break;
			case ActivityModel.ActivityStatus.Finished:
				imgBackground = _finish_background_path;
				SetFinishStatues();
				break;
			case ActivityModel.ActivityStatus.Received:
				imgBackground = _received_backgroud_path;
				SetReceivedStatus();
				break;
			}
			SetContentTxt();
			SetImgBackground(imgBackground);
			SetAwardIcon(_awardId);
		}

		private void SetFinishStatues()
		{
			LoadSprite(ImgFinish, _finish_award_mark_path);
			SetImgFinishShow(true);
			SetBtnShow(_taskData.taskCfg.conType == 18);
			SetGameObjectShow(AwardEffect, false);
		}

		private void SetReceivedStatus()
		{
			SetGameObjectShow(AwardEffect, true);
		}

		private void SetNoneStatus()
		{
			switch (_taskData.ActivityStats)
			{
			case ActivityModel.ActivityOpnSta.None:
			{
				string str = LanguageMgr.LanguageUI("UI_CommonActivity_Tip03");
				_taskIsOpen = false;
				_awardId = 0;
				SetTxtStr(TxtLuckTime, str);
				break;
			}
			case ActivityModel.ActivityOpnSta.End:
			{
				string str2 = LanguageMgr.LanguageUI("UI_CommonActivity_Tip04");
				_taskIsOpen = false;
				SetTxtStr(TxtTaskEnd, str2);
				break;
			}
			case ActivityModel.ActivityOpnSta.Start:
				if (_taskData.taskCfg.beginDate >= 1 && !Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(_taskData.taskCfg.beginDate))
				{
					ActivityModel activityModel = Singleton<ActivityModel>.Ref();
					string str3 = LanguageMgr.LanguageUI("UI_CommonActivity_Tip02");
					string timeStr = activityModel.GetTimeStr(str3, _taskData.taskCfg.beginDate, true);
					_awardId = 0;
					SetTxtStr(TxtLuckTime, timeStr);
					_taskIsOpen = false;
				}
				else if (_taskData.taskCfg.endDate >= 1 && Singleton<TimeTools>.Ref().IsEqualOrGreaterThan(_taskData.taskCfg.endDate))
				{
					SetTxtStr(TxtTaskEnd, LanguageMgr.LanguageUI("UI_CommonActivity_Tip01"));
					_taskIsOpen = false;
				}
				break;
			}
			string str4 = "";
			if (_taskIsOpen)
			{
				ActivityModel activityModel2 = Singleton<ActivityModel>.Ref();
				string str5 = LanguageMgr.LanguageUI("UI_CommonActivity_Tip05");
				str4 = activityModel2.GetTimeStr(str5, _taskData.taskCfg.endDate, false);
			}
			SetTxtStr(TxtTaskTime, str4);
			SetUnlockObjShow(!_taskIsOpen);
			SetBtnShow(_taskIsOpen && _taskData.taskCfg.conType == 18);
			SetGameObjectShow(AwardEffect, false);
		}

		private void SetImgBackground(string path)
		{
			if (ImgBackgroud != null)
			{
				LoadSprite(ImgBackgroud, path);
			}
		}

		private void SetContentTxt()
		{
			if (_taskIsOpen)
			{
				SetTxtStr(TxtName, _taskData.taskCfg.taskDesc);
				if (_taskData.taskCfg.conType != 18)
				{
					SetTxtStr(TxtAwardStep, string.Format(LanguageMgr.LanguageUI("UI_CommonActivity_Tip12"), _taskData.step, _taskData.taskCfg.conPara1.ToString()));
				}
			}
		}

		private void SetUnlockObjShow(bool show)
		{
			if (UnlockObj != null && UnlockObj.activeSelf != show)
			{
				UnlockObj.SetActive(show);
			}
			BtnChange.gameObject.SetActive(!show);
			PanelAward.gameObject.SetActive(!show);
		}

		private void SetImgFinishShow(bool show)
		{
			if (ImgFinish != null && ImgFinish.gameObject.activeSelf != show)
			{
				ImgFinish.gameObject.SetActive(show);
			}
		}

		private void SetBtnShow(bool show)
		{
			if (BtnChange != null && BtnChange.activeSelf != show)
			{
				BtnChange.SetActive(show);
			}
			TxtBtn.text = LanguageMgr.LanguageUI("UI_CommonActivity_Tip06");
		}

		private void LoadSprite(Image imgIcon, string path)
		{
			if (imgIcon != null)
			{
				imgIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(path);
			}
		}

		private void SetTxtStr(Text txt, string str)
		{
			if (txt != null)
			{
				txt.text = str;
			}
		}

		private void SetAwardIconAndTxtNum(Image img, Text text, string iconPath, int num)
		{
			LoadSprite(img, iconPath);
			text.text = (num > 1) ? num.ToString() : "";
		}

		private void SetAwardIcon(int awardId)
		{
			if (!ImgAwardIcon.gameObject.activeSelf)
			{
				return;
			}
			if (awardId == 0)
			{
				SetGameObjectShow(AwardObj2, false);
				SetGameObjectShow(SkinFlagObj2, false);
				SetAwardIconAndTxtNum(ImgAwardIcon, TxtAwardNum, LoadConfigMgr.GetResourceCode(NONE_AWARDICON_PATH), 0);
				ImgAwardIcon.transform.localScale = Vector3.one;
				return;
			}
			Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(awardId);
			if (config == null)
			{
				return;
			}
			if (config.itemId1 >= 1)
			{
				Cfg_Item_JsonData config2 = Cfg_Item_JsonReader.GetConfig(config.itemId1);
				SetGameObjectShow(AwardObj2, false);
				SetGameObjectShow(SkinFlagObj2, false);
				SetAwardIconAndTxtNum(ImgAwardIcon, TxtAwardNum, config2.icon, config.itemNum1);
				ImgAwardIcon.transform.localScale = Vector3.one * 0.5f;
				SetGameObjectShow(SkinFlagObj, config2.GetItemType() == ItemType.Skin);
			}
			if (config.itemId2 >= 1)
			{
				Cfg_Item_JsonData config3 = Cfg_Item_JsonReader.GetConfig(config.itemId2);
				AwardObj2.gameObject.SetActive(true);
				SetAwardIconAndTxtNum(ImgAwardIcon2, TxtAwardNum2, config3.icon, config.itemNum2);
				ImgAwardIcon2.transform.localScale = Vector3.one * 0.5f;
				SetGameObjectShow(SkinFlagObj2, config3.GetItemType() == ItemType.Skin);
			}
		}

		private void SetGameObjectShow(GameObject obj, bool show)
		{
			if (obj != null && obj.activeSelf != show)
			{
				obj.SetActive(show);
			}
		}

		public void OnClickAwardTips()
		{
			if (ImgAwardIcon.gameObject.activeSelf && _awardId != 0)
			{
				Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(_awardId);
				if (config != null && config.itemId1 >= 1)
				{
					Cfg_Item_JsonData config2 = Cfg_Item_JsonReader.GetConfig(config.itemId1);
					UITools.ShowItemTips(config2.itemName, config2.itemDesc, 1);
				}
			}
		}

		public void OnClickAward2Tips()
		{
			if (ImgAwardIcon2.gameObject.activeSelf && _awardId != 0)
			{
				Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(_awardId);
				if (config != null && config.itemId2 >= 1)
				{
					Cfg_Item_JsonData config2 = Cfg_Item_JsonReader.GetConfig(config.itemId2);
					UITools.ShowItemTips(config2.itemName, config2.itemDesc, 1);
				}
			}
		}

		private void OnClickMagiceItem()
		{
			UISelectAwardLayer.ResItemNum = _magicItemNum;
			RepeatedField<ItemRecord> targetedItems = Singleton<ItemModel>.Ref().GetTargetedItems(_magicItemId, _magicItemNum);
			if (targetedItems != null && targetedItems.Count >= 1)
			{
				AwardController.ShowSelectAwardLayer(_magicItemId, targetedItems, null, delegate(int selectItemID)
				{
					if (selectItemID >= 1)
					{
						Singleton<ActiveTaskController>.Ref().OnReq2507(_taskData.activityId, _taskData.taskId, selectItemID, null);
					}
				}, "", true, true);
			}
		}

		public void OnClickAward()
		{
			if (_taskData != null && _taskData.taskStats == ActivityModel.ActivityStatus.Received)
			{
				if (_magicItemId >= 1)
				{
					OnClickMagiceItem();
				}
				else
				{
					Singleton<ActiveTaskController>.Ref().OnReq2507(_taskData.activityId, _taskData.taskId, 0, null);
				}
			}
		}

		public void OnClickChange()
		{
			if (_taskData == null)
			{
				return;
			}
			Debug.LogFormat("OnClickChange =======ActivityId:{0} ,taskid:{1} ", _taskData.activityId, _taskData.taskId);
			if (_taskData.taskCfg.conType != 18)
			{
				return;
			}
			string[] array = _taskData.taskCfg.conPara2.Split(';');
			if (int.Parse(array[1]) == 0)
			{
				Singleton<TeamLineupController>.Ref().ShowTeamLineupChooseDialog(TeamLineupModel.TeamLineupChooseType.TrialLevel, delegate
				{
					Singleton<ActiveTaskController>.Ref().OnReq2509(_taskData.activityId, _taskData.taskId, null);
				}, null, _taskData.activityName);
			}
			else if (Time.time - clickTime > 1f)
			{
				clickTime = Time.time;
				Singleton<ActiveTaskController>.Ref().OnReq2509(_taskData.activityId, _taskData.taskId, null);
			}
		}
	}
}

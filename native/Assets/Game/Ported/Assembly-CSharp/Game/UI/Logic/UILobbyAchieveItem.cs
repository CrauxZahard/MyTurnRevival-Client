// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyAchieveItem). All methods ported.
using Game.Config;
using Game.Manager;
using Game.Model;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyAchieveItem : MonoBehaviour
	{
		public Image ImgIcon;

		public Text AwardNum;

		public Text TextTitle;

		public Text TextNo;

		public Text TextPrpgress;

		public Image Prpgress;

		public GameObject Vfx;

		[SerializeField]
		private Color[] textNoColors;

		[SerializeField]
		private Color[] textTitleColors;

		[SerializeField]
		private Sprite[] bgs;

		[SerializeField]
		private Image bg;

		[SerializeField]
		private GameObject finishFlag;

		private AchieveTaskModel _achieveTaskModel;

		private Cfg_Task_JsonData cfg;

		private int chapter;

		private Task task;

		private AchieveTaskModel.AchieveAwardState status;

		private UICommonItemIconBase _commonItemIcon;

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
			ShowUI();
			ShowAwardIcon();
		}

		private void RefreshUI()
		{
			ShowUI();
			ShowAwardIcon();
		}

		private void ShowUI()
		{
			TextTitle.text = cfg.taskDesc;
			Prpgress.fillAmount = (float)task.Step / (float)cfg.conPara1;
			TextPrpgress.text = (status != AchieveTaskModel.AchieveAwardState.None) ? ("<color=#fff0b1>" + LanguageMgr.LanguageUI("UI_AchieveTaskFinishTips") + "</color>") : string.Format("<color=#fff0b1>{0}</color><color=#feb470>/{1}</color>", task.Step, cfg.conPara1);
			bg.sprite = bgs[(status == AchieveTaskModel.AchieveAwardState.Available) ? 1 : 0];
			TextTitle.color = textTitleColors[(status == AchieveTaskModel.AchieveAwardState.Available) ? 1 : 0];
			TextNo.color = textNoColors[(status == AchieveTaskModel.AchieveAwardState.Available) ? 1 : 0];
			finishFlag.SetActive(status == AchieveTaskModel.AchieveAwardState.Received);
			if (Vfx != null)
			{
				Vfx.SetActive(status == AchieveTaskModel.AchieveAwardState.Available);
			}
		}

		private void OnDestroy()
		{
			if (_commonItemIcon != null)
			{
				_commonItemIcon.DoRecycle();
				_commonItemIcon = null;
			}
		}

		private void ShowAwardIcon()
		{
			AchieveTaskModel.AwardData awardDataFromAwardID = _achieveTaskModel.GetAwardDataFromAwardID(cfg.awardID);
			if (awardDataFromAwardID != null)
			{
				if (awardDataFromAwardID.ItemType == ItemType.TalentStone)
				{
					_commonItemIcon = UxShareManager.CreateShareUI<UICommonTalentItemIcon>("UICommonTalentStoneIconItem");
				}
				else
				{
					_commonItemIcon = UxShareManager.CreateShareUI<UICommonItemIcon>("ItemIcon");
				}
				_commonItemIcon.Init(awardDataFromAwardID.ItemID, awardDataFromAwardID.Num);
				UITools.AddChildToParent(ImgIcon.transform, _commonItemIcon.transform);
			}
			AwardNum.gameObject.SetActive(false);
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
			Debug.LogWarning(string.Format("OnClickTaskAward:{0}", status));
			if (status != AchieveTaskModel.AchieveAwardState.None && status != AchieveTaskModel.AchieveAwardState.Received)
			{
				Singleton<AchieveTaskController>.Ref().OnReq2702(chapter, task.Id);
			}
		}

		public void OnClickAwardTips()
		{
			if (cfg != null)
			{
				Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(cfg.awardID);
				if (config != null && config.itemId1 >= 1)
				{
					Cfg_Item_JsonData config2 = Cfg_Item_JsonReader.GetConfig(config.itemId1);
					UITools.ShowItemTips(config2.itemName, config2.itemDesc, 1);
				}
			}
		}
	}
}

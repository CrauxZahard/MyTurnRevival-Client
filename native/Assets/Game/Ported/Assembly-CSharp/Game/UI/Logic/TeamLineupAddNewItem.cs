// Ported from the 2.1 arm64 build (Game.UI.Logic.TeamLineupAddNewItem). All methods ported, incl. the lambdas
// <OnClickAddNew>b__19_0, <>c__DisplayClass18_0.<SaveCurTeamLineup>b__1, <>c.<SaveCurTeamLineup>b__18_0 and
// <>c.<OnClickReName>b__21_0. InitName and OnClickSwitch are empty in the original.
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class TeamLineupAddNewItem : MonoBehaviour
	{
		public enum CreateTeamLineupStatus
		{
			New = 0,
			Idle = 1,
			Edit = 2
		}

		public RectTransform TranAddNew;

		public RectTransform TranEdit;

		public Text TextMp;

		public Toggle BtnReName;

		public RectTransform ImgEdit;

		public RectTransform ImgIdle;

		public InputField InputFieldReName;

		public Text TextName;

		private int _teamLineupIndex;

		private TeamLineupModel _teamLineupModel;

		private TeamLineupController _teamLineupController;

		private bool _isSaveTeamLineup;

		private void Awake()
		{
			_teamLineupModel = Singleton<TeamLineupModel>.Ref();
			_teamLineupController = Singleton<TeamLineupController>.Ref();
		}

		private void Start()
		{
			InputFieldReName.enabled = false;
		}

		public void Init(int teamLineupIndex, CreateTeamLineupStatus status)
		{
			_teamLineupIndex = teamLineupIndex;
			InitWithStatus(status);
		}

		private void InitName()
		{
		}

		private void InitWithStatus(CreateTeamLineupStatus status)
		{
			switch (status)
			{
			case CreateTeamLineupStatus.New:
				TranAddNew.gameObject.SetActive(true);
				ImgIdle.gameObject.SetActive(false);
				TranEdit.gameObject.SetActive(false);
				ImgEdit.gameObject.SetActive(false);
				BtnReName.interactable = false;
				break;
			case CreateTeamLineupStatus.Idle:
				TranAddNew.gameObject.SetActive(false);
				ImgIdle.gameObject.SetActive(true);
				TranEdit.gameObject.SetActive(true);
				ImgEdit.gameObject.SetActive(false);
				BtnReName.interactable = false;
				break;
			case CreateTeamLineupStatus.Edit:
				TranAddNew.gameObject.SetActive(false);
				ImgIdle.gameObject.SetActive(false);
				TranEdit.gameObject.SetActive(true);
				ImgEdit.gameObject.SetActive(true);
				BtnReName.interactable = true;
				break;
			}
		}

		private void SaveCurTeamLineup(Func<TeamLineupModel.TeamLineup> func)
		{
			string errorMsg = null;
			if (_isSaveTeamLineup)
			{
				return;
			}
			_isSaveTeamLineup = true;
			if (_teamLineupModel.CheckTeamLineup(out errorMsg))
			{
				TeamLineupModel.TeamLineup curTeamLineup = _teamLineupModel.GetCurTeamLineup();
				_teamLineupController.OnReq1201(_teamLineupModel.ChangeTeamLineup2Protocol(curTeamLineup), delegate
				{
					_teamLineupModel.UpdateTeamLineup(func?.Invoke());
					LayerManager.CloseLayer();
					UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineup", Array.Empty<object>());
					_isSaveTeamLineup = false;
				}, true);
			}
			else
			{
				LayerManager.CloseLayer();
				Singleton<TeamLineupController>.Ref().ShowTeamLineupALert(errorMsg, null, delegate
				{
					LayerManager.CloseLayer();
					LayerManager.CloseLayer();
				});
				_isSaveTeamLineup = false;
			}
		}

		public void OnClickAddNew()
		{
			SaveCurTeamLineup(() => _teamLineupModel.CreateDefaultTeamLineup(_teamLineupIndex));
		}

		public void OnClickSwitch()
		{
		}

		public void OnClickReName()
		{
			string errorMsg = null;
			string dest = null;
			InputFieldReName.enabled = BtnReName.isOn;
			if (BtnReName.isOn)
			{
				InputFieldReName.ActivateInputField();
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			}
			else if (_teamLineupModel.CheckTeamLineup(out errorMsg))
			{
				if (string.IsNullOrEmpty(InputFieldReName.text))
				{
					InputFieldReName.text = TextName.text;
					ToastManage.MakeUIText(LanguageMgr.LanguageUI("ui_lobby_teamlineup_13"));
				}
				else if (Cfg_NameFilter_JsonReader.Replace(InputFieldReName.text.Trim(), out dest, '*'))
				{
					InputFieldReName.text = dest;
					AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
					ToastManage.MakeUIText(LanguageMgr.LanguageUI("profile_21"));
				}
			}
			else
			{
				LayerManager.CloseLayer();
				Singleton<TeamLineupController>.Ref().ShowTeamLineupALert(errorMsg, null, delegate
				{
					LayerManager.CloseLayer();
					LayerManager.CloseLayer();
				});
			}
		}
	}
}

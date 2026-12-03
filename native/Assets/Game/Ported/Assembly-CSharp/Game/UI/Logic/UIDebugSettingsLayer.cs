// Ported from the 2.1 arm64 build (Game.UI.Logic.UIDebugSettingsLayer). All methods ported.
using Game.Controller;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIDebugSettingsLayer : BaseDialogLayer
	{
		public Button BtnWin;

		public Button BtnExit;

		public Button BtnLog;

		public GameObject DebugRoot;

		public Image ContentTouchBg;

		public ToggleButton ToggleShowPlayer;

		public ToggleButton ToggleShowScene;

		public ToggleButton ToggleShowCard;

		public ToggleButton ToggleShowFx;

		public ToggleButton ToggleShowBattleUI;

		public ToggleButton ToggleDontVSync;

		public ToggleButton ToggleVSyncSec;

		public ToggleButton ToggleVSyncBlank;

		public InputField InputFPS;

		public ToggleButton ToggleShowFPS;

		private DebugModel m_DebugModel;

		public ScrollRect SettingScrollRect;

		private SettingsController _settingsController;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_settingsController = Singleton<SettingsController>.Ref();
			SettingScrollRect.enabled = true;
			InitDebugUI();
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}

		private void InitDebugUI()
		{
			DebugRoot.SetActive(true);
			ContentTouchBg.enabled = true;
			if (m_DebugModel == null)
			{
				m_DebugModel = Singleton<DebugModel>.Ref();
			}
			if (ToggleShowPlayer != null)
			{
				ToggleShowPlayer.isOn = m_DebugModel.IsShowPlayer;
			}
			if (ToggleShowScene != null)
			{
				ToggleShowScene.isOn = m_DebugModel.IsShowScene;
			}
			if (ToggleShowCard != null)
			{
				ToggleShowCard.isOn = m_DebugModel.IsShowCard;
			}
			if (ToggleShowFx != null)
			{
				ToggleShowFx.isOn = m_DebugModel.IsShowFx;
			}
			if (ToggleShowBattleUI != null)
			{
				ToggleShowBattleUI.isOn = m_DebugModel.IsShowBattleUI;
			}
			if (ToggleDontVSync != null)
			{
				ToggleDontVSync.isOn = QualitySettings.vSyncCount == 0;
			}
			if (ToggleVSyncSec != null)
			{
				ToggleVSyncSec.isOn = QualitySettings.vSyncCount == 2;
			}
			if (ToggleVSyncBlank != null)
			{
				ToggleVSyncBlank.isOn = QualitySettings.vSyncCount == 1;
			}
			if (InputFPS != null)
			{
				int targetFrameRate = Application.targetFrameRate;
				InputFPS.text = targetFrameRate.ToString();
			}
			if (ToggleShowFPS != null)
			{
				ToggleShowFPS.isOn = m_DebugModel.IsShowFPS;
			}
		}

		public void OnClickLogButton()
		{
			Singleton<DebugController>.Ref().ShowFightLog();
		}

		public void OnClickSurrenderButton()
		{
			Singleton<DebugController>.Ref().OnClickExit();
		}

		public void OnClickWin()
		{
			Singleton<DebugController>.Ref().OnClickWin();
		}

		public void OnClickExitWatch()
		{
			Singleton<DebugController>.Ref().OnClickExitWatch();
		}

		public void OnClickToggleShowPlayer()
		{
			if (ToggleShowPlayer != null)
			{
				m_DebugModel.IsShowPlayer = ToggleShowPlayer.isOn;
			}
		}

		public void OnClickToggleShowScene()
		{
			if (ToggleShowScene != null)
			{
				m_DebugModel.IsShowScene = ToggleShowScene.isOn;
			}
		}

		public void OnClickToggleShowCard()
		{
			if (ToggleShowCard != null)
			{
				m_DebugModel.IsShowCard = ToggleShowCard.isOn;
			}
		}

		public void OnClickToggleShowFx()
		{
			if (ToggleShowFx != null)
			{
				m_DebugModel.IsShowFx = ToggleShowFx.isOn;
			}
		}

		public void OnClickToggleShowBattleUI()
		{
			if (ToggleShowBattleUI != null)
			{
				m_DebugModel.IsShowBattleUI = ToggleShowBattleUI.isOn;
			}
		}

		public void OnClickToggleDontVSync()
		{
			if (ToggleDontVSync != null && ToggleDontVSync.isOn)
			{
				QualitySettings.vSyncCount = 0;
			}
		}

		public void OnClickToggleVSyncSec()
		{
			if (ToggleVSyncSec != null && ToggleVSyncSec.isOn)
			{
				QualitySettings.vSyncCount = 2;
			}
		}

		public void OnClickToggleVSyncBlank()
		{
			if (ToggleVSyncBlank != null && ToggleVSyncBlank.isOn)
			{
				QualitySettings.vSyncCount = 1;
			}
		}

		public void OnSubmitFPS()
		{
			int result = 0;
			if (InputFPS != null)
			{
				result = Application.targetFrameRate;
				if (int.TryParse(InputFPS.text, out result))
				{
					Application.targetFrameRate = result;
				}
			}
		}

		public void OnClickToggleShowFPS()
		{
			if (ToggleShowFPS != null)
			{
				m_DebugModel.IsShowFPS = ToggleShowFPS.isOn;
			}
		}
	}
}

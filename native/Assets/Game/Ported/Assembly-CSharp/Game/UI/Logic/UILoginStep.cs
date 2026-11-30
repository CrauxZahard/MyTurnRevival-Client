// Ported from the 2.1 arm64 build (Game.UI.Logic.UILoginStep). All methods ported. Revival: none.
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILoginStep : MonoBehaviour
	{
		public Text textStep;

		private void Awake()
		{
			UITools.ReceiveMessage(LoginController.LoginStepEvent, OnLoginStepEvent);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage(LoginController.LoginStepEvent, OnLoginStepEvent);
		}

		private void OnLoginStepEvent(object[] param)
		{
			if (CheckEnable() && textStep != null && textStep.gameObject.activeSelf && textStep.enabled && param != null && param.Length != 0)
			{
				textStep.text = StepInfo((int)param[0]);
			}
		}

		private string StepInfo(int step)
		{
			if (step == (int)LoginModel.LoginStep.HomeScene)
			{
				return string.Empty;
			}
			return LanguageMgr.LanguageUI(string.Format("ui_login_step_{0}", step));
		}

		private bool CheckEnable()
		{
			SceneType sceneType = GameSceneManager.Instance.CurSceneType();
			if (sceneType == SceneType.MainScene || sceneType == SceneType.LoginScene)
			{
				return true;
			}
			return sceneType == SceneType.UpgradeScene;
		}
	}
}

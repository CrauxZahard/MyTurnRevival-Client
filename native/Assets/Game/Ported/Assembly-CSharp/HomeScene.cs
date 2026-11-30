// Ported from the 2.1 arm64 build (HomeScene). All methods ported.
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;

public class HomeScene : BaseScene
{
	private void Start()
	{
		if (Singleton<PlayerModel>.Ref().BaseInfo.isNewbie)
		{
			Singleton<TutorialController>.Ref().TriggerTutorial(TutorialController.TutorialType.ForceChangeName, new Action(LoadUILobby));
		}
		else
		{
			LoadUILobby();
		}
		Singleton<PeakController>.Ref().StartPeakByReconnect();
		GameRecorderManager.Instance.JudgeShowRecorder();
	}

	private void LoadUILobby()
	{
		FmodComponent.Instance.PlayBGMByKey(AudioType.Main.UxMain.ToString());
		Singleton<MainUIController>.Ref().ShowMainUILayout();
		LoginController.LoginLog(801, "");
	}
}

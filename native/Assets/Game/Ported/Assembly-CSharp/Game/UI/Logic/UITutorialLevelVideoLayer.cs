// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelVideoLayer). All methods ported, incl. the .ctor
// (_tutorialLevel = Level1). Revival: none needed (the video bundle is loaded through AssetBundleManager as in the original).
using Tools;
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Game.UI.Logic
{
	public class UITutorialLevelVideoLayer : BaseDialogLayer
	{
		public const string TutorialLevelKey = "TutorialLevel";

		public const string CallbackKey = "Callback";

		public Image Background;

		public RawImage VideoCanvas;

		public VideoPlayer VideoPlayer;

		public GameObject JumpButton;

		private const string BACKGROUND_ASSET_PATH = "SglPic_Bg_Universal";

		private const string VIDEO_PATH_FORMAT = "UI_Tutorial_Cinematics_{0}";

		private const string VIDEO_AB_PATH_FORMAT = "assets/hotres/uncompressed/ui_tutorial_cinematics_{0}.bundle";

		private const string OnSkipEnabledFunc = "OnSkipEnabled";

		private const float SKIP_ENABLED_TIME = 3f;

		private TutorialModel.TutorialLevel _tutorialLevel = TutorialModel.TutorialLevel.Level1;

		private Action _callback;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_tutorialLevel = (TutorialModel.TutorialLevel)extras.GetInt("TutorialLevel");
				_callback = extras.GetObject<Action>("Callback");
			}
			InitUI();
		}

		protected void OnViewWillDestroy()
		{
			FmodComponent.Instance.ResumeBGM();
			CancelInvoke("OnSkipEnabled");
			if (VideoPlayer.isPlaying)
			{
				VideoPlayer.Stop();
			}
			if (_callback != null)
			{
				_callback();
			}
		}

		private void InitUI()
		{
			VideoCanvas.enabled = false;
			JumpButton.SetActive(false);
			string abName = string.Format("assets/hotres/uncompressed/ui_tutorial_cinematics_{0}.bundle", (int)_tutorialLevel);
			string resourceCode = LoadConfigMgr.GetResourceCode(string.Format("UI_Tutorial_Cinematics_{0}", (int)_tutorialLevel));
			AssetBundleManager.Instance.LoadAssetBundle(abName);
			VideoClip videoClip = AssetBundleManager.Instance.LoadAsset<VideoClip>(resourceCode);
			if (videoClip != null)
			{
				VideoPlayer.clip = videoClip;
				VideoPlayer.SetDirectAudioVolume(0, AudioMgr.Instance.EffectVolmue);
				VideoPlayer.prepareCompleted += OnVideoPrepareCompleted;
				VideoPlayer.loopPointReached += OnVideoEndReached;
				VideoPlayer.Play();
				TutorialController.Log(1, _tutorialLevel);
			}
			FmodComponent.Instance.PauseBGM(true);
			LoadBackground();
			Invoke("OnSkipEnabled", 3f);
		}

		private void OnSkipEnabled()
		{
			JumpButton.SetActive(true);
		}

		private void LoadBackground()
		{
			if (Background != null)
			{
				Background.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("SglPic_Bg_Universal"));
			}
		}

		private void OnCloseLayer()
		{
			OnViewWillDestroy();
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_TutorialLevel_Video), true);
		}

		public void OnJumpClicked()
		{
			OnCloseLayer();
			TutorialController.Log(2, _tutorialLevel);
		}

		private void OnVideoPrepareCompleted(VideoPlayer videoPlayer)
		{
			if (VideoCanvas != null)
			{
				VideoCanvas.enabled = true;
			}
		}

		private void OnVideoEndReached(VideoPlayer videoPlayer)
		{
			OnCloseLayer();
			TutorialController.Log(3, _tutorialLevel);
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void OnReconnectEvent(params object[] param)
		{
			OnCloseLayer();
		}
	}
}

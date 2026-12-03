// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelPlayingInstrutionLayer). All methods ported, incl.
// the .ctor (_tutorialLevel = Level1). Revival: none needed.
using Tools;
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITutorialLevelPlayingInstrutionLayer : BaseDialogLayer
	{
		public const string TutorialLevelKey = "TutorialLevel";

		public const string CallbackKey = "Callback";

		public Text Tips;

		public Image Img;

		public GameObject ClickeToContinue;

		public Button ClickeToContinueButton;

		private const string TIPS_LANGUAGE_KEY_FORMAT = "UI_TutorialLevel_GamePlayTips_{0}";

		private const string IMG_ASSET_PATH_FORMAT = "UI_Tutorial_Illustration_{0}";

		private const string OnAutoSkipEnabledFunc = "OnCloseLayer";

		private const float AUTO_SKIP_ENABLED_TIME = 30f;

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

		public override void OnExit()
		{
			base.OnExit();
			CancelInvoke("OnCloseLayer");
			if (_callback != null)
			{
				_callback();
			}
		}

		private void InitUI()
		{
			Tips.text = LanguageMgr.Language(string.Format("UI_TutorialLevel_GamePlayTips_{0}", (int)_tutorialLevel));
			Img.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(string.Format("UI_Tutorial_Illustration_{0}", (int)_tutorialLevel)));
			Img.SetNativeSize();
			SetTouchEnabled(false);
			Invoke("OnCloseLayer", 30f);
			TutorialController.Log(5, _tutorialLevel);
		}

		private void OnCloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_TutorialLevel_Playing_Instrution), true);
		}

		protected void SetTouchEnabled(bool enabled = true)
		{
			ClickeToContinueButton.enabled = enabled;
			ClickeToContinue.SetActive(enabled);
		}

		public void OnClose()
		{
			OnCloseLayer();
			TutorialController.Log(6, _tutorialLevel);
		}

		public void OnAnimationTriggerEvent()
		{
			SetTouchEnabled(true);
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void OnReconnectEvent(params object[] param)
		{
			_callback = null;
			OnCloseLayer();
		}
	}
}

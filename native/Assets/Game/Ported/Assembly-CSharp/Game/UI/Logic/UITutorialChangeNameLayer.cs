// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialChangeNameLayer). All methods ported, incl.
// <>c.<OnConfirmClicked>b__10_0. Revival: none needed (TrackingIOSDKManager.Register is kept as in the original; the
// Tracking SDK is off there).
using Tools;
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.SDK;
using Game.UI.UIMgr;
using Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITutorialChangeNameLayer : BaseDialogLayer
	{
		public const string CallbackKey = "Callback";

		public InputField NameInputField;

		public GameObject ConfirmButton;

		private Action _callback;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_callback = extras.GetObject<Action>("Callback");
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_callback != null)
			{
				_callback();
			}
		}

		private void InitUI()
		{
			ConfirmButton.SetActive(false);
		}

		private static bool Illegal(string src)
		{
			if (Utility.CheckSpecialChar(src))
			{
				return true;
			}
			Cfg_NameFilter_JsonReader cfg_NameFilter_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_NameFilter_Json.json") as Cfg_NameFilter_JsonReader;
			if (cfg_NameFilter_JsonReader == null)
			{
				return false;
			}
			return !cfg_NameFilter_JsonReader.CheckName(src);
		}

		private void OnCloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Tutorial_ChangeName), true);
		}

		public void OnRandomClicked()
		{
			Cfg_NameRandom_JsonReader cfg_NameRandom_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_NameRandom_Json.json") as Cfg_NameRandom_JsonReader;
			string text = (cfg_NameRandom_JsonReader != null) ? cfg_NameRandom_JsonReader.CreateRandomName() : string.Empty;
			NameInputField.text = text;
			ConfirmButton.SetActive(!string.IsNullOrEmpty(text));
			TutorialController.LogByStep(10605);
		}

		public void OnConfirmClicked()
		{
			string dest = null;
			TutorialController.LogByStep(10606);
			if (string.IsNullOrEmpty(NameInputField.text))
			{
				return;
			}
			string text = NameInputField.text.Trim();
			if (Utility.CheckSpecialChar(text))
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("profile_11"));
				return;
			}
			if (Utility.CalculatePlaces(text) > int.Parse(LoadConfigMgr.GetGlobalConfig("maxCharNiceName").value))
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("profile_10"));
				return;
			}
			if (Cfg_NameFilter_JsonReader.Replace(text, out dest, '*'))
			{
				NameInputField.text = dest;
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("profile_21"));
				return;
			}
			Singleton<PlayerController>.Ref().OnReq1602(dest, delegate(AddField field)
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
				LayerManager.CloseLayer();
			});
			TrackingIOSDKManager.Register(Singleton<SDKData>.Ref().Uuid);
		}

		public void OnInputFieldEndEdit()
		{
			ConfirmButton.SetActive(!string.IsNullOrEmpty(NameInputField.text));
		}
	}
}

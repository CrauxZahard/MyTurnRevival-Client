// Ported from the 2.1 arm64 build (Game.UI.Logic.UIWatchVideoLayer). All methods ported, incl. <OnConfirmClicked>b__11_0
// and <>c.<TrimAdditionalInformation>b__9_0. SetButtonState: SpriteState getters read from the .so
// (valid -> highlightedSprite, else disabledSprite).
using System;
using Game.Controller;
using Game.Manager;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIWatchVideoLayer : BaseDialogLayer
	{
		public const string CodeKey = "Code";

		public InputField CodeInputField;

		public Button ConfirmButton;

		private string _code = string.Empty;

		private float _clickTime;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_code = extras.GetString("Code");
			}
			InitUI();
		}

		private void InitUI()
		{
			CodeInputField.onEndEdit.AddListener(OnEndEdit);
			if (!string.IsNullOrEmpty(_code))
			{
				CodeInputField.text = _code;
			}
			SetButtonState(true);
		}

		protected void OnEndEdit(string text)
		{
			CodeInputField.text = TrimAdditionalInformation(text);
		}

		private void SetButtonState(bool valid = true)
		{
			Image image = ConfirmButton.image;
			image.sprite = valid ? ConfirmButton.spriteState.highlightedSprite : ConfirmButton.spriteState.disabledSprite;
		}

		private string TrimAdditionalInformation(string src)
		{
			if (string.IsNullOrEmpty(src))
			{
				return string.Empty;
			}
			string[] array = src.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			if (array == null)
			{
				return string.Empty;
			}
			return Array.Find(array, (string f) => !f.StartsWith("#"));
		}

		private bool Parse(string src, out int userId, out string battleId, out int vsUserId)
		{
			userId = 0;
			battleId = string.Empty;
			vsUserId = 0;
			if (string.IsNullOrEmpty(src))
			{
				return false;
			}
			string text = SecurityTool.Base64.Decrypt(src);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			string[] array = text.Split(':');
			if (array == null || array.Length < 2)
			{
				return false;
			}
			int.TryParse(array[0], out userId);
			battleId = array[1];
			if (array.Length >= 3)
			{
				int.TryParse(array[2], out vsUserId);
			}
			return true;
		}

		public void OnConfirmClicked()
		{
			int userId = 0;
			string battleId = null;
			int vsUserId = 0;
			if (Parse(CodeInputField.text, out userId, out battleId, out vsUserId))
			{
				int num = int.Parse(LoadConfigMgr.GetGlobalConfig("friendWatchCooldownTime").value);
				if (Time.time - _clickTime > (float)num)
				{
					_clickTime = Time.time;
					Singleton<FriendController>.Ref().OnReq1938(userId, battleId, vsUserId, delegate
					{
						AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
						OnClose();
					});
				}
			}
			else
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_MainUI_WatchVideo_Prefab_5"));
			}
		}

		public void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_WatchVideo_Layer), true);
		}
	}
}

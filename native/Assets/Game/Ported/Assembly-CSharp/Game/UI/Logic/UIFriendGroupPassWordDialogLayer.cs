// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupPassWordDialogLayer). All methods ported.
using System.Text;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendGroupPassWordDialogLayer : BaseDialogLayer
	{
		public Button MatchButton;

		public InputField[] ContentInputField;

		public InputField InputField;

		private string _curPasswordKey
		{
			get
			{
				return string.Format("FriendPassword_{0}", Singleton<PlayerModel>.Ref().AccountInfo.userId);
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Idle);
		}

		private void InitUI()
		{
			string password = PlayerPrefs.GetString(_curPasswordKey);
			InputField.text = password;
			SetInputTxt(password);
		}

		private void SetInputTxt(string password)
		{
			for (int i = 0; i < ContentInputField.Length; i++)
			{
				int length = password.Length;
				InputField inputField = ContentInputField[i];
				if (i < length)
				{
					inputField.text = password.Substring(i, 1);
				}
				else
				{
					inputField.text = "";
				}
			}
		}

		private void OnSaveState(int value)
		{
			PlayerPrefs.SetString(_curPasswordKey, value.ToString());
		}

		private int GetPassword()
		{
			int result = 0;
			StringBuilder stringBuilder = new StringBuilder();
			InputField[] contentInputField = ContentInputField;
			for (int i = 0; i < contentInputField.Length; i++)
			{
				InputField inputField = contentInputField[i];
				if (inputField != null && !string.IsNullOrEmpty(inputField.text))
				{
					stringBuilder.Append(inputField.text);
				}
			}
			int.TryParse(stringBuilder.ToString(), out result);
			return result;
		}

		public void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.FriendGroupPassWord), true);
		}

		public void OnInputFieldEndEdit(int index)
		{
			SetInputTxt((InputField != null) ? InputField.text : "");
		}

		public void OnInputFieldValueChange()
		{
		}

		public void OnMatchClicked()
		{
			string text = (InputField != null) ? InputField.text : string.Empty;
			if (!string.IsNullOrEmpty(text) && text.Length > 5)
			{
				int password = GetPassword();
				OnSaveState(password);
				Singleton<FriendController>.Ref().OnReq3101(1, password);
				OnClose();
				Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.SearchMatching);
			}
			else
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_FriendGroup_Pwd_Limite"));
			}
		}
	}
}

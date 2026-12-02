// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.ProfileSignDialog incl. the OnClickConfirm lambda). All ported.
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class ProfileSignDialog : BaseDialogLayer
	{
		public InputField NameInputField;

		public Toggle ToggleShareFriendGroup;

		public Toggle ToggleShareUnion;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			if (NameInputField != null)
			{
				NameInputField.text = Singleton<PlayerModel>.Ref().BaseInfo.sign;
			}
		}

		public void OnClickConfirm()
		{
			string dest = null;
			if (NameInputField == null || string.IsNullOrEmpty(NameInputField.text))
			{
				return;
			}
			string text = NameInputField.text.Trim();
			if (Singleton<PlayerModel>.Ref().BaseInfo.sign.Equals(text))
			{
				LayerManager.CloseLayer();
				return;
			}
			if (Utility.CalculatePlaces(text) > int.Parse(LoadConfigMgr.GetGlobalConfig("maxCharSign").value))
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("profile_12"));
				return;
			}
			if (Cfg_NameFilter_JsonReader.Replace(text, out dest, '*'))
			{
				NameInputField.text = dest;
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("profile_21"));
				return;
			}
			Singleton<PlayerController>.Ref().OnReq1606(dest, delegate
			{
				Share();
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
				LayerManager.CloseLayer();
			});
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}

		private void Share()
		{
			if (ToggleShareFriendGroup.isOn)
			{
				ShareToFriendGroup();
			}
			if (ToggleShareUnion.isOn)
			{
				ShareToUnion();
			}
		}

		public void ShareToFriendGroup()
		{
			string text = NameInputField.text;
			if (!string.IsNullOrEmpty(text))
			{
				Singleton<FriendController>.Ref().OnReq1931(text, TweetType.Text, 0, "", 0, null);
			}
		}

		public void ShareToUnion()
		{
		}
	}
}

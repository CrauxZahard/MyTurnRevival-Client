// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.ProfileRenameDialog incl. <>c lambdas). All ported.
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
	public class ProfileRenameDialog : BaseDialogLayer
	{
		public const string RENAME_CONFIRMBTN_NORMAL_PATH = "UI_Common_YellowBTN";

		public const string RENAME_CONFIRMBTN_GRAY_PATH = "UI_Common_GrayBTN";

		public InputField NameInputField;

		public Text ConfirmTxt;

		public Image DiamendImg;

		public Text DiamendTxt;

		public Button ConfirmNameBtn;

		public override void OnRegisterEvent()
		{
			UITools.ReceiveMessage("FriendController.CardExchangeCountChangedEvent", OnExchangeConfirmButtonEvent);
			UITools.ReceiveMessage("PlayerController.RefreshPlayerInfo", OnRefreshPlayerInfoEvent);
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			if (NameInputField != null)
			{
				// REVIVAL: the name without the server's badge mark (Revival.Game.NameBadges; players cannot type it). Original:
				// NameInputField.text = AccountInfo.nickname
				NameInputField.text = Revival.Game.NameBadges.Strip(Singleton<PlayerModel>.Ref().AccountInfo.nickname);
			}
			SetConfirTxtValue();
			SetConfirmButtonState();
		}

		private void InitUI()
		{
			SetConfirTxtValue();
			SetConfirmButtonState();
		}

		private void SetConfirTxtValue()
		{
			bool isReNameFirst = Singleton<PlayerModel>.Ref().IsReNameFirst();
			int num = int.Parse(LoadConfigMgr.GetGlobalConfig("renamedCost").value);
			ConfirmTxt.text = LanguageMgr.LanguageUI("profile_19");
			DiamendTxt.text = num.ToString();
			ConfirmTxt.transform.localScale = isReNameFirst ? Vector3.one : Vector3.zero;
			DiamendImg.transform.localScale = isReNameFirst ? Vector3.zero : Vector3.one;
		}

		private void SetConfirmButtonState()
		{
			bool isNeedLimitConfirm = Singleton<PlayerModel>.Ref().IsNeedLimitConfirm();
			if (ConfirmNameBtn != null)
			{
				ConfirmNameBtn.image.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(isNeedLimitConfirm ? "UI_Common_GrayBTN" : "UI_Common_YellowBTN"));
			}
		}

		private bool IsEnough()
		{
			int costNum = int.Parse(LoadConfigMgr.GetGlobalConfig("renamedCost").value);
			return Singleton<ItemModel>.Ref().IsEnough(120601, costNum);
		}

		private bool CheckCondition()
		{
			if (IsEnough())
			{
				return true;
			}
			UITools.ShowConfirm(string.Format(LanguageMgr.LanguageUI("common_go_to_recharge"), System.Array.Empty<object>()), delegate
			{
				UITools.ShowBuyCurrencyDialog(CurrencyType.Diamond);
			}, null, null, "");
			return false;
		}

		public void OnClickConfirm()
		{
			string dest = null;
			if (NameInputField == null || string.IsNullOrEmpty(NameInputField.text))
			{
				return;
			}
			RenameState reNameState = Singleton<PlayerModel>.Ref().GetReNameState();
			if (reNameState == RenameState.ReName_ChangeMore)
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("profile_20"));
				return;
			}
			if (reNameState == RenameState.ReName_ChangeOne && !CheckCondition())
			{
				return;
			}
			string text = NameInputField.text.Trim();
			// REVIVAL: compared without the badge mark (the field shows the name without it); original: nickname.Equals(text)
			if (Revival.Game.NameBadges.Strip(Singleton<PlayerModel>.Ref().AccountInfo.nickname).Equals(text))
			{
				LayerManager.CloseLayer();
				return;
			}
			if (Utility.CheckSpecialChar(text))
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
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
			Singleton<PlayerController>.Ref().OnReq1602(dest, delegate
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
				LayerManager.CloseLayer();
			});
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}

		private void OnExchangeConfirmButtonEvent(params object[] param)
		{
			SetConfirmButtonState();
		}

		private void OnRefreshPlayerInfoEvent(params object[] param)
		{
			SetConfirTxtValue();
			SetConfirmButtonState();
		}
	}
}

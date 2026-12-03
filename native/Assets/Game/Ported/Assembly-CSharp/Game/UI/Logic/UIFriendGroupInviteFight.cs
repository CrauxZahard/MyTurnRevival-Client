// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupInviteFight). All methods ported.
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;

namespace Game.UI.Logic
{
	public class UIFriendGroupInviteFight : UIFriendGroupMomentBase
	{
		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.WaitBattle);
		}

		public override void OnExit()
		{
			base.OnExit();
		}

		protected override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.FriendGroupInviteFight));
		}

		protected override void InitUI()
		{
			ContentInputField.text = string.Format(LanguageMgr.LanguageUI("UI_Friend_Invition_Content"), Singleton<FriendModel>.Ref().GetBattleName());
			SetSubmitButtonEnabled();
		}

		public override void OnSubmit()
		{
			Singleton<FriendController>.Ref().OnReq1950(1, Content);
			OnClose();
		}
	}
}

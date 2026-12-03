// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupPostMoment incl. <OnSubmit>b__4_0 as a lambda). All
// methods ported.
using Game.Controller;
using Game.Manager;
using Game.UI.UIMgr;
using Protocol;
using Tools;

namespace Game.UI.Logic
{
	public class UIFriendGroupPostMoment : UIFriendGroupMomentBase
	{
		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.PostAMoment);
		}

		public override void OnExit()
		{
			base.OnExit();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Moments);
		}

		protected override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.FriendGroupPostMomentLayer));
		}

		protected override void InitUI()
		{
			SetSubmitButtonEnabled(false);
		}

		public override void OnSubmit()
		{
			Singleton<FriendController>.Ref().OnReq1931(Content, TweetType.Text, 0, "", 0, delegate
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn002.ToString(), null, false, true);
				OnClose();
			});
			Singleton<PlayerController>.Ref().OnReq1618(606);
		}
	}
}

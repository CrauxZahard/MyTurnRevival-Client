// Ported from the 2.1 arm64 build (Game.UI.Logic.UISocialInfo incl. <>c.<OnChallengeClicked>b__30_0 and
// <OnUnfollowClicked>b__29_0 as lambdas). All methods ported (incl. ctor field initializers).
// Note: as in the original, the challenge button shows SpriteState.highlightedSprite when enabled and the watch button
// SpriteState.pressedSprite; both show disabledSprite when disabled.
using Tools;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UISocialInfo : BaseDialogLayer
	{
		public const string SocialKey = "Social";

		public UISocialItem UISocialItem;

		public GameObject FollowButton;

		public GameObject UnfollowButton;

		public Color NormalColor = Color.white;

		public Color DisabledColor = Color.gray;

		public Button ChallengeButton;

		public Text ChallengeButtonTxt;

		public Button WatchButton;

		public Text WatchButtonTxt;

		private FriendController friendController;

		private SocialModel.Social _social;

		private SocialModel.Social social
		{
			get
			{
				return _social;
			}
			set
			{
				_social = value;
				Reset();
				InitUI();
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				social = extras.GetObject("Social") as SocialModel.Social;
			}
			friendController = Singleton<FriendController>.Ref();
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("FriendController.UpdateSocialEvent", OnUpdateSocialEvent);
			UITools.ReceiveMessage("FriendController.SocialStateChangedEvent", OnSocialStateChangedEvent);
			UITools.ReceiveMessage("FriendController.SocialRelationshipChangedEvent", OnSocialRelationshipChangedEvent);
		}

		public override void OnExit()
		{
			base.OnExit();
			friendController = null;
			_social = null;
		}

		private void Reset()
		{
			FollowButton.SetActive(true);
			UnfollowButton.SetActive(false);
			SetChallengeButtonEnabled(false);
			SetWatchButtonEnabled(false);
		}

		private void InitUI()
		{
			UISocialItem.social = _social;
			SetSocialBarStatus();
			PlayerNameFactory.OnReqProtePlayerName(_social.UserID);
		}

		private void SetSocialBarStatus()
		{
			if (_social != null)
			{
				SocialModel.RelationshipState relationshipState = _social.RelationshipState;
				FollowButton.SetActive(relationshipState == SocialModel.RelationshipState.None || relationshipState == SocialModel.RelationshipState.Followed);
				UnfollowButton.SetActive(relationshipState == SocialModel.RelationshipState.Fans || relationshipState == SocialModel.RelationshipState.Concerned);
				SetSocialRelatedBarStatus(relationshipState, _social.Status);
			}
		}

		private void SetSocialRelatedBarStatus(SocialModel.RelationshipState relationship, Constant.EnumGameModelType status)
		{
			bool flag = IsInBattle(status);
			SetChallengeButtonEnabled(relationship == SocialModel.RelationshipState.Concerned && !flag && status != Constant.EnumGameModelType.Offline);
			SetWatchButtonEnabled(relationship == SocialModel.RelationshipState.Concerned && flag && status != Constant.EnumGameModelType.BattleEnd);
		}

		private void SetChallengeButtonEnabled(bool enabled = true)
		{
			if (ChallengeButton != null)
			{
				ChallengeButton.image.sprite = enabled ? ChallengeButton.spriteState.highlightedSprite : ChallengeButton.spriteState.disabledSprite;
			}
			if (ChallengeButtonTxt != null)
			{
				ChallengeButtonTxt.color = enabled ? NormalColor : DisabledColor;
			}
		}

		private void SetWatchButtonEnabled(bool enabled = true)
		{
			if (WatchButton != null)
			{
				WatchButton.image.sprite = enabled ? WatchButton.spriteState.pressedSprite : WatchButton.spriteState.disabledSprite;
			}
			if (WatchButtonTxt != null)
			{
				WatchButtonTxt.color = enabled ? NormalColor : DisabledColor;
			}
		}

		private static bool IsInBattle(Constant.EnumGameModelType status)
		{
			switch (status)
			{
			case Constant.EnumGameModelType.StandardModeBattle:
			case Constant.EnumGameModelType.FriendBattle:
			case Constant.EnumGameModelType.ArenaBattle:
			case Constant.EnumGameModelType.RankBattle:
			case Constant.EnumGameModelType.Trial:
			case Constant.EnumGameModelType.ActivityBattle:
				return true;
			default:
				return false;
			}
		}

		private static bool IsChallengeForbidden(Constant.EnumGameModelType status)
		{
			string key;
			switch (status)
			{
			case Constant.EnumGameModelType.Offline:
				key = "friend_90";
				break;
			case Constant.EnumGameModelType.StandardModeBattle:
				key = "friend_61";
				break;
			case Constant.EnumGameModelType.FriendBattle:
				key = "friend_58";
				break;
			case Constant.EnumGameModelType.WaitBattle:
				key = "friend_59";
				break;
			case Constant.EnumGameModelType.StandardModeMatch:
				key = "friend_57";
				break;
			case Constant.EnumGameModelType.ChangeLineup:
				key = "friend_67";
				break;
			case Constant.EnumGameModelType.ArenaChoose:
				key = "friend_68";
				break;
			case Constant.EnumGameModelType.ArenaBattle:
				key = "friend_69";
				break;
			case Constant.EnumGameModelType.ArenaMatch:
				key = "friend_71";
				break;
			case Constant.EnumGameModelType.Shop:
				key = "friend_73";
				break;
			case Constant.EnumGameModelType.WatchBattle:
				key = "friend_79";
				break;
			case Constant.EnumGameModelType.PostAMoment:
				key = "friend_84";
				break;
			case Constant.EnumGameModelType.ReplyAMoment:
				key = "friend_85";
				break;
			case Constant.EnumGameModelType.CardExchange:
				key = "friend_86";
				break;
			case Constant.EnumGameModelType.TvBattle:
				key = "friend_88";
				break;
			case Constant.EnumGameModelType.RankMatch:
				key = "friend_99";
				break;
			case Constant.EnumGameModelType.RankBattle:
				key = "friend_100";
				break;
			case Constant.EnumGameModelType.BattleEnd:
				key = "friend_94";
				break;
			case Constant.EnumGameModelType.DrawCards:
				key = "friend_95";
				break;
			case Constant.EnumGameModelType.BeingInvited:
				key = "friend_101";
				break;
			case Constant.EnumGameModelType.MomentFighting:
				key = "friend_102";
				break;
			case Constant.EnumGameModelType.Trial:
				key = "friend_103";
				break;
			case Constant.EnumGameModelType.SearchMatching:
				key = "friend_106";
				break;
			case Constant.EnumGameModelType.PswMatchBattle:
				key = "friend_108";
				break;
			case Constant.EnumGameModelType.InvitaFriendMatch:
				key = "friend_111";
				break;
			case Constant.EnumGameModelType.PostCardComment:
				key = "friend_112";
				break;
			case Constant.EnumGameModelType.ActivityBattle:
				key = "friend_113";
				break;
			case Constant.EnumGameModelType.ActivityIdle:
				key = "friend_114";
				break;
			case Constant.EnumGameModelType.RankChoose:
				key = "friend_115";
				break;
			default:
				return false;
			}
			ToastManage.MakeUIText(LanguageMgr.LanguageUI(key));
			return true;
		}

		private void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_Social_Info_Layer), true);
		}

		public void OnInfoClicked()
		{
			Singleton<PlayerController>.Ref().ShowProfile(social.UserID);
			OnClose();
		}

		public void OnFollowClicked()
		{
			friendController.OnReq1902(social.UserID, 2, null);
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_116"));
			OnClose();
		}

		public void OnUnfollowClicked()
		{
			UITools.ShowConfirm(string.Format(LanguageMgr.LanguageUI("friend_117"), social.NickName), delegate
			{
				friendController.OnReq1903(social.UserID, null);
				OnClose();
			}, null, null, "");
		}

		public void OnChallengeClicked()
		{
			if (social.RelationshipState != SocialModel.RelationshipState.Concerned)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_119"));
				return;
			}
			if (IsChallengeForbidden(social.Status))
			{
				return;
			}
			FriendModel friendModel = Singleton<FriendModel>.Ref();
			long num = TimeTools.CreateCurTime() - friendModel.LastFightTime;
			if (num < friendModel.FightTimeCD)
			{
				ToastManage.MakeUIText(string.Format(LanguageMgr.LanguageUI("friend_53"), friendModel.FightTimeCD - num));
				return;
			}
			int userID = social.UserID;
			string nickName = social.NickName;
			OnClose();
			Singleton<TeamLineupController>.Ref().ShowSelectBattleTypeDialog(delegate(int battleType, int friendID, string friendName)
			{
				Singleton<FriendController>.Ref().ShowFriendSendFightDialog(friendID, friendName);
				Singleton<FriendController>.Ref().OnReq1911(friendID, 1, null);
			}, false, userID, nickName, false, false);
		}

		public void OnWatchClicked()
		{
			if (social.RelationshipState != SocialModel.RelationshipState.Concerned)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_120"));
				return;
			}
			if (IsInBattle(social.Status))
			{
				Singleton<PvpSceneController>.Ref().Req1130(social.UserID, 1, null);
				OnClose();
			}
			else
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_121"));
			}
		}

		public void OnPeakClicked()
		{
			friendController.OnReq1915(social.UserID, null);
			OnClose();
		}

		public void OnIgnoreButtonClicked()
		{
			friendController.OnReq1908(social.UserID, null);
			OnClose();
		}

		public void OnRefuseClicked()
		{
			friendController.OnReq1904(new int[1] { social.UserID }, 2, null);
			OnClose();
		}

		public void OnAcceptClicked()
		{
			friendController.OnReq1904(new int[1] { social.UserID }, 1, null);
			OnClose();
		}

		private void OnUpdateSocialEvent(params object[] param)
		{
			if (param != null && _social != null && param.Length != 0)
			{
				SocialModel.Social social = param[0] as SocialModel.Social;
				if (social.UserID == _social.UserID)
				{
					this.social = social;
				}
			}
		}

		private void OnSocialStateChangedEvent(params object[] param)
		{
			if (param != null && param.Length != 0)
			{
				int num = (int)param[0];
				if (_social != null && _social.UserID == num)
				{
					SetSocialRelatedBarStatus(_social.RelationshipState, _social.Status);
				}
			}
		}

		private void OnSocialRelationshipChangedEvent(params object[] param)
		{
			if (param != null && param.Length != 0)
			{
				int num = (int)param[0];
				if (_social != null && _social.UserID == num)
				{
					SetSocialBarStatus();
				}
			}
		}
	}
}

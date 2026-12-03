// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendInfo incl. <OnDeleteClicked>b__32_0 and
// <>c.<OnArenaClicked>b__34_0 as lambdas). All methods ported (incl. ctor field initializers).
// Note: as in the original, the arena button shows SpriteState.highlightedSprite unless the friend is offline, the
// watch button SpriteState.pressedSprite when enabled; both show disabledSprite otherwise.
using Tools;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendInfo : BaseDialogLayer
	{
		public const string FriendKey = "Friend";

		public UIFriendItem UIFriendItem;

		public GameObject ApplyObj;

		public GameObject RecommendObj;

		public GameObject FriendObj;

		public Button WatchButton;

		public Color NormalColor = Color.white;

		public Color DisabledColor = Color.gray;

		public Text WatchButtonTxt;

		public GameObject FightingObj;

		public Button ArenaButton;

		public Button AttentionButton;

		public Image ImgHeart;

		public Text TxtAttention;

		private const string UI_CANCEL_ATTENTIONICON_PATH = "UI_Lobby_Friends_Attention_Cancel";

		private const string UI_ATTENTIONICON_PATH = "UI_Lobby_Friends_Attention1";

		private FriendController friendController;

		private FriendModel.Friend _friend;

		private FriendModel.Friend friend
		{
			get
			{
				return _friend;
			}
			set
			{
				_friend = value;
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
				friend = extras.GetObject("Friend") as FriendModel.Friend;
			}
			friendController = Singleton<FriendController>.Ref();
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("FriendController.RefreshFriendEvent", OnRefreshFriendEvent);
		}

		public override void OnExit()
		{
			base.OnExit();
			friendController = null;
			_friend = null;
		}

		private void Reset()
		{
			ApplyObj.SetActive(false);
			RecommendObj.SetActive(false);
			FriendObj.SetActive(false);
		}

		private void InitUI()
		{
			UIFriendItem.friend = _friend;
			SetHeartState(_friend.attention);
			SetType();
			PlayerNameFactory.OnReqProtePlayerName(_friend.friendID);
		}

		private void SetType()
		{
			switch (_friend.fty)
			{
			case FriendModel.EnumFriendType.Friend:
				FriendObj.SetActive(true);
				SetFriendStatus();
				break;
			case FriendModel.EnumFriendType.Recent:
				RecommendObj.SetActive(true);
				break;
			case FriendModel.EnumFriendType.Apply:
				ApplyObj.SetActive(true);
				break;
			}
		}

		private void SetFriendStatus()
		{
			bool flag = _friend.status == Constant.EnumGameModelType.StandardModeBattle || _friend.status == Constant.EnumGameModelType.FriendBattle || _friend.status == Constant.EnumGameModelType.ArenaBattle || _friend.status == Constant.EnumGameModelType.RankBattle || _friend.status == Constant.EnumGameModelType.Trial || _friend.status == Constant.EnumGameModelType.ActivityBattle;
			WatchButton.gameObject.SetActive(flag);
			SetWatchButtonEnabled(flag && _friend.status != Constant.EnumGameModelType.BattleEnd);
			FightingObj.SetActive(!flag);
			Constant.EnumGameModelType status = _friend.status;
			ArenaButton.image.sprite = (status != Constant.EnumGameModelType.Offline) ? ArenaButton.spriteState.highlightedSprite : ArenaButton.spriteState.disabledSprite;
		}

		private void SetHeartState(bool cancelAtten)
		{
			ImgHeart.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(cancelAtten ? "UI_Lobby_Friends_Attention_Cancel" : "UI_Lobby_Friends_Attention1"));
			TxtAttention.text = LanguageMgr.LanguageUI(cancelAtten ? "UI_Friend_UnAttention" : "UI_Friend_Attention");
		}

		private void SetWatchButtonEnabled(bool enabled)
		{
			WatchButton.enabled = enabled;
			WatchButton.image.raycastTarget = enabled;
			WatchButton.image.sprite = enabled ? WatchButton.spriteState.pressedSprite : WatchButton.spriteState.disabledSprite;
			WatchButtonTxt.color = enabled ? NormalColor : DisabledColor;
		}

		private void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.FriendInfoLayer), true);
		}

		public void OnInfoClicked()
		{
			Singleton<PlayerController>.Ref().ShowProfile(friend.friendID);
			OnClose();
		}

		public void OnDeleteClicked()
		{
			UITools.ShowConfirm(string.Format(LanguageMgr.LanguageUI("friend_36"), friend.name), delegate
			{
				friendController.OnReq1903(friend.friendID, null);
				OnClose();
			}, null, null, "");
		}

		public void OnWatchClicked()
		{
			Singleton<PvpSceneController>.Ref().Req1130(friend.friendID, 1, null);
			OnClose();
		}

		public void OnArenaClicked()
		{
			string key;
			switch (friend.status)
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
			default:
			{
				FriendModel friendModel = Singleton<FriendModel>.Ref();
				long num = TimeTools.CreateCurTime() - friendModel.LastFightTime;
				if (num < friendModel.FightTimeCD)
				{
					ToastManage.MakeUIText(string.Format(LanguageMgr.LanguageUI("friend_53"), friendModel.FightTimeCD - num));
					return;
				}
				int friendID = friend.friendID;
				string name = friend.name;
				OnClose();
				Singleton<TeamLineupController>.Ref().ShowSelectBattleTypeDialog(delegate(int battleType, int id, string friendName)
				{
					Singleton<FriendController>.Ref().ShowFriendSendFightDialog(id, friendName);
					Singleton<FriendController>.Ref().OnReq1911(id, 1, null);
				}, false, friendID, name, false, false);
				return;
			}
			}
			ToastManage.MakeUIText(LanguageMgr.LanguageUI(key));
		}

		public void OnPeakClicked()
		{
			friendController.OnReq1915(friend.friendID, null);
			OnClose();
		}

		public void OnIgnoreButtonClicked()
		{
			friendController.OnReq1908(friend.friendID, null);
			OnClose();
		}

		public void OnAddClicked()
		{
			friendController.OnReq1902(friend.friendID, 2, null);
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_40"));
			OnClose();
		}

		public void OnRefuseClicked()
		{
			friendController.OnReq1904(new int[1] { friend.friendID }, 2, null);
			OnClose();
		}

		public void OnAcceptClicked()
		{
			friendController.OnReq1904(new int[1] { friend.friendID }, 1, null);
			OnClose();
		}

		private void OnRefreshFriendEvent(params object[] param)
		{
			if (param == null)
			{
				return;
			}
			FriendModel.EnumOpt enumOpt = (FriendModel.EnumOpt)param[0];
			FriendModel.Friend friend = param[2] as FriendModel.Friend;
			if (_friend != null && friend.friendID == _friend.friendID)
			{
				if (enumOpt == FriendModel.EnumOpt.Update)
				{
					this.friend = friend;
				}
				else if (enumOpt == FriendModel.EnumOpt.Remove)
				{
					OnClose();
				}
			}
		}
	}
}

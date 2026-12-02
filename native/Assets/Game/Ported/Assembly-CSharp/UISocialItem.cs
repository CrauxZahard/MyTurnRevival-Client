// Ported from the 2.1 arm64 build (UISocialItem, global namespace, incl. <CreateAvatar>b__26_0 as a lambda).
// All methods ported. Not ported: the [Header] attribute on PlayerNameRoot (its text is not in the dump; Inspector-only).
using Game;
using Tools;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.Logic;
using UnityEngine;
using UnityEngine.UI;

public class UISocialItem : MonoBehaviour
{
	public enum InteractionTypes
	{
		Forbidden = 0,
		Profile = 1,
		SocialInfo = 2
	}

	public InteractionTypes InteractionType;

	public Transform AvatarTrans;

	public Text NickNameTxt;

	public Image RelationshipIcon;

	public Text RelationshipTxt;

	public Text StatusTxt;

	public Image StatusIcon;

	public Transform PlayerNameRoot;

	private const string STATUS_ICON_ONLINE = "UI_Lobby_Friends_OnLine";

	private const string STATUS_ICON_BUSY = "UI_Lobby_Friends_Busy";

	private const string STATUS_ICON_OFFLINE = "UI_Lobby_Friends_Offline";

	private const string RELATIONSHIP_STATUS_ICON_NONE = "UI_Lobby_Friends_SubscribeAddIcon";

	private const string RELATIONSHIP_STATUS_ICON_FOLLOWED = "UI_Lobby_Friends_SubscribeDoneIcon";

	private const string RELATIONSHIP_STATUS_ICON_CONCERNED = "UI_Lobby_Friends_SubscribeTogetherIcon";

	private PlayerAvatar _playerAvatar;

	private PlayerNameBase _playerNameBase;

	private SocialModel.Social _social;

	public SocialModel.Social social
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

	private void Awake()
	{
		UITools.ReceiveMessage("FriendController.UpdateSocialEvent", OnUpdateSocialEvent);
		UITools.ReceiveMessage("FriendController.SocialStateChangedEvent", OnSocialStateChangedEvent);
		UITools.ReceiveMessage("FriendController.SocialContentChangedEvent", OnSocialContentChangedEvent);
		UITools.ReceiveMessage("FriendController.SocialRelationshipChangedEvent", OnSocialRelationshipChangedEvent);
	}

	private void OnDestroy()
	{
		UITools.RemoveMessage("FriendController.UpdateSocialEvent", OnUpdateSocialEvent);
		UITools.RemoveMessage("FriendController.SocialStateChangedEvent", OnSocialStateChangedEvent);
		UITools.RemoveMessage("FriendController.SocialContentChangedEvent", OnSocialContentChangedEvent);
		UITools.RemoveMessage("FriendController.SocialRelationshipChangedEvent", OnSocialRelationshipChangedEvent);
		DoRecycle();
		OnReleasePlayerName();
	}

	private void InitUI()
	{
		if (_social != null)
		{
			CreatePlayerName();
			CreateAvatar();
			SetRelationshipType();
			SetStatus();
		}
	}

	private void Reset()
	{
		NickNameTxt.text = string.Empty;
		RelationshipTxt.text = string.Empty;
		StatusTxt.text = string.Empty;
		DoRecycle();
	}

	private void DoRecycle()
	{
		if (_playerAvatar != null)
		{
			_playerAvatar.DoRecycle();
			_playerAvatar = null;
		}
	}

	private void CreateAvatar()
	{
		_playerAvatar = AvatarTrans.GetComponentInChildren<PlayerAvatar>();
		if (_playerAvatar == null)
		{
			_playerAvatar = UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", AvatarTrans);
			_playerAvatar.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		}
		_playerAvatar.Init(_social.AvatarID, _social.AvatarFrameID);
		_playerAvatar.SetClickAction(delegate
		{
			OnItemClicked();
		});
	}

	private void SetRelationshipType()
	{
		string fullName = string.Empty;
		string key = string.Empty;
		switch (_social.RelationshipState)
		{
		case SocialModel.RelationshipState.None:
		case SocialModel.RelationshipState.Followed:
			fullName = "UI_Lobby_Friends_SubscribeAddIcon";
			key = "UI_Lobby_Social_Info_Prefab_6";
			break;
		case SocialModel.RelationshipState.Fans:
			fullName = "UI_Lobby_Friends_SubscribeDoneIcon";
			key = "UI_Lobby_Social_Info_Prefab_7";
			break;
		case SocialModel.RelationshipState.Concerned:
			fullName = "UI_Lobby_Friends_SubscribeTogetherIcon";
			key = "UI_Lobby_Social_Info_Prefab_8";
			break;
		}
		RelationshipIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(fullName));
		RelationshipTxt.text = LanguageMgr.LanguageUI(key);
	}

	private void SetStatus()
	{
		string fullName = "UI_Lobby_Friends_Busy";
		string text;
		switch (_social.Status)
		{
		case Constant.EnumGameModelType.Offline:
			text = Singleton<FriendController>.Ref().MakeOfflineText(_social.OfflineTime);
			fullName = "UI_Lobby_Friends_Offline";
			break;
		case Constant.EnumGameModelType.StandardModeBattle:
			text = LanguageMgr.LanguageUI("friend_61");
			break;
		case Constant.EnumGameModelType.FriendBattle:
			text = LanguageMgr.LanguageUI("friend_58");
			break;
		case Constant.EnumGameModelType.WaitBattle:
			text = LanguageMgr.LanguageUI("friend_59");
			break;
		case Constant.EnumGameModelType.StandardModeIdle:
			text = LanguageMgr.LanguageUI("friend_60");
			fullName = "UI_Lobby_Friends_OnLine";
			break;
		case Constant.EnumGameModelType.StandardModeMatch:
			text = LanguageMgr.LanguageUI("friend_57");
			break;
		case Constant.EnumGameModelType.ChangeLineup:
			text = LanguageMgr.LanguageUI("friend_67");
			break;
		case Constant.EnumGameModelType.ArenaChoose:
			text = LanguageMgr.LanguageUI("friend_68");
			break;
		case Constant.EnumGameModelType.ArenaBattle:
			text = LanguageMgr.LanguageUI("friend_69");
			break;
		case Constant.EnumGameModelType.ArenaIdle:
			text = LanguageMgr.LanguageUI("friend_70");
			fullName = "UI_Lobby_Friends_OnLine";
			break;
		case Constant.EnumGameModelType.ArenaMatch:
			text = LanguageMgr.LanguageUI("friend_71");
			break;
		case Constant.EnumGameModelType.Shop:
			text = LanguageMgr.LanguageUI("friend_72");
			break;
		case Constant.EnumGameModelType.WatchBattle:
			text = LanguageMgr.LanguageUI("friend_79");
			break;
		case Constant.EnumGameModelType.Moments:
			text = LanguageMgr.LanguageUI("friend_80");
			fullName = "UI_Lobby_Friends_OnLine";
			break;
		case Constant.EnumGameModelType.PostAMoment:
			text = LanguageMgr.LanguageUI("friend_81");
			break;
		case Constant.EnumGameModelType.ReplyAMoment:
			text = LanguageMgr.LanguageUI("friend_82");
			break;
		case Constant.EnumGameModelType.CardExchange:
			text = LanguageMgr.LanguageUI("friend_83");
			break;
		case Constant.EnumGameModelType.TvBattle:
			text = LanguageMgr.LanguageUI("friend_87");
			break;
		case Constant.EnumGameModelType.RankIdle:
			text = LanguageMgr.LanguageUI("friend_98");
			fullName = "UI_Lobby_Friends_OnLine";
			break;
		case Constant.EnumGameModelType.RankMatch:
			text = LanguageMgr.LanguageUI("friend_99");
			break;
		case Constant.EnumGameModelType.RankBattle:
			text = LanguageMgr.LanguageUI("friend_100");
			break;
		case Constant.EnumGameModelType.BattleEnd:
			text = LanguageMgr.LanguageUI("friend_94");
			break;
		case Constant.EnumGameModelType.DrawCards:
			text = LanguageMgr.LanguageUI("friend_95");
			break;
		case Constant.EnumGameModelType.Collecting:
			text = LanguageMgr.LanguageUI("friend_96");
			fullName = "UI_Lobby_Friends_OnLine";
			break;
		case Constant.EnumGameModelType.BattlePass:
			text = LanguageMgr.LanguageUI("friend_97");
			fullName = "UI_Lobby_Friends_OnLine";
			break;
		case Constant.EnumGameModelType.BeingInvited:
			text = LanguageMgr.LanguageUI("friend_101");
			break;
		case Constant.EnumGameModelType.MomentFighting:
			text = LanguageMgr.LanguageUI("friend_102");
			break;
		case Constant.EnumGameModelType.Trial:
			text = LanguageMgr.LanguageUI("friend_103");
			break;
		case Constant.EnumGameModelType.SearchMatching:
			text = LanguageMgr.LanguageUI("friend_106");
			break;
		case Constant.EnumGameModelType.PswMatchBattle:
			text = LanguageMgr.LanguageUI("friend_108");
			break;
		case Constant.EnumGameModelType.InvitaFriendMatch:
			text = LanguageMgr.LanguageUI("friend_111");
			break;
		case Constant.EnumGameModelType.PostCardComment:
			text = LanguageMgr.LanguageUI("friend_112");
			break;
		case Constant.EnumGameModelType.ActivityBattle:
			text = LanguageMgr.LanguageUI("friend_113");
			break;
		case Constant.EnumGameModelType.ActivityIdle:
			text = LanguageMgr.LanguageUI("friend_114");
			break;
		case Constant.EnumGameModelType.RankChoose:
			text = LanguageMgr.LanguageUI("friend_115");
			break;
		default:
			text = LanguageMgr.LanguageUI("friend_32");
			fullName = "UI_Lobby_Friends_OnLine";
			break;
		}
		StatusTxt.text = text;
		StatusIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(fullName));
	}

	private void CreatePlayerName()
	{
		PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, _social.NickName, _social.UserID, 22, "#502712");
	}

	private void OnReleasePlayerName()
	{
		PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
		_playerNameBase = null;
	}

	public void OnItemClicked()
	{
		if (_social != null)
		{
			switch (InteractionType)
			{
			case InteractionTypes.Profile:
				Singleton<PlayerController>.Ref().ShowProfile(_social.UserID);
				break;
			case InteractionTypes.SocialInfo:
				Singleton<FriendController>.Ref().ShowSocialInfoDialog(_social);
				break;
			}
		}
	}

	private void OnSocialContentChangedEvent(params object[] param)
	{
		if (param == null || param.Length == 0)
		{
			return;
		}
		int num = (int)param[0];
		if (_social != null && _social.UserID == num)
		{
			switch ((int)param[1])
			{
			case 2:
				CreateAvatar();
				break;
			case 1:
				CreatePlayerName();
				break;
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
				SetStatus();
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
				SetRelationshipType();
			}
		}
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
}

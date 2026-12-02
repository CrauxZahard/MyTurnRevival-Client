// Ported from the 2.1 arm64 build (UIFriendItem). All methods ported (incl. the CreateAvatar closure).
using Game;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.Logic;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class UIFriendItem : MonoBehaviour
{
	public enum InteractionTypes
	{
		Forbidden = 0,
		Profile = 1,
		FriendInfo = 2
	}

	public InteractionTypes InteractionType;

	public Transform AvatarTrans;

	public GameObject ApplyObj;

	public GameObject RecommendObj;

	public GameObject FightingObj;

	public Text NickNameTxt;

	public Text StatusTxt;

	public Image StatusIcon;

	public Text StarsTxt;

	public Image RankImg;

	public GameObject MaxRankObj;

	public Text MaxRankLevelTxt;

	public Text PlayerIdTxt;

	public Transform PlayerNameRoot;

	private const string STATUS_ICON_ONLINE = "UI_Lobby_Friends_OnLine";

	private const string STATUS_ICON_BUSY = "UI_Lobby_Friends_Busy";

	private const string STATUS_ICON_OFFLINE = "UI_Lobby_Friends_Offline";

	private PlayerAvatar _playerAvatar;

	private PlayerNameBase _playerNameBase;

	private FriendModel.Friend _friend;

	public FriendModel.Friend friend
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

	private void Awake()
	{
		UITools.ReceiveMessage(FriendController.RefreshFriendItemEvent, OnRefreshFriendEvent);
	}

	private void OnDestroy()
	{
		UITools.RemoveMessage(FriendController.RefreshFriendItemEvent, OnRefreshFriendEvent);
		DoRecycle();
		OnReleasePlayerName();
	}

	private void OnRefreshFriendEvent(object[] param)
	{
		if (param == null || _friend == null || param.Length == 0)
		{
			return;
		}
		FriendModel.Friend f = (FriendModel.Friend)param[0];
		if (f.friendID == _friend.friendID)
		{
			_friend = f;
			Reset();
			InitUI();
		}
	}

	private void InitUI()
	{
		if (_friend != null)
		{
			CreatePlayerName();
			CreateAvatar();
			StarsTxt.text = _friend.stars.ToString();
			SetType();
			SetStatus();
			ShowOrHideRankImage(false);
		}
	}

	private void Reset()
	{
		ApplyObj.SetActive(false);
		RecommendObj.SetActive(false);
		FightingObj.SetActive(false);
		NickNameTxt.text = string.Empty;
		StatusTxt.text = string.Empty;
		StarsTxt.text = "0";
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
		_playerAvatar.Init(_friend.avatarID, _friend.avatarFrameID);
		_playerAvatar.SetClickAction(delegate
		{
			OnItemClicked();
		});
	}

	private void SetType()
	{
		switch (_friend.fty)
		{
		case FriendModel.EnumFriendType.Apply:
			ApplyObj.SetActive(true);
			break;
		case FriendModel.EnumFriendType.Recent:
			RecommendObj.SetActive(true);
			break;
		}
	}

	private void SetStatus()
	{
		string icon = STATUS_ICON_BUSY;
		string text;
		switch (_friend.status)
		{
		case Constant.EnumGameModelType.Offline:
			text = Singleton<FriendController>.Ref().MakeOfflineText(_friend.offlineTime);
			icon = STATUS_ICON_OFFLINE;
			break;
		case Constant.EnumGameModelType.StandardModeBattle:
			text = LanguageMgr.LanguageUI("friend_61");
			SetFightingIfFriend();
			break;
		case Constant.EnumGameModelType.FriendBattle:
			text = LanguageMgr.LanguageUI("friend_58");
			SetFightingIfFriend();
			break;
		case Constant.EnumGameModelType.WaitBattle:
			text = LanguageMgr.LanguageUI("friend_59");
			break;
		case Constant.EnumGameModelType.StandardModeIdle:
			text = LanguageMgr.LanguageUI("friend_60");
			icon = STATUS_ICON_ONLINE;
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
			SetFightingIfFriend();
			break;
		case Constant.EnumGameModelType.ArenaIdle:
			text = LanguageMgr.LanguageUI("friend_70");
			icon = STATUS_ICON_ONLINE;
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
			icon = STATUS_ICON_ONLINE;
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
			icon = STATUS_ICON_ONLINE;
			break;
		case Constant.EnumGameModelType.RankMatch:
			text = LanguageMgr.LanguageUI("friend_99");
			break;
		case Constant.EnumGameModelType.RankBattle:
			text = LanguageMgr.LanguageUI("friend_100");
			SetFightingIfFriend();
			break;
		case Constant.EnumGameModelType.BattleEnd:
			text = LanguageMgr.LanguageUI("friend_94");
			break;
		case Constant.EnumGameModelType.DrawCards:
			text = LanguageMgr.LanguageUI("friend_95");
			break;
		case Constant.EnumGameModelType.Collecting:
			text = LanguageMgr.LanguageUI("friend_96");
			icon = STATUS_ICON_ONLINE;
			break;
		case Constant.EnumGameModelType.BattlePass:
			text = LanguageMgr.LanguageUI("friend_97");
			icon = STATUS_ICON_ONLINE;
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
			SetFightingIfFriend();
			break;
		case Constant.EnumGameModelType.InvitaFriendMatch:
			text = LanguageMgr.LanguageUI("friend_111");
			SetFightingIfFriend();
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
			icon = STATUS_ICON_ONLINE;
			break;
		}
		bool showId = _friend.playerID > 0;
		PlayerIdTxt.text = string.Format("ID:{0}", _friend.playerID.ToString());
		StatusTxt.text = text;
		StatusIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(icon));
		OnShowPlayerIdTxt(showId);
		OnShowStatusTxt(!showId);
	}

	// The in-battle cases of SetStatus share this tail in the original switch.
	private void SetFightingIfFriend()
	{
		if (_friend.fty == FriendModel.EnumFriendType.Friend)
		{
			FightingObj.SetActive(true);
		}
	}

	private void OnShowPlayerIdTxt(bool isShow)
	{
		if (PlayerIdTxt.gameObject.activeSelf != isShow)
		{
			PlayerIdTxt.gameObject.SetActive(isShow);
		}
	}

	private void OnShowStatusTxt(bool isShow)
	{
		if (StatusTxt.gameObject.activeSelf != isShow)
		{
			StatusTxt.gameObject.SetActive(isShow);
		}
		if (StatusIcon.gameObject.activeSelf != isShow)
		{
			StatusIcon.gameObject.SetActive(isShow);
		}
	}

	private void SetRankImage()
	{
		ShowOrHideRankImage(false);
	}

	private void ShowOrHideRankImage(bool isShow)
	{
		if (RankImg.transform.gameObject.activeSelf != isShow)
		{
			RankImg.transform.gameObject.SetActive(isShow);
		}
		if (!isShow)
		{
			MaxRankObj.gameObject.SetActive(false);
		}
	}

	private void CreatePlayerName()
	{
		PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, _friend.name, _friend.friendID, 22, "#502712");
	}

	private void OnReleasePlayerName()
	{
		PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
		_playerNameBase = null;
	}

	public void OnItemClicked()
	{
		if (_friend == null)
		{
			return;
		}
		switch (InteractionType)
		{
		case InteractionTypes.Profile:
			Singleton<PlayerController>.Ref().ShowProfile(_friend.friendID);
			break;
		case InteractionTypes.FriendInfo:
			Singleton<FriendController>.Ref().ShowFriendInfoDialog(_friend);
			break;
		}
	}
}

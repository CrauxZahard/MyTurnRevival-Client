// Ported from the 2.1 arm64 build (Game.UI.Logic.UIProfileInfoView incl. <InitPVPInfo>b__56_0, <OnClickFollow>b__81_0). All methods ported.
using Tools;
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Profile_InfoPanel_Prefab")]
	public class UIProfileInfoView : UIView<UIProfileInfoView>
	{
		public Transform AvatarTrans;

		public Button EditAvatarButton;

		public GameObject EditAvatarIcon;

		public GameObject EditExchangeIcon;

		public RectTransform AvatarRedPoint;

		public Button EditNameButton;

		public GameObject NameEditIcon;

		public Text NameTxt;

		public Button EditSignButton;

		public GameObject SignEditIcon;

		public Text SignTxt;

		public Text IDTxt;

		public Text TotalLoginDaysTxt;

		public Text TotalHerosTxt;

		public Text TotalEquipsTxt;

		public Text TotalEmotionsTxt;

		public Text PeekWinNumsTxt;

		public Text PeekAllWinNumTxt;

		public Text ArenaWinNumsTxt;

		public Text ArenaStarsTxt;

		public Text WinCount;

		public Text MaxStarCount;

		public Text ArenaWinCount;

		public Image ArenaIcon;

		public Text MaxRankLevel;

		public Image MaxRankIcon;

		public GameObject FavouriteHeroButton;

		public CommonCardDetail CommonCardDetail;

		public Text HeroLevel;

		public Text HeroWinCount;

		public Text HeroContinueWinNum;

		public Transform PlayerNameRoot;

		public Text TextView;

		public Text TextFans;

		public Text TextLike;

		public Text TextFollow;

		public Button BtnLike;

		public Image ImgLike;

		public Button BtnFollow;

		public Image ImgSocialState;

		public Sprite[] SocialStateSprites;

		private const string NORMAL_ROTATION_PATH = "UI_Lobby_Profile_1Icon3";

		private const string GRAY_EMPTY_PATH = "UI_Lobby_Profile_EmptyImg";

		private PlayerModel.Profile _profile;

		private PlayerModel _playerModel;

		private PlayerController _playerController;

		private PlayerAvatar _playerAvatar;

		private PlayerNameBase _playerNameBase;

		private bool _isCurPlayer;

		protected override void Awake()
		{
			base.Awake();
			_playerController = Singleton<PlayerController>.Ref();
			_playerModel = Singleton<PlayerModel>.Ref();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_profile = Singleton<PlayerModel>.Ref().ProfileData;
			if (_profile != null)
			{
				_isCurPlayer = _playerModel.AccountInfo.userId == _profile.userId;
				InitUI();
			}
		}

		public override void OnLeave()
		{
			base.OnLeave();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (_playerAvatar != null)
			{
				RecycleAsset component = _playerAvatar.GetComponent<RecycleAsset>();
				if (component != null)
				{
					component.DoRecycle();
				}
			}
			OnReleasePlayerName();
		}

		private void InitUI()
		{
			InitProfileInfo();
			InitSummaryStatisticInfo();
			InitPVPInfo();
			FavouriteHeroButton.SetActive(_isCurPlayer);
			InitHeroInfo();
			InitSocialUI();
			OnCreateAvatarRedPoint();
		}

		private void InitProfileInfo()
		{
			NameTxt.text = _profile.nickname;
			SignTxt.text = string.IsNullOrEmpty(_profile.sign) ? LanguageMgr.LanguageUI("UI_MainProfile_Tips44") : _profile.sign;
			SignTxt.fontStyle = string.IsNullOrEmpty(_profile.sign) ? FontStyle.Italic : FontStyle.Normal;
			EditAvatarIcon.SetActive(_isCurPlayer);
			EditExchangeIcon.SetActive(_isCurPlayer);
			NameEditIcon.SetActive(_isCurPlayer);
			SignEditIcon.SetActive(_isCurPlayer);
			IDTxt.text = string.Format(LanguageMgr.LanguageUI("UI_ProfileLayer_Prefab_19"), _profile.userId);
			CreateAvatar();
		}

		private void InitSummaryStatisticInfo()
		{
			if (_profile != null)
			{
				TotalLoginDaysTxt.text = _profile.loginDays.ToString();
				TotalHerosTxt.text = _profile.ownHeroCardNum.ToString();
				TotalEquipsTxt.text = _profile.collectNum.ToString();
				TotalEmotionsTxt.text = _profile.chapter.ToString();
			}
		}

		private void InitPVPInfo()
		{
			WinCount.text = (_profile != null) ? _profile.respect.ToString() : "";
			MaxStarCount.text = (_profile != null) ? _profile.winCount.ToString() : "";
			int rank = (_profile != null && _profile.standardRecords != null) ? _profile.standardRecords[0].Segment : 1;
			SetRankIconData(rank, 5, ArenaIcon, ArenaWinCount);
			ShowRankPoints(ArenaWinCount, ArenaIcon, (_profile != null && _profile.standardRecords != null) ? _profile.standardRecords[0] : null);
			if (Singleton<PlayerModel>.Ref().GetFunctionState(FunctionType.Func_PeakMode) == response1616.Types.state.Used)
			{
				int peakRank = (_profile != null && _profile.rankRecords != null) ? _profile.rankRecords[0].Segment : 1;
				SetRankIconData(peakRank, 7, MaxRankIcon, MaxRankLevel);
				ShowRankPoints(MaxRankLevel, MaxRankIcon, (_profile != null && _profile.rankRecords != null) ? _profile.rankRecords[0] : null);
				return;
			}
			MaxRankLevel.text = LanguageMgr.LanguageUI("UI_NewProfileLayer_UnOpen");
			ShowRankPoints(MaxRankLevel, MaxRankIcon, null);   // REVIVAL: back to the prefab's layout
			AssetBundleManager.Instance.LoadAssetAsync<Sprite>(LoadConfigMgr.GetResourceCode("UI_Lobby_Profile_EmptyImg"), delegate(Sprite sprite)
			{
				MaxRankIcon.sprite = sprite;
				MaxRankIcon.SetNativeSize();
				MaxRankIcon.transform.localScale = Vector3.one;
			});
		}

		// REVIVAL: "Highest Rank" / "Highest Draft rank" showed only the tier's name; the server sends the season's best tier and
		// its points (arena.ts profileArenaRecords), shown as a second line under the name ("Vast Galaxy" / "1430 points"). In the
		// Overview boxes the two lines would run into the rank icon, so the icon gets a little smaller and moves up (the values are
		// set, not added, as this runs again on every refresh).
		public static void ShowRankPoints(Text text, Image icon, ArenaRecord record)
		{
			if (text == null)
			{
				return;
			}
			bool points = record != null && record.Score > 0;
			if (points)
			{
				text.text = text.text + "\n" + string.Format(LanguageMgr.LanguageUI("UI_Revival_RankPoints"), record.Score);
			}
			if (icon != null)
			{
				// the prefab's own layout without points (another profile may be shown in the same view)
				icon.transform.localScale = points ? new Vector3(0.8f, 0.8f, 1f) : Vector3.one;
				icon.transform.localPosition = new Vector3(0f, points ? 14f : 3f, 0f);
				Vector3 at = text.transform.localPosition;
				text.transform.localPosition = new Vector3(at.x, points ? -45f : -43f, at.z);
			}
		}

		private void SetRankIconData(int rank, int mode, Image icon, Text text)
		{
			Cfg_Rank_JsonData rankJsonDataFromRank = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Rank_Json.json") as Cfg_Rank_JsonReader).GetRankJsonDataFromRank(rank, mode);
			if (rankJsonDataFromRank != null)
			{
				text.text = rankJsonDataFromRank.rankName;
				icon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(rankJsonDataFromRank.rankIconMini);
				icon.SetNativeSize();
			}
		}

		private void InitHeroInfo()
		{
			Card favouriteCard = _profile.GetFavouriteCard();
			CardModel.CardDetail favouriteRoleDetail = _profile.GetFavouriteRoleDetail();
			if (favouriteRoleDetail != null)
			{
				int star = (favouriteCard != null) ? favouriteCard.Star : 0;
				CommonCardDetail.Init(favouriteRoleDetail, false, false);
				CommonCardDetail.SetStarValue(star);
				CommonCardDetail.ShowTextMap(false);
				HeroLevel.text = favouriteRoleDetail.lv.ToString();
			}
			else
			{
				HeroLevel.text = "0";
			}
			HeroWinCount.text = (favouriteCard != null) ? _profile.GetCardTotalWinNum(favouriteCard).ToString() : "0";
			HeroContinueWinNum.text = (favouriteCard != null) ? favouriteCard.WinStreakMax.ToString() : "0";
		}

		private void CreateAvatar()
		{
			_playerAvatar = AvatarTrans.GetComponentInChildren<PlayerAvatar>();
			if (_playerAvatar == null)
			{
				_playerAvatar = UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", AvatarTrans);
				_playerAvatar.transform.SetSiblingIndex(0);
			}
			_playerAvatar.Init(_profile.avatarID, _profile.avatarFrameID);
		}

		private void CreatePlayerName(string name)
		{
			PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, name, _profile.userId, 22, "#83441D");
		}

		private void OnReleasePlayerName()
		{
			PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
			_playerNameBase = null;
		}

		public void OnClickAvatar()
		{
			if (_isCurPlayer)
			{
				CollectingController.ShowAvatarLayer();
			}
		}

		public void OnClickName()
		{
			if (_isCurPlayer)
			{
				_playerController.ShowReNameLayer(_profile.nickname);
			}
		}

		public void OnClickSign()
		{
			if (_isCurPlayer)
			{
				_playerController.ShowSignLayer(_profile.sign);
			}
		}

		public void OnSetFavouriteButtonClicked()
		{
			ShowCustomHeroCardItemsLayer(LanguageMgr.LanguageUI("UI_MainProfile_Tips94"), LanguageMgr.LanguageUI("UI_MainProfile_Tips95"), OnFavouriteHeroSelected, false, true, 0, 5);
			Singleton<PlayerController>.Ref().OnReq1618(107, null);
		}

		private static void ShowCustomHeroCardItemsLayer(string title, string okButtonTxt, Action<int> callback, bool onlyActived, bool grayIfUnactive = true, int defalutHeroType = 0, int maxItemsPerLine = 5)
		{
			Intent intent = new Intent(LayerType.UICustomHeroCardItems);
			intent.SetAction(148);
			Bundle bundle = new Bundle();
			bundle.PutString("Title", title);
			bundle.PutString("OKButtonTxt", okButtonTxt);
			bundle.PutObject("Callback", callback);
			bundle.PutBool("ActiveOnly", onlyActived);
			bundle.PutBool("GrayIfUnactive", grayIfUnactive);
			bundle.PutInt("DefaultType", defalutHeroType);
			bundle.PutInt("MaxItemsPerLine", maxItemsPerLine);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		[EventMethod("PlayerController.ChangeNameEvent")]
		private void OnChangeNameEvent(params object[] param)
		{
			NameTxt.text = Singleton<PlayerModel>.Ref().AccountInfo.nickname;
		}

		[EventMethod("PlayerController.ChangeSignEvent")]
		private void OnChangeSignEvent(params object[] param)
		{
			SignTxt.text = Singleton<PlayerModel>.Ref().BaseInfo.sign;
		}

		[EventMethod("PlayerController.ChangeAvatarEvent")]
		private void OnChangeAvatarEvent(params object[] param)
		{
			_playerAvatar.Init(Singleton<PlayerModel>.Ref().BaseInfo.avatarID, Singleton<PlayerModel>.Ref().BaseInfo.avatarFrameID);
		}

		[EventMethod("CollectingController.CollectionItemActivetedEvent")]
		private void OnCollectionItemActivetedEvent(params object[] param)
		{
			if (_profile != null)
			{
				Singleton<PlayerController>.Ref().ShowProfile(_profile.userId);
			}
		}

		[EventMethod("PlayerController.RefreshProfileInfo")]
		private void OnRefreshProfileInfo(params object[] param)
		{
			_profile = Singleton<PlayerModel>.Ref().ProfileData;
			InitSummaryStatisticInfo();
		}

		[EventMethod("PlayerController.RefreshUnlockFunc")]
		private void OnRefreshUnlockFuncEvent(params object[] param)
		{
			InitPVPInfo();
		}

		[EventMethod("PlayerController.FavouriteHeroChanged")]
		private void OnFavouriteHeroChanged(params object[] param)
		{
			int favoriteId = (param != null && param.Length != 0) ? ((int)param[0]) : 0;
			_profile.favoriteId = favoriteId;
			InitHeroInfo();
		}

		[EventMethod("CollectingController.RefreshAvatarRedPointEvent")]
		private void OnAvatarRedPointRefreshEvent(params object[] param)
		{
		}

		private void OnFavouriteHeroSelected(int heroId)
		{
			Singleton<PlayerController>.Ref().OnReq1614(heroId);
		}

		private void OnCreateAvatarRedPoint()
		{
			if (_isCurPlayer)
			{
				Singleton<RedPointController>.Ref().CreateRedPoint(AvatarRedPoint, "Lobby.PlayerInfo.PlayerOverview", null);
				Singleton<RedPointController>.Ref().SetRedPointNodeData("Lobby.PlayerInfo.PlayerOverview");
			}
		}

		private void InitSocialUI()
		{
			TextView.text = string.Format("{0}", _profile.vistors);
			TextFans.text = string.Format("{0}", _profile.fans);
			TextLike.text = string.Format("{0}", _profile.likes);
			InMySocialPage();
			RefreshSocialState();
		}

		private void RefreshSocialState()
		{
			string text = string.Empty;
			switch (_profile.friendState)
			{
			case 0:
			case 1:
				text = LanguageMgr.LanguageUI("UI_Lobby_Social_Info_Prefab_6");
				ImgSocialState.sprite = SocialStateSprites[0];
				break;
			case 2:
				text = LanguageMgr.LanguageUI("UI_Lobby_Social_Info_Prefab_8");
				ImgSocialState.sprite = SocialStateSprites[2];
				break;
			case 3:
				text = LanguageMgr.LanguageUI("UI_Lobby_Social_Info_Prefab_7");
				ImgSocialState.sprite = SocialStateSprites[1];
				break;
			}
			TextFollow.text = text;
		}

		private void InMySocialPage()
		{
			int userId = Singleton<PlayerModel>.Ref().AccountInfo.userId;
			BtnFollow.gameObject.SetActive(userId != _profile.userId);
			BtnLike.interactable = userId != _profile.userId && !_profile.isLike;
			ImgLike.color = _profile.isLike ? Color.gray : Color.white;
		}

		private void EnableLikeImage()
		{
			ImgLike.color = Color.gray;
		}

		public void OnClickFollow()
		{
			if (_profile.friendState == 3 || _profile.friendState == 2)
			{
				Singleton<FriendController>.Ref().OnReq1903(_profile.userId);
				return;
			}
			Singleton<FriendController>.Ref().OnReq1902(_profile.userId, 2, delegate
			{
				_profile.friendState = (_profile.friendState == 1) ? 2 : 3;
				_profile.fans++;
				InitSocialUI();
			});
		}

		public void OnClickLike()
		{
			Singleton<PlayerController>.Ref().OnReq1619(_profile.userId);
		}

		[EventMethod("FriendController.RemoveSocialEvent")]
		private void OnRemoveSocialEvent(params object[] param)
		{
			SocialModel.SocialType socialType = (SocialModel.SocialType)param[0];
			if (socialType == SocialModel.SocialType.Followers)
			{
				_profile.friendState = (_profile.friendState == 2) ? 1 : 0;
				if (_profile.fans >= 1)
				{
					_profile.fans--;
				}
				InitSocialUI();
			}
		}

		[EventMethod("PlayerController.RefreshPlayerSociaEvent")]
		private void OnRefreshSocialUI(params object[] param)
		{
			int userId = (int)param[0];
			int likes = (int)param[1];
			if (_profile.userId == userId)
			{
				_profile.likes = likes;
				_profile.isLike = true;
				InitSocialUI();
			}
		}
	}
}

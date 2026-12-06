// Ported from the 2.1 arm64 build (Game.UI.Logic.ProfileLayer). All methods ported, incl. the ctor field initializers and
// the [Header] attributes the stub dropped.
// REVIVAL: the month picker's list is fitted to its rows (Revival.Game.DropdownFit).
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class ProfileLayer : BaseLayer
	{
		public enum ProfileType
		{
			Hero = 1,
			Equip = 2,
			BattleRecord = 3
		}

		private const string BgPath = "SglPic_PVPDuel_BgImage";

		private const string ProfileItem = "ProfileItem";

		private const string BattleItem = "BattleItem";

		public Image ImgBg;

		public RectTransform TopRoot;

		[Header("Profile Info")]
		public Transform AvatarTrans;

		public Button EditAvatarButton;

		public GameObject EditAvatarIcon;

		public Button EditNameButton;

		public GameObject NameEditIcon;

		public Text NameTxt;

		public Button EditSignButton;

		public GameObject SignEditIcon;

		public Text SignTxt;

		public Image ImgHeart;

		public Text IDTxt;

		[Header("SummaryStatistic")]
		public Text TotalLoginDaysTxt;

		public Text TotalHerosTxt;

		public Text TotalEquipsTxt;

		public Text TotalEmotionsTxt;

		public Text PeekWinNumsTxt;

		public Text PeekAllWinNumTxt;

		public Text ArenaWinNumsTxt;

		public Text ArenaStarsTxt;

		[Header("Hero Battle Record")]
		public LoopListView LoopListView;

		[Header("Rank and Arena")]
		public UIDropDownClick DropdownDate;

		public Image[] ImgRanking;

		public Image[] ImgRankBg;

		public GameObject[] OpenFunObj;

		public GameObject[] UnOpenFunObj;

		public Text[] TxtAllWinInfo;

		public GameObject[] MaxRankLevelObj;

		public Text[] MaxRankLevelTxt;

		private UIMainUITopBars _topBars;

		private PlayerAvatar _playerAvatar;

		private PlayerModel.Profile _profile;

		private bool _isCurPlayer;

		private PlayerController _playerController;

		private ProfileType _profileType = ProfileType.Hero;

		private List<string> _formatMonths = new List<string>();

		private List<ArenaRecord> _recordStandarData = new List<ArenaRecord>();

		private List<ArenaRecord> _recordPeakData = new List<ArenaRecord>();

		private List<ArenaRecord> _recordRankingData = new List<ArenaRecord>();

		private int _currSelectMonth;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_profile = intent.GetExtras().GetObject<PlayerModel.Profile>("profile");
			_playerController = Singleton<PlayerController>.Ref();
			_isCurPlayer = Singleton<PlayerModel>.Ref().AccountInfo.userId == _profile.userId;
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_profile != null)
			{
				_profile.ClearCaches();
			}
			if (_playerAvatar != null)
			{
				RecycleAsset component = _playerAvatar.GetComponent<RecycleAsset>();
				if (component != null)
				{
					component.DoRecycle();
				}
			}
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
			_recordStandarData.Clear();
			_formatMonths.Clear();
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("PlayerController.ChangeNameEvent", OnChangeNameEvent);
			UITools.ReceiveMessage("PlayerController.ChangeSignEvent", OnChangeSignEvent);
			UITools.ReceiveMessage("PlayerController.ChangeAvatarEvent", OnChangeAvatarEvent);
		}

		private void InitUI()
		{
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopRoot.transform, LanguageMgr.LanguageUI("profile_1"), (UIMainUITopBars.StateMask)72);
			}
			LoadBg();
			InitProfileInfo();
			InitSummaryStatisticInfo();
			InitList();
			RefreshDropdownDate();
			SetRankTotalInfo();
		}

		private void LoadBg()
		{
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("SglPic_PVPDuel_BgImage"));
			if (sprite != null)
			{
				ImgBg.sprite = sprite;
			}
		}

		private void InitProfileInfo()
		{
			NameTxt.text = _profile.nickname;
			SignTxt.text = _profile.sign;
			EditAvatarIcon.SetActive(_isCurPlayer);
			NameEditIcon.SetActive(_isCurPlayer);
			SignEditIcon.SetActive(_isCurPlayer);
			ImgHeart.gameObject.SetActive(_profile.attention);
			IDTxt.text = string.Format(LanguageMgr.LanguageUI("UI_ProfileLayer_Prefab_19"), _profile.userId);
			CreateAvatar();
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

		private void InitSummaryStatisticInfo()
		{
			if (_profile != null)
			{
				TotalLoginDaysTxt.text = _profile.loginDays.ToString();
				TotalHerosTxt.text = _profile.roleCollect.ToString();
				TotalEquipsTxt.text = _profile.equipCollect.ToString();
				TotalEmotionsTxt.text = _profile.emojiCollect.ToString();
				PeekWinNumsTxt.text = _profile.accWins.ToString();
				PeekAllWinNumTxt.text = _profile.totalWins.ToString();
				ArenaWinNumsTxt.text = _profile.winCount.ToString();
				ArenaStarsTxt.text = _profile.stars.ToString();
			}
		}

		private void InitList()
		{
			if (LoopListView != null)
			{
				LoopListView.ClearSnapData();
				LoopListView.InitListView(GetTotalItemDataCount(), OnGetItemByIndex);
			}
		}

		private void InitPVPInfo()
		{
			RefreshDropdownDate();
			SetRankTotalInfo();
		}

		private void SetDropdownDate()
		{
			RefreshDropdownDate();
		}

		private void SetRankTotalInfo()
		{
			for (int i = 0; i < UnOpenFunObj.Length; i++)
			{
				switch (i)
				{
				case 0:
					SetStarDataInfo(0);
					break;
				case 1:
					SetWinDataInfo(1);
					break;
				default:
					SetRankDataInfo(i);
					break;
				}
			}
		}

		private void SetStarDataInfo(int index)
		{
			int value = _profile.winCount;
			UnOpenFunObj[index].SetActive(value < 1);
			OpenFunObj[index].SetActive(value > 0);
			TxtAllWinInfo[index].text = string.Format("{0}", _profile.stars);
		}

		private void SetWinDataInfo(int index)
		{
			int value = _profile.accWins;
			UnOpenFunObj[index].SetActive(value < 1);
			OpenFunObj[index].SetActive(value > 0);
			TxtAllWinInfo[index].text = string.Format("{0}", _profile.totalWins);
		}

		private void SetRankDataInfo(int index)
		{
			ArenaRecord arenaRecord = _profile.rankRecords[0];
			int winBattleCount = arenaRecord.WinBattleCount;
			UnOpenFunObj[index].SetActive(winBattleCount < 1);
			OpenFunObj[index].SetActive(winBattleCount > 0);
			if (winBattleCount < 1)
			{
				return;
			}
			Singleton<CfgMgr>.Ref().GetFile("Cfg_Rank_Json.json");
			MatchLevelModel.RankData rankDataFromPoint = Singleton<MatchLevelModel>.Ref().GetRankDataFromPoint(arenaRecord.Score, 7);
			if (rankDataFromPoint == null)
			{
				return;
			}
			if (rankDataFromPoint.needPoint == 0)
			{
				if (ImgRanking[index].gameObject.activeSelf)
				{
					ImgRanking[index].gameObject.SetActive(false);
				}
				if (!MaxRankLevelObj[index].gameObject.activeSelf)
				{
					MaxRankLevelObj[index].gameObject.SetActive(true);
				}
				MaxRankLevelTxt[index].text = (arenaRecord.Score + 1 - rankDataFromPoint.cfgData.totalPoint).ToString();
			}
			else if (MaxRankLevelObj[index].gameObject.activeSelf)
			{
				MaxRankLevelObj[index].gameObject.SetActive(false);
			}
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(rankDataFromPoint.cfgData.rankIconBig);
			if (sprite != null)
			{
				ImgRankBg[index].sprite = sprite;
			}
		}

		private void RefreshList()
		{
			if (LoopListView != null)
			{
				LoopListView.SetListItemCount(GetTotalItemDataCount(), true);
				LoopListView.RefreshAllShownItem();
			}
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			LoopListViewItem loopListViewItem = null;
			if (index < 0 || index >= GetTotalItemDataCount())
			{
				return null;
			}
			object data = GetData(index);
			if (data is PlayerModel.Profile.ItemProfile)
			{
				loopListViewItem = listView.NewListViewItem("ProfileItem");
				loopListViewItem.GetComponent<UIProfileItem>().ItemProfile = data as PlayerModel.Profile.ItemProfile;
			}
			else if (data is BattleRecord)
			{
				loopListViewItem = listView.NewListViewItem("BattleItem");
				loopListViewItem.GetComponent<UIBattleProfileItem>().UserId = (_profile != null) ? _profile.userId : 0;
			}
			return loopListViewItem;
		}

		private object GetData(int index)
		{
			if (_profile != null)
			{
				switch (_profileType)
				{
				case ProfileType.Hero:
					CreateRoleProfilesIfNeed();
					if (index >= 0 && index < _profile.roleProfiles.Count)
					{
						return _profile.roleProfiles[index];
					}
					break;
				case ProfileType.Equip:
					CreateEquipProfilesIfNeed();
					if (index >= 0 && index < _profile.equipProfiles.Count)
					{
						return _profile.equipProfiles[index];
					}
					break;
				case ProfileType.BattleRecord:
					if (_profile.records != null && index >= 0 && index < _profile.records.Count)
					{
						return _profile.records[index];
					}
					break;
				}
			}
			return null;
		}

		private int GetTotalItemDataCount()
		{
			if (_profile != null)
			{
				switch (_profileType)
				{
				case ProfileType.Hero:
					CreateRoleProfilesIfNeed();
					return _profile.roleProfiles.Count;
				case ProfileType.Equip:
					CreateEquipProfilesIfNeed();
					return _profile.equipProfiles.Count;
				case ProfileType.BattleRecord:
					if (_profile.records != null)
					{
						return _profile.records.Count;
					}
					break;
				}
			}
			return 0;
		}

		private void CreateRoleProfilesIfNeed()
		{
			if (_profile != null && (_profile.roleProfiles == null || _profile.roleProfiles.Count <= 0))
			{
				_profile.CreateRoleProfiles();
			}
		}

		private void CreateEquipProfilesIfNeed()
		{
			if (_profile != null && (_profile.equipProfiles == null || _profile.equipProfiles.Count <= 0))
			{
				_profile.CreateEquipProfiles();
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

		public void OnClickAvatar()
		{
			if (_isCurPlayer)
			{
				CollectingController.ShowAvatarLayer();
			}
		}

		public void OnToggleValueChanged(ToggleButton toggleButton)
		{
			int result = 0;
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			string name = toggleButton.name;
			string text = name.Substring(toggleButton.name.IndexOf('_') + 1, 1);
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out result))
			{
				_profileType = (ProfileType)result;
				RefreshList();
			}
		}

		private void OnChangeNameEvent(params object[] param)
		{
			NameTxt.text = Singleton<PlayerModel>.Ref().AccountInfo.nickname;
		}

		private void OnChangeSignEvent(params object[] param)
		{
			SignTxt.text = Singleton<PlayerModel>.Ref().BaseInfo.sign;
		}

		private void OnChangeAvatarEvent(params object[] param)
		{
			_playerAvatar.Init(Singleton<PlayerModel>.Ref().BaseInfo.avatarID, Singleton<PlayerModel>.Ref().BaseInfo.avatarFrameID);
		}

		private List<string> FormatMonth()
		{
			_profile.rankRecords.Reverse();
			_profile.standardRecords.Reverse();
			_profile.peakRecords.Reverse();
			_recordStandarData.Clear();
			_recordPeakData.Clear();
			_recordRankingData.Clear();
			_formatMonths.Clear();
			for (int i = 0; i < _profile.standardRecords.Count; i++)
			{
				ArenaRecord arenaRecord = _profile.standardRecords[i];
				if (arenaRecord.Month.Contains("-"))
				{
					string[] array = arenaRecord.Month.Split('-');
					_formatMonths.Add(string.Format(LanguageMgr.LanguageUI("UI_ProfileLayer_Prefab_21"), array[1]));
				}
			}
			return _formatMonths;
		}

		private void RefreshDropdownDate()
		{
			DropdownDate.ClearOptions();
			DropdownDate.AddOptions(FormatMonth());
			Revival.Game.DropdownFit.Apply(DropdownDate);   // REVIVAL: the list showed no rows (Revival.Game.DropdownFit)
		}

		public void OnValueChange()
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			if (!string.IsNullOrEmpty(DropdownDate.captionText.text))
			{
				_currSelectMonth = DropdownDate.value;
				SetRankTotalInfo();
			}
		}
	}
}

// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleResultInfoLayer). All methods ported, incl. the lambdas
// <>c.<InitHeroProgressInfo>b__40_0/1 and <>c__DisplayClass45_0 (GrStar by team id), and the .ctor initializer
// (_colorAry). ShowBattleName's switch: jump table read from the .so; delay literals 0.3 / 0.08 read from the .so.
// REVIVAL: the battle-name banner says Ranked after a Ranked battle (Revival.Game.RankedMode, push 9104).
using Tools;
using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattleResultInfoLayer : BaseLayer
	{
		public GameObject Win;

		public GameObject Lose;

		public Text TextBattleName;

		public RectTransform TranMyHead;

		public Text TextMyName;

		public GameObject MyStar;

		public Text TextMyStar;

		public Text TextMyStarExt;

		public RectTransform TranEnemyHead;

		public Text TextEnemyName;

		public GameObject EnemyStar;

		public Text TextEnemyStar;

		public Text TextEnemyStarExt;

		public GameObject ShareButtonObj;

		public GameObject ShareOptionsObj;

		public Transform PlayerNameRoot;

		public Transform EnemyPlayerNameRoot;

		public GameObject HardBattleObj;

		public GameObject SocialObj;

		public Button FollowButton;

		public GameObject FollowedButton;

		public Button PraiseButton;

		public GameObject FollowedTipsObj;

		public GameObject BePraisedTipsObj;

		private string[] _colorAry = new string[2] { "#6DBE58", "#D65F5C" };

		public UIBattleResultInfoHeroPos[] MyUIBattleResultInfoHeroPos;

		public UIBattleResultInfoHeroPos[] EnemyUIBattleResultInfoHeroPos;

		public GameObject[] RankObj;

		public Text[] RankNames;

		public Image[] RankIcons;

		private BattleType _battleType;

		private PvpSceneModel _pvpSceneModel;

		private PlayerNameBase _playerNameBase;

		private PlayerNameBase _otherPlayerNameBase;

		private void Awake()
		{
			_pvpSceneModel = Singleton<PvpSceneModel>.Ref();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_battleType = (BattleType)intent.GetExtras().GetObject("battleType");
			InitUI();
			PlayVictoryVoice();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			AudioMgr.FadeVocal(true);
			AudioMgr.FadeVocal2(true);
			OnReleasePlayerName();
		}

		private void PlayVictoryVoice()
		{
			Team team = _pvpSceneModel.battleResult.IsWin ? _pvpSceneModel.GetMyTeam() : _pvpSceneModel.GetOtherTeam();
			team.PlayVictoryVoice();
		}

		private void InitUI()
		{
			OnReqProtoPlayerNameList();
			ShowBattleName();
			InitHeroInfo();
			InitHeroProgressInfo();
			AnimShowWinFlag();
			ShowHardBattle();
			SetRankInfo();
			CheckSocialInfo();
		}

		private void ShowHardBattle()
		{
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			bool isDifficultUp = myTeam != null && myTeam.isDifficultUp;
			HardBattleObj.gameObject.SetActive(isDifficultUp);
		}

		private void InitHeroProgressInfo()
		{
			string teamID = string.Empty;
			List<BattleShowLog> battleShowLogs = _pvpSceneModel.BattleShowLogs;
			List<BattleShowLog> myLogs = battleShowLogs.FindAll((BattleShowLog x) => PlayerModel.IsMyTeam(x.teamid));
			bool isShowStar = CheckShowStar();
			float delayTime = 0.3f;
			int i;
			for (i = 0; i < myLogs.Count - 1; i++)
			{
				MyUIBattleResultInfoHeroPos[i].Init(myLogs[i], isShowStar, delayTime, false);
				teamID = myLogs[i].teamid;
				delayTime += 0.08f;
			}
			MyUIBattleResultInfoHeroPos[myLogs.Count - 1].InitItem(myLogs[myLogs.Count - 1], teamID, true, isShowStar, delayTime, false);
			List<BattleShowLog> otherLogs = battleShowLogs.FindAll((BattleShowLog x) => !PlayerModel.IsMyTeam(x.teamid));
			Team otherTeam = _pvpSceneModel.GetTeam(otherLogs[0].teamid);
			delayTime = 0.3f;
			for (i = 0; i < otherLogs.Count - 1; i++)
			{
				EnemyUIBattleResultInfoHeroPos[i].Init(otherLogs[i], isShowStar, delayTime, otherTeam.isAI);
				teamID = otherLogs[i].teamid;
				delayTime += 0.08f;
			}
			EnemyUIBattleResultInfoHeroPos[otherLogs.Count - 1].InitItem(otherLogs[otherLogs.Count - 1], teamID, false, isShowStar, delayTime, otherTeam.isAI);
		}

		private bool CheckShowStar()
		{
			if (_battleType != BattleType.Standard && _battleType != BattleType.Ranking)
			{
				return false;
			}
			if (Singleton<PvpSceneModel>.Ref().IsTv)
			{
				return false;
			}
			return !Singleton<PvpSceneModel>.Ref().IsWatch;
		}

		private void ShowBattleName()
		{
			string text = string.Empty;
			switch (_battleType)
			{
			case BattleType.Training:
				text = LanguageMgr.LanguageUI("UI_BattleType_Info1");
				break;
			case BattleType.PVPFriend:
				text = string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_vs_standard"));
				break;
			case BattleType.Standard:
				text = LanguageMgr.LanguageUI("UI_BattleType_Info2");
				break;
			case BattleType.Peak:
				text = LanguageMgr.LanguageUI("UI_BattleType_Info3");
				break;
			case BattleType.Ranking:
				text = LanguageMgr.LanguageUI("UI_BattleType_Info4");
				break;
			case BattleType.PracticeTraninig:
				text = LanguageMgr.LanguageUI("UI_BattleType_Info6");
				break;
			case BattleType.UnlimitVs:
				text = string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_vs_standard_unlimited"));
				break;
			case BattleType.ArenaVs:
				text = string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_vs_arena"));
				break;
			case BattleType.Psw_FairVs:
				text = LanguageMgr.LanguageUI("common_battleType_psw_vs_fair");
				break;
			case BattleType.Psw_UnlimitVs:
				text = LanguageMgr.LanguageUI("common_battleType_psw_vs_unlimited");
				break;
			case BattleType.Psw_ArenaVs:
				text = LanguageMgr.LanguageUI("common_battleType_psw_vs_arena");
				break;
			case BattleType.Activity_Battle:
				text = LanguageMgr.LanguageUI("UI_CommonActivity_Tip11");
				break;
			case BattleType.Arena2Vs:
				text = string.Format(LanguageMgr.LanguageUI("common_vs_match_format"), LanguageMgr.LanguageUI("common_battleType_vs_arena2"));
				break;
			case BattleType.Psw_Arena2Vs:
				text = LanguageMgr.LanguageUI("common_battleType_psw_vs_arena2");
				break;
			}
			// REVIVAL: a battle the server reported as Ranked (push 9104) is named Ranked
			if (Revival.Game.RankedMode.LastBattleRanked)
			{
				text = Revival.Game.RankedTexts.Ranked;
			}
			TextBattleName.text = text;
		}

		private void InitHeroInfo()
		{
			Team myTeam = _pvpSceneModel.GetMyTeam();
			if (myTeam != null)
			{
				UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", TranMyHead).Init(myTeam.avatarID, myTeam.avatarFrameID);
				InitHeroStar(int.Parse(myTeam.TeamId));
			}
			Team otherTeam = _pvpSceneModel.GetOtherTeam();
			if (otherTeam != null)
			{
				UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", TranEnemyHead).Init(otherTeam.avatarID, otherTeam.avatarFrameID);
				InitHeroStar(int.Parse(otherTeam.TeamId));
			}
			CreatePlayerName();
		}

		private void InitHeroStar(int teamID)
		{
			bool isShowStar = CheckShowStar();
			MyStar.SetActive(isShowStar);
			EnemyStar.SetActive(isShowStar);
			if (isShowStar)
			{
				InitHeroStarByGameResule(teamID);
			}
		}

		private void InitHeroStarByGameResule(int teamID)
		{
			bool isMyTeam = PlayerModel.IsMyTeam(teamID);
			Text textStar = isMyTeam ? TextMyStar : TextEnemyStar;
			global::Protocol.GrStar grStar = _pvpSceneModel.battleResult.GameResult.Star.ToList().Find((global::Protocol.GrStar x) => x.Teamid == teamID);
			textStar.text = grStar.Stars.ToString();
			if (isMyTeam && grStar.TfStars != 0)
			{
				TextMyStarExt.gameObject.SetActive(true);
				TextMyStarExt.text = (grStar.TfStars > 0) ? string.Format("+{0}", grStar.TfStars) : grStar.TfStars.ToString();
				Color color;
				ColorUtility.TryParseHtmlString((grStar.TfStars >= 1) ? _colorAry[0] : _colorAry[1], out color);
				TextMyStarExt.color = color;
				TextMyStarExt.rectTransform.anchoredPosition = new Vector2(textStar.preferredWidth + 5f, 0f);
			}
		}

		private void SetShareButtonActive(bool active)
		{
			if (ShareButtonObj != null && ShareButtonObj.activeSelf != active)
			{
				ShareButtonObj.SetActive(active);
			}
		}

		public void AnimShowWinFlag()
		{
			if (_pvpSceneModel.battleResult.IsWin)
			{
				Win.SetActive(true);
			}
			else
			{
				Lose.SetActive(true);
			}
		}

		public void OnClickExit()
		{
			Singleton<PvpSceneController>.Ref().ExitFight();
			GameSceneManager.Instance.EnterHomeScene(true);
		}

		public void OnShareClicked()
		{
			SetShareButtonActive(false);
			ShareOptionsObj.SetActive(true);
		}

		public void OnGenerateLinkButtonClicked()
		{
			string link = new MomentModel.FightingADuelModel(_pvpSceneModel).GenerateALink();
			if (!string.IsNullOrEmpty(link))
			{
				UniClipboard.SetText(link);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_Friend_TV_4"));
			}
		}

		public void OnShareMomentButtonClicked()
		{
			MomentModel.FightingADuelModel fightingADuel = new MomentModel.FightingADuelModel(_pvpSceneModel);
			Singleton<FriendController>.Ref().ShowPostFightingMomentDialog(fightingADuel);
		}

		public void OnShareToGuildButtonClicked()
		{
		}

		public void OnPraiseOppentClicked()
		{
			int userId = 0;
			Team otherTeam = _pvpSceneModel.GetOtherTeam();
			if (otherTeam != null)
			{
				int.TryParse(otherTeam.TeamId, out userId);
				Singleton<FriendController>.Ref().OnReq1975(userId);
				SetPraiseButtonEnabled(false);
			}
		}

		public void OnFollowClicked()
		{
			int userId = 0;
			Team otherTeam = _pvpSceneModel.GetOtherTeam();
			if (otherTeam != null)
			{
				int.TryParse(otherTeam.TeamId, out userId);
				Singleton<FriendController>.Ref().OnReq1902(userId, 2);
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_116"));
				SetFollowButtonActive(false);
				SetFollowedButtonActive(true);
			}
		}

		private void OnReqProtoPlayerNameList()
		{
			Team myTeam = _pvpSceneModel.GetMyTeam();
			Team otherTeam = _pvpSceneModel.GetOtherTeam();
			if (myTeam != null && otherTeam != null)
			{
				List<int> userIds = new List<int>();
				userIds.Add(int.Parse(myTeam.TeamId));
				userIds.Add(int.Parse(otherTeam.TeamId));
				PlayerNameFactory.OnReqProtePlayerName(userIds);
			}
		}

		private void CreatePlayerName()
		{
			Team myTeam = _pvpSceneModel.GetMyTeam();
			Team otherTeam = _pvpSceneModel.GetOtherTeam();
			if (myTeam != null && otherTeam != null)
			{
				PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, myTeam.Nickname, int.Parse(myTeam.TeamId), 20, "#C3CCEB");
				PlayerNameFactory.OnCreatePlayerName(ref _otherPlayerNameBase, EnemyPlayerNameRoot, otherTeam.Nickname, int.Parse(otherTeam.TeamId), 20, "#EA9B8C");
			}
		}

		private void OnReleasePlayerName()
		{
			PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
			PlayerNameFactory.OnReleasePlayerName(ref _otherPlayerNameBase);
			_playerNameBase = null;
			_otherPlayerNameBase = null;
		}

		private void SetRankInfo()
		{
			PvpSceneModel pvpSceneModel = Singleton<PvpSceneModel>.Ref();
			bool isRank = pvpSceneModel.battleType == BattleType.Standard || pvpSceneModel.battleType == BattleType.Ranking;
			RankObj[0].SetActive(isRank);
			RankObj[1].SetActive(isRank);
			if (isRank)
			{
				Cfg_Rank_JsonData myRankCfg = GetRankCfgData(pvpSceneModel.GetMyTeam().rank, (int)pvpSceneModel.battleType);
				Cfg_Rank_JsonData otherRankCfg = GetRankCfgData(pvpSceneModel.GetOtherTeam().rank, (int)pvpSceneModel.battleType);
				CreateRankImg((myRankCfg != null) ? myRankCfg.rankIcon : null, RankIcons[0]);
				CreateRankImg((otherRankCfg != null) ? otherRankCfg.rankIcon : null, RankIcons[1]);
				RankNames[0].text = (myRankCfg != null) ? myRankCfg.rankName : null;
				RankNames[1].text = (otherRankCfg != null) ? otherRankCfg.rankName : null;
			}
		}

		private Cfg_Rank_JsonData GetRankCfgData(int rankID, int battleType)
		{
			return (Singleton<CfgMgr>.Ref().GetFile("Cfg_Rank_Json.json") as Cfg_Rank_JsonReader).GetRankJsonDataFromRank(rankID, battleType);
		}

		private void CreateRankImg(string sprPath, Image img)
		{
			if (!string.IsNullOrEmpty(sprPath))
			{
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(sprPath);
				if (sprite != null)
				{
					img.sprite = sprite;
				}
			}
		}

		private void CheckSocialInfo()
		{
			int userId = 0;
			if (Singleton<PvpSceneModel>.Ref().IsTv)
			{
				SetSocialEnabled(false);
				return;
			}
			bool isWatch = Singleton<PvpSceneModel>.Ref().IsWatch;
			SetSocialEnabled(!isWatch);
			if (isWatch)
			{
				return;
			}
			Team otherTeam = _pvpSceneModel.GetOtherTeam();
			if (otherTeam != null)
			{
				if (otherTeam.isAI)
				{
					SetPraiseButtonEnabled(false);
					SetFollowButtonActive(true);
					SetFollowButtonEnabled(false);
				}
				else
				{
					int.TryParse(otherTeam.TeamId, out userId);
					SearchSocialInfo(userId);
				}
			}
		}

		private void SetSocialEnabled(bool enabled = true)
		{
			if (SocialObj != null)
			{
				SocialObj.SetActive(enabled);
			}
		}

		private void SetPraiseButtonEnabled(bool enabled = true)
		{
			if (PraiseButton != null)
			{
				PraiseButton.enabled = enabled;
				PraiseButton.image.sprite = enabled ? PraiseButton.spriteState.highlightedSprite : PraiseButton.spriteState.disabledSprite;
				PraiseButton.image.SetNativeSize();
			}
		}

		private void SetFollowButtonActive(bool active = true)
		{
			if (FollowButton != null)
			{
				FollowButton.gameObject.SetActive(active);
			}
		}

		private void SetFollowButtonEnabled(bool enabled = true)
		{
			if (FollowButton != null)
			{
				FollowButton.enabled = enabled;
				// PraiseButton's sprite state, as in the original
				FollowButton.image.sprite = enabled ? PraiseButton.spriteState.highlightedSprite : PraiseButton.spriteState.disabledSprite;
				FollowButton.image.SetNativeSize();
			}
		}

		private void SetFollowedButtonActive(bool active = true)
		{
			if (FollowedButton != null)
			{
				FollowedButton.SetActive(active);
			}
		}

		private void SearchSocialInfo(int userId)
		{
			Singleton<FriendController>.Ref().OnReq1901(userId);
		}

		private void ShowRequestFriendDialog()
		{
			int friendID = 0;
			if (Singleton<PvpSceneModel>.Ref().IsTv || Singleton<PvpSceneModel>.Ref().IsWatch || _battleType == BattleType.PVPTutorial || _battleType == BattleType.Trial)
			{
				return;
			}
			Team otherTeam = _pvpSceneModel.GetOtherTeam();
			if (otherTeam != null && !otherTeam.isAI)
			{
				int.TryParse(otherTeam.TeamId, out friendID);
				Singleton<FriendController>.Ref().ShowBattleResultRequestFriendDialog(friendID);
			}
		}

		[EventMethod("FriendController.SearchSocialEvent")]
		private void OnSearchSocialEvent(object[] param)
		{
			if (param == null || param.Length == 0)
			{
				return;
			}
			SocialModel.Social social = param[0] as SocialModel.Social;
			if (social != null)
			{
				SocialModel.RelationshipState relationshipState = social.RelationshipState;
				SetFollowButtonActive(relationshipState == SocialModel.RelationshipState.None || relationshipState == SocialModel.RelationshipState.Followed);
				SetFollowedButtonActive(relationshipState == SocialModel.RelationshipState.Fans || relationshipState == SocialModel.RelationshipState.Concerned);
			}
		}

		[EventMethod("FriendController.AddFansEvent")]
		private void OnAddFansEvent(object[] param)
		{
			if (FollowedTipsObj != null)
			{
				FollowedTipsObj.SetActive(true);
			}
		}

		[EventMethod("FriendController.BePraisedEvent")]
		private void OnBePraisedEventEvent(object[] param)
		{
			if (param == null || param.Length == 0)
			{
				return;
			}
			SocialModel.Social social = param[0] as SocialModel.Social;
			if (social != null && social.UserID != Singleton<PlayerModel>.Ref().AccountInfo.userId && BePraisedTipsObj != null)
			{
				BePraisedTipsObj.SetActive(true);
			}
		}
	}
}

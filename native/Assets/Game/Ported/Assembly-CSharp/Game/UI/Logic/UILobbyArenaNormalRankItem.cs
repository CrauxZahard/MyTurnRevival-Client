// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyArenaNormalRankItem). All methods ported.
using Game.Controller;
using Game.Manager;
using Game.Model;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyArenaNormalRankItem : MonoBehaviour
	{
		[SerializeField]
		public Sprite[] spritesRank;

		[SerializeField]
		public Text textRanking;

		[SerializeField]
		public Image imgRanking;

		[SerializeField]
		public RectTransform imgIcon;

		[SerializeField]
		public Text textName;

		[SerializeField]
		public Text textSign;

		[SerializeField]
		public Image imgGrade;

		[SerializeField]
		public GameObject imgMaxLevelObj;

		[SerializeField]
		public Text textMaxLevelNum;

		[SerializeField]
		public Text textStar;

		public Image imgStar;

		public Transform PlayerNameRoot;

		public Text textScore;

		public Transform imgScore;

		private PlayerNameBase _playerNameBase;

		private NewArenaRank m_RankRecordData;

		private void Start()
		{
			base.transform.componentGet<Button>().addClickCallback(OnClickPersonalInfo, true);
		}

		private void OnDestroy()
		{
			OnReleasePlayerName();
			PlayerAvatar componentInChildren = imgIcon.GetComponentInChildren<PlayerAvatar>();
			if (componentInChildren != null)
			{
				componentInChildren.DoRecycle();
			}
		}

		private void CreatePlayerName(NewArenaRank rankRecordData)
		{
			PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, rankRecordData.Nickname, rankRecordData.UserId, 18, "#7F4913");
		}

		private void OnReleasePlayerName()
		{
			PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
			_playerNameBase = null;
		}

		private void OnClickPersonalInfo()
		{
			if (m_RankRecordData != null && Singleton<PlayerModel>.Ref().AccountInfo.userId != m_RankRecordData.UserId)
			{
				Singleton<FriendController>.Ref().OnReq1901(m_RankRecordData.UserId);
			}
		}

		public void ShowPersonalInfo(NewArenaRank rankRecordData)
		{
			if (rankRecordData == null)
			{
				return;
			}
			m_RankRecordData = rankRecordData;
			if (imgMaxLevelObj != null)
			{
				imgMaxLevelObj.SetActive(false);
			}
			if (rankRecordData.Order >= 1 && rankRecordData.Order <= 3 && spritesRank.Length == 3)
			{
				textRanking.gameObject.SetActive(false);
				imgRanking.gameObject.SetActive(true);
				imgRanking.sprite = spritesRank[rankRecordData.Order - 1];
			}
			else
			{
				if ((bool)imgRanking)
				{
					imgRanking.gameObject.SetActive(false);
				}
				textRanking.gameObject.SetActive(true);
				textRanking.text = (rankRecordData.Order >= 0) ? rankRecordData.Order.ToString() : LanguageMgr.LanguageUI("ui_lobby_arena_ranking_not_on_the_list");
			}
			int avatarID = 0;
			int avatarFrameID = 0;
			CollectingModel.ParseAvatar(rankRecordData.Avatar, ref avatarID, ref avatarFrameID);
			PlayerAvatar playerAvatar = imgIcon.GetComponentInChildren<PlayerAvatar>();
			if (playerAvatar == null)
			{
				playerAvatar = UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", imgIcon);
			}
			playerAvatar.Init(avatarID, avatarFrameID);
			playerAvatar.SetClickAction(delegate
			{
				OnClickPersonalInfo();
			});
			CreatePlayerName(rankRecordData);
			if (textSign != null)
			{
				textSign.text = rankRecordData.Signature.ToString().Trim();
			}
			if (textStar != null)
			{
				textStar.text = rankRecordData.Star.ToString();
			}
			if (textScore != null)
			{
				textScore.text = rankRecordData.Score.ToString();
			}
			if (m_RankRecordData.Ty == 5 || m_RankRecordData.Ty == 7)
			{
				if (rankRecordData.Rank >= 1)
				{
					// As in the original: type 5 looks up mode 7 and type 7 mode 5.
					MatchLevelModel.RankData rankDataFromPoint = Singleton<MatchLevelModel>.Ref().GetRankDataFromPoint(rankRecordData.Rank, (m_RankRecordData.Ty == 5) ? 7 : 5);
					if (rankDataFromPoint != null)
					{
						bool flag = rankDataFromPoint.needPoint == 0;
						if (imgMaxLevelObj.transform.gameObject.activeSelf != flag)
						{
							imgMaxLevelObj.transform.gameObject.SetActive(flag);
						}
						textMaxLevelNum.text = rankDataFromPoint.currPoint.ToString();
						if (!string.IsNullOrEmpty(rankDataFromPoint.cfgData.rankIcon))
						{
							imgGrade.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(rankDataFromPoint.cfgData.rankIcon);
							imgGrade.SetNativeSize();
						}
					}
				}
				if (imgGrade != null)
				{
					imgGrade.gameObject.SetActive(true);
				}
				if (imgStar != null)
				{
					imgStar.gameObject.SetActive(false);
				}
				if (imgScore != null)
				{
					imgScore.gameObject.SetActive(false);
				}
			}
			else if (m_RankRecordData.Ty == 4)
			{
				if (imgScore != null)
				{
					imgScore.gameObject.SetActive(true);
				}
				if (imgStar != null)
				{
					imgStar.gameObject.SetActive(false);
				}
				if (imgGrade != null)
				{
					imgGrade.gameObject.SetActive(false);
				}
			}
			else
			{
				if (imgStar != null)
				{
					imgStar.gameObject.SetActive(true);
				}
				if (imgGrade != null)
				{
					imgGrade.gameObject.SetActive(false);
				}
				if (imgScore != null)
				{
					imgScore.gameObject.SetActive(false);
				}
			}
		}
	}
}

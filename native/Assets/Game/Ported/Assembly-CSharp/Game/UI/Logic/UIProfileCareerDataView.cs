// Ported from the 2.1 arm64 build (Game.UI.Logic.UIProfileCareerDataView). All methods ported.
using Tools;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Profile_DataPanel_Prefab")]
	public class UIProfileCareerDataView : UIView<UIProfileCareerDataView>
	{
		public GameObject LockObj;

		public GameObject UnLockObj;

		public Text TxtOnline;

		public Text TxtLoginDay;

		public Text TxtWinNum;

		public Text TxtMaxStar;

		public Text TxtArenaWinNum;

		public Text TxtMaxRank;

		public Text TxtOneHeroWinNum;

		public Text TxtFourHeroWinNum;

		public Text TxtContinueWinNum;

		public Text TxtDefeatHeroNum;

		public Text TxtBigSkillNum;

		public Text TxtUseCardNum;

		public Text TxtUseMagicNum;

		public Text TxtDemageNum;

		public Text TxtShieldNum;

		public Text TxtHealNum;

		public Text TxtCoinNum;

		public Text TxtDiamondNum;

		public Text TxtFlagNum;

		public Text TxtCallNum;

		public Text TxtCardTotalLevel;

		public Text TxtHeroNum;

		public Text TxtEquipNum;

		public Text TxtItemNum;

		public Text TxtTalenNum;

		public Text TxtSkinNum;

		public Text TxtHeadNum;

		public Text TxtHeadFrameNum;

		public Text TxtCardBackNum;

		public Text TxtCardFrameNum;

		public Text TxtExpressNum;

		public Text TxtStoneNum;

		public Text TxtFriendBattleNum;

		public Text TxtFriendWatchNum;

		public Text TxtPwdBattleNum;

		public Text TxtCardCommentLikes;

		public Text TxtCircleReplayNum;

		public Text TxtCircleLikeNum;

		public Text TxtCircleSwitchNum;

		public Text TxtCircleBattleNum;

		public Text TxtCircleWatchNum;

		public Text TxtUnionReplayNum;

		public Text TxtUnionLikeNum;

		public Text TxtUnionSwitchNum;

		public Text TxtUnionBattleNum;

		public Text TxtUnionWatchNum;

		public Text TxtSendLikeNum;

		public Text TxtRespectNum;

		public Text TxtViewNum;

		public Text TxtLikeNum;

		private PlayerModel.Profile _profile;

		private Game.Model.Active _activeData
		{
			get
			{
				return Singleton<ActiveTaskModel>.Ref().curActive;
			}
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_profile = Singleton<PlayerModel>.Ref().ProfileData;
			InitUI();
		}

		public override void OnLeave()
		{
			base.OnLeave();
		}

		private void InitUI()
		{
			SetLockState();
			SetBattleStats();
			SetCollectStats();
			SetSocialStats();
			SetSocialUI();
			FitLabels();
			if (isActiveAndEnabled)
			{
				StartCoroutine(FitLater());   // the labels' language texts are set after this (their own Start)
			}
		}

		private System.Collections.IEnumerator FitLater()
		{
			yield return null;
			FitLabels();
		}

		// REVIVAL: every label and value here is meant as one line, sized for Chinese and English. Longer texts either ran past
		// their box ("Total hero collection level" into the Highest Rank value) or wrapped onto the rows around them (German
		// "Endloser Kosmos", "Ausrüstung gesammelt"). A text wider than its one-line box gets a smaller font and stays on one line.
		private void FitLabels()
		{
			foreach (Text text in GetComponentsInChildren<Text>(true))
			{
				if (string.IsNullOrEmpty(text.text))
				{
					continue;
				}
				float room = text.rectTransform.rect.width;
				float need = text.preferredWidth;
				if (room <= 1f || need <= room + 1f || text.rectTransform.rect.height >= text.fontSize * 2f)   // a box for more lines
				{
					continue;
				}
				int size = Mathf.Max(12, Mathf.FloorToInt(text.fontSize * room / need));
				text.horizontalOverflow = HorizontalWrapMode.Overflow;
				text.fontSize = size;
				text.resizeTextMaxSize = size;
				text.resizeTextMinSize = Mathf.Min(text.resizeTextMinSize, size);
			}
		}

		private void SetBattleStats()
		{
			BattleStats battleStats = (_profile.careerData != null) ? _profile.careerData.BattleStats : null;
			SetRoleOnlineTime(battleStats);
			SetBattleWinData(battleStats);
			SetBattleSkillData(battleStats);
		}

		private void SetCollectStats()
		{
			CollectionStats collectionStats = (_profile.careerData != null) ? _profile.careerData.CollectionStats : null;
			SetCollectCoinData(collectionStats);
			SetCollectHeroData(collectionStats);
			SetCollectCardData(collectionStats);
		}

		private void SetSocialStats()
		{
			SocialStats socialStats = (_profile.careerData != null) ? _profile.careerData.SocialStats : null;
			SetFriendBattleData(socialStats);
			SetPwdBattleData(socialStats);
			TxtCardCommentLikes.text = (socialStats != null) ? socialStats.CardReplyLikes.ToString() : "0";
			SetCircleData(socialStats);
			SetUnionData(socialStats);
		}

		private void SetLockState()
		{
			bool locked = _activeData == null || (_activeData != null && !_activeData.pState);
			LockObj.gameObject.SetActive(locked);
			UnLockObj.gameObject.SetActive(!locked);
		}

		private void SetRoleOnlineTime(BattleStats battleStats)
		{
			TxtOnline.text = (battleStats != null) ? string.Format(LanguageMgr.LanguageUI("UI_MainProfile_Tips92"), battleStats.OnlineTime / 60, battleStats.OnlineTime % 60) : "0";
			TxtLoginDay.text = string.Format("{0}{1}", _profile.loginDays, LanguageMgr.LanguageUI("UI_MainProfile_Tips93"));
		}

		private void SetBattleWinData(BattleStats battleStats)
		{
			TxtWinNum.text = _profile.winCount.ToString();
			TxtMaxStar.text = _profile.stars.ToString();
			TxtArenaWinNum.text = _profile.totalWins.ToString();
			TxtArenaWinNum.gameObject.SetActive(false);
			TxtMaxRank.text = GetRankName();
			TxtOneHeroWinNum.text = (battleStats != null) ? battleStats.OneLiveWinCount.ToString() : "0";
			TxtFourHeroWinNum.text = (battleStats != null) ? battleStats.AllLiveWinCount.ToString() : "0";
			TxtContinueWinNum.text = (battleStats != null) ? battleStats.MaxWinningStreak.ToString() : "0";
			TxtDefeatHeroNum.text = (battleStats != null) ? battleStats.KillRoles.ToString() : "0";
		}

		private void SetBattleSkillData(BattleStats battleStats)
		{
			TxtBigSkillNum.text = (battleStats != null) ? battleStats.UseAces.ToString() : "0";
			TxtUseCardNum.text = (battleStats != null) ? battleStats.UseCards.ToString() : "0";
			TxtUseMagicNum.text = (battleStats != null) ? battleStats.Magic.ToString() : "0";
			TxtDemageNum.text = (battleStats != null) ? battleStats.Damage.ToString() : "0";
			TxtShieldNum.text = (battleStats != null) ? battleStats.Shield.ToString() : "0";
			TxtHealNum.text = (battleStats != null) ? battleStats.Heal.ToString() : "0";
		}

		private void SetCollectCoinData(CollectionStats collectionStats)
		{
			TxtCoinNum.text = (collectionStats != null) ? collectionStats.Gold.ToString() : "0";
			TxtDiamondNum.text = (collectionStats != null) ? collectionStats.Diamond.ToString() : "0";
			TxtFlagNum.text = (collectionStats != null) ? collectionStats.Rainbow.ToString() : "0";
			TxtCallNum.text = (collectionStats != null) ? collectionStats.CallCount.ToString() : "0";
			TxtCardTotalLevel.text = _profile.cardTotalLv.ToString();
		}

		private void SetCollectHeroData(CollectionStats collectionStats)
		{
			TxtHeroNum.text = (collectionStats != null) ? collectionStats.ItemTypeVal[0].ToString() : "0";
			TxtEquipNum.text = (collectionStats != null) ? collectionStats.ItemTypeVal[1].ToString() : "0";
			TxtItemNum.text = (collectionStats != null) ? collectionStats.ItemTypeVal[2].ToString() : "0";
			TxtSkinNum.text = (collectionStats != null) ? collectionStats.ItemTypeVal[3].ToString() : "0";
			TxtTalenNum.text = (collectionStats != null && collectionStats.ItemTypeVal.Count > 10) ? collectionStats.ItemTypeVal[10].ToString() : "0";
		}

		private void SetCollectCardData(CollectionStats collectionStats)
		{
			TxtHeadNum.text = (collectionStats != null) ? collectionStats.ItemTypeVal[4].ToString() : "0";
			TxtHeadFrameNum.text = (collectionStats != null) ? collectionStats.ItemTypeVal[5].ToString() : "0";
			TxtCardBackNum.text = (collectionStats != null) ? collectionStats.ItemTypeVal[6].ToString() : "0";
			TxtCardFrameNum.text = (collectionStats != null) ? collectionStats.ItemTypeVal[7].ToString() : "0";
			TxtExpressNum.text = (collectionStats != null) ? collectionStats.ItemTypeVal[8].ToString() : "0";
			TxtStoneNum.text = (collectionStats != null) ? collectionStats.ItemTypeVal[9].ToString() : "0";
		}

		private void SetFriendBattleData(SocialStats socialStats)
		{
			TxtFriendBattleNum.text = (socialStats != null) ? socialStats.FriendBattleWinCount.ToString() : "0";
			TxtFriendWatchNum.text = (socialStats != null) ? socialStats.FriendBattleLockCount.ToString() : "0";
		}

		private void SetPwdBattleData(SocialStats socialStats)
		{
			TxtPwdBattleNum.text = (socialStats != null) ? socialStats.PwdBattleWinCount.ToString() : "0";
		}

		private void SetCircleData(SocialStats socialStats)
		{
			TxtCircleReplayNum.text = (socialStats != null) ? socialStats.TweetReplys.ToString() : "0";
			TxtCircleLikeNum.text = (socialStats != null) ? socialStats.TweetLikes.ToString() : "0";
			TxtCircleSwitchNum.text = (socialStats != null) ? socialStats.CardSwapCount.ToString() : "0";
			TxtCircleBattleNum.text = (socialStats != null) ? socialStats.TweetBattleWinCount.ToString() : "0";
			TxtCircleWatchNum.text = (socialStats != null) ? socialStats.TweetBattleLockCount.ToString() : "0";
		}

		private void SetUnionData(SocialStats socialStats)
		{
			TxtUnionReplayNum.text = LanguageMgr.LanguageUI("ui_lobby_shop_recharge_non-open");
			TxtUnionLikeNum.text = LanguageMgr.LanguageUI("ui_lobby_shop_recharge_non-open");
			TxtUnionSwitchNum.text = LanguageMgr.LanguageUI("ui_lobby_shop_recharge_non-open");
			TxtUnionBattleNum.text = LanguageMgr.LanguageUI("ui_lobby_shop_recharge_non-open");
			TxtUnionWatchNum.text = LanguageMgr.LanguageUI("ui_lobby_shop_recharge_non-open");
		}

		private void SetSocialUI()
		{
			TxtSendLikeNum.text = string.Format("{0}", _profile.careerData.SocialStats.GiveLikes);
			TxtRespectNum.text = string.Format("{0}", _profile.respect);
			TxtViewNum.text = string.Format("{0}", _profile.vistors);
			TxtLikeNum.text = string.Format("{0}", _profile.likes);
		}

		private string GetRankName()
		{
			int rank = 1;
			if (_profile != null && _profile.standardRecords != null && _profile.standardRecords[0] != null)
			{
				rank = _profile.standardRecords[0].Segment;
			}
			Cfg_Rank_JsonData rankJsonDataFromRank = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Rank_Json.json") as Cfg_Rank_JsonReader).GetRankJsonDataFromRank(rank, 5);
			if (rankJsonDataFromRank != null)
			{
				return rankJsonDataFromRank.rankName;
			}
			return "";
		}

		public void OnActiveClick()
		{
			if (!Singleton<ActiveTaskModel>.Ref().curActive.pState)
			{
				Singleton<ActiveTaskController>.Ref().ShowBattlePassBuyToast();
			}
		}

		[EventMethod("Rsp2066")]
		private void OnPaymentCallbackEvent(params object[] param)
		{
			SetLockState();
		}
	}
}
